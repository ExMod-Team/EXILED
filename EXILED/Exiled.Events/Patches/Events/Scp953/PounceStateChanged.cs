// -----------------------------------------------------------------------
// <copyright file="PounceStateChanged.cs" company="ExMod Team">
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
    /// Patches <see cref="Scp953PounceAbility.State"/> to raise <see cref="Handlers.Scp953.Pouncing"/> and <see cref="Handlers.Scp953.PounceStateChanged"/>.
    /// </summary>
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.Pouncing))]
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.PounceStateChanged))]
    [HarmonyPatch(typeof(Scp953PounceAbility), nameof(Scp953PounceAbility.State), MethodType.Setter)]
    internal static class PounceStateChanged
    {
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
        {
            List<CodeInstruction> newInstructions = ListPool<CodeInstruction>.Pool.Get(instructions);

            LocalBuilder previous = generator.DeclareLocal(typeof(Scp953PounceState));

            // if (_state == value) return;
            int index = newInstructions.FindIndex(i => i.LoadsField(Field(typeof(Scp953PounceAbility), nameof(Scp953PounceAbility._state)))) + 1;
            newInstructions.InsertRange(index, new CodeInstruction[]
            {
                // Scp953PounceState previous = _state;
                new(OpCodes.Dup),
                new(OpCodes.Stloc, previous),
            });

            // TriggerPos = CurPos;
            index = newInstructions.FindIndex(i => i.Calls(PropertySetter(typeof(Scp953PounceAbility), nameof(Scp953PounceAbility.TriggerPos)))) + 1;
            newInstructions.InsertRange(index, new CodeInstruction[]
            {
                // Handlers.Scp953.OnPouncing(new PouncingEventArgs(Player.Get(Owner)));
                new(OpCodes.Ldarg_0),
                new(OpCodes.Call, PropertyGetter(typeof(StandardSubroutine<Scp953Role>), nameof(StandardSubroutine<Scp953Role>.Owner))),
                new(OpCodes.Call, Method(typeof(Player), nameof(Player.Get), new[] { typeof(ReferenceHub) })),
                new(OpCodes.Newobj, GetDeclaredConstructors(typeof(PouncingEventArgs))[0]),
                new(OpCodes.Call, Method(typeof(Handlers.Scp953), nameof(Handlers.Scp953.OnPouncing))),
            });

            // ServerSendRpc(true);
            newInstructions.InsertRange(newInstructions.Count - 1, new CodeInstruction[]
            {
                // Handlers.Scp953.OnPounceStateChanged(new PounceStateChangedEventArgs(Player.Get(Owner), previous, value));
                new(OpCodes.Ldarg_0),
                new(OpCodes.Call, PropertyGetter(typeof(StandardSubroutine<Scp953Role>), nameof(StandardSubroutine<Scp953Role>.Owner))),
                new(OpCodes.Call, Method(typeof(Player), nameof(Player.Get), new[] { typeof(ReferenceHub) })),
                new(OpCodes.Ldloc, previous),
                new(OpCodes.Ldarg_1),
                new(OpCodes.Newobj, GetDeclaredConstructors(typeof(PounceStateChangedEventArgs))[0]),
                new(OpCodes.Call, Method(typeof(Handlers.Scp953), nameof(Handlers.Scp953.OnPounceStateChanged))),
            });

            for (int z = 0; z < newInstructions.Count; z++)
                yield return newInstructions[z];

            ListPool<CodeInstruction>.Pool.Return(newInstructions);
        }
    }
}