// -----------------------------------------------------------------------
// <copyright file="Server.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Handlers.Internal.Registration
{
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

            LabApi.Events.Handlers.ServerEvents.RoundRestarted += Handlers.Server.OnRestartingRound;
            LabApi.Events.Handlers.ServerEvents.WaveTeamSelecting += Handlers.Server.OnSelectingRespawnTeam;
            LabApi.Events.Handlers.PlayerEvents.ReportingCheater += Handlers.Server.OnReportingCheater;
            LabApi.Events.Handlers.PlayerEvents.ReportingPlayer += Handlers.Server.OnLocalReporting;
        }

        /// <summary>
        /// Unsubscribes the server handlers.
        /// </summary>
        public static void Unregister()
        {
            RoleAssigner.OnPlayersSpawned -= Handlers.Server.OnAllPlayersSpawned;
            CharacterClassManager.OnRoundStarted -= Handlers.Server.OnRoundStarted;
            WaveManager.OnWaveSpawned -= Handlers.Server.OnRespawnedTeam;

            LabApi.Events.Handlers.ServerEvents.RoundRestarted -= Handlers.Server.OnRestartingRound;
            LabApi.Events.Handlers.ServerEvents.WaveTeamSelecting -= Handlers.Server.OnSelectingRespawnTeam;
            LabApi.Events.Handlers.PlayerEvents.ReportingCheater -= Handlers.Server.OnReportingCheater;
            LabApi.Events.Handlers.PlayerEvents.ReportingPlayer -= Handlers.Server.OnLocalReporting;
        }
    }
}