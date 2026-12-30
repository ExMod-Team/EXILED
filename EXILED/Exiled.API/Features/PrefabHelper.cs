// -----------------------------------------------------------------------
// <copyright file="PrefabHelper.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.API.Features
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics.CodeAnalysis;
    using System.Linq;
    using System.Reflection;

    using Exiled.API.Enums;
    using Exiled.API.Features.Attributes;

    using MapGeneration.RoomConnectors;

    using Mirror;

    using UnityEngine;

    /// <summary>
    /// Helper for Prefabs.
    /// </summary>
    public static class PrefabHelper
    {
        /// <summary>
        /// A <see cref="Dictionary{TKey,TValue}"/> containing all <see cref="PrefabType"/> and their corresponding <see cref="GameObject"/>.
        /// </summary>
        internal static readonly Dictionary<PrefabType, (GameObject, Component)> Prefabs = new(Enum.GetValues(typeof(PrefabType)).Length);

        /// <summary>
        /// HCZ door connectors spawned by <see cref="SpawnHczDoor"/> that have not started yet.
        /// The <c>ServerDetectWalls</c> patch keeps their walls instead of detecting new ones.
        /// </summary>
        internal static readonly HashSet<WallableSmallNodeRoomConnector> ExplicitWallConnectors = new();

        /// <summary>
        /// Gets a <see cref="IReadOnlyDictionary{TKey,TValue}"/> of <see cref="PrefabType"/> and their corresponding <see cref="GameObject"/>.
        /// </summary>
        public static IReadOnlyDictionary<PrefabType, (GameObject GameObject, Component Component)> PrefabToGameObjectAndComponent => Prefabs;

        /// <summary>
        /// Gets a <see cref="IReadOnlyDictionary{TKey,TValue}"/> of <see cref="PrefabType"/> and their corresponding <see cref="GameObject"/>.
        /// </summary>
        public static IReadOnlyDictionary<PrefabType, GameObject> PrefabToGameObject => Prefabs.ToDictionary(x => x.Key, x => x.Value.Item1);

        /// <summary>
        /// Gets the <see cref="PrefabAttribute"/> from a <see cref="PrefabType"/>.
        /// </summary>
        /// <param name="prefabType">The <see cref="PrefabType"/>.</param>
        /// <returns>The corresponding <see cref="PrefabAttribute"/>.</returns>
        public static PrefabAttribute GetPrefabAttribute(this PrefabType prefabType) => typeof(PrefabType).GetField(prefabType.ToString()).GetCustomAttribute<PrefabAttribute>();

        /// <summary>
        /// Gets the <see cref="GameObject"/> of the specified <see cref="PrefabType"/>.
        /// </summary>
        /// <param name="prefabType">The <see cref="PrefabType"/>.</param>
        /// <returns>Returns the <see cref="GameObject"/>.</returns>
        public static GameObject? GetPrefab(PrefabType prefabType)
        {
            if (Prefabs.TryGetValue(prefabType, out (GameObject, Component) prefab))
                return prefab.Item1;

            return null;
        }

        /// <summary>
        /// Tries to get the <see cref="GameObject"/> of the specified <see cref="PrefabType"/>.
        /// </summary>
        /// <param name="prefabType">The <see cref="PrefabType"/>.</param>
        /// <param name="gameObject">The <see cref="GameObject"/> of the .</param>
        /// <returns>Returns true if the <see cref="GameObject"/> was found.</returns>
        public static bool TryGetPrefab(PrefabType prefabType, [NotNullWhen(true)] out GameObject? gameObject)
        {
            gameObject = GetPrefab(prefabType);
            return gameObject is not null;
        }

        /// <summary>
        /// Gets a <see cref="Component"/> from the <see cref="GameObject"/> of the specified <see cref="PrefabType"/>.
        /// </summary>
        /// <param name="prefabType">The <see cref="PrefabType"/>.</param>
        /// <typeparam name="T">The <see cref="Component"/> type.</typeparam>
        /// <returns>Returns the <see cref="Component"/>.</returns>
        public static T? GetPrefab<T>(PrefabType prefabType)
            where T : Component
        {
            if (Prefabs.TryGetValue(prefabType, out (GameObject, Component) prefab))
                return (T?)prefab.Item2;

            return null;
        }

        /// <summary>
        /// Spawns the <see cref="GameObject"/> of the specified <see cref="PrefabType"/>.
        /// </summary>
        /// <param name="prefabType">The <see cref="PrefabType"/>.</param>
        /// <param name="position">The <see cref="Vector3"/> position where the <see cref="GameObject"/> will spawn.</param>
        /// <param name="rotation">The <see cref="Quaternion"/> rotation of the <see cref="GameObject"/>.</param>
        /// <param name="spawn">Whether the <see cref="PrefabType"/> should be initially spawned.</param>
        /// <returns>Returns the <see cref="GameObject"/> instantied.</returns>
        public static GameObject? Spawn(PrefabType prefabType, Vector3 position = default, Quaternion? rotation = null, bool spawn = true)
        {
            if (!TryGetPrefab(prefabType, out GameObject? gameObject))
                return null;

            rotation ??= Quaternion.identity;

            GameObject newGameObject = UnityEngine.Object.Instantiate(gameObject, position, rotation.Value);

            if (spawn)
                NetworkServer.Spawn(newGameObject);

            return newGameObject;
        }

        /// <summary>
        /// Spawns the <see cref="GameObject"/> of the specified <see cref="PrefabType"/>.
        /// </summary>
        /// <param name="prefabType">The <see cref="PrefabType"/>.</param>
        /// <param name="position">The <see cref="Vector3"/> position where the <see cref="GameObject"/> will spawn.</param>
        /// <param name="rotation">The <see cref="Quaternion"/> rotation of the <see cref="GameObject"/>.</param>
        /// <param name="spawn">Whether the <see cref="PrefabType"/> should be initially spawned.</param>
        /// <typeparam name="T">The <see cref="Component"/> type.</typeparam>
        /// <returns>Returns the <see cref="Component"/> of the <see cref="GameObject"/>.</returns>
        public static T? Spawn<T>(PrefabType prefabType, Vector3 position = default, Quaternion? rotation = null, bool spawn = true)
            where T : Component
            => Spawn(prefabType, position, rotation, spawn)?.GetComponent<T>();

        /// <summary>
        /// Spawns an HCZ door (<see cref="PrefabType.HCZBreakableDoor"/>) with the chosen walls.
        /// </summary>
        /// <param name="position">The <see cref="Vector3"/> position where the door will spawn.</param>
        /// <param name="rotation">The <see cref="Quaternion"/> rotation of the door.</param>
        /// <param name="frontWall">Whether the wall on the door's forward side is shown.</param>
        /// <param name="backWall">Whether the wall on the door's back side is shown.</param>
        /// <param name="spawn">Whether the door should be initially spawned.</param>
        /// <returns>Returns the <see cref="GameObject"/> instantied, or <see langword="null"/> if the prefab is not loaded.</returns>
        /// <remarks>Spawned with <see cref="Spawn(PrefabType, Vector3, Quaternion?, bool)"/> instead, the door gets walls where the game finds no room behind it.</remarks>
        public static GameObject SpawnHczDoor(Vector3 position = default, Quaternion? rotation = null, bool frontWall = false, bool backWall = false, bool spawn = true)
        {
            if (!TryGetPrefab(PrefabType.HCZBreakableDoor, out GameObject? prefab))
                throw new InvalidOperationException("Prefab HCZBreakableDoor not found!");

            GameObject door = UnityEngine.Object.Instantiate(prefab, position, rotation ?? Quaternion.identity);
            WallableSmallNodeRoomConnector connector = door.GetComponent<WallableSmallNodeRoomConnector>();

            ExplicitWallConnectors.Add(connector);
            SetHczDoorWalls(connector, frontWall, backWall);

            if (spawn)
                NetworkServer.Spawn(door);

            return door;
        }

        /// <summary>
        /// Shows or hides the walls of an HCZ door.
        /// </summary>
        /// <param name="connector">The door's <see cref="WallableSmallNodeRoomConnector"/>.</param>
        /// <param name="frontWall">Whether the wall on the door's forward side is shown.</param>
        /// <param name="backWall">Whether the wall on the door's back side is shown.</param>
        public static void SetHczDoorWalls(WallableSmallNodeRoomConnector connector, bool frontWall, bool backWall)
        {
            byte oldMask = connector._syncBitmask;
            byte newMask = (byte)((frontWall ? 1 : 0) | (backWall ? 2 : 0));

            connector.Network_syncBitmask = newMask;

            // The sync hook only runs on a host, so update the server's own walls as well.
            connector.UpdateMask(oldMask, newMask);
        }
    }
}