// -----------------------------------------------------------------------
// <copyright file="MetalGateAdd.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Generic
{
    using Exiled.API.Features.Hazards;

    using HarmonyLib;

    using Hazards;
#pragma warning disable SA1313
#pragma warning disable CS0618
    /// <summary>
    /// Patches <see cref="MetalGateHazard.Start"/> to control coffee list.
    /// </summary>
    [HarmonyPatch(typeof(MetalGateHazard), nameof(MetalGateHazard.Start))]
    internal class MetalGateAdd
    {
        private static void Postfix(MetalGateHazard __instance) => new MetalGate(__instance);
    }
}