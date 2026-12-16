// -----------------------------------------------------------------------
// <copyright file="ChaosCarFrameFix.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

#pragma warning disable SA1313 // Parameter names should begin with lower-case letter

namespace Exiled.Events.Patches.Fixes
{
    using HarmonyLib;

    using PlayerRoles.ChaosCar;

    /// <summary>
    /// Clears the last frame sent by the previous driver when the car returns to the pool.
    /// </summary>
    [HarmonyPatch(typeof(ChaosCarSynchronizer), nameof(ChaosCarSynchronizer.ResetObject))]
    internal static class ChaosCarFrameFix
    {
        private static void Postfix(ChaosCarSynchronizer __instance) => __instance._frameToSend = default;
    }
}