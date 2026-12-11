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
            LabApi.Events.Handlers.PlayerEvents.UnlockingWarheadButton += Handlers.Player.OnActivatingWarheadPanel;
            LabApi.Events.Handlers.PlayerEvents.GroupChanging += Handlers.Player.OnChangingGroup;
            LabApi.Events.Handlers.PlayerEvents.UsingRadio += Handlers.Player.OnUsingRadioBattery;
            LabApi.Events.Handlers.PlayerEvents.TogglingFlashlight += Handlers.Player.OnTogglingFlashlight;
            LabApi.Events.Handlers.PlayerEvents.AimedWeapon += Handlers.Player.OnAimingDownSight;
            LabApi.Events.Handlers.PlayerEvents.TogglingWeaponFlashlight += Handlers.Player.OnTogglingWeaponFlashlight;
            LabApi.Events.Handlers.ServerEvents.SendingAdminChat += Handlers.Player.OnSendingAdminChatMessage;
            LabApi.Events.Handlers.PlayerEvents.ToggledDisruptorFiringMode += Handlers.Player.OnChangingDisruptorMode;
            LabApi.Events.Handlers.PlayerEvents.ChangingNickname += Handlers.Player.OnChangingNickname;
            LabApi.Events.Handlers.PlayerEvents.RoomChanged += Handlers.Player.OnRoomChanged;
            LabApi.Events.Handlers.PlayerEvents.MovementStateChanged += Handlers.Player.OnChangingMoveState;
            LabApi.Events.Handlers.PlayerEvents.ChangedSpectator += Handlers.Player.OnChangingSpectatedPlayer;
            LabApi.Events.Handlers.PlayerEvents.UsingIntercom += Handlers.Player.OnIntercomSpeaking;
            LabApi.Events.Handlers.PlayerEvents.EnteringHazard += Handlers.Player.OnEnteringEnvironmentalHazard;
            LabApi.Events.Handlers.PlayerEvents.LeavingHazard += Handlers.Player.OnExitingEnvironmentalHazard;
            LabApi.Events.Handlers.PlayerEvents.Hurting += Handlers.Player.OnHurting;
            LabApi.Events.Handlers.PlayerEvents.Dying += Handlers.Player.OnDying;
            LabApi.Events.Handlers.PlayerEvents.Spawning += Handlers.Player.OnSpawning;
            LabApi.Events.Handlers.PlayerEvents.SpawnedRagdoll += Handlers.Player.OnSpawnedRagdoll;
            LabApi.Events.Handlers.PlayerEvents.DroppingItem += Handlers.Player.OnDroppingItem;
            LabApi.Events.Handlers.PlayerEvents.DroppedItem += Handlers.Player.OnDroppedItem;
            LabApi.Events.Handlers.PlayerEvents.UsedItem += Handlers.Player.OnUsedItem;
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
            LabApi.Events.Handlers.PlayerEvents.UnlockingWarheadButton -= Handlers.Player.OnActivatingWarheadPanel;
            LabApi.Events.Handlers.PlayerEvents.GroupChanging -= Handlers.Player.OnChangingGroup;
            LabApi.Events.Handlers.PlayerEvents.UsingRadio -= Handlers.Player.OnUsingRadioBattery;
            LabApi.Events.Handlers.PlayerEvents.TogglingFlashlight -= Handlers.Player.OnTogglingFlashlight;
            LabApi.Events.Handlers.PlayerEvents.AimedWeapon -= Handlers.Player.OnAimingDownSight;
            LabApi.Events.Handlers.PlayerEvents.TogglingWeaponFlashlight -= Handlers.Player.OnTogglingWeaponFlashlight;
            LabApi.Events.Handlers.ServerEvents.SendingAdminChat -= Handlers.Player.OnSendingAdminChatMessage;
            LabApi.Events.Handlers.PlayerEvents.ToggledDisruptorFiringMode -= Handlers.Player.OnChangingDisruptorMode;
            LabApi.Events.Handlers.PlayerEvents.ChangingNickname -= Handlers.Player.OnChangingNickname;
            LabApi.Events.Handlers.PlayerEvents.RoomChanged -= Handlers.Player.OnRoomChanged;
            LabApi.Events.Handlers.PlayerEvents.MovementStateChanged -= Handlers.Player.OnChangingMoveState;
            LabApi.Events.Handlers.PlayerEvents.ChangedSpectator -= Handlers.Player.OnChangingSpectatedPlayer;
            LabApi.Events.Handlers.PlayerEvents.UsingIntercom -= Handlers.Player.OnIntercomSpeaking;
            LabApi.Events.Handlers.PlayerEvents.EnteringHazard -= Handlers.Player.OnEnteringEnvironmentalHazard;
            LabApi.Events.Handlers.PlayerEvents.LeavingHazard -= Handlers.Player.OnExitingEnvironmentalHazard;
            LabApi.Events.Handlers.PlayerEvents.Hurting -= Handlers.Player.OnHurting;
            LabApi.Events.Handlers.PlayerEvents.Dying -= Handlers.Player.OnDying;
            LabApi.Events.Handlers.PlayerEvents.Spawning -= Handlers.Player.OnSpawning;
            LabApi.Events.Handlers.PlayerEvents.SpawnedRagdoll -= Handlers.Player.OnSpawnedRagdoll;
            LabApi.Events.Handlers.PlayerEvents.DroppingItem -= Handlers.Player.OnDroppingItem;
            LabApi.Events.Handlers.PlayerEvents.DroppedItem -= Handlers.Player.OnDroppedItem;
            LabApi.Events.Handlers.PlayerEvents.UsedItem -= Handlers.Player.OnUsedItem;
        }
    }
}