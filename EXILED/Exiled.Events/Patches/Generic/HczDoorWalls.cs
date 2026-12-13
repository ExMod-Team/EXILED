// -----------------------------------------------------------------------
// <copyright file="HczDoorWalls.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Generic
{
#pragma warning disable SA1313
    using Exiled.API.Features;

    using HarmonyLib;

    using MapGeneration.RoomConnectors;

    /// <summary>
    /// Patches <see cref="WallableSmallNodeRoomConnector.ServerDetectWalls"/>.
    /// Keeps the walls chosen with <see cref="PrefabHelper.SpawnHczDoor"/>: the game would replace them with the ones it detects when the door starts.
    /// </summary>
    [HarmonyPatch(typeof(WallableSmallNodeRoomConnector), nameof(WallableSmallNodeRoomConnector.ServerDetectWalls))]
    internal static class HczDoorWalls
    {
        private static bool Prefix(WallableSmallNodeRoomConnector __instance) => !PrefabHelper.ExplicitWallConnectors.Remove(__instance);
    }
}