// -----------------------------------------------------------------------
// <copyright file="Lift.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.API.Features
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Exiled.API.Enums;
    using Exiled.API.Extensions;
    using Exiled.API.Features.Doors;
    using Exiled.API.Features.Pools;
    using Exiled.API.Interfaces;

    using Interactables.Interobjects;
    using Interactables.Interobjects.DoorUtils;

    using UnityEngine;

    using Utils;

    using static Interactables.Interobjects.ElevatorChamber;

    using Elevator = Interactables.Interobjects.ElevatorDoor;

    /// <summary>
    /// The in-game lift.
    /// </summary>
    public class Lift : IWrapper<ElevatorChamber>, IWorldSpace
    {
        /// <summary>
        /// A <see cref="Dictionary{TKey,TValue}"/> containing all known <see cref="ElevatorChamber"/>s and their corresponding <see cref="Lift"/>.
        /// </summary>
        internal static readonly Dictionary<ElevatorChamber, Lift> ElevatorChamberToLift = new(9, new ComponentsEqualityComparer());

        /// <summary>
        /// Internal list that contains all ElevatorDoor for current group.
        /// </summary>
        private readonly List<Elevator> internalDoorsList = ListPool<Elevator>.Pool.Get();

        /// <summary>
        /// Initializes a new instance of the <see cref="Lift"/> class.
        /// </summary>
        /// <param name="elevator">The <see cref="ElevatorChamber"/> to wrap.</param>
        internal Lift(ElevatorChamber elevator)
        {
            Base = elevator;
            ElevatorAutoReturn = elevator.GetComponent<ElevatorAutoReturn>();
            ElevatorChamberToLift.Add(elevator, this);

            internalDoorsList.AddRange(Elevator.AllElevatorDoors[Group]);
        }

        /// <summary>
        /// Finalizes an instance of the <see cref="Lift"/> class.
        /// </summary>
        ~Lift() => ListPool<Elevator>.Pool.Return(internalDoorsList);

        /// <summary>
        /// Gets a <see cref="IEnumerable{T}"/> of <see cref="Lift"/> which contains all the <see cref="Lift"/> instances.
        /// </summary>
        public static IReadOnlyCollection<Lift> List => ElevatorChamberToLift.Values;

        /// <summary>
        /// Gets a random <see cref="Lift"/>.
        /// </summary>
        /// <returns><see cref="Lift"/> object.</returns>
        public static Lift Random => List.Random();

        /// <summary>
        /// Gets the base <see cref="ElevatorChamber"/>.
        /// </summary>
        public ElevatorChamber Base { get; }

        /// <summary>
        /// Gets the base <see cref="ElevatorAutoReturn"/>.
        /// </summary>
        /// <remarks>Would be null for any elevator that do not used <see cref="Interactables.Interobjects.ElevatorAutoReturn"/>.</remarks>
        public ElevatorAutoReturn ElevatorAutoReturn { get; }

        /// <summary>
        /// Gets a value of the internal doors list.
        /// </summary>
        public IReadOnlyCollection<Doors.ElevatorDoor> Doors => internalDoorsList.Select(Door.Get<Doors.ElevatorDoor>).ToList();

        /// <summary>
        /// Gets a <see cref="IEnumerable{T}"/> of <see cref="Player"/> in the <see cref="Room"/>.
        /// </summary>
        public IEnumerable<Player> Players => Player.List.Where(x => RelativeBounds.Contains(x.Position));

        /// <summary>
        /// Gets the lift's name.
        /// </summary>
        public string Name => Group.ToString();

        /// <summary>
        /// Gets the <see cref="UnityEngine.GameObject"/> of the lift.
        /// </summary>
        public GameObject GameObject => Base.gameObject;

        /// <summary>
        /// Gets the lift's <see cref="UnityEngine.Transform"/>.
        /// </summary>
        public Transform Transform => Base.transform;

        /// <summary>
        /// Gets or sets the lift's position.
        /// </summary>
        public Vector3 Position
        {
            get => Transform.position;
            set => Transform.position = value;
        }

        /// <summary>
        /// Gets or sets the lift's rotation.
        /// </summary>
        public Quaternion Rotation
        {
            get => Transform.rotation;
            set => Transform.rotation = value;
        }

        /// <summary>
        /// Gets or sets the lift's <see cref="ElevatorChamber"/> status.
        /// </summary>
        public ElevatorSequence Status
        {
            get => Base.CurSequence;
            set => Base.CurSequence = value;
        }

        /// <summary>
        /// Gets the <see cref="Utils.RelativeBounds"/> representing the space inside the lift.
        /// </summary>
        public RelativeBounds RelativeBounds => Base.WorldspaceBounds;

        /// <summary>
        /// Gets the lift's <see cref="ElevatorType"/>.
        /// </summary>
        public ElevatorType Type => Group switch
        {
            ElevatorGroup.Scp049 => ElevatorType.Scp049,
            ElevatorGroup.Scp914 => ElevatorType.Scp914,
            ElevatorGroup.GateA01 or ElevatorGroup.GateA02 => ElevatorType.GateA,
            ElevatorGroup.GateB => ElevatorType.GateB,
            ElevatorGroup.ServerRoom => ElevatorType.ServerRoom,
            ElevatorGroup.LczA01 or ElevatorGroup.LczA02 => ElevatorType.LczA,
            ElevatorGroup.LczB01 or ElevatorGroup.LczB02 => ElevatorType.LczB,
            ElevatorGroup.LczC01 or ElevatorGroup.LczC02 => ElevatorType.LczC,
            ElevatorGroup.Nuke01 or ElevatorGroup.Nuke02 => ElevatorType.Nuke,
            ElevatorGroup.SzMiniwaveSpawn01 or ElevatorGroup.SzMiniwaveSpawn02 or ElevatorGroup.SzMiniwaveSpawn03
            or ElevatorGroup.SzMiniwaveSpawn04 or ElevatorGroup.SzMiniwaveSpawn05 => ElevatorType.SzMiniwaveSpawn,
            _ => ElevatorType.Unknown,
        };

        /// <summary>
        /// Gets the <see cref="ElevatorGroup"/>.
        /// </summary>
        public ElevatorGroup Group => Base.AssignedGroup;

        /// <summary>
        /// Gets a value indicating whether the lift is operative.
        /// </summary>
        public bool IsOperative => Base.IsReady;

        /// <summary>
        /// Gets a value indicating whether the lift is currently moving.
        /// </summary>
        public bool IsMoving => Status is ElevatorSequence.MovingAway or ElevatorSequence.Arriving;

        /// <summary>
        /// Gets a value indicating whether the lift is locked.
        /// </summary>
        public bool IsLocked => Base.ActiveLocksAnyDoors > 0 || Base.ActiveLocksAllDoors > 0;

        /// <summary>
        /// Gets or sets the <see cref="TravelTime"/>.
        /// </summary>
        public float TravelTime
        {
            get => Base is StandardElevatorChamber standardElevatorChamber ? standardElevatorChamber._travelTime : 0;
            set
            {
                if (Base is StandardElevatorChamber standardElevatorChamber)
                    standardElevatorChamber._travelTime = value;
            }
        }

        /// <summary>
        /// Gets the <see cref="RotationTime"/>.
        /// </summary>
        public float RotationTime => Base is StandardElevatorChamber standardElevatorChamber ? standardElevatorChamber._rotationTime : 0;

        /// <summary>
        /// Gets the <see cref="DoorOpenTime"/>.
        /// </summary>
        public float DoorOpenTime => Base._doorOpenTime;

        /// <summary>
        /// Gets the <see cref="DoorCloseTime"/>.
        /// </summary>
        public float DoorCloseTime => Base._doorCloseTime;

        /// <summary>
        /// Gets the total <see cref="MoveTime"/>.
        /// </summary>
        public float MoveTime => TravelTime + RotationTime + DoorOpenTime + DoorCloseTime;

        /// <summary>
        /// Gets the <see cref="CurrentLevel"/>.
        /// </summary>
        public int CurrentLevel => Base.DestinationLevel;

        /// <summary>
        /// Gets the <see cref="CurrentDestination"/>.
        /// </summary>
        public Doors.ElevatorDoor CurrentDestination => Door.Get<Doors.ElevatorDoor>(Base.DestinationDoor);

        /// <summary>
        /// Gets a <see cref="IEnumerable{T}"/> of <see cref="Lift"/> which contains all the <see cref="Lift"/> instances from the specified <see cref="Status"/>.
        /// </summary>
        /// <param name="status">The specified <see cref="ElevatorChamber"/>.</param>
        /// <returns>A <see cref="Lift"/> or <see langword="null"/> if not found.</returns>
        public static IEnumerable<Lift> Get(ElevatorSequence status) => Get(lift => lift.Status == status);

        /// <summary>
        /// Gets the <see cref="Lift"/> belonging to the <see cref="ElevatorChamber"/>, if any.
        /// </summary>
        /// <param name="elevator">The <see cref="ElevatorChamber"/> instance.</param>
        /// <returns>A <see cref="Lift"/> or <see langword="null"/> if not found.</returns>
        public static Lift Get(ElevatorChamber elevator)
        {
            if (elevator == null)
                return null;

            if (ElevatorChamberToLift.TryGetValue(elevator, out Lift lift))
                return lift;

            return new(elevator);
        }

        /// <summary>
        /// Gets the <see cref="Lift"/> corresponding to the specified <see cref="ElevatorType"/>, if any.
        /// </summary>
        /// <param name="type">The <see cref="ElevatorType"/>.</param>
        /// <returns>A <see cref="Lift"/> or <see langword="null"/> if not found.</returns>
        public static Lift Get(ElevatorType type) => Get(lift => lift.Type == type).FirstOrDefault();

        /// <summary>
        /// Gets the <see cref="Lift"/> corresponding to the specified <see cref="ElevatorGroup"/>, if any.
        /// </summary>
        /// <param name="type">The <see cref="ElevatorGroup"/>.</param>
        /// <returns>A <see cref="Lift"/> or <see langword="null"/> if not found.</returns>
        public static Lift Get(ElevatorGroup type) => Get(lift => lift.Group == type).FirstOrDefault();

        /// <summary>
        /// Gets all lifts corresponding to the specified types, if any.
        /// </summary>
        /// <param name="types">The types.</param>
        /// <returns>All corresponding lifts.</returns>
        public static IEnumerable<Lift> Get(params ElevatorType[] types) => Get(lift => types.Contains(lift.Type));

        /// <summary>
        /// Gets all lifts corresponding to the specified types, if any.
        /// </summary>
        /// <param name="types">The types.</param>
        /// <returns>All corresponding lifts.</returns>
        public static IEnumerable<Lift> Get(IEnumerable<ElevatorType> types) => Get(lift => types.Contains(lift.Type));

        /// <summary>
        /// Gets the <see cref="Lift"/> corresponding to the specified name, if any.
        /// </summary>
        /// <param name="name">The lift's name.</param>
        /// <returns>A <see cref="Lift"/> or <see langword="null"/> if not found.</returns>
        public static Lift Get(string name) => Get(lift => lift.Name == name).FirstOrDefault();

        /// <summary>
        /// Gets the <see cref="Lift"/> belonging to the <see cref="UnityEngine.GameObject"/>, if any.
        /// </summary>
        /// <param name="gameObject">The <see cref="UnityEngine.GameObject"/>.</param>
        /// <returns>A <see cref="Lift"/> or <see langword="null"/> if not found.</returns>
        public static Lift Get(GameObject gameObject) => !gameObject ? null : Get(gameObject.GetComponentInParent<ElevatorChamber>(false));

        /// <summary>
        /// Gets the <see cref="Lift"/> belonging to the <see cref="Vector3"/>, if any.
        /// </summary>
        /// <param name="position">The <see cref="Vector3"/>.</param>
        /// <returns>A <see cref="Lift"/> or <see langword="null"/> if not found.</returns>
        public static Lift Get(Vector3 position) => Get(lift => lift.RelativeBounds.Contains(position)).FirstOrDefault();

        /// <summary>
        /// Gets a <see cref="IEnumerable{T}"/> of <see cref="Lift"/> filtered based on a predicate.
        /// </summary>
        /// <param name="predicate">The condition to satisfy.</param>
        /// <returns>A <see cref="IEnumerable{T}"/> of <see cref="Lift"/> which contains elements that satisfy the condition.</returns>
        public static IEnumerable<Lift> Get(Func<Lift, bool> predicate) => List.Where(predicate);

        /// <summary>
        /// Tries to melt a <see cref="Player"/>.
        /// </summary>
        /// <param name="player">The <see cref="Player"/> to melt.</param>
        /// <returns><see langword="true"/> if the player was melted successfully; otherwise, <see langword="false"/>.</returns>
        /// <seealso cref="Player.EnableEffect(EffectType, float, bool)"/>
        public static bool TryMeltPlayer(Player player)
        {
            if (player.Position.y is >= 200 or <= -200)
                return false;

            player.EnableEffect(EffectType.Decontaminating);

            return true;
        }

        /// <summary>
        /// Tries to start the lift.
        /// </summary>
        /// <param name="level">The destination level.</param>
        /// <param name="allowQueueing">Allowing queing.</param>
        public void TryStart(int level, bool allowQueueing = false) => Base.ServerSetDestination(level, allowQueueing);

        /// <summary>
        /// Changes lock of the lift.
        /// </summary>
        /// <param name="lockReason">Type of lift lockdown.</param>
        public void ChangeLock(DoorLockReason lockReason)
        {
            bool forceLock = lockReason != DoorLockReason.None;

            foreach (Doors.ElevatorDoor door in Doors)
            {
                if (!forceLock)
                {
                    door.DoorLockReason = 0;

                    door.ChangeLock(DoorLockReason.None);
                }
                else
                {
                    door.ChangeLock((DoorLockReason)lockReason);
                }
            }
        }

        /// <summary>
        /// Returns whether the provided <see cref="Vector3">position</see> is inside the lift.
        /// </summary>
        /// <param name="point">The position.</param>
        /// <returns><see langword="true"/> if the point is inside the elevator. Otherwise, <see langword="false"/>.</returns>
        public bool IsInElevator(Vector3 point) => RelativeBounds.Contains(point);

        /// <summary>
        /// Returns the Lift in a human-readable format.
        /// </summary>
        /// <returns>A string containing Lift-related data.</returns>
        public override string ToString() => $"{Type} {Status} [{CurrentLevel}] *{IsLocked}*";
    }
}