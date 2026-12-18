// -----------------------------------------------------------------------
// <copyright file="Item.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Handlers.Internal.Registration
{
    using Exiled.API.Features.Hazards;

    using LabApi.Events.Handlers;

    /// <summary>
    /// Registers the <see cref="Handlers.Item"/> methods for events and callbacks.
    /// </summary>
    internal static class Item
    {
        /// <summary>
        /// Subscribes the item handlers.
        /// </summary>
        public static void Register()
        {
            MetalGate.PickupAlarmRequested = Handlers.Item.OnPickupAlarmRequested;

            PlayerEvents.ChangingAttachments += Handlers.Item.OnChangingAttachments;
            PlayerEvents.SendingAttachmentsPrefs += Handlers.Item.OnReceivingPreference;
            PlayerEvents.InspectingItem += Handlers.Item.OnInspectingItem;
            PlayerEvents.InspectingKeycard += Handlers.Item.OnInspectingItem;
            PlayerEvents.InspectedItem += Handlers.Item.OnInspectedItem;
            PlayerEvents.InspectedKeycard += Handlers.Item.OnInspectedItem;
            PlayerEvents.ProcessingJailbirdMessage += Handlers.Item.OnProcessingJailbirdMessage;
        }

        /// <summary>
        /// Unsubscribes the item handlers.
        /// </summary>
        public static void Unregister()
        {
            MetalGate.PickupAlarmRequested = null;

            PlayerEvents.ChangingAttachments -= Handlers.Item.OnChangingAttachments;
            PlayerEvents.SendingAttachmentsPrefs -= Handlers.Item.OnReceivingPreference;
            PlayerEvents.InspectingItem -= Handlers.Item.OnInspectingItem;
            PlayerEvents.InspectingKeycard -= Handlers.Item.OnInspectingItem;
            PlayerEvents.InspectedItem -= Handlers.Item.OnInspectedItem;
            PlayerEvents.InspectedKeycard -= Handlers.Item.OnInspectedItem;
            PlayerEvents.ProcessingJailbirdMessage -= Handlers.Item.OnProcessingJailbirdMessage;
        }
    }
}