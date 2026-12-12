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
    /// <remarks>Since 15.0 the game no longer reads <see cref="InventorySystem.Items.Armor.BodyArmor.StaminaRegenMultiplier"/> (it always returns 1).</remarks>
    [HarmonyPatch(typeof(FpcStateProcessor), nameof(FpcStateProcessor.ServerRegenRate), MethodType.Getter)]
    internal class StaminaRegenArmor
    {
        private static void Postfix(FpcStateProcessor __instance, ref float __result)
        {
            if (Player.TryGet(__instance.Hub, out Player player) && player.CurrentArmor is Armor armor)
                __result *= armor.StaminaRegenMultiplier;
        }
    }
}