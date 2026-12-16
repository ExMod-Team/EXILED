// -----------------------------------------------------------------------
// <copyright file="IMetalGateEvent.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.EventArgs.Interfaces
{
    using Exiled.API.Features.Hazards;

    /// <summary>
    /// Represents an event involving a <see cref="MetalGate"/>.
    /// </summary>
    public interface IMetalGateEvent : IExiledEvent
    {
        /// <summary>
        /// Gets the metal gate involved in the event.
        /// </summary>
        MetalGate MetalGate { get; }
    }
}