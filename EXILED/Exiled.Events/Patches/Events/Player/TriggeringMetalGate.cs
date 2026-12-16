// -----------------------------------------------------------------------
// <copyright file="TriggeringMetalGate.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

#pragma warning disable SA1313 // Parameter names should begin with lower-case letter

namespace Exiled.Events.Patches.Events.Player
{
    using System.Collections.Generic;
    using System.Reflection;
    using System.Reflection.Emit;

    using Exiled.API.Features;
    using Exiled.API.Features.Hazards;
    using Exiled.API.Features.Pools;
    using Exiled.Events.Attributes;
    using Exiled.Events.EventArgs.Player;

    using HarmonyLib;

    using Hazards;

    using PlayerRoles;

    using static HarmonyLib.AccessTools;

    /// <summary>
    /// Patches player detection and manual alarms to raise <see cref="Handlers.Player.TriggeringMetalGate"/>.
    /// </summary>
    [EventPatch(typeof(Handlers.Player), nameof(Handlers.Player.TriggeringMetalGate))]
    [HarmonyPatch]
    internal static class TriggeringMetalGate
    {
        [HarmonyPatch(typeof(MetalGate), nameof(MetalGate.Trigger), typeof(Player))]
        [HarmonyPrefix]
        private static bool Prefix(MetalGate __instance, Player player)
        {
            TriggeringMetalGateEventArgs ev = new(player, __instance);

            Handlers.Player.OnTriggeringMetalGate(ev);

            return ev.IsAllowed;
        }

        [HarmonyPatch(typeof(MetalGateHazard), nameof(MetalGateHazard.OnPlayerDetected))]
        [HarmonyTranspiler]
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
        {
            List<CodeInstruction> newInstructions = ListPool<CodeInstruction>.Pool.Get(instructions);

            LocalBuilder isAllowed = generator.DeclareLocal(typeof(bool));
            Label raiseEvent = generator.DefineLabel();
            Label returnLabel = generator.DefineLabel();

            MethodInfo activateAlarm = Method(typeof(MetalGateHazard), nameof(MetalGateHazard.ServerActivateAlarm));
            ConstructorInfo eventConstructor = Constructor(
                typeof(TriggeringMetalGateEventArgs),
                new[] { typeof(Player), typeof(MetalGate), typeof(RoleTypeId), typeof(Team), typeof(bool) });

            // ServerActivateAlarm(hub);
            for (int i = newInstructions.Count - 1; i >= 0; i--)
            {
                if (!newInstructions[i].Calls(activateAlarm))
                    continue;

                // isAllowed = true;
                newInstructions[i - 2] = new CodeInstruction(OpCodes.Ldc_I4_1).MoveLabelsFrom(newInstructions[i - 2]);
                newInstructions[i - 1] = new CodeInstruction(OpCodes.Stloc, isAllowed);
                newInstructions.RemoveAt(i);

                // goto raiseEvent;
                if (newInstructions[i].opcode == OpCodes.Ret)
                    newInstructions[i] = new CodeInstruction(OpCodes.Br, raiseEvent);
            }

            CodeInstruction ret = newInstructions[^1];

            newInstructions.InsertRange(newInstructions.Count - 1, new[]
            {
                // Player.Get(hub)
                new CodeInstruction(OpCodes.Ldarg_1).MoveLabelsFrom(ret).WithLabels(raiseEvent),
                new(OpCodes.Call, Method(typeof(Player), nameof(Player.Get), new[] { typeof(ReferenceHub) })),

                // MetalGate.Get(this)
                new(OpCodes.Ldarg_0),
                new(OpCodes.Call, Method(typeof(MetalGate), nameof(MetalGate.Get), new[] { typeof(MetalGateHazard) })),

                // roleTypeId, team, isAllowed
                new(OpCodes.Ldloc_1),
                new(OpCodes.Ldloc_0),
                new(OpCodes.Ldloc, isAllowed),

                // TriggeringMetalGateEventArgs ev = new(player, gate, roleTypeId, team, isAllowed);
                new(OpCodes.Newobj, eventConstructor),
                new(OpCodes.Dup),

                // Handlers.Player.OnTriggeringMetalGate(ev);
                new(OpCodes.Call, Method(typeof(Handlers.Player), nameof(Handlers.Player.OnTriggeringMetalGate))),

                // if (!ev.IsAllowed) return;
                new(OpCodes.Callvirt, PropertyGetter(typeof(TriggeringMetalGateEventArgs), nameof(TriggeringMetalGateEventArgs.IsAllowed))),
                new(OpCodes.Brfalse, returnLabel),

                // ServerActivateAlarm(hub);
                new(OpCodes.Ldarg_0),
                new(OpCodes.Ldarg_1),
                new(OpCodes.Call, activateAlarm),
            });

            ret.WithLabels(returnLabel);

            for (int z = 0; z < newInstructions.Count; z++)
                yield return newInstructions[z];

            ListPool<CodeInstruction>.Pool.Return(newInstructions);
        }
    }
}