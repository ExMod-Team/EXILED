// -----------------------------------------------------------------------
// <copyright file="StartedFoxHuntEventArgs.cs" company="ExMod Team">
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
    /// Contains information after SCP-953 has fully entered Fox Hunt.
    /// </summary>
    public class StartedFoxHuntEventArgs : IScp953Event
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="StartedFoxHuntEventArgs"/> class.
        /// </summary>
        /// <param name="player"><inheritdoc cref="Player"/></param>
        public StartedFoxHuntEventArgs(Player player)
        {
            Player = player;
            Scp953 = player.Role.As<Scp953Role>();
        }

        /// <inheritdoc/>
        public Player Player { get; }

        /// <inheritdoc/>
        public Scp953Role Scp953 { get; }
    }
}