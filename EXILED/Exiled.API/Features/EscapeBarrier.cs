// -----------------------------------------------------------------------
// <copyright file="EscapeBarrier.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.API.Features
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Exiled.API.Interfaces;

    using UnityEngine;

    using BaseEscapeBarrier = global::EscapeBarrier;

    /// <summary>
    /// A group of independently controlled barrier arms at the surface exit.
    /// </summary>
    public class EscapeBarrier : IWrapper<BaseEscapeBarrier>, IWorldSpace
    {
        /// <summary>
        /// Maps each base-game barrier to its wrapper.
        /// </summary>
        internal static readonly Dictionary<BaseEscapeBarrier, EscapeBarrier> BaseEscapeBarrierToEscapeBarrier = new(new ComponentsEqualityComparer());

        private readonly EscapeBarrierArm[] arms;

        /// <summary>
        /// Initializes a new instance of the <see cref="EscapeBarrier"/> class.
        /// </summary>
        /// <param name="barrier">The base-game escape barrier.</param>
        internal EscapeBarrier(BaseEscapeBarrier barrier)
        {
            Base = barrier;
            BaseEscapeBarrierToEscapeBarrier.Add(barrier, this);

            // EscapeBarrier does not declare its own OnDestroy.
            barrier.destroyCancellationToken.Register(() => BaseEscapeBarrierToEscapeBarrier.Remove(barrier));

            arms = new EscapeBarrierArm[barrier._barriers.Length];
            for (int i = 0; i < arms.Length; i++)
                arms[i] = new EscapeBarrierArm(this, i);
        }

        /// <summary>
        /// Gets all escape barriers on the map.
        /// </summary>
        public static IReadOnlyCollection<EscapeBarrier> List => BaseEscapeBarrierToEscapeBarrier.Values;

        /// <inheritdoc/>
        public BaseEscapeBarrier Base { get; }

        /// <summary>
        /// Gets the barrier's game object.
        /// </summary>
        public GameObject GameObject => Base.gameObject;

        /// <summary>
        /// Gets the barrier's transform.
        /// </summary>
        public Transform Transform => Base.transform;

        /// <summary>
        /// Gets the barrier's world position.
        /// </summary>
        public Vector3 Position => Transform.position;

        /// <summary>
        /// Gets the barrier's world rotation.
        /// </summary>
        public Quaternion Rotation => Transform.rotation;

        /// <summary>
        /// Gets or sets the world-space bounds used to detect Class-D personnel and scientists.
        /// Changing these bounds does not change the escape zones.
        /// </summary>
        public Bounds DetectionBounds
        {
            get => Base._worldspaceBounds;
            set => Base._worldspaceBounds = value;
        }

        /// <summary>
        /// Gets the arms in the order used by the game's synchronized bitmask.
        /// </summary>
        public IReadOnlyList<EscapeBarrierArm> Barriers => arms;

        /// <summary>
        /// Gets a value indicating whether all arms are targeting the open position.
        /// </summary>
        public bool IsOpen => Array.TrueForAll(arms, arm => arm.IsOpen);

        /// <summary>
        /// Gets or sets a value indicating whether automatic control is disabled for all arms.
        /// </summary>
        public bool IsLocked
        {
            get => Array.TrueForAll(arms, arm => arm.IsLocked);
            set
            {
                foreach (EscapeBarrierArm arm in arms)
                    arm.IsLocked = value;
            }
        }

        /// <summary>
        /// Gets the wrapper for a base-game escape barrier.
        /// </summary>
        /// <param name="barrier">The base-game barrier.</param>
        /// <returns>The wrapper, or <see langword="null"/> if the barrier does not exist.</returns>
        public static EscapeBarrier Get(BaseEscapeBarrier barrier)
        {
            if (barrier == null)
                return null;

            return BaseEscapeBarrierToEscapeBarrier.TryGetValue(barrier, out EscapeBarrier wrapper) ? wrapper : new EscapeBarrier(barrier);
        }

        /// <summary>
        /// Gets the escape barriers matching a predicate.
        /// </summary>
        /// <param name="predicate">The condition each barrier must satisfy.</param>
        /// <returns>The matching escape barriers.</returns>
        public static IEnumerable<EscapeBarrier> Get(Func<EscapeBarrier, bool> predicate) => List.Where(predicate);

        /// <summary>
        /// Tries to get the wrapper for a base-game escape barrier.
        /// </summary>
        /// <param name="barrier">The base-game barrier.</param>
        /// <param name="wrapper">The corresponding wrapper, or <see langword="null"/> if the barrier does not exist.</param>
        /// <returns>Whether the barrier was found.</returns>
        public static bool TryGet(BaseEscapeBarrier barrier, out EscapeBarrier wrapper) => (wrapper = Get(barrier)) is not null;

        /// <summary>
        /// Tries to get the escape barriers matching a predicate.
        /// </summary>
        /// <param name="predicate">The condition each barrier must satisfy.</param>
        /// <param name="barriers">The matching escape barriers.</param>
        /// <returns>Whether at least one barrier was found.</returns>
        public static bool TryGet(Func<EscapeBarrier, bool> predicate, out IEnumerable<EscapeBarrier> barriers) => (barriers = Get(predicate)).Any();

        /// <summary>
        /// Opens and holds each arm unless its change is denied.
        /// </summary>
        public void Open()
        {
            foreach (EscapeBarrierArm arm in arms)
                arm.Open();
        }

        /// <summary>
        /// Closes and holds each arm unless its change is denied.
        /// </summary>
        public void Close()
        {
            foreach (EscapeBarrierArm arm in arms)
                arm.Close();
        }

        /// <summary>
        /// Returns all arms to automatic control on the next physics update.
        /// </summary>
        public void Reset() => IsLocked = false;

        /// <summary>
        /// Keeps locked arms and previously denied requests at their current targets.
        /// </summary>
        /// <param name="openMask">The arms requested to open.</param>
        /// <param name="civilianDetected">Whether a civilian triggered the barrier.</param>
        /// <returns>The mask for the game's normal comparison and sync.</returns>
        internal byte GetOpenMask(byte openMask, bool civilianDetected)
        {
            foreach (EscapeBarrierArm arm in arms)
            {
                if (!arm.CanChange((openMask & arm.Mask) != 0, civilianDetected))
                    openMask = (byte)((openMask & ~arm.Mask) | (Base._barrierOpenBitmask & arm.Mask));
            }

            return openMask;
        }
    }
}