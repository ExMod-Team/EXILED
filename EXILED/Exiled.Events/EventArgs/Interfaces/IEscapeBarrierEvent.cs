// -----------------------------------------------------------------------
// <copyright file="IEscapeBarrierEvent.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.EventArgs.Interfaces
{
    using Exiled.API.Enums;
    using Exiled.API.Features;

    /// <summary>
    /// Represents an event involving an escape barrier arm.
    /// </summary>
    public interface IEscapeBarrierEvent : IExiledEvent
    {
        /// <summary>
        /// Gets the barrier that owns the arm.
        /// </summary>
        EscapeBarrier Barrier { get; }

        /// <summary>
        /// Gets the arm whose target is changing.
        /// </summary>
        EscapeBarrierArm Arm { get; }

        /// <summary>
        /// Gets a value indicating whether the arm is opening.
        /// </summary>
        bool IsOpening { get; }

        /// <summary>
        /// Gets the reason for the change.
        /// </summary>
        EscapeBarrierChangeReason Reason { get; }
    }
}