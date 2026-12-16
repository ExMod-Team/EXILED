// -----------------------------------------------------------------------
// <copyright file="PickupTriggeringMetalGate.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

#pragma warning disable SA1313 // Parameter names should begin with lower-case letter

namespace Exiled.Events.Patches.Events.Item
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection.Emit;

    using Exiled.API.Features.Hazards;
    using Exiled.API.Features.Pickups;
    using Exiled.API.Features.Pools;
    using Exiled.Events.Attributes;
    using Exiled.Events.EventArgs.Item;

    using HarmonyLib;

    using Hazards;

    using InventorySystem.Items;
    using InventorySystem.Items.Pickups;

    using static HarmonyLib.AccessTools;

    /// <summary>
    /// Patches pickup detection and manual alarms to raise <see cref="Handlers.Item.PickupTriggeringMetalGate"/>.
    /// </summary>
    [EventPatch(typeof(Handlers.Item), nameof(Handlers.Item.PickupTriggeringMetalGate))]
    [HarmonyPatch]
    internal static class PickupTriggeringMetalGate
    {
        [HarmonyPatch(typeof(MetalGate), nameof(MetalGate.Trigger), typeof(Pickup))]
        [HarmonyPrefix]
        private static bool Prefix(MetalGate __instance, Pickup pickup)
        {
            PickupTriggeringMetalGateEventArgs ev = new(pickup, __instance);

            Handlers.Item.OnPickupTriggeringMetalGate(ev);

            return ev.IsAllowed;
        }

        [HarmonyPatch(typeof(MetalGateHazard), nameof(MetalGateHazard.OnPickupDetected))]
        [HarmonyTranspiler]
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
        {
            List<CodeInstruction> newInstructions = ListPool<CodeInstruction>.Pool.Get(instructions);

            LocalBuilder isAllowed = generator.DeclareLocal(typeof(bool));
            Label raiseEvent = generator.DefineLabel();
            Label returnLabel = generator.DefineLabel();

            // if (!pickupBase.TryGetTemplate(out ItemBase item)) goto raiseEvent;
            int index = newInstructions.FindIndex(i => i.opcode == OpCodes.Ret);
            newInstructions[index] = new CodeInstruction(OpCodes.Br, raiseEvent);

            // item.HasFlag(ItemFlags.Metal)
            index = newInstructions.FindIndex(i => i.Calls(Method(typeof(ItemFlagExtensions), nameof(ItemFlagExtensions.HasFlag)))) + 1;
            newInstructions.RemoveRange(index, 2);
            newInstructions[^1].WithLabels(returnLabel);

            newInstructions.InsertRange(index, new CodeInstruction[]
            {
                // isAllowed = item.HasFlag(ItemFlags.Metal);
                new(OpCodes.Stloc, isAllowed),

                // Pickup.Get(pickupBase)
                new CodeInstruction(OpCodes.Ldarg_1).WithLabels(raiseEvent),
                new(OpCodes.Call, GetDeclaredMethods(typeof(Pickup)).First(x =>
                    !x.IsGenericMethod && x.Name == nameof(Pickup.Get) && x.GetParameters().Length == 1 &&
                    x.GetParameters()[0].ParameterType == typeof(ItemPickupBase))),

                // MetalGate.Get(this)
                new(OpCodes.Ldarg_0),
                new(OpCodes.Call, Method(typeof(MetalGate), nameof(MetalGate.Get), new[] { typeof(MetalGateHazard) })),

                // PickupTriggeringMetalGateEventArgs ev = new(pickup, gate, isAllowed);
                new(OpCodes.Ldloc, isAllowed),
                new(OpCodes.Newobj, GetDeclaredConstructors(typeof(PickupTriggeringMetalGateEventArgs))[0]),
                new(OpCodes.Dup),

                // Handlers.Item.OnPickupTriggeringMetalGate(ev);
                new(OpCodes.Call, Method(typeof(Handlers.Item), nameof(Handlers.Item.OnPickupTriggeringMetalGate))),

                // if (!ev.IsAllowed) return;
                new(OpCodes.Callvirt, PropertyGetter(typeof(PickupTriggeringMetalGateEventArgs), nameof(PickupTriggeringMetalGateEventArgs.IsAllowed))),
                new(OpCodes.Brfalse, returnLabel),
            });

            for (int z = 0; z < newInstructions.Count; z++)
                yield return newInstructions[z];

            ListPool<CodeInstruction>.Pool.Return(newInstructions);
        }
    }
}