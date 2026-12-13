// -----------------------------------------------------------------------
// <copyright file="SearchingPickupEvent.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Events.Player
{
    using System.Collections.Generic;
    using System.Reflection.Emit;

    using Exiled.API.Features;
    using Exiled.API.Features.Pools;
    using Exiled.Events.Attributes;
    using Exiled.Events.EventArgs.Player;

    using HarmonyLib;

    using InventorySystem.Items.Pickups;
    using InventorySystem.Searching;

    using static HarmonyLib.AccessTools;

    /// <summary>
    /// Patches <see cref="SearchCoordinator.ReceiveRequestUnsafe" />.
    /// Adds the <see cref="Handlers.Player.SearchingPickup" /> event.
    /// </summary>
    [EventPatch(typeof(Handlers.Player), nameof(Handlers.Player.SearchingPickup))]
    [HarmonyPatch(typeof(SearchCoordinator), nameof(SearchCoordinator.ReceiveRequestUnsafe))]
    internal static class SearchingPickupEvent
    {
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
        {
            List<CodeInstruction> newInstructions = ListPool<CodeInstruction>.Pool.Get(instructions);

            Label retLabel = generator.DefineLabel();
            Label skipLabel = generator.DefineLabel();

            LocalBuilder ev = generator.DeclareLocal(typeof(SearchingPickupEventArgs));

            int offset = 1;
            int index = newInstructions.FindIndex(instruction => instruction.opcode == OpCodes.Brtrue_S) + offset;

            newInstructions[index].labels.Add(retLabel);

            // session = request.Body; (insert after it, so ev.SearchSession is not overwritten by the game)
            offset = 2;
            index = newInstructions.FindIndex(instruction => instruction.Calls(PropertyGetter(typeof(SearchRequest), nameof(SearchRequest.Body)))) + offset;

            List<Label> logicLabels = newInstructions[index].ExtractLabels();
            newInstructions[index].labels.Add(skipLabel);

            newInstructions.InsertRange(
                index,
                new[]
                {
                    // if (request.Target is not ItemPickupBase)
                    //    skip
                    new CodeInstruction(OpCodes.Ldloca_S, 0).WithLabels(logicLabels),
                    new(OpCodes.Callvirt, PropertyGetter(typeof(SearchRequest), nameof(SearchRequest.Target))),
                    new(OpCodes.Isinst, typeof(ItemPickupBase)),
                    new(OpCodes.Brfalse_S, skipLabel),

                    // Player.Get(Hub)
                    new(OpCodes.Ldarg_0),
                    new(OpCodes.Callvirt, PropertyGetter(typeof(SearchCoordinator), nameof(SearchCoordinator.Hub))),
                    new(OpCodes.Call, Method(typeof(Player), nameof(Player.Get), new[] { typeof(ReferenceHub) })),

                    // request.Target
                    new(OpCodes.Ldloca_S, 0),
                    new(OpCodes.Callvirt, PropertyGetter(typeof(SearchRequest), nameof(SearchRequest.Target))),

                    // request.Body
                    new(OpCodes.Ldloca_S, 0),
                    new(OpCodes.Callvirt, PropertyGetter(typeof(SearchRequest), nameof(SearchRequest.Body))),

                    // completor
                    new(OpCodes.Ldarg_2),
                    new(OpCodes.Ldind_Ref),

                    // request.Target.SearchTimeForPlayer(Hub)
                    new(OpCodes.Ldloca_S, 0),
                    new(OpCodes.Callvirt, PropertyGetter(typeof(SearchRequest), nameof(SearchRequest.Target))),
                    new(OpCodes.Ldarg_0),
                    new(OpCodes.Callvirt, PropertyGetter(typeof(SearchCoordinator), nameof(SearchCoordinator.Hub))),
                    new(OpCodes.Callvirt, Method(typeof(ItemPickupBase), nameof(ItemPickupBase.SearchTimeForPlayer))),

                    // SearchingPickupEventArgs ev = new(Player, ItemPickupBase, SearchSession, SearchCompletor, float);
                    new(OpCodes.Newobj, GetDeclaredConstructors(typeof(SearchingPickupEventArgs))[0]),
                    new(OpCodes.Dup),
                    new(OpCodes.Dup),
                    new(OpCodes.Stloc_S, ev.LocalIndex),

                    // Handlers.Player.OnSearchPickupRequest(ev)
                    new(OpCodes.Call, Method(typeof(Handlers.Player), nameof(Handlers.Player.OnSearchPickupRequest))),

                    // if (ev.IsAllowed)
                    // {
                    //      session = null;
                    //      completor = null;
                    //      return true;
                    // }
                    new(OpCodes.Callvirt, PropertyGetter(typeof(SearchingPickupEventArgs), nameof(SearchingPickupEventArgs.IsAllowed))),
                    new(OpCodes.Brfalse_S, retLabel),

                    // completor = ev.SearchCompletor
                    new(OpCodes.Ldarg_2),
                    new(OpCodes.Ldloc_S, ev.LocalIndex),
                    new(OpCodes.Callvirt, PropertyGetter(typeof(SearchingPickupEventArgs), nameof(SearchingPickupEventArgs.SearchCompletor))),
                    new(OpCodes.Stind_Ref),

                    // session = ev.SearchSession
                    new(OpCodes.Ldloc_S, ev.LocalIndex),
                    new(OpCodes.Callvirt, PropertyGetter(typeof(SearchingPickupEventArgs), nameof(SearchingPickupEventArgs.SearchSession))),
                    new(OpCodes.Stloc_1),
                });

            offset = -5;
            index = newInstructions.FindIndex(i => i.opcode == OpCodes.Stloc_S && i.operand is LocalBuilder { LocalIndex: 4 }) + offset;

            // replace "request.Target.SearchTimeForPlayer(this.Hub);" with ev.SearchTime
            // remove base-game SearchTime setter
            newInstructions.RemoveRange(index, 5);

            newInstructions.InsertRange(
                index,
                new[]
                {
                    // num3 = SafeGetTime(ev, this);
                    new CodeInstruction(OpCodes.Ldloc_S, ev.LocalIndex),
                    new(OpCodes.Ldarg_0),
                    new(OpCodes.Call, Method(typeof(SearchingPickupEvent), nameof(SafeGetTime))),
                });

            for (int z = 0; z < newInstructions.Count; z++)
                yield return newInstructions[z];

            ListPool<CodeInstruction>.Pool.Return(newInstructions);
        }

        private static float SafeGetTime(SearchingPickupEventArgs ev, SearchCoordinator coordinator)
        {
            if (ev != null)
                return ev.SearchTime;

            return coordinator.SessionPipe.Request.Target.SearchTimeForPlayer(coordinator.Hub);
        }
    }
}