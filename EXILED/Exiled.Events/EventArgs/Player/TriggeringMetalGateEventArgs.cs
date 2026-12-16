// -----------------------------------------------------------------------
// <copyright file="TriggeringMetalGateEventArgs.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.EventArgs.Player
{
    using Exiled.API.Features;
    using Exiled.API.Features.Hazards;
    using Exiled.Events.EventArgs.Interfaces;

    using PlayerRoles;

    /// <summary>
    /// Contains information about a metal gate checking a player or receiving a manual alarm request.
    /// </summary>
    public class TriggeringMetalGateEventArgs : IPlayerEvent, IMetalGateEvent, IDeniableEvent
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TriggeringMetalGateEventArgs"/> class for a player detection.
        /// </summary>
        /// <param name="player"><inheritdoc cref="Player"/></param>
        /// <param name="metalGate"><inheritdoc cref="MetalGate"/></param>
        /// <param name="detectedRole"><inheritdoc cref="DetectedRole"/></param>
        /// <param name="detectedTeam"><inheritdoc cref="DetectedTeam"/></param>
        /// <param name="isAllowed"><inheritdoc cref="IsAllowed"/></param>
        public TriggeringMetalGateEventArgs(Player player, MetalGate metalGate, RoleTypeId detectedRole, Team detectedTeam, bool isAllowed)
            : this(player, metalGate, isAllowed)
        {
            DetectedRole = detectedRole;
            DetectedTeam = detectedTeam;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TriggeringMetalGateEventArgs"/> class for a manual alarm request.
        /// </summary>
        /// <param name="player"><inheritdoc cref="Player"/></param>
        /// <param name="metalGate"><inheritdoc cref="MetalGate"/></param>
        /// <param name="isAllowed"><inheritdoc cref="IsAllowed"/></param>
        public TriggeringMetalGateEventArgs(Player player, MetalGate metalGate, bool isAllowed = true)
        {
            Player = player;
            MetalGate = metalGate;
            IsAllowed = isAllowed;
        }

        /// <inheritdoc/>
        public Player Player { get; }

        /// <inheritdoc/>
        public MetalGate MetalGate { get; }

        /// <summary>
        /// Gets the role the gate checked after applying its disguise settings, or <see langword="null"/> for a manual alarm.
        /// </summary>
        public RoleTypeId? DetectedRole { get; }

        /// <summary>
        /// Gets the team the gate checked after applying its disguise settings, or <see langword="null"/> for a manual alarm.
        /// </summary>
        public Team? DetectedTeam { get; }

        /// <summary>
        /// Gets or sets a value indicating whether the gate should sound its alarm.
        /// Defaults to the detection result, or <see langword="true"/> for a manual alarm.
        /// </summary>
        public bool IsAllowed { get; set; }
    }
}