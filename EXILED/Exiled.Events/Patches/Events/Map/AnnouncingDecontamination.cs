// -----------------------------------------------------------------------
// <copyright file="AnnouncingDecontamination.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Events.Map
{
    using Exiled.Events.Attributes;

    using Handlers;

    using HarmonyLib;

    using LightContainmentZoneDecontamination;

    /// <summary>
    /// Patches <see cref="DecontaminationController.UpdateSpeaker" />.
    /// Adds the <see cref="AnnouncingDecontamination" /> event.
    /// </summary>
    [EventPatch(typeof(Map), nameof(Map.AnnouncingDecontamination))]
    [HarmonyPatch(typeof(DecontaminationController), nameof(DecontaminationController.UpdateSpeaker))]
    internal static class AnnouncingDecontamination
    {
        /*
         * TODO: Fix DecontaminationController Events.
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            List<CodeInstruction> newInstructions = ListPool<CodeInstruction>.Pool.Get(instructions);

            newInstructions.InsertRange(
                0,
                new CodeInstruction[]
                {
                    // this._nextPhase
                    new(OpCodes.Ldarg_0),
                    new(OpCodes.Ldfld, Field(typeof(DecontaminationController), nameof(DecontaminationController._currentPhase))),

                    // this._curFunction
                    new(OpCodes.Ldarg_0),
                    new(OpCodes.Ldfld, Field(typeof(DecontaminationController), nameof(DecontaminationController._currentPhase))),

                    // AnnouncingDecontaminationEventArgs ev = new(int, PhaseFunction)
                    new(OpCodes.Newobj, GetDeclaredConstructors(typeof(AnnouncingDecontaminationEventArgs))[0]),

                    // Map.OnAnnouncingDecontamination(ev)
                    new(OpCodes.Call, Method(typeof(Map), nameof(Map.OnAnnouncingDecontamination))),
                });

            for (int z = 0; z < newInstructions.Count; z++)
                yield return newInstructions[z];

            ListPool<CodeInstruction>.Pool.Return(newInstructions);
        }
        */
    }
}