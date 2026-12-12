// -----------------------------------------------------------------------
// <copyright file="Scp079.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Handlers.Internal.Registration
{
    /// <summary>
    /// Registers the <see cref="Handlers.Scp079"/> methods that are fed by LabAPI events and game delegates.
    /// </summary>
    internal static class Scp079
    {
        /// <summary>
        /// Subscribes the SCP-079 handlers.
        /// </summary>
        public static void Register()
        {
            LabApi.Events.Handlers.Scp079Events.Recontained += Handlers.Scp079.OnRecontained;
        }

        /// <summary>
        /// Unsubscribes the SCP-079 handlers.
        /// </summary>
        public static void Unregister()
        {
            LabApi.Events.Handlers.Scp079Events.Recontained -= Handlers.Scp079.OnRecontained;
        }
    }
}