// -----------------------------------------------------------------------
// <copyright file="Focus.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Events.Scp939
{
    using System.Collections.Generic;
    using System.Reflection;
    using System.Reflection.Emit;

    using Exiled.API.Features.Pools;
    using Exiled.Events.Attributes;
    using Exiled.Events.EventArgs.Scp939;
    using Exiled.Events.Handlers;

    using HarmonyLib;

    using Mirror;

    using PlayerRoles.PlayableScps.Scp939;
    using PlayerRoles.Subroutines;

    using static HarmonyLib.AccessTools;

    /// <summary>
    /// Patches <see cref="KeySyncSubroutine{T}.ServerProcessCmd(NetworkReader)" />
    /// to add the <see cref="Scp939.ChangingFocus" /> event.
    /// </summary>
    /// <remarks>
    /// Since 15.0 <see cref="Scp939FocusKeySync" /> inherits this method, and the patched code is shared with every other
    /// <see cref="KeySyncSubroutine{T}" /> (such as SCP-953's abilities), so the event is only raised for <see cref="Scp939FocusKeySync" />.
    /// </remarks>
    [EventPatch(typeof(Scp939), nameof(Scp939.ChangingFocus))]
    [HarmonyPatch(typeof(KeySyncSubroutine<Scp939Role>), nameof(KeySyncSubroutine<Scp939Role>.ServerProcessCmd))]
    internal static class Focus
    {
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
        {
            List<CodeInstruction> newInstructions = ListPool<CodeInstruction>.Pool.Get(instructions);

            LocalBuilder state = generator.DeclareLocal(typeof(bool));

            Label ret = generator.DefineLabel();
            Label setState = generator.DefineLabel();

            // this.IsKeyHeld = reader.ReadBool();
            int offset = -3;
            int index = newInstructions.FindIndex(i => i.opcode == OpCodes.Callvirt && i.operand is MethodInfo { Name: "set_IsKeyHeld" }) + offset;

            // Remove the arguments of this.IsKeyHeld = reader.ReadBool() to load them again in InsertRange
            newInstructions.RemoveRange(index, 3);

            newInstructions.InsertRange(index, new[]
            {
                // bool state = reader.ReadBool();
                new CodeInstruction(OpCodes.Ldarg_1),
                new(OpCodes.Call, Method(typeof(NetworkReaderExtensions), nameof(NetworkReaderExtensions.ReadBool))),
                new(OpCodes.Stloc_S, state.LocalIndex),

                // if (this is not Scp939FocusKeySync) goto setState;
                new(OpCodes.Ldarg_0),
                new(OpCodes.Isinst, typeof(Scp939FocusKeySync)),
                new(OpCodes.Brfalse_S, setState),

                // this.Owner
                new(OpCodes.Ldarg_0),
                new(OpCodes.Call, PropertyGetter(typeof(StandardSubroutine<Scp939Role>), nameof(StandardSubroutine<Scp939Role>.Owner))),

                // state
                new(OpCodes.Ldloc_S, state.LocalIndex),

                // true
                new(OpCodes.Ldc_I4_1),

                // ChangingFocusEventArgs ev = new(referenceHub, state, isAllowed);
                new(OpCodes.Newobj, GetDeclaredConstructors(typeof(ChangingFocusEventArgs))[0]),
                new(OpCodes.Dup),

                // Scp939.OnChangingFocus(ev);
                new(OpCodes.Call, Method(typeof(Scp939), nameof(Scp939.OnChangingFocus))),

                // if (!ev.IsAllowed) return;
                new(OpCodes.Callvirt, PropertyGetter(typeof(ChangingFocusEventArgs), nameof(ChangingFocusEventArgs.IsAllowed))),
                new(OpCodes.Brfalse_S, ret),

                // this.IsKeyHeld = state;
                new CodeInstruction(OpCodes.Ldarg_0).WithLabels(setState),
                new(OpCodes.Ldloc_S, state.LocalIndex),
            });

            newInstructions[newInstructions.Count - 1].labels.Add(ret);

            for (int z = 0; z < newInstructions.Count; z++)
                yield return newInstructions[z];

            ListPool<CodeInstruction>.Pool.Return(newInstructions);
        }
    }
}