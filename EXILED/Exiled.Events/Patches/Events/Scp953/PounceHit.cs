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
    using System.Reflection.Emit;

    using Exiled.API.Features;
    using Exiled.Events.Attributes;
    using Exiled.Events.EventArgs.Scp953;

    using HarmonyLib;

    using PlayerRoles.PlayableScps.Scp953;

    using PlayerStatsSystem;

    /// <summary>
    /// Handles the two outcomes of a validated pounce hit before the game grants any rewards.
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
            List<CodeInstruction> code = new(instructions);
            int grapple = code.FindIndex(i => i.Calls(AccessTools.Method(typeof(Scp953GrappleHandler), nameof(Scp953GrappleHandler.ServerInitializeGrapple))));
            int hit = code.FindIndex(i => i.Calls(AccessTools.Method(typeof(PlayerStats), nameof(PlayerStats.DealDamage))));

            // Both cases leave through the game's shared position and rotation restoration block.
            int regular = grapple + 2;
            int damage = hit - 3;
            if (grapple < 2 || hit < regular + 8 || !code[grapple - 1].IsLdloc() || code[grapple + 1].operand is not Label restore
                || !code[regular + 4].IsStloc() || code[damage].opcode != OpCodes.Ldc_R4)
                throw new InvalidOperationException("Could not find the SCP-953 pounce hit branches.");

            LocalBuilder amount = generator.DeclareLocal(typeof(float));
            Label denied = generator.DefineLabel();
            CodeInstruction target = code[grapple - 1].Clone();
            CodeInstruction storeFailure = code[regular + 4].Clone();
            CodeInstruction baseDamage = code[damage].Clone();

            code[hit] = new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(PounceHit), nameof(DealDamage)));
            code[damage] = new CodeInstruction(OpCodes.Ldloc, amount);
            code[grapple] = new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(PounceHit), nameof(TryGrapple)));
            code[grapple + 1] = new CodeInstruction(OpCodes.Brtrue, restore);

            code.InsertRange(
                regular,
                new[]
                {
                    // A denied grapple must return the same failure response as a rejected grapple request.
                    new CodeInstruction(OpCodes.Ldarg_0).WithLabels(denied),
                    new(OpCodes.Call, AccessTools.Method(typeof(PounceHit), nameof(Miss))),
                    new(OpCodes.Ldarg_2),
                    storeFailure,
                    new(OpCodes.Br, restore),

                    // Check the regular hit before GrantBonus<HumeShieldStat> and keep the game's damage value.
                    new CodeInstruction(OpCodes.Ldarg_0).MoveLabelsFrom(code[regular]),
                    target,
                    baseDamage,
                    new(OpCodes.Ldloca, amount),
                    new(OpCodes.Call, AccessTools.Method(typeof(PounceHit), nameof(TryAttack))),
                    new(OpCodes.Brfalse, denied),
                });

            return code;
        }

        private static void Miss(Scp953GrappleHandler ability)
        {
            if (!ability.Role.Pooled && ability._pounce.State == Scp953PounceState.Triggered)
                ability._pounce.State = Scp953PounceState.LandMiss;
        }

        private static bool TryGrapple(Scp953GrappleHandler ability, ReferenceHub hub)
        {
            GrapplingEventArgs ev = new(Player.Get(ability.Owner), Player.Get(hub));
            Handlers.Scp953.OnGrappling(ev);
            if (!ev.IsAllowed || ev.Scp953 is not { IsValid: true } || ev.Target is not { IsConnected: true, IsAlive: true })
                return false;

            ability.ServerInitializeGrapple(hub);
            Handlers.Scp953.OnGrappled(new GrappledEventArgs(ev.Player, ev.Target));
            return true;
        }

        private static bool TryAttack(Scp953GrappleHandler ability, ReferenceHub hub, float baseDamage, out float damage)
        {
            AttackingEventArgs ev = new(Player.Get(ability.Owner), Player.Get(hub), Scp953DamageType.Pounce, baseDamage);
            Handlers.Scp953.OnAttacking(ev);
            damage = ev.Damage;
            return ev.IsAllowed && ev.Scp953 is { IsValid: true } && ev.Target is { IsConnected: true, IsAlive: true };
        }

        private static bool DealDamage(PlayerStats stats, Scp953DamageHandler handler)
        {
            Player player = Player.Get(handler.Attacker.Hub);
            Player target = Player.Get(stats._hub);
            float damage = handler.Damage;
            if (!stats.DealDamage(handler))
                return false;

            Handlers.Scp953.OnAttacked(new AttackedEventArgs(player, target, Scp953DamageType.Pounce, damage));
            return true;
        }
    }
}