// -----------------------------------------------------------------------
// <copyright file="EndingFoxHunt.cs" company="ExMod Team">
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

    /// <summary>
    /// Tracks the reason for leaving Fox Hunt and raises <see cref="Handlers.Scp953.EndingFoxHunt"/>.
    /// </summary>
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.EndingFoxHunt))]
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.EndedFoxHunt))]
    [HarmonyPatch]
    internal static class EndingFoxHunt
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

            EndingFoxHuntEventArgs ev = new(Player.Get(__instance.Owner), Reasons[__originalMethod]);
            Handlers.Scp953.OnEndingFoxHunt(ev);

            if (!Handlers.Scp953.EndedFoxHunt.Patched)
                return;

            if (__instance.IsHunting.FullyFalse)
                Handlers.Scp953.OnEndedFoxHunt(new EndedFoxHuntEventArgs(ev.Player, ev.Reason));
            else
                ev.Scp953.PendingFoxHuntExitReason = ev.Reason;
        }
    }
}