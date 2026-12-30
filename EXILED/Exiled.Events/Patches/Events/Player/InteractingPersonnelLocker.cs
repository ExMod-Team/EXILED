// -----------------------------------------------------------------------
// <copyright file="InteractingPersonnelLocker.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Events.Player
{
#pragma warning disable SA1313

    using Exiled.API.Features;
    using Exiled.Events.Attributes;
    using Exiled.Events.EventArgs.Player;

    using HarmonyLib;

    using MapGeneration.Distributors;

    /// <summary>
    /// Patches <see cref="PersonnelLocker.ServerInteract"/> to raise <see cref="Handlers.Player.InteractingLocker"/>.
    /// </summary>
    [EventPatch(typeof(Handlers.Player), nameof(Handlers.Player.InteractingLocker))]
    [HarmonyPatch(typeof(PersonnelLocker), nameof(PersonnelLocker.ServerInteract))]
    internal static class InteractingPersonnelLocker
    {
        private static bool Prefix(PersonnelLocker __instance, ReferenceHub ply, byte colliderId)
        {
            if (!__instance.Chambers.TryGet(colliderId, out LockerChamber chamber) || !chamber.CanInteract)
                return true;

            InteractingLockerEventArgs ev = new(Player.Get(ply), __instance, chamber);
            Handlers.Player.OnInteractingLocker(ev);

            return ev.IsAllowed;
        }
    }
}