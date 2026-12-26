// -----------------------------------------------------------------------
// <copyright file="DecidingGrapple.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Events.Scp953
{
#pragma warning disable SA1313

    using Exiled.API.Enums;
    using Exiled.API.Features;
    using Exiled.Events.Attributes;
    using Exiled.Events.EventArgs.Scp953;

    using HarmonyLib;

    using PlayerRoles.PlayableScps.Scp953;

    using GrappleDecision = PlayerRoles.PlayableScps.Scp953.Scp953GrappleHandler.GrappleDecision;
    using Scp953Role = API.Features.Roles.Scp953Role;

    /// <summary>
    /// Patches <see cref="Scp953GrappleHandler.ServerProcessDecision"/> to raise <see cref="Handlers.Scp953.DecidingGrapple"/>.
    /// </summary>
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.DecidingGrapple))]
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.GainingEssence))]
    [HarmonyPatch(typeof(Scp953GrappleHandler), nameof(Scp953GrappleHandler.ServerProcessDecision))]
    internal static class DecidingGrapple
    {
        private static void Prefix(Scp953GrappleHandler __instance, ref GrappleDecision decision, out (Scp953Role Role, EssenceGainReason Reason) __state)
        {
            __state = default;
            if (__instance._pounce.State != Scp953PounceState.LandGrapple ||
                (__instance._grappleDecision != GrappleDecision.NotDecidedYet && !__instance.Role.IsControllable))
                return;

            if (decision is not (GrappleDecision.Kill or GrappleDecision.Disguise))
                return;

            DecidingGrappleEventArgs ev = new(Player.Get(__instance.Owner), Player.Get(__instance._grappledPlayerFootprint), decision);
            Handlers.Scp953.OnDecidingGrapple(ev);

            decision = ev.Decision;
            if (decision == GrappleDecision.Kill)
            {
                __state = (ev.Scp953, ev.Scp953.NextEssenceGainReason);
                ev.Scp953.NextEssenceGainReason = EssenceGainReason.GrappleKill;
            }
        }

        private static void Postfix((Scp953Role Role, EssenceGainReason Reason) __state) => __state.Role?.NextEssenceGainReason = __state.Reason;
    }
}