// -----------------------------------------------------------------------
// <copyright file="InternalHandlers.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Handlers.Internal.Registration
{
    using AdminToys;

    using Exiled.API.Features.Core.UserSettings;

    using InventorySystem.Items.Pickups;

    using MapGeneration;

    using PlayerRoles.FirstPersonControl.NetworkMessages;
    using PlayerRoles.Ragdolls;

    using UnityEngine.SceneManagement;

    using UserSettings.ServerSpecific;

    /// <summary>
    /// Registers every handler that lives in <c>Handlers.Internal</c>, plus <see cref="SettingBase.OnSettingUpdated"/>.
    /// The location classes in this folder only register methods of the matching <c>Handlers</c> class.
    /// </summary>
    internal static class InternalHandlers
    {
        /// <summary>
        /// Subscribes EXILED's internal handlers.
        /// </summary>
        public static void Register()
        {
            // Round
            Handlers.Server.WaitingForPlayers += Round.OnWaitingForPlayers;
            Handlers.Server.RestartingRound += Round.OnRestartingRound;
            Handlers.Player.ChangingRole += Round.OnChangingRole;
            Handlers.Player.Spawned += Round.OnSpawned;
            Handlers.Player.SpawningRagdoll += Round.OnSpawningRagdoll;
            Handlers.Player.Verified += Round.OnVerified;
            Handlers.Scp049.ActivatingSense += Round.OnActivatingSense;
            Handlers.Warhead.Detonated += Round.OnWarheadDetonated;
            FpcServerPositionDistributor.RoleSyncEvent += Round.OnRoleSyncEvent;

            // Server lifecycle
            CustomNetworkManager.OnClientStart += ClientStarted.OnClientStarted;
            SceneManager.sceneUnloaded += SceneUnloaded.OnSceneUnloaded;
            SeedSynchronizer.OnGenerationFinished += MapGenerated.OnMapGenerated;

            // Grenades
            Handlers.Map.ChangedIntoGrenade += ExplodingGrenade.OnChangedIntoGrenade;

            // API caches
            RagdollManager.OnRagdollSpawned += RagdollList.OnSpawnedRagdoll;
            RagdollManager.OnRagdollRemoved += RagdollList.OnRemovedRagdoll;
            RoomLightController.OnAdded += LightControllersList.OnSpawnedLightController;
            RoomLightController.OnRemoved += LightControllersList.OnRemovedLightController;
            ItemPickupBase.OnPickupAdded += PickupEvent.OnSpawnedPickup;
            ItemPickupBase.OnPickupDestroyed += PickupEvent.OnRemovedPickup;
            AdminToyBase.OnAdded += AdminToyList.OnAddedAdminToys;
            AdminToyBase.OnRemoved += AdminToyList.OnRemovedAdminToys;

            // Server-specific settings
            ServerSpecificSettingsSync.ServerOnSettingValueReceived += SettingBase.OnSettingUpdated;
        }

        /// <summary>
        /// Unsubscribes EXILED's internal handlers.
        /// </summary>
        public static void Unregister()
        {
            // Round
            Handlers.Server.WaitingForPlayers -= Round.OnWaitingForPlayers;
            Handlers.Server.RestartingRound -= Round.OnRestartingRound;
            Handlers.Player.ChangingRole -= Round.OnChangingRole;
            Handlers.Player.Spawned -= Round.OnSpawned;
            Handlers.Player.SpawningRagdoll -= Round.OnSpawningRagdoll;
            Handlers.Player.Verified -= Round.OnVerified;
            Handlers.Scp049.ActivatingSense -= Round.OnActivatingSense;
            Handlers.Warhead.Detonated -= Round.OnWarheadDetonated;
            FpcServerPositionDistributor.RoleSyncEvent -= Round.OnRoleSyncEvent;

            // Server lifecycle
            CustomNetworkManager.OnClientStart -= ClientStarted.OnClientStarted;
            SceneManager.sceneUnloaded -= SceneUnloaded.OnSceneUnloaded;
            SeedSynchronizer.OnGenerationFinished -= MapGenerated.OnMapGenerated;

            // Grenades
            Handlers.Map.ChangedIntoGrenade -= ExplodingGrenade.OnChangedIntoGrenade;

            // API caches
            RagdollManager.OnRagdollSpawned -= RagdollList.OnSpawnedRagdoll;
            RagdollManager.OnRagdollRemoved -= RagdollList.OnRemovedRagdoll;
            ItemPickupBase.OnPickupAdded -= PickupEvent.OnSpawnedPickup;
            ItemPickupBase.OnPickupDestroyed -= PickupEvent.OnRemovedPickup;
            AdminToyBase.OnAdded -= AdminToyList.OnAddedAdminToys;
            AdminToyBase.OnRemoved -= AdminToyList.OnRemovedAdminToys;

            // Server-specific settings
            ServerSpecificSettingsSync.ServerOnSettingValueReceived -= SettingBase.OnSettingUpdated;
        }
    }
}