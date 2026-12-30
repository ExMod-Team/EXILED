// -----------------------------------------------------------------------
// <copyright file="InteractingLockerDrawerEventArgs.cs" company="ExMod Team">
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
    /// Contains information before a player opens or closes an SCP pedestal drawer.
    /// </summary>
    public class InteractingLockerDrawerEventArgs : IPlayerEvent, IDeniableEvent
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="InteractingLockerDrawerEventArgs"/> class.
        /// </summary>
        /// <param name="player"><inheritdoc cref="Player"/></param>
        /// <param name="locker"><inheritdoc cref="Locker"/></param>
        /// <param name="isOpening"><inheritdoc cref="IsOpening"/></param>
        /// <param name="isAllowed"><inheritdoc cref="IsAllowed"/></param>
        public InteractingLockerDrawerEventArgs(Player player, PedestalLocker locker, bool isOpening, bool isAllowed = true)
        {
            Player = player;
            Locker = locker;
            IsOpening = isOpening;
            IsAllowed = isAllowed;
        }

        /// <inheritdoc/>
        public Player Player { get; }

        /// <summary>
        /// Gets the pedestal containing the drawer.
        /// </summary>
        public PedestalLocker Locker { get; }

        /// <summary>
        /// Gets a value indicating whether the player is trying to open the drawer.
        /// </summary>
        public bool IsOpening { get; }

        /// <summary>
        /// Gets or sets a value indicating whether the player can interact with the drawer.
        /// </summary>
        public bool IsAllowed { get; set; }
    }
}