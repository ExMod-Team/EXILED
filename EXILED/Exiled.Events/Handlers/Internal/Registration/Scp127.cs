// -----------------------------------------------------------------------
// <copyright file="Scp127.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Handlers.Internal.Registration
{
    /// <summary>
    /// Registers the <see cref="Handlers.Scp127"/> methods that are fed by LabAPI events and game delegates.
    /// </summary>
    internal static class Scp127
    {
        /// <summary>
        /// Subscribes the SCP-127 handlers.
        /// </summary>
        public static void Register()
        {
            LabApi.Events.Handlers.Scp127Events.Talking += Handlers.Scp127.OnTalking;
            LabApi.Events.Handlers.Scp127Events.Talked += Handlers.Scp127.OnTalked;
            LabApi.Events.Handlers.Scp127Events.GainingExperience += Handlers.Scp127.OnGainingExperience;
            LabApi.Events.Handlers.Scp127Events.GainExperience += Handlers.Scp127.OnGainedExperience;
        }

        /// <summary>
        /// Unsubscribes the SCP-127 handlers.
        /// </summary>
        public static void Unregister()
        {
            LabApi.Events.Handlers.Scp127Events.Talking -= Handlers.Scp127.OnTalking;
            LabApi.Events.Handlers.Scp127Events.Talked -= Handlers.Scp127.OnTalked;
            LabApi.Events.Handlers.Scp127Events.GainingExperience -= Handlers.Scp127.OnGainingExperience;
            LabApi.Events.Handlers.Scp127Events.GainExperience -= Handlers.Scp127.OnGainedExperience;
        }
    }
}