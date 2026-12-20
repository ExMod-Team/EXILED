// -----------------------------------------------------------------------
// <copyright file="RemovingPickupOutlineEventArgs.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.EventArgs.Item
{
    using Effects.Outlines;

    using Exiled.API.Features.Pickups;
    using Exiled.Events.EventArgs.Interfaces;

    using UnityEngine;

    /// <summary>
    /// Contains information before an outline is removed from a pickup.
    /// </summary>
    public class RemovingPickupOutlineEventArgs : IPickupEvent, IOutlineEvent, IDeniableEvent
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RemovingPickupOutlineEventArgs"/> class.
        /// </summary>
        /// <param name="pickup"><inheritdoc cref="Pickup"/></param>
        /// <param name="effect"><inheritdoc cref="Effect"/></param>
        /// <param name="isAllowed"><inheritdoc cref="IsAllowed"/></param>
        public RemovingPickupOutlineEventArgs(Pickup pickup, OutlineEffect effect, bool isAllowed = true)
        {
            Pickup = pickup;
            Effect = effect;
            IsAllowed = isAllowed;
        }

        /// <inheritdoc/>
        public Pickup Pickup { get; }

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
        /// Gets or sets a value indicating whether the outline can be removed from the pickup.
        /// </summary>
        public bool IsAllowed { get; set; }
    }
}