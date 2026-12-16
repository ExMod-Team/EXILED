// -----------------------------------------------------------------------
// <copyright file="ChangedDisguise.cs" company="ExMod Team">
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

    using Mirror;

    using PlayerRoles.PlayableScps.Scp953;
    using PlayerRoles.PlayableScps.Scp953.Disguises;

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
            try
            {
                int index = newInstructions.FindIndex(i => i.Calls(PropertySetter(typeof(Scp953DisguiseController), nameof(Scp953DisguiseController.CurrentDisguise))));
                if (index < 0)
                    throw new InvalidOperationException("Could not find the SCP-953 disguise assignment.");

                LocalBuilder previous = generator.DeclareLocal(typeof(Scp953DisguiseBase));

                // Save the previous form just before the setter consumes its arguments.
                newInstructions.InsertRange(
                    index,
                    new CodeInstruction[]
                    {
                        new(OpCodes.Ldarg_0),
                        new(OpCodes.Call, PropertyGetter(typeof(Scp953DisguiseController), nameof(Scp953DisguiseController.CurrentDisguise))),
                        new(OpCodes.Stloc, previous),
                    });

                // Notify plugins after the queue and identity override have been cleared.
                newInstructions.InsertRange(
                    newInstructions.Count - 1,
                    new CodeInstruction[]
                    {
                        new(OpCodes.Ldarg_0),
                        new(OpCodes.Ldloc, previous),
                        new(OpCodes.Call, Method(typeof(ChangedDisguise), nameof(OnChangedDisguise))),
                    });

                for (int z = 0; z < newInstructions.Count; z++)
                    yield return newInstructions[z];
            }
            finally
            {
                ListPool<CodeInstruction>.Pool.Return(newInstructions);
            }
        }

        private static void OnChangedDisguise(Scp953DisguiseController controller, Scp953DisguiseBase previous)
        {
            if (!NetworkServer.active || controller.Role.Pooled || previous == controller.CurrentDisguise)
                return;

            Handlers.Scp953.OnChangedDisguise(new ChangedDisguiseEventArgs(Player.Get(controller.Owner), previous, controller.CurrentDisguise));
        }
    }
}