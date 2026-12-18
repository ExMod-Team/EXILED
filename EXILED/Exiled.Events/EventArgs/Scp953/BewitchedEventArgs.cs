// -----------------------------------------------------------------------
// <copyright file="BewitchedEventArgs.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.EventArgs.Scp953
{
    using System.Collections.Generic;
    using System.Linq;

    using Exiled.API.Features;
    using Exiled.Events.EventArgs.Interfaces;

    using Scp953Role = API.Features.Roles.Scp953Role;

    /// <summary>
    /// Contains information after SCP-953 applies Bewitch to the selected targets.
    /// </summary>
    public class BewitchedEventArgs : IScp953Event
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BewitchedEventArgs"/> class.
        /// </summary>
        /// <param name="player"><inheritdoc cref="Player"/></param>
        /// <param name="targets">The Bewitch RPC recipients before filtering out <paramref name="player"/>.</param>
        public BewitchedEventArgs(Player player, HashSet<ReferenceHub> targets)
        {
            Player = player;
            Scp953 = player.Role.As<Scp953Role>();
            Targets = targets.Where(hub => hub != player.ReferenceHub).Select(Player.Get).ToList();
        }

        /// <inheritdoc/>
        public Player Player { get; }

        /// <inheritdoc/>
        public Scp953Role Scp953 { get; }

        /// <summary>
        /// Gets the players affected by Bewitch, excluding the SCP-953 who used the ability.
        /// </summary>
        public IReadOnlyCollection<Player> Targets { get; }
    }
}