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

    using Locker = API.Features.Lockers.Locker;

    /// <summary>
    /// Patches <see cref="PedestalScpLocker.ServerInteract"/> to raise <see cref="Handlers.Player.InteractingLockerDrawer"/> and <see cref="Handlers.Player.InteractedLockerDrawer"/>.
    /// </summary>
    [EventPatch(typeof(Handlers.Player), nameof(Handlers.Player.InteractingLockerDrawer))]
    [EventPatch(typeof(Handlers.Player), nameof(Handlers.Player.InteractedLockerDrawer))]
    [HarmonyPatch(typeof(PedestalScpLocker), nameof(PedestalScpLocker.ServerInteract))]
    internal static class InteractingLockerDrawer
    {
        private static bool Prefix(PedestalScpLocker __instance, ReferenceHub ply, byte colliderId, out InteractingLockerDrawerEventArgs __state)
        {
            __state = null;
            if (colliderId != (byte)PedestalScpLocker.ColliderId.Drawer)
                return true;

            if (Locker.Get(__instance) is not PedestalLocker locker || !locker.CanInteractWithDrawer)
                return true;

            __state = new(Player.Get(ply), locker, !locker.IsDrawerOpen);
            Handlers.Player.OnInteractingLockerDrawer(__state);

            return __state.IsAllowed;
        }

        private static void Postfix(bool __runOriginal, InteractingLockerDrawerEventArgs __state)
        {
            if (__runOriginal && __state is not null && __state.Locker.IsDrawerOpen == __state.IsOpening)
                Handlers.Player.OnInteractedLockerDrawer(new InteractedLockerDrawerEventArgs(__state.Player, __state.Locker, __state.IsOpening));
        }
    }
}