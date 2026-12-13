// -----------------------------------------------------------------------
// <copyright file="WorkstationList.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Generic
{
#pragma warning disable SA1313

    using Exiled.API.Features;

    using HarmonyLib;

    using InventorySystem.Items.Firearms.Attachments;

    /// <summary>
    /// Patch for controlling <see cref="Workstation"/> list.
    /// </summary>
    [HarmonyPatch]
    internal class WorkstationList
    {
        [HarmonyPatch(typeof(WorkstationController), nameof(WorkstationController.Start))]
        [HarmonyPostfix]
        private static void Adding(WorkstationController __instance) => Workstation.Get(__instance);

        [HarmonyPatch(typeof(WorkstationController), nameof(WorkstationController.OnDestroy))]
        [HarmonyPostfix]
        private static void Removing(WorkstationController __instance) => Workstation.WorkstationControllerToWorkstation.Remove(__instance);
    }
}