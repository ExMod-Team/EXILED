// -----------------------------------------------------------------------
// <copyright file="Pouncing.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

#pragma warning disable SA1313 // Harmony parameter names

namespace Exiled.Events.Patches.Events.Scp953
{
    using Exiled.API.Features;
    using Exiled.Events.Attributes;
    using Exiled.Events.EventArgs.Scp953;

    using HarmonyLib;

    using Mirror;

    using PlayerRoles.PlayableScps.Scp953;
    using PlayerRoles.PlayableScps.Scp953.Modules;

    /// <summary>
    /// Checks the launch request before the motor changes state or applies jump velocity.
    /// </summary>
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.Pouncing))]
    [HarmonyPatch(typeof(Scp953Motor), nameof(Scp953Motor.WantsToPounce), MethodType.Getter)]
    internal static class Pouncing
    {
        private static void Postfix(Scp953Motor __instance, ref bool __result)
        {
            if (!__result || !NetworkServer.active)
                return;

            Scp953PounceAbility ability = __instance._pounce;
            PouncingEventArgs ev = new(Player.Get(ability.Owner));
            Handlers.Scp953.OnPouncing(ev);

            if (ev.IsAllowed && ev.Scp953 is { IsValid: true })
                return;

            __result = false;
            if (ability.Role.Pooled)
                return;

            // Both the attack button and a jump request can trigger a charged pounce.
            ability.PounceRequested = false;
            __instance.JumpController.WantsToJump = false;
            ability.IsKeyHeld = false;
            ability.KeyHeldTime = 0f;
            ability.State = Scp953PounceState.None;
        }
    }
}