// -----------------------------------------------------------------------
// <copyright file="Scp914.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Handlers
{
#pragma warning disable SA1623 // Property summary documentation should match accessors

    using Exiled.Events.EventArgs.Scp914;
    using Exiled.Events.Features;

    using LabApi.Events.Arguments.Scp914Events;

    /// <summary>
    /// Handles SCP-914 related events.
    /// </summary>
    public static class Scp914
    {
        /// <summary>
        /// Invoked before SCP-914 upgrades a Pickup.
        /// </summary>
        public static Event<UpgradingPickupEventArgs> UpgradingPickup { get; set; } = new();

        /// <summary>
        /// Invoked after SCP-914 upgrades a Pickup.
        /// </summary>
        public static Event<UpgradedPickupEventArgs> UpgradedPickup { get; set; } = new();

        /// <summary>
        /// Invoked before SCP-914 upgrades an item in a player's inventory.
        /// </summary>
        public static Event<UpgradingInventoryItemEventArgs> UpgradingInventoryItem { get; set; } = new();

        /// <summary>
        /// Invoked after SCP-914 upgrades an item in a player's inventory.
        /// </summary>
        public static Event<UpgradedInventoryItemEventArgs> UpgradedInventoryItem { get; set; } = new();

        /// <summary>
        /// Invoked before SCP-914 upgrades a player.
        /// </summary>
        public static Event<UpgradingPlayerEventArgs> UpgradingPlayer { get; set; } = new();

        /// <summary>
        /// Invoked before activating the SCP-914 machine.
        /// </summary>
        public static Event<ActivatingEventArgs> Activating { get; set; } = new();

        /// <summary>
        /// Invoked before changing the SCP-914 machine knob setting.
        /// </summary>
        public static Event<ChangingKnobSettingEventArgs> ChangingKnobSetting { get; set; } = new();

        /// <summary>
        /// Called before SCP-914 upgrades a item.
        /// </summary>
        /// <param name="ev">The <see cref="Scp914ProcessingPickupEventArgs" /> instance.</param>
        public static void OnUpgradingPickup(Scp914ProcessingPickupEventArgs ev)
        {
            if (!UpgradingPickup.Patched)
                return;

            UpgradingPickupEventArgs exiledEv = new(ev.Pickup.Base, ev.NewPosition, ev.KnobSetting)
            {
                IsAllowed = ev.IsAllowed,
            };

            UpgradingPickup.InvokeSafely(exiledEv);

            ev.NewPosition = exiledEv.OutputPosition;
            ev.KnobSetting = exiledEv.KnobSetting;
            ev.IsAllowed = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called after SCP-914 upgrades a item.
        /// </summary>
        /// <param name="ev">The <see cref="UpgradedPickupEventArgs" /> instance.</param>
        public static void OnUpgradedPickup(UpgradedPickupEventArgs ev) => UpgradedPickup.InvokeSafely(ev);

        /// <summary>
        /// Called before SCP-914 upgrades an item in a player's inventory.
        /// </summary>
        /// <param name="ev">The <see cref="Scp914ProcessingInventoryItemEventArgs"/> instance.</param>
        public static void OnUpgradingInventoryItem(Scp914ProcessingInventoryItemEventArgs ev)
        {
            if (!UpgradingInventoryItem.Patched)
                return;

            UpgradingInventoryItemEventArgs exiledEv = new(API.Features.Player.Get(ev.Player.ReferenceHub), ev.Item.Base, ev.KnobSetting, ev.IsAllowed);
            UpgradingInventoryItem.InvokeSafely(exiledEv);

            ev.KnobSetting = exiledEv.KnobSetting;
            ev.IsAllowed = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called after SCP-914 upgrades an item in a player's inventory.
        /// </summary>
        /// <param name="ev">The <see cref="UpgradedInventoryItemEventArgs" /> instance.</param>
        public static void OnUpgradedInventoryItem(UpgradedInventoryItemEventArgs ev) => UpgradedInventoryItem.InvokeSafely(ev);

        /// <summary>
        /// Called before SCP-914 upgrades a player.
        /// </summary>
        /// <param name="ev">The <see cref="UpgradingPlayerEventArgs" /> instance.</param>
        public static void OnUpgradingPlayer(UpgradingPlayerEventArgs ev) => UpgradingPlayer.InvokeSafely(ev);

        /// <summary>
        /// Called before activating the SCP-914 machine.
        /// </summary>
        /// <param name="ev">The <see cref="Scp914ActivatingEventArgs"/> instance.</param>
        public static void OnActivating(Scp914ActivatingEventArgs ev)
        {
            if (!Activating.Patched)
                return;

            // EXILED's KnobSetting sets the machine's knob directly, which the game then overwrites with LabAPI's KnobSetting, so pass a change on.
            global::Scp914.Scp914KnobSetting knobSetting = API.Features.Scp914.KnobStatus;

            ActivatingEventArgs exiledEv = new(API.Features.Player.Get(ev.Player.ReferenceHub), ev.IsAllowed);
            Activating.InvokeSafely(exiledEv);

            if (API.Features.Scp914.KnobStatus != knobSetting)
                ev.KnobSetting = API.Features.Scp914.KnobStatus;

            ev.IsAllowed = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called before changing the SCP-914 machine knob setting.
        /// </summary>
        /// <param name="ev">The <see cref="Scp914KnobChangingEventArgs"/> instance.</param>
        public static void OnChangingKnobSetting(Scp914KnobChangingEventArgs ev)
        {
            if (!ChangingKnobSetting.Patched)
                return;

            ChangingKnobSettingEventArgs exiledEv = new(API.Features.Player.Get(ev.Player.ReferenceHub), ev.KnobSetting, ev.IsAllowed);
            ChangingKnobSetting.InvokeSafely(exiledEv);

            ev.KnobSetting = exiledEv.KnobSetting;
            ev.IsAllowed = exiledEv.IsAllowed;
        }
    }
}