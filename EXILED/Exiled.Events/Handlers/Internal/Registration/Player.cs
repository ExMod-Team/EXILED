// -----------------------------------------------------------------------
// <copyright file="Player.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Handlers.Internal.Registration
{
    /// <summary>
    /// Registers the <see cref="Handlers.Player"/> methods that are fed by LabAPI events and game delegates.
    /// </summary>
    internal static class Player
    {
        /// <summary>
        /// Subscribes the player handlers.
        /// </summary>
        public static void Register()
        {
            InventorySystem.InventoryExtensions.OnItemAdded += Handlers.Player.OnItemAdded;
            InventorySystem.InventoryExtensions.OnItemRemoved += Handlers.Player.OnItemRemoved;

            LabApi.Events.Handlers.PlayerEvents.ReloadingWeapon += Handlers.Player.OnReloadingWeapon;
            LabApi.Events.Handlers.PlayerEvents.ReloadedWeapon += Handlers.Player.OnReloadedWeapon;
            LabApi.Events.Handlers.PlayerEvents.UnloadingWeapon += Handlers.Player.OnUnloadingWeapon;
            LabApi.Events.Handlers.PlayerEvents.UnloadedWeapon += Handlers.Player.OnUnloadedWeapon;
            LabApi.Events.Handlers.PlayerEvents.SendingHitmarker += Handlers.Player.OnShowingHitMarker;
            LabApi.Events.Handlers.PlayerEvents.FlippingCoin += Handlers.Player.OnFlippingCoin;
        }

        /// <summary>
        /// Unsubscribes the player handlers.
        /// </summary>
        public static void Unregister()
        {
            InventorySystem.InventoryExtensions.OnItemAdded -= Handlers.Player.OnItemAdded;
            InventorySystem.InventoryExtensions.OnItemRemoved -= Handlers.Player.OnItemRemoved;

            LabApi.Events.Handlers.PlayerEvents.ReloadingWeapon -= Handlers.Player.OnReloadingWeapon;
            LabApi.Events.Handlers.PlayerEvents.ReloadedWeapon -= Handlers.Player.OnReloadedWeapon;
            LabApi.Events.Handlers.PlayerEvents.UnloadingWeapon -= Handlers.Player.OnUnloadingWeapon;
            LabApi.Events.Handlers.PlayerEvents.UnloadedWeapon -= Handlers.Player.OnUnloadedWeapon;
            LabApi.Events.Handlers.PlayerEvents.SendingHitmarker -= Handlers.Player.OnShowingHitMarker;
            LabApi.Events.Handlers.PlayerEvents.FlippingCoin -= Handlers.Player.OnFlippingCoin;
        }
    }
}