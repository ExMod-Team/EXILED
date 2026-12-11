// -----------------------------------------------------------------------
// <copyright file="Scp173.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Handlers
{
#pragma warning disable SA1623 // Property summary documentation should match accessors

    using Exiled.API.Features.Roles;
    using Exiled.Events.EventArgs.Scp173;
    using Exiled.Events.Features;

    using LabApi.Events.Arguments.Scp173Events;

    /// <summary>
    /// SCP-173 related events.
    /// </summary>
    public static class Scp173
    {
        /// <summary>
        /// Invoked before players near SCP-173 blink.
        /// </summary>
        public static Event<BlinkingEventArgs> Blinking { get; set; } = new();

        /// <summary>
        /// Invoked before server handle SCP-173 blink network message.
        /// </summary>
        public static Event<BlinkingRequestEventArgs> BlinkingRequest { get; set; } = new();

        /// <summary>
        /// Invoked before a tantrum is placed.
        /// </summary>
        public static Event<PlacingTantrumEventArgs> PlacingTantrum { get; set; } = new();

        /// <summary>
        /// Invoked before using breakneck speeds.
        /// </summary>
        public static Event<UsingBreakneckSpeedsEventArgs> UsingBreakneckSpeeds { get; set; } = new();

        /// <summary>
        /// Invoked before SCP-173 is observed.
        /// </summary>
        public static Event<BeingObservedEventArgs> BeingObserved { get; set; } = new();

        /// <summary>
        /// Invoked before a player starts looking at SCP-173.
        /// </summary>
        public static Event<AddingObserverEventArgs> AddingObserver { get; set; } = new();

        /// <summary>
        /// Invoked after a player stops looking at SCP-173.
        /// </summary>
        public static Event<RemovedObserverEventArgs> RemovedObserver { get; set; } = new();

        /// <summary>
        /// Called before players near SCP-173 blink.
        /// </summary>
        /// <param name="ev">The <see cref="BlinkingEventArgs" /> instance.</param>
        public static void OnBlinking(BlinkingEventArgs ev) => Blinking.InvokeSafely(ev);

        /// <summary>
        /// Called before server handle SCP-173 blink network message.
        /// </summary>
        /// <param name="ev">The <see cref="BlinkingRequestEventArgs" /> instance.</param>
        public static void OnBlinkingRequest(BlinkingRequestEventArgs ev) => BlinkingRequest.InvokeSafely(ev);

        /// <summary>
        /// Called before a tantrum is placed.
        /// </summary>
        /// <param name="ev">The <see cref="Scp173CreatingTantrumEventArgs" /> instance.</param>
        public static void OnPlacingTantrum(Scp173CreatingTantrumEventArgs ev)
        {
            if (!PlacingTantrum.Patched)
                return;

            API.Features.Player player = API.Features.Player.Get(ev.Player.ReferenceHub);

            // The tantrum hazard does not exist yet when this event fires, so it is passed as null (the property is obsolete for that reason).
            PlacingTantrumEventArgs exiledEv = new(player, null, player.Role.As<Scp173Role>().TantrumAbility.Cooldown, ev.IsAllowed);
            PlacingTantrum.InvokeSafely(exiledEv);

            ev.IsAllowed = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called before a using breakneck speeds.
        /// </summary>
        /// <param name="ev">The <see cref="Scp173BreakneckSpeedChangingEventArgs" /> instance.</param>
        public static void OnUsingBreakneckSpeeds(Scp173BreakneckSpeedChangingEventArgs ev)
        {
            if (!UsingBreakneckSpeeds.Patched)
                return;

            API.Features.Player player = API.Features.Player.Get(ev.Player?.ReferenceHub);

            if (player == null)
                return;

            // Turning on is allowed only when the ability is off cooldown, as in the removed EXILED patch.
            // Turning off is allowed by default: it also runs from ResetObject while the role changes, when the cached role may already be the new one.
            bool isReady = !ev.Active || (player.Role is Scp173Role scp173 && scp173.BreakneckSpeedsAbility.Cooldown.Remaining == 0);

            UsingBreakneckSpeedsEventArgs exiledEv = new(player, ev.Active, ev.IsAllowed && isReady);
            UsingBreakneckSpeeds.InvokeSafely(exiledEv);

            ev.IsAllowed = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called before Scp 173 is observed.
        /// </summary>
        /// <param name="ev">The <see cref="BeingObservedEventArgs" /> instance.</param>
        public static void OnBeingObserved(BeingObservedEventArgs ev) => BeingObserved.InvokeSafely(ev);

        /// <summary>
        /// Called before player starts looking at SCP-173.
        /// </summary>
        /// <param name="ev">The <see cref="Scp173AddingObserverEventArgs" /> instance.</param>
        public static void OnAddingObserver(Scp173AddingObserverEventArgs ev)
        {
            if (!AddingObserver.Patched)
                return;

            AddingObserverEventArgs exiledEv = new(API.Features.Player.Get(ev.Player.ReferenceHub), API.Features.Player.Get(ev.Target?.ReferenceHub), ev.IsAllowed);
            AddingObserver.InvokeSafely(exiledEv);

            ev.IsAllowed = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called after a player stops looking at SCP-173.
        /// </summary>
        /// <param name="ev">The <see cref="Scp173RemovedObserverEventArgs" /> instance.</param>
        public static void OnRemovedObserver(Scp173RemovedObserverEventArgs ev)
        {
            if (!RemovedObserver.Patched)
                return;

            RemovedObserver.InvokeSafely(new RemovedObserverEventArgs(API.Features.Player.Get(ev.Player.ReferenceHub), API.Features.Player.Get(ev.Target?.ReferenceHub)));
        }
    }
}