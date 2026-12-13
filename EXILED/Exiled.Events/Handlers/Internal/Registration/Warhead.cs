// -----------------------------------------------------------------------
// <copyright file="Warhead.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Handlers.Internal.Registration
{
    using LabApi.Events.Handlers;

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
            WarheadEvents.Starting += Handlers.Warhead.OnStarting;
            WarheadEvents.Stopping += Handlers.Warhead.OnStopping;
            WarheadEvents.Detonating += Handlers.Warhead.OnDetonating;
            WarheadEvents.Detonated += Handlers.Warhead.OnDetonated;
            PlayerEvents.InteractingWarheadLever += Handlers.Warhead.OnChangingLeverStatus;
            ServerEvents.DeadmanSequenceActivating += Handlers.Warhead.OnDeadmanSwitchInitiating;
        }

        /// <summary>
        /// Unsubscribes the warhead handlers.
        /// </summary>
        public static void Unregister()
        {
            WarheadEvents.Starting -= Handlers.Warhead.OnStarting;
            WarheadEvents.Stopping -= Handlers.Warhead.OnStopping;
            WarheadEvents.Detonating -= Handlers.Warhead.OnDetonating;
            WarheadEvents.Detonated -= Handlers.Warhead.OnDetonated;
            PlayerEvents.InteractingWarheadLever -= Handlers.Warhead.OnChangingLeverStatus;
            ServerEvents.DeadmanSequenceActivating -= Handlers.Warhead.OnDeadmanSwitchInitiating;
        }
    }
}