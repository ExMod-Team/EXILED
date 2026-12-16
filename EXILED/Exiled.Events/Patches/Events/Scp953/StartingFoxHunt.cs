// -----------------------------------------------------------------------
// <copyright file="StartingFoxHunt.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Events.Scp953
{
    using System;
    using System.Collections.Generic;
    using System.Reflection.Emit;

    using Exiled.API.Features;
    using Exiled.API.Features.Pools;
    using Exiled.Events.Attributes;
    using Exiled.Events.EventArgs.Scp953;

    using HarmonyLib;

    using PlayerRoles;
    using PlayerRoles.PlayableScps.Scp953;

    using static HarmonyLib.AccessTools;

    /// <summary>
    /// Patches <see cref="Scp953FoxHuntAbility.ServerProcessCmd"/> to raise <see cref="Handlers.Scp953.StartingFoxHunt"/>.
    /// </summary>
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.StartingFoxHunt))]
    [HarmonyPatch(typeof(Scp953FoxHuntAbility), nameof(Scp953FoxHuntAbility.ServerProcessCmd))]
    internal static class StartingFoxHunt
    {
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
        {
            List<CodeInstruction> newInstructions = ListPool<CodeInstruction>.Pool.Get(instructions);
            try
            {
                // Reuse the game's validated target state immediately before IsHunting.TargetState = value.
                int index = newInstructions.FindIndex(i => i.Calls(PropertySetter(typeof(SmoothBoolean), nameof(SmoothBoolean.TargetState)))) - 3;
                if (index < 0 || !newInstructions[index].IsLdarg(0) || !newInstructions[index + 2].IsLdloc())
                    throw new InvalidOperationException("Could not find the SCP-953 Fox Hunt toggle.");

                CodeInstruction assignment = newInstructions[index];
                Label setState = generator.DefineLabel();
                Label returnLabel = generator.DefineLabel();
                newInstructions[newInstructions.Count - 1].WithLabels(returnLabel);

                newInstructions.InsertRange(
                    index,
                    new[]
                    {
                        // if (value && !CanStartHunt(this)) return;
                        newInstructions[index + 2].Clone().MoveLabelsFrom(assignment),
                        new(OpCodes.Brfalse, setState),
                        new(OpCodes.Ldarg_0),
                        new(OpCodes.Call, Method(typeof(StartingFoxHunt), nameof(CanStartHunt))),
                        new(OpCodes.Brfalse, returnLabel),
                    });
                assignment.WithLabels(setState);

                for (int z = 0; z < newInstructions.Count; z++)
                    yield return newInstructions[z];
            }
            finally
            {
                ListPool<CodeInstruction>.Pool.Return(newInstructions);
            }
        }

        private static bool CanStartHunt(Scp953FoxHuntAbility ability)
        {
            StartingFoxHuntEventArgs ev = new(Player.Get(ability.Owner));
            Handlers.Scp953.OnStartingFoxHunt(ev);
            return ev.IsAllowed && ev.Scp953 is { IsValid: true };
        }
    }
}