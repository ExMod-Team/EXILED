// -----------------------------------------------------------------------
// <copyright file="RemovedOutlineEventArgs.cs" company="ExMod Team">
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
    /// Contains information after an outline is removed from a player.
    /// </summary>
    public class RemovedOutlineEventArgs : IPlayerEvent, IOutlineEvent
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RemovedOutlineEventArgs"/> class.
        /// </summary>
        /// <param name="player"><inheritdoc cref="Player"/></param>
        /// <param name="effect"><inheritdoc cref="Effect"/></param>
        public RemovedOutlineEventArgs(Player player, OutlineEffect effect)
        {
            Player = player;
            Effect = effect;
        }

        /// <inheritdoc/>
        public Player Player { get; }

        /// <inheritdoc/>
        public OutlineEffect Effect { get; }

        /// <inheritdoc/>
        public int OutlineId => Effect.OutlineId;
    }
}