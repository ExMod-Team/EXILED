// -----------------------------------------------------------------------
// <copyright file="SlashedEventArgs.cs" company="ExMod Team">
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
    /// Contains information after SCP-953 successfully damages a player with a slash.
    /// </summary>
    public class SlashedEventArgs : IScp953Event
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SlashedEventArgs"/> class.
        /// </summary>
        /// <param name="player"><inheritdoc cref="Player"/></param>
        /// <param name="target"><inheritdoc cref="Target"/></param>
        /// <param name="damage"><inheritdoc cref="Damage"/></param>
        public SlashedEventArgs(Player player, Player target, float damage)
        {
            Player = player;
            Scp953 = player.Role.As<Scp953Role>();
            Target = target;
            Damage = damage;
        }

        /// <inheritdoc/>
        public Player Player { get; }

        /// <inheritdoc/>
        public Scp953Role Scp953 { get; }

        /// <summary>
        /// Gets the player hit by SCP-953.
        /// </summary>
        public Player Target { get; }

        /// <summary>
        /// Gets the damage submitted to the game.
        /// </summary>
        public float Damage { get; }
    }
}