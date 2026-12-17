// -----------------------------------------------------------------------
// <copyright file="StartingFoxHunt.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Events.Scp953
{
#pragma warning disable SA1313

    using Exiled.API.Features;
    using Exiled.Events.Attributes;
    using Exiled.Events.EventArgs.Scp953;

    using HarmonyLib;

    using PlayerRoles.PlayableScps.Scp953;

    using Scp953Role = API.Features.Roles.Scp953Role;

    /// <summary>
    /// Patches <see cref="Scp953FoxHuntAbility.ServerProcessCmd"/> to raise <see cref="Handlers.Scp953.StartingFoxHunt"/>.
    /// </summary>
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.StartingFoxHunt))]
    [HarmonyPatch(typeof(Scp953FoxHuntAbility), nameof(Scp953FoxHuntAbility.ServerProcessCmd))]
    internal static class StartingFoxHunt
    {
        [HarmonyPriority(Priority.Last)]
        private static bool Prefix(Scp953FoxHuntAbility __instance)
        {
            if (!__instance.ValidateToggleState)
                return false;

            Player player = Player.Get(__instance.Owner);
            bool entering = !__instance.IsHunting.TargetState;
            if (entering)
            {
                StartingFoxHuntEventArgs ev = new(player);
                Handlers.Scp953.OnStartingFoxHunt(ev);

                if (!ev.IsAllowed)
                    return false;

                ev.Scp953.FoxHuntExitCooldown = ev.Cooldown;
            }
            else
            {
                __instance.Cooldown.Trigger(player.Role.As<Scp953Role>().FoxHuntExitCooldown);
            }

            __instance.IsHunting.TargetState = entering;
            __instance.ServerSendRpc(true);
            return false;
        }
    }
}