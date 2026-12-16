// -----------------------------------------------------------------------
// <copyright file="Slash.cs" company="ExMod Team">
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

    using RelativePositioning;

    using static HarmonyLib.AccessTools;

    using AttackAbility = PlayerRoles.PlayableScps.Subroutines.ScpAttackAbilityBase<PlayerRoles.PlayableScps.Scp953.Scp953Role>;
    using ExiledScp953Role = API.Features.Roles.Scp953Role;

    /// <summary>
    /// Patches <see cref="AttackAbility.ServerProcessCmd"/> to raise <see cref="Handlers.Scp953.Slash"/>.
    /// </summary>
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.Slash))]
    [HarmonyPatch(typeof(AttackAbility), nameof(AttackAbility.ServerProcessCmd))]
    internal static class Slash
    {
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
        {
            List<CodeInstruction> newInstructions = ListPool<CodeInstruction>.Pool.Get(instructions);

            // if (relativePosition.WaypointId == 0)
            int start = newInstructions.FindIndex(i => i.LoadsField(Field(typeof(RelativePosition), nameof(RelativePosition.WaypointId)))) + 2;
            int hit = newInstructions.FindIndex(start, i => i.opcode == OpCodes.Ret) + 1;
            LocalBuilder ev = generator.DeclareLocal(typeof(SlashEventArgs));
            Label trigger = generator.DefineLabel();
            Label processHit = generator.DefineLabel();
            Label allowed = generator.DefineLabel();

            CodeInstruction cooldown = newInstructions[hit];
            newInstructions.InsertRange(hit, new[]
            {
                // if (this is not Scp953SlashAbility) goto processHit;
                new CodeInstruction(OpCodes.Ldarg_0).MoveLabelsFrom(cooldown),
                new(OpCodes.Isinst, typeof(Scp953SlashAbility)),
                new(OpCodes.Brfalse, processHit),

                // if (!AttackTriggered) return;
                new(OpCodes.Ldarg_0),
                new(OpCodes.Call, PropertyGetter(typeof(AttackAbility), nameof(AttackAbility.AttackTriggered))),
                new(OpCodes.Brtrue, processHit),
                new(OpCodes.Ret),
            });
            cooldown.WithLabels(processHit);

            CodeInstruction attack = newInstructions[start];
            newInstructions.InsertRange(start, new[]
            {
                // if (this is not Scp953SlashAbility) goto trigger;
                new CodeInstruction(OpCodes.Ldarg_0).MoveLabelsFrom(attack),
                new(OpCodes.Isinst, typeof(Scp953SlashAbility)),
                new(OpCodes.Brfalse, trigger),

                // Player.Get(Owner)
                new(OpCodes.Ldarg_0),
                new(OpCodes.Call, PropertyGetter(typeof(StandardSubroutine<Scp953Role>), nameof(StandardSubroutine<Scp953Role>.Owner))),
                new(OpCodes.Call, Method(typeof(Player), nameof(Player.Get), new[] { typeof(ReferenceHub) })),

                // SlashEventArgs ev = new(player, true);
                new(OpCodes.Ldc_I4_1),
                new(OpCodes.Newobj, GetDeclaredConstructors(typeof(SlashEventArgs))[0]),
                new(OpCodes.Dup),
                new(OpCodes.Stloc, ev),

                // Handlers.Scp953.OnSlash(ev);
                new(OpCodes.Dup),
                new(OpCodes.Call, Method(typeof(Handlers.Scp953), nameof(Handlers.Scp953.OnSlash))),

                // if (ev.IsAllowed) goto allowed;
                new(OpCodes.Callvirt, PropertyGetter(typeof(SlashEventArgs), nameof(SlashEventArgs.IsAllowed))),
                new(OpCodes.Brtrue, allowed),

                // AttackTriggered = false;
                new(OpCodes.Ldarg_0),
                new(OpCodes.Ldc_I4_0),
                new(OpCodes.Call, PropertySetter(typeof(AttackAbility), nameof(AttackAbility.AttackTriggered))),
                new(OpCodes.Ret),

                // ev.Scp953.SlashEssenceGain = ev.EssenceGainPerHit;
                new CodeInstruction(OpCodes.Ldloc, ev).WithLabels(allowed),
                new(OpCodes.Callvirt, PropertyGetter(typeof(SlashEventArgs), nameof(SlashEventArgs.Scp953))),
                new(OpCodes.Ldloc, ev),
                new(OpCodes.Callvirt, PropertyGetter(typeof(SlashEventArgs), nameof(SlashEventArgs.EssenceGainPerHit))),
                new(OpCodes.Callvirt, PropertySetter(typeof(ExiledScp953Role), nameof(ExiledScp953Role.SlashEssenceGain))),
            });
            attack.WithLabels(trigger);

            for (int z = 0; z < newInstructions.Count; z++)
                yield return newInstructions[z];

            ListPool<CodeInstruction>.Pool.Return(newInstructions);
        }
    }
}