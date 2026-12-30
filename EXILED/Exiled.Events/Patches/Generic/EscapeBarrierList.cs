// -----------------------------------------------------------------------
// <copyright file="EscapeBarrierList.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Generic
{
    using Exiled.API.Features;

    using HarmonyLib;

    using BaseEscapeBarrier = global::EscapeBarrier;

    /// <summary>
    /// Keeps <see cref="EscapeBarrier.List"/> in sync with the escape barriers on the map.
    /// </summary>
    [HarmonyPatch(typeof(BaseEscapeBarrier), nameof(BaseEscapeBarrier.Awake))]
    internal static class EscapeBarrierList
    {
        private static void Postfix([HarmonyArgument("__instance")] BaseEscapeBarrier barrier) => EscapeBarrier.Get(barrier);
    }
}