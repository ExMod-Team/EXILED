// -----------------------------------------------------------------------
// <copyright file="ChangingDisguise.cs" company="ExMod Team">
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
    /// Patches <see cref="Scp953PolymorphicAbility.ServerRequestDisguise"/> to raise <see cref="Handlers.Scp953.ChangingDisguise"/>.
    /// </summary>
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.ChangingDisguise))]
    [HarmonyPatch(typeof(Scp953PolymorphicAbility), nameof(Scp953PolymorphicAbility.ServerRequestDisguise))]
    internal static class ChangingDisguise
    {
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
        {
            List<CodeInstruction> newInstructions = ListPool<CodeInstruction>.Pool.Get(instructions);

            // if (!CanChangeDisguise(disguise, out _)) return;
            int index = newInstructions.FindIndex(i => i.Calls(Method(typeof(Scp953PolymorphicAbility), nameof(Scp953PolymorphicAbility.CanChangeDisguise)))) - 3;
            LocalBuilder ev = generator.DeclareLocal(typeof(ChangingDisguiseEventArgs));
            Label returnLabel = generator.DefineLabel();
            newInstructions[newInstructions.Count - 1].WithLabels(returnLabel);

            newInstructions.InsertRange(index, new[]
            {
                // Player.Get(Owner)
                new CodeInstruction(OpCodes.Ldarg_0).MoveLabelsFrom(newInstructions[index]),
                new(OpCodes.Call, PropertyGetter(typeof(StandardSubroutine<Scp953Role>), nameof(StandardSubroutine<Scp953Role>.Owner))),
                new(OpCodes.Call, Method(typeof(Player), nameof(Player.Get), new[] { typeof(ReferenceHub) })),

                // _disguiseController.CurrentDisguise
                new(OpCodes.Ldarg_0),
                new(OpCodes.Ldfld, Field(typeof(Scp953PolymorphicAbility), nameof(Scp953PolymorphicAbility._disguiseController))),
                new(OpCodes.Callvirt, PropertyGetter(typeof(Scp953DisguiseController), nameof(Scp953DisguiseController.CurrentDisguise))),

                // disguise, clientRequestType, true
                new(OpCodes.Ldarg_1),
                new(OpCodes.Ldarg_3),
                new(OpCodes.Ldc_I4_1),

                // ChangingDisguiseEventArgs ev = new(player, currentDisguise, disguise, clientRequestType, true);
                new(OpCodes.Newobj, GetDeclaredConstructors(typeof(ChangingDisguiseEventArgs))[0]),
                new(OpCodes.Dup),
                new(OpCodes.Stloc, ev),

                // Handlers.Scp953.OnChangingDisguise(ev);
                new(OpCodes.Dup),
                new(OpCodes.Call, Method(typeof(Handlers.Scp953), nameof(Handlers.Scp953.OnChangingDisguise))),

                // if (!ev.IsAllowed) return;
                new(OpCodes.Callvirt, PropertyGetter(typeof(ChangingDisguiseEventArgs), nameof(ChangingDisguiseEventArgs.IsAllowed))),
                new(OpCodes.Brfalse, returnLabel),

                // disguise = ev.NewDisguise;
                new(OpCodes.Ldloc, ev),
                new(OpCodes.Callvirt, PropertyGetter(typeof(ChangingDisguiseEventArgs), nameof(ChangingDisguiseEventArgs.NewDisguise))),
                new(OpCodes.Starg_S, (byte)1),
            });

            for (int z = 0; z < newInstructions.Count; z++)
                yield return newInstructions[z];

            ListPool<CodeInstruction>.Pool.Return(newInstructions);
        }
    }
}