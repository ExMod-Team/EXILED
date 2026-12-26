// -----------------------------------------------------------------------
// <copyright file="ElevatorType.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.API.Enums
{
    /// <summary>
    /// The unique type of elevator.
    /// </summary>
    /// <seealso cref="Features.Lift.Type"/>
    /// <seealso cref="Features.Lift.Get(ElevatorType)"/>
    public enum ElevatorType : byte
    {
        /// <summary>
        /// Unknown elevator Type.
        /// </summary>
        Unknown,

        /// <summary>
        /// Entrance Gate A elevator.
        /// </summary>
        GateA,

        /// <summary>
        /// Entrance Gate B elevator.
        /// </summary>
        GateB,

        /// <summary>
        /// Heavy Containment Zone Nuke elevator.
        /// </summary>
        Nuke,

        /// <summary>
        /// Heavy Containment Zone SCP-049 elevator.
        /// </summary>
        Scp049,

        /// <summary>
        /// Heavy Containment Zone SCP-953 elevator.
        /// </summary>
        Scp953,

        /// <summary>
        /// Light Containment Zone SCP-914 elevator.
        /// </summary>
        Scp914,

        /// <summary>
        /// Light Containment Zone checkpoint A elevator.
        /// </summary>
        LczA,

        /// <summary>
        /// Light Containment Zone checkpoint B elevator.
        /// </summary>
        LczB,

        /// <summary>
        /// Light Containment Zone checkpoint B elevator.
        /// </summary>
        LczC,

        /// <summary>
        /// Heavy Containment Zone ServerRoom elevator.
        /// </summary>
        ServerRoom,

        /// <summary>
        /// Surface Zone Miniwave Spawn Elevator.
        /// </summary>
        SzMiniwaveSpawn,
    }
}