// -----------------------------------------------------------------------
// <copyright file="ClosingEmergencyGeneratorEventArgs.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.EventArgs.Player
{
    using Exiled.API.Features;
    using Exiled.Events.EventArgs.Interfaces;

    /// <summary>
    /// Contains information before a player closes an emergency generator panel.
    /// </summary>
    public class ClosingEmergencyGeneratorEventArgs : IPlayerEvent, IEmergencyGeneratorEvent, IDeniableEvent
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ClosingEmergencyGeneratorEventArgs"/> class.
        /// </summary>
        /// <param name="player"><inheritdoc cref="Player"/></param>
        /// <param name="generator"><inheritdoc cref="Generator"/></param>
        /// <param name="isAllowed"><inheritdoc cref="IsAllowed"/></param>
        public ClosingEmergencyGeneratorEventArgs(Player player, EmergencyGenerator generator, bool isAllowed = true)
        {
            Player = player;
            Generator = generator;
            IsAllowed = isAllowed;
        }

        /// <inheritdoc/>
        public Player Player { get; }

        /// <inheritdoc/>
        public EmergencyGenerator Generator { get; }

        /// <summary>
        /// Gets or sets a value indicating whether the player can close the panel.
        /// </summary>
        public bool IsAllowed { get; set; }
    }
}