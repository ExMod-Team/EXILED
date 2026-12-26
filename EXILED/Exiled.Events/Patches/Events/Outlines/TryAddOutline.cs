// -----------------------------------------------------------------------
// <copyright file="TryAddOutline.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

#pragma warning disable SA1313 // Parameter names should begin with lower-case letter

namespace Exiled.Events.Patches.Events.Outlines
{
    using System.Linq;

    using Effects.Outlines;

    using Exiled.Events.Attributes;

    using HarmonyLib;

    using InventorySystem.Items.Pickups;

    using PlayerRoles.FirstPersonControl;

    /// <summary>
    /// Patches <see cref="OutlineEffectExtensions"/> to report cancelled outline additions to the caller.
    /// </summary>
    [EventPatch(typeof(Handlers.Player), nameof(Handlers.Player.ReceivingOutline))]
    [EventPatch(typeof(Handlers.Item), nameof(Handlers.Item.AddingPickupOutline))]
    [HarmonyPatch(typeof(OutlineEffectExtensions))]
    internal static class TryAddOutline
    {
        [HarmonyPatch(nameof(OutlineEffectExtensions.TryAddOutlineEffect), typeof(ReferenceHub), typeof(OutlineEffect))]
        [HarmonyPostfix]
        private static void OnPlayer(ReferenceHub hub, OutlineEffect effect, ref bool __result)
        {
            if (__result)
                __result = hub.roleManager.CurrentRole is IFpcRole role && role.FpcModule.CharacterModelInstance.OutlineController.AllAvailableOutlines.Contains(effect);
        }

        [HarmonyPatch(nameof(OutlineEffectExtensions.TryAddOutlineEffect), typeof(ItemPickupBase), typeof(OutlineEffect))]
        [HarmonyPostfix]
        private static void OnPickup(ItemPickupBase pickup, OutlineEffect effect, ref bool __result)
        {
            if (__result)
                __result = pickup.OutlineController.AllAvailableOutlines.Contains(effect);
        }
    }
}