// -----------------------------------------------------------------------
// <copyright file="PounceHit.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Events.Scp953
{
    using System;
    using System.Collections.Generic;
    using System.Reflection;
    using System.Reflection.Emit;

    using Exiled.API.Features;
    using Exiled.API.Features.Pools;
    using Exiled.Events.Attributes;
    using Exiled.Events.EventArgs.Scp953;

    using HarmonyLib;

    using PlayerRoles.PlayableScps.Scp953;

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
            try
            {
                MethodInfo initializeGrapple = Method(typeof(Scp953GrappleHandler), nameof(Scp953GrappleHandler.ServerInitializeGrapple));
                MethodInfo dealDamage = Method(typeof(PlayerStats), nameof(PlayerStats.DealDamage));
                int grapple = newInstructions.FindIndex(i => i.Calls(initializeGrapple));
                int hit = newInstructions.FindIndex(i => i.Calls(dealDamage));

                // The grapple branches past the regular hit to the game's position and rotation restoration block.
                int regular = grapple + 2;
                int damage = hit - 3;
                if (grapple < 2 || hit < regular + 8 || !newInstructions[grapple - 2].IsLdarg(0) || !newInstructions[grapple - 1].IsLdloc()
                    || newInstructions[grapple + 1].operand is not Label restore || !newInstructions[regular + 3].IsLdarg(2)
                    || !newInstructions[regular + 4].IsStloc() || newInstructions[damage].opcode != OpCodes.Ldc_R4 || !newInstructions[hit + 1].IsStloc())
                    throw new InvalidOperationException("Could not find the SCP-953 pounce hit branches.");

                LocalBuilder attack = generator.DeclareLocal(typeof(AttackingEventArgs));
                LocalBuilder grab = generator.DeclareLocal(typeof(GrapplingEventArgs));
                Label denied = generator.DefineLabel();
                Label storeResult = generator.DefineLabel();
                CodeInstruction target = newInstructions[grapple - 1];
                CodeInstruction storeFailure = newInstructions[regular + 4];
                CodeInstruction baseDamage = newInstructions[damage];

                // Notify plugins only if DealDamage succeeded. Keep its result on the stack for the game.
                newInstructions[hit + 1].WithLabels(storeResult);
                newInstructions.InsertRange(
                    hit + 1,
                    new CodeInstruction[]
                    {
                        new(OpCodes.Dup),
                        new(OpCodes.Brfalse, storeResult),
                        new(OpCodes.Ldloc, attack),
                        new(OpCodes.Call, Method(typeof(Attacking), nameof(Attacking.OnAttacked))),
                    });

                // Use attack.Damage in the original Scp953DamageHandler constructor.
                newInstructions[damage] = new CodeInstruction(OpCodes.Ldloc, attack).MoveLabelsFrom(baseDamage);
                newInstructions.Insert(damage + 1, new CodeInstruction(OpCodes.Callvirt, PropertyGetter(typeof(AttackingEventArgs), nameof(AttackingEventArgs.Damage))));

                newInstructions.InsertRange(
                    regular,
                    new[]
                    {
                        // Denied hits skip all rewards and follow the native restoration path.
                        new CodeInstruction(OpCodes.Ldarg_0).WithLabels(denied),
                        new(OpCodes.Call, Method(typeof(PounceHit), nameof(Miss))),
                        new(OpCodes.Ldarg_2),
                        storeFailure.Clone(),
                        new(OpCodes.Br, restore),

                        // Check the regular hit before GrantBonus<HumeShieldStat>.
                        new CodeInstruction(OpCodes.Ldarg_0).MoveLabelsFrom(newInstructions[regular]),
                        target.Clone(),
                        new(OpCodes.Ldc_I4, (int)Scp953DamageType.Pounce),
                        baseDamage.Clone(),
                        new(OpCodes.Call, Method(typeof(Attacking), nameof(Attacking.OnAttacking))),
                        new(OpCodes.Dup),
                        new(OpCodes.Stloc, attack),
                        new(OpCodes.Brfalse, denied),
                    });

                // Raise Grappled after ServerInitializeGrapple and before the branch to restore.
                newInstructions.InsertRange(
                    grapple + 1,
                    new CodeInstruction[]
                    {
                        new(OpCodes.Ldloc, grab),
                        new(OpCodes.Callvirt, PropertyGetter(typeof(GrapplingEventArgs), nameof(GrapplingEventArgs.Player))),
                        new(OpCodes.Ldloc, grab),
                        new(OpCodes.Callvirt, PropertyGetter(typeof(GrapplingEventArgs), nameof(GrapplingEventArgs.Target))),
                        new(OpCodes.Newobj, GetDeclaredConstructors(typeof(GrappledEventArgs))[0]),
                        new(OpCodes.Call, Method(typeof(Handlers.Scp953), nameof(Handlers.Scp953.OnGrappled))),
                    });

                // The game has already validated the target. A denied grapple must not fall through to a regular hit.
                newInstructions.InsertRange(
                    grapple - 2,
                    new[]
                    {
                        new CodeInstruction(OpCodes.Ldarg_0).MoveLabelsFrom(newInstructions[grapple - 2]),
                        target.Clone(),
                        new(OpCodes.Call, Method(typeof(PounceHit), nameof(OnGrappling))),
                        new(OpCodes.Dup),
                        new(OpCodes.Stloc, grab),
                        new(OpCodes.Brfalse, denied),
                    });

                for (int z = 0; z < newInstructions.Count; z++)
                    yield return newInstructions[z];
            }
            finally
            {
                ListPool<CodeInstruction>.Pool.Return(newInstructions);
            }
        }

        private static GrapplingEventArgs OnGrappling(Scp953GrappleHandler ability, ReferenceHub hub)
        {
            GrapplingEventArgs ev = new(Player.Get(ability.Owner), Player.Get(hub));
            Handlers.Scp953.OnGrappling(ev);
            return ev.IsAllowed && ev.Scp953 is { IsValid: true } && ev.Target is { IsConnected: true, IsAlive: true } ? ev : null;
        }

        private static void Miss(Scp953GrappleHandler ability)
        {
            if (!ability.Role.Pooled && ability._pounce.State == Scp953PounceState.Triggered)
                ability._pounce.State = Scp953PounceState.LandMiss;
        }
    }
}