// -----------------------------------------------------------------------
// <copyright file="ReceivingOutlineEventArgs.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.EventArgs.Player
{
    using Effects.Outlines;

    using Exiled.API.Features;
    using Exiled.Events.EventArgs.Interfaces;

    /// <summary>
    /// Contains information before a player receives an outline.
    /// </summary>
    public class ReceivingOutlineEventArgs : IPlayerEvent, IOutlineEvent, IDeniableEvent
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ReceivingOutlineEventArgs"/> class.
        /// </summary>
        /// <param name="player"><inheritdoc cref="Player"/></param>
        /// <param name="effect"><inheritdoc cref="Effect"/></param>
        /// <param name="isAllowed"><inheritdoc cref="IsAllowed"/></param>
        public ReceivingOutlineEventArgs(Player player, OutlineEffect effect, bool isAllowed = true)
        {
            Player = player;
            Effect = effect;
            IsAllowed = isAllowed;
        }

        /// <inheritdoc/>
        public Player Player { get; }

        /// <summary>
        /// Gets the outline effect. Its properties can be changed before it is applied.
        /// </summary>
        public OutlineEffect Effect { get; }

        /// <inheritdoc/>
        public int OutlineId => Effect.OutlineId;

        /// <summary>
        /// Gets or sets a value indicating whether the player can receive the outline.
        /// </summary>
        public bool IsAllowed { get; set; }
    }
}