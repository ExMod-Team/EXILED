// -----------------------------------------------------------------------
// <copyright file="Item.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Handlers.Internal.Registration
{
    /// <summary>
    /// Registers the <see cref="Handlers.Item"/> methods that are fed by LabAPI events and game delegates.
    /// </summary>
    internal static class Item
    {
        /// <summary>
        /// Subscribes the item handlers.
        /// </summary>
        public static void Register()
        {
            LabApi.Events.Handlers.PlayerEvents.ChangingAttachments += Handlers.Item.OnChangingAttachments;
            LabApi.Events.Handlers.PlayerEvents.SendingAttachmentsPrefs += Handlers.Item.OnReceivingPreference;
            LabApi.Events.Handlers.PlayerEvents.InspectingItem += Handlers.Item.OnInspectingItem;
            LabApi.Events.Handlers.PlayerEvents.InspectingKeycard += Handlers.Item.OnInspectingItem;
            LabApi.Events.Handlers.PlayerEvents.InspectedItem += Handlers.Item.OnInspectedItem;
            LabApi.Events.Handlers.PlayerEvents.InspectedKeycard += Handlers.Item.OnInspectedItem;
            LabApi.Events.Handlers.PlayerEvents.ProcessingJailbirdMessage += Handlers.Item.OnProcessingJailbirdMessage;
        }

        /// <summary>
        /// Unsubscribes the item handlers.
        /// </summary>
        public static void Unregister()
        {
            LabApi.Events.Handlers.PlayerEvents.ChangingAttachments -= Handlers.Item.OnChangingAttachments;
            LabApi.Events.Handlers.PlayerEvents.SendingAttachmentsPrefs -= Handlers.Item.OnReceivingPreference;
            LabApi.Events.Handlers.PlayerEvents.InspectingItem -= Handlers.Item.OnInspectingItem;
            LabApi.Events.Handlers.PlayerEvents.InspectingKeycard -= Handlers.Item.OnInspectingItem;
            LabApi.Events.Handlers.PlayerEvents.InspectedItem -= Handlers.Item.OnInspectedItem;
            LabApi.Events.Handlers.PlayerEvents.InspectedKeycard -= Handlers.Item.OnInspectedItem;
            LabApi.Events.Handlers.PlayerEvents.ProcessingJailbirdMessage -= Handlers.Item.OnProcessingJailbirdMessage;
        }
    }
}