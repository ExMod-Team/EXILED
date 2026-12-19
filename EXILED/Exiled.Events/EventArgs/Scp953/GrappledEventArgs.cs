// -----------------------------------------------------------------------
// <copyright file="GrappledEventArgs.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.EventArgs.Scp953
{
    using Exiled.API.Features;
    using Exiled.API.Features.Roles;
    using Exiled.Events.EventArgs.Interfaces;

    /// <summary>
    /// Contains information after SCP-953 grabs a player during a pounce.
    /// </summary>
    public class GrappledEventArgs : IScp953Event
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GrappledEventArgs"/> class.
        /// </summary>
        /// <param name="player"><inheritdoc cref="Player"/></param>
        /// <param name="target"><inheritdoc cref="Target"/></param>
        public GrappledEventArgs(Player player, Player target)
        {
            Player = player;
            Scp953 = player.Role.As<Scp953Role>();
            Target = target;
        }

        /// <inheritdoc/>
        public Player Player { get; }

        /// <inheritdoc/>
        public Scp953Role Scp953 { get; }

        /// <summary>
        /// Gets the grappled player.
        /// </summary>
        public Player Target { get; }
    }
}