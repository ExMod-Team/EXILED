// -----------------------------------------------------------------------
// <copyright file="IEmergencyGeneratorEvent.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.EventArgs.Interfaces
{
    using Exiled.API.Features;

    /// <summary>
    /// Represents an event involving an <see cref="EmergencyGenerator"/>.
    /// </summary>
    public interface IEmergencyGeneratorEvent : IExiledEvent
    {
        /// <summary>
        /// Gets the emergency generator involved in the event.
        /// </summary>
        EmergencyGenerator Generator { get; }
    }
}