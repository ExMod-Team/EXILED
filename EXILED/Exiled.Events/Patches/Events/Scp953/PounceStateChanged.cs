// -----------------------------------------------------------------------
// <copyright file="PounceStateChanged.cs" company="ExMod Team">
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
    /// Reports the new state after the ability has stored it.
    /// </summary>
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.PounceStateChanged))]
    [HarmonyPatch(typeof(Scp953PounceAbility), nameof(Scp953PounceAbility.State), MethodType.Setter)]
    internal static class PounceStateChanged
    {
        private static void Prefix(Scp953PounceAbility __instance, out Scp953PounceState __state) => __state = __instance.State;

        private static void Postfix(Scp953PounceAbility __instance, Scp953PounceState __state)
        {
            if (!NetworkServer.active || __instance.Role.Pooled || __state == __instance.State)
                return;

            Handlers.Scp953.OnPounceStateChanged(new PounceStateChangedEventArgs(Player.Get(__instance.Owner), __state, __instance.State));
        }
    }
}