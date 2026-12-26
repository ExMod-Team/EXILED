// -----------------------------------------------------------------------
// <copyright file="PhoneList.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Generic
{
    using System.Collections.Generic;
    using System.Reflection.Emit;

    using API.Features.Pools;

    using Exiled.API.Features;

    using HarmonyLib;

    using PlayerRoles.Voice.LandlinePhones;

    using static HarmonyLib.AccessTools;

    /// <summary>
    /// Patches <see cref="LandlinePhone.Start"/>.
    /// </summary>
    [HarmonyPatch]
    internal class PhoneList
    {
        [HarmonyPatch(typeof(LandlinePhone), nameof(LandlinePhone.Start))]
        [HarmonyTranspiler]
        private static IEnumerable<CodeInstruction> Adding(IEnumerable<CodeInstruction> instructions)
        {
            List<CodeInstruction> newInstructions = ListPool<CodeInstruction>.Pool.Get(instructions);

            int offset = 1;
            int index = newInstructions.FindIndex(x => x.Calls(PropertySetter(typeof(LandlinePhone), nameof(LandlinePhone.Position)))) + offset;

            newInstructions.InsertRange(index, [
                new(OpCodes.Ldarg_0),
                new(OpCodes.Call, Method(typeof(Phone), nameof(Phone.Get), [typeof(LandlinePhone)])),
                new(OpCodes.Pop),
            ]);

            for (int z = 0; z < newInstructions.Count; z++)
                yield return newInstructions[z];

            ListPool<CodeInstruction>.Pool.Return(newInstructions);
        }

        [HarmonyPatch(typeof(LandlinePhone), nameof(LandlinePhone.OnDestroy))]
        [HarmonyPostfix]
        private static void Removing([HarmonyArgument("__instance")] LandlinePhone phone) => Phone.LandlinePhoneToPhone.Remove(phone);
    }
}