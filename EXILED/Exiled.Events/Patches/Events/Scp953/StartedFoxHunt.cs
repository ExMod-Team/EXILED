// -----------------------------------------------------------------------
// <copyright file="StartedFoxHunt.cs" company="ExMod Team">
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
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            List<CodeInstruction> newInstructions = ListPool<CodeInstruction>.Pool.Get(instructions);

            // ServerTriggerEffects();
            int index = newInstructions.FindIndex(i => i.Calls(Method(typeof(Scp953FoxHuntAbility), nameof(Scp953FoxHuntAbility.ServerTriggerEffects)))) + 1;

            newInstructions.InsertRange(index, new CodeInstruction[]
            {
                // Player.Get(Owner)
                new(OpCodes.Ldarg_0),
                new(OpCodes.Call, PropertyGetter(typeof(StandardSubroutine<Scp953Role>), nameof(StandardSubroutine<Scp953Role>.Owner))),
                new(OpCodes.Call, Method(typeof(Player), nameof(Player.Get), new[] { typeof(ReferenceHub) })),

                // StartedFoxHuntEventArgs ev = new(player);
                new(OpCodes.Newobj, GetDeclaredConstructors(typeof(StartedFoxHuntEventArgs))[0]),

                // Handlers.Scp953.OnStartedFoxHunt(ev);
                new(OpCodes.Call, Method(typeof(Handlers.Scp953), nameof(Handlers.Scp953.OnStartedFoxHunt))),
            });

            for (int z = 0; z < newInstructions.Count; z++)
                yield return newInstructions[z];

            ListPool<CodeInstruction>.Pool.Return(newInstructions);
        }
    }
}