// -----------------------------------------------------------------------
// <copyright file="BewitchedEventArgs.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.EventArgs.Scp953
{
    using System.Collections.Generic;

    using Exiled.API.Features;
    using Exiled.API.Features.Roles;
    using Exiled.Events.EventArgs.Interfaces;

    /// <summary>
    /// Contains information after SCP-953 applies Bewitch to nearby targets.
    /// </summary>
    public class BewitchedEventArgs : IScp953Event
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BewitchedEventArgs"/> class.
        /// </summary>
        /// <param name="player"><inheritdoc cref="Player"/></param>
        /// <param name="targets"><inheritdoc cref="Targets"/></param>
        public BewitchedEventArgs(Player player, IReadOnlyCollection<Player> targets)
        {
            Player = player;
            Scp953 = player.Role.As<Scp953Role>();
            Targets = targets;
        }

        /// <inheritdoc/>
        public Player Player { get; }

        /// <inheritdoc/>
        public Scp953Role Scp953 { get; }

        /// <summary>
        /// Gets the players targeted by this activation.
        /// </summary>
        public IReadOnlyCollection<Player> Targets { get; }
    }
}