// -----------------------------------------------------------------------
// <copyright file="GainingEssence.cs" company="ExMod Team">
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

    /// <summary>
    /// Allows changes to positive essence gains before the game updates the regeneration timestamp.
    /// </summary>
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.GainingEssence))]
    [HarmonyPatch(typeof(EssenceStat), nameof(EssenceStat.AddAmount), new[] { typeof(float) })]
    internal static class GainingEssence
    {
        private static bool Prefix(EssenceStat __instance, ref float amount)
        {
            if (amount <= 0f || !Player.TryGet(__instance.Hub, out Player player) || player.Role is not API.Features.Roles.Scp953Role)
                return true;

            GainingEssenceEventArgs ev = new(player, amount);
            Handlers.Scp953.OnGainingEssence(ev);
            amount = ev.Amount;
            return ev.IsAllowed && amount > 0f && !float.IsInfinity(amount) && ev.Scp953.IsValid;
        }
    }
}