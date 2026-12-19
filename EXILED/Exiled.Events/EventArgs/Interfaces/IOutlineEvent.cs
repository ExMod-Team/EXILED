// -----------------------------------------------------------------------
// <copyright file="IOutlineEvent.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.EventArgs.Interfaces
{
    using Effects.Outlines;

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
    }
}