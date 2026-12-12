// -----------------------------------------------------------------------
// <copyright file="ServerHubMicroHidFix.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Fixes
{
#pragma warning disable SA1313
    using Exiled.API.Features.Items;

    using HarmonyLib;

    using InventorySystem.Items;
    using InventorySystem.Items.Autosync;
    using InventorySystem.Items.MicroHID.Modules;

    /// <summary>
    /// Patches <see cref="CycleSyncModule.Update()"/> to fix phantom <see cref="MicroHid"/> for <see cref="Item.Create(ItemType, API.Features.Player)"/>.
    /// </summary>
    [HarmonyPatch(typeof(CycleSyncModule), nameof(CycleSyncModule.Update))]
    internal static class ServerHubMicroHidFix
    {
        private static bool Prefix(CycleSyncModule __instance)
        {
            return __instance.MicroHid.InstantiationStatus == AutosyncInstantiationStatus.InventoryInstance;
        }
    }
}