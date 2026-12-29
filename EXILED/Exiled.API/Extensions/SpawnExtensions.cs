// -----------------------------------------------------------------------
// <copyright file="SpawnExtensions.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.API.Extensions
{
    using System;

    using Enums;

    using Features.Doors;

    using Interactables.Interobjects.DoorUtils;

    using UnityEngine;

    /// <summary>
    /// A set of extensions for <see cref="SpawnLocationType"/>.
    /// </summary>
    public static class SpawnExtensions
    {
        /// <summary>
        /// The names of spawn locations who's positions are on the opposite side of their door, and must be corrected.
        /// </summary>
        public static readonly SpawnLocationType[] ReversedLocations =
        {
            SpawnLocationType.InsideHczArmory,
            SpawnLocationType.Inside079First,
            SpawnLocationType.InsideHidLab,
            SpawnLocationType.Inside173Gate,
            SpawnLocationType.Inside173Armory,
            SpawnLocationType.InsideGateA,
            SpawnLocationType.InsideGateB,
            SpawnLocationType.InsideLczWc,
            SpawnLocationType.InsideGr18,
            SpawnLocationType.Inside914,
            SpawnLocationType.Inside049Armory,
            SpawnLocationType.InsideLczCafe,
            SpawnLocationType.Inside939Cryo,
        };

        /// <summary>
        /// Tries to get the <see cref="Transform"/> of the door used for a specific <see cref="SpawnLocationType"/>.
        /// </summary>
        /// <param name="location">The <see cref="SpawnLocationType"/> to check.</param>
        /// <returns>The <see cref="Transform"/> used for that spawn location. Can be <see langword="null"/>.</returns>
        public static Transform GetDoor(this SpawnLocationType location)
        {
            // These doors have no nametag of their own, or share it with another door, so they can only be found by their type.
            DoorType doorType = location switch
            {
                SpawnLocationType.InsideGateA => DoorType.GateA,
                SpawnLocationType.InsideGateB => DoorType.GateB,
                SpawnLocationType.Inside914 => DoorType.Lcz914Down,
                SpawnLocationType.InsideSurfaceCassie => DoorType.SurfaceExteriorDoubleDoor,
                _ => DoorType.UnknownDoor,
            };

            if (doorType is not DoorType.UnknownDoor)
                return Door.Get(doorType)?.Transform ?? throw new Exception($"No door for {doorType} found!");

            string doorName = location.GetDoorName();

            return DoorNametagExtension.NamedDoors.TryGetValue(doorName, out DoorNametagExtension nametag) ? nametag.transform : throw new InvalidOperationException($"Failed to find door named '{doorName}'! It is missing from NamedDoors!");
        }

        /// <summary>
        /// Tries to get the <see cref="Vector3"/> used for a specific <see cref="SpawnLocationType"/>.
        /// </summary>
        /// <param name="location">The <see cref="SpawnLocationType"/> to check.</param>
        /// <returns>The <see cref="Vector3"/> used for that spawn location. Can be <see langword="null"/>.</returns>
        public static Vector3 GetPosition(this SpawnLocationType location)
        {
            Transform transform = location.GetDoor();

            // Returns a value that is offset from the door's location.
            // The vector3.up * 1.5 is added to ensure they do not spawn inside the floor and get stuck.
            // The transform.forward is added to make them actually spawn INSIDE the room instead of inside the door.
            // ReversedLocations is a list of doors which are facing the wrong way, putting transform.forward outside the room, instead of inside, which means we need to take the negative of that offset to be where we want.
            return transform.position + (Vector3.up * 1.5f) + (transform.forward * (ReversedLocations.Contains(location) ? -1.5f : 3f));
        }

        /// <summary>
        /// The nametags of the doors attached to each spawn location.
        /// </summary>
        /// <param name="spawnLocation">The <see cref="SpawnLocationType"/>.</param>
        /// <returns>Returns the door nametag, or <see langword="null"/> if the door cannot be identified by a nametag. Use <see cref="GetDoor"/> to get the door of any spawn location.</returns>
        public static string GetDoorName(this SpawnLocationType spawnLocation) => spawnLocation switch
        {
            SpawnLocationType.Inside330 => "330",
            SpawnLocationType.Inside096 => "096",
            SpawnLocationType.InsideHidChamber => "HID_CHAMBER",
            SpawnLocationType.InsideGr18 => "GR18",
            SpawnLocationType.InsideLczWc => "LCZ_WC",
            SpawnLocationType.InsideLczCafe => "LCZ_CAFE",
            SpawnLocationType.Inside173Gate => "173_GATE",
            SpawnLocationType.InsideIntercom => "INTERCOM",
            SpawnLocationType.InsideHidLab => "HID_LAB",
            SpawnLocationType.Inside079First => "079_FIRST",
            SpawnLocationType.Inside330Chamber => "330_CHAMBER",
            SpawnLocationType.Inside049Armory => "049_ARMORY",
            SpawnLocationType.Inside173Armory => "173_ARMORY",
            SpawnLocationType.Inside173Bottom => "173_BOTTOM",
            SpawnLocationType.InsideLczArmory => "LCZ_ARMORY",
            SpawnLocationType.InsideHczArmory => "HCZ_ARMORY",
            SpawnLocationType.Inside079Secondary => "079_SECOND",
            SpawnLocationType.Inside173Connector => "173_CONNECTOR",
            SpawnLocationType.InsideGr18Glass => "GR18_INNER",
            SpawnLocationType.Inside106Primary => "106_PRIMARY",
            SpawnLocationType.Inside106Secondary => "106_SECONDARY",
            SpawnLocationType.Inside939Cryo => "939_CRYO",
            SpawnLocationType.Inside079Armory => "079_ARMORY",
            SpawnLocationType.Inside127Lab => "HCZ_127_LAB",
            _ => throw new ArgumentOutOfRangeException(nameof(spawnLocation), spawnLocation, null),
        };
    }
}