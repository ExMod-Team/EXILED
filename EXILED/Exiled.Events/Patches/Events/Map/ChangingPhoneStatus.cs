// -----------------------------------------------------------------------
// <copyright file="ChangingPhoneStatus.cs" company="ExMod Team">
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

    using PlayerRoles.Voice.LandlinePhones;

    using static HarmonyLib.AccessTools;

    /// <summary>
    /// Patches the <see cref="LandlinePhone.CurState"/> network setter.
    /// Adds the <see cref="Handlers.Map.ChangingPhoneStatus"/> event.
    /// </summary>
    [EventPatch(typeof(Handlers.Map), nameof(Handlers.Map.ChangingPhoneStatus))]
    [HarmonyPatch(typeof(LandlinePhone), "Network<CurState>k__BackingField", MethodType.Setter)]
    internal static class ChangingPhoneStatus
    {
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
        {
            List<CodeInstruction> newInstructions = ListPool<CodeInstruction>.Pool.Get(instructions);

            Label skipLabel = generator.DefineLabel();
            Label returnLabel = generator.DefineLabel();

            LocalBuilder ev = generator.DeclareLocal(typeof(ChangingPhoneStatusEventArgs));

            newInstructions[0].labels.Add(skipLabel);
            newInstructions[newInstructions.Count - 1].labels.Add(returnLabel);

            newInstructions.InsertRange(
                0,
                new[]
                {
                    // if (this.CurState == value)
                    //     goto skip;
                    new CodeInstruction(OpCodes.Ldarg_0),
                    new(OpCodes.Call, PropertyGetter(typeof(LandlinePhone), nameof(LandlinePhone.CurState))),
                    new(OpCodes.Ldarg_1),
                    new(OpCodes.Beq_S, skipLabel),

                    // Phone.Get(this)
                    new(OpCodes.Ldarg_0),
                    new(OpCodes.Call, Method(typeof(Phone), nameof(Phone.Get), new[] { typeof(LandlinePhone) })),

                    // value
                    new(OpCodes.Ldarg_1),

                    // true
                    new(OpCodes.Ldc_I4_1),

                    // ChangingPhoneStatusEventArgs ev = new(Phone, PhoneState, bool)
                    new(OpCodes.Newobj, GetDeclaredConstructors(typeof(ChangingPhoneStatusEventArgs))[0]),
                    new(OpCodes.Dup),
                    new(OpCodes.Dup),
                    new(OpCodes.Stloc_S, ev.LocalIndex),

                    // Handlers.Map.OnChangingPhoneStatus(ev)
                    new(OpCodes.Call, Method(typeof(Handlers.Map), nameof(Handlers.Map.OnChangingPhoneStatus))),

                    // if (!ev.IsAllowed)
                    //     return;
                    new(OpCodes.Callvirt, PropertyGetter(typeof(ChangingPhoneStatusEventArgs), nameof(ChangingPhoneStatusEventArgs.IsAllowed))),
                    new(OpCodes.Brfalse, returnLabel),

                    // value = ev.NewStatus
                    new(OpCodes.Ldloc_S, ev.LocalIndex),
                    new(OpCodes.Callvirt, PropertyGetter(typeof(ChangingPhoneStatusEventArgs), nameof(ChangingPhoneStatusEventArgs.NewStatus))),
                    new(OpCodes.Starg_S, (byte)1),
                });

            for (int z = 0; z < newInstructions.Count; z++)
                yield return newInstructions[z];

            ListPool<CodeInstruction>.Pool.Return(newInstructions);
        }
    }
}