// -----------------------------------------------------------------------
// <copyright file="GainingEssence.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Events.Scp953
{
    using System;
    using System.Collections.Generic;
    using System.Reflection.Emit;

    using Exiled.API.Enums;
    using Exiled.API.Features;
    using Exiled.API.Features.Pools;
    using Exiled.Events.Attributes;
    using Exiled.Events.EventArgs.Scp953;

    using HarmonyLib;

    using PlayerRoles.PlayableScps.Scp953;

    using PlayerStatsSystem;

    using static HarmonyLib.AccessTools;

    /// <summary>
    /// Patches <see cref="EssenceStat.AddAmount(float)"/> to raise <see cref="Handlers.Scp953.GainingEssence"/>.
    /// </summary>
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.GainingEssence))]
    [HarmonyPatch(typeof(EssenceStat), nameof(EssenceStat.AddAmount), new[] { typeof(float) })]
    internal static class GainingEssence
    {
        /// <summary>
        /// Gets or sets the source of the next call to <see cref="EssenceStat.AddAmount(float)"/>.
        /// </summary>
        [field: ThreadStatic]
        internal static EssenceGainReason NextReason { get; set; }

        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
        {
            List<CodeInstruction> newInstructions = ListPool<CodeInstruction>.Pool.Get(instructions);

            LocalBuilder reason = generator.DeclareLocal(typeof(EssenceGainReason));
            newInstructions.InsertRange(0, new CodeInstruction[]
            {
                // EssenceGainReason reason = NextReason;
                new(OpCodes.Call, PropertyGetter(typeof(GainingEssence), nameof(NextReason))),
                new(OpCodes.Stloc, reason),

                // NextReason = EssenceGainReason.Unknown;
                new(OpCodes.Ldc_I4_0),
                new(OpCodes.Call, PropertySetter(typeof(GainingEssence), nameof(NextReason))),
            });

            // if (amount > 0f)
            int index = newInstructions.FindIndex(i => i.opcode == OpCodes.Ble_Un_S || i.opcode == OpCodes.Ble_Un) + 1;
            LocalBuilder ev = generator.DeclareLocal(typeof(GainingEssenceEventArgs));
            Label returnLabel = generator.DefineLabel();
            newInstructions[newInstructions.Count - 1].WithLabels(returnLabel);

            newInstructions.InsertRange(index, new CodeInstruction[]
            {
                // GainingEssenceEventArgs ev = new(Player.Get(Hub), amount, true, reason);
                new(OpCodes.Ldarg_0),
                new(OpCodes.Call, PropertyGetter(typeof(StatBase), nameof(StatBase.Hub))),
                new(OpCodes.Call, Method(typeof(Player), nameof(Player.Get), new[] { typeof(ReferenceHub) })),
                new(OpCodes.Ldarg_1),
                new(OpCodes.Ldc_I4_1),
                new(OpCodes.Ldloc, reason),
                new(OpCodes.Newobj, GetDeclaredConstructors(typeof(GainingEssenceEventArgs))[0]),
                new(OpCodes.Dup),
                new(OpCodes.Stloc, ev),

                // Handlers.Scp953.OnGainingEssence(ev);
                new(OpCodes.Dup),
                new(OpCodes.Call, Method(typeof(Handlers.Scp953), nameof(Handlers.Scp953.OnGainingEssence))),

                // if (!ev.IsAllowed) return;
                new(OpCodes.Callvirt, PropertyGetter(typeof(GainingEssenceEventArgs), nameof(GainingEssenceEventArgs.IsAllowed))),
                new(OpCodes.Brfalse, returnLabel),

                // amount = ev.Amount;
                new(OpCodes.Ldloc, ev),
                new(OpCodes.Callvirt, PropertyGetter(typeof(GainingEssenceEventArgs), nameof(GainingEssenceEventArgs.Amount))),
                new(OpCodes.Starg_S, (byte)1),

                // if (amount <= 0f) return;
                new(OpCodes.Ldarg_1),
                new(OpCodes.Ldc_R4, 0f),
                new(OpCodes.Ble_Un, returnLabel),
            });

            for (int z = 0; z < newInstructions.Count; z++)
                yield return newInstructions[z];

            ListPool<CodeInstruction>.Pool.Return(newInstructions);
        }
    }
}