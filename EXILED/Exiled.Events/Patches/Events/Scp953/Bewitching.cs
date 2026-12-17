// -----------------------------------------------------------------------
// <copyright file="Bewitching.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Events.Scp953
{
#pragma warning disable SA1313

    using CustomPlayerEffects;

    using Exiled.API.Features;
    using Exiled.Events.Attributes;
    using Exiled.Events.EventArgs.Scp953;

    using HarmonyLib;

    using Mirror;

    using PlayerRoles.PlayableScps.Scp953;

    using RpcType = PlayerRoles.PlayableScps.Scp953.Scp953BewitchAbility.RpcType;

    /// <summary>
    /// Patches <see cref="Scp953BewitchAbility.ServerActivateAbility"/> to raise <see cref="Handlers.Scp953.Bewitching"/> and <see cref="Handlers.Scp953.Bewitched"/>.
    /// </summary>
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.Bewitching))]
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.Bewitched))]
    [HarmonyPatch(typeof(Scp953BewitchAbility), nameof(Scp953BewitchAbility.ServerActivateAbility))]
    internal static class Bewitching
    {
        private static bool Prefix(Scp953BewitchAbility __instance)
        {
            if (!NetworkServer.active)
                return true;

            BewitchingEventArgs ev = new(Player.Get(__instance.Owner));
            Handlers.Scp953.OnBewitching(ev);

            if (!ev.IsAllowed)
            {
                __instance.IsKeyHeld = false;
                __instance.KeyHeldTime = 0f;
                return false;
            }

            __instance._essence.AddAmount(-ev.EssenceCost);
            __instance._polymorphicAbility.ServerRequestReveal(useEssence: false);
            __instance.Cooldown.Trigger(ev.UsageCooldown);
            __instance._rpcToSend = RpcType.CooldownSync;
            __instance.ServerSendRpc(true);

            float range = ev.AbilityRange * ev.AbilityRange;
            __instance._serverJumpscareSendFilter.Clear();
            __instance._serverJumpscareSendFilter.Add(__instance.Owner);

            foreach (Player player in ev.Players)
            {
                ReferenceHub hub = player.ReferenceHub;
                if (!__instance.IsValidTarget(hub, range))
                    continue;

                hub.playerEffectsController.EnableEffect<Flashed>(__instance.FlashedEffectDuration);
                hub.playerEffectsController.EnableEffect<Concussed>(__instance.ConcussedEffectDuration);
                hub.playerEffectsController.EnableEffect<Hexed>(__instance.HexedEffectDuration);
                __instance._serverJumpscareSendFilter.Add(hub);
            }

            __instance._rpcToSend = RpcType.BewitchJumpscare;
            __instance.ServerSendRpc(__instance._serverJumpscareSendFilter.Contains);

            Handlers.Scp953.OnBewitched(new BewitchedEventArgs(ev.Player, __instance._serverJumpscareSendFilter));
            return false;
        }
    }
}