// -----------------------------------------------------------------------
// <copyright file="Scp106.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Handlers.Internal.Registration
{
    /// <summary>
    /// Registers the <see cref="Handlers.Scp106"/> methods that are fed by LabAPI events and game delegates.
    /// </summary>
    internal static class Scp106
    {
        /// <summary>
        /// Subscribes the SCP-106 handlers.
        /// </summary>
        public static void Register()
        {
            LabApi.Events.Handlers.Scp106Events.Attacking += Handlers.Scp106.OnAttacking;
            LabApi.Events.Handlers.Scp106Events.ChangingStalkMode += Handlers.Scp106.OnExitStalking;
        }

        /// <summary>
        /// Unsubscribes the SCP-106 handlers.
        /// </summary>
        public static void Unregister()
        {
            LabApi.Events.Handlers.Scp106Events.Attacking -= Handlers.Scp106.OnAttacking;
            LabApi.Events.Handlers.Scp106Events.ChangingStalkMode -= Handlers.Scp106.OnExitStalking;
        }
    }
}