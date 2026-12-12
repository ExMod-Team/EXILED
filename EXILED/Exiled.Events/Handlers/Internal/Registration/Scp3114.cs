// -----------------------------------------------------------------------
// <copyright file="Scp3114.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Handlers.Internal.Registration
{
    /// <summary>
    /// Registers the <see cref="Handlers.Scp3114"/> methods that are fed by LabAPI events and game delegates.
    /// </summary>
    internal static class Scp3114
    {
        /// <summary>
        /// Subscribes the SCP-3114 handlers.
        /// </summary>
        public static void Register()
        {
            LabApi.Events.Handlers.Scp3114Events.Revealing += Handlers.Scp3114.OnRevealing;
            LabApi.Events.Handlers.Scp3114Events.Revealed += Handlers.Scp3114.OnRevealed;
        }

        /// <summary>
        /// Unsubscribes the SCP-3114 handlers.
        /// </summary>
        public static void Unregister()
        {
            LabApi.Events.Handlers.Scp3114Events.Revealing -= Handlers.Scp3114.OnRevealing;
            LabApi.Events.Handlers.Scp3114Events.Revealed -= Handlers.Scp3114.OnRevealed;
        }
    }
}