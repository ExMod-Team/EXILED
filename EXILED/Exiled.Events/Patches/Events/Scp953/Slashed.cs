// -----------------------------------------------------------------------
// <copyright file="Slashed.cs" company="ExMod Team">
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

    using ExiledScp953Role = API.Features.Roles.Scp953Role;

    /// <summary>
    /// Patches <see cref="Scp953SlashAbility.DamagePlayer"/> to apply the slash reward and raise <see cref="Handlers.Scp953.Slashed"/>.
    /// </summary>
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.Slash))]
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.Slashed))]
    [HarmonyPatch(typeof(Scp953SlashAbility), nameof(Scp953SlashAbility.DamagePlayer))]
    internal static class Slashed
    {
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
        {
            List<CodeInstruction> newInstructions = ListPool<CodeInstruction>.Pool.Get(instructions);

            // if (UsingDisguiseAttack) goto slashed;
            int index = newInstructions.FindIndex(i => i.Calls(PropertyGetter(typeof(Scp953SlashAbility), nameof(Scp953SlashAbility.UsingDisguiseAttack)))) + 2;
            Label slashed = generator.DefineLabel();
            newInstructions[index] = new CodeInstruction(OpCodes.Br, slashed).MoveLabelsFrom(newInstructions[index]);

            // _essenceStat.AddAmount(role.SlashEssenceGain);
            index = newInstructions.FindIndex(i => i.Calls(PropertyGetter(typeof(Scp953SlashAbility), nameof(Scp953SlashAbility.EssenceGainPerHit))));
            newInstructions.RemoveAt(index);
            newInstructions.InsertRange(index, new CodeInstruction[]
            {
                // Player.Get(Owner)
                new(OpCodes.Call, PropertyGetter(typeof(StandardSubroutine<Scp953Role>), nameof(StandardSubroutine<Scp953Role>.Owner))),
                new(OpCodes.Call, Method(typeof(Player), nameof(Player.Get), new[] { typeof(ReferenceHub) })),

                // player.Role.As<Scp953Role>().SlashEssenceGain
                new(OpCodes.Callvirt, PropertyGetter(typeof(Player), nameof(Player.Role))),
                new(OpCodes.Castclass, typeof(ExiledScp953Role)),
                new(OpCodes.Callvirt, PropertyGetter(typeof(ExiledScp953Role), nameof(ExiledScp953Role.SlashEssenceGain))),
            });

            newInstructions.InsertRange(newInstructions.Count - 1, new[]
            {
                // Player.Get(Owner)
                new CodeInstruction(OpCodes.Ldarg_0).WithLabels(slashed),
                new(OpCodes.Call, PropertyGetter(typeof(StandardSubroutine<Scp953Role>), nameof(StandardSubroutine<Scp953Role>.Owner))),
                new(OpCodes.Call, Method(typeof(Player), nameof(Player.Get), new[] { typeof(ReferenceHub) })),

                // Player.Get(hub)
                new(OpCodes.Ldarg_1),
                new(OpCodes.Call, Method(typeof(Player), nameof(Player.Get), new[] { typeof(ReferenceHub) })),

                // SlashedEventArgs ev = new(player, target, damage);
                new(OpCodes.Ldarg_2),
                new(OpCodes.Newobj, GetDeclaredConstructors(typeof(SlashedEventArgs))[0]),

                // Handlers.Scp953.OnSlashed(ev);
                new(OpCodes.Call, Method(typeof(Handlers.Scp953), nameof(Handlers.Scp953.OnSlashed))),
            });

            for (int z = 0; z < newInstructions.Count; z++)
                yield return newInstructions[z];

            ListPool<CodeInstruction>.Pool.Return(newInstructions);
        }
    }
}