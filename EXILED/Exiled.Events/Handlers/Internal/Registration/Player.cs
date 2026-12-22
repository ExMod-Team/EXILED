// -----------------------------------------------------------------------
// <copyright file="Player.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Handlers.Internal.Registration
{
    using Exiled.API.Features.Hazards;

    using LabApi.Events.Handlers;

    /// <summary>
    /// Registers the <see cref="Handlers.Player"/> methods for events and callbacks.
    /// </summary>
    internal static class Player
    {
        /// <summary>
        /// Subscribes the player handlers.
        /// </summary>
        public static void Register()
        {
            MetalGate.PlayerAlarmRequested = Handlers.Player.OnPlayerAlarmRequested;

            InventorySystem.InventoryExtensions.OnItemAdded += Handlers.Player.OnItemAdded;
            InventorySystem.InventoryExtensions.OnItemRemoved += Handlers.Player.OnItemRemoved;

            PlayerEvents.ReloadingWeapon += Handlers.Player.OnReloadingWeapon;
            PlayerEvents.ReloadedWeapon += Handlers.Player.OnReloadedWeapon;
            PlayerEvents.UnloadingWeapon += Handlers.Player.OnUnloadingWeapon;
            PlayerEvents.UnloadedWeapon += Handlers.Player.OnUnloadedWeapon;
            PlayerEvents.SendingHitmarker += Handlers.Player.OnShowingHitMarker;
            PlayerEvents.FlippingCoin += Handlers.Player.OnFlippingCoin;
            PlayerEvents.UnlockingWarheadButton += Handlers.Player.OnActivatingWarheadPanel;
            PlayerEvents.GroupChanging += Handlers.Player.OnChangingGroup;
            PlayerEvents.UsingRadio += Handlers.Player.OnUsingRadioBattery;
            PlayerEvents.TogglingFlashlight += Handlers.Player.OnTogglingFlashlight;
            PlayerEvents.AimedWeapon += Handlers.Player.OnAimingDownSight;
            PlayerEvents.TogglingWeaponFlashlight += Handlers.Player.OnTogglingWeaponFlashlight;
            ServerEvents.SendingAdminChat += Handlers.Player.OnSendingAdminChatMessage;
            PlayerEvents.ToggledDisruptorFiringMode += Handlers.Player.OnChangingDisruptorMode;
            PlayerEvents.ChangingNickname += Handlers.Player.OnChangingNickname;
            PlayerEvents.RoomChanged += Handlers.Player.OnRoomChanged;
            PlayerEvents.MovementStateChanged += Handlers.Player.OnChangingMoveState;
            PlayerEvents.ChangedSpectator += Handlers.Player.OnChangingSpectatedPlayer;
            PlayerEvents.UsingIntercom += Handlers.Player.OnIntercomSpeaking;
            PlayerEvents.EnteringHazard += Handlers.Player.OnEnteringEnvironmentalHazard;
            PlayerEvents.LeavingHazard += Handlers.Player.OnExitingEnvironmentalHazard;
            PlayerEvents.Hurting += Handlers.Player.OnHurting;
            PlayerEvents.Dying += Handlers.Player.OnDying;
            PlayerEvents.Spawning += Handlers.Player.OnSpawning;
            PlayerEvents.SpawnedRagdoll += Handlers.Player.OnSpawnedRagdoll;
            PlayerEvents.DroppingItem += Handlers.Player.OnDroppingItem;
            PlayerEvents.DroppedItem += Handlers.Player.OnDroppedItem;
            PlayerEvents.UsedItem += Handlers.Player.OnUsedItem;
            PlayerEvents.ActivatingGenerator += Handlers.Player.OnActivatingGenerator;
            PlayerEvents.ClosingGenerator += Handlers.Player.OnClosingGenerator;
            PlayerEvents.OpeningGenerator += Handlers.Player.OnOpeningGenerator;
            PlayerEvents.DeactivatingGenerator += Handlers.Player.OnStoppingGenerator;
            PlayerEvents.UnlockingGenerator += Handlers.Player.OnUnlockingGenerator;
            PlayerEvents.OpeningGenerator += Handlers.Player.OnOpeningEmergencyGenerator;
            PlayerEvents.ClosingGenerator += Handlers.Player.OnClosingEmergencyGenerator;
            PlayerEvents.ActivatingGenerator += Handlers.Player.OnActivatingEmergencyGenerator;
            PlayerEvents.DeactivatingGenerator += Handlers.Player.OnStoppingEmergencyGenerator;
            PlayerEvents.UsingItem += Handlers.Player.OnUsingItem;
            PlayerEvents.CancellingUsingItem += Handlers.Player.OnCancellingItemUse;
            PlayerEvents.CancelledUsingItem += Handlers.Player.OnCancelledItemUse;
            PlayerEvents.ItemUsageEffectsApplying += Handlers.Player.OnUsingItemCompleted;
            PlayerEvents.PickingUpItem += Handlers.Player.OnPickingUpItem;
            PlayerEvents.PickingUpAmmo += Handlers.Player.OnPickingUpAmmo;
            PlayerEvents.PickingUpArmor += Handlers.Player.OnPickingUpArmor;
            PlayerEvents.PickingUpScp330 += Handlers.Player.OnPickingUpScp330;
            PlayerEvents.LeavingPocketDimension += Handlers.Player.OnFailingEscapePocketDimension;
            PlayerEvents.StayingInHazard += Handlers.Player.OnStayingOnEnvironmentalHazard;
            PlayerEvents.ChangingRadioRange += Handlers.Player.OnChangingRadioPreset;
            PlayerEvents.Escaping += Handlers.Player.OnEscaping;
            PlayerEvents.Escaped += Handlers.Player.OnEscaped;
            PlayerEvents.Cuffing += Handlers.Player.OnHandcuffing;
            PlayerEvents.Uncuffing += Handlers.Player.OnRemovingHandcuffs;
            PlayerEvents.Uncuffed += Handlers.Player.OnRemovedHandcuffs;
            PlayerEvents.InteractingLocker += Handlers.Player.OnInteractingLocker;
            PlayerEvents.TogglingNoclip += Handlers.Player.OnTogglingNoClip;
            PlayerEvents.TogglingRadio += Handlers.Player.OnTogglingRadio;
            PlayerEvents.ReceivingVoiceMessage += Handlers.Player.OnReceivingVoiceMessage;
            PlayerEvents.SendingVoiceMessage += Handlers.Player.OnVoiceChatting;
        }

        /// <summary>
        /// Unsubscribes the player handlers.
        /// </summary>
        public static void Unregister()
        {
            MetalGate.PlayerAlarmRequested = null;

            InventorySystem.InventoryExtensions.OnItemAdded -= Handlers.Player.OnItemAdded;
            InventorySystem.InventoryExtensions.OnItemRemoved -= Handlers.Player.OnItemRemoved;

            PlayerEvents.ReloadingWeapon -= Handlers.Player.OnReloadingWeapon;
            PlayerEvents.ReloadedWeapon -= Handlers.Player.OnReloadedWeapon;
            PlayerEvents.UnloadingWeapon -= Handlers.Player.OnUnloadingWeapon;
            PlayerEvents.UnloadedWeapon -= Handlers.Player.OnUnloadedWeapon;
            PlayerEvents.SendingHitmarker -= Handlers.Player.OnShowingHitMarker;
            PlayerEvents.FlippingCoin -= Handlers.Player.OnFlippingCoin;
            PlayerEvents.UnlockingWarheadButton -= Handlers.Player.OnActivatingWarheadPanel;
            PlayerEvents.GroupChanging -= Handlers.Player.OnChangingGroup;
            PlayerEvents.UsingRadio -= Handlers.Player.OnUsingRadioBattery;
            PlayerEvents.TogglingFlashlight -= Handlers.Player.OnTogglingFlashlight;
            PlayerEvents.AimedWeapon -= Handlers.Player.OnAimingDownSight;
            PlayerEvents.TogglingWeaponFlashlight -= Handlers.Player.OnTogglingWeaponFlashlight;
            ServerEvents.SendingAdminChat -= Handlers.Player.OnSendingAdminChatMessage;
            PlayerEvents.ToggledDisruptorFiringMode -= Handlers.Player.OnChangingDisruptorMode;
            PlayerEvents.ChangingNickname -= Handlers.Player.OnChangingNickname;
            PlayerEvents.RoomChanged -= Handlers.Player.OnRoomChanged;
            PlayerEvents.MovementStateChanged -= Handlers.Player.OnChangingMoveState;
            PlayerEvents.ChangedSpectator -= Handlers.Player.OnChangingSpectatedPlayer;
            PlayerEvents.UsingIntercom -= Handlers.Player.OnIntercomSpeaking;
            PlayerEvents.EnteringHazard -= Handlers.Player.OnEnteringEnvironmentalHazard;
            PlayerEvents.LeavingHazard -= Handlers.Player.OnExitingEnvironmentalHazard;
            PlayerEvents.Hurting -= Handlers.Player.OnHurting;
            PlayerEvents.Dying -= Handlers.Player.OnDying;
            PlayerEvents.Spawning -= Handlers.Player.OnSpawning;
            PlayerEvents.SpawnedRagdoll -= Handlers.Player.OnSpawnedRagdoll;
            PlayerEvents.DroppingItem -= Handlers.Player.OnDroppingItem;
            PlayerEvents.DroppedItem -= Handlers.Player.OnDroppedItem;
            PlayerEvents.UsedItem -= Handlers.Player.OnUsedItem;
            PlayerEvents.ActivatingGenerator -= Handlers.Player.OnActivatingGenerator;
            PlayerEvents.ClosingGenerator -= Handlers.Player.OnClosingGenerator;
            PlayerEvents.OpeningGenerator -= Handlers.Player.OnOpeningGenerator;
            PlayerEvents.DeactivatingGenerator -= Handlers.Player.OnStoppingGenerator;
            PlayerEvents.UnlockingGenerator -= Handlers.Player.OnUnlockingGenerator;
            PlayerEvents.OpeningGenerator -= Handlers.Player.OnOpeningEmergencyGenerator;
            PlayerEvents.ClosingGenerator -= Handlers.Player.OnClosingEmergencyGenerator;
            PlayerEvents.ActivatingGenerator -= Handlers.Player.OnActivatingEmergencyGenerator;
            PlayerEvents.DeactivatingGenerator -= Handlers.Player.OnStoppingEmergencyGenerator;
            PlayerEvents.UsingItem -= Handlers.Player.OnUsingItem;
            PlayerEvents.CancellingUsingItem -= Handlers.Player.OnCancellingItemUse;
            PlayerEvents.CancelledUsingItem -= Handlers.Player.OnCancelledItemUse;
            PlayerEvents.ItemUsageEffectsApplying -= Handlers.Player.OnUsingItemCompleted;
            PlayerEvents.PickingUpItem -= Handlers.Player.OnPickingUpItem;
            PlayerEvents.PickingUpAmmo -= Handlers.Player.OnPickingUpAmmo;
            PlayerEvents.PickingUpArmor -= Handlers.Player.OnPickingUpArmor;
            PlayerEvents.PickingUpScp330 -= Handlers.Player.OnPickingUpScp330;
            PlayerEvents.LeavingPocketDimension -= Handlers.Player.OnFailingEscapePocketDimension;
            PlayerEvents.StayingInHazard -= Handlers.Player.OnStayingOnEnvironmentalHazard;
            PlayerEvents.ChangingRadioRange -= Handlers.Player.OnChangingRadioPreset;
            PlayerEvents.Escaping -= Handlers.Player.OnEscaping;
            PlayerEvents.Escaped -= Handlers.Player.OnEscaped;
            PlayerEvents.Cuffing -= Handlers.Player.OnHandcuffing;
            PlayerEvents.Uncuffing -= Handlers.Player.OnRemovingHandcuffs;
            PlayerEvents.Uncuffed -= Handlers.Player.OnRemovedHandcuffs;
            PlayerEvents.InteractingLocker -= Handlers.Player.OnInteractingLocker;
            PlayerEvents.TogglingNoclip -= Handlers.Player.OnTogglingNoClip;
            PlayerEvents.TogglingRadio -= Handlers.Player.OnTogglingRadio;
            PlayerEvents.ReceivingVoiceMessage -= Handlers.Player.OnReceivingVoiceMessage;
            PlayerEvents.SendingVoiceMessage -= Handlers.Player.OnVoiceChatting;
        }
    }
}