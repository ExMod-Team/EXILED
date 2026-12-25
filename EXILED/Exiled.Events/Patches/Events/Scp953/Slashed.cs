// -----------------------------------------------------------------------
// <copyright file="Slashed.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Events.Scp953
{
#pragma warning disable SA1313

    using Exiled.API.Enums;
    using Exiled.API.Features;
    using Exiled.Events.Attributes;
    using Exiled.Events.EventArgs.Scp953;

    using HarmonyLib;

    using PlayerRoles.PlayableScps.Scp953;
    using PlayerRoles.PlayableScps.Subroutines;

    using PlayerStatsSystem;

    using Scp953Role = API.Features.Roles.Scp953Role;

    /// <summary>
    /// Patches <see cref="Scp953SlashAbility.DamagePlayer"/> to apply the slash reward and raise <see cref="Handlers.Scp953.Slashed"/>.
    /// </summary>
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.Slashing))]
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.Slashed))]
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.GainingEssence))]
    [HarmonyPatch(typeof(Scp953SlashAbility), nameof(Scp953SlashAbility.DamagePlayer))]
    internal static class Slashed
    {
        private static bool Prefix(Scp953SlashAbility __instance, ReferenceHub hub, float damage)
        {
            __instance.LastAttackResult |= AttackResult.MissedPlayer;
            if (!hub.playerStats.DealDamage(__instance.DamageHandler(damage)))
                return false;

            __instance.LastAttackResult &= ~AttackResult.MissedPlayer;
            __instance.LastAttackResult |= AttackResult.AttackedPlayer;
            if (hub.playerStats.GetModule<HealthStat>().CurValue <= 0f)
                __instance.LastAttackResult |= AttackResult.KilledPlayer;

            Player player = Player.Get(__instance.Owner);
            if (!__instance.UsingDisguiseAttack)
            {
                Scp953Role role = player.Role.As<Scp953Role>();
                role.GrantEssence(role.SlashEssenceGain, EssenceGainReason.Slash);
            }

            Handlers.Scp953.OnSlashed(new SlashedEventArgs(player, Player.Get(hub), damage));
            return false;
        }
    }
}