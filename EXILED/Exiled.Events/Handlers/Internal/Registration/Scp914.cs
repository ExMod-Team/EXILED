// -----------------------------------------------------------------------
// <copyright file="Scp914.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Handlers.Internal.Registration
{
    using LabApi.Events.Handlers;

    /// <summary>
    /// Registers the <see cref="Handlers.Scp914"/> methods that are fed by LabAPI events and game delegates.
    /// </summary>
    internal static class Scp914
    {
        /// <summary>
        /// Subscribes the SCP-914 handlers.
        /// </summary>
        public static void Register()
        {
            Scp914Events.ProcessingPickup += Handlers.Scp914.OnUpgradingPickup;
            Scp914Events.Activating += Handlers.Scp914.OnActivating;
            Scp914Events.KnobChanging += Handlers.Scp914.OnChangingKnobSetting;
            Scp914Events.ProcessingInventoryItem += Handlers.Scp914.OnUpgradingInventoryItem;
        }

        /// <summary>
        /// Unsubscribes the SCP-914 handlers.
        /// </summary>
        public static void Unregister()
        {
            Scp914Events.ProcessingPickup -= Handlers.Scp914.OnUpgradingPickup;
            Scp914Events.Activating -= Handlers.Scp914.OnActivating;
            Scp914Events.KnobChanging -= Handlers.Scp914.OnChangingKnobSetting;
            Scp914Events.ProcessingInventoryItem -= Handlers.Scp914.OnUpgradingInventoryItem;
        }
    }
}