// -----------------------------------------------------------------------
// <copyright file="Attacking.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

#pragma warning disable SA1313 // Harmony parameter names

namespace Exiled.Events.Patches.Events.Scp953
{
    using Exiled.API.Features;
    using Exiled.Events.Attributes;
    using Exiled.Events.EventArgs.Scp953;

    using HarmonyLib;

    using PlayerRoles.PlayableScps.Scp953;
    using PlayerRoles.PlayableScps.Subroutines;

    /// <summary>
    /// Raises the attack events for a slash that found a target.
    /// </summary>
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.Attacking))]
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.Attacked))]
    [HarmonyPatch(typeof(Scp953SlashAbility), nameof(Scp953SlashAbility.DamagePlayer))]
    internal static class Attacking
    {
        private static bool Prefix(Scp953SlashAbility __instance, ReferenceHub hub, ref float damage, out AttackingEventArgs __state)
        {
            __state = new AttackingEventArgs(Player.Get(__instance.Owner), Player.Get(hub), Scp953DamageType.Slash, damage);
            Handlers.Scp953.OnAttacking(__state);
            damage = __state.Damage;
            return __state.IsAllowed && __state.Scp953 is { IsValid: true } && __state.Target is { IsConnected: true, IsAlive: true };
        }

        private static void Postfix(Scp953SlashAbility __instance, AttackingEventArgs __state, bool __runOriginal)
        {
            if (__runOriginal && __state is not null && (__instance.LastAttackResult & AttackResult.AttackedPlayer) != 0)
                Handlers.Scp953.OnAttacked(new AttackedEventArgs(__state.Player, __state.Target, __state.DamageType, __state.Damage));
        }
    }
}