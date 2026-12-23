// -----------------------------------------------------------------------
// <copyright file="EmergencyGeneratorForceActivating.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Events.Map
{
    using Exiled.Events.Attributes;
    using Exiled.Events.EventArgs.Map;

    using HarmonyLib;

    using MapGeneration.Distributors;

    using Mirror;

    using UnityEngine;

    /// <summary>
    /// Patches <see cref="EmergencyGenerator.Update"/>.
    /// Adds the <see cref="Handlers.Map.EmergencyGeneratorForceActivating"/> event.
    /// </summary>
    [EventPatch(typeof(Handlers.Map), nameof(Handlers.Map.EmergencyGeneratorForceActivating))]
    [HarmonyPatch(typeof(EmergencyGenerator), nameof(EmergencyGenerator.Update))]
    internal static class EmergencyGeneratorForceActivating
    {
        private static bool Prefix([HarmonyArgument("__instance")] EmergencyGenerator generator)
        {
            // base.Update();
            if (NetworkServer.active)
                generator.ServerUpdate();

            if (!NetworkServer.active || !generator._warheadCountdown)
                return false;

            generator._postWarheadTime += Time.deltaTime;

            if (generator._postWarheadTime < generator._postWarheadActivationTimeSeconds)
                return false;

            generator._warheadCountdown = false;

            if (!generator.Engaged)
            {
                EmergencyGeneratorForceActivatingEventArgs ev = new(API.Features.EmergencyGenerator.Get(generator));
                Handlers.Map.OnEmergencyGeneratorForceActivating(ev);

                if (!ev.IsAllowed)
                    return false;
            }

            generator._forcedCountdown = true;
            generator.Activating = true;

            return false;
        }
    }
}