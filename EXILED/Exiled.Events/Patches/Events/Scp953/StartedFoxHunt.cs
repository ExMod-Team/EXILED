// -----------------------------------------------------------------------
// <copyright file="StartedFoxHunt.cs" company="ExMod Team">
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
    using PlayerRoles.Subroutines;

    using static HarmonyLib.AccessTools;

    /// <summary>
    /// Patches <see cref="Scp953FoxHuntAbility.OnHuntTransitionEnd"/> to raise <see cref="Handlers.Scp953.StartedFoxHunt"/>.
    /// </summary>
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.StartedFoxHunt))]
    [HarmonyPatch(typeof(Scp953FoxHuntAbility), nameof(Scp953FoxHuntAbility.OnHuntTransitionEnd))]
    internal static class StartedFoxHunt
    {
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
        {
            List<CodeInstruction> newInstructions = ListPool<CodeInstruction>.Pool.Get(instructions);
            try
            {
                int index = newInstructions.FindIndex(i => i.Calls(Method(typeof(Scp953FoxHuntAbility), nameof(Scp953FoxHuntAbility.ServerTriggerEffects))));
                if (index < 0)
                    throw new InvalidOperationException("Could not find the SCP-953 Fox Hunt effects.");

                Label returnLabel = generator.DefineLabel();
                newInstructions[newInstructions.Count - 1].WithLabels(returnLabel);

                // Only the server's completed entry transition calls ServerTriggerEffects.
                newInstructions.InsertRange(
                    index + 1,
                    new CodeInstruction[]
                    {
                        // if (Role.Pooled) return;
                        new(OpCodes.Ldarg_0),
                        new(OpCodes.Call, PropertyGetter(typeof(SubroutineBase), nameof(SubroutineBase.Role))),
                        new(OpCodes.Callvirt, PropertyGetter(typeof(PlayerRoleBase), nameof(PlayerRoleBase.Pooled))),
                        new(OpCodes.Brtrue, returnLabel),

                        // Scp953.OnStartedFoxHunt(new StartedFoxHuntEventArgs(Player.Get(Owner)));
                        new(OpCodes.Ldarg_0),
                        new(OpCodes.Call, PropertyGetter(typeof(StandardSubroutine<Scp953Role>), nameof(StandardSubroutine<Scp953Role>.Owner))),
                        new(OpCodes.Call, Method(typeof(Player), nameof(Player.Get), new[] { typeof(ReferenceHub) })),
                        new(OpCodes.Newobj, GetDeclaredConstructors(typeof(StartedFoxHuntEventArgs))[0]),
                        new(OpCodes.Call, Method(typeof(Handlers.Scp953), nameof(Handlers.Scp953.OnStartedFoxHunt))),
                    });

                for (int z = 0; z < newInstructions.Count; z++)
                    yield return newInstructions[z];
            }
            finally
            {
                ListPool<CodeInstruction>.Pool.Return(newInstructions);
            }
        }
    }
}