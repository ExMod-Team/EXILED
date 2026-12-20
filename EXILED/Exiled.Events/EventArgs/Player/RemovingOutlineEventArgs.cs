// -----------------------------------------------------------------------
// <copyright file="RemovingOutlineEventArgs.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.EventArgs.Player
{
    using Effects.Outlines;

    using Exiled.API.Features;
    using Exiled.Events.EventArgs.Interfaces;

    using UnityEngine;

    /// <summary>
    /// Contains information before an outline is removed from a player.
    /// </summary>
    public class RemovingOutlineEventArgs : IPlayerEvent, IOutlineEvent, IDeniableEvent
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RemovingOutlineEventArgs"/> class.
        /// </summary>
        /// <param name="player"><inheritdoc cref="Player"/></param>
        /// <param name="effect"><inheritdoc cref="Effect"/></param>
        /// <param name="isAllowed"><inheritdoc cref="IsAllowed"/></param>
        public RemovingOutlineEventArgs(Player player, OutlineEffect effect, bool isAllowed = true)
        {
            Player = player;
            Effect = effect;
            IsAllowed = isAllowed;
        }

        /// <inheritdoc/>
        public Player Player { get; }

        /// <inheritdoc/>
        public OutlineEffect Effect { get; }

        /// <inheritdoc/>
        public int OutlineId => Effect.OutlineId;

        /// <inheritdoc/>
        public Color Color => Effect.OutlineColor;

        /// <inheritdoc/>
        public float Thickness => Effect.OutlineThickness;

        /// <inheritdoc/>
        public int Priority => Effect.Priority;

        /// <inheritdoc/>
        public bool SeeThroughWalls => Effect.SeeThroughWalls;

        /// <inheritdoc/>
        public bool Fill => Effect.Fill;

        /// <inheritdoc/>
        public float StencilShrink => Effect.StencilShrink;

        /// <summary>
        /// Gets or sets a value indicating whether the outline can be removed from the player.
        /// </summary>
        public bool IsAllowed { get; set; }
    }
}