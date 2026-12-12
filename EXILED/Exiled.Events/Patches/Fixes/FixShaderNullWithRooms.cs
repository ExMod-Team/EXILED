// -----------------------------------------------------------------------
// <copyright file="FixShaderNullWithRooms.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Fixes
{
    using HarmonyLib;

    using UnityEngine.Rendering.HighDefinition;

    /// <summary>
    /// Fixes an error with spawning rooms cuz some texture/shader doesn't exist lmao.
    /// </summary>
    [HarmonyPatch(typeof(HDAdditionalLightData), "UpdateAreaLightEmissiveMesh")]
    public class FixShaderNullWithRooms
    {
        private static bool Prefix() => false;
    }
}