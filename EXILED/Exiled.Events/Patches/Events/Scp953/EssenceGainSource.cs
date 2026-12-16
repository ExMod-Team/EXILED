// -----------------------------------------------------------------------
// <copyright file="EssenceGainSource.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Events.Scp953
{
    using System.Collections.Generic;
    using System.Reflection;
    using System.Reflection.Emit;

    using Exiled.API.Enums;
    using Exiled.API.Features.Pools;
    using Exiled.Events.Attributes;

    using HarmonyLib;

    using PlayerRoles.PlayableScps.Scp953;

    using PlayerStatsSystem;

    using static HarmonyLib.AccessTools;

    using Scp953Role = API.Features.Roles.Scp953Role;

    /// <summary>
    /// Identifies the source of each essence gain for <see cref="Handlers.Scp953.GainingEssence"/>.
    /// </summary>
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.GainingEssence))]
    [HarmonyPatch]
    internal static class EssenceGainSource
    {
        private static readonly Dictionary<MethodBase, EssenceGainReason> Reasons = new()
        {
            [Method(typeof(Scp953EssenceController), nameof(Scp953EssenceController.UpdateRegeneration))] = EssenceGainReason.Regeneration,
            [Method(typeof(Scp953EssenceController), nameof(Scp953EssenceController.OnDamaged))] = EssenceGainReason.DamageConversion,
            [Method(typeof(Scp953SlashAbility), nameof(Scp953SlashAbility.DamagePlayer))] = EssenceGainReason.Slash,
            [Method(typeof(Scp953GrappleHandler), nameof(Scp953GrappleHandler.ServerProcessHit))] = EssenceGainReason.PounceKill,
            [Method(typeof(Scp953GrappleHandler), nameof(Scp953GrappleHandler.ServerProcessDecision))] = EssenceGainReason.GrappleKill,
            [Method(typeof(Scp953KillAssistTracker), nameof(Scp953KillAssistTracker.OnKillAssist))] = EssenceGainReason.KillAssist,
            [Method(typeof(Scp953Role), nameof(Scp953Role.AddEssence))] = EssenceGainReason.Plugin,
        };

        private static IEnumerable<MethodBase> TargetMethods() => Reasons.Keys;

        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, MethodBase original)
        {
            List<CodeInstruction> newInstructions = ListPool<CodeInstruction>.Pool.Get(instructions);

            // GrantBonus<EssenceStat>(amount) or Essence.AddAmount(amount);
            MethodInfo gain = original.DeclaringType == typeof(Scp953GrappleHandler)
                ? Method(typeof(Scp953GrappleHandler), nameof(Scp953GrappleHandler.GrantBonus)).MakeGenericMethod(typeof(EssenceStat))
                : Method(typeof(StatBase), nameof(StatBase.AddAmount), new[] { typeof(float) });
            int index = newInstructions.FindIndex(i => i.Calls(gain));

            newInstructions.InsertRange(index, new[]
            {
                // GainingEssence.NextReason = reason;
                new CodeInstruction(OpCodes.Ldc_I4, (int)Reasons[original]).MoveLabelsFrom(newInstructions[index]),
                new(OpCodes.Call, PropertySetter(typeof(GainingEssence), nameof(GainingEssence.NextReason))),
            });

            for (int z = 0; z < newInstructions.Count; z++)
                yield return newInstructions[z];

            ListPool<CodeInstruction>.Pool.Return(newInstructions);
        }
    }
}