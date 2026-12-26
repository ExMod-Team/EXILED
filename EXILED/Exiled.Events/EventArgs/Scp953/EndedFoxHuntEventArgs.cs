// -----------------------------------------------------------------------
// <copyright file="EndedFoxHuntEventArgs.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.EventArgs.Scp953
{
    using Exiled.API.Enums;
    using Exiled.API.Features;
    using Exiled.API.Features.Roles;
    using Exiled.Events.EventArgs.Interfaces;

    /// <summary>
    /// Contains information after SCP-953 has fully left Fox Hunt.
    /// </summary>
    public class EndedFoxHuntEventArgs : IScp953Event
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EndedFoxHuntEventArgs"/> class.
        /// </summary>
        /// <param name="player"><inheritdoc cref="Player"/></param>
        /// <param name="reason"><inheritdoc cref="Reason"/></param>
        public EndedFoxHuntEventArgs(Player player, FoxHuntExitReason reason)
        {
            Player = player;
            Scp953 = player.Role.As<Scp953Role>();
            Reason = reason;
        }

        /// <inheritdoc/>
        public Player Player { get; }

        /// <inheritdoc/>
        public Scp953Role Scp953 { get; }

        /// <summary>
        /// Gets the reason for leaving Fox Hunt.
        /// </summary>
        public FoxHuntExitReason Reason { get; }
    }
}