// -----------------------------------------------------------------------
// <copyright file="Scp049.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Handlers.Internal.Registration
{
    using LabApi.Events.Handlers;

    /// <summary>
    /// Registers the <see cref="Handlers.Scp049"/> methods that are fed by LabAPI events and game delegates.
    /// </summary>
    internal static class Scp049
    {
        /// <summary>
        /// Subscribes the SCP-049 handlers.
        /// </summary>
        public static void Register()
        {
            Scp049Events.ResurrectingBody += Handlers.Scp049.OnFinishingRecall;
            Scp049Events.StartingResurrection += Handlers.Scp049.OnStartingRecall;
            Scp049Events.Attacking += Handlers.Scp049.OnAttacking;
        }

        /// <summary>
        /// Unsubscribes the SCP-049 handlers.
        /// </summary>
        public static void Unregister()
        {
            Scp049Events.ResurrectingBody -= Handlers.Scp049.OnFinishingRecall;
            Scp049Events.StartingResurrection -= Handlers.Scp049.OnStartingRecall;
            Scp049Events.Attacking -= Handlers.Scp049.OnAttacking;
        }
    }
}