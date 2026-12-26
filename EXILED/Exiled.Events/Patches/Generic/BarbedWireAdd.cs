// -----------------------------------------------------------------------
// <copyright file="BarbedWireAdd.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Generic
{
    using Exiled.API.Features.Hazards;

    using HarmonyLib;

    using Hazards;
#pragma warning disable SA1313
#pragma warning disable CS0618
    /// <summary>
    /// Patches <see cref="BarbedWireHazard.Start"/> to control coffee list.
    /// </summary>
    [HarmonyPatch(typeof(BarbedWireHazard), nameof(BarbedWireHazard.Start))]
    internal class BarbedWireAdd
    {
        private static void Postfix(BarbedWireHazard __instance) => new BarbedWire(__instance);
    }
}