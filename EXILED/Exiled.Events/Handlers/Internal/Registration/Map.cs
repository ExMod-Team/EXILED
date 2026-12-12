// -----------------------------------------------------------------------
// <copyright file="Map.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Handlers.Internal.Registration
{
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
            LabApi.Events.Handlers.ServerEvents.ProjectileExploding += Handlers.Map.OnSpawningGrenadeEffect;
            LabApi.Events.Handlers.ServerEvents.GeneratorActivating += Handlers.Map.OnGeneratorActivating;
            LabApi.Events.Handlers.ServerEvents.LczDecontaminationAnnounced += Handlers.Map.OnAnnouncingDecontamination;
            LabApi.Events.Handlers.ServerEvents.LczDecontaminationStarting += Handlers.Map.OnDecontaminating;
            LabApi.Events.Handlers.ServerEvents.ElevatorSequenceChanged += Handlers.Map.OnElevatorSequencesUpdated;
        }

        /// <summary>
        /// Unsubscribes the map handlers.
        /// </summary>
        public static void Unregister()
        {
            LabApi.Events.Handlers.ServerEvents.ProjectileExploding -= Handlers.Map.OnSpawningGrenadeEffect;
            LabApi.Events.Handlers.ServerEvents.GeneratorActivating -= Handlers.Map.OnGeneratorActivating;
            LabApi.Events.Handlers.ServerEvents.LczDecontaminationAnnounced -= Handlers.Map.OnAnnouncingDecontamination;
            LabApi.Events.Handlers.ServerEvents.LczDecontaminationStarting -= Handlers.Map.OnDecontaminating;
            LabApi.Events.Handlers.ServerEvents.ElevatorSequenceChanged -= Handlers.Map.OnElevatorSequencesUpdated;
        }
    }
}