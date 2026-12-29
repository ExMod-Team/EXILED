// -----------------------------------------------------------------------
// <copyright file="StaminaRegenArmor.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Generic
{
    using Exiled.API.Features;
    using Exiled.API.Features.Items;
#pragma warning disable SA1313

    using HarmonyLib;

    using PlayerRoles.FirstPersonControl;

    /// <summary>
    /// Patches <see cref="FpcStateProcessor.ServerRegenRate"/>.
    /// Implements <see cref="Armor.StaminaRegenMultiplier"/>.
    /// </summary>
    [HarmonyPatch(typeof(FpcStateProcessor), nameof(FpcStateProcessor.ServerRegenRate), MethodType.Getter)]
    internal class StaminaRegenArmor
    {
        private static void Postfix(FpcStateProcessor __instance, ref float __result)
        {
            Player player = Player.Get(__instance.Hub);
            if (player.CurrentArmor is Armor armor)
                __result *= armor.StaminaRegenMultiplier;
        }
    }
}