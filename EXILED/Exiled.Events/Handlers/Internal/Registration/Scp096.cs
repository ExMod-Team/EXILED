// -----------------------------------------------------------------------
// <copyright file="Scp096.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Handlers.Internal.Registration
{
    /// <summary>
    /// Registers the <see cref="Handlers.Scp096"/> methods that are fed by LabAPI events and game delegates.
    /// </summary>
    internal static class Scp096
    {
        /// <summary>
        /// Subscribes the SCP-096 handlers.
        /// </summary>
        public static void Register()
        {
            LabApi.Events.Handlers.Scp096Events.AddingTarget += Handlers.Scp096.OnAddingTarget;
        }

        /// <summary>
        /// Unsubscribes the SCP-096 handlers.
        /// </summary>
        public static void Unregister()
        {
            LabApi.Events.Handlers.Scp096Events.AddingTarget -= Handlers.Scp096.OnAddingTarget;
        }
    }
}