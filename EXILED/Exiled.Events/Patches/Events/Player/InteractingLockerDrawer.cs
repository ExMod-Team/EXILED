// -----------------------------------------------------------------------
// <copyright file="InteractingLockerDrawer.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Events.Player
{
#pragma warning disable SA1313

    using Exiled.API.Features;
    using Exiled.API.Features.Lockers;
    using Exiled.Events.Attributes;
    using Exiled.Events.EventArgs.Player;

    using HarmonyLib;

    using MapGeneration.Distributors;

    using UnityEngine;

    using Locker = API.Features.Lockers.Locker;

    /// <summary>
    /// Patches <see cref="PedestalScpLocker.ServerInteract"/> to raise <see cref="Handlers.Player.InteractingLockerDrawer"/> and <see cref="Handlers.Player.InteractedLockerDrawer"/>.
    /// </summary>
    [EventPatch(typeof(Handlers.Player), nameof(Handlers.Player.InteractingLockerDrawer))]
    [EventPatch(typeof(Handlers.Player), nameof(Handlers.Player.InteractedLockerDrawer))]
    [HarmonyPatch(typeof(PedestalScpLocker), nameof(PedestalScpLocker.ServerInteract))]
    internal static class InteractingLockerDrawer
    {
        private static bool Prefix(PedestalScpLocker __instance, ReferenceHub ply, byte colliderId)
        {
            if (colliderId != (byte)PedestalScpLocker.ColliderId.Drawer || Locker.Get(__instance) is not PedestalLocker locker)
                return true;

            if (!locker.CanInteractWithDrawer)
                return false;

            InteractingLockerDrawerEventArgs ev = new(Player.Get(ply), locker, !locker.IsDrawerOpen);
            Handlers.Player.OnInteractingLockerDrawer(ev);

            if (!ev.IsAllowed)
                return false;

            __instance._lastDrawerInteractionTime = Time.time;
            locker.IsDrawerOpen = ev.IsOpening;

            Handlers.Player.OnInteractedLockerDrawer(new InteractedLockerDrawerEventArgs(ev.Player, locker, locker.IsDrawerOpen));
            return false;
        }
    }
}