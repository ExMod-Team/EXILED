// -----------------------------------------------------------------------
// <copyright file="EssenceGain.cs" company="ExMod Team">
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
    using Exiled.API.Features;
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
    internal static class EssenceGain
    {
        private static IEnumerable<MethodBase> TargetMethods()
        {
            yield return Method(typeof(Scp953EssenceController), nameof(Scp953EssenceController.UpdateRegeneration));
            yield return Method(typeof(Scp953EssenceController), nameof(Scp953EssenceController.OnDamaged));
            yield return Method(typeof(Scp953SlashAbility), nameof(Scp953SlashAbility.DamagePlayer));
            yield return Method(typeof(Scp953GrappleHandler), nameof(Scp953GrappleHandler.ServerProcessHit));
            yield return Method(typeof(Scp953GrappleHandler), nameof(Scp953GrappleHandler.ServerProcessDecision));
            yield return Method(typeof(Scp953KillAssistTracker), nameof(Scp953KillAssistTracker.OnKillAssist));
        }

        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, MethodBase original, ILGenerator generator)
        {
            List<CodeInstruction> newInstructions = ListPool<CodeInstruction>.Pool.Get(instructions);

            EssenceGainReason reason = original.Name switch
            {
                nameof(Scp953EssenceController.UpdateRegeneration) => EssenceGainReason.Regeneration,
                nameof(Scp953EssenceController.OnDamaged) => EssenceGainReason.DamageConversion,
                nameof(Scp953SlashAbility.DamagePlayer) => EssenceGainReason.Slash,
                nameof(Scp953GrappleHandler.ServerProcessHit) => EssenceGainReason.PounceKill,
                nameof(Scp953GrappleHandler.ServerProcessDecision) => EssenceGainReason.GrappleKill,
                nameof(Scp953KillAssistTracker.OnKillAssist) => EssenceGainReason.KillAssist,
                _ => EssenceGainReason.Unknown,
            };

            LocalBuilder role = generator.DeclareLocal(typeof(Scp953Role));
            MethodInfo setReason = PropertySetter(typeof(Scp953Role), nameof(Scp953Role.NextEssenceGainReason));
            MethodInfo assistGain = PropertyGetter(typeof(Scp953KillAssistTracker), nameof(Scp953KillAssistTracker.HexedKillEssenceGain));

            // GrantBonus<EssenceStat>(amount) or Essence.AddAmount(amount);
            MethodInfo gain = original.DeclaringType == typeof(Scp953GrappleHandler)
                ? Method(typeof(Scp953GrappleHandler), nameof(Scp953GrappleHandler.GrantBonus)).MakeGenericMethod(typeof(EssenceStat))
                : Method(typeof(StatBase), nameof(StatBase.AddAmount), new[] { typeof(float) });

            for (int index = newInstructions.Count - 1; index > 0; index--)
            {
                CodeInstruction call = newInstructions[index];
                if (!call.Calls(gain))
                    continue;

                // _essence.AddAmount(HexedKillEssenceGain);
                if (reason == EssenceGainReason.KillAssist && !newInstructions[index - 1].Calls(assistGain))
                    continue;

                Label apply = generator.DefineLabel();
                Label done = generator.DefineLabel();

                newInstructions.InsertRange(index + 1, new CodeInstruction[]
                {
                    // if (role == null) goto done;
                    new(OpCodes.Ldloc, role),
                    new(OpCodes.Brfalse, done),

                    // role.NextEssenceGainReason = EssenceGainReason.Unknown;
                    new(OpCodes.Ldloc, role),
                    new(OpCodes.Ldc_I4, (int)EssenceGainReason.Unknown),
                    new(OpCodes.Callvirt, setReason),
                    new CodeInstruction(OpCodes.Nop).WithLabels(done),
                });

                newInstructions.InsertRange(index, new[]
                {
                    // Player.Get(Owner)
                    new CodeInstruction(OpCodes.Ldarg_0).MoveLabelsFrom(call),
                    new(OpCodes.Call, PropertyGetter(original.DeclaringType, nameof(Scp953EssenceController.Owner))),
                    new(OpCodes.Call, Method(typeof(Player), nameof(Player.Get), new[] { typeof(ReferenceHub) })),

                    // if (player.Role is not Scp953Role role) goto apply;
                    new(OpCodes.Callvirt, PropertyGetter(typeof(Player), nameof(Player.Role))),
                    new(OpCodes.Isinst, typeof(Scp953Role)),
                    new(OpCodes.Dup),
                    new(OpCodes.Stloc, role),
                    new(OpCodes.Brfalse, apply),

                    // role.NextEssenceGainReason = reason;
                    new(OpCodes.Ldloc, role),
                    new(OpCodes.Ldc_I4, (int)reason),
                    new(OpCodes.Callvirt, setReason),
                });
                call.WithLabels(apply);
            }

            for (int z = 0; z < newInstructions.Count; z++)
                yield return newInstructions[z];

            ListPool<CodeInstruction>.Pool.Return(newInstructions);
        }
    }
}