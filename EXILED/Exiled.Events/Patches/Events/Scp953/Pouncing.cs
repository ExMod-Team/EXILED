// -----------------------------------------------------------------------
// <copyright file="Pouncing.cs" company="ExMod Team">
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
    using PlayerRoles.PlayableScps.Scp953.Modules;

    using static HarmonyLib.AccessTools;

    /// <summary>
    /// Patches <see cref="Scp953Motor.UpdateGrounded"/> to raise <see cref="Handlers.Scp953.Pouncing"/>.
    /// </summary>
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.Pouncing))]
    [HarmonyPatch(typeof(Scp953Motor), nameof(Scp953Motor.UpdateGrounded))]
    internal static class Pouncing
    {
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            List<CodeInstruction> newInstructions = ListPool<CodeInstruction>.Pool.Get(instructions);
            try
            {
                int index = newInstructions.FindIndex(i => i.Calls(PropertyGetter(typeof(Scp953Motor), nameof(Scp953Motor.WantsToPounce)))) + 1;
                if (index == 0 || (newInstructions[index].opcode != OpCodes.Brfalse && newInstructions[index].opcode != OpCodes.Brfalse_S))
                    throw new InvalidOperationException("Could not find the SCP-953 pounce launch branch.");

                // if (WantsToPounce && CanPounce(this)) { ... }
                // A denied launch follows the normal grounded movement path.
                newInstructions.InsertRange(
                    index + 1,
                    new[]
                    {
                        new CodeInstruction(OpCodes.Ldarg_0),
                        new(OpCodes.Call, Method(typeof(Pouncing), nameof(CanPounce))),
                        new(OpCodes.Brfalse, newInstructions[index].operand),
                    });

                for (int z = 0; z < newInstructions.Count; z++)
                    yield return newInstructions[z];
            }
            finally
            {
                ListPool<CodeInstruction>.Pool.Return(newInstructions);
            }
        }

        private static bool CanPounce(Scp953Motor motor)
        {
            if (!NetworkServer.active)
                return true;

            Scp953PounceAbility ability = motor._pounce;
            PouncingEventArgs ev = new(Player.Get(ability.Owner));
            Handlers.Scp953.OnPouncing(ev);
            if (ev.IsAllowed && ev.Scp953 is { IsValid: true })
                return true;

            if (!ability.Role.Pooled)
            {
                // Both the attack button and a jump request can launch a charged pounce.
                ability.PounceRequested = false;
                motor.JumpController.WantsToJump = false;
                ability.IsKeyHeld = false;
                ability.KeyHeldTime = 0f;
                ability.State = Scp953PounceState.None;
            }

            return false;
        }
    }
}