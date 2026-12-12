// -----------------------------------------------------------------------
// <copyright file="AirlockList.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Generic
{
#pragma warning disable SA1313

    using HarmonyLib;

    using Interactables.Interobjects;

    /// <summary>
    /// Patch for controlling <see cref="API.Features.Doors.AirlockController"/> list.
    /// </summary>
    [HarmonyPatch]
    internal class AirlockList
    {
        [HarmonyPatch(typeof(AirlockController), nameof(AirlockController.Start))]
        [HarmonyPostfix]
        private static void Adding(AirlockController __instance) => API.Features.Doors.AirlockController.Get(__instance);

        [HarmonyPatch(typeof(AirlockController), nameof(AirlockController.OnDestroy))]
        [HarmonyPostfix]
        private static void Removing(AirlockController __instance) => API.Features.Doors.AirlockController.BaseToExiledControllers.Remove(__instance);
    }
}