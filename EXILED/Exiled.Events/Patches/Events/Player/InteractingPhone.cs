// -----------------------------------------------------------------------
// <copyright file="InteractingPhone.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Events.Player
{
    using System.Collections.Generic;
    using System.Reflection.Emit;

    using Exiled.API.Features;
    using Exiled.API.Features.Pools;
    using Exiled.Events.Attributes;
    using Exiled.Events.EventArgs.Player;

    using HarmonyLib;

    using PlayerRoles.Voice.LandlinePhones;

    using static HarmonyLib.AccessTools;

    /// <summary>
    /// Patches <see cref="LandlinePhone.ServerInteract(ReferenceHub, byte)"/>.
    /// Adds the <see cref="Handlers.Player.InteractingPhone"/> event.
    /// </summary>
    [EventPatch(typeof(Handlers.Player), nameof(Handlers.Player.InteractingPhone))]
    [HarmonyPatch(typeof(LandlinePhone), nameof(LandlinePhone.ServerInteract))]
    internal static class InteractingPhone
    {
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
        {
            List<CodeInstruction> newInstructions = ListPool<CodeInstruction>.Pool.Get(instructions);

            Label returnLabel = generator.DefineLabel();

            newInstructions[newInstructions.Count - 1].labels.Add(returnLabel);

            newInstructions.InsertRange(
                0,
                new CodeInstruction[]
                {
                    // Player.Get(ply)
                    new CodeInstruction(OpCodes.Ldarg_1).MoveLabelsFrom(newInstructions[0]),
                    new(OpCodes.Call, Method(typeof(Player), nameof(Player.Get), new[] { typeof(ReferenceHub) })),

                    // Phone.Get(this)
                    new(OpCodes.Ldarg_0),
                    new(OpCodes.Call, Method(typeof(Phone), nameof(Phone.Get), new[] { typeof(LandlinePhone) })),

                    // colliderId
                    new(OpCodes.Ldarg_2),

                    // true
                    new(OpCodes.Ldc_I4_1),

                    // InteractingPhoneEventArgs ev = new(Player, Phone, byte, bool)
                    new(OpCodes.Newobj, Constructor(typeof(InteractingPhoneEventArgs), new[] { typeof(Player), typeof(Phone), typeof(byte), typeof(bool) })),
                    new(OpCodes.Dup),

                    // Handlers.Player.OnInteractingPhone(ev)
                    new(OpCodes.Call, Method(typeof(Handlers.Player), nameof(Handlers.Player.OnInteractingPhone))),

                    // if (!ev.IsAllowed)
                    //     return;
                    new(OpCodes.Callvirt, PropertyGetter(typeof(InteractingPhoneEventArgs), nameof(InteractingPhoneEventArgs.IsAllowed))),
                    new(OpCodes.Brfalse, returnLabel),
                });

            for (int z = 0; z < newInstructions.Count; z++)
                yield return newInstructions[z];

            ListPool<CodeInstruction>.Pool.Return(newInstructions);
        }
    }
}