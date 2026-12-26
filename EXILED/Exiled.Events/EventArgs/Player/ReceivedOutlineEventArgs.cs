// -----------------------------------------------------------------------
// <copyright file="ReceivedOutlineEventArgs.cs" company="ExMod Team">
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
    /// Contains information after a player receives an outline.
    /// </summary>
    public class ReceivedOutlineEventArgs : IPlayerEvent, IOutlineEvent
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ReceivedOutlineEventArgs"/> class.
        /// </summary>
        /// <param name="player"><inheritdoc cref="Player"/></param>
        /// <param name="effect"><inheritdoc cref="Effect"/></param>
        public ReceivedOutlineEventArgs(Player player, OutlineEffect effect)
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
    }
}