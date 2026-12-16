// -----------------------------------------------------------------------
// <copyright file="Bewitching.cs" company="ExMod Team">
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

    using static HarmonyLib.AccessTools;

    /// <summary>
    /// Patches <see cref="Scp953BewitchAbility.ServerActivateAbility"/> to raise <see cref="Handlers.Scp953.Bewitching"/> and <see cref="Handlers.Scp953.Bewitched"/>.
    /// </summary>
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.Bewitching))]
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.Bewitched))]
    [HarmonyPatch(typeof(Scp953BewitchAbility), nameof(Scp953BewitchAbility.ServerActivateAbility))]
    internal static class Bewitching
    {
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
        {
            List<CodeInstruction> newInstructions = ListPool<CodeInstruction>.Pool.Get(instructions);
            try
            {
                int index = newInstructions.FindIndex(i => i.LoadsField(Field(typeof(Scp953BewitchAbility), nameof(Scp953BewitchAbility._essence)))) - 1;
                if (index < 0 || !newInstructions[index].IsLdarg(0))
                    throw new InvalidOperationException("Could not find the SCP-953 Bewitch cost.");

                Label returnLabel = generator.DefineLabel();
                newInstructions[newInstructions.Count - 1].WithLabels(returnLabel);

                // After the server check, before spending essence, revealing or starting the cooldown.
                newInstructions.InsertRange(
                    index,
                    new[]
                    {
                        new CodeInstruction(OpCodes.Ldarg_0).MoveLabelsFrom(newInstructions[index]),
                        new(OpCodes.Call, Method(typeof(Bewitching), nameof(CanBewitch))),
                        new(OpCodes.Brfalse, returnLabel),
                    });

                // The server has finished applying effects and sending the jumpscare RPC.
                newInstructions.InsertRange(
                    newInstructions.Count - 1,
                    new CodeInstruction[]
                    {
                        new(OpCodes.Ldarg_0),
                        new(OpCodes.Call, Method(typeof(Bewitching), nameof(OnBewitched))),
                    });

                for (int z = 0; z < newInstructions.Count; z++)
                    yield return newInstructions[z];
            }
            finally
            {
                ListPool<CodeInstruction>.Pool.Return(newInstructions);
            }
        }

        private static bool CanBewitch(Scp953BewitchAbility ability)
        {
            BewitchingEventArgs ev = new(Player.Get(ability.Owner));
            Handlers.Scp953.OnBewitching(ev);
            if (ev.IsAllowed && ev.Scp953 is { IsValid: true })
                return true;

            // Consume the held input so a denial does not trigger again on every update.
            if (!ability.Role.Pooled)
            {
                ability.IsKeyHeld = false;
                ability.KeyHeldTime = 0f;
            }

            return false;
        }

        private static void OnBewitched(Scp953BewitchAbility ability)
        {
            if (!Handlers.Scp953.Bewitched.Patched || ability.Role.Pooled)
                return;

            // The owner receives the sound as well, but is not a target of the effects.
            List<Player> targets = new();
            foreach (ReferenceHub hub in ability._serverJumpscareSendFilter)
            {
                if (hub != ability.Owner && Player.TryGet(hub, out Player target))
                    targets.Add(target);
            }

            Handlers.Scp953.OnBewitched(new BewitchedEventArgs(Player.Get(ability.Owner), targets));
        }
    }
}