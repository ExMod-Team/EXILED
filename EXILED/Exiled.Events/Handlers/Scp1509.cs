// -----------------------------------------------------------------------
// <copyright file="Scp1509.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Handlers
{
    using Exiled.Events.EventArgs.Scp1509;
    using Exiled.Events.Features;

    using LabApi.Events.Arguments.PlayerEvents;
#pragma warning disable SA1623

    /// <summary>
    /// SCP-1509 related events.
    /// </summary>
    public static class Scp1509
    {
        /// <summary>
        /// Invoked before player is resurrected.
        /// </summary>
        public static Event<ResurrectingEventArgs> Resurrecting { get; set; } = new();

        /// <summary>
        /// Invoked before SCP-1509 melee attack is triggered.
        /// </summary>
        public static Event<TriggeringAttackEventArgs> TriggeringAttack { get; set; } = new();

        /// <summary>
        /// Called before SCP-1509 melee attack is triggered.
        /// </summary>
        /// <param name="ev">The <see cref="TriggeringAttackEventArgs"/> instance.</param>
        public static void OnTriggeringAttack(TriggeringAttackEventArgs ev) => TriggeringAttack.InvokeSafely(ev);

        /// <summary>
        /// Called before player is resurrected.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerScp1509ResurrectingEventArgs"/> instance.</param>
        public static void OnResurrecting(PlayerScp1509ResurrectingEventArgs ev)
        {
            // EXILED only raised this when someone is actually revived.
            // The game skips the revive when the role is None, after this event.
            if (!Resurrecting.Patched || ev.RevivedPlayer == null || ev.RespawnRole == PlayerRoles.RoleTypeId.None)
                return;

            ResurrectingEventArgs exiledEv = new(API.Features.Player.Get(ev.RevivedPlayer.ReferenceHub), API.Features.Player.Get(ev.KilledPlayer?.ReferenceHub), ev.RespawnRole, ev.Item.Base, ev.IsAllowed);
            Resurrecting.InvokeSafely(exiledEv);

            ev.RespawnRole = exiledEv.NewRole;
            ev.IsAllowed = exiledEv.IsAllowed;
        }
    }
}