// -----------------------------------------------------------------------
// <copyright file="Scp1509.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Handlers.Internal.Registration
{
    /// <summary>
    /// Registers the <see cref="Handlers.Scp1509"/> methods that are fed by LabAPI events and game delegates.
    /// </summary>
    internal static class Scp1509
    {
        /// <summary>
        /// Subscribes the SCP-1509 handlers.
        /// </summary>
        public static void Register()
        {
            LabApi.Events.Handlers.PlayerEvents.Scp1509Resurrecting += Handlers.Scp1509.OnResurrecting;
        }

        /// <summary>
        /// Unsubscribes the SCP-1509 handlers.
        /// </summary>
        public static void Unregister()
        {
            LabApi.Events.Handlers.PlayerEvents.Scp1509Resurrecting -= Handlers.Scp1509.OnResurrecting;
        }
    }
}