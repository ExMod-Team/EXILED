// -----------------------------------------------------------------------
// <copyright file="Warhead.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Handlers.Internal.Registration
{
    /// <summary>
    /// Registers the <see cref="Handlers.Warhead"/> methods that are fed by LabAPI events and game delegates.
    /// </summary>
    internal static class Warhead
    {
        /// <summary>
        /// Subscribes the warhead handlers.
        /// </summary>
        public static void Register()
        {
            LabApi.Events.Handlers.WarheadEvents.Starting += Handlers.Warhead.OnStarting;
            LabApi.Events.Handlers.WarheadEvents.Stopping += Handlers.Warhead.OnStopping;
            LabApi.Events.Handlers.WarheadEvents.Detonating += Handlers.Warhead.OnDetonating;
            LabApi.Events.Handlers.WarheadEvents.Detonated += Handlers.Warhead.OnDetonated;
            LabApi.Events.Handlers.PlayerEvents.InteractingWarheadLever += Handlers.Warhead.OnChangingLeverStatus;
            LabApi.Events.Handlers.ServerEvents.DeadmanSequenceActivating += Handlers.Warhead.OnDeadmanSwitchInitiating;
        }

        /// <summary>
        /// Unsubscribes the warhead handlers.
        /// </summary>
        public static void Unregister()
        {
            LabApi.Events.Handlers.WarheadEvents.Starting -= Handlers.Warhead.OnStarting;
            LabApi.Events.Handlers.WarheadEvents.Stopping -= Handlers.Warhead.OnStopping;
            LabApi.Events.Handlers.WarheadEvents.Detonating -= Handlers.Warhead.OnDetonating;
            LabApi.Events.Handlers.WarheadEvents.Detonated -= Handlers.Warhead.OnDetonated;
            LabApi.Events.Handlers.PlayerEvents.InteractingWarheadLever -= Handlers.Warhead.OnChangingLeverStatus;
            LabApi.Events.Handlers.ServerEvents.DeadmanSequenceActivating -= Handlers.Warhead.OnDeadmanSwitchInitiating;
        }
    }
}