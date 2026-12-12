// -----------------------------------------------------------------------
// <copyright file="Server.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Handlers.Internal.Registration
{
    using LabApi.Events.Handlers;

    using PlayerRoles.RoleAssign;

    using Respawning;

    /// <summary>
    /// Registers the <see cref="Handlers.Server"/> methods that are fed by LabAPI events and game delegates.
    /// </summary>
    internal static class Server
    {
        /// <summary>
        /// Subscribes the server handlers.
        /// </summary>
        public static void Register()
        {
            RoleAssigner.OnPlayersSpawned += Handlers.Server.OnAllPlayersSpawned;
            CharacterClassManager.OnRoundStarted += Handlers.Server.OnRoundStarted;
            WaveManager.OnWaveSpawned += Handlers.Server.OnRespawnedTeam;

            ServerEvents.RoundRestarted += Handlers.Server.OnRestartingRound;
            ServerEvents.WaveTeamSelecting += Handlers.Server.OnSelectingRespawnTeam;
            PlayerEvents.ReportingCheater += Handlers.Server.OnReportingCheater;
            PlayerEvents.ReportingPlayer += Handlers.Server.OnLocalReporting;
        }

        /// <summary>
        /// Unsubscribes the server handlers.
        /// </summary>
        public static void Unregister()
        {
            RoleAssigner.OnPlayersSpawned -= Handlers.Server.OnAllPlayersSpawned;
            CharacterClassManager.OnRoundStarted -= Handlers.Server.OnRoundStarted;
            WaveManager.OnWaveSpawned -= Handlers.Server.OnRespawnedTeam;

            ServerEvents.RoundRestarted -= Handlers.Server.OnRestartingRound;
            ServerEvents.WaveTeamSelecting -= Handlers.Server.OnSelectingRespawnTeam;
            PlayerEvents.ReportingCheater -= Handlers.Server.OnReportingCheater;
            PlayerEvents.ReportingPlayer -= Handlers.Server.OnLocalReporting;
        }
    }
}