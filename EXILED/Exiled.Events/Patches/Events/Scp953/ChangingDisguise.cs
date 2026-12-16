// -----------------------------------------------------------------------
// <copyright file="ChangingDisguise.cs" company="ExMod Team">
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
    using PlayerRoles.PlayableScps.Scp953.Disguises;

    /// <summary>
    /// Allows a valid disguise request to be denied before the game charges essence.
    /// </summary>
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.ChangingDisguise))]
    [HarmonyPatch(typeof(Scp953PolymorphicAbility), nameof(Scp953PolymorphicAbility.ServerRequestDisguise))]
    internal static class ChangingDisguise
    {
        private static bool Prefix(Scp953PolymorphicAbility __instance, Scp953DisguiseBase disguise, bool useEssence, ClientDisguiseRequestType? clientRequestType)
        {
            // Forced reveals and automatic changes must still run when an ability has already taken effect.
            if (!NetworkServer.active || !useEssence || !__instance.CanChangeDisguise(disguise, out _))
                return true;

            ChangingDisguiseEventArgs ev = new(Player.Get(__instance.Owner), __instance._disguiseController.CurrentDisguise, disguise, clientRequestType);
            Handlers.Scp953.OnChangingDisguise(ev);
            return ev.IsAllowed && ev.Scp953 is { IsValid: true };
        }
    }
}