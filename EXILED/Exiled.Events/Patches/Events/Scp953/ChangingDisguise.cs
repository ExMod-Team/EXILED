// -----------------------------------------------------------------------
// <copyright file="ChangingDisguise.cs" company="ExMod Team">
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

    using PlayerRoles.PlayableScps.Scp953;
    using PlayerRoles.PlayableScps.Scp953.Disguises;

    using static HarmonyLib.AccessTools;

    /// <summary>
    /// Patches <see cref="Scp953PolymorphicAbility.ServerRequestDisguise"/> to raise <see cref="Handlers.Scp953.ChangingDisguise"/>.
    /// </summary>
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.ChangingDisguise))]
    [HarmonyPatch(typeof(Scp953PolymorphicAbility), nameof(Scp953PolymorphicAbility.ServerRequestDisguise))]
    internal static class ChangingDisguise
    {
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
        {
            List<CodeInstruction> newInstructions = ListPool<CodeInstruction>.Pool.Get(instructions);
            try
            {
                // Only a validated, voluntary request reads the cost. Forced changes bypass this block.
                int index = newInstructions.FindIndex(i => i.Calls(PropertyGetter(typeof(Scp953DisguiseBase), nameof(Scp953DisguiseBase.EssenceCost)))) - 1;
                if (index < 0 || !newInstructions[index].IsLdarg(1))
                    throw new InvalidOperationException("Could not find the SCP-953 disguise cost.");

                Label returnLabel = generator.DefineLabel();
                newInstructions[newInstructions.Count - 1].WithLabels(returnLabel);

                newInstructions.InsertRange(
                    index,
                    new[]
                    {
                        // if (!CanDisguise(this, disguise, clientRequestType)) return;
                        new CodeInstruction(OpCodes.Ldarg_0).MoveLabelsFrom(newInstructions[index]),
                        new(OpCodes.Ldarg_1),
                        new(OpCodes.Ldarg_3),
                        new(OpCodes.Call, Method(typeof(ChangingDisguise), nameof(CanDisguise))),
                        new(OpCodes.Brfalse, returnLabel),
                    });

                for (int z = 0; z < newInstructions.Count; z++)
                    yield return newInstructions[z];
            }
            finally
            {
                ListPool<CodeInstruction>.Pool.Return(newInstructions);
            }
        }

        private static bool CanDisguise(Scp953PolymorphicAbility ability, Scp953DisguiseBase disguise, ClientDisguiseRequestType? requestType)
        {
            ChangingDisguiseEventArgs ev = new(Player.Get(ability.Owner), ability._disguiseController.CurrentDisguise, disguise, requestType);
            Handlers.Scp953.OnChangingDisguise(ev);

            // Changing roles in a handler clears the ability's essence stat before the cost is paid.
            return ev.IsAllowed && ev.Scp953.IsValid;
        }
    }
}