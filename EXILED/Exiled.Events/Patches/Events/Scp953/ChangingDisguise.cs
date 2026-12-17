// -----------------------------------------------------------------------
// <copyright file="ChangingDisguise.cs" company="ExMod Team">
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

    using Mirror;

    using PlayerRoles.PlayableScps.Scp953;
    using PlayerRoles.PlayableScps.Scp953.Disguises;

    /// <summary>
    /// Patches <see cref="Scp953PolymorphicAbility.ServerRequestDisguise"/> to raise <see cref="Handlers.Scp953.ChangingDisguise"/>.
    /// </summary>
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.ChangingDisguise))]
    [HarmonyPatch(typeof(Scp953PolymorphicAbility), nameof(Scp953PolymorphicAbility.ServerRequestDisguise))]
    internal static class ChangingDisguise
    {
        private static bool Prefix(Scp953PolymorphicAbility __instance, ref Scp953DisguiseBase disguise, bool useEssence, ClientDisguiseRequestType? clientRequestType)
        {
            if (!NetworkServer.active || !useEssence)
                return true;

            ChangingDisguiseEventArgs ev = new(Player.Get(__instance.Owner), __instance._disguiseController.CurrentDisguise, disguise, clientRequestType);
            Handlers.Scp953.OnChangingDisguise(ev);

            disguise = ev.NewDisguise;
            return ev.IsAllowed;
        }
    }
}