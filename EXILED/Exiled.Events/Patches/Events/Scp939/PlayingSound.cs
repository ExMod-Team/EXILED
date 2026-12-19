// -----------------------------------------------------------------------
// <copyright file="PlayingSound.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Events.Scp939
{
    using System.Collections.Generic;
    using System.Reflection.Emit;

    using Exiled.API.Features.Pools;
    using Exiled.Events.Attributes;
    using Exiled.Events.EventArgs.Scp939;
    using Exiled.Events.Handlers;

    using HarmonyLib;

    using Mirror;

    using PlayerRoles.PlayableScps.Scp939.Mimicry;
    using PlayerRoles.Subroutines;

    using static HarmonyLib.AccessTools;

    /// <summary>
    /// Patches <see cref="EnvironmentalMimicry.ServerProcessCmd(NetworkReader)" />
    /// to add the <see cref="Scp939.PlayingSound" /> event.
    /// </summary>
    [EventPatch(typeof(Scp939), nameof(Scp939.PlayingSound))]
    [HarmonyPatch(typeof(EnvironmentalMimicry), nameof(EnvironmentalMimicry.ServerProcessCmd))]
    internal static class PlayingSound
    {
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
        {
            List<CodeInstruction> newInstructions = ListPool<CodeInstruction>.Pool.Get(instructions);

            LocalBuilder option = generator.DeclareLocal(typeof(byte));
            LocalBuilder isReady = generator.DeclareLocal(typeof(bool));
            LocalBuilder ev = generator.DeclareLocal(typeof(PlayingSoundEventArgs));

            Label ret = generator.DefineLabel();

            // Replace both "this._activationCooldown" (the cooldown local and LabAPI's MimickingEnvironment argument) with "ev.Cooldown".
            // Done before the event block is inserted, as that block reads the field too.
            for (int i = newInstructions.Count - 1; i > 0; i--)
            {
                if (!newInstructions[i].LoadsField(Field(typeof(EnvironmentalMimicry), nameof(EnvironmentalMimicry._activationCooldown))))
                    continue;

                newInstructions[i - 1] = new CodeInstruction(OpCodes.Ldloc_S, ev.LocalIndex).MoveLabelsFrom(newInstructions[i - 1]);
                newInstructions[i] = new CodeInstruction(OpCodes.Callvirt, PropertyGetter(typeof(PlayingSoundEventArgs), nameof(PlayingSoundEventArgs.Cooldown)));
            }

            // Remove "if (!this.Cooldown.IsReady) return;" and "this._syncOption = reader.ReadByte();" (9 instructions):
            // the event decides whether the cooldown blocks the sound, and the option is read before it.
            int index = newInstructions.FindIndex(i => i.LoadsField(Field(typeof(EnvironmentalMimicry), nameof(EnvironmentalMimicry.Cooldown))));
            index--;
            List<Label> labels = newInstructions[index].ExtractLabels();
            newInstructions.RemoveRange(index, 9);

            newInstructions.InsertRange(index, new CodeInstruction[]
            {
                // byte option = reader.ReadByte();
                new CodeInstruction(OpCodes.Ldarg_1).WithLabels(labels),
                new(OpCodes.Callvirt, Method(typeof(NetworkReader), nameof(NetworkReader.ReadByte))),
                new(OpCodes.Stloc_S, option.LocalIndex),

                // if (option >= this.Sequences.Length) return;
                new(OpCodes.Ldloc_S, option.LocalIndex),
                new(OpCodes.Ldarg_0),
                new(OpCodes.Callvirt, PropertyGetter(typeof(EnvironmentalMimicry), nameof(EnvironmentalMimicry.Sequences))),
                new(OpCodes.Ldlen),
                new(OpCodes.Conv_I4),
                new(OpCodes.Bge, ret),

                // Player::Get(Owner)
                new(OpCodes.Ldarg_0),
                new(OpCodes.Callvirt, PropertyGetter(typeof(EnvironmentalMimicry), nameof(EnvironmentalMimicry.Owner))),
                new(OpCodes.Call, Method(typeof(API.Features.Player), nameof(API.Features.Player.Get), new[] { typeof(ReferenceHub) })),

                // Sequences[option]
                new(OpCodes.Ldarg_0),
                new(OpCodes.Callvirt, PropertyGetter(typeof(EnvironmentalMimicry), nameof(EnvironmentalMimicry.Sequences))),
                new(OpCodes.Ldloc_S, option.LocalIndex),
                new(OpCodes.Ldelem_Ref),

                // isReady = Cooldown.IsReady
                new(OpCodes.Ldarg_0),
                new(OpCodes.Ldfld, Field(typeof(EnvironmentalMimicry), nameof(EnvironmentalMimicry.Cooldown))),
                new(OpCodes.Callvirt, PropertyGetter(typeof(AbilityCooldown), nameof(AbilityCooldown.IsReady))),
                new(OpCodes.Dup),
                new(OpCodes.Stloc_S, isReady.LocalIndex),

                // _activationCooldown
                new(OpCodes.Ldarg_0),
                new(OpCodes.Ldfld, Field(typeof(EnvironmentalMimicry), nameof(EnvironmentalMimicry._activationCooldown))),

                // Cooldown.IsReady
                new(OpCodes.Ldloc_S, isReady.LocalIndex),

                // PlayingSoundEventArgs ev = new(Player::Get(Owner), Sequences[option], Cooldown.IsReady, _activationCooldown, Cooldown.IsReady);
                new(OpCodes.Newobj, GetDeclaredConstructors(typeof(PlayingSoundEventArgs))[0]),
                new(OpCodes.Dup),
                new(OpCodes.Stloc_S, ev.LocalIndex),

                // Scp939.OnPlayingSound(ev);
                new(OpCodes.Call, Method(typeof(Scp939), nameof(Scp939.OnPlayingSound))),

                // if (!ev.IsReady) return;
                new(OpCodes.Ldloc_S, ev.LocalIndex),
                new(OpCodes.Callvirt, PropertyGetter(typeof(PlayingSoundEventArgs), nameof(PlayingSoundEventArgs.IsReady))),
                new(OpCodes.Brfalse, ret),

                // if (!ev.IsAllowed) return;
                new(OpCodes.Ldloc_S, ev.LocalIndex),
                new(OpCodes.Callvirt, PropertyGetter(typeof(PlayingSoundEventArgs), nameof(PlayingSoundEventArgs.IsAllowed))),
                new(OpCodes.Brfalse, ret),

                // this._syncOption = option;
                // The game then raises LabAPI MimickingEnvironment, triggers the cooldown with ev.Cooldown, sends the RPC and raises MimickedEnvironment.
                new(OpCodes.Ldarg_0),
                new(OpCodes.Ldloc_S, option.LocalIndex),
                new(OpCodes.Stfld, Field(typeof(EnvironmentalMimicry), nameof(EnvironmentalMimicry._syncOption))),
            });

            newInstructions[newInstructions.Count - 1].WithLabels(ret);

            for (int z = 0; z < newInstructions.Count; z++)
                yield return newInstructions[z];

            ListPool<CodeInstruction>.Pool.Return(newInstructions);
        }
    }
}