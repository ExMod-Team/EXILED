// -----------------------------------------------------------------------
// <copyright file="ChaosCarLastFrame.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

#pragma warning disable SA1313 // Parameter names should begin with lower-case letter

namespace Exiled.Events.Patches.Generic
{
    using Exiled.API.Features;

    using HarmonyLib;

    using PlayerRoles.ChaosCar;

    using ChaosCarRole = API.Features.Roles.ChaosCarRole;

    /// <summary>
    /// Patches <see cref="ChaosCarSynchronizer.ServerProcessCmd"/> to update <see cref="ChaosCarRole.LastFrame"/>.
    /// </summary>
    [HarmonyPatch(typeof(ChaosCarSynchronizer), nameof(ChaosCarSynchronizer.ServerProcessCmd))]
    internal static class ChaosCarLastFrame
    {
        private static void Postfix(ChaosCarSynchronizer __instance, bool __runOriginal)
        {
            if (__runOriginal && Player.Get(__instance.Owner)?.Role is ChaosCarRole role)
                role.LastFrame = __instance._frameToSend;
        }
    }
}