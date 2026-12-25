// -----------------------------------------------------------------------
// <copyright file="GainingEssence.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Events.Scp953
{
#pragma warning disable SA1313

    using Exiled.API.Features;
    using Exiled.Events.Attributes;
    using Exiled.Events.EventArgs.Scp953;

    using HarmonyLib;

    using PlayerRoles.PlayableScps.Scp953;

    /// <summary>
    /// Patches <see cref="EssenceStat.AddAmount(float)"/> to raise <see cref="Handlers.Scp953.GainingEssence"/>.
    /// </summary>
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.GainingEssence))]
    [HarmonyPatch(typeof(EssenceStat), nameof(EssenceStat.AddAmount), new[] { typeof(float) })]
    internal static class GainingEssence
    {
        private static bool Prefix(EssenceStat __instance, ref float amount)
        {
            if (amount <= 0f)
                return true;

            GainingEssenceEventArgs ev = new(Player.Get(__instance.Hub), amount);
            Handlers.Scp953.OnGainingEssence(ev);

            ev.Scp953?.NextEssenceGainReason = ev.Reason;
            amount = ev.Amount;
            return ev.IsAllowed && amount > 0f;
        }
    }
}