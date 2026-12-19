// -----------------------------------------------------------------------
// <copyright file="StaminaRegen.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Generic
{
#pragma warning disable SA1313

    using Exiled.API.Features;
    using Exiled.API.Features.Roles;

    using HarmonyLib;

    using PlayerRoles.FirstPersonControl;

    /// <summary>
    /// Patches <see cref="FpcStateProcessor.ServerRegenRate"/>.
    /// Implements <see cref="FpcRole.StaminaRegenMultiplier"/>.
    /// </summary>
    [HarmonyPatch(typeof(FpcStateProcessor), nameof(FpcStateProcessor.ServerRegenRate), MethodType.Getter)]
    internal class StaminaRegen
    {
        private static void Postfix(FpcStateProcessor __instance, ref float __result)
        {
            if (Player.TryGet(__instance.Hub, out Player player) && player.Role.Is(out FpcRole fpc))
                __result *= fpc.StaminaRegenMultiplier;
        }
    }
}