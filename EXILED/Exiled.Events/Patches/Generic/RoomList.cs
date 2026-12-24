// -----------------------------------------------------------------------
// <copyright file="RoomList.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Generic
{
#pragma warning disable SA1313
#pragma warning disable SA1402
    using System.Collections.Generic;
    using System.Reflection.Emit;

    using Exiled.API.Features;

    using Exiled.API.Features.Pools;

    using HarmonyLib;

    using MapGeneration;

    using static HarmonyLib.AccessTools;

    /// <summary>
    /// Patches <see cref="RoomIdentifier.Awake"/>.
    /// </summary>
    [HarmonyPatch(typeof(RoomIdentifier), nameof(RoomIdentifier.RegisterCoords))]
    internal class RoomList
    {
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> codeInstructions)
        {
            List<CodeInstruction> newInstructions = ListPool<CodeInstruction>.Pool.Get(codeInstructions);

            // Initialize(this);
            newInstructions.InsertRange(
                0,
                new CodeInstruction[]
                {
                    new(OpCodes.Ldarg_0),
                    new(OpCodes.Callvirt, Method(typeof(RoomList), nameof(Initialize))),
                });

            for (int z = 0; z < newInstructions.Count; z++)
                yield return newInstructions[z];

            ListPool<CodeInstruction>.Pool.Return(newInstructions);
        }

        private static void Initialize(RoomIdentifier roomIdentifier)
        {
            if (roomIdentifier.Zone is FacilityZone.Surface)
            {
                if (roomIdentifier.Name is RoomName.SzExterior)
                {
                    foreach (RoomIdentifier subIdentifier in roomIdentifier.gameObject.GetComponentsInChildren<RoomIdentifier>())
                    {
                        if (roomIdentifier == subIdentifier)
                            continue;

                        Room.Get(subIdentifier);
                    }

                    Room.Get(roomIdentifier);
                }

                return;
            }

            Room.Get(roomIdentifier);
        }
    }

    /// <summary>
    /// Patches <see cref="RoomIdentifier.OnDestroy"/>.
    /// </summary>
    [HarmonyPatch(typeof(RoomIdentifier), nameof(RoomIdentifier.OnDestroy))]
    internal class RoomListRemove
    {
        private static void Postfix(RoomIdentifier __instance)
        {
            if (!Room.RoomIdentifierToRoom.TryGetValue(__instance, out Room room))
            {
                return;
            }

            room.WindowsValue.ForEach(window => Window.BreakableGlassToWindow.Remove(window.Base));

            room.WindowsValue.Clear();
            room.DoorsValue.Clear();
            room.CamerasValue.Clear();
            room.SpeakersValue.Clear();
            room.LightControllersValue.Clear();
            room.NearestRoomsValue.Clear();

            Room.RoomIdentifierToRoom.Remove(__instance);
        }
    }
}