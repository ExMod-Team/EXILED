// -----------------------------------------------------------------------
// <copyright file="Scp173.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Handlers.Internal.Registration
{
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
            LabApi.Events.Handlers.Scp173Events.CreatingTantrum += Handlers.Scp173.OnPlacingTantrum;
        }

        /// <summary>
        /// Unsubscribes the SCP-173 handlers.
        /// </summary>
        public static void Unregister()
        {
            LabApi.Events.Handlers.Scp173Events.CreatingTantrum -= Handlers.Scp173.OnPlacingTantrum;
        }
    }
}