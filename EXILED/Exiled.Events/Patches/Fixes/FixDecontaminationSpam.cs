// -----------------------------------------------------------------------
// <copyright file="FixDecontaminationSpam.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Fixes
{
    using System.Collections.Generic;
    using System.Reflection.Emit;

    using Exiled.API.Features.Pools;

    using HarmonyLib;

    using LightContainmentZoneDecontamination;

    using static HarmonyLib.AccessTools;

    /// <summary>
    /// Fix that <see cref="DecontaminationController.UpdateCountdown"/> doesn't return if decontamination already happened.
    /// </summary>
    [HarmonyPatch(typeof(DecontaminationController), nameof(DecontaminationController.UpdateCountdown))]
    public class FixDecontaminationSpam
    {
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
        {
            List<CodeInstruction> newInstructions = ListPool<CodeInstruction>.Pool.Get(instructions);

            Label retLabel = generator.DefineLabel();

            newInstructions.RemoveRange(0, 5);
            newInstructions[newInstructions.Count - 1].labels.Add(retLabel);

            // if (this.DecontaminationOverride == DecontaminationStatus.Decontaminating)
            //     return;
            newInstructions.InsertRange(0, [
                new(OpCodes.Ldarg_0),
                new(OpCodes.Call, PropertyGetter(typeof(DecontaminationController), nameof(DecontaminationController.DecontaminationOverride))),
                new(OpCodes.Ldc_I4_0),
                new(OpCodes.Bne_Un_S, retLabel),
            ]);

            for (int z = 0; z < newInstructions.Count; z++)
                yield return newInstructions[z];

            ListPool<CodeInstruction>.Pool.Return(newInstructions);
        }
    }
}