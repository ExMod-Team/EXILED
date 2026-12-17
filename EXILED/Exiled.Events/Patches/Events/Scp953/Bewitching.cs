// -----------------------------------------------------------------------
// <copyright file="Bewitching.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Events.Scp953
{
    using System.Collections.Generic;
    using System.Reflection;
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

            LocalBuilder ev = generator.DeclareLocal(typeof(BewitchingEventArgs));

            // _essence.AddAmount(-ev.EssenceCost);
            int index = newInstructions.FindIndex(i => i.Calls(PropertyGetter(typeof(Scp953BewitchAbility), nameof(Scp953BewitchAbility.EssenceCost))));
            newInstructions[index - 1] = new CodeInstruction(OpCodes.Ldloc, ev).MoveLabelsFrom(newInstructions[index - 1]);
            newInstructions[index] = new CodeInstruction(OpCodes.Callvirt, PropertyGetter(typeof(BewitchingEventArgs), nameof(BewitchingEventArgs.EssenceCost)));

            // Cooldown.Trigger(ev.UsageCooldown);
            index = newInstructions.FindIndex(i => i.Calls(PropertyGetter(typeof(Scp953BewitchAbility), nameof(Scp953BewitchAbility.OnUsageCooldown))));
            newInstructions[index - 1] = new CodeInstruction(OpCodes.Ldloc, ev).MoveLabelsFrom(newInstructions[index - 1]);
            newInstructions[index] = new CodeInstruction(OpCodes.Callvirt, PropertyGetter(typeof(BewitchingEventArgs), nameof(BewitchingEventArgs.UsageCooldown)));

            // float range = ev.AbilityRange * ev.AbilityRange;
            MethodInfo range = PropertyGetter(typeof(Scp953BewitchAbility), nameof(Scp953BewitchAbility.AbilityRange));
            for (int i = newInstructions.Count - 1; i > 0; i--)
            {
                if (!newInstructions[i].Calls(range))
                    continue;

                newInstructions[i - 1] = new CodeInstruction(OpCodes.Ldloc, ev).MoveLabelsFrom(newInstructions[i - 1]);
                newInstructions[i] = new CodeInstruction(OpCodes.Callvirt, PropertyGetter(typeof(BewitchingEventArgs), nameof(BewitchingEventArgs.AbilityRange)));
            }

            // foreach (ReferenceHub hub in ev.PlayerHubs)
            index = newInstructions.FindIndex(i => i.Calls(PropertyGetter(typeof(ReferenceHub), nameof(ReferenceHub.AllHubs))));
            newInstructions[index] = new CodeInstruction(OpCodes.Ldloc, ev).MoveLabelsFrom(newInstructions[index]);
            newInstructions.Insert(index + 1, new CodeInstruction(OpCodes.Callvirt, PropertyGetter(typeof(BewitchingEventArgs), nameof(BewitchingEventArgs.PlayerHubs))));

            index = newInstructions.FindIndex(i => i.LoadsField(Field(typeof(Scp953BewitchAbility), nameof(Scp953BewitchAbility._essence)))) - 1;
            Label activate = generator.DefineLabel();
            CodeInstruction spendEssence = newInstructions[index];

            newInstructions.InsertRange(index, new[]
            {
                // Player.Get(Owner)
                new CodeInstruction(OpCodes.Ldarg_0).MoveLabelsFrom(spendEssence),
                new(OpCodes.Call, PropertyGetter(typeof(StandardSubroutine<Scp953Role>), nameof(StandardSubroutine<Scp953Role>.Owner))),
                new(OpCodes.Call, Method(typeof(Player), nameof(Player.Get), new[] { typeof(ReferenceHub) })),

                // BewitchingEventArgs ev = new(player, true);
                new(OpCodes.Ldc_I4_1),
                new(OpCodes.Newobj, GetDeclaredConstructors(typeof(BewitchingEventArgs))[0]),
                new(OpCodes.Dup),
                new(OpCodes.Stloc, ev),

                // Handlers.Scp953.OnBewitching(ev);
                new(OpCodes.Dup),
                new(OpCodes.Call, Method(typeof(Handlers.Scp953), nameof(Handlers.Scp953.OnBewitching))),

                // if (ev.IsAllowed) goto activate;
                new(OpCodes.Callvirt, PropertyGetter(typeof(BewitchingEventArgs), nameof(BewitchingEventArgs.IsAllowed))),
                new(OpCodes.Brtrue, activate),

                // IsKeyHeld = false;
                new(OpCodes.Ldarg_0),
                new(OpCodes.Ldc_I4_0),
                new(OpCodes.Callvirt, PropertySetter(typeof(KeySyncSubroutine<Scp953Role>), nameof(Scp953BewitchAbility.IsKeyHeld))),

                // KeyHeldTime = 0f;
                new(OpCodes.Ldarg_0),
                new(OpCodes.Ldc_R4, 0f),
                new(OpCodes.Call, PropertySetter(typeof(KeySubroutine<Scp953Role>), nameof(Scp953BewitchAbility.KeyHeldTime))),
                new(OpCodes.Ret),
            });
            spendEssence.WithLabels(activate);

            // ServerSendRpc(_serverJumpscareSendFilter.Contains);
            newInstructions.InsertRange(newInstructions.Count - 1, new CodeInstruction[]
            {
                // Player.Get(Owner)
                new(OpCodes.Ldarg_0),
                new(OpCodes.Call, PropertyGetter(typeof(StandardSubroutine<Scp953Role>), nameof(StandardSubroutine<Scp953Role>.Owner))),
                new(OpCodes.Call, Method(typeof(Player), nameof(Player.Get), new[] { typeof(ReferenceHub) })),

                // _serverJumpscareSendFilter
                new(OpCodes.Ldarg_0),
                new(OpCodes.Ldfld, Field(typeof(Scp953BewitchAbility), nameof(Scp953BewitchAbility._serverJumpscareSendFilter))),

                // BewitchedEventArgs ev = new(player, targets);
                new(OpCodes.Newobj, GetDeclaredConstructors(typeof(BewitchedEventArgs))[0]),

                // Handlers.Scp953.OnBewitched(ev);
                new(OpCodes.Call, Method(typeof(Handlers.Scp953), nameof(Handlers.Scp953.OnBewitched))),
            });

            for (int z = 0; z < newInstructions.Count; z++)
                yield return newInstructions[z];

            ListPool<CodeInstruction>.Pool.Return(newInstructions);
        }
    }
}