// -----------------------------------------------------------------------
// <copyright file="EndedFoxHunt.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Events.Scp953
{
#pragma warning disable SA1313

    using Exiled.API.Enums;
    using Exiled.API.Features;
    using Exiled.Events.Attributes;
    using Exiled.Events.EventArgs.Scp953;

    using HarmonyLib;

    using PlayerRoles.PlayableScps.Scp953;

    using Scp953Role = API.Features.Roles.Scp953Role;

    /// <summary>
    /// Patches <see cref="Scp953FoxHuntAbility.OnHuntTransitionEnd"/> to raise <see cref="Handlers.Scp953.EndedFoxHunt"/>.
    /// </summary>
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.EndedFoxHunt))]
    [HarmonyPatch(typeof(Scp953FoxHuntAbility), nameof(Scp953FoxHuntAbility.OnHuntTransitionEnd))]
    internal static class EndedFoxHunt
    {
        private static void Postfix(Scp953FoxHuntAbility __instance)
        {
            if (!__instance.IsHunting.FullyFalse)
                return;

            Player player = Player.Get(__instance.Owner);
            Scp953Role role = player.Role.As<Scp953Role>();

            if (role.PendingFoxHuntExitReason is not FoxHuntExitReason reason)
                return;

            role.PendingFoxHuntExitReason = null;
            Handlers.Scp953.OnEndedFoxHunt(new EndedFoxHuntEventArgs(player, reason));
        }
    }
}