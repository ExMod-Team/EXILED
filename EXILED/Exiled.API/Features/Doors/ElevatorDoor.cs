// -----------------------------------------------------------------------
// <copyright file="ElevatorDoor.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.API.Features.Doors
{
    using System.Collections.Generic;
    using System.Linq;

    using Exiled.API.Enums;
    using Exiled.API.Extensions;

    using Interactables.Interobjects;

    using UnityEngine;

    /// <summary>
    /// Represents an elevator door.
    /// </summary>
    public class ElevatorDoor : BasicDoor
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ElevatorDoor"/> class.
        /// </summary>
        /// <param name="door">The base <see cref="Interactables.Interobjects.ElevatorDoor"/> for this door.</param>
        /// <param name="room">The <see cref="Room"/> for this door.</param>
        internal ElevatorDoor(Interactables.Interobjects.ElevatorDoor door, List<Room> room)
            : base(door, room)
        {
            Base = door;
            Panel = Object.FindObjectsByType<ElevatorPanel>(FindObjectsInactive.Include).FirstOrDefault(x => x._door == door);
        }

        /// <summary>
        /// Gets the base <see cref="Interactables.Interobjects.ElevatorDoor"/>.
        /// </summary>
        public new Interactables.Interobjects.ElevatorDoor Base { get; }

        /// <summary>
        /// Gets the <see cref="ElevatorGroup"/> that this door's <see cref="Lift"/> belongs to.
        /// </summary>
        public ElevatorGroup Group => Base.Group;

        /// <summary>
        /// Gets the <see cref="ElevatorPanel"/> associated with this lift.
        /// </summary>
        public ElevatorPanel Panel { get; }

        /// <summary>
        /// Gets the type according to <see cref="Group"/>.
        /// </summary>
        public ElevatorType ElevatorType => Group.GetElevatorType();

        /// <summary>
        /// Gets the <see cref="Lift"/> associated with this elevator door. Can be <see langword="null"/> until the lifts are spawned.
        /// </summary>
        public Lift Lift => Lift.Get(Group);

        /// <summary>
        /// Returns the Door in a human-readable format.
        /// </summary>
        /// <returns>A string containing Door-related data.</returns>
        public override string ToString() => $"{base.ToString()} !{ElevatorType}!";
    }
}