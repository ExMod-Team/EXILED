// -----------------------------------------------------------------------
// <copyright file="Scp953EssenceControllerFix.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Fixes
{
#pragma warning disable SA1313

    using Exiled.API.Extensions;

    using HarmonyLib;

    using PlayerRoles;
    using PlayerRoles.PlayableScps.Scp953;

    /// <summary>
    /// Restores SCP-953's essence settings when the role returns to the pool.
    /// </summary>
    [HarmonyPatch(typeof(Scp953EssenceController), nameof(Scp953EssenceController.ResetObject))]
    internal static class Scp953EssenceControllerFix
    {
        private static void Postfix(Scp953EssenceController __instance)
        {
            Scp953Role template = (Scp953Role)PlayerRoleLoader.AllRoles[RoleTypeId.Scp953];
            Scp953EssenceController defaults = template.SubroutineModule.GetSubroutine<Scp953EssenceController>();

            __instance.RegenerationActivateCountdown = defaults.RegenerationActivateCountdown;
            __instance.NormalRegenerationSettings.CopyProperties(defaults.NormalRegenerationSettings);
            __instance.AloneRegenerationSettings.CopyProperties(defaults.AloneRegenerationSettings);
            __instance.RevealedDecayPerSecond = defaults.RevealedDecayPerSecond;
            __instance.HuntingDecayPerSecond = defaults.HuntingDecayPerSecond;
            __instance.IdleDecayPerSecond = defaults.IdleDecayPerSecond;
            __instance.IdleDecayTimeThreshold = defaults.IdleDecayTimeThreshold;
            __instance.LastStandingDecayCap = defaults.LastStandingDecayCap;
            __instance.HumanDetectionDistanceMeters = defaults.HumanDetectionDistanceMeters;
        }
    }
}