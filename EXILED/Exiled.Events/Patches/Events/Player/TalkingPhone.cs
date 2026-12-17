// -----------------------------------------------------------------------
// <copyright file="TalkingPhone.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Events.Player
{
    using System.Collections.Generic;
    using System.Reflection;
    using System.Reflection.Emit;

    using Exiled.API.Features;
    using Exiled.API.Features.Pools;
    using Exiled.Events.Attributes;
    using Exiled.Events.EventArgs.Player;

    using HarmonyLib;

    using PlayerRoles.Voice.LandlinePhones;

    using static HarmonyLib.AccessTools;

    /// <summary>
    /// Patches <see cref="LandlineCallManager.ServerReceiveRequestMessage"/>.
    /// Adds the <see cref="Handlers.Player.TalkingPhone"/> event.
    /// </summary>
    [EventPatch(typeof(Handlers.Player), nameof(Handlers.Player.TalkingPhone))]
    [HarmonyPatch(typeof(LandlineCallManager), nameof(LandlineCallManager.ServerReceiveRequestMessage))]
    internal static class TalkingPhone
    {
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
        {
            List<CodeInstruction> newInstructions = ListPool<CodeInstruction>.Pool.Get(instructions);

            Label returnLabel = generator.DefineLabel();

            newInstructions[newInstructions.Count - 1].labels.Add(returnLabel);

            int offset = -5;
            int index = newInstructions.FindIndex(i => i.opcode == OpCodes.Newobj && (ConstructorInfo)i.operand == GetDeclaredConstructors(typeof(LandlineCallManager.PhoneUser))[0]) + offset;

            CodeInstruction addInstruction = newInstructions[index];

            CodeInstruction loadHub = new(newInstructions[index + 3].opcode, newInstructions[index + 3].operand);
            CodeInstruction loadVolume = new(newInstructions[index + 4].opcode, newInstructions[index + 4].operand);

            newInstructions.InsertRange(
                index,
                new[]
                {
                    // Player.Get(hub)
                    new CodeInstruction(loadHub.opcode, loadHub.operand).MoveLabelsFrom(addInstruction),
                    new(OpCodes.Call, Method(typeof(Player), nameof(Player.Get), new[] { typeof(ReferenceHub) })),

                    // Phone.Get(message.RequestedPhone)
                    new(OpCodes.Ldarg_1),
                    new(OpCodes.Ldfld, Field(typeof(LandlineCallManager.SelfReportMessage), nameof(LandlineCallManager.SelfReportMessage.RequestedPhone))),
                    new(OpCodes.Call, Method(typeof(Phone), nameof(Phone.Get), new[] { typeof(LandlinePhone) })),

                    // volume
                    new CodeInstruction(loadVolume.opcode, loadVolume.operand),

                    // true
                    new(OpCodes.Ldc_I4_1),

                    // TalkingPhoneEventArgs ev = new(Player, Phone, float, bool)
                    new(OpCodes.Newobj, Constructor(typeof(TalkingPhoneEventArgs), new[] { typeof(Player), typeof(Phone), typeof(float), typeof(bool) })),
                    new(OpCodes.Dup),

                    // Handlers.Player.OnTalkingPhone(ev)
                    new(OpCodes.Call, Method(typeof(Handlers.Player), nameof(Handlers.Player.OnTalkingPhone))),

                    // if (!ev.IsAllowed)
                    //     return;
                    new(OpCodes.Callvirt, PropertyGetter(typeof(TalkingPhoneEventArgs), nameof(TalkingPhoneEventArgs.IsAllowed))),
                    new(OpCodes.Brfalse, returnLabel),
                });

            for (int z = 0; z < newInstructions.Count; z++)
                yield return newInstructions[z];

            ListPool<CodeInstruction>.Pool.Return(newInstructions);
        }
    }
}