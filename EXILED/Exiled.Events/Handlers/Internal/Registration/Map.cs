// -----------------------------------------------------------------------
// <copyright file="Map.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Handlers.Internal.Registration
{
    using LabApi.Events.Handlers;

    /// <summary>
    /// Registers the <see cref="Handlers.Map"/> methods that are fed by LabAPI events and game delegates.
    /// </summary>
    internal static class Map
    {
        /// <summary>
        /// Subscribes the map handlers.
        /// </summary>
        public static void Register()
        {
            ServerEvents.ProjectileExploding += Handlers.Map.OnSpawningGrenadeEffect;
            ServerEvents.GeneratorActivating += Handlers.Map.OnGeneratorActivating;
            ServerEvents.GeneratorActivating += Handlers.Map.OnEmergencyGeneratorActivating;
            ServerEvents.GeneratorActivated += Handlers.Map.OnEmergencyGeneratorActivated;
            ServerEvents.LczDecontaminationAnnounced += Handlers.Map.OnAnnouncingDecontamination;
            ServerEvents.LczDecontaminationStarting += Handlers.Map.OnDecontaminating;
            ServerEvents.ElevatorSequenceChanged += Handlers.Map.OnElevatorSequencesUpdated;
        }

        /// <summary>
        /// Unsubscribes the map handlers.
        /// </summary>
        public static void Unregister()
        {
            ServerEvents.ProjectileExploding -= Handlers.Map.OnSpawningGrenadeEffect;
            ServerEvents.GeneratorActivating -= Handlers.Map.OnGeneratorActivating;
            ServerEvents.GeneratorActivating -= Handlers.Map.OnEmergencyGeneratorActivating;
            ServerEvents.GeneratorActivated -= Handlers.Map.OnEmergencyGeneratorActivated;
            ServerEvents.LczDecontaminationAnnounced -= Handlers.Map.OnAnnouncingDecontamination;
            ServerEvents.LczDecontaminationStarting -= Handlers.Map.OnDecontaminating;
            ServerEvents.ElevatorSequenceChanged -= Handlers.Map.OnElevatorSequencesUpdated;
        }
    }
}