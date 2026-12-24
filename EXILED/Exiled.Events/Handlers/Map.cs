// -----------------------------------------------------------------------
// <copyright file="Map.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Handlers
{
#pragma warning disable SA1623 // Property summary documentation should match accessors

    using Exiled.API.Features.Pickups;
    using Exiled.API.Features.Pickups.Projectiles;
    using Exiled.Events.EventArgs.Map;
    using Exiled.Events.Features;

    using LabApi.Events.Arguments.ServerEvents;

    using LightContainmentZoneDecontamination;

    using MapGeneration.Distributors;

    using GeneratorActivatedEventArgs = EventArgs.Map.GeneratorActivatedEventArgs;
    using GeneratorActivatingEventArgs = EventArgs.Map.GeneratorActivatingEventArgs;
    using PickupDestroyedEventArgs = EventArgs.Map.PickupDestroyedEventArgs;

    /// <summary>
    /// Map related events.
    /// </summary>
    public static class Map
    {
        /// <summary>
        /// Invoked before placing bullet holes.
        /// </summary>
        public static Event<PlacingBulletHoleEventArgs> PlacingBulletHole { get; set; } = new();

        /// <summary>
        /// Invoked before announcing the light containment zone decontamination.
        /// </summary>
        public static Event<AnnouncingDecontaminationEventArgs> AnnouncingDecontamination { get; set; } = new();

        /// <summary>
        /// Invoked before announcing an SCP termination.
        /// </summary>
        public static Event<AnnouncingScpTerminationEventArgs> AnnouncingScpTermination { get; set; } = new();

        /// <summary>
        /// Invoked before announcing the NTF entrance.
        /// </summary>
        public static Event<AnnouncingNtfEntranceEventArgs> AnnouncingNtfEntrance { get; set; } = new();

        /// <summary>
        /// Invoked before announcing the Chaos entrance.
        /// </summary>
        public static Event<AnnouncingChaosEntranceEventArgs> AnnouncingChaosEntrance { get; set; } = new();

        /// <summary>
        /// Invoked before an SCP-079 generator engages at the end of its countdown.
        /// </summary>
        public static Event<GeneratorActivatingEventArgs> GeneratorActivating { get; set; } = new();

        /// <summary>
        /// Invoked after an SCP-079 generator has engaged.
        /// </summary>
        public static Event<GeneratorActivatedEventArgs> GeneratorActivated { get; set; } = new();

        /// <summary>
        /// Invoked before an emergency generator enters its forced countdown after the warhead detonates.
        /// </summary>
        public static Event<EmergencyGeneratorForceActivatingEventArgs> EmergencyGeneratorForceActivating { get; set; } = new();

        /// <summary>
        /// Invoked before an emergency generator engages at the end of its countdown.
        /// </summary>
        public static Event<EmergencyGeneratorActivatingEventArgs> EmergencyGeneratorActivating { get; set; } = new();

        /// <summary>
        /// Invoked after an emergency generator has engaged.
        /// </summary>
        public static Event<EmergencyGeneratorActivatedEventArgs> EmergencyGeneratorActivated { get; set; } = new();

        /// <summary>
        /// Invoked before decontaminating the light containment zone.
        /// </summary>
        public static Event<DecontaminatingEventArgs> Decontaminating { get; set; } = new();

        /// <summary>
        /// Invoked after an elevator sequence is updated.
        /// </summary>
        public static Event<ElevatorSequencesUpdatedEventArgs> ElevatorSequencesUpdated { get; set; } = new();

        /// <summary>
        /// Invoked before a grenade explodes.
        /// </summary>
        public static Event<ExplodingGrenadeEventArgs> ExplodingGrenade { get; set; } = new();

        /// <summary>
        /// Invoked before an item is spawned.
        /// </summary>
        public static Event<SpawningItemEventArgs> SpawningItem { get; set; } = new();

        /// <summary>
        /// Invoked before an item is spawned in locker.
        /// </summary>
        public static Event<FillingLockerEventArgs> FillingLocker { get; set; } = new();

        /// <summary>
        /// Invoked after the map is generated.
        /// </summary>
        public static Event Generated { get; set; } = new();

        /// <summary>
        /// Invoked before the server changes a pickup into a grenade, when triggered by an explosion.
        /// </summary>
        public static Event<ChangingIntoGrenadeEventArgs> ChangingIntoGrenade { get; set; } = new();

        /// <summary>
        /// Invoked after the server changes a pickup into a grenade, when triggered by an explosion.
        /// </summary>
        public static Event<ChangedIntoGrenadeEventArgs> ChangedIntoGrenade { get; set; } = new();

        /// <summary>
        /// Invoked before the status of a phone changes.
        /// </summary>
        public static Event<ChangingPhoneStatusEventArgs> ChangingPhoneStatus { get; set; } = new();

        /// <summary>
        /// Invoked before turning off lights.
        /// </summary>
        public static Event<TurningOffLightsEventArgs> TurningOffLights { get; set; } = new();

        /// <summary>
        /// Invoked after a pickup is spawned.
        /// </summary>
        public static Event<PickupAddedEventArgs> PickupAdded { get; set; } = new();

        /// <summary>
        /// Invoked after a pickup is destroyed.
        /// </summary>
        public static Event<PickupDestroyedEventArgs> PickupDestroyed { get; set; } = new();

        /// <summary>
        /// Invoked before a room connector spawns.
        /// </summary>
        public static Event<SpawningRoomConnectorEventArgs> SpawningRoomConnector { get; set; } = new();

        /// <summary>
        /// Invoked before a team vehicle is spawned.
        /// </summary>
        public static Event<SpawningTeamVehicleEventArgs> SpawningTeamVehicle { get; set; } = new();

        /// <summary>
        /// Called before spawning Scp244.
        /// </summary>
        public static Event<Scp244SpawningEventArgs> Scp244Spawning { get; set; } = new();

        /// <summary>
        /// Invoked before an item is placed in the pocket dimension.
        /// </summary>
        public static Event<PlacingPickupIntoPocketDimensionEventArgs> PlacingPickupIntoPocketDimension { get; set; } = new();

        /// <summary>
        /// Invoked after a map seed has been chosen, but before it is used.
        /// </summary>
        public static Event<GeneratingEventArgs> Generating { get; set; } = new();

        /// <summary>
        /// Invoked before grenade explosion effect is spawned.
        /// </summary>
        public static Event<SpawningGrenadeEffectEventArgs> SpawningGrenadeEffect { get; set; } = new();

        /// <summary>
        /// Called before placing a decal.
        /// </summary>
        /// <param name="ev">The <see cref="PlacingBulletHoleEventArgs"/> instance.</param>
        public static void OnPlacingBulletHole(PlacingBulletHoleEventArgs ev) => PlacingBulletHole.InvokeSafely(ev);

        /// <summary>
        /// Called before announcing the light containment zone decontamination.
        /// </summary>
        /// <param name="ev">The <see cref="AnnouncingDecontaminationEventArgs"/> instance.</param>
        public static void OnAnnouncingDecontamination(LczDecontaminationAnnouncedEventArgs ev)
        {
            int actualPhase;
            if (DecontaminationController.Singleton.DecontaminationOverride is DecontaminationStatus.Decontaminating)
                actualPhase = ev.Phase;
            else
                actualPhase = ev.Phase - 1;

            AnnouncingDecontamination.InvokeSafely(new AnnouncingDecontaminationEventArgs(actualPhase, DecontaminationController.Singleton.DecontaminationPhases[actualPhase].Function));
        }

        /// <summary>
        /// Called before announcing an SCP termination.
        /// </summary>
        /// <param name="ev">The <see cref="AnnouncingScpTerminationEventArgs"/> instance.</param>
        public static void OnAnnouncingScpTermination(AnnouncingScpTerminationEventArgs ev) => AnnouncingScpTermination.InvokeSafely(ev);

        /// <summary>
        /// Called before announcing the NTF entrance.
        /// </summary>
        /// <param name="ev">The <see cref="AnnouncingNtfEntranceEventArgs"/> instance.</param>
        public static void OnAnnouncingNtfEntrance(AnnouncingNtfEntranceEventArgs ev) => AnnouncingNtfEntrance.InvokeSafely(ev);

        /// <summary>
        /// Called before announcing the Chaos entrance.
        /// </summary>
        /// <param name="ev">The <see cref="AnnouncingChaosEntranceEventArgs"/> instance.</param>
        public static void OnAnnouncingChaosEntrance(AnnouncingChaosEntranceEventArgs ev) => AnnouncingChaosEntrance.InvokeSafely(ev);

        /// <summary>
        /// Called before a generator engages at the end of its countdown.
        /// </summary>
        /// <param name="ev">The <see cref="LabApi.Events.Arguments.ServerEvents.GeneratorActivatingEventArgs"/> instance.</param>
        public static void OnGeneratorActivating(LabApi.Events.Arguments.ServerEvents.GeneratorActivatingEventArgs ev)
        {
            // The game retries every frame when LabAPI denies activation without restarting the lever delay.
            if (!ev.IsAllowed)
                return;

            GeneratorBase generator = ev.Generator.Base;

            switch (generator)
            {
                case Scp079Generator scp079Generator when GeneratorActivating.Patched:
                    GeneratorActivatingEventArgs generatorEv = new(scp079Generator);
                    GeneratorActivating.InvokeSafely(generatorEv);

                    ev.IsAllowed = generatorEv.IsAllowed;
                    break;

                case EmergencyGenerator emergencyGenerator when EmergencyGeneratorActivating.Patched:
                    EmergencyGeneratorActivatingEventArgs emergencyEv = new(
                        API.Features.EmergencyGenerator.Get(emergencyGenerator));
                    EmergencyGeneratorActivating.InvokeSafely(emergencyEv);

                    ev.IsAllowed = emergencyEv.IsAllowed;
                    break;
            }

            if (!ev.IsAllowed)
                generator._leverStopwatch.Restart();
        }

        /// <summary>
        /// Called before an emergency generator enters its forced countdown.
        /// </summary>
        /// <param name="ev">The <see cref="EmergencyGeneratorForceActivatingEventArgs"/> instance.</param>
        public static void OnEmergencyGeneratorForceActivating(EmergencyGeneratorForceActivatingEventArgs ev) => EmergencyGeneratorForceActivating.InvokeSafely(ev);

        /// <summary>
        /// Called after a generator has engaged.
        /// </summary>
        /// <param name="ev">The <see cref="LabApi.Events.Arguments.ServerEvents.GeneratorActivatedEventArgs"/> instance.</param>
        public static void OnGeneratorActivated(LabApi.Events.Arguments.ServerEvents.GeneratorActivatedEventArgs ev)
        {
            switch (ev.Generator.Base)
            {
                case Scp079Generator generator when GeneratorActivated.Patched:
                    GeneratorActivated.InvokeSafely(new GeneratorActivatedEventArgs(
                        API.Features.Generator.Get(generator)));
                    break;

                case EmergencyGenerator emergencyGenerator when EmergencyGeneratorActivated.Patched:
                    EmergencyGeneratorActivated.InvokeSafely(new EmergencyGeneratorActivatedEventArgs(
                        API.Features.EmergencyGenerator.Get(emergencyGenerator)));
                    break;
            }
        }

        /// <summary>
        /// Called before decontaminating the light containment zone.
        /// </summary>
        /// <param name="ev">The <see cref="LczDecontaminationStartingEventArgs"/> instance.</param>
        public static void OnDecontaminating(LczDecontaminationStartingEventArgs ev)
        {
            if (!Decontaminating.Patched)
                return;

            DecontaminatingEventArgs exiledEv = new(ev.IsAllowed);
            Decontaminating.InvokeSafely(exiledEv);

            ev.IsAllowed = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called after an elevator sequence is updated.
        /// </summary>
        /// <param name="ev">The <see cref="ElevatorSequenceChangedEventArgs"/> instance.</param>
        public static void OnElevatorSequencesUpdated(ElevatorSequenceChangedEventArgs ev)
        {
            if (!ElevatorSequencesUpdated.Patched)
                return;

            ElevatorSequencesUpdated.InvokeSafely(new ElevatorSequencesUpdatedEventArgs(ev.Elevator.Base, ev.NewSequence));
        }

        /// <summary>
        /// Called before a grenade explodes.
        /// </summary>
        /// <param name="ev">The <see cref="ExplodingGrenadeEventArgs"/> instance.</param>
        public static void OnExplodingGrenade(ExplodingGrenadeEventArgs ev) => ExplodingGrenade.InvokeSafely(ev);

        /// <summary>
        /// Called before an item is spawned.
        /// </summary>
        /// <param name="ev">The <see cref="SpawningItemEventArgs"/> instance.</param>
        public static void OnSpawningItem(SpawningItemEventArgs ev) => SpawningItem.InvokeSafely(ev);

        /// <summary>
        /// Called before an item is spawned in locker.
        /// </summary>
        /// <param name="ev">The <see cref="SpawningItemEventArgs"/> instance.</param>
        public static void OnFillingLocker(FillingLockerEventArgs ev) => FillingLocker.InvokeSafely(ev);

        /// <summary>
        /// Called after the map is generated.
        /// </summary>
        public static void OnGenerated() => Generated.InvokeSafely();

        /// <summary>
        /// Called before the server changes a <see cref="Pickup"/> into a live Grenade when hit by an explosion.
        /// </summary>
        /// <param name="ev">The <see cref="ChangingIntoGrenadeEventArgs"/> instance.</param>
        public static void OnChangingIntoGrenade(ChangingIntoGrenadeEventArgs ev) => ChangingIntoGrenade.InvokeSafely(ev);

        /// <summary>
        /// Called after the server changes a <see cref="Pickup"/> into a live Grenade when hit by an explosion.
        /// </summary>
        /// <param name="ev">The <see cref="ChangingIntoGrenadeEventArgs"/> instance.</param>
        public static void OnChangedIntoGrenade(ChangedIntoGrenadeEventArgs ev) => ChangedIntoGrenade.InvokeSafely(ev);

        /// <summary>
        /// Called before turning off lights.
        /// </summary>
        /// <param name="ev">The <see cref="TurningOffLightsEventArgs"/> instance.</param>
        public static void OnTurningOffLights(TurningOffLightsEventArgs ev) => TurningOffLights.InvokeSafely(ev);

        /// <summary>
        /// Called after an pickup is spawned.
        /// </summary>
        /// <param name="ev">The <see cref="PickupAddedEventArgs"/> instance.</param>
        public static void OnPickupAdded(PickupAddedEventArgs ev) => PickupAdded.InvokeSafely(ev);

        /// <summary>
        /// Called after an pickup is destroyed.
        /// </summary>
        /// <param name="ev">The <see cref="PickupDestroyedEventArgs"/> instance.</param>
        public static void OnPickupDestroyed(PickupDestroyedEventArgs ev) => PickupDestroyed.InvokeSafely(ev);

        /// <summary>
        /// Invoked before a room connector spawns.
        /// </summary>
        /// <param name="ev">The <see cref="SpawningRoomConnectorEventArgs"/> instance.</param>
        public static void OnSpawningRoomConnector(SpawningRoomConnectorEventArgs ev) => SpawningRoomConnector.InvokeSafely(ev);

        /// <summary>
        /// Invoked before a team vehicle is spawned.
        /// </summary>
        /// <param name="ev">The <see cref="SpawningTeamVehicleEventArgs"/> instance.</param>
        public static void OnSpawningTeamVehicle(SpawningTeamVehicleEventArgs ev) => SpawningTeamVehicle.InvokeSafely(ev);

        /// <summary>
        /// Called before spawning Scp244.
        /// </summary>
        /// <param name="ev">The <see cref="Scp244SpawningEventArgs"/> instance.</param>
        public static void OnScp244Spawning(Scp244SpawningEventArgs ev) => Scp244Spawning.InvokeSafely(ev);

        /// <summary>
        /// Called before an item is dropped in the pocket dimension.
        /// </summary>
        /// <param name="ev">The <see cref="PlacingPickupIntoPocketDimensionEventArgs"/> instnace.</param>
        public static void OnPlacingPickupIntoPocketDimension(PlacingPickupIntoPocketDimensionEventArgs ev) => PlacingPickupIntoPocketDimension.InvokeSafely(ev);

        /// <summary>
        /// Called after a map seed has been chosen, but before it is used.
        /// </summary>
        /// <param name="ev">The <see cref="GeneratingEventArgs"/> instnace.</param>
        public static void OnGenerating(GeneratingEventArgs ev) => Generating.InvokeSafely(ev);

        /// <summary>
        /// Called before grenade explosion effect is spawned.
        /// </summary>
        /// <param name="ev">The <see cref="ProjectileExplodingEventArgs"/> instance.</param>
        public static void OnSpawningGrenadeEffect(ProjectileExplodingEventArgs ev)
        {
            if (!SpawningGrenadeEffect.Patched)
                return;

            SpawningGrenadeEffectEventArgs exiledEv = new(Pickup.Get<TimeGrenadeProjectile>(ev.TimedGrenade.Base), ev.IsAllowed);
            SpawningGrenadeEffect.InvokeSafely(exiledEv);

            ev.Position = exiledEv.Position;
            ev.IsAllowed = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called before the status of a phone changes.
        /// </summary>
        /// <param name="ev">The <see cref="ChangingPhoneStatusEventArgs"/> instance.</param>
        public static void OnChangingPhoneStatus(ChangingPhoneStatusEventArgs ev) => ChangingPhoneStatus.InvokeSafely(ev);
    }
}