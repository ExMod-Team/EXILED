// -----------------------------------------------------------------------
// <copyright file="EscapeBarrierLock.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Generic
{
    using System.Collections.Generic;
    using System.Reflection.Emit;

    using Exiled.API.Features;
    using Exiled.API.Features.Pools;

    using HarmonyLib;

    using static HarmonyLib.AccessTools;

    using BaseEscapeBarrier = global::EscapeBarrier;

    /// <summary>
    /// Patches <see cref="BaseEscapeBarrier.ServerUpdateState"/> to respect locked arms without event subscriptions.
    /// </summary>
    [HarmonyPatch(typeof(BaseEscapeBarrier), nameof(BaseEscapeBarrier.ServerUpdateState))]
    internal static class EscapeBarrierLock
    {
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            List<CodeInstruction> newInstructions = ListPool<CodeInstruction>.Pool.Get(instructions);

            // if (openMask != this._barrierOpenBitmask)
            int offset = -2;
            int index = newInstructions.FindIndex(i => i.LoadsField(Field(typeof(BaseEscapeBarrier), nameof(BaseEscapeBarrier._barrierOpenBitmask)))) + offset;

            newInstructions.InsertRange(index, new[]
            {
                // EscapeBarrier.Get(this)
                new CodeInstruction(OpCodes.Ldarg_0).MoveLabelsFrom(newInstructions[index]),
                new(OpCodes.Call, Method(typeof(EscapeBarrier), nameof(EscapeBarrier.Get), new[] { typeof(BaseEscapeBarrier) })),

                // openMask = barrier.GetOpenMask(openMask, civilianDetected);
                new(OpCodes.Ldloc_1),
                new(OpCodes.Ldloc_0),
                new(OpCodes.Callvirt, Method(typeof(EscapeBarrier), nameof(EscapeBarrier.GetOpenMask))),
                new(OpCodes.Stloc_1),
            });

            for (int z = 0; z < newInstructions.Count; z++)
                yield return newInstructions[z];

            ListPool<CodeInstruction>.Pool.Return(newInstructions);
        }
    }
}