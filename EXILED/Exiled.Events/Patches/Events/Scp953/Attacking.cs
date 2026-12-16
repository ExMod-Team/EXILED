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

    using static HarmonyLib.AccessTools;

    /// <summary>
    /// Patches <see cref="Scp953SlashAbility.DamagePlayer"/> to raise <see cref="Handlers.Scp953.Attacking"/> and <see cref="Handlers.Scp953.Attacked"/>.
    /// </summary>
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.Attacking))]
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.Attacked))]
    [HarmonyPatch(typeof(Scp953SlashAbility), nameof(Scp953SlashAbility.DamagePlayer))]
    internal static class Attacking
    {
        /// <summary>
        /// Raises the shared pre-hit event for a slash or a pounce.
        /// </summary>
        /// <param name="ability">The ability that found the target.</param>
        /// <param name="hub">The target validated by the game.</param>
        /// <param name="damageType">The type of hit.</param>
        /// <param name="damage">The damage selected by the game.</param>
        /// <returns>The accepted event, or <see langword="null"/> if the hit cannot proceed.</returns>
        internal static AttackingEventArgs OnAttacking(StandardSubroutine<Scp953Role> ability, ReferenceHub hub, Scp953DamageType damageType, float damage)
        {
            AttackingEventArgs ev = new(Player.Get(ability.Owner), Player.Get(hub), damageType, damage);
            Handlers.Scp953.OnAttacking(ev);
            return ev.IsAllowed && ev.Scp953 is { IsValid: true } && ev.Target is { IsConnected: true, IsAlive: true } ? ev : null;
        }

        /// <summary>
        /// Reports a successful hit with the damage submitted to the game.
        /// </summary>
        /// <param name="ev">The accepted attack.</param>
        internal static void OnAttacked(AttackingEventArgs ev) => Handlers.Scp953.OnAttacked(new AttackedEventArgs(ev.Player, ev.Target, ev.DamageType, ev.Damage));

        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
        {
            List<CodeInstruction> newInstructions = ListPool<CodeInstruction>.Pool.Get(instructions);
            try
            {
                // Only successful hits reach the disguise check. A disguised slash skips the essence gain.
                int index = newInstructions.FindIndex(i => i.Calls(PropertyGetter(typeof(Scp953SlashAbility), nameof(Scp953SlashAbility.UsingDisguiseAttack))));
                if (index < 0)
                    throw new InvalidOperationException("Could not find the SCP-953 slash hit branch.");

                LocalBuilder ev = generator.DeclareLocal(typeof(AttackingEventArgs));
                Label returnLabel = generator.DefineLabel();
                newInstructions[newInstructions.Count - 1].WithLabels(returnLabel);

                // Raise Attacked at both successful exits, after any essence gain.
                for (int i = newInstructions.Count - 1; i > index; i--)
                {
                    if (newInstructions[i].opcode != OpCodes.Ret)
                        continue;

                    newInstructions.InsertRange(
                        i,
                        new CodeInstruction[]
                        {
                            new(OpCodes.Ldloc, ev),
                            new(OpCodes.Call, Method(typeof(Attacking), nameof(OnAttacked))),
                        });
                }

                newInstructions.InsertRange(
                    0,
                    new CodeInstruction[]
                    {
                        // ev = OnAttacking(this, hub, Scp953DamageType.Slash, damage);
                        new(OpCodes.Ldarg_0),
                        new(OpCodes.Ldarg_1),
                        new(OpCodes.Ldc_I4, (int)Scp953DamageType.Slash),
                        new(OpCodes.Ldarg_2),
                        new(OpCodes.Call, Method(typeof(Attacking), nameof(OnAttacking))),
                        new(OpCodes.Dup),
                        new(OpCodes.Stloc, ev),
                        new(OpCodes.Brfalse, returnLabel),

                        // damage = ev.Damage;
                        new(OpCodes.Ldloc, ev),
                        new(OpCodes.Callvirt, PropertyGetter(typeof(AttackingEventArgs), nameof(AttackingEventArgs.Damage))),
                        new(OpCodes.Starg_S, (byte)2),
                    });

                for (int z = 0; z < newInstructions.Count; z++)
                    yield return newInstructions[z];
            }
            finally
            {
                ListPool<CodeInstruction>.Pool.Return(newInstructions);
            }
        }
    }
}