// -----------------------------------------------------------------------
// <copyright file="ChangedDisguise.cs" company="ExMod Team">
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

    using PlayerRoles.PlayableScps.Scp953;
    using PlayerRoles.PlayableScps.Scp953.Disguises;

    /// <summary>
    /// Patches <see cref="Scp953DisguiseController.UpdateQueue"/> to raise <see cref="Handlers.Scp953.ChangedDisguise"/>.
    /// </summary>
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.ChangedDisguise))]
    [HarmonyPatch(typeof(Scp953DisguiseController), nameof(Scp953DisguiseController.UpdateQueue))]
    internal static class ChangedDisguise
    {
        private static void Prefix(Scp953DisguiseController __instance, out Scp953DisguiseBase __state) => __state = __instance.CurrentDisguise;

        private static void Postfix(Scp953DisguiseController __instance, Scp953DisguiseBase __state)
        {
            if (__state != __instance.CurrentDisguise)
                Handlers.Scp953.OnChangedDisguise(new ChangedDisguiseEventArgs(Player.Get(__instance.Owner), __state, __instance.CurrentDisguise));
        }
    }
}