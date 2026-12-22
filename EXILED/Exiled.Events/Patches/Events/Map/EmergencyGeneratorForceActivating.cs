// -----------------------------------------------------------------------
// <copyright file="EmergencyGeneratorForceActivating.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Events.Map
{
#pragma warning disable SA1313

    using Exiled.Events.Attributes;
    using Exiled.Events.EventArgs.Map;

    using HarmonyLib;

    using MapGeneration.Distributors;

    using UnityEngine;

    /// <summary>
    /// Patches <see cref="GeneratorBase.ServerUpdate"/>.
    /// Adds the <see cref="Handlers.Map.EmergencyGeneratorForceActivating"/> event.
    /// </summary>
    [EventPatch(typeof(Handlers.Map), nameof(Handlers.Map.EmergencyGeneratorForceActivating))]
    [HarmonyPatch(typeof(GeneratorBase), nameof(GeneratorBase.ServerUpdate))]
    internal static class EmergencyGeneratorForceActivating
    {
        private static void Postfix(GeneratorBase __instance)
        {
            if (__instance is not EmergencyGenerator generator || !generator._warheadCountdown || generator.Engaged)
                return;

            if (generator._postWarheadTime + Time.deltaTime < generator._postWarheadActivationTimeSeconds)
                return;

            EmergencyGeneratorForceActivatingEventArgs ev = new(API.Features.EmergencyGenerator.Get(generator));
            Handlers.Map.OnEmergencyGeneratorForceActivating(ev);

            if (!ev.IsAllowed)
                generator._warheadCountdown = false;
        }
    }
}