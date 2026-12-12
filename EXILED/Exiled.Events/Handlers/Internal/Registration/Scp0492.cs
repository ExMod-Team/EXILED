// -----------------------------------------------------------------------
// <copyright file="Scp0492.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Handlers.Internal.Registration
{
    /// <summary>
    /// Registers the <see cref="Handlers.Scp0492"/> methods that are fed by LabAPI events and game delegates.
    /// </summary>
    internal static class Scp0492
    {
        /// <summary>
        /// Subscribes the SCP-049-2 handlers.
        /// </summary>
        public static void Register()
        {
            LabApi.Events.Handlers.Scp0492Events.StartingConsumingCorpse += Handlers.Scp0492.OnConsumingCorpse;
            LabApi.Events.Handlers.Scp0492Events.ConsumingCorpse += Handlers.Scp0492.OnConsumedCorpse;
        }

        /// <summary>
        /// Unsubscribes the SCP-049-2 handlers.
        /// </summary>
        public static void Unregister()
        {
            LabApi.Events.Handlers.Scp0492Events.StartingConsumingCorpse -= Handlers.Scp0492.OnConsumingCorpse;
            LabApi.Events.Handlers.Scp0492Events.ConsumingCorpse -= Handlers.Scp0492.OnConsumedCorpse;
        }
    }
}