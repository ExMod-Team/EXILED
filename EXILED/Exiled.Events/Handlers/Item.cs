// -----------------------------------------------------------------------
// <copyright file="Item.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Handlers
{
#pragma warning disable SA1623 // Property summary documentation should match accessors

    using Exiled.API.Features.Items;
    using Exiled.Events.EventArgs.Item;
    using Exiled.Events.Features;

    using InventorySystem.Items;
    using InventorySystem.Items.Firearms.Attachments;
    using InventorySystem.Items.Jailbird;

    using LabApi.Events.Arguments.PlayerEvents;

    /// <summary>
    /// Item related events.
    /// </summary>
    public static class Item
    {
        /// <summary>
        /// Invoked before the ammo of an firearm are changed.
        /// </summary>
        public static Event<ChangingAmmoEventArgs> ChangingAmmo { get; set; } = new();

        /// <summary>
        /// Invoked before item attachments are changed.
        /// </summary>
        public static Event<ChangingAttachmentsEventArgs> ChangingAttachments { get; set; } = new();

        /// <summary>
        /// Invoked before receiving a preference.
        /// </summary>
        public static Event<ReceivingPreferenceEventArgs> ReceivingPreference { get; set; } = new();

        /// <summary>
        /// Invoked when a metal gate checks a pickup or an alarm is requested for that pickup.
        /// </summary>
        public static Event<PickupTriggeringMetalGateEventArgs> PickupTriggeringMetalGate { get; set; } = new();

        /// <summary>
        /// Invoked before an outline is added to a pickup.
        /// </summary>
        public static Event<AddingPickupOutlineEventArgs> AddingPickupOutline { get; set; } = new();

        /// <summary>
        /// Invoked after an outline is added to a pickup.
        /// </summary>
        public static Event<AddedPickupOutlineEventArgs> AddedPickupOutline { get; set; } = new();

        /// <summary>
        /// Invoked before an outline is removed from a pickup.
        /// </summary>
        public static Event<RemovingPickupOutlineEventArgs> RemovingPickupOutline { get; set; } = new();

        /// <summary>
        /// Invoked after an outline is removed from a pickup.
        /// </summary>
        public static Event<RemovedPickupOutlineEventArgs> RemovedPickupOutline { get; set; } = new();

        /// <summary>
        /// Invoked before a keycard interacts with a door.
        /// </summary>
        /// <seealso cref="Player.InteractingDoor"/>
        public static Event<KeycardInteractingEventArgs> KeycardInteracting { get; set; } = new();

        /// <summary>
        /// Invoked before a melee item is swung.
        /// </summary>
        public static Event<SwingingEventArgs> Swinging { get; set; } = new();

        /// <summary>
        /// Invoked when a <see cref="Jailbird"/> starts charging.
        /// </summary>
        public static Event<ChargingJailbirdEventArgs> ChargingJailbird { get; set; } = new();

        /// <summary>
        /// Invoked after a <see cref="Jailbird"/> finishes charging.
        /// </summary>
        public static Event<JailbirdChargeCompleteEventArgs> JailbirdChargeComplete { get; set; } = new();

        /// <summary>
        /// Invoked before a radio pickup is draining battery.
        /// </summary>
        public static Event<UsingRadioPickupBatteryEventArgs> UsingRadioPickupBattery { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="API.Features.Pickups.MicroHIDPickup"/> state is changed.
        /// </summary>
        public static Event<ChangingMicroHIDPickupStateEventArgs> ChangingMicroHIDPickupState { get; set; } = new();

        /// <summary>
        /// Invoked before item inspection is started.
        /// </summary>
        public static Event<InspectingItemEventArgs> InspectingItem { get; set; } = new();

        /// <summary>
        /// Invoked after item inspection is started.
        /// </summary>
        public static Event<InspectedItemEventArgs> InspectedItem { get; set; } = new();

        /// <summary>
        /// Invoked before a <see cref="ItemType.ParticleDisruptor"/> firing while on the ground.
        /// <remarks>The client will still see all effects, like sounds and shoot.</remarks>
        /// </summary>
        public static Event<DisruptorFiringEventArgs> DisruptorFiring { get; set; } = new();

        /// <summary>
        /// Invoked before the Jailbird's <see cref="JailbirdWearState"/> is changed.
        /// </summary>
        public static Event<JailbirdChangingWearStateEventArgs> JailbirdChangingWearState { get; set; } = new();

        /// <summary>
        /// Invoked after the Jailbird's <see cref="JailbirdWearState"/> is changed.
        /// </summary>
        public static Event<JailbirdChangedWearStateEventArgs> JailbirdChangedWearState { get; set; } = new();

        /// <summary>
        /// Invoked before a marshmallow man punches.
        /// </summary>
        public static Event<PunchingEventArgs> Punching { get; set; } = new();

        /// <summary>
        /// Invoked before a marshmallow man cackles.
        /// </summary>
        public static Event<CacklingEventArgs> Cackling { get; set; } = new();

        /// <summary>
        /// Called before the Jailbird's <see cref="JailbirdWearState"/> is changed.
        /// </summary>
        /// <param name="ev">The <see cref="JailbirdChangingWearStateEventArgs"/> instance.</param>
        public static void OnJailbirdStateChanging(JailbirdChangingWearStateEventArgs ev) => JailbirdChangingWearState.InvokeSafely(ev);

        /// <summary>
        /// Called after the Jailbird's <see cref="JailbirdWearState"/> is changed.
        /// </summary>
        /// <param name="ev">The <see cref="JailbirdChangedWearStateEventArgs"/> instance.</param>
        public static void OnJailbirdStateChanged(JailbirdChangedWearStateEventArgs ev) => JailbirdChangedWearState.InvokeSafely(ev);

        /// <summary>
        /// Called before a <see cref="ItemType.ParticleDisruptor"/> firing while on the ground.
        /// WARNING: Client still receive the shoot sound AND the ammo is still removed. (even if <see cref="DisruptorFiringEventArgs.IsAllowed"/> = false).
        /// </summary>
        /// <param name="ev">The <see cref="DisruptorFiringEventArgs"/> instance.</param>
        public static void OnDisruptorFiring(DisruptorFiringEventArgs ev) => DisruptorFiring.InvokeSafely(ev);

        /// <summary>
        /// Called before the ammo of an firearm is changed.
        /// </summary>
        /// <param name="ev">The <see cref="ChangingAmmoEventArgs"/> instance.</param>
        public static void OnChangingAmmo(ChangingAmmoEventArgs ev) => ChangingAmmo.InvokeSafely(ev);

        /// <summary>
        /// Called before item attachments are changed.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerChangingAttachmentsEventArgs" /> instance.</param>
        public static void OnChangingAttachments(PlayerChangingAttachmentsEventArgs ev)
        {
            if (!ChangingAttachments.Patched)
                return;

            AttachmentsChangeRequest request = new()
            {
                WeaponSerial = ev.FirearmItem.Serial,
                AttachmentsCode = ev.NewAttachments,
            };

            ChangingAttachmentsEventArgs exiledEv = new(request)
            {
                IsAllowed = ev.IsAllowed,
            };

            ChangingAttachments.InvokeSafely(exiledEv);

            ev.NewAttachments = exiledEv.NewCode;
            ev.IsAllowed = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called before receiving a preference.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerSendingAttachmentsPrefsEventArgs" /> instance.</param>
        public static void OnReceivingPreference(PlayerSendingAttachmentsPrefsEventArgs ev)
        {
            if (!ReceivingPreference.Patched)
                return;

            ReceivingPreferenceEventArgs exiledEv = new(API.Features.Player.Get(ev.Player?.ReferenceHub), ev.FirearmType, ev.OldAttachments, ev.NewAttachments, ev.IsAllowed);
            ReceivingPreference.InvokeSafely(exiledEv);

            ev.NewAttachments = exiledEv.NewCode;
            ev.IsAllowed = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called when a metal gate checks a pickup or an alarm is requested for that pickup.
        /// </summary>
        /// <param name="ev">The <see cref="PickupTriggeringMetalGateEventArgs"/> instance.</param>
        public static void OnPickupTriggeringMetalGate(PickupTriggeringMetalGateEventArgs ev) => PickupTriggeringMetalGate.InvokeSafely(ev);

        /// <summary>
        /// Called before an outline is added to a pickup.
        /// </summary>
        /// <param name="ev">The <see cref="AddingPickupOutlineEventArgs"/> instance.</param>
        public static void OnAddingPickupOutline(AddingPickupOutlineEventArgs ev) => AddingPickupOutline.InvokeSafely(ev);

        /// <summary>
        /// Called after an outline is added to a pickup.
        /// </summary>
        /// <param name="ev">The <see cref="AddedPickupOutlineEventArgs"/> instance.</param>
        public static void OnAddedPickupOutline(AddedPickupOutlineEventArgs ev) => AddedPickupOutline.InvokeSafely(ev);

        /// <summary>
        /// Called before an outline is removed from a pickup.
        /// </summary>
        /// <param name="ev">The <see cref="RemovingPickupOutlineEventArgs"/> instance.</param>
        public static void OnRemovingPickupOutline(RemovingPickupOutlineEventArgs ev) => RemovingPickupOutline.InvokeSafely(ev);

        /// <summary>
        /// Called after an outline is removed from a pickup.
        /// </summary>
        /// <param name="ev">The <see cref="RemovedPickupOutlineEventArgs"/> instance.</param>
        public static void OnRemovedPickupOutline(RemovedPickupOutlineEventArgs ev) => RemovedPickupOutline.InvokeSafely(ev);

        /// <summary>
        /// Called before keycard interacts with a door.
        /// </summary>
        /// <param name="ev">The <see cref="KeycardInteractingEventArgs"/> instance.</param>
        public static void OnKeycardInteracting(KeycardInteractingEventArgs ev) => KeycardInteracting.InvokeSafely(ev);

        /// <summary>
        /// Called before the server processes a <see cref="Jailbird"/> message: raises <see cref="Swinging"/>, <see cref="ChargingJailbird"/> or <see cref="JailbirdChargeComplete"/>.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerProcessingJailbirdMessageEventArgs"/> instance.</param>
        public static void OnProcessingJailbirdMessage(PlayerProcessingJailbirdMessageEventArgs ev)
        {
            if (ev.JailbirdItem?.Base is not JailbirdItem jailbird)
                return;

            switch (ev.Message)
            {
                case JailbirdMessageType.AttackTriggered when Swinging.Patched:
                    SwingingEventArgs swingingEv = new(ev.Player.ReferenceHub, jailbird, ev.IsAllowed);
                    Swinging.InvokeSafely(swingingEv);

                    ev.IsAllowed = swingingEv.IsAllowed;
                    break;

                case JailbirdMessageType.ChargeLoadTriggered when ChargingJailbird.Patched:
                    ChargingJailbirdEventArgs chargingEv = new(ev.Player.ReferenceHub, jailbird, ev.IsAllowed);
                    ChargingJailbird.InvokeSafely(chargingEv);

                    if (ev.IsAllowed && !chargingEv.IsAllowed)
                    {
                        chargingEv.Player.RemoveHeldItem(destroy: false);
                        chargingEv.Player.CurrentItem = chargingEv.Item;
                    }

                    ev.IsAllowed = chargingEv.IsAllowed;
                    break;

                case JailbirdMessageType.ChargeStarted when JailbirdChargeComplete.Patched:
                    JailbirdChargeCompleteEventArgs chargeCompleteEv = new(ev.Player.ReferenceHub, jailbird, ev.IsAllowed);
                    JailbirdChargeComplete.InvokeSafely(chargeCompleteEv);

                    if (ev.IsAllowed && !chargeCompleteEv.IsAllowed)
                    {
                        chargeCompleteEv.Player.RemoveHeldItem(destroy: false);
                        chargeCompleteEv.Player.AddItem(chargeCompleteEv.Item);
                    }

                    ev.IsAllowed = chargeCompleteEv.IsAllowed;
                    break;
            }
        }

        /// <summary>
        /// Called before radio pickup is draining battery.
        /// </summary>
        /// <param name="ev">The <see cref="UsingRadioPickupBatteryEventArgs"/> instance.</param>
        public static void OnUsingRadioPickupBattery(UsingRadioPickupBatteryEventArgs ev) => UsingRadioPickupBattery.InvokeSafely(ev);

        /// <summary>
        /// Called before a <see cref="API.Features.Pickups.MicroHIDPickup"/> state is changed.
        /// </summary>
        /// <param name="ev">The <see cref="ChangingMicroHIDPickupStateEventArgs"/> instance.</param>
        public static void OnChangingMicroHIDPickupState(ChangingMicroHIDPickupStateEventArgs ev) => ChangingMicroHIDPickupState.InvokeSafely(ev);

        /// <summary>
        /// Called before item inspection is started.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerInspectingItemEventArgs"/> instance.</param>
        public static void OnInspectingItem(PlayerInspectingItemEventArgs ev)
        {
            if (!InspectingItem.Patched)
                return;

            ev.IsAllowed = InvokeInspecting(ev.Item.Base, ev.IsAllowed);
        }

        /// <summary>
        /// Called before keycard inspection is started.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerInspectingKeycardEventArgs"/> instance.</param>
        public static void OnInspectingItem(PlayerInspectingKeycardEventArgs ev)
        {
            if (!InspectingItem.Patched)
                return;

            ev.IsAllowed = InvokeInspecting(ev.KeycardItem.Base, ev.IsAllowed);
        }

        /// <summary>
        /// Called after item inspection is started.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerInspectedItemEventArgs"/> instance.</param>
        public static void OnInspectedItem(PlayerInspectedItemEventArgs ev)
        {
            if (!InspectedItem.Patched)
                return;

            InspectedItem.InvokeSafely(new InspectedItemEventArgs(ev.Item.Base));
        }

        /// <summary>
        /// Called after keycard inspection is started.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerInspectedKeycardEventArgs"/> instance.</param>
        public static void OnInspectedItem(PlayerInspectedKeycardEventArgs ev)
        {
            if (!InspectedItem.Patched)
                return;

            InspectedItem.InvokeSafely(new InspectedItemEventArgs(ev.KeycardItem.Base));
        }

        /// <summary>
        /// Called before a marshmallow man punches.
        /// </summary>
        /// <param name="ev">The <see cref="PunchingEventArgs"/> instance.</param>
        public static void OnPunching(PunchingEventArgs ev) => Punching.InvokeSafely(ev);

        /// <summary>
        /// Called before a marshmallow man cackles.
        /// </summary>
        /// <param name="ev">The <see cref="CacklingEventArgs"/> instance.</param>
        public static void OnCackling(CacklingEventArgs ev) => Cackling.InvokeSafely(ev);

        /// <summary>
        /// Raises <see cref="PickupTriggeringMetalGate"/> for a manual alarm.
        /// </summary>
        /// <param name="gate">The metal gate.</param>
        /// <param name="pickup">The pickup triggering the alarm.</param>
        /// <returns>Whether the gate should sound its alarm.</returns>
        internal static bool OnPickupAlarmRequested(API.Features.Hazards.MetalGate gate, API.Features.Pickups.Pickup pickup)
        {
            if (!PickupTriggeringMetalGate.Patched)
                return true;

            PickupTriggeringMetalGateEventArgs ev = new(pickup, gate);

            OnPickupTriggeringMetalGate(ev);

            return ev.IsAllowed;
        }

        private static bool InvokeInspecting(ItemBase item, bool isAllowed)
        {
            InspectingItemEventArgs exiledEv = new(item, isAllowed);
            InspectingItem.InvokeSafely(exiledEv);

            return exiledEv.IsAllowed;
        }
    }
}