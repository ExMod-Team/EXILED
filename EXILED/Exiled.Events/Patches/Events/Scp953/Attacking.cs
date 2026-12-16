// -----------------------------------------------------------------------
// <copyright file="Attacking.cs" company="ExMod Team">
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
    using PlayerRoles.Subroutines;

    using PlayerStatsSystem;

    using static HarmonyLib.AccessTools;

    /// <summary>
    /// Patches <see cref="Scp953SlashAbility.DamagePlayer"/> to raise <see cref="Handlers.Scp953.Attacking"/> and <see cref="Handlers.Scp953.Attacked"/>.
    /// </summary>
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.Attacking))]
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.Attacked))]
    [HarmonyPatch(typeof(Scp953SlashAbility), nameof(Scp953SlashAbility.DamagePlayer))]
    internal static class Attacking
    {
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
        {
            List<CodeInstruction> newInstructions = ListPool<CodeInstruction>.Pool.Get(instructions);

            LocalBuilder ev = generator.DeclareLocal(typeof(AttackingEventArgs));
            Label returnLabel = generator.DefineLabel();
            Label attacked = generator.DefineLabel();

            // if (!LastAttackResult.HasFlag(AttackResult.AttackedPlayer)) return;
            int index = newInstructions.FindIndex(i => i.Calls(Method(typeof(Enum), nameof(Enum.HasFlag)))) + 2;
            newInstructions[index].WithLabels(returnLabel);

            // if (UsingDisguiseAttack) goto attacked;
            index = newInstructions.FindIndex(index + 1, i => i.opcode == OpCodes.Ret);
            newInstructions[index] = new CodeInstruction(OpCodes.Br, attacked);

            // _essenceStat.AddAmount(EssenceGainPerHit);
            index = newInstructions.FindIndex(i => i.Calls(Method(typeof(StatBase), nameof(StatBase.AddAmount), new[] { typeof(float) })));
            newInstructions.InsertRange(index + 1, new[]
            {
                // Handlers.Scp953.OnAttacked(new AttackedEventArgs(ev.Player, ev.Target, ev.DamageType, ev.Damage));
                new CodeInstruction(OpCodes.Ldloc, ev).WithLabels(attacked),
                new(OpCodes.Callvirt, PropertyGetter(typeof(AttackingEventArgs), nameof(AttackingEventArgs.Player))),
                new(OpCodes.Ldloc, ev),
                new(OpCodes.Callvirt, PropertyGetter(typeof(AttackingEventArgs), nameof(AttackingEventArgs.Target))),
                new(OpCodes.Ldloc, ev),
                new(OpCodes.Callvirt, PropertyGetter(typeof(AttackingEventArgs), nameof(AttackingEventArgs.DamageType))),
                new(OpCodes.Ldloc, ev),
                new(OpCodes.Callvirt, PropertyGetter(typeof(AttackingEventArgs), nameof(AttackingEventArgs.Damage))),
                new(OpCodes.Newobj, GetDeclaredConstructors(typeof(AttackedEventArgs))[0]),
                new(OpCodes.Call, Method(typeof(Handlers.Scp953), nameof(Handlers.Scp953.OnAttacked))),
            });

            newInstructions.InsertRange(0, new CodeInstruction[]
            {
                // AttackingEventArgs ev = new(Player.Get(Owner), Player.Get(hub), Scp953DamageType.Slash, damage, true);
                new(OpCodes.Ldarg_0),
                new(OpCodes.Call, PropertyGetter(typeof(StandardSubroutine<Scp953Role>), nameof(StandardSubroutine<Scp953Role>.Owner))),
                new(OpCodes.Call, Method(typeof(Player), nameof(Player.Get), new[] { typeof(ReferenceHub) })),
                new(OpCodes.Ldarg_1),
                new(OpCodes.Call, Method(typeof(Player), nameof(Player.Get), new[] { typeof(ReferenceHub) })),
                new(OpCodes.Ldc_I4, (int)Scp953DamageType.Slash),
                new(OpCodes.Ldarg_2),
                new(OpCodes.Ldc_I4_1),
                new(OpCodes.Newobj, GetDeclaredConstructors(typeof(AttackingEventArgs))[0]),
                new(OpCodes.Dup),
                new(OpCodes.Stloc, ev),

                // Handlers.Scp953.OnAttacking(ev);
                new(OpCodes.Dup),
                new(OpCodes.Call, Method(typeof(Handlers.Scp953), nameof(Handlers.Scp953.OnAttacking))),

                // if (!ev.IsAllowed) return;
                new(OpCodes.Callvirt, PropertyGetter(typeof(AttackingEventArgs), nameof(AttackingEventArgs.IsAllowed))),
                new(OpCodes.Brfalse, returnLabel),

                // damage = ev.Damage;
                new(OpCodes.Ldloc, ev),
                new(OpCodes.Callvirt, PropertyGetter(typeof(AttackingEventArgs), nameof(AttackingEventArgs.Damage))),
                new(OpCodes.Starg_S, (byte)2),
            });

            for (int z = 0; z < newInstructions.Count; z++)
                yield return newInstructions[z];

            ListPool<CodeInstruction>.Pool.Return(newInstructions);
        }
    }
}