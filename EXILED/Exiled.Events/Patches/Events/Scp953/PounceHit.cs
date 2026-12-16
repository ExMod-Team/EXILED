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

    using PlayerStatsSystem;

    using static HarmonyLib.AccessTools;

    /// <summary>
    /// Patches <see cref="Scp953GrappleHandler.ServerProcessHit"/> to raise the attack and grapple events for validated pounce hits.
    /// </summary>
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.Attacking))]
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.Attacked))]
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

            // target.playerStats.DealDamage(new Scp953DamageHandler(CastRole, damage, Scp953DamageType.Pounce));
            int hit = newInstructions.FindIndex(i => i.Calls(Method(typeof(PlayerStats), nameof(PlayerStats.DealDamage))));
            CodeInstruction damage = newInstructions[hit - 3];
            LocalBuilder attack = generator.DeclareLocal(typeof(AttackingEventArgs));
            LocalBuilder grab = generator.DeclareLocal(typeof(GrapplingEventArgs));
            Label denied = generator.DefineLabel();
            Label storeResult = generator.DefineLabel();

            newInstructions[hit + 1].WithLabels(storeResult);
            newInstructions.InsertRange(hit + 1, new CodeInstruction[]
            {
                // if (!hit) goto storeResult;
                new(OpCodes.Dup),
                new(OpCodes.Brfalse, storeResult),

                // Handlers.Scp953.OnAttacked(new AttackedEventArgs(attack.Player, attack.Target, attack.DamageType, attack.Damage));
                new(OpCodes.Ldloc, attack),
                new(OpCodes.Callvirt, PropertyGetter(typeof(AttackingEventArgs), nameof(AttackingEventArgs.Player))),
                new(OpCodes.Ldloc, attack),
                new(OpCodes.Callvirt, PropertyGetter(typeof(AttackingEventArgs), nameof(AttackingEventArgs.Target))),
                new(OpCodes.Ldloc, attack),
                new(OpCodes.Callvirt, PropertyGetter(typeof(AttackingEventArgs), nameof(AttackingEventArgs.DamageType))),
                new(OpCodes.Ldloc, attack),
                new(OpCodes.Callvirt, PropertyGetter(typeof(AttackingEventArgs), nameof(AttackingEventArgs.Damage))),
                new(OpCodes.Newobj, GetDeclaredConstructors(typeof(AttackedEventArgs))[0]),
                new(OpCodes.Call, Method(typeof(Handlers.Scp953), nameof(Handlers.Scp953.OnAttacked))),
            });

            // damage = attack.Damage;
            newInstructions[hit - 3] = new CodeInstruction(OpCodes.Ldloc, attack).MoveLabelsFrom(damage);
            newInstructions.Insert(hit - 2, new CodeInstruction(OpCodes.Callvirt, PropertyGetter(typeof(AttackingEventArgs), nameof(AttackingEventArgs.Damage))));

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

                // AttackingEventArgs attack = new(Player.Get(Owner), Player.Get(target), Scp953DamageType.Pounce, damage, true);
                new CodeInstruction(OpCodes.Ldarg_0).MoveLabelsFrom(newInstructions[regular]),
                new(OpCodes.Call, PropertyGetter(typeof(StandardSubroutine<Scp953Role>), nameof(StandardSubroutine<Scp953Role>.Owner))),
                new(OpCodes.Call, Method(typeof(Player), nameof(Player.Get), new[] { typeof(ReferenceHub) })),
                target.Clone(),
                new(OpCodes.Call, Method(typeof(Player), nameof(Player.Get), new[] { typeof(ReferenceHub) })),
                new(OpCodes.Ldc_I4, (int)Scp953DamageType.Pounce),
                damage.Clone(),
                new(OpCodes.Ldc_I4_1),
                new(OpCodes.Newobj, GetDeclaredConstructors(typeof(AttackingEventArgs))[0]),
                new(OpCodes.Dup),
                new(OpCodes.Stloc, attack),

                // Handlers.Scp953.OnAttacking(attack);
                new(OpCodes.Dup),
                new(OpCodes.Call, Method(typeof(Handlers.Scp953), nameof(Handlers.Scp953.OnAttacking))),

                // if (!attack.IsAllowed) goto denied;
                new(OpCodes.Callvirt, PropertyGetter(typeof(AttackingEventArgs), nameof(AttackingEventArgs.IsAllowed))),
                new(OpCodes.Brfalse, denied),
            });

            newInstructions.InsertRange(grapple + 1, new CodeInstruction[]
            {
                // Handlers.Scp953.OnGrappled(new GrappledEventArgs(grab.Player, grab.Target));
                new(OpCodes.Ldloc, grab),
                new(OpCodes.Callvirt, PropertyGetter(typeof(GrapplingEventArgs), nameof(GrapplingEventArgs.Player))),
                new(OpCodes.Ldloc, grab),
                new(OpCodes.Callvirt, PropertyGetter(typeof(GrapplingEventArgs), nameof(GrapplingEventArgs.Target))),
                new(OpCodes.Newobj, GetDeclaredConstructors(typeof(GrappledEventArgs))[0]),
                new(OpCodes.Call, Method(typeof(Handlers.Scp953), nameof(Handlers.Scp953.OnGrappled))),
            });

            newInstructions.InsertRange(grapple - 2, new[]
            {
                // GrapplingEventArgs grab = new(Player.Get(Owner), Player.Get(target), true);
                new CodeInstruction(OpCodes.Ldarg_0).MoveLabelsFrom(newInstructions[grapple - 2]),
                new(OpCodes.Call, PropertyGetter(typeof(StandardSubroutine<Scp953Role>), nameof(StandardSubroutine<Scp953Role>.Owner))),
                new(OpCodes.Call, Method(typeof(Player), nameof(Player.Get), new[] { typeof(ReferenceHub) })),
                target.Clone(),
                new(OpCodes.Call, Method(typeof(Player), nameof(Player.Get), new[] { typeof(ReferenceHub) })),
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