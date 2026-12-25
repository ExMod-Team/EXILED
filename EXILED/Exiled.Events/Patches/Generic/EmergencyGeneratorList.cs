// -----------------------------------------------------------------------
// <copyright file="EmergencyGeneratorList.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Generic
{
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
        private static void Adding([HarmonyArgument("__instance")] BaseEmergencyGenerator generator) => EmergencyGenerator.Get(generator);

        [HarmonyPatch(nameof(BaseEmergencyGenerator.OnDestroy))]
        [HarmonyPostfix]
        private static void Removing([HarmonyArgument("__instance")] BaseEmergencyGenerator generator) => EmergencyGenerator.BaseEmergencyGeneratorToEmergencyGenerator.Remove(generator);
    }
}