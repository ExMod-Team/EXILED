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
    /// <see cref="CassieScpTerminationAnnouncement.OnStartedPlaying()" />.
    /// Adds the <see cref="Map.AnnouncingScpTermination" /> event.
    /// </summary>
    [EventPatch(typeof(Map), nameof(Map.AnnouncingScpTermination))]
    [HarmonyPatch(typeof(CassieScpTerminationAnnouncement), nameof(CassieScpTerminationAnnouncement.OnStartedPlaying))]
    internal static class AnnouncingScpTermination
    {
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
        {
            List<CodeInstruction> newInstructions = ListPool<CodeInstruction>.Pool.Get(instructions);

            Label continueLabel = generator.DefineLabel();

            LocalBuilder cause = generator.DeclareLocal(typeof(string));

            // Replace "this._announcementTts" with "cause"
            int offset = -1;
            int index = newInstructions.FindIndex(i => i.LoadsField(Field(typeof(CassieScpTerminationAnnouncement), nameof(CassieScpTerminationAnnouncement._announcementTts)))) + offset;

            newInstructions.RemoveRange(index, 2);
            newInstructions.Insert(index, new CodeInstruction(OpCodes.Ldloc_S, cause));

            // string cause = RaiseEvents(this);
            //
            // if (cause == null)
            //     return;
            newInstructions.InsertRange(
                0,
                new CodeInstruction[]
                {
                    new CodeInstruction(OpCodes.Ldarg_0).MoveLabelsFrom(newInstructions[0]),
                    new(OpCodes.Call, Method(typeof(AnnouncingScpTermination), nameof(RaiseEvents))),
                    new(OpCodes.Stloc_S, cause),
                    new(OpCodes.Ldloc_S, cause),
                    new(OpCodes.Brtrue_S, continueLabel),
                    new(OpCodes.Ret),
                    new CodeInstruction(OpCodes.Nop).WithLabels(continueLabel),
                });

            for (int z = 0; z < newInstructions.Count; z++)
                yield return newInstructions[z];

            ListPool<CodeInstruction>.Pool.Return(newInstructions);
        }

        /// <summary>
        /// Raises <see cref="Map.AnnouncingScpTermination"/> for each victim, before the game builds the announcement from them.
        /// A denied victim is removed from the announcement. Each handler sees the termination cause the previous one set.
        /// </summary>
        /// <param name="announcement">The announcement.</param>
        /// <returns>The termination cause to announce, or <see langword="null"/> if every victim was denied.</returns>
        private static string RaiseEvents(CassieScpTerminationAnnouncement announcement)
        {
            string cause = announcement._announcementTts;

            // Victims is _victims itself, so walk it by index: a denied victim is removed from it.
            for (int i = 0; i < announcement._victims.Count; i++)
            {
                AnnouncingScpTerminationEventArgs ev = new(Player.Get(announcement._victims[i]), cause);
                Map.OnAnnouncingScpTermination(ev);

                cause = ev.TerminationCause;

                if (!ev.IsAllowed)
                    announcement._victims.RemoveAt(i--);
            }

            return announcement._victims.Count == 0 ? null : cause ?? string.Empty;
        }
    }
}