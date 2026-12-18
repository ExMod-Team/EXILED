// -----------------------------------------------------------------------
// <copyright file="MetalGateAdd.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

#pragma warning disable SA1313 // Parameter names should begin with lower-case letter

namespace Exiled.Events.Patches.Generic
{
    using Exiled.API.Features.Hazards;

    using HarmonyLib;

    using Hazards;

    /// <summary>
    /// Registers each metal gate when it starts.
    /// </summary>
    [HarmonyPatch(typeof(MetalGateHazard), nameof(MetalGateHazard.Start))]
    internal static class MetalGateAdd
    {
        private static void Postfix(MetalGateHazard __instance) => MetalGate.Get(__instance);
    }
}