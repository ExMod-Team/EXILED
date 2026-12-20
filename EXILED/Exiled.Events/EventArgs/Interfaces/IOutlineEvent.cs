// -----------------------------------------------------------------------
// <copyright file="IOutlineEvent.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.EventArgs.Interfaces
{
    using Effects.Outlines;

    using UnityEngine;

    /// <summary>
    /// Represents an event involving an <see cref="OutlineEffect"/>.
    /// </summary>
    public interface IOutlineEvent : IExiledEvent
    {
        /// <summary>
        /// Gets the outline effect involved in the event.
        /// </summary>
        OutlineEffect Effect { get; }

        /// <summary>
        /// Gets the ID of the outline effect.
        /// </summary>
        int OutlineId { get; }

        /// <summary>
        /// Gets the color of the outline.
        /// </summary>
        Color Color { get; }

        /// <summary>
        /// Gets the thickness of the outline.
        /// </summary>
        float Thickness { get; }

        /// <summary>
        /// Gets the priority of the outline. Higher values take precedence.
        /// </summary>
        int Priority { get; }

        /// <summary>
        /// Gets a value indicating whether the outline is visible through walls.
        /// </summary>
        bool SeeThroughWalls { get; }

        /// <summary>
        /// Gets a value indicating whether the outline fills the silhouette.
        /// </summary>
        bool Fill { get; }

        /// <summary>
        /// Gets the amount by which the stencil mask is shrunk.
        /// </summary>
        float StencilShrink { get; }
    }
}