// -----------------------------------------------------------------------
// <copyright file="EscapeBarrierArm.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.API.Features
{
    using Exiled.API.Enums;
    using Exiled.API.Interfaces;

    using UnityEngine;

    /// <summary>
    /// A single arm of an <see cref="EscapeBarrier"/>.
    /// </summary>
    public class EscapeBarrierArm : IWorldSpace
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EscapeBarrierArm"/> class.
        /// </summary>
        /// <param name="barrier">The owning barrier.</param>
        /// <param name="index">The index of this arm in the barrier.</param>
        internal EscapeBarrierArm(EscapeBarrier barrier, int index)
        {
            Barrier = barrier;
            Index = index;
        }

        /// <summary>
        /// Gets the barrier that controls this arm.
        /// </summary>
        public EscapeBarrier Barrier { get; }

        /// <summary>
        /// Gets the zero-based index of this arm in <see cref="EscapeBarrier.Barriers"/>.
        /// </summary>
        public int Index { get; }

        /// <summary>
        /// Gets the arm's transform.
        /// </summary>
        public Transform Transform => Barrier.Base._barriers[Index]._targetTransform;

        /// <summary>
        /// Gets the arm's world position.
        /// </summary>
        public Vector3 Position => Transform.position;

        /// <summary>
        /// Gets the arm's world rotation.
        /// </summary>
        public Quaternion Rotation => Transform.rotation;

        /// <summary>
        /// Gets a value indicating whether the arm is targeting the open position.
        /// The arm may still be moving.
        /// </summary>
        public bool IsOpen => (Barrier.Base._barrierOpenBitmask & Mask) != 0;

        /// <summary>
        /// Gets or sets a value indicating whether the arm ignores automatic changes.
        /// Unlocking also clears a previously denied automatic request.
        /// </summary>
        public bool IsLocked
        {
            get;
            set
            {
                field = value;
                DeniedReason = null;
            }
        }

        /// <summary>
        /// Gets the bit for this arm in the synchronized mask.
        /// </summary>
        internal int Mask => 1 << Index;

        /// <summary>
        /// Gets the reason for the pending change.
        /// </summary>
        internal EscapeBarrierChangeReason Reason { get; private set; } = EscapeBarrierChangeReason.Custom;

        /// <summary>
        /// Gets or sets the automatic request denied for this arm.
        /// </summary>
        internal EscapeBarrierChangeReason? DeniedReason { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this arm is already raising a change event.
        /// </summary>
        internal bool IsChanging { get; set; }

        /// <summary>
        /// Opens the arm and holds it open until <see cref="Reset"/> or another manual change.
        /// </summary>
        public void Open() => SetState(true);

        /// <summary>
        /// Closes the arm and holds it closed until <see cref="Reset"/> or another manual change.
        /// </summary>
        public void Close() => SetState(false);

        /// <summary>
        /// Returns the arm to automatic control on the next physics update.
        /// </summary>
        public void Reset() => IsLocked = false;

        /// <summary>
        /// Checks whether the game's requested target can be applied.
        /// </summary>
        /// <param name="open">Whether the game wants to open this arm.</param>
        /// <param name="civilianDetected">Whether a civilian triggered the barrier.</param>
        /// <returns>Whether the arm can change automatically.</returns>
        internal bool CanChange(bool open, bool civilianDetected)
        {
            if (IsLocked || open == IsOpen)
            {
                Reason = EscapeBarrierChangeReason.Custom;
                DeniedReason = null;
                return !IsLocked;
            }

            Reason = !open
                ? EscapeBarrierChangeReason.AutomaticClose
                : civilianDetected ? EscapeBarrierChangeReason.Civilian : EscapeBarrierChangeReason.ChaosCar;

            // The game repeats a request every physics tick until the target changes.
            if (DeniedReason == Reason)
                return false;

            DeniedReason = null;
            return true;
        }

        private void SetState(bool open)
        {
            if (IsChanging)
                return;

            bool wasLocked = IsLocked;
            EscapeBarrierChangeReason? deniedReason = DeniedReason;
            IsLocked = true;

            if (open == IsOpen)
                return;

            Reason = EscapeBarrierChangeReason.Custom;
            int current = Barrier.Base._barrierOpenBitmask;
            Barrier.Base.Network_barrierOpenBitmask = (byte)(open ? current | Mask : current & ~Mask);

            if (open != IsOpen)
            {
                IsLocked = wasLocked;
                DeniedReason = deniedReason;
            }
        }
    }
}