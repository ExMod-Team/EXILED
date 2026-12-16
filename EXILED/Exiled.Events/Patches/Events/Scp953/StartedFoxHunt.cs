// -----------------------------------------------------------------------
// <copyright file="StartedFoxHunt.cs" company="ExMod Team">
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

    using Mirror;

    using PlayerRoles.PlayableScps.Scp953;

    /// <summary>
    /// Reports entry into Fox Hunt once the transition and its effects have completed.
    /// </summary>
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.StartedFoxHunt))]
    [HarmonyPatch(typeof(Scp953FoxHuntAbility), nameof(Scp953FoxHuntAbility.OnHuntTransitionEnd))]
    internal static class StartedFoxHunt
    {
        private static void Postfix(Scp953FoxHuntAbility __instance)
        {
            if (NetworkServer.active && !__instance.Role.Pooled && __instance.IsHunting.FullyTrue)
                Handlers.Scp953.OnStartedFoxHunt(new StartedFoxHuntEventArgs(Player.Get(__instance.Owner)));
        }
    }
}