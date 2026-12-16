// -----------------------------------------------------------------------
// <copyright file="PounceHit.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Events.Scp953
{
    using System.Collections.Generic;
    using System.Reflection.Emit;

    using Exiled.API.Features;
    using Exiled.API.Features.Pools;
    using Exiled.Events.Attributes;
    using Exiled.Events.EventArgs.Scp953;

    using HarmonyLib;

    using PlayerRoles.PlayableScps.Scp953;
    using PlayerRoles.Subroutines;

    using static HarmonyLib.AccessTools;

    /// <summary>
    /// Patches <see cref="Scp953GrappleHandler.ServerProcessHit"/> to raise the pounce hit and grapple events.
    /// </summary>
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.PounceHit))]
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.Grappling))]
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.Grappled))]
    [HarmonyPatch(typeof(Scp953GrappleHandler), nameof(Scp953GrappleHandler.ServerProcessHit))]
    internal static class PounceHit
    {
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
        {
            List<CodeInstruction> newInstructions = ListPool<CodeInstruction>.Pool.Get(instructions);

            // ServerInitializeGrapple(target);
            int grapple = newInstructions.FindIndex(i => i.Calls(Method(typeof(Scp953GrappleHandler), nameof(Scp953GrappleHandler.ServerInitializeGrapple))));
            int regular = grapple + 2;
            CodeInstruction target = newInstructions[grapple - 1];
            Label restore = (Label)newInstructions[grapple + 1].operand;
            CodeInstruction storeFailure = newInstructions[regular + 4];

            LocalBuilder hit = generator.DeclareLocal(typeof(PounceHitEventArgs));
            LocalBuilder grab = generator.DeclareLocal(typeof(GrapplingEventArgs));
            Label denied = generator.DefineLabel();

            // GrantBonus<EssenceStat>(hit.EssenceBonus);
            int index = newInstructions.FindIndex(regular, i => i.LoadsConstant(Scp953GrappleHandler.PounceKillEssenceBonus));
            newInstructions[index] = new CodeInstruction(OpCodes.Ldloc, hit).MoveLabelsFrom(newInstructions[index]);
            newInstructions.Insert(index + 1, new CodeInstruction(OpCodes.Callvirt, PropertyGetter(typeof(PounceHitEventArgs), nameof(PounceHitEventArgs.EssenceBonus))));

            // new Scp953DamageHandler(CastRole, hit.Damage, Scp953DamageType.Pounce)
            index = newInstructions.FindIndex(regular, i => i.LoadsConstant(Scp953GrappleHandler.RegularHitDamage));
            newInstructions[index] = new CodeInstruction(OpCodes.Ldloc, hit).MoveLabelsFrom(newInstructions[index]);
            newInstructions.Insert(index + 1, new CodeInstruction(OpCodes.Callvirt, PropertyGetter(typeof(PounceHitEventArgs), nameof(PounceHitEventArgs.Damage))));

            // GrantBonus<HumeShieldStat>(hit.HumeShieldBonus);
            index = newInstructions.FindIndex(regular, i => i.LoadsConstant(Scp953GrappleHandler.PounceHitHumeShieldBonus));
            newInstructions[index] = new CodeInstruction(OpCodes.Ldloc, hit).MoveLabelsFrom(newInstructions[index]);
            newInstructions.Insert(index + 1, new CodeInstruction(OpCodes.Callvirt, PropertyGetter(typeof(PounceHitEventArgs), nameof(PounceHitEventArgs.HumeShieldBonus))));

            newInstructions.InsertRange(regular, new[]
            {
                // _pounce.State = Scp953PounceState.LandMiss;
                new CodeInstruction(OpCodes.Ldarg_0).WithLabels(denied),
                new(OpCodes.Ldfld, Field(typeof(Scp953GrappleHandler), nameof(Scp953GrappleHandler._pounce))),
                new(OpCodes.Ldc_I4, (int)Scp953PounceState.LandMiss),
                new(OpCodes.Callvirt, PropertySetter(typeof(Scp953PounceAbility), nameof(Scp953PounceAbility.State))),

                // grappleFailed = wantsToGrapple;
                new(OpCodes.Ldarg_2),
                storeFailure.Clone(),

                // goto restore;
                new(OpCodes.Br, restore),

                // Player.Get(Owner)
                new CodeInstruction(OpCodes.Ldarg_0).MoveLabelsFrom(newInstructions[regular]),
                new(OpCodes.Call, PropertyGetter(typeof(StandardSubroutine<Scp953Role>), nameof(StandardSubroutine<Scp953Role>.Owner))),
                new(OpCodes.Call, Method(typeof(Player), nameof(Player.Get), new[] { typeof(ReferenceHub) })),

                // Player.Get(target)
                target.Clone(),
                new(OpCodes.Call, Method(typeof(Player), nameof(Player.Get), new[] { typeof(ReferenceHub) })),

                // PounceHitEventArgs hit = new(player, target, true);
                new(OpCodes.Ldc_I4_1),
                new(OpCodes.Newobj, GetDeclaredConstructors(typeof(PounceHitEventArgs))[0]),
                new(OpCodes.Dup),
                new(OpCodes.Stloc, hit),

                // Handlers.Scp953.OnPounceHit(hit);
                new(OpCodes.Dup),
                new(OpCodes.Call, Method(typeof(Handlers.Scp953), nameof(Handlers.Scp953.OnPounceHit))),

                // if (!hit.IsAllowed) goto denied;
                new(OpCodes.Callvirt, PropertyGetter(typeof(PounceHitEventArgs), nameof(PounceHitEventArgs.IsAllowed))),
                new(OpCodes.Brfalse, denied),
            });

            newInstructions.InsertRange(grapple + 1, new CodeInstruction[]
            {
                // grab.Player
                new(OpCodes.Ldloc, grab),
                new(OpCodes.Callvirt, PropertyGetter(typeof(GrapplingEventArgs), nameof(GrapplingEventArgs.Player))),

                // grab.Target
                new(OpCodes.Ldloc, grab),
                new(OpCodes.Callvirt, PropertyGetter(typeof(GrapplingEventArgs), nameof(GrapplingEventArgs.Target))),

                // GrappledEventArgs ev = new(player, target);
                new(OpCodes.Newobj, GetDeclaredConstructors(typeof(GrappledEventArgs))[0]),

                // Handlers.Scp953.OnGrappled(ev);
                new(OpCodes.Call, Method(typeof(Handlers.Scp953), nameof(Handlers.Scp953.OnGrappled))),
            });

            newInstructions.InsertRange(grapple - 2, new[]
            {
                // Player.Get(Owner)
                new CodeInstruction(OpCodes.Ldarg_0).MoveLabelsFrom(newInstructions[grapple - 2]),
                new(OpCodes.Call, PropertyGetter(typeof(StandardSubroutine<Scp953Role>), nameof(StandardSubroutine<Scp953Role>.Owner))),
                new(OpCodes.Call, Method(typeof(Player), nameof(Player.Get), new[] { typeof(ReferenceHub) })),

                // Player.Get(target)
                target.Clone(),
                new(OpCodes.Call, Method(typeof(Player), nameof(Player.Get), new[] { typeof(ReferenceHub) })),

                // GrapplingEventArgs grab = new(player, target, true);
                new(OpCodes.Ldc_I4_1),
                new(OpCodes.Newobj, GetDeclaredConstructors(typeof(GrapplingEventArgs))[0]),
                new(OpCodes.Dup),
                new(OpCodes.Stloc, grab),

                // Handlers.Scp953.OnGrappling(grab);
                new(OpCodes.Dup),
                new(OpCodes.Call, Method(typeof(Handlers.Scp953), nameof(Handlers.Scp953.OnGrappling))),

                // if (!grab.IsAllowed) goto denied;
                new(OpCodes.Callvirt, PropertyGetter(typeof(GrapplingEventArgs), nameof(GrapplingEventArgs.IsAllowed))),
                new(OpCodes.Brfalse, denied),
            });

            for (int z = 0; z < newInstructions.Count; z++)
                yield return newInstructions[z];

            ListPool<CodeInstruction>.Pool.Return(newInstructions);
        }
    }
}