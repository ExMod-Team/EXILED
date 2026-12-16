// -----------------------------------------------------------------------
// <copyright file="TriggeringMetalGate.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

#pragma warning disable SA1313 // Parameter names should begin with lower-case letter

namespace Exiled.Events.Patches.Events.Player
{
    using Exiled.API.Features;
    using Exiled.API.Features.Hazards;
    using Exiled.API.Features.Pickups;
    using Exiled.Events.Attributes;
    using Exiled.Events.EventArgs.Item;
    using Exiled.Events.EventArgs.Player;

    using HarmonyLib;

    using Hazards;

    using InventorySystem.Items.Pickups;

    using Mirror;

    /// <summary>
    /// Patches <see cref="MetalGateHazard.ServerActivateAlarm"/> to add
    /// <see cref="Handlers.Player.TriggeringMetalGate"/> and <see cref="Handlers.Item.PickupTriggeringMetalGate"/>.
    /// </summary>
    [EventPatch(typeof(Handlers.Player), nameof(Handlers.Player.TriggeringMetalGate))]
    [EventPatch(typeof(Handlers.Item), nameof(Handlers.Item.PickupTriggeringMetalGate))]
    [HarmonyPatch(typeof(MetalGateHazard), nameof(MetalGateHazard.ServerActivateAlarm))]
    internal static class TriggeringMetalGate
    {
        private static bool Prefix(MetalGateHazard __instance, object triggeredBy)
        {
            if (!NetworkServer.active)
                return true;

            if (triggeredBy is ReferenceHub hub)
            {
                TriggeringMetalGateEventArgs ev = new(Player.Get(hub), MetalGate.Get(__instance));
                Handlers.Player.OnTriggeringMetalGate(ev);
                return ev.IsAllowed;
            }

            if (triggeredBy is ItemPickupBase pickup)
            {
                PickupTriggeringMetalGateEventArgs ev = new(Pickup.Get(pickup), MetalGate.Get(__instance));
                Handlers.Item.OnPickupTriggeringMetalGate(ev);
                return ev.IsAllowed;
            }

            return true;
        }
    }
}