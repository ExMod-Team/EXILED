// -----------------------------------------------------------------------
// <copyright file="StartingFoxHunt.cs" company="ExMod Team">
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
    /// Allows plugins to deny entering Fox Hunt without interfering with leaving it.
    /// </summary>
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.StartingFoxHunt))]
    [HarmonyPatch(typeof(Scp953FoxHuntAbility), nameof(Scp953FoxHuntAbility.ServerProcessCmd))]
    internal static class StartingFoxHunt
    {
        private static bool Prefix(Scp953FoxHuntAbility __instance)
        {
            if (__instance.IsHunting.TargetState || !__instance.ValidateToggleState)
                return true;

            StartingFoxHuntEventArgs ev = new(Player.Get(__instance.Owner));
            Handlers.Scp953.OnStartingFoxHunt(ev);
            return ev.IsAllowed && ev.Scp953 is { IsValid: true };
        }
    }
}