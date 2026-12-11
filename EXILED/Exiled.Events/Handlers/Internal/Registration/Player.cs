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
            LabApi.Events.Handlers.PlayerEvents.ActivatingGenerator += Handlers.Player.OnActivatingGenerator;
            LabApi.Events.Handlers.PlayerEvents.ClosingGenerator += Handlers.Player.OnClosingGenerator;
            LabApi.Events.Handlers.PlayerEvents.OpeningGenerator += Handlers.Player.OnOpeningGenerator;
            LabApi.Events.Handlers.PlayerEvents.DeactivatingGenerator += Handlers.Player.OnStoppingGenerator;
            LabApi.Events.Handlers.PlayerEvents.UnlockingGenerator += Handlers.Player.OnUnlockingGenerator;
            LabApi.Events.Handlers.PlayerEvents.UsingItem += Handlers.Player.OnUsingItem;
            LabApi.Events.Handlers.PlayerEvents.CancellingUsingItem += Handlers.Player.OnCancellingItemUse;
            LabApi.Events.Handlers.PlayerEvents.CancelledUsingItem += Handlers.Player.OnCancelledItemUse;
            LabApi.Events.Handlers.PlayerEvents.ItemUsageEffectsApplying += Handlers.Player.OnUsingItemCompleted;
            LabApi.Events.Handlers.PlayerEvents.PickingUpItem += Handlers.Player.OnPickingUpItem;
            LabApi.Events.Handlers.PlayerEvents.PickingUpAmmo += Handlers.Player.OnPickingUpAmmo;
            LabApi.Events.Handlers.PlayerEvents.PickingUpArmor += Handlers.Player.OnPickingUpArmor;
            LabApi.Events.Handlers.PlayerEvents.PickingUpScp330 += Handlers.Player.OnPickingUpScp330;
            LabApi.Events.Handlers.PlayerEvents.LeavingPocketDimension += Handlers.Player.OnFailingEscapePocketDimension;
            LabApi.Events.Handlers.PlayerEvents.StayingInHazard += Handlers.Player.OnStayingOnEnvironmentalHazard;
            LabApi.Events.Handlers.PlayerEvents.ChangingRadioRange += Handlers.Player.OnChangingRadioPreset;
            LabApi.Events.Handlers.PlayerEvents.Escaping += Handlers.Player.OnEscaping;
            LabApi.Events.Handlers.PlayerEvents.Escaped += Handlers.Player.OnEscaped;
            LabApi.Events.Handlers.PlayerEvents.Cuffing += Handlers.Player.OnHandcuffing;
            LabApi.Events.Handlers.PlayerEvents.Uncuffing += Handlers.Player.OnRemovingHandcuffs;
            LabApi.Events.Handlers.PlayerEvents.Uncuffed += Handlers.Player.OnRemovedHandcuffs;
            LabApi.Events.Handlers.PlayerEvents.InteractingLocker += Handlers.Player.OnInteractingLocker;
            LabApi.Events.Handlers.PlayerEvents.TogglingNoclip += Handlers.Player.OnTogglingNoClip;
            LabApi.Events.Handlers.PlayerEvents.TogglingRadio += Handlers.Player.OnTogglingRadio;
            LabApi.Events.Handlers.PlayerEvents.ReceivingVoiceMessage += Handlers.Player.OnReceivingVoiceMessage;
            LabApi.Events.Handlers.PlayerEvents.SendingVoiceMessage += Handlers.Player.OnVoiceChatting;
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
            LabApi.Events.Handlers.PlayerEvents.ActivatingGenerator -= Handlers.Player.OnActivatingGenerator;
            LabApi.Events.Handlers.PlayerEvents.ClosingGenerator -= Handlers.Player.OnClosingGenerator;
            LabApi.Events.Handlers.PlayerEvents.OpeningGenerator -= Handlers.Player.OnOpeningGenerator;
            LabApi.Events.Handlers.PlayerEvents.DeactivatingGenerator -= Handlers.Player.OnStoppingGenerator;
            LabApi.Events.Handlers.PlayerEvents.UnlockingGenerator -= Handlers.Player.OnUnlockingGenerator;
            LabApi.Events.Handlers.PlayerEvents.UsingItem -= Handlers.Player.OnUsingItem;
            LabApi.Events.Handlers.PlayerEvents.CancellingUsingItem -= Handlers.Player.OnCancellingItemUse;
            LabApi.Events.Handlers.PlayerEvents.CancelledUsingItem -= Handlers.Player.OnCancelledItemUse;
            LabApi.Events.Handlers.PlayerEvents.ItemUsageEffectsApplying -= Handlers.Player.OnUsingItemCompleted;
            LabApi.Events.Handlers.PlayerEvents.PickingUpItem -= Handlers.Player.OnPickingUpItem;
            LabApi.Events.Handlers.PlayerEvents.PickingUpAmmo -= Handlers.Player.OnPickingUpAmmo;
            LabApi.Events.Handlers.PlayerEvents.PickingUpArmor -= Handlers.Player.OnPickingUpArmor;
            LabApi.Events.Handlers.PlayerEvents.PickingUpScp330 -= Handlers.Player.OnPickingUpScp330;
            LabApi.Events.Handlers.PlayerEvents.LeavingPocketDimension -= Handlers.Player.OnFailingEscapePocketDimension;
            LabApi.Events.Handlers.PlayerEvents.StayingInHazard -= Handlers.Player.OnStayingOnEnvironmentalHazard;
            LabApi.Events.Handlers.PlayerEvents.ChangingRadioRange -= Handlers.Player.OnChangingRadioPreset;
            LabApi.Events.Handlers.PlayerEvents.Escaping -= Handlers.Player.OnEscaping;
            LabApi.Events.Handlers.PlayerEvents.Escaped -= Handlers.Player.OnEscaped;
            LabApi.Events.Handlers.PlayerEvents.Cuffing -= Handlers.Player.OnHandcuffing;
            LabApi.Events.Handlers.PlayerEvents.Uncuffing -= Handlers.Player.OnRemovingHandcuffs;
            LabApi.Events.Handlers.PlayerEvents.Uncuffed -= Handlers.Player.OnRemovedHandcuffs;
            LabApi.Events.Handlers.PlayerEvents.InteractingLocker -= Handlers.Player.OnInteractingLocker;
            LabApi.Events.Handlers.PlayerEvents.TogglingNoclip -= Handlers.Player.OnTogglingNoClip;
            LabApi.Events.Handlers.PlayerEvents.TogglingRadio -= Handlers.Player.OnTogglingRadio;
            LabApi.Events.Handlers.PlayerEvents.ReceivingVoiceMessage -= Handlers.Player.OnReceivingVoiceMessage;
            LabApi.Events.Handlers.PlayerEvents.SendingVoiceMessage -= Handlers.Player.OnVoiceChatting;
        }
    }
}