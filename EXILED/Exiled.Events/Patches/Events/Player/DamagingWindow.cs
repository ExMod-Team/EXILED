// -----------------------------------------------------------------------
// <copyright file="DamagingWindow.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Events.Player
{
    using System.Collections.Generic;
    using System.Reflection.Emit;

    using Exiled.API.Features.DamageHandlers;
    using Exiled.API.Features.Pools;
    using Exiled.Events.Attributes;
    using Exiled.Events.EventArgs.Player;

    using Handlers;

    using HarmonyLib;

    using MapGeneration.Spawnables;

    using UnityEngine;

    using static HarmonyLib.AccessTools;

    /// <summary>
    /// Patch the <see cref="BreakableGlass.Damage(float, PlayerStatsSystem.DamageHandlerBase, Vector3)" />.
    /// Adds the <see cref="Player.DamagingWindow" /> event.
    /// </summary>
    [EventPatch(typeof(Player), nameof(Player.DamagingWindow))]
    [HarmonyPatch(typeof(BreakableGlass), nameof(BreakableGlass.Damage))]
    internal static class DamagingWindow
    {
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
        {
            List<CodeInstruction> newInstructions = ListPool<CodeInstruction>.Pool.Get(instructions);

            LocalBuilder ev = generator.DeclareLocal(typeof(DamagingWindowEventArgs));

            Label allowed = generator.DefineLabel();

            int offset = -5;
            int index = newInstructions.FindIndex(instruction => instruction.opcode == OpCodes.Newobj) + offset;

            newInstructions.InsertRange(
                index,
                new[]
                {
                    // this
                    new CodeInstruction(OpCodes.Ldarg_0).MoveLabelsFrom(newInstructions[index]),

                    // damage
                    new(OpCodes.Ldarg_1),

                    // handler
                    new(OpCodes.Ldarg_2),

                    // DamagingWindowEventArgs ev = new(player, this, damage, handler);
                    new(OpCodes.Newobj, GetDeclaredConstructors(typeof(DamagingWindowEventArgs))[0]),
                    new(OpCodes.Dup),
                    new(OpCodes.Dup),
                    new(OpCodes.Stloc, ev.LocalIndex),

                    // Handlers.Player.OnPlayerDamageWindow(ev);
                    new(OpCodes.Call, Method(typeof(Player), nameof(Player.OnDamagingWindow))),

                    // if (!ev.IsAllowed)
                    //    return false;
                    new(OpCodes.Callvirt, PropertyGetter(typeof(DamagingWindowEventArgs), nameof(DamagingWindowEventArgs.IsAllowed))),
                    new(OpCodes.Brtrue_S, allowed),
                    new(OpCodes.Ldc_I4_0),
                    new(OpCodes.Ret),

                    // damage = ev.Handler.Damage;
                    new CodeInstruction(OpCodes.Ldloc, ev.LocalIndex).WithLabels(allowed),
                    new(OpCodes.Callvirt, PropertyGetter(typeof(DamagingWindowEventArgs), nameof(DamagingWindowEventArgs.Handler))),
                    new(OpCodes.Callvirt, PropertyGetter(typeof(CustomDamageHandler), nameof(CustomDamageHandler.Damage))),
                    new(OpCodes.Starg_S, 1),
                });

            for (int z = 0; z < newInstructions.Count; z++)
                yield return newInstructions[z];

            ListPool<CodeInstruction>.Pool.Return(newInstructions);
        }
    }
}