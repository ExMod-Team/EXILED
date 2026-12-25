// -----------------------------------------------------------------------
// <copyright file="Scp953KillAssistTrackerFix.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Fixes
{
#pragma warning disable SA1313

    using HarmonyLib;

    using PlayerRoles;
    using PlayerRoles.PlayableScps.Scp953;

    /// <summary>
    /// Restores SCP-953's kill assist rewards when the role returns to the pool.
    /// </summary>
    [HarmonyPatch(typeof(Scp953KillAssistTracker), nameof(Scp953KillAssistTracker.ResetObject))]
    internal static class Scp953KillAssistTrackerFix
    {
        private static void Postfix(Scp953KillAssistTracker __instance)
        {
            Scp953Role template = (Scp953Role)PlayerRoleLoader.AllRoles[RoleTypeId.Scp953];
            Scp953KillAssistTracker defaults = template.SubroutineModule.GetSubroutine<Scp953KillAssistTracker>();

            __instance.HexedKillEssenceGain = defaults.HexedKillEssenceGain;
            __instance.HexedKillHumeGain = defaults.HexedKillHumeGain;
        }
    }
}