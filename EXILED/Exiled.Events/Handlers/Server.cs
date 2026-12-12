// -----------------------------------------------------------------------
// <copyright file="Server.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Handlers
{
    using System.Collections.Generic;

    using Respawning.Waves;

#pragma warning disable SA1623 // Property summary documentation should match accessors

    using Exiled.Events.EventArgs.Server;
    using Exiled.Events.Features;

    using LabApi.Events.Arguments.PlayerEvents;

    /// <summary>
    /// Server related events.
    /// </summary>
    public static class Server
    {
        /// <summary>
        /// Invoked before waiting for players.
        /// </summary>
        public static Event WaitingForPlayers { get; set; } = new();

        /// <summary>
        /// Invoked after the start of a new round.
        /// </summary>
        public static Event RoundStarted { get; set; } = new();

        /// <summary>
        /// Invoked after the start of a new round.
        /// </summary>
        public static Event<RoundStartingEventArgs> RoundStarting { get; set; } = new();

        /// <summary>
        /// Invoked after all players have spawned at the start of a new round.
        /// </summary>
        public static Event AllPlayersSpawned { get; set; } = new();

        /// <summary>
        /// Invoked before ending a round.
        /// </summary>
        public static Event<EndingRoundEventArgs> EndingRound { get; set; } = new();

        /// <summary>
        /// Invoked after the end of a round.
        /// </summary>
        public static Event<RoundEndedEventArgs> RoundEnded { get; set; } = new();

        /// <summary>
        /// Invoked before the restart of a round.
        /// </summary>
        public static Event RestartingRound { get; set; } = new();

        /// <summary>
        /// Invoked when a player reports a cheater.
        /// </summary>
        public static Event<ReportingCheaterEventArgs> ReportingCheater { get; set; } = new();

        /// <summary>
        /// Invoked before respawning a wave of Chaos Insurgency or NTF.
        /// </summary>
        public static Event<RespawningTeamEventArgs> RespawningTeam { get; set; } = new();

        /// <summary>
        /// Invoked after team spawns.
        /// </summary>
        public static Event<RespawnedTeamEventArgs> RespawnedTeam { get; set; } = new();

        /// <summary>
        /// Invoked before adding an unit name.
        /// </summary>
        public static Event<AddingUnitNameEventArgs> AddingUnitName { get; set; } = new();

        /// <summary>
        /// Invoked when sending a complaint about a player to the local server administrators.
        /// </summary>
        public static Event<LocalReportingEventArgs> LocalReporting { get; set; } = new();

        /// <summary>
        /// Invoked before choosing the Team than player will get.
        /// </summary>
        public static Event<ChoosingStartTeamQueueEventArgs> ChoosingStartTeamQueue { get; set; } = new();

        /// <summary>
        /// Invoked before selecting the team that will respawn.
        /// </summary>
        public static Event<SelectingRespawnTeamEventArgs> SelectingRespawnTeam { get; set; } = new();

        /// <summary>
        /// Invoked after the "reload configs" command is ran.
        /// </summary>
        public static Event ReloadedConfigs { get; set; } = new();

        /// <summary>
        /// Invoked after the "reload translations" command is ran.
        /// </summary>
        public static Event ReloadedTranslations { get; set; } = new();

        /// <summary>
        /// Invoked after the "reload gameplay" command is ran.
        /// </summary>
        public static Event ReloadedGameplay { get; set; } = new();

        /// <summary>
        /// Invoked after the "reload remoteadminconfigs" command is ran.
        /// </summary>
        public static Event ReloadedRA { get; set; } = new();

        /// <summary>
        /// Invoked after the "reload plugins" command is ran.
        /// </summary>
        public static Event ReloadedPlugins { get; set; } = new();

        /// <summary>
        /// Invoked after the "reload permissions" command is ran.
        /// </summary>
        public static Event ReloadedPermissions { get; set; } = new();

        /// <summary>
        /// Invoked before player is being unbanned.
        /// </summary>
        public static Event<UnbanningEventArgs> Unbanning { get; set; } = new();

        /// <summary>
        /// Invoked after player is being unbanned.
        /// </summary>
        public static Event<UnbannedEventArgs> Unbanned { get; set; } = new();

        /// <summary>
        /// Invoked before before the completion of an objective.
        /// </summary>
        public static Event<CompletingObjectiveEventArgs> CompletingObjective { get; set; } = new();

        /// <summary>
        /// Called before waiting for players.
        /// </summary>
        public static void OnWaitingForPlayers() => WaitingForPlayers.InvokeSafely();

        /// <summary>
        /// Called before the start of a new round.
        /// </summary>
        /// <param name="ev">The <see cref="RoundStartingEventArgs"/> instance.</param>
        public static void OnRoundStarting(RoundStartingEventArgs ev) => RoundStarting.InvokeSafely(ev);

        /// <summary>
        /// Called after the start of a new round.
        /// </summary>
        public static void OnRoundStarted() => RoundStarted.InvokeSafely();

        /// <summary>
        /// Called after all players have spawned at the start of a new round.
        /// </summary>
        public static void OnAllPlayersSpawned() => AllPlayersSpawned.InvokeSafely();

        /// <summary>
        /// Called before ending a round.
        /// </summary>
        /// <param name="ev">The <see cref="EndingRoundEventArgs"/> instance.</param>
        public static void OnEndingRound(EndingRoundEventArgs ev) => EndingRound.InvokeSafely(ev);

        /// <summary>
        /// Called after the end of a round.
        /// </summary>
        /// <param name="ev">The <see cref="RoundEndedEventArgs"/> instance.</param>
        public static void OnRoundEnded(RoundEndedEventArgs ev) => RoundEnded.InvokeSafely(ev);

        /// <summary>
        /// Called before restarting a round.
        /// </summary>
        public static void OnRestartingRound()
        {
            if (!RestartingRound.Patched)
                return;

            RestartingRound.InvokeSafely();
        }

        /// <summary>
        /// Called when a player reports a cheater.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerReportingCheaterEventArgs"/> instance.</param>
        public static void OnReportingCheater(PlayerReportingCheaterEventArgs ev)
        {
            if (!ReportingCheater.Patched)
                return;

            ReportingCheaterEventArgs exiledEv = new(API.Features.Player.Get(ev.Player?.ReferenceHub), API.Features.Player.Get(ev.Target?.ReferenceHub), ServerConsole.PortToReport, ev.Reason, ev.IsAllowed);
            ReportingCheater.InvokeSafely(exiledEv);

            ev.Reason = exiledEv.Reason;
            ev.IsAllowed = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called before respawning a wave of Chaos Insurgency or NTF.
        /// </summary>
        /// <param name="ev">The <see cref="RespawningTeamEventArgs"/> instance.</param>
        public static void OnRespawningTeam(RespawningTeamEventArgs ev) => RespawningTeam.InvokeSafely(ev);

        /// <summary>
        /// Called after team spawns.
        /// </summary>
        /// <param name="teamType"><inheritdoc cref="RespawnedTeamEventArgs.Wave"/></param>
        /// <param name="hubs"><inheritdoc cref="RespawnedTeamEventArgs.Players"/></param>
        public static void OnRespawnedTeam(SpawnableWaveBase teamType, List<ReferenceHub> hubs) => RespawnedTeam.InvokeSafely(new RespawnedTeamEventArgs(teamType, hubs));

        /// <summary>
        /// Called before adding an unit name.
        /// </summary>
        /// <param name="ev">The <see cref="AddingUnitNameEventArgs"/> instance.</param>
        public static void OnAddingUnitName(AddingUnitNameEventArgs ev) => AddingUnitName.InvokeSafely(ev);

        /// <summary>
        /// Called when sending a complaint about a player to the local server administrators.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerReportingPlayerEventArgs"/> instance.</param>
        public static void OnLocalReporting(PlayerReportingPlayerEventArgs ev)
        {
            if (!LocalReporting.Patched)
                return;

            LocalReportingEventArgs exiledEv = new(API.Features.Player.Get(ev.Player?.ReferenceHub), API.Features.Player.Get(ev.Target?.ReferenceHub), ev.Reason, ev.IsAllowed);
            LocalReporting.InvokeSafely(exiledEv);

            ev.Reason = exiledEv.Reason;
            ev.IsAllowed = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called before a <see cref="Player"/>'s custom display name is changed.
        /// </summary>
        /// <param name="ev">The <see cref="ChoosingStartTeamQueueEventArgs"/> instance.</param>
        public static void OnChoosingStartTeam(ChoosingStartTeamQueueEventArgs ev) => ChoosingStartTeamQueue.InvokeSafely(ev);

        /// <summary>
        /// Called after the "reload configs" command is ran.
        /// </summary>
        public static void OnReloadedConfigs() => ReloadedConfigs.InvokeSafely();

        /// <summary>
        /// Called after the "reload translations" command is ran.
        /// </summary>
        public static void OnReloadedTranslations() => ReloadedTranslations.InvokeSafely();

        /// <summary>
        /// Called after the "reload gameplay" command is ran.
        /// </summary>
        public static void OnReloadedGameplay() => ReloadedGameplay.InvokeSafely();

        /// <summary>
        /// Called after the "reload remoteadminconfigs" command is ran.
        /// </summary>
        public static void OnReloadedRA() => ReloadedRA.InvokeSafely();

        /// <summary>
        /// Called after the "reload plugins" command is ran.
        /// </summary>
        public static void OnReloadedPlugins() => ReloadedPlugins.InvokeSafely();

        /// <summary>
        /// Called after the "reload permissions" command is ran.
        /// </summary>
        public static void OnReloadedPermissions() => ReloadedPermissions.InvokeSafely();

        /// <summary>
        /// Called before selecting the team that will respawn next.
        /// </summary>
        /// <param name="ev">The <see cref="LabApi.Events.Arguments.ServerEvents.WaveTeamSelectingEventArgs"/> instance.</param>
        public static void OnSelectingRespawnTeam(LabApi.Events.Arguments.ServerEvents.WaveTeamSelectingEventArgs ev)
        {
            if (!SelectingRespawnTeam.Patched)
                return;

            SelectingRespawnTeamEventArgs exiledEv = new(ev.Wave)
            {
                IsAllowed = ev.IsAllowed,
            };

            SelectingRespawnTeam.InvokeSafely(exiledEv);

            ev.Wave = exiledEv.Wave.Base;
            ev.IsAllowed = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called before player is being unbanned.
        /// </summary>
        /// <param name="ev">The <see cref="UnbanningEventArgs"/> instance.</param>
        public static void OnUnbanning(UnbanningEventArgs ev) => Unbanning.InvokeSafely(ev);

        /// <summary>
        /// Called after player is being unbanned.
        /// </summary>
        /// <param name="ev">The <see cref="UnbannedEventArgs"/> instance.</param>
        public static void OnUnbanned(UnbannedEventArgs ev) => Unbanned.InvokeSafely(ev);

        /// <summary>
        /// Called before the completion of an objective.
        /// </summary>
        /// <param name="ev">The <see cref="CompletingObjectiveEventArgs"/> instance.</param>
        public static void OnCompletingObjective(CompletingObjectiveEventArgs ev) => CompletingObjective.InvokeSafely(ev);
    }
}