// -----------------------------------------------------------------------
// <copyright file="GrapplingEventArgs.cs" company="ExMod Team">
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
    /// Contains information before SCP-953 grabs a player during a pounce.
    /// </summary>
    public class GrapplingEventArgs : IScp953Event, IDeniableEvent
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GrapplingEventArgs"/> class.
        /// </summary>
        /// <param name="player"><inheritdoc cref="Player"/></param>
        /// <param name="target"><inheritdoc cref="Target"/></param>
        /// <param name="isAllowed"><inheritdoc cref="IsAllowed"/></param>
        public GrapplingEventArgs(Player player, Player target, bool isAllowed = true)
        {
            Player = player;
            Scp953 = player.Role.As<Scp953Role>();
            Target = target;
            IsAllowed = isAllowed;
        }

        /// <inheritdoc/>
        public Player Player { get; }

        /// <inheritdoc/>
        public Scp953Role Scp953 { get; }

        /// <summary>
        /// Gets the player about to be grappled.
        /// </summary>
        public Player Target { get; }

        /// <inheritdoc/>
        public bool IsAllowed { get; set; }
    }
}