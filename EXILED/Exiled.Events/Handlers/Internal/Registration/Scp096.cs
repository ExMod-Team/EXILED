// -----------------------------------------------------------------------
// <copyright file="Scp096.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Handlers.Internal.Registration
{
    using LabApi.Events.Handlers;

    /// <summary>
    /// Registers the <see cref="Handlers.Scp096"/> methods that are fed by LabAPI events and game delegates.
    /// </summary>
    internal static class Scp096
    {
        /// <summary>
        /// Subscribes the SCP-096 handlers.
        /// </summary>
        public static void Register()
        {
            Scp096Events.AddingTarget += Handlers.Scp096.OnAddingTarget;
            Scp096Events.Enraging += Handlers.Scp096.OnEnraging;
            Scp096Events.PryingGate += Handlers.Scp096.OnStartPryingGate;
            Scp096Events.Charging += Handlers.Scp096.OnCharging;
            Scp096Events.TryingNotToCry += Handlers.Scp096.OnTryingNotToCry;
        }

        /// <summary>
        /// Unsubscribes the SCP-096 handlers.
        /// </summary>
        public static void Unregister()
        {
            Scp096Events.AddingTarget -= Handlers.Scp096.OnAddingTarget;
            Scp096Events.Enraging -= Handlers.Scp096.OnEnraging;
            Scp096Events.PryingGate -= Handlers.Scp096.OnStartPryingGate;
            Scp096Events.Charging -= Handlers.Scp096.OnCharging;
            Scp096Events.TryingNotToCry -= Handlers.Scp096.OnTryingNotToCry;
        }
    }
}