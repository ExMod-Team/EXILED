// -----------------------------------------------------------------------
// <copyright file="SendingValidRACommand.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Events.Player
{
    using System;
    using System.Collections.Generic;
    using System.Reflection.Emit;

    using CommandSystem;

    using Exiled.API.Features;
    using Exiled.API.Features.Pools;
    using Exiled.Events.Attributes;
    using Exiled.Events.EventArgs.Player;

    using HarmonyLib;

    using LabApi.Features.Enums;

    using RemoteAdmin;

    using static HarmonyLib.AccessTools;

    /// <summary>
    /// Patches <see cref="CommandProcessor.ProcessQuery(string, CommandSender)" />.
    /// Adds the <see cref="Handlers.Player.SendingValidCommand" /> and
    /// the <see cref="Handlers.Player.SentValidCommand" /> events.
    /// </summary>
    [EventPatch(typeof(Handlers.Player), nameof(Handlers.Player.SendingValidCommand))]
    [EventPatch(typeof(Handlers.Player), nameof(Handlers.Player.SentValidCommand))]
    [HarmonyPatch(typeof(CommandProcessor), nameof(CommandProcessor.ProcessQuery))]
    internal static class SendingValidRACommand
    {
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
        {
            List<CodeInstruction> newInstructions = ListPool<CodeInstruction>.Pool.Get(instructions);

            Label setptroperresp = generator.DefineLabel();

            Label ret = generator.DefineLabel();
            newInstructions[newInstructions.Count - 1].WithLabels(ret);
            LocalBuilder ev = generator.DeclareLocal(typeof(SendingValidCommandEventArgs));
            int offset = 2;
            int index = newInstructions.FindIndex(instruction => instruction.Calls(Method(typeof(CommandHandler), nameof(CommandHandler.TryGetCommand)))) + offset;

            Label contlabel = generator.DefineLabel();
            Label sendreply = generator.DefineLabel();
            newInstructions[index].WithLabels(contlabel);

            // bool found = CommandProcessor.RemoteAdminCommandHandler.TryGetCommand(query[0], out ICommand command);
            // Since 15.0 the game only checks "found" after LabAPI's CommandExecuting, and runs the command inside a try block.
            CodeInstruction[] eventInstructions =
            {
                // if (!found) goto contlabel; (only existing commands raise the event)
                new (OpCodes.Ldloc_1),
                new (OpCodes.Brfalse, contlabel),

                // sender
                new (OpCodes.Ldarg_1),

                // Player.get(sender)
                new (OpCodes.Call, Method(typeof(Player), nameof(Player.Get), new Type[] { typeof(CommandSender) })),

                // command
                new (OpCodes.Ldloc_2),

                // CommandType.RemoteAdmin
                new (OpCodes.Ldc_I4_S, (sbyte)CommandType.RemoteAdmin),

                // query
                new (OpCodes.Ldarg_0),

                // response
                new (OpCodes.Ldloc_S, 9),

                // new SendingValidCommandEventArgs
                new (OpCodes.Newobj, GetDeclaredConstructors(typeof(SendingValidCommandEventArgs))[0]),
                new (OpCodes.Dup),
                new (OpCodes.Stloc_S, ev.LocalIndex),

                // OnSendingValidCommad(ev)
                new (OpCodes.Call, Method(typeof(Handlers.Player), nameof(Handlers.Player.OnSendingValidCommand))),

                // if ev.IsAllowed cont
                new (OpCodes.Ldloc_S, ev.LocalIndex),
                new (OpCodes.Callvirt, PropertyGetter(typeof(SendingValidCommandEventArgs), nameof(SendingValidCommandEventArgs.IsAllowed))),
                new (OpCodes.Brtrue_S, contlabel),

                // if ev.Response.IsNullOrEmpty rets
                new (OpCodes.Ldloc_S, ev.LocalIndex),
                new (OpCodes.Callvirt, PropertyGetter(typeof (SendingValidCommandEventArgs), nameof(SendingValidCommandEventArgs.Response))),
                new (OpCodes.Call, Method(typeof(string), nameof(string.IsNullOrEmpty))),
                new (OpCodes.Brtrue_S, setptroperresp),

                // response = ev.Response
                new (OpCodes.Ldloc_S, ev.LocalIndex),
                new (OpCodes.Callvirt, PropertyGetter(typeof (SendingValidCommandEventArgs), nameof(SendingValidCommandEventArgs.Response))),
                new (OpCodes.Stloc_S, 9),

                // goto sendreply
                new (OpCodes.Br, sendreply),

                // response = "The Command Execution Was Prevented By Plugin."
                new CodeInstruction(OpCodes.Ldstr, "The Command Execution Was Prevented By Plugin.").WithLabels(setptroperresp),
                new (OpCodes.Stloc_S, 9),

                // sender.RaReply(query[0].ToUpperInvariant() + "#" + response, false, true, string.Empty);
                new CodeInstruction(OpCodes.Ldarg_1).WithLabels(sendreply),
                new (OpCodes.Ldloc_0),
                new (OpCodes.Ldc_I4_0),
                new (OpCodes.Ldelem_Ref),
                new (OpCodes.Callvirt, Method(typeof(string), nameof(string.ToUpperInvariant))),
                new (OpCodes.Ldstr, "#"),
                new (OpCodes.Ldloc_S, 9),
                new (OpCodes.Call, Method(typeof(string), nameof(string.Concat), new[] { typeof(string), typeof(string), typeof(string) })),
                new (OpCodes.Ldc_I4_0),
                new (OpCodes.Ldc_I4_1),
                new (OpCodes.Ldsfld, Field(typeof(string), nameof(string.Empty))),
                new (OpCodes.Callvirt, Method(typeof(CommandSender), nameof(CommandSender.RaReply))),

                // return response; (outside the game's try block)
                new (OpCodes.Ldloc_S, 9),
                new (OpCodes.Ret),
            };

            newInstructions.InsertRange(index, eventInstructions);

            // The block above has its own RaReply: search the game's code after it.
            int afterEvent = index + eventInstructions.Length;

            offset = -4;
            index = newInstructions.FindIndex(afterEvent, instruction => instruction.Calls(Method(typeof(string), nameof(string.ToUpperInvariant)))) + offset;
            Label skip = generator.DefineLabel();
            newInstructions[index].WithLabels(skip);
            newInstructions.InsertRange(
                index,
                new CodeInstruction[]
                {
                   // if ev.Response.IsNullOrEmpty skip
                   new (OpCodes.Ldloc_S, ev.LocalIndex),
                   new (OpCodes.Callvirt, PropertyGetter(typeof (SendingValidCommandEventArgs), nameof(SendingValidCommandEventArgs.Response))),
                   new (OpCodes.Call, Method(typeof(string), nameof(string.IsNullOrEmpty))),
                   new (OpCodes.Brtrue_S, skip),

                   // response = ev.Response
                   new (OpCodes.Ldloc_S, ev.LocalIndex),
                   new (OpCodes.Callvirt, PropertyGetter(typeof (SendingValidCommandEventArgs), nameof(SendingValidCommandEventArgs.Response))),
                   new (OpCodes.Stloc_S, 9),
                });

            offset = 1;
            index = newInstructions.FindIndex(afterEvent, i => i.Calls(Method(typeof(CommandSender), nameof(CommandSender.RaReply)))) + offset;
            newInstructions.InsertRange(
                index,
                new[]
                {
                    // sender
                    new CodeInstruction(OpCodes.Ldarg_1).MoveLabelsFrom(newInstructions[index]),

                    // Player.get(sender)
                    new (OpCodes.Call, Method(typeof(Player), nameof(Player.Get), new[] { typeof(CommandSender) })),

                    // command
                    new (OpCodes.Ldloc_2),

                    // CommandType.RemoteAdmin
                    new (OpCodes.Ldc_I4_S, (sbyte)CommandType.RemoteAdmin),

                    // query
                    new (OpCodes.Ldarg_0),

                    // response
                    new (OpCodes.Ldloc_S, 9),

                    // result
                    new (OpCodes.Ldloc_S, 8),

                    // new SentValidCommandEventArgs
                    new (OpCodes.Newobj, GetDeclaredConstructors(typeof(SentValidCommandEventArgs))[0]),

                    // OnSentValidCommand(ev)
                    new (OpCodes.Call, Method(typeof(Handlers.Player), nameof(Handlers.Player.OnSentValidCommand))),
                });

            for (int z = 0; z < newInstructions.Count; z++)
                yield return newInstructions[z];

            ListPool<CodeInstruction>.Pool.Return(newInstructions);
        }
    }
}