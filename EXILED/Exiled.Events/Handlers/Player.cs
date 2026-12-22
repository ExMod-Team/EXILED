// -----------------------------------------------------------------------
// <copyright file="Player.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Handlers
{
    using System;
    using System.Collections.Generic;

    using Exiled.API.Enums;
    using Exiled.API.Features.Items;

#pragma warning disable IDE0079
#pragma warning disable IDE0060
#pragma warning disable SA1623 // Property summary documentation should match accessors

    using Exiled.Events.EventArgs.Player;

    using Exiled.Events.Features;

    using Hazards;

    using InventorySystem.Items.Pickups;
    using InventorySystem.Items.Radio;
    using InventorySystem.Items.Usables;

    using LabApi.Events.Arguments.Interfaces;
    using LabApi.Events.Arguments.PlayerEvents;

    using MapGeneration.Distributors;

    using MEC;

    using PlayerRoles.FirstPersonControl;
    using PlayerRoles.Ragdolls;
    using PlayerRoles.Voice;

    using UnityEngine;

    using VoiceChat;

    /// <summary>
    /// Player related events.
    /// </summary>
    public class Player
    {
        private static readonly List<API.Features.Player> AffectedPlayersCache = new(32);

        private static API.Features.Roles.Role escapingRole;

        /// <summary>
        /// Invoked after a player triggers the attack as an SCP.
        /// </summary>
        public static Event<HitEventArgs> Hit { get; set; } = new();

        /// <summary>
        /// Invoked before a player is shown a hitmarker.
        /// </summary>
        public static Event<ShowingHitMarkerEventArgs> ShowingHitMarker { get; set; } = new();

        /// <summary>
        /// Invoked before authenticating a <see cref="API.Features.Player"/>.
        /// </summary>
        public static Event<PreAuthenticatingEventArgs> PreAuthenticating { get; set; } = new();

        /// <summary>
        /// Invoked before reserved slot is finalized for a <see cref="API.Features.Player"/>.
        /// </summary>
        public static Event<ReservedSlotsCheckEventArgs> ReservedSlot { get; set; } = new();

        /// <summary>
        /// Invoked before kicking a <see cref="API.Features.Player"/> from the server.
        /// </summary>
        public static Event<KickingEventArgs> Kicking { get; set; } = new();

        /// <summary>
        /// Invoked after a <see cref="API.Features.Player"/> has been kicked from the server.
        /// </summary>
        public static Event<KickedEventArgs> Kicked { get; set; } = new();

        /// <summary>
        /// Invoked before banning a <see cref="API.Features.Player"/> from the server.
        /// </summary>
        public static Event<BanningEventArgs> Banning { get; set; } = new();

        /// <summary>
        /// Invoked after a <see cref="API.Features.Player"/> has been banned from the server.
        /// </summary>
        public static Event<BannedEventArgs> Banned { get; set; } = new();

        /// <summary>
        /// Invoked before the driver changes the Chaos car settings.
        /// </summary>
        public static Event<ChangingChaosCarSettingsEventArgs> ChangingChaosCarSettings { get; set; } = new();

        /// <summary>
        /// Invoked after a <see cref="API.Features.Player"/> is changing danger state.
        /// </summary>
        public static Event<ChangingDangerStateEventArgs> ChangingDangerState { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/> earns an achievement.
        /// </summary>
        /// <remarks>
        /// Will not fire for certain client-side achievements.
        /// </remarks>
        public static Event<EarningAchievementEventArgs> EarningAchievement { get; set; } = new();

        /// <summary>
        /// Invoked before the player starts to use an <see cref="Usable"/>. In other words, it is invoked just before the animation starts.
        /// </summary>
        /// <remarks>
        /// Will be invoked even if the <see cref="Usable"/> is on cooldown.
        /// Candies are the only <see cref="Usable"/> that do not invoke this event.
        /// </remarks>
        public static Event<UsingItemEventArgs> UsingItem { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/> finishes using a <see cref="Usable"/>. In other words, it is invoked after the animation finishes but before the <see cref="Usable"/> is actually used.
        /// </summary>
        public static Event<UsingItemCompletedEventArgs> UsingItemCompleted { get; set; } = new();

        /// <summary>
        /// Invoked after a <see cref="API.Features.Player"/> uses an <see cref="Usable"/>.
        /// </summary>
        /// <remarks>
        /// Invoked after <see cref="UsingItem"/>, if a player's class has
        /// changed during their health increase, won't fire.
        /// </remarks>
        public static Event<UsedItemEventArgs> UsedItem { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/> consumes an <see cref="API.Features.Items.Consumable"/>. In other words, it is invoked before the consumable item logic are applied.
        /// </summary>
        public static Event<ConsumingItemEventArgs> ConsumingItem { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/> has stopped the use of a <see cref="Usable"/>.
        /// </summary>
        public static Event<CancellingItemUseEventArgs> CancellingItemUse { get; set; } = new();

        /// <summary>
        /// Invoked after a <see cref="API.Features.Player"/> has stopped the use of a <see cref="Usable"/>.
        /// </summary>
        public static Event<CancelledItemUseEventArgs> CancelledItemUse { get; set; } = new();

        /// <summary>
        /// Invoked after a <see cref="API.Features.Player"/>'s aspect ratio has changed.
        /// </summary>
        public static Event<ChangedRatioEventArgs> ChangedRatio { get; set; } = new();

        /// <summary>
        /// Invoked after a <see cref="API.Features.Player"/> interacted with something.
        /// </summary>
        public static Event<InteractedEventArgs> Interacted { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/> is saved from death by the Anti-SCP-207 effect.
        /// </summary>
        public static Event<SavingByAntiScp207EventArgs> SavingByAntiScp207 { get; set; } = new();

        /// <summary>
        /// Invoked before spawning a <see cref="API.Features.Player"/> <see cref="API.Features.Ragdoll"/>.
        /// </summary>
        public static Event<SpawningRagdollEventArgs> SpawningRagdoll { get; set; } = new();

        /// <summary>
        /// Invoked after spawning a <see cref="API.Features.Player"/> <see cref="API.Features.Ragdoll"/>.
        /// </summary>
        public static Event<SpawnedRagdollEventArgs> SpawnedRagdoll { get; set; } = new();

        /// <summary>
        /// Invoked before activating the warhead panel.
        /// </summary>
        public static Event<ActivatingWarheadPanelEventArgs> ActivatingWarheadPanel { get; set; } = new();

        /// <summary>
        /// Invoked before activating a workstation.
        /// </summary>
        public static Event<ActivatingWorkstationEventArgs> ActivatingWorkstation { get; set; } = new();

        /// <summary>
        /// Invoked before deactivating a workstation.
        /// </summary>
        public static Event<DeactivatingWorkstationEventArgs> DeactivatingWorkstation { get; set; } = new();

        /// <summary>
        /// Invoked after a <see cref="API.Features.Player"/> has joined the server.
        /// </summary>
        public static Event<JoinedEventArgs> Joined { get; set; } = new();

        /// <summary>
        /// Invoked after a <see cref="API.Features.Player"/> has been verified.
        /// </summary>
        public static Event<VerifiedEventArgs> Verified { get; set; } = new();

        /// <summary>
        /// Invoked after a <see cref="API.Features.Player"/> has left the server.
        /// </summary>
        public static Event<LeftEventArgs> Left { get; set; } = new();

        /// <summary>
        /// Invoked before destroying a <see cref="API.Features.Player"/>.
        /// </summary>
        public static Event<DestroyingEventArgs> Destroying { get; set; } = new();

        /// <summary>
        /// Invoked before hurting a <see cref="API.Features.Player"/>.
        /// </summary>
        public static Event<HurtingEventArgs> Hurting { get; set; } = new();

        /// <summary>
        /// Invoked after hurting a <see cref="API.Features.Player"/>.
        /// </summary>
        public static Event<HurtEventArgs> Hurt { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/> heals.
        /// </summary>
        public static Event<HealingEventArgs> Healing { get; set; } = new();

        /// <summary>
        /// Invoked after a <see cref="API.Features.Player"/> has healed.
        /// </summary>
        public static Event<HealedEventArgs> Healed { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/> dies.
        /// </summary>
        public static Event<DyingEventArgs> Dying { get; set; } = new();

        /// <summary>
        /// Invoked after a <see cref="API.Features.Player"/> died.
        /// </summary>
        public static Event<DiedEventArgs> Died { get; set; } = new();

        /// <summary>
        /// Invoked before changing a <see cref="API.Features.Player"/> role.
        /// </summary>
        /// <remarks>If <see cref="ChangingRoleEventArgs.IsAllowed"/> is set to <see langword="false"/> when Escape is <see langword="true"/>, tickets will still be given to the escapee's team even though they will 'fail' to escape. Use <see cref="Escaping"/> to block escapes instead.</remarks>
        public static Event<ChangingRoleEventArgs> ChangingRole { get; set; } = new();

        /// <summary>
        /// Invoked afer throwing an <see cref="Throwable"/>.
        /// </summary>
        public static Event<ThrownProjectileEventArgs> ThrownProjectile { get; set; } = new();

        /// <summary>
        /// Invoked before receving a throwing request an <see cref="Throwable"/>.
        /// </summary>
        public static Event<ThrowingRequestEventArgs> ThrowingRequest { get; set; } = new();

        /// <summary>
        /// Invoked before dropping an <see cref="API.Features.Items.Item"/>.
        /// </summary>
        public static Event<DroppingItemEventArgs> DroppingItem { get; set; } = new();

        /// <summary>
        /// Invoked after dropping an <see cref="API.Features.Items.Item"/>.
        /// </summary>
        public static Event<DroppedItemEventArgs> DroppedItem { get; set; } = new();

        /// <summary>
        /// Invoked before dropping a null <see cref="API.Features.Items.Item"/>.
        /// </summary>
        public static Event<DroppingNothingEventArgs> DroppingNothing { get; set; } = new();

        /// <summary>
        /// Invoked before playing an AudioLog.
        /// </summary>
        public static Event<PlayingAudioLogEventArgs> PlayingAudioLog { get; set; } = new();

        /// <summary>
        /// Invoked before picking up an <see cref="API.Features.Items.Item"/>.
        /// </summary>
        public static Event<PickingUpItemEventArgs> PickingUpItem { get; set; } = new();

        /// <summary>
        /// Invoked before handcuffing a <see cref="API.Features.Player"/>.
        /// </summary>
        public static Event<HandcuffingEventArgs> Handcuffing { get; set; } = new();

        /// <summary>
        /// Invoked before freeing a handcuffed <see cref="API.Features.Player"/>.
        /// </summary>
        public static Event<RemovingHandcuffsEventArgs> RemovingHandcuffs { get; set; } = new();

        /// <summary>
        /// Invoked after freeing a handcuffed <see cref="API.Features.Player"/>.
        /// </summary>
        public static Event<RemovedHandcuffsEventArgs> RemovedHandcuffs { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/> escapes.
        /// </summary>
        public static Event<EscapingEventArgs> Escaping { get; set; } = new();

        /// <summary>
        /// Invoked after a <see cref="API.Features.Player"/> escapes.
        /// </summary>
        public static Event<EscapedEventArgs> Escaped { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/> begins speaking to the intercom.
        /// </summary>
        public static Event<IntercomSpeakingEventArgs> IntercomSpeaking { get; set; } = new();

        /// <summary>
        /// Invoked after a <see cref="API.Features.Player"/> gets shot.
        /// </summary>
        public static Event<ShotEventArgs> Shot { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/> shoots a weapon.
        /// </summary>
        public static Event<ShootingEventArgs> Shooting { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/> sends a gun sound to nearby players.
        /// </summary>
        public static Event<SendingGunSoundEventArgs> SendingGunSound { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/> receives a gun sound.
        /// </summary>
        public static Event<ReceivingGunSoundEventArgs> ReceivingGunSound { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/> enters the pocket dimension.
        /// </summary>
        public static Event<EnteringPocketDimensionEventArgs> EnteringPocketDimension { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/> escapes the pocket dimension.
        /// </summary>
        public static Event<EscapingPocketDimensionEventArgs> EscapingPocketDimension { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/> fails to escape the pocket dimension.
        /// </summary>
        public static Event<FailingEscapePocketDimensionEventArgs> FailingEscapePocketDimension { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/> enters killer collision.
        /// </summary>
        public static Event<EnteringKillerCollisionEventArgs> EnteringKillerCollision { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/> reloads a weapon.
        /// </summary>
        public static Event<ReloadingWeaponEventArgs> ReloadingWeapon { get; set; } = new();

        /// <summary>
        /// Invoked after a <see cref="API.Features.Player"/> reloads a weapon.
        /// </summary>
        public static Event<ReloadedWeaponEventArgs> ReloadedWeapon { get; set; } = new();

        /// <summary>
        /// Invoked before spawning a <see cref="API.Features.Player"/>.
        /// </summary>
        public static Event<SpawningEventArgs> Spawning { get; set; } = new();

        /// <summary>
        /// Invoked after a <see cref="API.Features.Player"/> has spawned.
        /// </summary>
        public static Event<SpawnedEventArgs> Spawned { get; set; } = new();

        /// <summary>
        /// Invoked after a <see cref="API.Features.Player"/> held <see cref="API.Features.Items.Item"/> changes.
        /// </summary>
        public static Event<ChangedItemEventArgs> ChangedItem { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/> held <see cref="API.Features.Items.Item"/> changes.
        /// </summary>
        public static Event<ChangingItemEventArgs> ChangingItem { get; set; } = new();

        /// <summary>
        /// Invoked before changing a <see cref="API.Features.Player"/> group.
        /// </summary>
        public static Event<ChangingGroupEventArgs> ChangingGroup { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/> interacts with a door.
        /// </summary>
        /// <seealso cref="Item.KeycardInteracting"/>
        public static Event<InteractingDoorEventArgs> InteractingDoor { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/> interacts with an elevator.
        /// </summary>
        public static Event<InteractingElevatorEventArgs> InteractingElevator { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/> interacts with a locker.
        /// </summary>
        public static Event<InteractingLockerEventArgs> InteractingLocker { get; set; } = new();

        /// <summary>
        /// Invoked when a metal gate checks a player or an alarm is requested for that player.
        /// </summary>
        public static Event<TriggeringMetalGateEventArgs> TriggeringMetalGate { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/> triggers a tesla gate.
        /// </summary>
        public static Event<TriggeringTeslaEventArgs> TriggeringTesla { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/> unlocks a generator.
        /// </summary>
        public static Event<UnlockingGeneratorEventArgs> UnlockingGenerator { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/> opens a generator.
        /// </summary>
        public static Event<OpeningGeneratorEventArgs> OpeningGenerator { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/> closes a generator.
        /// </summary>
        public static Event<ClosingGeneratorEventArgs> ClosingGenerator { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/> turns on the generator by switching lever.
        /// </summary>
        public static Event<ActivatingGeneratorEventArgs> ActivatingGenerator { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/> turns off the generator by switching lever.
        /// </summary>
        public static Event<StoppingGeneratorEventArgs> StoppingGenerator { get; set; } = new();

        /// <summary>
        /// Invoked before a player opens an emergency generator panel.
        /// </summary>
        public static Event<OpeningEmergencyGeneratorEventArgs> OpeningEmergencyGenerator { get; set; } = new();

        /// <summary>
        /// Invoked before a player closes an emergency generator panel.
        /// </summary>
        public static Event<ClosingEmergencyGeneratorEventArgs> ClosingEmergencyGenerator { get; set; } = new();

        /// <summary>
        /// Invoked before a player starts an emergency generator with the lever.
        /// </summary>
        public static Event<ActivatingEmergencyGeneratorEventArgs> ActivatingEmergencyGenerator { get; set; } = new();

        /// <summary>
        /// Invoked before a player stops an emergency generator with the lever.
        /// </summary>
        public static Event<StoppingEmergencyGeneratorEventArgs> StoppingEmergencyGenerator { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/> receives a status effect.
        /// </summary>
        public static Event<ReceivingEffectEventArgs> ReceivingEffect { get; set; } = new();

        /// <summary>
        /// Invoked before muting a user.
        /// </summary>
        public static Event<IssuingMuteEventArgs> IssuingMute { get; set; } = new();

        /// <summary>
        /// Invoked before unmuting a user.
        /// </summary>
        public static Event<RevokingMuteEventArgs> RevokingMute { get; set; } = new();

        /// <summary>
        /// Invoked before a user's radio battery charge is changed.
        /// </summary>
        public static Event<UsingRadioBatteryEventArgs> UsingRadioBattery { get; set; } = new();

        /// <summary>
        /// Invoked before a user's radio preset is changed.
        /// </summary>
        public static Event<ChangingRadioPresetEventArgs> ChangingRadioPreset { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/> MicroHID state is changed.
        /// </summary>
        public static Event<ChangingMicroHIDStateEventArgs> ChangingMicroHIDState { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/> MicroHID energy is changed.
        /// </summary>
        public static Event<UsingMicroHIDEnergyEventArgs> UsingMicroHIDEnergy { get; set; } = new();

        /// <summary>
        /// Invoked before dropping ammo.
        /// </summary>
        public static Event<DroppingAmmoEventArgs> DroppingAmmo { get; set; } = new();

        /// <summary>
        /// Invoked after dropping ammo.
        /// </summary>
        public static Event<DroppedAmmoEventArgs> DroppedAmmo { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/> interacts with a shooting target.
        /// </summary>
        public static Event<InteractingShootingTargetEventArgs> InteractingShootingTarget { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/> damages a shooting target.
        /// </summary>
        public static Event<DamagingShootingTargetEventArgs> DamagingShootingTarget { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/> flips a coin.
        /// </summary>
        public static Event<FlippingCoinEventArgs> FlippingCoin { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/> toggles the flashlight.
        /// </summary>
        public static Event<TogglingFlashlightEventArgs> TogglingFlashlight { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/> unloads a weapon.
        /// </summary>
        public static Event<UnloadingWeaponEventArgs> UnloadingWeapon { get; set; } = new();

        /// <summary>
        /// Invoked after a <see cref="API.Features.Player"/> unloads a weapon.
        /// </summary>
        public static Event<UnloadedWeaponEventArgs> UnloadedWeapon { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/> triggers an aim action.
        /// </summary>
        public static Event<AimingDownSightEventArgs> AimingDownSight { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/> toggles the weapon's flashlight.
        /// </summary>
        public static Event<TogglingWeaponFlashlightEventArgs> TogglingWeaponFlashlight { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/> dryfires a weapon.
        /// </summary>
        public static Event<DryfiringWeaponEventArgs> DryfiringWeapon { get; set; } = new();

        /// <summary>
        /// Invoked after a <see cref="API.Features.Player"/> presses the voicechat key.
        /// </summary>
        public static Event<VoiceChattingEventArgs> VoiceChatting { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/> receives a voice message.
        /// </summary>
        public static Event<ReceivingVoiceMessageEventArgs> ReceivingVoiceMessage { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/> makes noise.
        /// </summary>
        public static Event<MakingNoiseEventArgs> MakingNoise { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/> jumps.
        /// </summary>
        public static Event<JumpingEventArgs> Jumping { get; set; } = new();

        /// <summary>
        /// Invoked after a <see cref="API.Features.Player"/> lands.
        /// </summary>
        public static Event<LandingEventArgs> Landing { get; set; } = new();

        /// <summary>
        /// Invoked after a <see cref="API.Features.Player"/> presses the transmission key.
        /// </summary>
        public static Event<TransmittingEventArgs> Transmitting { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/> changes move state.
        /// </summary>
        public static Event<ChangingMoveStateEventArgs> ChangingMoveState { get; set; } = new();

        /// <summary>
        /// Invoked after a <see cref="API.Features.Player"/> changed spectated player.
        /// </summary>
        public static Event<ChangingSpectatedPlayerEventArgs> ChangingSpectatedPlayer { get; set; } = new();

        /// <summary>
        /// Invoked when a <see cref="API.Features.Player"/> changes rooms.
        /// </summary>
        public static Event<RoomChangedEventArgs> RoomChanged { get; set; } = new();

        /// <summary>
        /// Invoked when a <see cref="API.Features.Player"/> changes zones.
        /// </summary>
        public static Event<ZoneChangedEventArgs> ZoneChanged { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/> toggles the NoClip mode.
        /// </summary>
        public static Event<TogglingNoClipEventArgs> TogglingNoClip { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/> toggles overwatch.
        /// </summary>
        public static Event<TogglingOverwatchEventArgs> TogglingOverwatch { get; set; } = new();

        /// <summary>
        /// Invoked before turning the <see cref="Radio" /> on/off.
        /// </summary>
        public static Event<TogglingRadioEventArgs> TogglingRadio { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/> searches a Pickup.
        /// </summary>
        public static Event<SearchingPickupEventArgs> SearchingPickup { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/> send a message in AdminChat.
        /// </summary>
        public static Event<SendingAdminChatMessageEventsArgs> SendingAdminChatMessage { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/> damage a Window.
        /// </summary>
        public static Event<DamagingWindowEventArgs> DamagingWindow { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/> damage a Door.
        /// </summary>
        public static Event<DamagingDoorEventArgs> DamagingDoor { get; set; } = new();

        /// <summary>
        /// Invoked after a <see cref="T:Exiled.API.Features.Player" /> has an item added to their inventory.
        /// </summary>
        public static Event<ItemAddedEventArgs> ItemAdded { get; set; } = new();

        /// <summary>
        /// Invoked after a <see cref="T:Exiled.API.Features.Player" /> has an item removed from their inventory.
        /// </summary>
        public static Event<ItemRemovedEventArgs> ItemRemoved { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/> enters in an environmental hazard.
        /// </summary>
        public static Event<EnteringEnvironmentalHazardEventArgs> EnteringEnvironmentalHazard { get; set; } = new();

        /// <summary>
        /// Invoked when a <see cref="API.Features.Player"/> stays on an environmental hazard.
        /// </summary>
        public static Event<StayingOnEnvironmentalHazardEventArgs> StayingOnEnvironmentalHazard { get; set; } = new();

        /// <summary>
        /// Invoked when a <see cref="API.Features.Player"/> exists from an environmental hazard.
        /// </summary>
        public static Event<ExitingEnvironmentalHazardEventArgs> ExitingEnvironmentalHazard { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/>'s nickname is changed.
        /// </summary>
        public static Event<ChangingNicknameEventArgs> ChangingNickname { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/> sends valid command.
        /// </summary>
        public static Event<SendingValidCommandEventArgs> SendingValidCommand { get; set; } = new();

        /// <summary>
        /// Invoked after a <see cref="API.Features.Player"/> sends valid command.
        /// </summary>
        public static Event<SentValidCommandEventArgs> SentValidCommand { get; set; } = new();

        /// <summary>
        /// Invoked before a player's emotion changed.
        /// </summary>
        public static Event<ChangingEmotionEventArgs> ChangingEmotion { get; set; } = new();

        /// <summary>
        /// Invoked after a player's emotion changed.
        /// </summary>
        public static Event<ChangedEmotionEventArgs> ChangedEmotion { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/>'s rotates the revolver.
        /// </summary>
        public static Event<RotatingRevolverEventArgs> RotatingRevolver { get; set; } = new();

        /// <summary>
        /// Invoked before disruptor's mode is changed.
        /// </summary>
        public static Event<ChangingDisruptorModeEventArgs> ChangingDisruptorMode { get; set; } = new();

        /// <summary>
        /// Invoked before the player explode with the micro HID.
        /// </summary>
        public static Event<ExplodingMicroHIDEventArgs> ExplodingMicroHID { get; set; } = new();

        /// <summary>
        /// Invoked before the micro HID opens a door.
        /// </summary>
        public static Event<MicroHIDOpeningDoorEventArgs> MicroHIDOpeningDoor { get; set; } = new();

        /// <summary>
        /// Invoked before player interacts with coffee cup.
        /// </summary>
        [Obsolete("Never available (for now).")]
        public static Event<DrinkingCoffeeEventArgs> DrinkingCoffee { get; set; } = new();

        /// <summary>
        /// Invoked before Emergency Release Button is pressed.
        /// </summary>
        public static Event<InteractingEmergencyButtonEventArgs> InteractingEmergencyButton { get; set; } = new();

        /// <summary>
        /// Invoked after transmission has ended.
        /// </summary>
        public static Event<Scp1576TransmissionEndedEventArgs> Scp1576TransmissionEnded { get; set; } = new();

        /// <summary>
        /// Invoked before new information about wearables is sent to clients.
        /// </summary>
        public static Event<ChangingWearablesEventArgs> ChangingWearables { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/> interacts with a phone.
        /// </summary>
        public static Event<InteractingPhoneEventArgs> InteractingPhone { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/>  through a phone.
        /// </summary>
        public static Event<TalkingPhoneEventArgs> TalkingPhone { get; set; } = new();

        /// <summary>
        /// Called before a player's emotion changed.
        /// </summary>
        /// <param name="ev">The <see cref="ChangingEmotionEventArgs"/> instance.</param>
        public static void OnChangingEmotion(ChangingEmotionEventArgs ev) => ChangingEmotion.InvokeSafely(ev);

        /// <summary>
        /// Called after a player's emotion changed.
        /// </summary>
        /// <param name="ev">The <see cref="ChangedEmotionEventArgs"/> instance.</param>
        public static void OnChangedEmotion(ChangedEmotionEventArgs ev) => ChangedEmotion.InvokeSafely(ev);

        /// <summary>
        /// Called before reserved slot is resolved for a <see cref="API.Features.Player"/>.
        /// </summary>
        /// <param name="ev">The <see cref="ReservedSlotsCheckEventArgs"/> instance.</param>
        public static void OnReservedSlot(ReservedSlotsCheckEventArgs ev) => ReservedSlot.InvokeSafely(ev);

        /// <summary>
        /// Called before kicking a <see cref="API.Features.Player"/> from the server.
        /// </summary>
        /// <param name="ev">The <see cref="KickingEventArgs"/> instance.</param>
        public static void OnKicking(KickingEventArgs ev) => Kicking.InvokeSafely(ev);

        /// <summary>
        /// Called after a <see cref="API.Features.Player"/> has been kicked from the server.
        /// </summary>
        /// <param name="ev">The <see cref="KickedEventArgs"/> instance.</param>
        public static void OnKicked(KickedEventArgs ev) => Kicked.InvokeSafely(ev);

        /// <summary>
        /// Called before banning a <see cref="API.Features.Player"/> from the server.
        /// </summary>
        /// <param name="ev">The <see cref="BanningEventArgs"/> instance.</param>
        public static void OnBanning(BanningEventArgs ev) => Banning.InvokeSafely(ev);

        /// <summary>
        /// Called before the driver changes the Chaos car settings.
        /// </summary>
        /// <param name="ev">The <see cref="ChangingChaosCarSettingsEventArgs"/> instance.</param>
        public static void OnChangingChaosCarSettings(ChangingChaosCarSettingsEventArgs ev) => ChangingChaosCarSettings.InvokeSafely(ev);

        /// <summary>
        /// Called before a player's danger state changes.
        /// </summary>
        /// <param name="ev">The <see cref="ChangingDangerStateEventArgs"/> instance.</param>
        public static void OnChangingDangerState(ChangingDangerStateEventArgs ev) => ChangingDangerState.InvokeSafely(ev);

        /// <summary>
        /// Called after a player has been banned from the server.
        /// </summary>
        /// <param name="ev">The <see cref="BannedEventArgs"/> instance.</param>
        public static void OnBanned(BannedEventArgs ev) => Banned.InvokeSafely(ev);

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/>  earns an achievement.
        /// </summary>
        /// <param name="ev">The <see cref="EarningAchievementEventArgs"/> instance.</param>
        public static void OnEarningAchievement(EarningAchievementEventArgs ev) => EarningAchievement.InvokeSafely(ev);

        /// <summary>
        /// Called before using a usable item.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerUsingItemEventArgs"/> instance.</param>
        public static void OnUsingItem(PlayerUsingItemEventArgs ev)
        {
            if (!UsingItem.Patched)
                return;

            UsingItemEventArgs exiledEv = new(ev.Player.ReferenceHub, ev.UsableItem.Base) { IsAllowed = ev.IsAllowed };
            UsingItem.InvokeSafely(exiledEv);

            ev.IsAllowed = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called before completed using of a usable item.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerItemUsageEffectsApplyingEventArgs"/> instance.</param>
        public static void OnUsingItemCompleted(PlayerItemUsageEffectsApplyingEventArgs ev)
        {
            if (!UsingItemCompleted.Patched || !ev.IsAllowed)
                return;

            UsableItem item = ev.UsableItem.Base;
            UsingItemCompletedEventArgs exiledEv = new(API.Features.Player.Get(ev.Player.ReferenceHub), item);
            UsingItemCompleted.InvokeSafely(exiledEv);

            if (exiledEv.IsAllowed)
                return;

            item.OnUsingCancelled();
            ev.Player.ReferenceHub.inventory.connectionToClient.Send(new StatusMessage(StatusMessage.StatusType.Cancel, item.ItemSerial));

            ev.ContinueProcess = false;
            ev.IsAllowed = false;
        }

        /// <summary>
        /// Called after a <see cref="API.Features.Player"/> used a <see cref="Usable"/> item.
        /// </summary>
        /// <param name="ev">The <see cref="UsedItemEventArgs"/> instance.</param>
        public static void OnUsedItem(UsedItemEventArgs ev) => UsedItem.InvokeSafely(ev);

        /// <summary>
        /// Called after a player used a <see cref="Usable"/> item.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerUsedItemEventArgs"/> instance.</param>
        public static void OnUsedItem(PlayerUsedItemEventArgs ev)
        {
            if (!UsedItem.Patched)
                return;

            UsedItem.InvokeSafely(new UsedItemEventArgs(ev.Player.ReferenceHub, ev.UsableItem.Base, false));
        }

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/> consumes a <see cref="API.Features.Items.Consumable"/> item.
        /// </summary>
        /// <param name="ev">The <see cref="ConsumingItemEventArgs"/> instance.</param>
        public static void OnConsumingItem(ConsumingItemEventArgs ev) => ConsumingItem.InvokeSafely(ev);

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/> has stopped the use of a <see cref="Usable"/> item.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerCancellingUsingItemEventArgs"/> instance.</param>
        public static void OnCancellingItemUse(PlayerCancellingUsingItemEventArgs ev)
        {
            if (!CancellingItemUse.Patched)
                return;

            CancellingItemUseEventArgs exiledEv = new(ev.Player.ReferenceHub, ev.UsableItem.Base) { IsAllowed = ev.IsAllowed };
            CancellingItemUse.InvokeSafely(exiledEv);

            ev.IsAllowed = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called after a <see cref="API.Features.Player"/> has stopped the use of a <see cref="Usable"/> item.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerCancelledUsingItemEventArgs"/> instance.</param>
        public static void OnCancelledItemUse(PlayerCancelledUsingItemEventArgs ev)
        {
            if (!CancelledItemUse.Patched)
                return;

            CancelledItemUse.InvokeSafely(new CancelledItemUseEventArgs(ev.Player.ReferenceHub, ev.UsableItem.Base));
        }

        /// <summary>
        /// Called after a <see cref="API.Features.Player"/>'s aspect ratio changes.
        /// </summary>
        /// <param name="ev">The <see cref="ChangedRatioEventArgs"/> instance.</param>
        public static void OnChangedRatio(ChangedRatioEventArgs ev) => ChangedRatio.InvokeSafely(ev);

        /// <summary>
        /// Called after a <see cref="API.Features.Player"/> interacted with something.
        /// </summary>
        /// <param name="ev">The <see cref="InteractedEventArgs"/> instance.</param>
        public static void OnInteracted(InteractedEventArgs ev) => Interacted.InvokeSafely(ev);

        /// <summary>
        /// Called before spawning a <see cref="API.Features.Player"/> ragdoll.
        /// </summary>
        /// <param name="ev">The <see cref="SpawningRagdollEventArgs"/> instance.</param>
        public static void OnSpawningRagdoll(SpawningRagdollEventArgs ev) => SpawningRagdoll.InvokeSafely(ev);

        /// <summary>
        /// Called after spawning a <see cref="API.Features.Player"/> ragdoll.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerSpawnedRagdollEventArgs"/> instance.</param>
        public static void OnSpawnedRagdoll(PlayerSpawnedRagdollEventArgs ev)
        {
            if (!SpawnedRagdoll.Patched)
                return;

            BasicRagdoll ragdoll = ev.Ragdoll.Base;

            SpawnedRagdoll.InvokeSafely(new SpawnedRagdollEventArgs(API.Features.Player.Get(ragdoll.Info.OwnerHub), API.Features.Ragdoll.Ragdoll.Get(ragdoll), ragdoll.Info, ragdoll.Info.Handler));
        }

        /// <summary>
        /// Called before activating the warhead panel.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerUnlockingWarheadButtonEventArgs"/> instance.</param>
        public static void OnActivatingWarheadPanel(PlayerUnlockingWarheadButtonEventArgs ev)
        {
            if (!ActivatingWarheadPanel.Patched)
                return;

            ActivatingWarheadPanelEventArgs exiledEv = new(API.Features.Player.Get(ev.Player?.ReferenceHub), ev.CanOpen);
            ActivatingWarheadPanel.InvokeSafely(exiledEv);

            ev.CanOpen = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called before activating a workstation.
        /// </summary>
        /// <param name="ev">The <see cref="ActivatingWorkstation"/> instance.</param>
        public static void OnActivatingWorkstation(ActivatingWorkstationEventArgs ev) => ActivatingWorkstation.InvokeSafely(ev);

        /// <summary>
        /// Called before deactivating a workstation.
        /// </summary>
        /// <param name="ev">The <see cref="DeactivatingWorkstationEventArgs"/> instance.</param>
        public static void OnDeactivatingWorkstation(DeactivatingWorkstationEventArgs ev) => DeactivatingWorkstation.InvokeSafely(ev);

        /// <summary>
        /// Called after a <see cref="API.Features.Player"/> has left the server.
        /// </summary>
        /// <param name="ev">The <see cref="LeftEventArgs"/> instance.</param>
        public static void OnLeft(LeftEventArgs ev) => Left.InvokeSafely(ev);

        /// <summary>
        /// Called after a <see cref="API.Features.Player"/> died.
        /// </summary>
        /// <param name="ev">The <see cref="DiedEventArgs"/> instance.</param>
        public static void OnDied(DiedEventArgs ev) => Died.InvokeSafely(ev);

        /// <summary>
        /// Called before changing a <see cref="API.Features.Player"/> role.
        /// </summary>
        /// <param name="ev">The <see cref="ChangingRoleEventArgs"/> instance.</param>
        /// <remarks>If <see cref="ChangingRoleEventArgs.IsAllowed"/> is set to <see langword="false"/> when Escape is <see langword="true"/>, tickets will still be given to the escapee's team even though they will 'fail' to escape. Use <see cref="Escaping"/> to block escapes instead.</remarks>
        public static void OnChangingRole(ChangingRoleEventArgs ev) => ChangingRole.InvokeSafely(ev);

        /// <summary>
        /// Called before throwing a grenade.
        /// </summary>
        /// <param name="ev">The <see cref="ThrownProjectileEventArgs"/> instance.</param>
        public static void OnThrownProjectile(ThrownProjectileEventArgs ev) => ThrownProjectile.InvokeSafely(ev);

        /// <summary>
        /// Called before receving a throwing request.
        /// </summary>
        /// <param name="ev">The <see cref="ThrowingRequestEventArgs"/> instance.</param>
        public static void OnThrowingRequest(ThrowingRequestEventArgs ev) => ThrowingRequest.InvokeSafely(ev);

        /// <summary>
        /// Called before dropping an item.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerDroppingItemEventArgs"/> instance.</param>
        public static void OnDroppingItem(PlayerDroppingItemEventArgs ev)
        {
            if (!DroppingItem.Patched)
                return;

            DroppingItemEventArgs exiledEv = new(API.Features.Player.Get(ev.Player.ReferenceHub), ev.Item.Base, ev.Throw, ev.IsAllowed);
            DroppingItem.InvokeSafely(exiledEv);

            ev.Throw = exiledEv.IsThrown;
            ev.IsAllowed = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called after dropping an item.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerDroppedItemEventArgs"/> instance.</param>
        public static void OnDroppedItem(PlayerDroppedItemEventArgs ev)
        {
            if (!DroppedItem.Patched)
                return;

            DroppedItemEventArgs exiledEv = new(API.Features.Player.Get(ev.Player.ReferenceHub), ev.Pickup?.Base, ev.Throw);
            DroppedItem.InvokeSafely(exiledEv);

            ev.Throw = exiledEv.WasThrown;
        }

        /// <summary>
        /// Called before dropping a null item.
        /// </summary>
        /// <param name="ev">The <see cref="DroppingNothingEventArgs"/> instance.</param>
        public static void OnDroppingNothing(DroppingNothingEventArgs ev) => DroppingNothing.InvokeSafely(ev);

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/> plays an AudioLog.
        /// </summary>
        /// <param name="ev">The <see cref="PlayingAudioLogEventArgs"/> instance.</param>
        public static void OnPlayingAudioLog(PlayingAudioLogEventArgs ev) => PlayingAudioLog.InvokeSafely(ev);

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/> picks up an item.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerPickingUpItemEventArgs"/> instance.</param>
        public static void OnPickingUpItem(PlayerPickingUpItemEventArgs ev) => RaisePickingUpItem(ev, ev.Player, ev.Pickup?.Base);

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/> picks up ammo. Raises <see cref="PickingUpItem"/>.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerPickingUpAmmoEventArgs"/> instance.</param>
        public static void OnPickingUpAmmo(PlayerPickingUpAmmoEventArgs ev) => RaisePickingUpItem(ev, ev.Player, ev.AmmoPickup?.Base);

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/> picks up body armor. Raises <see cref="PickingUpItem"/>.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerPickingUpArmorEventArgs"/> instance.</param>
        public static void OnPickingUpArmor(PlayerPickingUpArmorEventArgs ev) => RaisePickingUpItem(ev, ev.Player, ev.BodyArmorPickup?.Base);

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/> picks up an SCP-330 bag. Raises <see cref="PickingUpItem"/>.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerPickingUpScp330EventArgs"/> instance.</param>
        public static void OnPickingUpScp330(PlayerPickingUpScp330EventArgs ev) => RaisePickingUpItem(ev, ev.Player, ev.CandyPickup?.Base);

        /// <summary>
        /// Called before handcuffing a <see cref="API.Features.Player"/>.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerCuffingEventArgs"/> instance.</param>
        public static void OnHandcuffing(PlayerCuffingEventArgs ev)
        {
            if (!Handcuffing.Patched)
                return;

            HandcuffingEventArgs exiledEv = new(API.Features.Player.Get(ev.Player.ReferenceHub), API.Features.Player.Get(ev.Target?.ReferenceHub), ev.IsAllowed);
            Handcuffing.InvokeSafely(exiledEv);

            ev.IsAllowed = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called before freeing a handcuffed <see cref="API.Features.Player"/>.
        /// </summary>
        /// <param name="ev">The <see cref="RemovingHandcuffsEventArgs"/> instance.</param>
        public static void OnRemovingHandcuffs(RemovingHandcuffsEventArgs ev) => RemovingHandcuffs.InvokeSafely(ev);

        /// <summary>
        /// Called before a player frees a handcuffed player.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerUncuffingEventArgs"/> instance.</param>
        public static void OnRemovingHandcuffs(PlayerUncuffingEventArgs ev)
        {
            if (!RemovingHandcuffs.Patched)
                return;

            RemovingHandcuffsEventArgs exiledEv = new(API.Features.Player.Get(ev.Player.ReferenceHub), API.Features.Player.Get(ev.Target?.ReferenceHub), UncuffReason.Player, ev.IsAllowed && ev.CanUnDetainAsScp);
            RemovingHandcuffs.InvokeSafely(exiledEv);

            ev.IsAllowed = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called after freeing a handcuffed <see cref="API.Features.Player"/>.
        /// </summary>
        /// <param name="ev">The <see cref="RemovedHandcuffsEventArgs"/> instance.</param>
        public static void OnRemovedHandcuffs(RemovedHandcuffsEventArgs ev) => RemovedHandcuffs.InvokeSafely(ev);

        /// <summary>
        /// Called after a player frees a handcuffed player.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerUncuffedEventArgs"/> instance.</param>
        public static void OnRemovedHandcuffs(PlayerUncuffedEventArgs ev)
        {
            if (!RemovedHandcuffs.Patched)
                return;

            RemovedHandcuffs.InvokeSafely(new RemovedHandcuffsEventArgs(API.Features.Player.Get(ev.Player.ReferenceHub), API.Features.Player.Get(ev.Target?.ReferenceHub), UncuffReason.Player));
        }

        /// <summary>
        /// Called when a <see cref="API.Features.Player"/> changes rooms.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerRoomChangedEventArgs"/> instance.</param>
        public static void OnRoomChanged(PlayerRoomChangedEventArgs ev)
        {
            if (!RoomChanged.Patched && !ZoneChanged.Patched)
                return;

            RoomChangedEventArgs exiledEv = new(ev.Player.ReferenceHub, ev.OldRoom?.Base, ev.NewRoom?.Base);
            RoomChanged.InvokeSafely(exiledEv);

            if (!ZoneChanged.Patched)
                return;

            ZoneType oldZone = exiledEv.OldRoom?.Zone ?? ZoneType.Unspecified;
            ZoneType newZone = exiledEv.NewRoom?.Zone ?? ZoneType.Unspecified;

            if (oldZone != newZone)
                OnZoneChanged(new ZoneChangedEventArgs(exiledEv.Player, exiledEv.OldRoom, exiledEv.NewRoom, oldZone, newZone));
        }

        /// <summary>
        /// Called when a <see cref="API.Features.Player"/> changes zones.
        /// </summary>
        /// <param name="ev">The <see cref="ZoneChangedEventArgs"/> instance.</param>
        public static void OnZoneChanged(ZoneChangedEventArgs ev) => ZoneChanged.InvokeSafely(ev);

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/> escapes.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerEscapingEventArgs"/> instance.</param>
        public static void OnEscaping(PlayerEscapingEventArgs ev)
        {
            // The game changes the role before LabAPI's escaped event, so keep the role the player escapes from for Escaped.
            escapingRole = Escaped.Patched ? API.Features.Player.Get(ev.Player.ReferenceHub)?.Role : null;

            if (!Escaping.Patched)
                return;

            EscapingEventArgs exiledEv = new(ev.Player.ReferenceHub, ev.NewRole, (EscapeScenario)ev.EscapeScenario);

            if (!ev.IsAllowed)
                exiledEv.IsAllowed = false;

            Escaping.InvokeSafely(exiledEv);

            ev.NewRole = exiledEv.NewRole;
            ev.EscapeScenario = (Escape.EscapeScenarioType)exiledEv.EscapeScenario;
            ev.IsAllowed = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called after a <see cref="API.Features.Player"/> escapes.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerEscapedEventArgs"/> instance.</param>
        public static void OnEscaped(PlayerEscapedEventArgs ev)
        {
            API.Features.Roles.Role oldRole = escapingRole;
            escapingRole = null;

            if (!Escaped.Patched)
                return;

            API.Features.Player player = API.Features.Player.Get(ev.Player.ReferenceHub);

            // Only missing if another escape ran inside this one's role change.
            if (player is null || oldRole?.Owner != player)
                return;

            Escaped.InvokeSafely(new EscapedEventArgs(player, (EscapeScenario)ev.EscapeScenarioType, oldRole));
        }

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/> begins speaking to the intercom.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerUsingIntercomEventArgs"/> instance.</param>
        public static void OnIntercomSpeaking(PlayerUsingIntercomEventArgs ev)
        {
            if (!IntercomSpeaking.Patched || ev.State != IntercomState.Ready)
                return;

            IntercomSpeakingEventArgs exiledEv = new(API.Features.Player.Get(ev.Player.ReferenceHub), ev.IsAllowed);
            IntercomSpeaking.InvokeSafely(exiledEv);

            ev.IsAllowed = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called after a <see cref="API.Features.Player"/> shoots a weapon.
        /// </summary>
        /// <param name="ev">The <see cref="ShotEventArgs"/> instance.</param>
        public static void OnShot(ShotEventArgs ev) => Shot.InvokeSafely(ev);

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/> shoots a weapon.
        /// </summary>
        /// <param name="ev">The <see cref="ShootingEventArgs"/> instance.</param>
        public static void OnShooting(ShootingEventArgs ev) => Shooting.InvokeSafely(ev);

        /// <summary>
        /// Called before the server sends a gun sound to nearby players.
        /// </summary>
        /// <param name="ev">The <see cref="SendingGunSoundEventArgs"/> instance.</param>
        public static void OnSendingGunSound(SendingGunSoundEventArgs ev) => SendingGunSound.InvokeSafely(ev);

        /// <summary>
        /// Called when a <see cref="API.Features.Player"/> receives a gun sound.
        /// </summary>
        /// <param name="ev">The <see cref="ReceivingGunSoundEventArgs"/> instance.</param>
        public static void OnReceivingGunSound(ReceivingGunSoundEventArgs ev) => ReceivingGunSound.InvokeSafely(ev);

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/> enters the pocket dimension.
        /// </summary>
        /// <param name="ev">The <see cref="EnteringPocketDimensionEventArgs"/> instance.</param>
        public static void OnEnteringPocketDimension(EnteringPocketDimensionEventArgs ev) => EnteringPocketDimension.InvokeSafely(ev);

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/> escapes the pocket dimension.
        /// </summary>
        /// <param name="ev">The <see cref="EscapingPocketDimensionEventArgs"/> instance.</param>
        public static void OnEscapingPocketDimension(EscapingPocketDimensionEventArgs ev) => EscapingPocketDimension.InvokeSafely(ev);

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/> fails to escape the pocket dimension.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerLeavingPocketDimensionEventArgs"/> instance.</param>
        public static void OnFailingEscapePocketDimension(PlayerLeavingPocketDimensionEventArgs ev)
        {
            if (!FailingEscapePocketDimension.Patched)
                return;

            FailingEscapePocketDimensionEventArgs exiledEv = new(ev.Teleport?.Base, ev.Player.ReferenceHub, ev.IsAllowed && ev.IsSuccessful);
            FailingEscapePocketDimension.InvokeSafely(exiledEv);

            ev.IsAllowed = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/> enters killer collision.
        /// </summary>
        /// <param name="ev">The <see cref="EnteringKillerCollisionEventArgs"/> instance.</param>
        public static void OnEnteringKillerCollision(EnteringKillerCollisionEventArgs ev) => EnteringKillerCollision.InvokeSafely(ev);

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/> reloads a weapon.
        /// </summary>
        /// <param name="ev">The <see cref="ReloadingWeaponEventArgs"/> instance.</param>
        public static void OnReloadingWeapon(PlayerReloadingWeaponEventArgs ev)
        {
            if (!ReloadingWeapon.Patched)
                return;

            ReloadingWeaponEventArgs exiledEv = new(ev.FirearmItem.Base, ev.IsAllowed);
            ReloadingWeapon.InvokeSafely(exiledEv);
            ev.IsAllowed = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called after a <see cref="API.Features.Player"/> reloads a weapon.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerReloadedWeaponEventArgs"/> instance.</param>
        public static void OnReloadedWeapon(PlayerReloadedWeaponEventArgs ev)
        {
            if (!ReloadedWeapon.Patched)
                return;

            ReloadedWeapon.InvokeSafely(new ReloadedWeaponEventArgs(ev.FirearmItem.Base));
        }

        /// <summary>
        /// Called before spawning a <see cref="API.Features.Player"/>.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerSpawningEventArgs"/> instance.</param>
        public static void OnSpawning(PlayerSpawningEventArgs ev)
        {
            if (!Spawning.Patched || !ev.UseSpawnPoint)
                return;

            SpawningEventArgs exiledEv = new(API.Features.Player.Get(ev.Player.ReferenceHub), ev.SpawnLocation, ev.HorizontalRotation, ev.Role);
            Spawning.InvokeSafely(exiledEv);

            ev.SpawnLocation = exiledEv.Position;

            if (!exiledEv.IsRotationModified)
                return;

            ev.HorizontalRotation = exiledEv.SpawningRotation.y;

            // The vertical rotation needs the mouse look module, which may not exist yet.
            if (ev.Role is IFpcRole { FpcModule: not null } fpcRole)
                Timing.RunCoroutine(WaitForMouseLookAndApply(fpcRole.FpcModule, exiledEv.SpawningRotation), ev.Player.GameObject);
        }

        /// <summary>
        /// Called after a <see cref="API.Features.Player"/> has spawned.
        /// </summary>
        /// <param name="ev">The <see cref="SpawnedEventArgs"/> instance.</param>
        public static void OnSpawned(SpawnedEventArgs ev) => Spawned.InvokeSafely(ev);

        /// <summary>
        /// Called after a <see cref="API.Features.Player"/> held item changes.
        /// </summary>
        /// <param name="ev">The <see cref="ChangedItemEventArgs"/> instance.</param>
        public static void OnChangedItem(ChangedItemEventArgs ev) => ChangedItem.InvokeSafely(ev);

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/> held item changes.
        /// </summary>
        /// <param name="ev">The <see cref="ChangingItemEventArgs"/> instance.</param>
        public static void OnChangingItem(ChangingItemEventArgs ev) => ChangingItem.InvokeSafely(ev);

        /// <summary>
        /// Called before changing a <see cref="API.Features.Player"/> group.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerGroupChangingEventArgs"/> instance.</param>
        public static void OnChangingGroup(PlayerGroupChangingEventArgs ev)
        {
            if (!ChangingGroup.Patched)
                return;

            ChangingGroupEventArgs exiledEv = new(API.Features.Player.Get(ev.Player?.ReferenceHub), ev.Group, ev.IsAllowed);
            ChangingGroup.InvokeSafely(exiledEv);

            ev.Group = exiledEv.NewGroup;
            ev.IsAllowed = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/> interacts with an elevator.
        /// </summary>
        /// <param name="ev">The <see cref="InteractingElevatorEventArgs"/> instance.</param>
        public static void OnInteractingElevator(InteractingElevatorEventArgs ev) => InteractingElevator.InvokeSafely(ev);

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/> interacts with a locker.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerInteractingLockerEventArgs"/> instance.</param>
        public static void OnInteractingLocker(PlayerInteractingLockerEventArgs ev)
        {
            if (!InteractingLocker.Patched || ev.Locker?.Base is not { } locker)
                return;

            byte colliderId = (byte)Array.IndexOf(locker.Chambers, ev.Chamber?.Base);

            if (colliderId < 0)
                return;

            InteractingLockerEventArgs exiledEv = new(API.Features.Player.Get(ev.Player.ReferenceHub), locker, colliderId, ev.CanOpen);
            InteractingLocker.InvokeSafely(exiledEv);

            ev.CanOpen = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called when a metal gate checks a player or an alarm is requested for that player.
        /// </summary>
        /// <param name="ev">The <see cref="TriggeringMetalGateEventArgs"/> instance.</param>
        public static void OnTriggeringMetalGate(TriggeringMetalGateEventArgs ev) => TriggeringMetalGate.InvokeSafely(ev);

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/> triggers a tesla.
        /// </summary>
        /// <param name="ev">The <see cref="TriggeringTeslaEventArgs"/> instance.</param>
        public static void OnTriggeringTesla(TriggeringTeslaEventArgs ev) => TriggeringTesla.InvokeSafely(ev);

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/> receives a status effect.
        /// </summary>
        /// <param name="ev">The <see cref="ReceivingEffectEventArgs"/> instance.</param>
        public static void OnReceivingEffect(ReceivingEffectEventArgs ev) => ReceivingEffect.InvokeSafely(ev);

        /// <summary>
        /// Called before a user's radio battery charge is changed.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerUsingRadioEventArgs"/> instance.</param>
        public static void OnUsingRadioBattery(PlayerUsingRadioEventArgs ev)
        {
            if (!UsingRadioBattery.Patched)
                return;

            UsingRadioBatteryEventArgs exiledEv = new(ev.RadioItem.Base, ev.Drain, ev.IsAllowed);
            UsingRadioBattery.InvokeSafely(exiledEv);

            ev.Drain = exiledEv.Drain;
            ev.IsAllowed = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/> MicroHID state is changed.
        /// </summary>
        /// <param name="ev">The <see cref="ChangingMicroHIDStateEventArgs"/> instance.</param>
        public static void OnChangingMicroHIDState(ChangingMicroHIDStateEventArgs ev) => ChangingMicroHIDState.InvokeSafely(ev);

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/> MicroHID energy is changed.
        /// </summary>
        /// <param name="ev">The <see cref="UsingMicroHIDEnergyEventArgs"/> instance.</param>
        public static void OnUsingMicroHIDEnergy(UsingMicroHIDEnergyEventArgs ev) => UsingMicroHIDEnergy.InvokeSafely(ev);

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/> interacts with a shooting target.
        /// </summary>
        /// <param name="ev">The <see cref="InteractingShootingTargetEventArgs"/> instance.</param>
        public static void OnInteractingShootingTarget(InteractingShootingTargetEventArgs ev) => InteractingShootingTarget.InvokeSafely(ev);

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/> damages a shooting target.
        /// </summary>
        /// <param name="ev">The <see cref="DamagingShootingTargetEventArgs"/> instance.</param>
        public static void OnDamagingShootingTarget(DamagingShootingTargetEventArgs ev) => DamagingShootingTarget.InvokeSafely(ev);

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/> flips a coin.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerFlippingCoinEventArgs"/> instance.</param>
        public static void OnFlippingCoin(PlayerFlippingCoinEventArgs ev)
        {
            if (!FlippingCoin.Patched)
                return;

            FlippingCoinEventArgs exiledEv = new(ev.Player.ReferenceHub, ev.CoinItem.Base, ev.IsTails) { IsAllowed = ev.IsAllowed };
            FlippingCoin.InvokeSafely(exiledEv);

            ev.IsTails = exiledEv.IsTails;
            ev.IsAllowed = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/> toggles the flashlight.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerTogglingFlashlightEventArgs"/> instance.</param>
        public static void OnTogglingFlashlight(PlayerTogglingFlashlightEventArgs ev)
        {
            if (!TogglingFlashlight.Patched)
                return;

            TogglingFlashlightEventArgs exiledEv = new(ev.Player.ReferenceHub, ev.LightItem.Base, ev.NewState);

            if (!ev.IsAllowed)
                exiledEv.IsAllowed = false;

            TogglingFlashlight.InvokeSafely(exiledEv);

            ev.NewState = exiledEv.NewState;
        }

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/> unloads a weapon.
        /// </summary>
        /// <param name="ev">The <see cref="UnloadingWeaponEventArgs"/> instance.</param>
        public static void OnUnloadingWeapon(PlayerUnloadingWeaponEventArgs ev)
        {
            if (!UnloadingWeapon.Patched)
                return;

            UnloadingWeaponEventArgs exiledEv = new(ev.FirearmItem.Base, ev.IsAllowed);
            UnloadingWeapon.InvokeSafely(exiledEv);
            ev.IsAllowed = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called after a <see cref="API.Features.Player"/> unloads a weapon.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerUnloadedWeaponEventArgs"/> instance.</param>
        public static void OnUnloadedWeapon(PlayerUnloadedWeaponEventArgs ev)
        {
            if (!UnloadedWeapon.Patched)
                return;

            UnloadedWeapon.InvokeSafely(new UnloadedWeaponEventArgs(ev.FirearmItem.Base));
        }

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/> triggers an aim action.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerAimedWeaponEventArgs"/> instance.</param>
        public static void OnAimingDownSight(PlayerAimedWeaponEventArgs ev)
        {
            if (!AimingDownSight.Patched)
                return;

            AimingDownSight.InvokeSafely(new AimingDownSightEventArgs(ev.FirearmItem.Base, ev.Aiming));
        }

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/> toggles the weapon's flashlight.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerTogglingWeaponFlashlightEventArgs"/> instance.</param>
        public static void OnTogglingWeaponFlashlight(PlayerTogglingWeaponFlashlightEventArgs ev)
        {
            if (!TogglingWeaponFlashlight.Patched)
                return;

            TogglingWeaponFlashlightEventArgs exiledEv = new(ev.FirearmItem.Base, !ev.NewState) { IsAllowed = ev.IsAllowed };

            TogglingWeaponFlashlight.InvokeSafely(exiledEv);

            ev.NewState = exiledEv.NewState;
            ev.IsAllowed = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/> dryfires a weapon.
        /// </summary>
        /// <param name="ev">The <see cref="DryfiringWeaponEventArgs"/> instance.</param>
        public static void OnDryfiringWeapon(DryfiringWeaponEventArgs ev) => DryfiringWeapon.InvokeSafely(ev);

        /// <summary>
        /// Invoked after a <see cref="API.Features.Player"/> presses the voicechat key.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerSendingVoiceMessageEventArgs"/> instance.</param>
        public static void OnVoiceChatting(PlayerSendingVoiceMessageEventArgs ev)
        {
            if ((!VoiceChatting.Patched && !Transmitting.Patched) || ev.Message.Speaker.roleManager.CurrentRole is not IVoiceRole voiceRole)
                return;

            API.Features.Player player = API.Features.Player.Get(ev.Message.Speaker);
            VoiceModuleBase voiceModule = voiceRole.VoiceModule;

            if (VoiceChatting.Patched)
            {
                VoiceChattingEventArgs exiledEv = new(player, voiceModule, ev.Message) { IsAllowed = ev.IsAllowed };
                VoiceChatting.InvokeSafely(exiledEv);

                ev.Message = exiledEv.VoiceMessage;
                ev.IsAllowed = exiledEv.IsAllowed;

                if (!exiledEv.IsAllowed)
                    return;
            }

            // As with the old patch, this is the channel of the speaker's previous message: the game stores the new one after this event.
            if (!Transmitting.Patched || voiceModule.CurrentChannel != VoiceChatChannel.Radio)
                return;

            TransmittingEventArgs transmittingEv = new(player, ev.Message, voiceModule) { IsAllowed = ev.IsAllowed };
            OnTransmitting(transmittingEv);

            ev.Message = transmittingEv.VoiceMessage;
            ev.IsAllowed = transmittingEv.IsAllowed;
        }

        /// <summary>
        /// Invoked before a <see cref="API.Features.Player"/> receives a voice message.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerReceivingVoiceMessageEventArgs"/> instance.</param>
        public static void OnReceivingVoiceMessage(PlayerReceivingVoiceMessageEventArgs ev)
        {
            if (!ReceivingVoiceMessage.Patched || ev.Message.Speaker.roleManager.CurrentRole is not IVoiceRole voiceRole)
                return;

            ReceivingVoiceMessageEventArgs exiledEv = new(API.Features.Player.Get(ev.Player.ReferenceHub), API.Features.Player.Get(ev.Message.Speaker), voiceRole.VoiceModule, ev.Message) { IsAllowed = ev.IsAllowed };
            ReceivingVoiceMessage.InvokeSafely(exiledEv);

            ev.Message = exiledEv.VoiceMessage;
            ev.IsAllowed = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/> makes noise.
        /// </summary>
        /// <param name="ev">The <see cref="MakingNoiseEventArgs"/> instance.</param>
        public static void OnMakingNoise(MakingNoiseEventArgs ev) => MakingNoise.InvokeSafely(ev);

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/> jumps.
        /// </summary>
        /// <param name="ev">The <see cref="JumpingEventArgs"/> instance.</param>
        public static void OnJumping(JumpingEventArgs ev) => Jumping.InvokeSafely(ev);

        /// <summary>
        /// Called after a <see cref="API.Features.Player"/> lands.
        /// </summary>
        /// <param name="ev">The <see cref="LandingEventArgs"/> instance.</param>
        public static void OnLanding(LandingEventArgs ev) => Landing.InvokeSafely(ev);

        /// <summary>
        /// Called after a <see cref="API.Features.Player"/> presses the transmission key.
        /// </summary>
        /// <param name="ev">The <see cref="TransmittingEventArgs"/> instance.</param>
        public static void OnTransmitting(TransmittingEventArgs ev) => Transmitting.InvokeSafely(ev);

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/> changes move state.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerMovementStateChangedEventArgs"/> instance.</param>
        public static void OnChangingMoveState(PlayerMovementStateChangedEventArgs ev)
        {
            if (!ChangingMoveState.Patched)
                return;

            ChangingMoveState.InvokeSafely(new ChangingMoveStateEventArgs(API.Features.Player.Get(ev.Player.ReferenceHub), ev.OldState, ev.NewState));
        }

        /// <summary>
        /// Called after a <see cref="API.Features.Player"/> changes spectated player.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerChangedSpectatorEventArgs"/> instance.</param>
        public static void OnChangingSpectatedPlayer(PlayerChangedSpectatorEventArgs ev)
        {
            if (!ChangingSpectatedPlayer.Patched)
                return;

            uint oldTarget = ev.OldTarget?.ReferenceHub.netId ?? 0;
            uint newTarget = ev.NewTarget?.ReferenceHub.netId ?? 0;

            ChangingSpectatedPlayer.InvokeSafely(new ChangingSpectatedPlayerEventArgs(ev.Player.ReferenceHub, oldTarget, newTarget));
        }

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/> toggles the NoClip mode.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerTogglingNoclipEventArgs"/> instance.</param>
        public static void OnTogglingNoClip(PlayerTogglingNoclipEventArgs ev)
        {
            if (!TogglingNoClip.Patched)
                return;

            TogglingNoClipEventArgs exiledEv = new(ev.Player.ReferenceHub, ev.NewNoclipState, ev.IsAllowed);
            TogglingNoClip.InvokeSafely(exiledEv);

            ev.IsAllowed = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/> toggles overwatch.
        /// </summary>
        /// <param name="ev">The <see cref="TogglingOverwatchEventArgs"/> instance.</param>
        public static void OnTogglingOverwatch(TogglingOverwatchEventArgs ev) => TogglingOverwatch.InvokeSafely(ev);

        /// <summary>
        /// Called before turning the radio on/off.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerTogglingRadioEventArgs"/> instance.</param>
        public static void OnTogglingRadio(PlayerTogglingRadioEventArgs ev)
        {
            if (!TogglingRadio.Patched)
                return;

            TogglingRadioEventArgs exiledEv = new(API.Features.Player.Get(ev.Player.ReferenceHub), ev.RadioItem.Base, ev.NewState, ev.IsAllowed);
            TogglingRadio.InvokeSafely(exiledEv);

            ev.IsAllowed = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/> searches a Pickup.
        /// </summary>
        /// <param name="ev">The <see cref="SearchingPickupEventArgs"/> instance.</param>
        public static void OnSearchPickupRequest(SearchingPickupEventArgs ev) => SearchingPickup.InvokeSafely(ev);

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/> searches a Pickup.
        /// </summary>
        /// <param name="ev">The <see cref="LabApi.Events.Arguments.ServerEvents.SendingAdminChatEventArgs"/> instance.</param>
        public static void OnSendingAdminChatMessage(LabApi.Events.Arguments.ServerEvents.SendingAdminChatEventArgs ev)
        {
            if (!SendingAdminChatMessage.Patched)
                return;

            SendingAdminChatMessageEventsArgs exiledEv = new(API.Features.Player.Get(ev.Sender), ev.Message, ev.IsAllowed);
            SendingAdminChatMessage.InvokeSafely(exiledEv);

            ev.IsAllowed = exiledEv.IsAllowed;

            if (exiledEv.Message == ev.Message)
                return;

            if (string.IsNullOrWhiteSpace(exiledEv.Message?.Replace("@", string.Empty)))
            {
                ev.IsAllowed = false;
                return;
            }

            ev.Message = exiledEv.Message.Length > 2000 ? exiledEv.Message.Substring(0, 2000) + "..." : exiledEv.Message;
        }

        /// <summary>
        /// Called after a <see cref="T:Exiled.API.Features.Player" /> has an item added to their inventory.
        /// </summary>
        /// <param name="referenceHub">The <see cref="ReferenceHub"/> the item was added to.</param>
        /// <param name="itemBase">The added <see cref="InventorySystem.Items.ItemBase"/>.</param>
        /// <param name="pickupBase">The <see cref="ItemPickupBase"/> the <see cref="InventorySystem.Items.ItemBase"/> originated from, or <see langword="null"/> if the item was not picked up.</param>
        public static void OnItemAdded(ReferenceHub referenceHub, InventorySystem.Items.ItemBase itemBase, ItemPickupBase pickupBase)
        {
            ItemAddedEventArgs ev = new(referenceHub, itemBase, pickupBase);

            ev.Item.ReadPickupInfoAfter(ev.Pickup);

            ev.Player.ItemsValue.Add(ev.Item);

            ItemAdded.InvokeSafely(ev);
        }

        /// <summary>
        /// Called after a <see cref="T:Exiled.API.Features.Player" /> has an item removed from their inventory.
        /// </summary>
        /// <param name="referenceHub">The <see cref="ReferenceHub"/> the item was removed from.</param>
        /// <param name="itemBase">The removed <see cref="InventorySystem.Items.ItemBase"/>.</param>
        /// <param name="pickupBase">The <see cref="ItemPickupBase"/> the <see cref="InventorySystem.Items.ItemBase"/> originated from, or <see langword="null"/> if the item was not picked up.</param>
        public static void OnItemRemoved(ReferenceHub referenceHub, InventorySystem.Items.ItemBase itemBase, ItemPickupBase pickupBase)
        {
            ItemRemovedEventArgs ev = new(referenceHub, itemBase, pickupBase);

            ev.Player.ItemsValue.Remove(ev.Item);

            API.Features.Items.Item.BaseToItem.Remove(itemBase);

            ItemRemoved.InvokeSafely(ev);
        }

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/> enters in an environmental hazard.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerEnteringHazardEventArgs"/> instance.</param>
        public static void OnEnteringEnvironmentalHazard(PlayerEnteringHazardEventArgs ev)
        {
            if (!EnteringEnvironmentalHazard.Patched)
                return;

            EnteringEnvironmentalHazardEventArgs exiledEv = new(API.Features.Player.Get(ev.Player.ReferenceHub), ev.Hazard.Base, ev.IsAllowed);
            EnteringEnvironmentalHazard.InvokeSafely(exiledEv);

            ev.IsAllowed = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called when a <see cref="API.Features.Player"/> stays on an environmental hazard.
        /// </summary>
        /// <param name="ev">The <see cref="PlayersStayingInHazardEventArgs"/> instance.</param>
        public static void OnStayingOnEnvironmentalHazard(PlayersStayingInHazardEventArgs ev)
        {
            if (!StayingOnEnvironmentalHazard.Patched || ev.Hazard?.Base is not EnvironmentalHazard hazard)
                return;

            if (ev.AffectedPlayers is null || ev.AffectedPlayers.Count == 0)
                return;

            AffectedPlayersCache.Clear();

            foreach (LabApi.Features.Wrappers.Player labPlayer in ev.AffectedPlayers)
                AffectedPlayersCache.Add(API.Features.Player.Get(labPlayer));

            if (AffectedPlayersCache.Count == 0)
                return;

            StayingOnEnvironmentalHazard.InvokeSafely(new StayingOnEnvironmentalHazardEventArgs(AffectedPlayersCache, hazard));
        }

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/> exits from an environmental hazard.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerLeavingHazardEventArgs"/> instance.</param>
        public static void OnExitingEnvironmentalHazard(PlayerLeavingHazardEventArgs ev)
        {
            if (!ExitingEnvironmentalHazard.Patched)
                return;

            ExitingEnvironmentalHazardEventArgs exiledEv = new(API.Features.Player.Get(ev.Player.ReferenceHub), ev.Hazard.Base, ev.IsAllowed);
            ExitingEnvironmentalHazard.InvokeSafely(exiledEv);

            ev.IsAllowed = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/> damage a window.
        /// </summary>
        /// <param name="ev">The <see cref="DamagingWindowEventArgs"/> instance. </param>
        public static void OnDamagingWindow(DamagingWindowEventArgs ev) => DamagingWindow.InvokeSafely(ev);

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/> damage a window.
        /// </summary>
        /// <param name="ev">The <see cref="DamagingDoorEventArgs"/> instance. </param>
        public static void OnDamagingDoor(DamagingDoorEventArgs ev) => DamagingDoor.InvokeSafely(ev);

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/> unlocks a generator.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerUnlockingGeneratorEventArgs"/> instance.</param>
        public static void OnUnlockingGenerator(PlayerUnlockingGeneratorEventArgs ev)
        {
            if (!UnlockingGenerator.Patched || ev.Generator?.Base is not Scp079Generator generator)
                return;

            UnlockingGeneratorEventArgs exiledEv = new(API.Features.Player.Get(ev.Player.ReferenceHub), generator, ev.CanOpen);
            UnlockingGenerator.InvokeSafely(exiledEv);

            ev.CanOpen = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/> opens a generator.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerOpeningGeneratorEventArgs"/> instance.</param>
        public static void OnOpeningGenerator(PlayerOpeningGeneratorEventArgs ev)
        {
            if (!OpeningGenerator.Patched || ev.Generator?.Base is not Scp079Generator generator)
                return;

            OpeningGeneratorEventArgs exiledEv = new(API.Features.Player.Get(ev.Player.ReferenceHub), generator) { IsAllowed = ev.IsAllowed };
            OpeningGenerator.InvokeSafely(exiledEv);

            ev.IsAllowed = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/> closes a generator.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerClosingGeneratorEventArgs"/> instance.</param>
        public static void OnClosingGenerator(PlayerClosingGeneratorEventArgs ev)
        {
            if (!ClosingGenerator.Patched || ev.Generator?.Base is not Scp079Generator generator)
                return;

            ClosingGeneratorEventArgs exiledEv = new(API.Features.Player.Get(ev.Player.ReferenceHub), generator) { IsAllowed = ev.IsAllowed };
            ClosingGenerator.InvokeSafely(exiledEv);

            ev.IsAllowed = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/> turns on the generator by switching lever.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerActivatingGeneratorEventArgs"/> instance.</param>
        public static void OnActivatingGenerator(PlayerActivatingGeneratorEventArgs ev)
        {
            if (!ActivatingGenerator.Patched || ev.Generator?.Base is not Scp079Generator generator)
                return;

            ActivatingGeneratorEventArgs exiledEv = new(API.Features.Player.Get(ev.Player.ReferenceHub), generator) { IsAllowed = ev.IsAllowed };
            ActivatingGenerator.InvokeSafely(exiledEv);

            ev.IsAllowed = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/> turns off the generator by switching lever.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerDeactivatingGeneratorEventArgs"/> instance.</param>
        public static void OnStoppingGenerator(PlayerDeactivatingGeneratorEventArgs ev)
        {
            if (!StoppingGenerator.Patched || ev.Generator?.Base is not Scp079Generator generator)
                return;

            StoppingGeneratorEventArgs exiledEv = new(API.Features.Player.Get(ev.Player.ReferenceHub), generator) { IsAllowed = ev.IsAllowed };
            StoppingGenerator.InvokeSafely(exiledEv);

            ev.IsAllowed = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called before a player opens an emergency generator panel.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerOpeningGeneratorEventArgs"/> instance.</param>
        public static void OnOpeningEmergencyGenerator(PlayerOpeningGeneratorEventArgs ev)
        {
            if (!OpeningEmergencyGenerator.Patched || ev.Generator?.Base is not EmergencyGenerator generator)
                return;

            OpeningEmergencyGeneratorEventArgs exiledEv = new(API.Features.Player.Get(ev.Player.ReferenceHub), API.Features.EmergencyGenerator.Get(generator), ev.IsAllowed);
            OpeningEmergencyGenerator.InvokeSafely(exiledEv);

            ev.IsAllowed = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called before a player closes an emergency generator panel.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerClosingGeneratorEventArgs"/> instance.</param>
        public static void OnClosingEmergencyGenerator(PlayerClosingGeneratorEventArgs ev)
        {
            if (!ClosingEmergencyGenerator.Patched || ev.Generator?.Base is not EmergencyGenerator generator)
                return;

            ClosingEmergencyGeneratorEventArgs exiledEv = new(API.Features.Player.Get(ev.Player.ReferenceHub), API.Features.EmergencyGenerator.Get(generator), ev.IsAllowed);
            ClosingEmergencyGenerator.InvokeSafely(exiledEv);

            ev.IsAllowed = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called before a player starts an emergency generator with the lever.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerActivatingGeneratorEventArgs"/> instance.</param>
        public static void OnActivatingEmergencyGenerator(PlayerActivatingGeneratorEventArgs ev)
        {
            if (!ActivatingEmergencyGenerator.Patched || ev.Generator?.Base is not EmergencyGenerator generator)
                return;

            ActivatingEmergencyGeneratorEventArgs exiledEv = new(API.Features.Player.Get(ev.Player.ReferenceHub), API.Features.EmergencyGenerator.Get(generator), ev.IsAllowed);
            ActivatingEmergencyGenerator.InvokeSafely(exiledEv);

            ev.IsAllowed = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called before a player stops an emergency generator with the lever.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerDeactivatingGeneratorEventArgs"/> instance.</param>
        public static void OnStoppingEmergencyGenerator(PlayerDeactivatingGeneratorEventArgs ev)
        {
            if (!StoppingEmergencyGenerator.Patched || ev.Generator?.Base is not EmergencyGenerator generator)
                return;

            StoppingEmergencyGeneratorEventArgs exiledEv = new(API.Features.Player.Get(ev.Player.ReferenceHub), API.Features.EmergencyGenerator.Get(generator), ev.IsAllowed);
            StoppingEmergencyGenerator.InvokeSafely(exiledEv);

            ev.IsAllowed = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/> interacts with a door.
        /// </summary>
        /// <param name="ev">The <see cref="InteractingDoorEventArgs"/> instance. </param>
        public static void OnInteractingDoor(InteractingDoorEventArgs ev) => InteractingDoor.InvokeSafely(ev);

        /// <summary>
        /// Called before dropping ammo.
        /// </summary>
        /// <param name="ev">The <see cref="DroppingAmmoEventArgs"/> instance. </param>
        public static void OnDroppingAmmo(DroppingAmmoEventArgs ev) => DroppingAmmo.InvokeSafely(ev);

        /// <summary>
        /// Called after dropping ammo.
        /// </summary>
        /// <param name="ev">The <see cref="DroppedAmmoEventArgs"/> instance. </param>
        public static void OnDroppedAmmo(DroppedAmmoEventArgs ev) => DroppedAmmo.InvokeSafely(ev);

        /// <summary>
        /// Called before muting a user.
        /// </summary>
        /// <param name="ev">The <see cref="IssuingMuteEventArgs"/> instance.</param>
        public static void OnIssuingMute(IssuingMuteEventArgs ev) => IssuingMute.InvokeSafely(ev);

        /// <summary>
        /// Called before unmuting a user.
        /// </summary>
        /// <param name="ev">The <see cref="RevokingMuteEventArgs"/> instance.</param>
        public static void OnRevokingMute(RevokingMuteEventArgs ev) => RevokingMute.InvokeSafely(ev);

        /// <summary>
        /// Called before a user's radio preset is changed.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerChangingRadioRangeEventArgs"/> instance.</param>
        public static void OnChangingRadioPreset(PlayerChangingRadioRangeEventArgs ev)
        {
            if (!ChangingRadioPreset.Patched)
                return;

            RadioItem radio = ev.RadioItem.Base;

            ChangingRadioPresetEventArgs exiledEv = new(API.Features.Player.Get(ev.Player.ReferenceHub), radio, (RadioMessages.RadioRangeLevel)radio._rangeId, ev.Range, ev.IsAllowed);
            ChangingRadioPreset.InvokeSafely(exiledEv);

            ev.Range = (RadioMessages.RadioRangeLevel)exiledEv.NewValue;
            ev.IsAllowed = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called before hurting a player.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerHurtingEventArgs"/> instance.</param>
        public static void OnHurting(PlayerHurtingEventArgs ev)
        {
            if (!Hurting.Patched)
                return;

            HurtingEventArgs exiledEv = new(API.Features.Player.Get(ev.Player?.ReferenceHub), ev.DamageHandler) { IsAllowed = ev.IsAllowed };
            Hurting.InvokeSafely(exiledEv);

            ev.IsAllowed = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called ater a <see cref="API.Features.Player"/> being hurt.
        /// </summary>
        /// <param name="ev">The <see cref="HurtingEventArgs"/> instance.</param>
        public static void OnHurt(HurtEventArgs ev) => Hurt.InvokeSafely(ev);

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/> is healed.
        /// </summary>
        /// <param name="ev">The <see cref="HealingEventArgs"/> instance. </param>
        public static void OnHealing(HealingEventArgs ev) => Healing.InvokeSafely(ev);

        /// <summary>
        /// Called after a <see cref="API.Features.Player"/> is healed.
        /// </summary>
        /// <param name="ev">The <see cref="HealedEventArgs"/> instance. </param>
        public static void OnHealed(HealedEventArgs ev) => Healed.InvokeSafely(ev);

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/> is saved from death by the Anti-SCP-207 effect.
        /// </summary>
        /// <param name="ev">The <see cref="SavingByAntiScp207EventArgs"/> instance.</param>
        public static void OnSavingByAntiScp207(SavingByAntiScp207EventArgs ev) => SavingByAntiScp207.InvokeSafely(ev);

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/> dies.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerDyingEventArgs"/> instance.</param>
        public static void OnDying(PlayerDyingEventArgs ev)
        {
            if (!Dying.Patched)
                return;

            API.Features.Player player = API.Features.Player.Get(ev.Player?.ReferenceHub);

            if (player == null)
                return;

            DyingEventArgs exiledEv = new(player, ev.DamageHandler) { IsAllowed = ev.IsAllowed };

            Dying.InvokeSafely(exiledEv);

            ev.IsAllowed = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called after a <see cref="API.Features.Player"/> has joined the server.
        /// </summary>
        /// <param name="ev">The <see cref="JoinedEventArgs"/> instance. </param>
        public static void OnJoined(JoinedEventArgs ev) => Joined.InvokeSafely(ev);

        /// <summary>
        /// Called after a <see cref="API.Features.Player"/> has been verified.
        /// </summary>
        /// <param name="ev">The <see cref="VerifiedEventArgs"/> instance. </param>
        public static void OnVerified(VerifiedEventArgs ev) => Verified.InvokeSafely(ev);

        /// <summary>
        /// Called before destroying a <see cref="API.Features.Player"/>.
        /// </summary>
        /// <param name="ev">The <see cref="DestroyingEventArgs"/> instance. </param>
        public static void OnDestroying(DestroyingEventArgs ev) => Destroying.InvokeSafely(ev);

        /// <summary>
        /// Called before a <see cref="Player"/>'s custom display name is changed.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerChangingNicknameEventArgs"/> instance.</param>
        public static void OnChangingNickname(PlayerChangingNicknameEventArgs ev)
        {
            if (!ChangingNickname.Patched)
                return;

            API.Features.Player player = API.Features.Player.Get(ev.Player?.ReferenceHub);

            if (player == null)
                return;

            ChangingNicknameEventArgs exiledEv = new(player, ev.NewNickname) { IsAllowed = ev.IsAllowed };

            ChangingNickname.InvokeSafely(exiledEv);

            ev.NewNickname = exiledEv.NewName;
            ev.IsAllowed = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called before a <see cref="Player"/> sends valid command.
        /// </summary>
        /// <param name="ev">The <see cref="SendingValidCommandEventArgs"/> instance.</param>
        public static void OnSendingValidCommand(SendingValidCommandEventArgs ev) => SendingValidCommand.InvokeSafely(ev);

        /// <summary>
        /// Called after a <see cref="Player"/> sends valid command.
        /// </summary>
        /// <param name="ev">The <see cref="SentValidCommandEventArgs"/> instance.</param>
        public static void OnSentValidCommand(SentValidCommandEventArgs ev) => SentValidCommand.InvokeSafely(ev);

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/>'s rotates the revolver.
        /// </summary>
        /// <param name="ev">The <see cref="RotatingRevolverEventArgs"/> instance.</param>
        public static void OnRotatingRevolver(RotatingRevolverEventArgs ev) => RotatingRevolver.InvokeSafely(ev);

        /// <summary>
        /// Called before disruptor's mode is changed.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerToggledDisruptorFiringModeEventArgs"/> instance.</param>
        public static void OnChangingDisruptorMode(PlayerToggledDisruptorFiringModeEventArgs ev)
        {
            if (!ChangingDisruptorMode.Patched)
                return;

            ChangingDisruptorMode.InvokeSafely(new ChangingDisruptorModeEventArgs(ev.FirearmItem.Base, ev.SingleShotMode));
        }

        /// <summary>
        /// Called before disruptor's mode is changed.
        /// </summary>
        /// <param name="ev">The <see cref="ExplodingMicroHIDEventArgs"/> instance.</param>
        public static void OnExplodingMicroHID(ExplodingMicroHIDEventArgs ev) => ExplodingMicroHID.InvokeSafely(ev);

        /// <summary>
        /// Called before the micro HID opens a door.
        /// </summary>
        /// <param name="ev">The <see cref="ChangingDisruptorModeEventArgs"/> instance.</param>
        public static void OnMicroHIDOpeningDoor(MicroHIDOpeningDoorEventArgs ev) => MicroHIDOpeningDoor.InvokeSafely(ev);

        /// <summary>
        /// Called before player interacts with coffee cup.
        /// </summary>
        /// <param name="ev">The <see cref="DrinkingCoffeeEventArgs"/> instance.</param>
        [Obsolete("Never available (for now).")]
        public static void OnDrinkingCoffee(DrinkingCoffeeEventArgs ev) => DrinkingCoffee.InvokeSafely(ev);

        /// <summary>
        /// Called before pre-authenticating a <see cref="API.Features.Player"/>.
        /// </summary>
        /// <param name="ev"><The cref="PreAuthenticatingEventArgs"/> instance.</param>
        public static void OnPreAuthenticating(PreAuthenticatingEventArgs ev) => PreAuthenticating.InvokeSafely(ev);

        /// <summary>
        /// Called after a player triggers the melee attack as an SCP.
        /// </summary>
        /// <param name="ev">The <see cref="HitEventArgs"/> instance.</param>
        public static void OnHit(HitEventArgs ev) => Hit.InvokeSafely(ev);

        /// <summary>
        /// Called before a player is shown a hitmarker.
        /// </summary>
        /// <param name="labEv">The <see cref="PlayerSendingHitmarkerEventArgs"/> instance.</param>
        public static void OnShowingHitMarker(PlayerSendingHitmarkerEventArgs labEv)
        {
            if (!ShowingHitMarker.Patched)
                return;

            ShowingHitMarkerEventArgs ev = new(labEv.Player.ReferenceHub, labEv.Size, labEv.PlayAudio, labEv.Hitmarker, labEv.IsAllowed);
            ShowingHitMarker.InvokeSafely(ev);
            labEv.Size = ev.Size;
            labEv.PlayAudio = ev.ShouldPlayAudio;
            labEv.Hitmarker = ev.HitmarkerType;
            labEv.IsAllowed = ev.IsAllowed;
        }

        /// <summary>
        /// Called before Emergency Release Button is pressed.
        /// </summary>
        /// <param name="ev">The <see cref="InteractingEmergencyButtonEventArgs"/> instance.</param>
        public static void OnInteractingEmergencyButton(InteractingEmergencyButtonEventArgs ev) => InteractingEmergencyButton.InvokeSafely(ev);

        /// <summary>
        /// Called after a 1576 transmission has ended.
        /// </summary>
        /// <param name="ev">The <see cref="Scp1576TransmissionEndedEventArgs"/> instance.</param>
        public static void OnScp1576TransmissionEnded(Scp1576TransmissionEndedEventArgs ev) => Scp1576TransmissionEnded.InvokeSafely(ev);

        /// <summary>
        /// Called before new information about wearables is sent to clients.
        /// </summary>
        /// <param name="ev">The <see cref="ChangingWearablesEventArgs"/> instance.</param>
        public static void OnChangingWearables(ChangingWearablesEventArgs ev) => ChangingWearables.InvokeSafely(ev);

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/> interacts with a phone.
        /// </summary>
        /// <param name="ev">The <see cref="InteractingPhoneEventArgs"/> instance.</param>
        public static void OnInteractingPhone(InteractingPhoneEventArgs ev) => InteractingPhone.InvokeSafely(ev);

        /// <summary>
        /// Called before a <see cref="API.Features.Player"/> talks through a phone.
        /// </summary>
        /// <param name="ev">The <see cref="TalkingPhoneEventArgs"/> instance.</param>
        public static void OnTalkingPhone(TalkingPhoneEventArgs ev) => TalkingPhone.InvokeSafely(ev);

        /// <summary>
        /// Raises <see cref="TriggeringMetalGate"/> for a manual alarm.
        /// </summary>
        /// <param name="gate">The metal gate.</param>
        /// <param name="player">The player triggering the alarm.</param>
        /// <returns>Whether the gate should sound its alarm.</returns>
        internal static bool OnPlayerAlarmRequested(API.Features.Hazards.MetalGate gate, API.Features.Player player)
        {
            if (!TriggeringMetalGate.Patched)
                return true;

            TriggeringMetalGateEventArgs ev = new(player, gate);

            OnTriggeringMetalGate(ev);

            return ev.IsAllowed;
        }

        private static IEnumerator<float> WaitForMouseLookAndApply(FirstPersonMovementModule fpcModule, Vector2 rotation)
        {
            yield return Timing.WaitUntilFalse(() => fpcModule != null && fpcModule.MouseLook == null);

            if (fpcModule == null)
                yield break;

            yield return Timing.WaitForOneFrame;

            fpcModule.ServerOverrideRotation(rotation);
        }

        /// <summary>
        /// Raises <see cref="PickingUpItem"/> for one of LabAPI's pickup events.
        /// </summary>
        /// <param name="ev">The LabAPI event, for its IsAllowed.</param>
        /// <param name="player">The player picking up.</param>
        /// <param name="pickup">The pickup.</param>
        private static void RaisePickingUpItem(ICancellableEvent ev, LabApi.Features.Wrappers.Player player, ItemPickupBase pickup)
        {
            if (!PickingUpItem.Patched || pickup == null)
                return;

            PickingUpItemEventArgs exiledEv = new(player.ReferenceHub, pickup, ev.IsAllowed);
            PickingUpItem.InvokeSafely(exiledEv);

            ev.IsAllowed = exiledEv.IsAllowed;
        }
    }
}