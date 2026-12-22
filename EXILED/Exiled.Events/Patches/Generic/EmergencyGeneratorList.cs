// -----------------------------------------------------------------------
// <copyright file="EmergencyGeneratorList.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Generic
{
#pragma warning disable SA1313

    using Exiled.API.Features;

    using HarmonyLib;

    using BaseEmergencyGenerator = MapGeneration.Distributors.EmergencyGenerator;

    /// <summary>
    /// Keeps <see cref="EmergencyGenerator.List"/> in sync with the emergency generators on the map.
    /// </summary>
    [HarmonyPatch(typeof(BaseEmergencyGenerator))]
    internal class EmergencyGeneratorList
    {
        [HarmonyPatch(nameof(BaseEmergencyGenerator.Start))]
        [HarmonyPostfix]
        private static void Adding(BaseEmergencyGenerator __instance) => EmergencyGenerator.Get(__instance);

        [HarmonyPatch(nameof(BaseEmergencyGenerator.OnDestroy))]
        [HarmonyPostfix]
        private static void Removing(BaseEmergencyGenerator __instance) => EmergencyGenerator.BaseEmergencyGeneratorToEmergencyGenerator.Remove(__instance);
    }
}