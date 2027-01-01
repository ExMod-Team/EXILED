// -----------------------------------------------------------------------
// <copyright file="AnnouncingScpTermination.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Events.Map
{
    using System.Collections.Generic;
    using System.Reflection.Emit;

    using Exiled.API.Features.Pools;

    using Exiled.Events.Attributes;
    using Exiled.Events.EventArgs.Map;

    using global::Cassie;

    using HarmonyLib;

    using static HarmonyLib.AccessTools;

    using Map = Handlers.Map;
    using Player = API.Features.Player;

    /// <summary>
    /// Patches
    /// <see cref="CassieScpTerminationAnnouncement.AnnounceScpTermination(ReferenceHub, PlayerStatsSystem.DamageHandlerBase)" />.
    /// Adds the <see cref="Map.AnnouncingScpTermination" /> event.
    /// </summary>
    [EventPatch(typeof(Map), nameof(Map.AnnouncingScpTermination))]
    [HarmonyPatch(typeof(CassieScpTerminationAnnouncement), nameof(CassieScpTerminationAnnouncement.AnnounceScpTermination))]
    internal static class AnnouncingScpTermination
    {
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
        {
            List<CodeInstruction> newInstructions = ListPool<CodeInstruction>.Pool.Get(instructions);

            Label continueLabel = generator.DefineLabel();

            LocalBuilder ev = generator.DeclareLocal(typeof(AnnouncingScpTerminationEventArgs));

            // Before the game looks for a queued announcement to add the victim to
            int index = newInstructions.FindIndex(i => i.Calls(PropertyGetter(typeof(CassieAnnouncementDispatcher), nameof(CassieAnnouncementDispatcher.AllAnnouncementsPreview))));

            newInstructions.InsertRange(
                index,
                new CodeInstruction[]
                {
                    // AnnouncingScpTerminationEventArgs ev = new(Player.Get(scp), announcement);
                    new CodeInstruction(OpCodes.Ldarg_0).MoveLabelsFrom(newInstructions[index]),
                    new(OpCodes.Call, Method(typeof(Player), nameof(Player.Get), new[] { typeof(ReferenceHub) })),
                    new(OpCodes.Ldloc_0),
                    new(OpCodes.Newobj, GetDeclaredConstructors(typeof(AnnouncingScpTerminationEventArgs))[0]),
                    new(OpCodes.Dup),
                    new(OpCodes.Dup),
                    new(OpCodes.Stloc_S, ev),

                    // Map.OnAnnouncingScpTermination(ev);
                    new(OpCodes.Call, Method(typeof(Map), nameof(Map.OnAnnouncingScpTermination))),

                    // if (!ev.IsAllowed)
                    //     return;
                    new(OpCodes.Callvirt, PropertyGetter(typeof(AnnouncingScpTerminationEventArgs), nameof(AnnouncingScpTerminationEventArgs.IsAllowed))),
                    new(OpCodes.Brtrue_S, continueLabel),
                    new(OpCodes.Ret),

                    // announcement = ev.TerminationCause;
                    new CodeInstruction(OpCodes.Ldloc_S, ev).WithLabels(continueLabel),
                    new(OpCodes.Callvirt, PropertyGetter(typeof(AnnouncingScpTerminationEventArgs), nameof(AnnouncingScpTerminationEventArgs.TerminationCause))),
                    new(OpCodes.Stloc_0),
                });

            for (int z = 0; z < newInstructions.Count; z++)
                yield return newInstructions[z];

            ListPool<CodeInstruction>.Pool.Return(newInstructions);
        }
    }
}