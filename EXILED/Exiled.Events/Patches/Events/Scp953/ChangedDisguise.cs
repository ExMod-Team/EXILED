// -----------------------------------------------------------------------
// <copyright file="ChangedDisguise.cs" company="ExMod Team">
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
    using PlayerRoles.PlayableScps.Scp953.Disguises;
    using PlayerRoles.Subroutines;

    using static HarmonyLib.AccessTools;

    /// <summary>
    /// Patches <see cref="Scp953DisguiseController.UpdateQueue"/> to raise <see cref="Handlers.Scp953.ChangedDisguise"/>.
    /// </summary>
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.ChangedDisguise))]
    [HarmonyPatch(typeof(Scp953DisguiseController), nameof(Scp953DisguiseController.UpdateQueue))]
    internal static class ChangedDisguise
    {
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
        {
            List<CodeInstruction> newInstructions = ListPool<CodeInstruction>.Pool.Get(instructions);

            // CurrentDisguise = _queuedDisguise;
            int index = newInstructions.FindIndex(i => i.Calls(PropertySetter(typeof(Scp953DisguiseController), nameof(Scp953DisguiseController.CurrentDisguise))));
            LocalBuilder previous = generator.DeclareLocal(typeof(Scp953DisguiseBase));
            Label returnLabel = generator.DefineLabel();
            newInstructions[newInstructions.Count - 1].WithLabels(returnLabel);

            newInstructions.InsertRange(index, new CodeInstruction[]
            {
                // Scp953DisguiseBase previous = CurrentDisguise;
                new(OpCodes.Ldarg_0),
                new(OpCodes.Call, PropertyGetter(typeof(Scp953DisguiseController), nameof(Scp953DisguiseController.CurrentDisguise))),
                new(OpCodes.Stloc, previous),
            });

            newInstructions.InsertRange(newInstructions.Count - 1, new CodeInstruction[]
            {
                // if (previous == CurrentDisguise) return;
                new(OpCodes.Ldloc, previous),
                new(OpCodes.Ldarg_0),
                new(OpCodes.Call, PropertyGetter(typeof(Scp953DisguiseController), nameof(Scp953DisguiseController.CurrentDisguise))),
                new(OpCodes.Beq, returnLabel),

                // Player.Get(Owner)
                new(OpCodes.Ldarg_0),
                new(OpCodes.Call, PropertyGetter(typeof(StandardSubroutine<Scp953Role>), nameof(StandardSubroutine<Scp953Role>.Owner))),
                new(OpCodes.Call, Method(typeof(Player), nameof(Player.Get), new[] { typeof(ReferenceHub) })),

                // previous, CurrentDisguise
                new(OpCodes.Ldloc, previous),
                new(OpCodes.Ldarg_0),
                new(OpCodes.Call, PropertyGetter(typeof(Scp953DisguiseController), nameof(Scp953DisguiseController.CurrentDisguise))),

                // ChangedDisguiseEventArgs ev = new(player, previous, CurrentDisguise);
                new(OpCodes.Newobj, GetDeclaredConstructors(typeof(ChangedDisguiseEventArgs))[0]),

                // Handlers.Scp953.OnChangedDisguise(ev);
                new(OpCodes.Call, Method(typeof(Handlers.Scp953), nameof(Handlers.Scp953.OnChangedDisguise))),
            });

            for (int z = 0; z < newInstructions.Count; z++)
                yield return newInstructions[z];

            ListPool<CodeInstruction>.Pool.Return(newInstructions);
        }
    }
}