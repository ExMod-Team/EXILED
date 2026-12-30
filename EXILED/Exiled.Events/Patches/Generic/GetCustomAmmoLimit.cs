// -----------------------------------------------------------------------
// <copyright file="GetCustomAmmoLimit.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Generic
{
    using System;

    using Exiled.API.Extensions;
    using Exiled.API.Features;

    using HarmonyLib;

    using InventorySystem.Configs;
    using InventorySystem.Items;

    using UnityEngine;

    /// <summary>
    /// Patches the <see cref="InventoryLimits.GetAmmoLimit(ItemType, ReferenceHub)"/> delegate.
    /// Sync <see cref="Player.SetAmmoLimit(API.Enums.AmmoType, ushort)"/>.
    /// Changes <see cref="ushort.MaxValue"/> to <see cref="ushort.MinValue"/>.
    /// </summary>
    [HarmonyPatch(typeof(InventoryLimits), nameof(InventoryLimits.GetAmmoLimit), new Type[] { typeof(ItemType), typeof(ReferenceHub) })]
    internal static class GetCustomAmmoLimit
    {
#pragma warning disable SA1313
        private static void Postfix(ItemType ammoType, ReferenceHub player, ref ushort __result)
        {
            Player ply = Player.Get(player);
            if (!ply.CustomAmmoLimits.TryGetValue(ammoType.GetAmmoType(), out ushort limit))
                return;

            __result = (ushort)Mathf.Clamp(limit + __result - InventoryLimits.GetAmmoLimit(null, ammoType), ushort.MinValue, ushort.MaxValue);
        }
    }
}