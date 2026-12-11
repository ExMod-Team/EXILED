// -----------------------------------------------------------------------
// <copyright file="Scp106.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Handlers
{
#pragma warning disable SA1623 // Property summary documentation should match accessors

    using Exiled.Events.EventArgs.Scp106;
    using Exiled.Events.Features;

    using LabApi.Events.Arguments.Scp106Events;

    /// <summary>
    /// SCP-106 related events.
    /// </summary>
    public static class Scp106
    {
        /// <summary>
        /// Invoked before SCP-106 attacks player.
        /// </summary>
        public static Event<AttackingEventArgs> Attacking { get; set; } = new();

        /// <summary>
        /// Invoked before SCP-106 teleports using the hunter atlas.
        /// </summary>
        public static Event<TeleportingEventArgs> Teleporting { get; set; } = new();

        /// <summary>
        /// Invoked before SCP-106 use the stalk ability.
        /// </summary>
        public static Event<StalkingEventArgs> Stalking { get; set; } = new();

        /// <summary>
        /// Invoked before SCP-106 exit the stalk ability.
        /// </summary>
        public static Event<ExitStalkingEventArgs> ExitStalking { get; set; } = new();

        /// <summary>
        /// Called before SCP-106 attacks player.
        /// </summary>
        /// <param name="ev">The <see cref="Scp106AttackingEventArgs" /> instance.</param>
        public static void OnAttacking(Scp106AttackingEventArgs ev)
        {
            if (!Attacking.Patched)
                return;

            AttackingEventArgs exiledEv = new(API.Features.Player.Get(ev.Player.ReferenceHub), API.Features.Player.Get(ev.Target?.ReferenceHub), ev.IsAllowed);
            Attacking.InvokeSafely(exiledEv);

            ev.IsAllowed = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called before SCP-106 teleports using the hunter atlas.
        /// </summary>
        /// <param name="ev">The <see cref="TeleportingEventArgs" /> instance.</param>
        public static void OnTeleporting(TeleportingEventArgs ev) => Teleporting.InvokeSafely(ev);

        /// <summary>
        /// Called before SCP-106 use the stalk ability.
        /// </summary>
        /// <param name="ev">The <see cref="StalkingEventArgs"/> instance.</param>
        public static void OnStalking(StalkingEventArgs ev) => Stalking.InvokeSafely(ev);

        /// <summary>
        /// Called before SCP-106 exit the stalk ability.
        /// </summary>
        /// <param name="ev">The <see cref="Scp106ChangingStalkModeEventArgs"/> instance.</param>
        public static void OnExitStalking(Scp106ChangingStalkModeEventArgs ev)
        {
            // LabAPI fires for both directions; EXILED's event is only the exit.
            if (!ExitStalking.Patched || ev.IsStalkActive)
                return;

            ExitStalkingEventArgs exiledEv = new(API.Features.Player.Get(ev.Player.ReferenceHub), ev.IsAllowed);
            ExitStalking.InvokeSafely(exiledEv);

            ev.IsAllowed = exiledEv.IsAllowed;
        }
    }
}