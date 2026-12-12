// -----------------------------------------------------------------------
// <copyright file="Scp173.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Handlers.Internal.Registration
{
    using LabApi.Events.Handlers;

    /// <summary>
    /// Registers the <see cref="Handlers.Scp173"/> methods that are fed by LabAPI events and game delegates.
    /// </summary>
    internal static class Scp173
    {
        /// <summary>
        /// Subscribes the SCP-173 handlers.
        /// </summary>
        public static void Register()
        {
            Scp173Events.CreatingTantrum += Handlers.Scp173.OnPlacingTantrum;
            Scp173Events.BreakneckSpeedChanging += Handlers.Scp173.OnUsingBreakneckSpeeds;
            Scp173Events.AddingObserver += Handlers.Scp173.OnAddingObserver;
            Scp173Events.RemovedObserver += Handlers.Scp173.OnRemovedObserver;
        }

        /// <summary>
        /// Unsubscribes the SCP-173 handlers.
        /// </summary>
        public static void Unregister()
        {
            Scp173Events.CreatingTantrum -= Handlers.Scp173.OnPlacingTantrum;
            Scp173Events.BreakneckSpeedChanging -= Handlers.Scp173.OnUsingBreakneckSpeeds;
            Scp173Events.AddingObserver -= Handlers.Scp173.OnAddingObserver;
            Scp173Events.RemovedObserver -= Handlers.Scp173.OnRemovedObserver;
        }
    }
}