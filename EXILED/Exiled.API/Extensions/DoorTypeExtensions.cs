// -----------------------------------------------------------------------
// <copyright file="DoorTypeExtensions.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.API.Extensions
{
    using Exiled.API.Enums;

    using Interactables.Interobjects;

    /// <summary>
    /// A set of extensions for <see cref="DoorType"/>.
    /// </summary>
    public static class DoorTypeExtensions
    {
        /// <summary>
        /// Checks if a <see cref="DoorType"></see> is a gate.
        /// </summary>
        /// <param name="door">The door to be checked.</param>
        /// <returns>Returns whether the <see cref="DoorType"/> is a gate.</returns>
        public static bool IsGate(this DoorType door) => door is DoorType.GateA or DoorType.GateB or
            DoorType.Scp049Gate or DoorType.GR18Gate or DoorType.SurfaceGate or DoorType.Scp173Gate or DoorType.Scp173NewGate or DoorType.CheckpointGateA or DoorType.CheckpointGateB or DoorType.SpawnableUnsecuredGate or DoorType.UnknownGate;

        /// <summary>
        /// Checks if a <see cref="DoorType"></see> is a checkpoint.
        /// </summary>
        /// <param name="door">The door to be checked.</param>
        /// <returns>Returns whether the <see cref="DoorType"/> is a checkpoint.</returns>
        public static bool IsCheckpoint(this DoorType door) => door is DoorType.CheckpointLczA or DoorType.CheckpointLczB or DoorType.CheckpointLczC or DoorType.CheckpointEzHczA or DoorType.CheckpointEzHczB;

        /// <summary>
        /// Checks if a <see cref="DoorType"></see> is an elevator.
        /// </summary>
        /// <param name="door">The door to be checked.</param>
        /// <returns>Returns whether the <see cref="DoorType"/> is an elevator.</returns>
        public static bool IsElevator(this DoorType door) => door.GetElevatorType() is not ElevatorType.Unknown;

        /// <summary>
        /// Checks if a <see cref="DoorType">door type</see> is an HID door.
        /// </summary>
        /// <param name="door">The door to be checked.</param>
        /// <returns>Returns whether the <see cref="DoorType"/> is an HID door.</returns>
        public static bool IsHID(this DoorType door) => door is DoorType.HIDChamber or DoorType.HIDLab;

        /// <summary>
        /// Checks if a <see cref="DoorType">door type</see> is an SCP-related door.
        /// </summary>
        /// <param name="door">The door to be checked.</param>
        /// <returns>Returns whether the <see cref="DoorType"/> is an SCP-related door.</returns>
        public static bool IsScp(this DoorType door) => door is DoorType.Scp914Door or DoorType.Scp049Gate or DoorType.Scp049Armory or DoorType.Scp079First or DoorType.Scp079Second
            or DoorType.Scp096 or DoorType.Scp079Armory or DoorType.Scp106Primary or DoorType.Scp106Secondary or DoorType.Scp173Gate or DoorType.Scp173Connector or DoorType.Scp173Armory
            or DoorType.Scp173Bottom or DoorType.Scp939Cryo or DoorType.Scp330 or DoorType.Scp330Chamber or DoorType.Scp173NewGate;

        /// <summary>
        /// Checks if a <see cref="DoorType"/> is of an unknown type.
        /// </summary>
        /// <param name="door">The door to be checked.</param>
        /// <returns>Returns <c>true</c> if the <see cref="DoorType"/> is unknown; otherwise, <c>false</c>.</returns>
        public static bool IsUnknown(this DoorType door) => door is DoorType.UnknownGate or DoorType.UnknownDoor or DoorType.UnknownElevator;

        /// <summary>
        /// Give the <see cref="ElevatorType"/> of the <see cref="DoorType"/>.
        /// </summary>
        /// <param name="doorType">The <see cref="DoorType"/> to be checked.</param>
        /// <returns>Returns the <see cref="ElevatorType"/>.</returns>
        public static ElevatorType GetElevatorType(this DoorType doorType) => doorType switch
        {
            DoorType.ElevatorScp049 => ElevatorType.Scp049,
            DoorType.ElevatorScp914 => ElevatorType.Scp914,
            DoorType.ElevatorGateA => ElevatorType.GateA,
            DoorType.ElevatorGateB => ElevatorType.GateB,
            DoorType.ElevatorServerRoom => ElevatorType.ServerRoom,
            DoorType.ElevatorScp953 => ElevatorType.Scp953,
            DoorType.ElevatorLczA => ElevatorType.LczA,
            DoorType.ElevatorLczB => ElevatorType.LczB,
            DoorType.ElevatorLczC => ElevatorType.LczC,
            DoorType.ElevatorNuke => ElevatorType.Nuke,
            DoorType.ElevatorSurfaceMiniwaveSpawn => ElevatorType.SzMiniwaveSpawn,
            _ => ElevatorType.Unknown,
        };

        /// <summary>
        /// Give the <see cref="DoorType"></see> of the <see cref="ElevatorType"/>.
        /// </summary>
        /// <param name="elevatorType">The <see cref="ElevatorType"/> to be checked.</param>
        /// <returns>Returns the <see cref="DoorType"/>.</returns>
        public static DoorType GetDoorType(this ElevatorType elevatorType) => elevatorType switch
        {
            ElevatorType.Scp049 => DoorType.ElevatorScp049,
            ElevatorType.Scp914 => DoorType.ElevatorScp914,
            ElevatorType.GateA => DoorType.ElevatorGateA,
            ElevatorType.GateB => DoorType.ElevatorGateB,
            ElevatorType.ServerRoom => DoorType.ElevatorServerRoom,
            ElevatorType.Scp953 => DoorType.ElevatorScp953,
            ElevatorType.LczA => DoorType.ElevatorLczA,
            ElevatorType.LczB => DoorType.ElevatorLczB,
            ElevatorType.LczC => DoorType.ElevatorLczC,
            ElevatorType.Nuke => DoorType.ElevatorNuke,
            ElevatorType.SzMiniwaveSpawn => DoorType.ElevatorSurfaceMiniwaveSpawn,
            _ => DoorType.UnknownElevator,
        };

        /// <summary>
        /// Give the <see cref="ElevatorType"></see> of the <see cref="ElevatorGroup"/>.
        /// </summary>
        /// <param name="elevatorGroup">The <see cref="ElevatorGroup"/> to be checked.</param>
        /// <returns>Returns the <see cref="ElevatorType"/>.</returns>
        public static ElevatorType GetElevatorType(this ElevatorGroup elevatorGroup) => elevatorGroup switch
        {
            ElevatorGroup.Scp049 => ElevatorType.Scp049,
            ElevatorGroup.Scp914 => ElevatorType.Scp914,
            ElevatorGroup.GateA01 or ElevatorGroup.GateA02 => ElevatorType.GateA,
            ElevatorGroup.GateB => ElevatorType.GateB,
            ElevatorGroup.ServerRoom => ElevatorType.ServerRoom,
            ElevatorGroup.Scp953 => ElevatorType.Scp953,
            ElevatorGroup.LczA01 or ElevatorGroup.LczA02 => ElevatorType.LczA,
            ElevatorGroup.LczB01 or ElevatorGroup.LczB02 => ElevatorType.LczB,
            ElevatorGroup.LczC01 or ElevatorGroup.LczC02 => ElevatorType.LczC,
            ElevatorGroup.Nuke01 or ElevatorGroup.Nuke02 => ElevatorType.Nuke,
            ElevatorGroup.SzMiniwaveSpawn01 or ElevatorGroup.SzMiniwaveSpawn02 or ElevatorGroup.SzMiniwaveSpawn03
            or ElevatorGroup.SzMiniwaveSpawn04 or ElevatorGroup.SzMiniwaveSpawn05 => ElevatorType.SzMiniwaveSpawn,
            _ => ElevatorType.Unknown,
        };
    }
}