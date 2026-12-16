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

    using PlayerRoles.PlayableScps.Scp953;

    using Scp953Role = API.Features.Roles.Scp953Role;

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

        /// <summary>
        /// Initializes a new instance of the <see cref="BewitchedEventArgs"/> class.
        /// </summary>
        /// <param name="ability">The ability that applied the effects.</param>
        internal BewitchedEventArgs(Scp953BewitchAbility ability)
            : this(Player.Get(ability.Owner), ability._serverJumpscareSendFilter.Where(hub => hub != ability.Owner).Select(Player.Get).ToList())
        {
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