// -----------------------------------------------------------------------
// <copyright file="ChangedEscapeBarrierEventArgs.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.EventArgs.Map
{
    using Exiled.API.Enums;
    using Exiled.API.Features;
    using Exiled.Events.EventArgs.Interfaces;

    /// <summary>
    /// Contains information about an escape barrier arm whose synchronized target has changed.
    /// </summary>
    public class ChangedEscapeBarrierEventArgs : IEscapeBarrierEvent
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ChangedEscapeBarrierEventArgs"/> class.
        /// </summary>
        /// <param name="arm"><inheritdoc cref="Arm"/></param>
        /// <param name="isOpening"><inheritdoc cref="IsOpening"/></param>
        /// <param name="reason"><inheritdoc cref="Reason"/></param>
        public ChangedEscapeBarrierEventArgs(EscapeBarrierArm arm, bool isOpening, EscapeBarrierChangeReason reason)
        {
            Arm = arm;
            IsOpening = isOpening;
            Reason = reason;
        }

        /// <inheritdoc/>
        public EscapeBarrier Barrier => Arm.Barrier;

        /// <inheritdoc/>
        public EscapeBarrierArm Arm { get; }

        /// <summary>
        /// Gets a value indicating whether the arm is opening. The animation may still be in progress.
        /// </summary>
        public bool IsOpening { get; }

        /// <inheritdoc/>
        public EscapeBarrierChangeReason Reason { get; }
    }
}