// -----------------------------------------------------------------------
// <copyright file="InteractedLockerDrawerEventArgs.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.EventArgs.Player
{
    using Exiled.API.Features;
    using Exiled.API.Features.Lockers;
    using Exiled.Events.EventArgs.Interfaces;

    /// <summary>
    /// Contains information after a player opens or closes an SCP pedestal drawer.
    /// </summary>
    public class InteractedLockerDrawerEventArgs : IPlayerEvent
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="InteractedLockerDrawerEventArgs"/> class.
        /// </summary>
        /// <param name="player"><inheritdoc cref="Player"/></param>
        /// <param name="locker"><inheritdoc cref="Locker"/></param>
        /// <param name="isOpen"><inheritdoc cref="IsOpen"/></param>
        public InteractedLockerDrawerEventArgs(Player player, PedestalLocker locker, bool isOpen)
        {
            Player = player;
            Locker = locker;
            IsOpen = isOpen;
        }

        /// <inheritdoc/>
        public Player Player { get; }

        /// <summary>
        /// Gets the pedestal containing the drawer.
        /// </summary>
        public PedestalLocker Locker { get; }

        /// <summary>
        /// Gets a value indicating whether the drawer is open after the interaction.
        /// </summary>
        public bool IsOpen { get; }
    }
}