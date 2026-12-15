// -----------------------------------------------------------------------
// <copyright file="Door.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.API.Features.Doors
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Exiled.API.Enums;
    using Exiled.API.Extensions;
    using Exiled.API.Features.Core;
    using Exiled.API.Interfaces;

    using Interactables.Interobjects;
    using Interactables.Interobjects.DoorButtons;
    using Interactables.Interobjects.DoorUtils;

    using MEC;

    using Mirror;

    using UnityEngine;

    using BaseBreakableDoor = Interactables.Interobjects.BreakableDoor;
    using Breakable = BreakableDoor;
    using Checkpoint = CheckpointDoor;
    using Elevator = ElevatorDoor;

    /// <summary>
    /// A wrapper class for <see cref="DoorVariant"/>.
    /// </summary>
    public class Door : TypeCastObject<Door>, IWrapper<DoorVariant>, IWorldSpace
    {
        /// <summary>
        /// A <see cref="Dictionary{TKey,TValue}"/> containing all known <see cref="DoorVariant"/>'s and their corresponding <see cref="Door"/>.
        /// </summary>
        internal static readonly Dictionary<DoorVariant, Door> DoorVariantToDoor = new(new ComponentsEqualityComparer());

        /// <summary>
        /// Initializes a new instance of the <see cref="Door"/> class.
        /// </summary>
        /// <param name="door">The base <see cref="DoorVariant"/> for this door.</param>
        /// <param name="rooms">The <see cref="List{T}"/> of <see cref="Features.Room"/>'s for this door.</param>
        internal Door(DoorVariant door, List<Room> rooms)
        {
            Base = door;

            if (rooms != null)
            {
                DoorVariantToDoor.Add(door, this);
                RoomsValue = rooms;
                Rooms = RoomsValue.AsReadOnly();
            }

            Type = GetDoorType();
            if (Base != null && Type is DoorType.UnknownDoor or DoorType.UnknownGate or DoorType.UnknownElevator)
                Log.Warn($"[DoorType] Type: {Type} Room: {Room?.Type ?? RoomType.Unknown} Name: {Name} GameObjectName: {GameObject.name}");
        }

        /// <summary>
        /// Gets a <see cref="IEnumerable{T}"/> of <see cref="Door"/> which contains all the <see cref="Door"/> instances.
        /// </summary>
        public static IReadOnlyCollection<Door> List => DoorVariantToDoor.Values;

        /// <summary>
        /// Gets the base-game <see cref="DoorVariant"/> corresponding with this door.
        /// </summary>
        public DoorVariant Base { get; }

        /// <summary>
        /// Gets the door's <see cref="UnityEngine.GameObject"/>.
        /// </summary>
        public GameObject GameObject => Base.gameObject;

        /// <summary>
        /// Gets the door's <see cref="UnityEngine.Transform"/>.
        /// </summary>
        public Transform Transform => Base.transform;

        /// <summary>
        /// Gets the door's <see cref="DoorType"/>.
        /// </summary>
        public DoorType Type { get; }

        /// <summary>
        /// Gets the <see cref="Features.Room"/> that the door is located in.
        /// </summary>
        public Room Room => Rooms?.FirstOrDefault();

        /// <summary>
        /// Gets the <see cref="Features.Room"/>'s that the door is located in.
        /// </summary>
        public IReadOnlyCollection<Room> Rooms { get; }

        /// <summary>
        /// Gets a value indicating whether the door is fully closed.
        /// </summary>
        public virtual bool IsFullyClosed => ExactState is 0;

        /// <summary>
        /// Gets a value indicating whether the door is fully open.
        /// </summary>
        public virtual bool IsFullyOpen => ExactState is 1;

        /// <summary>
        /// Gets a value indicating whether the door is currently moving.
        /// </summary>
        public virtual bool IsMoving => !(IsFullyOpen || IsFullyClosed);

        /// <summary>
        /// Gets a value indicating the precise state of the door, from <c>0-1</c>. A value of <c>0</c> indicates the door is fully closed, while a value of <c>1</c> indicates the door is fully open. Values in-between represent the door's animation progress.
        /// </summary>
        public float ExactState => Base.GetExactState();

        /// <summary>
        /// Gets a value indicating whether the door is considered open by the game.
        /// </summary>
        public bool IsConsideredOpen => Base.IsConsideredOpen();

        /// <summary>
        /// Gets or sets a value indicating whether the door is open.
        /// </summary>
        public bool IsOpen
        {
            get => Base.NetworkTargetState;
            set => Base.NetworkTargetState = value;
        }

        /// <summary>
        /// Gets or sets a value indicating whether the door is close.
        /// </summary>
        public bool IsClosed
        {
            get => !IsOpen;
            set => IsOpen = !value;
        }

        /// <summary>
        /// Gets a value indicating whether this door is a gate.
        /// </summary>
        public bool IsGate => this is Gate;

        /// <summary>
        /// Gets a value indicating whether this door is a checkpoint door.
        /// </summary>
        public bool IsCheckpoint => this is Checkpoint;

        /// <summary>
        /// Gets a value indicating whether this door is an elevator door.
        /// </summary>
        public bool IsElevator => this is Elevator;

        /// <summary>
        /// Gets a value indicating whether this door can be damaged.
        /// </summary>
        public bool IsDamageable => this is Interfaces.IDamageableDoor;

        /// <summary>
        /// Gets a value indicating whether this door is non-interactable.
        /// </summary>
        public bool IsNonInteractable => this is Interfaces.INonInteractableDoor;

        /// <summary>
        /// Gets a value indicating whether this door is subdoor belonging to a checkpoint.
        /// </summary>
        public bool IsPartOfCheckpoint => ParentCheckpointDoor is not null;

        /// <summary>
        /// Gets the checkpoint door the door is belonging to, or null if the door doesn't belong to a checkpoint.
        /// </summary>
        public Checkpoint ParentCheckpointDoor { get; internal set; }

        /// <summary>
        /// Gets a value indicating whether this door requires a keycard to open.
        /// </summary>
        /// <remarks>
        /// This value is <see langword="false"/> if <see cref="KeycardPermissions"/> is equal to <see cref="DoorPermissionFlags.None"/>.
        /// </remarks>
        public bool IsKeycardDoor => KeycardPermissions is not DoorPermissionFlags.None;

        /// <summary>
        /// Gets or sets the keycard permissions required to open the door.
        /// </summary>
        /// <remarks>
        /// Setting this value to <see cref="DoorPermissionFlags.None"/> will allow this door to be opened without a keycard.
        /// </remarks>
        public DoorPermissionFlags KeycardPermissions
        {
            get => RequiredPermissions;
            set => RequiredPermissions = value;
        }

        /// <summary>
        /// Gets or sets the door's position.
        /// </summary>
        public Vector3 Position
        {
            get => Transform.position;
            set
            {
                NetworkServer.UnSpawn(GameObject);
                Transform.position = value;
                NetworkServer.Spawn(GameObject);
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether SCP-106 can walk through the door.
        /// </summary>
        public bool AllowsScp106
        {
            get => Base is not IScp106PassableDoor door || door.IsScp106Passable;
            set => (Base as IScp106PassableDoor)?.IsScp106Passable = value;
        }

        /// <summary>
        /// Gets a value indicating whether the door is locked.
        /// </summary>
        public bool IsLocked => DoorLockReason > 0;

        /// <summary>
        /// Gets or sets the door lock type.
        /// </summary>
        public DoorLockReason DoorLockReason
        {
            get => (DoorLockReason)Base.NetworkActiveLocks;
            set => ChangeLock(value);
        }

        /// <summary>
        /// Gets a nametag of a door.
        /// </summary>
        public DoorNametagExtension Nametag => Base.GetComponent<DoorNametagExtension>();

        /// <summary>
        /// Gets the name of this door.
        /// </summary>
        public string Name => Nametag == null ? GameObject.name.GetBefore(' ') : Nametag.GetName.RemoveBracketsOnEndOfName();

        /// <summary>
        /// Gets or sets the required permissions to open the door.
        /// </summary>
        public DoorPermissionFlags RequiredPermissions
        {
            get => Base.RequiredPermissions.RequiredPermissions;
            set => Base.RequiredPermissions.RequiredPermissions = value;
        }

        /// <summary>
        /// Gets or sets a value indicating whether all required permissions must be present to open the door.
        /// </summary>
        public bool RequireAllPermissions
        {
            get => Base.RequiredPermissions.RequireAll;
            set => Base.RequiredPermissions.RequireAll = value;
        }

        /// <summary>
        /// Gets or sets the permissions policy used to determine access to the door.
        /// </summary>
        public DoorPermissionsPolicy PermissionsPolicy
        {
            get => Base.RequiredPermissions;
            set => Base.RequiredPermissions = value;
        }

        /// <summary>
        /// Gets or sets the door's rotation.
        /// </summary>
        public Quaternion Rotation
        {
            get => Transform.rotation;
            set
            {
                NetworkServer.UnSpawn(GameObject);
                Transform.rotation = value;
                NetworkServer.Spawn(GameObject);
            }
        }

        /// <summary>
        /// Gets or sets the size scale of the door.
        /// </summary>
        public Vector3 Scale
        {
            get => Transform.localScale;
            set
            {
                NetworkServer.UnSpawn(GameObject);
                Transform.localScale = value;
                NetworkServer.Spawn(GameObject);
            }
        }

        /// <summary>
        /// Gets the door's <see cref="ZoneType"/>.
        /// </summary>
        public ZoneType Zone => Room?.Zone ?? ZoneType.Unspecified;

        /// <summary>
        /// Gets the door's <see cref="ButtonVariant"/>.
        /// </summary>
        public ButtonVariant[] Buttons => Base.Buttons;

        /// <summary>
        /// Gets a <see cref="List{T}"/> containing all <see cref="Features.Room"/>'s that are connected with <see cref="Door"/>.
        /// </summary>
        internal List<Room> RoomsValue { get; } = new();

        /// <summary>
        /// Gets the door object associated with a specific <see cref="DoorVariant"/>, or creates a new one if there isn't one.
        /// </summary>
        /// <param name="doorVariant">The base-game <see cref="DoorVariant"/>.</param>
        /// <returns>A <see cref="Door"/> wrapper object.</returns>
        public static Door Get(DoorVariant doorVariant)
        {
            if (doorVariant == null)
                return null;

            if (doorVariant.Rooms == null)
                doorVariant.RegisterRooms();

            // Exiled door must be created after the `RegisterRooms` call
            return DoorVariantToDoor[doorVariant];
        }

        /// <summary>
        /// Gets the <see cref="Door"/> by <see cref="DoorVariant"/>.
        /// </summary>
        /// <param name="doorVariant">The <see cref="DoorVariant"/> to convert into an door.</param>
        /// <typeparam name="T">The specified <see cref="Door"/> type.</typeparam>
        /// <returns>The door wrapper for the given <see cref="DoorVariant"/>.</returns>
        public static T Get<T>(DoorVariant doorVariant)
            where T : Door => Get(doorVariant) as T;

        /// <summary>
        /// Gets a <see cref="Door"/> given the specified <see cref="DoorType"/>.
        /// </summary>
        /// <param name="doorType">The <see cref="DoorType"/> to search for.</param>
        /// <returns>The <see cref="Door"/> with the given <see cref="DoorType"/> or <see langword="null"/> if not found.</returns>
        public static Door Get(DoorType doorType) => List.FirstOrDefault(x => x.Type == doorType);

        /// <summary>
        /// Gets the <see cref="Door"/> by <see cref="DoorVariant"/>.
        /// </summary>
        /// <param name="doorType">The <see cref="DoorVariant"/> to convert into an door.</param>
        /// <typeparam name="T">The specified <see cref="Door"/> type.</typeparam>
        /// <returns>The door wrapper for the given <see cref="DoorVariant"/>.</returns>
        public static T Get<T>(DoorType doorType)
            where T : Door => Get(doorType) as T;

        /// <summary>
        /// Gets a <see cref="Door"/> given the specified name.
        /// </summary>
        /// <param name="name">The name to search for.</param>
        /// <returns>The <see cref="Door"/> with the given name or <see langword="null"/> if not found.</returns>
        public static Door Get(string name)
        {
            DoorNametagExtension.NamedDoors.TryGetValue(name, out DoorNametagExtension nameExtension);
            return nameExtension is null ? null : Get(nameExtension.TargetDoor);
        }

        /// <summary>
        /// Gets the <see cref="Door"/> by <see cref="DoorVariant"/>.
        /// </summary>
        /// <param name="name">The name to search for.</param>
        /// <typeparam name="T">The specified <see cref="Door"/> type.</typeparam>
        /// <returns>The door wrapper for the given <see cref="DoorVariant"/>.</returns>
        public static T Get<T>(string name)
            where T : Door => Get(name) as T;

        /// <summary>
        /// Gets the door object associated with a specific <see cref="UnityEngine.GameObject"/>, or creates a new one if there isn't one.
        /// </summary>
        /// <param name="gameObject">The base-game <see cref="UnityEngine.GameObject"/>.</param>
        /// <returns>The <see cref="Door"/> with the given name or <see langword="null"/> if not found.</returns>
        public static Door Get(GameObject gameObject) => gameObject is null ? null : Get(gameObject.GetComponentInParent<DoorVariant>());

        /// <summary>
        /// Gets a <see cref="IEnumerable{T}"/> of <see cref="Door"/> containing all doors present in the specified <see cref="ZoneType"/>.
        /// </summary>
        /// <param name="zoneType">The zone from which looking for doors.</param>
        /// <returns>A <see cref="IEnumerable{T}"/> of <see cref="Door"/> containing all doors present in the specified <see cref="ZoneType"/>.</returns>
        public static IEnumerable<Door> Get(ZoneType zoneType) => Get(door => door.Zone == zoneType);

        /// <summary>
        /// Gets a <see cref="IEnumerable{T}"/> of <see cref="Door"/> containing all doors present in the specified zones.
        /// </summary>
        /// <param name="zoneTypes">The zones to retrieve the doors from.</param>
        /// <returns>A <see cref="IEnumerable{T}"/> of <see cref="Door"/> containing all doors present in the specified zones.</returns>
        public static IEnumerable<Door> Get(params ZoneType[] zoneTypes) => Get(door => zoneTypes.Contains(door.Zone));

        /// <summary>
        /// Gets a <see cref="IEnumerable{T}"/> of <see cref="Door"/> containing all doors present in the specified zones.
        /// </summary>
        /// <param name="zoneTypes">The zones to retrieve the doors from.</param>
        /// <returns>A <see cref="IEnumerable{T}"/> of <see cref="Door"/> containing all doors present in the specified zones.</returns>
        public static IEnumerable<Door> Get(IEnumerable<ZoneType> zoneTypes) => Get(door => zoneTypes.Contains(door.Zone));

        /// <summary>
        /// Gets a <see cref="IEnumerable{T}"/> of <see cref="Door"/> containing all doors present in the specified <see cref="Room"/>.
        /// </summary>
        /// <param name="room">The room to retrieve the doors from.</param>
        /// <returns>A <see cref="IEnumerable{T}"/> of <see cref="Door"/> containing all doors present in the specified <see cref="Room"/>.</returns>
        public static IEnumerable<Door> Get(Room room) => room.Doors;

        /// <summary>
        /// Gets a <see cref="IEnumerable{T}"/> of <see cref="Door"/> containing all doors present in the specified rooms.
        /// </summary>
        /// <param name="rooms">The rooms to retrieve the doors from.</param>
        /// <returns>A <see cref="IEnumerable{T}"/> of <see cref="Door"/> containing all doors present in the specified rooms.</returns>
        public static IEnumerable<Door> Get(params Room[] rooms)
        {
            HashSet<Door> result = new();

            foreach (Room room in rooms)
                result.AddRange(room.Doors);

            return result;
        }

        /// <summary>
        /// Gets a <see cref="IEnumerable{T}"/> of <see cref="Door"/> containing all doors present in the specified rooms.
        /// </summary>
        /// <param name="rooms">The rooms to retrieve the doors from.</param>
        /// <returns>A <see cref="IEnumerable{T}"/> of <see cref="Door"/> containing all doors present in the specified rooms.</returns>
        public static IEnumerable<Door> Get(IEnumerable<Room> rooms)
        {
            HashSet<Door> result = new();

            foreach (Room room in rooms)
                result.AddRange(room.Doors);

            return result;
        }

        /// <summary>
        /// Gets a <see cref="IEnumerable{T}"/> of <see cref="Door"/> containing all corresponding doors.
        /// </summary>
        /// <param name="types">The types to retrieve the doors from.</param>
        /// <returns>A <see cref="IEnumerable{T}"/> of <see cref="Door"/> containing all corresponding doors.</returns>
        public static IEnumerable<Door> Get(params DoorType[] types) => Get(door => types.Contains(door.Type));

        /// <summary>
        /// Gets a <see cref="IEnumerable{T}"/> of <see cref="Door"/> containing all corresponding doors.
        /// </summary>
        /// <param name="types">The types to retrieve the doors from.</param>
        /// <returns>A <see cref="IEnumerable{T}"/> of <see cref="Door"/> containing all corresponding doors.</returns>
        public static IEnumerable<Door> Get(IEnumerable<DoorType> types) => Get(door => types.Contains(door.Type));

        /// <summary>
        /// Returns the closest <see cref="Door"/> to the given <paramref name="position"/>.
        /// </summary>
        /// <param name="position">The <see cref="Vector3">position</see> to find the closest door to.</param>
        /// <param name="distance">The distance between the door and the point.</param>
        /// <returns>The door closest to the provided position.</returns>
        public static Door GetClosest(Vector3 position, out float distance)
        {
            Door doorToReturn = List.OrderBy(door => MathExtensions.DistanceSquared(position, door.Position)).FirstOrDefault();
            distance = Vector3.Distance(position, doorToReturn.Position);
            return doorToReturn;
        }

        /// <summary>
        /// Gets a random <see cref="Door"/>.
        /// </summary>
        /// <param name="type">Filters by <see cref="ZoneType"/>.</param>
        /// <param name="onlyUnbroken">A value indicating whether it filters broken doors.</param>
        /// <returns><see cref="Door"/> object.</returns>
        public static Door Random(ZoneType type = ZoneType.Unspecified, bool onlyUnbroken = false)
        {
            if (onlyUnbroken || type != ZoneType.Unspecified)
                return Get(x => (x.Room == null || x.Room.Zone.HasFlag(type) || type == ZoneType.Unspecified) && (!onlyUnbroken || !(x is Breakable { IsDestroyed: true }))).Random();

            return DoorVariantToDoor.Values.Random();
        }

        /// <summary>
        /// Gets a <see cref="IEnumerable{T}"/> of <see cref="Door"/> filtered based on a predicate.
        /// </summary>
        /// <param name="predicate">The condition to satisfy.</param>
        /// <returns>A <see cref="IEnumerable{T}"/> of <see cref="Door"/> which contains elements that satisfy the condition.</returns>
        public static IEnumerable<Door> Get(Func<Door, bool> predicate) => List.Where(predicate);

        /// <summary>
        /// Locks all <see cref="Door">doors</see> given the specified <see cref="ZoneType"/>.
        /// </summary>
        /// <param name="duration">The duration of the lockdown.</param>
        /// <param name="zoneType">The <see cref="ZoneType"/> to affect.</param>
        /// <param name="lockType">The specified <see cref="DoorLockReason"/>.</param>
        public static void LockAll(float duration, ZoneType zoneType = ZoneType.Unspecified, DoorLockReason lockType = DoorLockReason.Regular079)
        {
            foreach (Door door in Get(door => zoneType is not ZoneType.Unspecified && door.Zone.HasFlag(zoneType)))
            {
                door.IsOpen = false;
                door.ChangeLock(lockType);
                Timing.CallDelayed(duration, door.Unlock);
            }
        }

        /// <summary>
        /// Locks all <see cref="Door">doors</see> given the specified <see cref="ZoneType"/>.
        /// </summary>
        /// <param name="duration">The duration of the lockdown.</param>
        /// <param name="zoneTypes">The <see cref="ZoneType"/>s to affect.</param>
        /// <param name="lockType">The specified <see cref="DoorLockReason"/>.</param>
        public static void LockAll(float duration, IEnumerable<ZoneType> zoneTypes, DoorLockReason lockType = DoorLockReason.Regular079)
        {
            foreach (ZoneType zone in zoneTypes)
                LockAll(duration, zone, lockType);
        }

        /// <summary>
        /// Locks all <see cref="Door">doors</see> in the facility.
        /// </summary>
        /// <param name="duration">The duration of the lockdown.</param>
        /// <param name="lockType">The specified <see cref="DoorLockReason"/>.</param>
        public static void LockAll(float duration, DoorLockReason lockType = DoorLockReason.Regular079)
        {
            foreach (Door door in List)
            {
                door.IsOpen = false;
                door.ChangeLock(lockType);
                Timing.CallDelayed(duration, door.Unlock);
            }
        }

        /// <summary>
        /// Unlocks all <see cref="Door">doors</see> in the facility.
        /// </summary>
        public static void UnlockAll()
        {
            foreach (Door door in List)
                door.Unlock();
        }

        /// <summary>
        /// Unlocks all <see cref="Door">doors</see> in the facility.
        /// </summary>
        /// <param name="zoneType">The <see cref="ZoneType"/> to affect.</param>
        public static void UnlockAll(ZoneType zoneType) => UnlockAll(door => door.Zone.HasFlag(zoneType));

        /// <summary>
        /// Unlocks all <see cref="Door">doors</see> in the facility.
        /// </summary>
        /// <param name="zoneTypes">The <see cref="ZoneType"/>s to affect.</param>
        public static void UnlockAll(IEnumerable<ZoneType> zoneTypes) => UnlockAll(door => zoneTypes.Contains(door.Zone));

        /// <summary>
        /// Unlocks all <see cref="Door">doors</see> in the facility.
        /// </summary>
        /// <param name="predicate">The condition to satisfy.</param>
        public static void UnlockAll(Func<Door, bool> predicate)
        {
            foreach (Door door in Get(predicate))
                door.Unlock();
        }

        /// <summary>
        /// Makes the door play a beep sound.
        /// </summary>
        /// <param name="beep">The beep sound to play.</param>
        public void PlaySound(DoorBeepType beep)
        {
            switch (Base)
            {
                case Interactables.Interobjects.BasicDoor basic when beep is not DoorBeepType.InteractionAllowed:
                    basic.RpcPlayBeepSound();
                    break;
                case Interactables.Interobjects.CheckpointDoor chkPt when beep is not DoorBeepType.InteractionAllowed:
                    chkPt.RpcPlayDeniedBeep();
                    break;
            }
        }

        /// <summary>
        /// Change the door lock with the given lock type.
        /// </summary>
        /// <param name="lockType">The <see cref="DoorLockReason"/> to use.</param>
        public void ChangeLock(DoorLockReason lockType)
        {
            if (lockType is DoorLockReason.None)
                Base.NetworkActiveLocks = 0;
            else
                Base.NetworkActiveLocks = (ushort)DoorLockReason.ModifyFlags(!DoorLockReason.HasFlag(lockType), lockType);

            DoorEvents.TriggerAction(Base, IsLocked ? DoorAction.Locked : DoorAction.Unlocked, null);
        }

        /// <summary>
        /// Locks all active locks on the door, and then reverts back any changes after a specified length of time.
        /// </summary>
        /// <param name="time">The amount of time that must pass before unlocking the door.</param>
        /// <param name="lockType">The <see cref="DoorLockReason"/> of the lockdown.</param>
        public void Lock(float time, DoorLockReason lockType)
        {
            Lock(lockType);
            Unlock(time, lockType);
        }

        /// <summary>
        /// Locks all active locks on the door for infinite time.
        /// </summary>
        /// <param name="lockType">The <see cref="DoorLockReason"/> of the lockdown.</param>
        public void Lock(DoorLockReason lockType)
        {
            DoorLockReason locks = DoorLockReason;
            locks |= lockType;
            Base.NetworkActiveLocks = (ushort)locks;
            DoorEvents.TriggerAction(Base, IsLocked ? DoorAction.Locked : DoorAction.Unlocked, null);
        }

        /// <summary>
        /// Unlocks and clears all active locks on the door.
        /// </summary>
        public void Unlock() => ChangeLock(DoorLockReason.None);

        /// <summary>
        /// Unlocks and clears all active locks on the door after a specified length of time.
        /// </summary>
        /// <param name="time">The amount of time that must pass before unlocking the door.</param>
        /// <param name="flagsToUnlock">The <see cref="DoorLockReason"/> of the lockdown.</param>
        public void Unlock(float time, DoorLockReason flagsToUnlock) => DoorScheduledUnlocker.UnlockLater(Base, time, (DoorLockReason)flagsToUnlock);

        /// <summary>
        /// Checks if specified <see cref="Player"/> can interact with the door.
        /// </summary>
        /// <param name="player">Player to check.</param>
        /// <returns><see langword="true"/> if the specified player can interact with the door. Otherwise, <see langword="false"/>.</returns>
        public bool IsAllowToInteract(Player player = null) => Base.AllowInteracting(player?.ReferenceHub, 0);

        /// <summary>
        /// Returns the Door in a human-readable format.
        /// </summary>
        /// <returns>A string containing Door-related data.</returns>
        public override string ToString() => $"{Type} ({Zone}) [{Room}] *{DoorLockReason}* ={KeycardPermissions}=";

        /// <summary>
        /// Creates the door object associated with a specific <see cref="DoorVariant"/>.
        /// </summary>
        /// <param name="doorVariant">The base-game <see cref="DoorVariant"/>.</param>
        /// <param name="rooms">Target door <see cref="Rooms"/>.</param>
        /// <returns>A <see cref="Door"/> wrapper object.</returns>
        internal static Door Create(DoorVariant doorVariant, List<Room> rooms)
        {
            if (doorVariant == null)
                return null;

            return doorVariant switch
            {
                Interactables.Interobjects.CheckpointDoor chkpt => new Checkpoint(chkpt, rooms),
                BaseBreakableDoor brkbl => new Breakable(brkbl, rooms),
                Interactables.Interobjects.ElevatorDoor elvtr => new Elevator(elvtr, rooms),
                PryableDoor prbl => new Gate(prbl, rooms),
                Interactables.Interobjects.BasicNonInteractableDoor nonInteractableDoor => new BasicNonInteractableDoor(nonInteractableDoor, rooms),
                Interactables.Interobjects.BasicDoor basicDoor => new BasicDoor(basicDoor, rooms),
                _ => new Door(doorVariant, rooms),
            };
        }

        private DoorType GetDoorType()
        {
            if (Nametag is null)
            {
                string doorName = GameObject.name.GetBefore('(').TrimEnd();

                return doorName switch
                {
                    "SZ Exterior Single door" => DoorType.SurfaceExteriorSingleDoor,
                    "SZ Exterior Double Door" => DoorType.SurfaceExteriorDoubleDoor,
                    "SZ Interior Single door" => DoorType.SurfaceInteriorSingleDoor,
                    "GarageDoor_White Variant" => DoorType.GarageDoorWhite,
                    "GarageDoor_White_Tall" => DoorType.GarageDoorWhiteTall,
                    "GarageDoor_Yellow" => DoorType.GarageDoorYellow,
                    "LCZ PortallessBreakableDoor" => Room?.Type switch
                    {
                        RoomType.Hcz106 => DoorType.Scp106Checkpoint,
                        RoomType.HczTestRoom => DoorType.TestRoom,
                        RoomType.LczPlants => DoorType.PlantsCloset,
                        RoomType.LczAirlock => DoorType.Airlock,
                        RoomType.EzGateB => GameObject.name.Count() is 27 ? DoorType.EzGateBSecurity : DoorType.EzGateBHallway,
                        RoomType.HczEzCheckpointA or RoomType.HczEzCheckpointB or RoomType.LczCheckpointA or RoomType.LczCheckpointB or RoomType.LczCheckpointC => DoorType.Checkpoint,
                        _ => DoorType.UnknownDoor,
                    },
                    "LCZ BreakableDoor" => DoorType.LightContainmentDoor,
                    "HCZ BreakableDoor" => DoorType.HeavyContainmentDoor,
                    "HCZ BulkDoor" => DoorType.HeavyBulkDoor,
                    "EZ BreakableDoor" => DoorType.EntranceDoor,
                    "Prison BreakableDoor" => DoorType.PrisonDoor,
                    "914 Door" => DoorType.Scp914Door,
                    "EZ PortallessBreakableDoor" => DoorType.ServerRoomCloset,
                    "Keycard BreakableDoor" => DoorType.Lcz914Up,
                    "EZ Keycard BreakableDoor" => Room?.Type switch
                    {
                        RoomType.Lcz914 => DoorType.Lcz914Down,
                        RoomType.HczEzCheckpointA => DoorType.CheckpointArmoryA,
                        RoomType.HczEzCheckpointB => DoorType.CheckpointArmoryB,
                        RoomType.EzGateA => DoorType.GateAArmory,
                        RoomType.HczLoadingBay => DoorType.HczLoadingBay,
                        _ => DoorType.UnknownDoor,
                    },
                    "Unsecured Pryable GateDoor" => Room?.Type switch
                    {
                        RoomType.EzCheckpointHallwayA => DoorType.CheckpointGateA,
                        RoomType.EzCheckpointHallwayB => DoorType.CheckpointGateB,
                        RoomType.Hcz049 => Position.y < -10 ? DoorType.Scp049Gate : DoorType.Scp173NewGate,
                        _ => DoorType.UnknownGate,
                    },
                    "Cargo Elevator Door" => DoorType.ElevatorServerRoom,
                    "Nuke Elevator Door" => DoorType.ElevatorNuke,
                    not null when Base is Interactables.Interobjects.ElevatorDoor elevatorGroup => elevatorGroup?.Group switch
                    {
                        ElevatorGroup.Scp914 => DoorType.ElevatorScp914,
                        ElevatorGroup.Scp049 => DoorType.ElevatorScp049,
                        ElevatorGroup.GateB => DoorType.ElevatorGateB,
                        ElevatorGroup.GateA01 or ElevatorGroup.GateA02 => DoorType.ElevatorGateA,
                        ElevatorGroup.LczA01 or ElevatorGroup.LczA02 => DoorType.ElevatorLczA,
                        ElevatorGroup.LczB01 or ElevatorGroup.LczB02 => DoorType.ElevatorLczB,
                        ElevatorGroup.LczC01 or ElevatorGroup.LczC02 => DoorType.ElevatorLczC,
                        ElevatorGroup.SzMiniwaveSpawn01 or ElevatorGroup.SzMiniwaveSpawn02 or ElevatorGroup.SzMiniwaveSpawn03 or
                        ElevatorGroup.SzMiniwaveSpawn04 or ElevatorGroup.SzMiniwaveSpawn05 => DoorType.ElevatorSurfaceMiniwaveSpawn,
                        _ => DoorType.UnknownElevator,
                    },
                    "Spawnable Unsecured Pryable GateDoor" => DoorType.SpawnableUnsecuredGate,
                    _ => DoorType.UnknownDoor,
                };
            }

            return Name.RemoveBracketsOnEndOfName() switch
            {
                // Doors contains the DoorNameTagExtension component
                "CHECKPOINT_LCZ_A" => DoorType.CheckpointLczA,
                "CHECKPOINT_LCZ_B" => DoorType.CheckpointLczB,
                "CHECKPOINT_LCZ_C" => DoorType.CheckpointLczC,

                // TODO: Remove when it's fix https://git.scpslgame.com/northwood-qa/scpsl-bug-reporting/-/issues/782
                "CHECKPOINT_EZ_HCZ_A" => Room?.Type switch
                {
                    RoomType.HczEzCheckpointA => DoorType.CheckpointEzHczA,
                    _ => DoorType.CheckpointEzHczB,
                },
                "CHECKPOINT_EZ_HCZ_B" => Room?.Type switch
                {
                    RoomType.HczEzCheckpointA => DoorType.CheckpointEzHczA,
                    _ => DoorType.CheckpointEzHczB,
                },
                "106_PRIMARY" => DoorType.Scp106Primary,
                "106_SECONDARY" => DoorType.Scp106Secondary,
                "ESCAPE_PRIMARY" => DoorType.EscapePrimary,
                "ESCAPE_SECONDARY" => DoorType.EscapeSecondary,
                "INTERCOM" => DoorType.Intercom,
                "LCZ_ARMORY" => DoorType.LczArmory,
                "SURFACE_NUKE" => DoorType.NukeSurface,
                "HCZ_ARMORY" => DoorType.HczArmory,
                "096" => DoorType.Scp096,
                "049_ARMORY" => DoorType.Scp049Armory,
                "079_ARMORY" => DoorType.Scp079Armory,
                "GATE_A" => DoorType.GateA,
                "079_FIRST" => DoorType.Scp079First,
                "GATE_B" => DoorType.GateB,
                "079_SECOND" => DoorType.Scp079Second,
                "173_CONNECTOR" => DoorType.Scp173Connector,
                "LCZ_WC" => DoorType.LczWc,
                "HID_CHAMBER" => DoorType.HIDChamber,
                "HID_LAB" => DoorType.HIDLab,
                "HCZ_127_LAB" => DoorType.Hcz127Lab,
                "173_ARMORY" => DoorType.Scp173Armory,
                "173_GATE" => DoorType.Scp173Gate,
                "GR18" => DoorType.GR18Gate,
                "SURFACE_GATE" => DoorType.SurfaceGate,
                "330" => DoorType.Scp330,
                "330_CHAMBER" => DoorType.Scp330Chamber,
                "GR18_INNER" => DoorType.GR18Inner,
                "939_CRYO" => DoorType.Scp939Cryo,
                "ESCAPE_FINAL" => DoorType.EscapeFinal,
                "LCZ_CAFE" => DoorType.LczCafe,
                "173_BOTTOM" => DoorType.Scp173Bottom,
                "SZ_CASSIE_EXT" => DoorType.SurfaceCassieExterior,
                "SZ_CASSIE_ROLLER" => DoorType.SurfaceCassieRoller,
                "SZ_CASSIE_CHAMBER" => DoorType.SurfaceCassieChamber,
                "SZ_GATE_A" => DoorType.SurfaceGateA,
                "SZ_GATE_B" => DoorType.SurfaceGateB,
                "SZ_GARAGE" => DoorType.SurfaceGarage,
                "EZ_GATE_B_CHECKPOINT" => DoorType.EzGateBCheckpoint,
                _ => DoorType.UnknownDoor,
            };
        }
    }
}