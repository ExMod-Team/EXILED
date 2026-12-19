// -----------------------------------------------------------------------
// <copyright file="AddingOutline.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

#pragma warning disable SA1313 // Parameter names should begin with lower-case letter

namespace Exiled.Events.Patches.Events.Outlines
{
    using Effects.Outlines;

    using Exiled.API.Features;
    using Exiled.API.Features.Pickups;
    using Exiled.Events.Attributes;
    using Exiled.Events.EventArgs.Interfaces;
    using Exiled.Events.EventArgs.Item;
    using Exiled.Events.EventArgs.Player;

    using HarmonyLib;

    using InventorySystem.Items.Pickups;

    /// <summary>
    /// Patches <see cref="OutlineEffectController.AddLocalOutlineEffect"/> to raise player and pickup outline events.
    /// </summary>
    [EventPatch(typeof(Handlers.Player), nameof(Handlers.Player.ReceivingOutline))]
    [EventPatch(typeof(Handlers.Player), nameof(Handlers.Player.ReceivedOutline))]
    [EventPatch(typeof(Handlers.Item), nameof(Handlers.Item.AddingPickupOutline))]
    [EventPatch(typeof(Handlers.Item), nameof(Handlers.Item.AddedPickupOutline))]
    [HarmonyPatch(typeof(OutlineEffectController), nameof(OutlineEffectController.AddLocalOutlineEffect))]
    internal static class AddingOutline
    {
        private static bool Prefix(OutlineEffectController __instance, OutlineEffect outlineEffect, out IDeniableEvent __state)
        {
            __state = null;

            if (__instance.Target is ReferenceHub hub && Player.TryGet(hub, out Player player))
            {
                ReceivingOutlineEventArgs ev = new(player, outlineEffect);
                Handlers.Player.OnReceivingOutline(ev);
                __state = ev;
            }
            else if (__instance.TryGetComponent(out ItemPickupBase pickup))
            {
                AddingPickupOutlineEventArgs ev = new(Pickup.Get(pickup), outlineEffect);
                Handlers.Item.OnAddingPickupOutline(ev);
                __state = ev;
            }

            return __state?.IsAllowed ?? true;
        }

        private static void Postfix(bool __runOriginal, IDeniableEvent __state)
        {
            if (!__runOriginal)
                return;

            if (__state is ReceivingOutlineEventArgs player)
                Handlers.Player.OnReceivedOutline(new(player.Player, player.Effect));
            else if (__state is AddingPickupOutlineEventArgs pickup)
                Handlers.Item.OnAddedPickupOutline(new(pickup.Pickup, pickup.Effect));
        }
    }
}