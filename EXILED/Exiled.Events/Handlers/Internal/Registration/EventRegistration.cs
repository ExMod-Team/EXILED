// -----------------------------------------------------------------------
// <copyright file="EventRegistration.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Handlers.Internal.Registration
{
    /// <summary>
    /// Subscribes and unsubscribes the methods of each <c>Handlers</c> class that are fed by LabAPI events and game delegates.
    /// Each location has its own class, matching the files in <c>Handlers</c>.
    /// Handlers in <c>Handlers.Internal</c> are registered separately by <see cref="InternalHandlers"/>.
    /// </summary>
    internal static class EventRegistration
    {
        /// <summary>
        /// Subscribes all location handlers. Called once the event patches are applied.
        /// </summary>
        public static void Register()
        {
            Item.Register();
            Map.Register();
            Player.Register();
            Scp049.Register();
            Scp0492.Register();
            Scp079.Register();
            Scp096.Register();
            Scp106.Register();
            Scp127.Register();
            Scp1509.Register();
            Scp173.Register();
            Scp3114.Register();
            Scp914.Register();
            Scp939.Register();
            Server.Register();
            Warhead.Register();
        }

        /// <summary>
        /// Unsubscribes all location handlers.
        /// </summary>
        public static void Unregister()
        {
            Item.Unregister();
            Map.Unregister();
            Player.Unregister();
            Scp049.Unregister();
            Scp0492.Unregister();
            Scp079.Unregister();
            Scp096.Unregister();
            Scp106.Unregister();
            Scp127.Unregister();
            Scp1509.Unregister();
            Scp173.Unregister();
            Scp3114.Unregister();
            Scp914.Unregister();
            Scp939.Unregister();
            Server.Unregister();
            Warhead.Unregister();
        }
    }
}