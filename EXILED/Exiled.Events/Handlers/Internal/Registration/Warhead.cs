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
            LabApi.Events.Handlers.WarheadEvents.Stopping += Handlers.Warhead.OnStopping;
        }

        /// <summary>
        /// Unsubscribes the warhead handlers.
        /// </summary>
        public static void Unregister()
        {
            LabApi.Events.Handlers.WarheadEvents.Stopping -= Handlers.Warhead.OnStopping;
        }
    }
}