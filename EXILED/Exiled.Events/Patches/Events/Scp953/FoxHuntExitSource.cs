// -----------------------------------------------------------------------
// <copyright file="FoxHuntExitSource.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Events.Scp953
{
#pragma warning disable SA1313

    using System.Collections.Generic;
    using System.Reflection;

    using Exiled.API.Enums;
    using Exiled.API.Features;
    using Exiled.Events.Attributes;
    using Exiled.Events.EventArgs.Scp953;

    using HarmonyLib;

    using PlayerRoles.PlayableScps.Scp953;

    using static HarmonyLib.AccessTools;

    using Scp953Role = API.Features.Roles.Scp953Role;

    /// <summary>
    /// Identifies the exit reason for <see cref="Handlers.Scp953.EndedFoxHunt"/>.
    /// </summary>
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.EndedFoxHunt))]
    [HarmonyPatch]
    internal static class FoxHuntExitSource
    {
        private static readonly Dictionary<MethodBase, FoxHuntExitReason> Reasons = new()
        {
            [Method(typeof(Scp953FoxHuntAbility), nameof(Scp953FoxHuntAbility.ServerProcessCmd))] = FoxHuntExitReason.Manual,
            [Method(typeof(Scp953FoxHuntAbility), nameof(Scp953FoxHuntAbility.ValidateDisguiseChange))] = FoxHuntExitReason.Disguise,
            [Method(typeof(Scp953FoxHuntAbility), nameof(Scp953FoxHuntAbility.OnGrappleDecisionMade))] = FoxHuntExitReason.GrappleDecision,
        };

        private static IEnumerable<MethodBase> TargetMethods() => Reasons.Keys;

        private static void Prefix(Scp953FoxHuntAbility __instance, out bool __state) => __state = __instance.IsHunting.TargetState;

        private static void Postfix(Scp953FoxHuntAbility __instance, MethodBase __originalMethod, bool __state)
        {
            if (!__state || __instance.IsHunting.TargetState)
                return;

            Player player = Player.Get(__instance.Owner);
            FoxHuntExitReason reason = Reasons[__originalMethod];

            if (__instance.IsHunting.FullyFalse)
                Handlers.Scp953.OnEndedFoxHunt(new EndedFoxHuntEventArgs(player, reason));
            else
                player.Role.As<Scp953Role>().PendingFoxHuntExitReason = reason;
        }
    }
}