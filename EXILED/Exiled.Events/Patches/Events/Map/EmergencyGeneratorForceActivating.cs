// -----------------------------------------------------------------------
// <copyright file="EmergencyGeneratorForceActivating.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Events.Map
{
    using System.Collections.Generic;
    using System.Reflection.Emit;

    using Exiled.API.Features;
    using Exiled.API.Features.Pools;
    using Exiled.Events.Attributes;
    using Exiled.Events.EventArgs.Map;

    using HarmonyLib;

    using static HarmonyLib.AccessTools;

    using BaseEmergencyGenerator = MapGeneration.Distributors.EmergencyGenerator;

    /// <summary>
    /// Patches <see cref="BaseEmergencyGenerator.Update"/>.
    /// Adds the <see cref="Handlers.Map.EmergencyGeneratorForceActivating"/> event.
    /// </summary>
    [EventPatch(typeof(Handlers.Map), nameof(Handlers.Map.EmergencyGeneratorForceActivating))]
    [HarmonyPatch(typeof(BaseEmergencyGenerator), nameof(BaseEmergencyGenerator.Update))]
    internal static class EmergencyGeneratorForceActivating
    {
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
        {
            List<CodeInstruction> newInstructions = ListPool<CodeInstruction>.Pool.Get(instructions);

            int offset = -2;
            int index = newInstructions.FindIndex(x => x.StoresField(Field(typeof(BaseEmergencyGenerator), nameof(BaseEmergencyGenerator._forcedCountdown)))) + offset;

            Label continueLabel = generator.DefineLabel();
            Label returnLabel = generator.DefineLabel();

            newInstructions[index].labels.Add(continueLabel);
            newInstructions[newInstructions.Count - 1].labels.Add(returnLabel);

            newInstructions.InsertRange(
                index,
                new[]
                {
                    // if (this.Engaged)
                    //     goto continueLabel;
                    new CodeInstruction(OpCodes.Ldarg_0),
                    new(OpCodes.Callvirt, PropertyGetter(typeof(BaseEmergencyGenerator), nameof(BaseEmergencyGenerator.Engaged))),
                    new(OpCodes.Brtrue_S, continueLabel),

                    // EmergencyGenerator.Get(this)
                    new(OpCodes.Ldarg_0),
                    new(OpCodes.Call, Method(typeof(EmergencyGenerator), nameof(EmergencyGenerator.Get), new[] { typeof(BaseEmergencyGenerator) })),

                    // true
                    new(OpCodes.Ldc_I4_1),

                    // EmergencyGeneratorForceActivatingEventArgs ev = new(EmergencyGenerator, true);
                    new(OpCodes.Newobj, GetDeclaredConstructors(typeof(EmergencyGeneratorForceActivatingEventArgs))[0]),
                    new(OpCodes.Dup),

                    // Handlers.Map.OnEmergencyGeneratorForceActivating(ev);
                    new(OpCodes.Call, Method(typeof(Handlers.Map), nameof(Handlers.Map.OnEmergencyGeneratorForceActivating))),

                    // if (!ev.IsAllowed)
                    //     return;
                    new(OpCodes.Callvirt, PropertyGetter(typeof(EmergencyGeneratorForceActivatingEventArgs), nameof(EmergencyGeneratorForceActivatingEventArgs.IsAllowed))),
                    new(OpCodes.Brfalse_S, returnLabel),
                });

            for (int z = 0; z < newInstructions.Count; z++)
                yield return newInstructions[z];

            ListPool<CodeInstruction>.Pool.Return(newInstructions);
        }
    }
}