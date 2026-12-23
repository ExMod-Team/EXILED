// -----------------------------------------------------------------------
// <copyright file="LightController.cs" company="ExMod Team">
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

    using RoomLightController = MapGeneration.Distributors.EmergencyGenerator;

    /// <summary>
    /// Wrapper class for <see cref="RoomLightController"/>.
    /// </summary>
    public class LightController : IWrapper<RoomLightController>, IWorldSpace
    {
        /// <summary>
        /// A <see cref="List{T}"/> of <see cref="LightController"/> on the map.
        /// </summary>
        internal static readonly Dictionary<RoomLightController, LightController> RoomLightControllerToLightController = new(new ComponentsEqualityComparer());

        /// <summary>
        /// Initializes a new instance of the <see cref="LightController"/> class.
        /// </summary>
        /// <param name="baseRoomLightController">The <see cref="RoomLightController"/>.</param>
        internal LightController(RoomLightController baseRoomLightController)
        {
            Base = baseRoomLightController;
            RoomLightControllerToLightController.Add(baseRoomLightController, this);
        }

        /// <summary>
        /// Gets a <see cref="IEnumerable{T}"/> of <see cref="LightController"/> which contains all the <see cref="LightController"/> instances.
        /// </summary>
        public static IReadOnlyCollection<LightController> List => RoomLightControllerToLightController.Values;

        /// <summary>
        /// Gets the base <see cref="RoomLightController"/>.
        /// </summary>
        public RoomLightController Base { get; }

        /// <summary>
        /// Gets the <see cref="UnityEngine.GameObject"/> of the lightController.
        /// </summary>
        public GameObject GameObject => Base.gameObject;

        /// <summary>
        /// Gets the <see cref="UnityEngine.Transform"/> of the lightController.
        /// </summary>
        public Transform Transform => Base.transform;

        /// <summary>
        /// Gets the <see cref="Color"/> of the lightController.
        /// </summary>
        public Color Color => Base.NetworkOverrideColor;

        /// <summary>
        /// Gets the position of the lightController.
        /// </summary>
        public Vector3 Position => Transform.position;

        /// <summary>
        /// Gets the rotation of the lightController.
        /// </summary>
        /// <remarks>The setter only works in the y-axis (left to right) due to base game limitations.</remarks>
        public Quaternion Rotation => Transform.rotation;

        /// <summary>
        /// Gets the <see cref="LightController"/> belonging to the <see cref="RoomLightController"/>, if any.
        /// </summary>
        /// <param name="roomLightController">The <see cref="RoomLightController"/> instance.</param>
        /// <returns>A <see cref="LightController"/> or <see langword="null"/> if not found.</returns>
        public static LightController Get(RoomLightController roomLightController)
        {
            if (roomLightController == null)
                return null;

            if (RoomLightControllerToLightController.TryGetValue(roomLightController, out LightController lightController))
                return lightController;

            return new(roomLightController);
        }

        /// <summary>
        /// Gets a <see cref="IEnumerable{T}"/> of <see cref="LightController"/> filtered based on a predicate.
        /// </summary>
        /// <param name="predicate">The condition to satisfy.</param>
        /// <returns>A <see cref="IEnumerable{T}"/> of <see cref="LightController"/> which contains elements that satisfy the condition.</returns>
        public static IEnumerable<LightController> Get(Func<LightController, bool> predicate) => List.Where(predicate);

        /// <summary>
        /// Try-get a <see cref="LightController"/> belonging to the <see cref="RoomLightController"/>, if any.
        /// </summary>
        /// <param name="roomLightController">The <see cref="RoomLightController"/> instance.</param>
        /// <param name="lightController">A <see cref="LightController"/> or <see langword="null"/> if not found.</param>
        /// <returns>Whether a lightController was found.</returns>
        public static bool TryGet(RoomLightController roomLightController, out LightController lightController)
        {
            lightController = Get(roomLightController);
            return lightController is not null;
        }

        /// <summary>
        /// Try-get a <see cref="IEnumerable{T}"/> of <see cref="LightController"/> filtered based on a predicate.
        /// </summary>
        /// <param name="predicate">The condition to satisfy.</param>
        /// <param name="emergencyGenerators">A <see cref="IEnumerable{T}"/> of <see cref="LightController"/> which contains elements that satisfy the condition.</param>
        /// <returns>Whether at least one lightController was found.</returns>
        public static bool TryGet(Func<LightController, bool> predicate, out IEnumerable<LightController> emergencyGenerators)
        {
            emergencyGenerators = Get(predicate);
            return emergencyGenerators.Any();
        }
    }
}