// -----------------------------------------------------------------------
// <copyright file="EssenceGain.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Events.Scp953
{
#pragma warning disable SA1313

    using System.Collections.Generic;
    using System.Reflection;

    using Exiled.API.Enums;
    using Exiled.API.Features;
    using Exiled.Events.Attributes;

    using HarmonyLib;

    using PlayerRoles.PlayableScps.Scp953;

    using static HarmonyLib.AccessTools;

    using Scp953Role = API.Features.Roles.Scp953Role;
    using Scp953Subroutine = PlayerRoles.Subroutines.StandardSubroutine<PlayerRoles.PlayableScps.Scp953.Scp953Role>;

    /// <summary>
    /// Tracks regeneration, damage conversion and kill assists for <see cref="Handlers.Scp953.GainingEssence"/>.
    /// </summary>
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.GainingEssence))]
    [HarmonyPatch]
    internal static class EssenceGain
    {
        private static IEnumerable<MethodBase> TargetMethods()
        {
            yield return Method(typeof(Scp953EssenceController), nameof(Scp953EssenceController.UpdateRegeneration));
            yield return Method(typeof(Scp953EssenceController), nameof(Scp953EssenceController.OnDamaged));
            yield return Method(typeof(Scp953KillAssistTracker), nameof(Scp953KillAssistTracker.OnKillAssist));
        }

        private static void Prefix(Scp953Subroutine __instance, MethodBase __originalMethod, out (Scp953Role Role, EssenceGainReason Reason) __state)
        {
            __state = default;
            if (Player.Get(__instance.Owner)?.Role is not Scp953Role role)
                return;

            __state = (role, role.NextEssenceGainReason);

            role.NextEssenceGainReason = __originalMethod.Name switch
            {
                nameof(Scp953EssenceController.UpdateRegeneration) => EssenceGainReason.Regeneration,
                nameof(Scp953EssenceController.OnDamaged) => EssenceGainReason.DamageConversion,
                nameof(Scp953KillAssistTracker.OnKillAssist) => EssenceGainReason.KillAssist,
                _ => EssenceGainReason.Unknown,
            };
        }

        private static void Postfix((Scp953Role Role, EssenceGainReason Reason) __state) => __state.Role?.NextEssenceGainReason = __state.Reason;
    }
}