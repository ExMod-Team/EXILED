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

    using Exiled.API.Features;
    using Exiled.API.Features.Pools;
    using Exiled.Events.Attributes;
    using Exiled.Events.EventArgs.Scp953;

    using HarmonyLib;

    using PlayerRoles.PlayableScps.Scp953;

    using static HarmonyLib.AccessTools;

    /// <summary>
    /// Patches <see cref="EssenceStat.AddAmount"/> to raise <see cref="Handlers.Scp953.GainingEssence"/>.
    /// </summary>
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.GainingEssence))]
    [HarmonyPatch(typeof(EssenceStat), nameof(EssenceStat.AddAmount), new[] { typeof(float) })]
    internal static class GainingEssence
    {
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
        {
            List<CodeInstruction> newInstructions = ListPool<CodeInstruction>.Pool.Get(instructions);
            try
            {
                // Only enter the positive amount branch, before the regeneration timestamp is updated.
                int index = newInstructions.FindIndex(i => i.opcode == OpCodes.Ble_Un || i.opcode == OpCodes.Ble_Un_S);
                if (index < 0 || !newInstructions[index + 1].IsLdarg(0))
                    throw new InvalidOperationException("Could not find the SCP-953 essence gain branch.");

                Label returnLabel = generator.DefineLabel();
                newInstructions[newInstructions.Count - 1].WithLabels(returnLabel);

                newInstructions.InsertRange(
                    index + 1,
                    new CodeInstruction[]
                    {
                        // if (!CanGainEssence(this, ref amount)) return;
                        new(OpCodes.Ldarg_0),
                        new(OpCodes.Ldarga_S, (byte)1),
                        new(OpCodes.Call, Method(typeof(GainingEssence), nameof(CanGainEssence))),
                        new(OpCodes.Brfalse, returnLabel),
                    });

                for (int z = 0; z < newInstructions.Count; z++)
                    yield return newInstructions[z];
            }
            finally
            {
                ListPool<CodeInstruction>.Pool.Return(newInstructions);
            }
        }

        private static bool CanGainEssence(EssenceStat stat, ref float amount)
        {
            if (!Player.TryGet(stat.Hub, out Player player) || player.Role is not API.Features.Roles.Scp953Role)
                return true;

            GainingEssenceEventArgs ev = new(player, amount);
            Handlers.Scp953.OnGainingEssence(ev);
            amount = ev.Amount;
            return ev.IsAllowed && amount > 0f && !float.IsInfinity(amount) && ev.Scp953.IsValid;
        }
    }
}