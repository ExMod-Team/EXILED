// -----------------------------------------------------------------------
// <copyright file="PounceStateChangedEventArgs.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.EventArgs.Scp953
{
    using Exiled.API.Features;
    using Exiled.Events.EventArgs.Interfaces;

    using PlayerRoles.PlayableScps.Scp953;

    using Scp953Role = API.Features.Roles.Scp953Role;

    /// <summary>
    /// Contains information after the pounce state changes.
    /// </summary>
    public class PounceStateChangedEventArgs : IScp953Event
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PounceStateChangedEventArgs"/> class.
        /// </summary>
        /// <param name="player"><inheritdoc cref="Player"/></param>
        /// <param name="oldState"><inheritdoc cref="OldState"/></param>
        /// <param name="newState"><inheritdoc cref="NewState"/></param>
        public PounceStateChangedEventArgs(Player player, Scp953PounceState oldState, Scp953PounceState newState)
        {
            Player = player;
            Scp953 = player.Role.As<Scp953Role>();
            OldState = oldState;
            NewState = newState;
        }

        /// <inheritdoc/>
        public Player Player { get; }

        /// <inheritdoc/>
        public Scp953Role Scp953 { get; }

        /// <summary>
        /// Gets the previous pounce state.
        /// </summary>
        public Scp953PounceState OldState { get; }

        /// <summary>
        /// Gets the current pounce state. <see cref="Scp953PounceState.Charging"/> indicates preparation
        /// and <see cref="Scp953PounceState.Triggered"/> indicates the launch.
        /// </summary>
        public Scp953PounceState NewState { get; }
    }
}