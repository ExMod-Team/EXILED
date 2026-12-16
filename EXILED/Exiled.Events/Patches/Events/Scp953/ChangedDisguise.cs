// -----------------------------------------------------------------------
// <copyright file="ChangedDisguise.cs" company="ExMod Team">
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
    using PlayerRoles.PlayableScps.Scp953.Disguises;

    /// <summary>
    /// Reports changes to the actual disguise target, including automatic changes.
    /// </summary>
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.ChangedDisguise))]
    [HarmonyPatch(typeof(Scp953DisguiseController), nameof(Scp953DisguiseController.UpdateQueue))]
    internal static class ChangedDisguise
    {
        private static void Prefix(Scp953DisguiseController __instance, out Scp953DisguiseBase __state) => __state = __instance.CurrentDisguise;

        private static void Postfix(Scp953DisguiseController __instance, Scp953DisguiseBase __state)
        {
            if (!NetworkServer.active || __instance.Role.Pooled || __state == __instance.CurrentDisguise)
                return;

            Handlers.Scp953.OnChangedDisguise(new ChangedDisguiseEventArgs(Player.Get(__instance.Owner), __state, __instance.CurrentDisguise));
        }
    }
}