// -----------------------------------------------------------------------
// <copyright file="Bewitching.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

#pragma warning disable SA1313 // Harmony parameter names

namespace Exiled.Events.Patches.Events.Scp953
{
    using System.Collections.Generic;

    using Exiled.API.Features;
    using Exiled.Events.Attributes;
    using Exiled.Events.EventArgs.Scp953;

    using HarmonyLib;

    using Mirror;

    using PlayerRoles.PlayableScps.Scp953;

    /// <summary>
    /// Allows plugins to deny Bewitch before its cost, cooldown and forced reveal.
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
            if (ev.IsAllowed && ev.Scp953 is { IsValid: true })
                return true;

            // Consume the held input so a denial does not trigger again on every update.
            __instance.IsKeyHeld = false;
            __instance.KeyHeldTime = 0f;
            return false;
        }

        private static void Postfix(Scp953BewitchAbility __instance, bool __runOriginal)
        {
            if (!__runOriginal || !NetworkServer.active || !Handlers.Scp953.Bewitched.Patched || __instance.Role.Pooled)
                return;

            // The owner receives the sound as well, but is not a target of the effects.
            List<Player> targets = new();
            foreach (ReferenceHub hub in __instance._serverJumpscareSendFilter)
            {
                if (hub != __instance.Owner && Player.TryGet(hub, out Player target))
                    targets.Add(target);
            }

            Handlers.Scp953.OnBewitched(new BewitchedEventArgs(Player.Get(__instance.Owner), targets));
        }
    }
}