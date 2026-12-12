// -----------------------------------------------------------------------
// <copyright file="Scp939.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Handlers.Internal.Registration
{
    /// <summary>
    /// Registers the <see cref="Handlers.Scp939"/> methods that are fed by LabAPI events and game delegates.
    /// </summary>
    internal static class Scp939
    {
        /// <summary>
        /// Subscribes the SCP-939 handlers.
        /// </summary>
        public static void Register()
        {
            LabApi.Events.Handlers.Scp939Events.Lunging += Handlers.Scp939.OnLunging;
            LabApi.Events.Handlers.Scp939Events.CreatedAmnesticCloud += Handlers.Scp939.OnPlacedAmnesticCloud;
        }

        /// <summary>
        /// Unsubscribes the SCP-939 handlers.
        /// </summary>
        public static void Unregister()
        {
            LabApi.Events.Handlers.Scp939Events.Lunging -= Handlers.Scp939.OnLunging;
            LabApi.Events.Handlers.Scp939Events.CreatedAmnesticCloud -= Handlers.Scp939.OnPlacedAmnesticCloud;
        }
    }
}