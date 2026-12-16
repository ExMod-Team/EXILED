// -----------------------------------------------------------------------
// <copyright file="StartingFoxHunt.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Events.Scp953
{
    using System.Collections.Generic;
    using System.Reflection.Emit;

    using Exiled.API.Features;
    using Exiled.API.Features.Pools;
    using Exiled.Events.Attributes;
    using Exiled.Events.EventArgs.Scp953;

    using HarmonyLib;

    using PlayerRoles;
    using PlayerRoles.PlayableScps.Scp953;
    using PlayerRoles.Subroutines;

    using static HarmonyLib.AccessTools;

    using ExiledScp953Role = API.Features.Roles.Scp953Role;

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

            LocalBuilder ev = generator.DeclareLocal(typeof(StartingFoxHuntEventArgs));

            // Cooldown.Trigger((double)Player.Get(Owner).Role.As<Scp953Role>().FoxHuntExitCooldown);
            int index = newInstructions.FindIndex(i => i.Calls(Method(typeof(AbilityCooldown), nameof(AbilityCooldown.Trigger)))) - 1;
            newInstructions.RemoveAt(index);
            newInstructions.InsertRange(index, new CodeInstruction[]
            {
                // Player.Get(Owner)
                new(OpCodes.Ldarg_0),
                new(OpCodes.Call, PropertyGetter(typeof(StandardSubroutine<Scp953Role>), nameof(StandardSubroutine<Scp953Role>.Owner))),
                new(OpCodes.Call, Method(typeof(Player), nameof(Player.Get), new[] { typeof(ReferenceHub) })),

                // (double)role.FoxHuntExitCooldown
                new(OpCodes.Callvirt, PropertyGetter(typeof(Player), nameof(Player.Role))),
                new(OpCodes.Castclass, typeof(ExiledScp953Role)),
                new(OpCodes.Callvirt, PropertyGetter(typeof(ExiledScp953Role), nameof(ExiledScp953Role.FoxHuntExitCooldown))),
                new(OpCodes.Conv_R8),
            });

            // IsHunting.TargetState = value;
            index = newInstructions.FindIndex(i => i.Calls(PropertySetter(typeof(SmoothBoolean), nameof(SmoothBoolean.TargetState)))) - 3;
            Label setState = generator.DefineLabel();
            Label returnLabel = generator.DefineLabel();

            newInstructions[newInstructions.Count - 1].WithLabels(returnLabel);
            CodeInstruction assignment = newInstructions[index];
            newInstructions.InsertRange(index, new[]
            {
                // if (!value) goto setState;
                newInstructions[index + 2].Clone().MoveLabelsFrom(assignment),
                new(OpCodes.Brfalse, setState),

                // Player.Get(Owner)
                new(OpCodes.Ldarg_0),
                new(OpCodes.Call, PropertyGetter(typeof(StandardSubroutine<Scp953Role>), nameof(StandardSubroutine<Scp953Role>.Owner))),
                new(OpCodes.Call, Method(typeof(Player), nameof(Player.Get), new[] { typeof(ReferenceHub) })),

                // StartingFoxHuntEventArgs ev = new(player, true);
                new(OpCodes.Ldc_I4_1),
                new(OpCodes.Newobj, GetDeclaredConstructors(typeof(StartingFoxHuntEventArgs))[0]),
                new(OpCodes.Dup),
                new(OpCodes.Stloc, ev),

                // Handlers.Scp953.OnStartingFoxHunt(ev);
                new(OpCodes.Dup),
                new(OpCodes.Call, Method(typeof(Handlers.Scp953), nameof(Handlers.Scp953.OnStartingFoxHunt))),

                // if (!ev.IsAllowed) return;
                new(OpCodes.Callvirt, PropertyGetter(typeof(StartingFoxHuntEventArgs), nameof(StartingFoxHuntEventArgs.IsAllowed))),
                new(OpCodes.Brfalse, returnLabel),

                // ev.Scp953.FoxHuntExitCooldown = ev.Cooldown;
                new(OpCodes.Ldloc, ev),
                new(OpCodes.Callvirt, PropertyGetter(typeof(StartingFoxHuntEventArgs), nameof(StartingFoxHuntEventArgs.Scp953))),
                new(OpCodes.Ldloc, ev),
                new(OpCodes.Callvirt, PropertyGetter(typeof(StartingFoxHuntEventArgs), nameof(StartingFoxHuntEventArgs.Cooldown))),
                new(OpCodes.Callvirt, PropertySetter(typeof(ExiledScp953Role), nameof(ExiledScp953Role.FoxHuntExitCooldown))),
            });
            assignment.WithLabels(setState);

            for (int z = 0; z < newInstructions.Count; z++)
                yield return newInstructions[z];

            ListPool<CodeInstruction>.Pool.Return(newInstructions);
        }
    }
}