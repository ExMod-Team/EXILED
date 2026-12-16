// -----------------------------------------------------------------------
// <copyright file="PounceStateChanged.cs" company="ExMod Team">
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

    using PlayerRoles;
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
            try
            {
                int index = newInstructions.FindIndex(i => i.LoadsField(Field(typeof(Scp953PounceAbility), nameof(Scp953PounceAbility._state))));
                int trigger = newInstructions.FindIndex(i => i.Calls(PropertySetter(typeof(Scp953PounceAbility), nameof(Scp953PounceAbility.TriggerPos))));
                if (index < 0 || trigger <= index)
                    throw new InvalidOperationException("Could not find the SCP-953 pounce state comparison or launch branch.");

                LocalBuilder previous = generator.DeclareLocal(typeof(Scp953PounceState));
                Label returnLabel = generator.DefineLabel();
                newInstructions[newInstructions.Count - 1].WithLabels(returnLabel);

                // The setter records TriggerPos only when entering Triggered, before it changes State.
                newInstructions.InsertRange(
                    trigger + 1,
                    new CodeInstruction[]
                    {
                        new(OpCodes.Ldarg_0),
                        new(OpCodes.Call, Method(typeof(PounceStateChanged), nameof(OnPouncing))),
                    });

                // Reuse the old value loaded by the setter's equality check.
                newInstructions.InsertRange(
                    index + 1,
                    new CodeInstruction[]
                    {
                        new(OpCodes.Dup),
                        new(OpCodes.Stloc, previous),
                    });

                // The native OnStateChanged callback runs before the assignment. Wait for the server RPC.
                newInstructions.InsertRange(
                    newInstructions.Count - 1,
                    new CodeInstruction[]
                    {
                        // if (Role.Pooled) return;
                        new(OpCodes.Ldarg_0),
                        new(OpCodes.Call, PropertyGetter(typeof(SubroutineBase), nameof(SubroutineBase.Role))),
                        new(OpCodes.Callvirt, PropertyGetter(typeof(PlayerRoleBase), nameof(PlayerRoleBase.Pooled))),
                        new(OpCodes.Brtrue, returnLabel),

                        // Scp953.OnPounceStateChanged(new PounceStateChangedEventArgs(Player.Get(Owner), previous, value));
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
            }
            finally
            {
                ListPool<CodeInstruction>.Pool.Return(newInstructions);
            }
        }

        private static void OnPouncing(Scp953PounceAbility ability)
        {
            if (NetworkServer.active && Handlers.Scp953.Pouncing.Patched)
                Handlers.Scp953.OnPouncing(new PouncingEventArgs(Player.Get(ability.Owner)));
        }
    }
}