// -----------------------------------------------------------------------
// <copyright file="Slash.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Events.Scp953
{
#pragma warning disable SA1313

    using Exiled.API.Features;
    using Exiled.Events.Attributes;
    using Exiled.Events.EventArgs.Scp953;

    using HarmonyLib;

    using Mirror;

    using PlayerRoles.PlayableScps.Scp953;

    using RelativePositioning;

    using AttackAbility = PlayerRoles.PlayableScps.Subroutines.ScpAttackAbilityBase<PlayerRoles.PlayableScps.Scp953.Scp953Role>;

    /// <summary>
    /// Patches <see cref="AttackAbility.ServerProcessCmd"/> to raise <see cref="Handlers.Scp953.Slash"/>.
    /// </summary>
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.Slash))]
    [HarmonyPatch(typeof(AttackAbility), nameof(AttackAbility.ServerProcessCmd))]
    internal static class Slash
    {
        private static bool Prefix(AttackAbility __instance, NetworkReader reader)
        {
            if (__instance is not Scp953SlashAbility slash)
                return true;

            int position = reader.Position;
            bool isTrigger = reader.ReadRelativePosition().WaypointId == 0;
            reader.Position = position;

            if (!isTrigger)
                return slash.AttackTriggered;

            SlashEventArgs ev = new(Player.Get(slash.Owner));
            Handlers.Scp953.OnSlash(ev);

            if (!ev.IsAllowed)
            {
                slash.AttackTriggered = false;
                return false;
            }

            ev.Scp953.SlashEssenceGain = ev.EssenceGainPerHit;
            return true;
        }
    }
}