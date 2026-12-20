// -----------------------------------------------------------------------
// <copyright file="AddingPickupOutlineEventArgs.cs" company="ExMod Team">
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
    /// Contains information before an outline is added to a pickup.
    /// </summary>
    public class AddingPickupOutlineEventArgs : IPickupEvent, IOutlineEvent, IDeniableEvent
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AddingPickupOutlineEventArgs"/> class.
        /// </summary>
        /// <param name="pickup"><inheritdoc cref="Pickup"/></param>
        /// <param name="color"><inheritdoc cref="Color"/></param>
        /// <param name="thickness"><inheritdoc cref="Thickness"/></param>
        /// <param name="priority"><inheritdoc cref="Priority"/></param>
        /// <param name="seeThroughWalls"><inheritdoc cref="SeeThroughWalls"/></param>
        /// <param name="fill"><inheritdoc cref="Fill"/></param>
        /// <param name="stencilShrink"><inheritdoc cref="StencilShrink"/></param>
        /// <param name="isAllowed"><inheritdoc cref="IsAllowed"/></param>
        public AddingPickupOutlineEventArgs(Pickup pickup, Color color, float thickness = 1f, int priority = 0, bool seeThroughWalls = false, bool fill = false, float stencilShrink = 0f, bool isAllowed = true)
            : this(pickup, new OutlineEffect(priority, color, thickness, stencilShrink, seeThroughWalls, fill, null), isAllowed)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AddingPickupOutlineEventArgs"/> class.
        /// </summary>
        /// <param name="pickup"><inheritdoc cref="Pickup"/></param>
        /// <param name="effect"><inheritdoc cref="Effect"/></param>
        /// <param name="isAllowed"><inheritdoc cref="IsAllowed"/></param>
        public AddingPickupOutlineEventArgs(Pickup pickup, OutlineEffect effect, bool isAllowed = true)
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

        /// <summary>
        /// Gets or sets the color of the outline.
        /// </summary>
        public Color Color
        {
            get => Effect.OutlineColor;
            set => Effect.OutlineColor = value;
        }

        /// <summary>
        /// Gets or sets the thickness of the outline.
        /// </summary>
        public float Thickness
        {
            get => Effect.OutlineThickness;
            set => Effect.OutlineThickness = value;
        }

        /// <summary>
        /// Gets or sets the priority of the outline. Higher values take precedence.
        /// </summary>
        public int Priority
        {
            get => Effect.Priority;
            set => Effect.Priority = value;
        }

        /// <summary>
        /// Gets or sets a value indicating whether the outline is visible through walls.
        /// </summary>
        public bool SeeThroughWalls
        {
            get => Effect.SeeThroughWalls;
            set => Effect.SeeThroughWalls = value;
        }

        /// <summary>
        /// Gets or sets a value indicating whether the outline fills the silhouette.
        /// </summary>
        public bool Fill
        {
            get => Effect.Fill;
            set => Effect.Fill = value;
        }

        /// <summary>
        /// Gets or sets the amount by which the stencil mask is shrunk.
        /// </summary>
        public float StencilShrink
        {
            get => Effect.StencilShrink;
            set => Effect.StencilShrink = value;
        }

        /// <summary>
        /// Gets or sets a value indicating whether the outline can be added to the pickup.
        /// </summary>
        public bool IsAllowed { get; set; }
    }
}