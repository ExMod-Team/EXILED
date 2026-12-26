// -----------------------------------------------------------------------
// <copyright file="Scp3114.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Handlers
{
#pragma warning disable SA1623 // Property summary documentation should match accessors

    using Exiled.Events.EventArgs.Scp3114;
    using Exiled.Events.Features;

    using LabApi.Events.Arguments.Scp3114Events;

    /// <summary>
    /// Scp3114 related events.
    /// </summary>
    public static class Scp3114
    {
        /// <summary>
        /// Invoked before disguising.
        /// </summary>
        public static Event<DisguisingEventArgs> Disguising { get; set; } = new();

        /// <summary>
        /// Invoked when disguised.
        /// </summary>
        public static Event<DisguisedEventArgs> Disguised { get; set; } = new();

        /// <summary>
        /// Invoked before trying to use a body.
        /// </summary>
        public static Event<TryUseBodyEventArgs> TryUseBody { get; set; } = new();

        /// <summary>
        /// Invoked when reveals.
        /// </summary>
        public static Event<RevealedEventArgs> Revealed { get; set; } = new();

        /// <summary>
        /// Invoked after SCP-3114 slaps a player.
        /// </summary>
        public static Event<SlappedEventArgs> Slapped { get; set; } = new();

        /// <summary>
        /// Invoked before reveals.
        /// </summary>
        public static Event<RevealingEventArgs> Revealing { get; set; } = new();

        /// <summary>
        /// Invoked before sending any SCP-3114 voicelines.
        /// </summary>
        public static Event<VoiceLinesEventArgs> VoiceLines { get; set; } = new();

        /// <summary>
        /// Invoked before SCP-3314 changes its dancing status.
        /// </summary>
        public static Event<DancingEventArgs> Dancing { get; set; } = new();

        /// <summary>
        /// Invoked before strangling a player.
        /// </summary>
        public static Event<StranglingEventArgs> Strangling { get; set; } = new();

        /// <summary>
        /// Called before diguising.
        /// </summary>
        /// <param name="ev">The <see cref="DisguisingEventArgs" /> instance.</param>
        public static void OnDisguising(DisguisingEventArgs ev) => Disguising.InvokeSafely(ev);

        /// <summary>
        /// Called after diguising.
        /// </summary>
        /// <param name="ev">The <see cref="DisguisedEventArgs" /> instance.</param>
        public static void OnDisguised(DisguisedEventArgs ev) => Disguised.InvokeSafely(ev);

        /// <summary>
        /// Called before trying to use a body.
        /// </summary>
        /// <param name="ev">The <see cref="TryUseBodyEventArgs" /> instance.</param>
        public static void OnTryUseBody(TryUseBodyEventArgs ev) => TryUseBody.InvokeSafely(ev);

        /// <summary>
        /// Called after reveals.
        /// </summary>
        /// <param name="ev">The <see cref="Scp3114RevealedEventArgs" /> instance.</param>
        public static void OnRevealed(Scp3114RevealedEventArgs ev)
        {
            if (!Revealed.Patched)
                return;

            Revealed.InvokeSafely(new RevealedEventArgs(API.Features.Player.Get(ev.Player.ReferenceHub), !ev.Forced));
        }

        /// <summary>
        /// Called after SCP-3114 slaps a player.
        /// </summary>
        /// <param name="ev">The <see cref="SlappedEventArgs" /> instance.</param>
        public static void OnSlapped(SlappedEventArgs ev) => Slapped.InvokeSafely(ev);

        /// <summary>
        /// Called before revealing.
        /// </summary>
        /// <param name="ev">The <see cref="Scp3114RevealingEventArgs" /> instance.</param>
        public static void OnRevealing(Scp3114RevealingEventArgs ev)
        {
            if (!Revealing.Patched)
                return;

            RevealingEventArgs exiledEv = new(API.Features.Player.Get(ev.Player.ReferenceHub), !ev.Forced, ev.IsAllowed);
            Revealing.InvokeSafely(exiledEv);

            ev.IsAllowed = exiledEv.IsAllowed;

            // A blocked timeout reveal leaves the timer expired, so the game would raise the event again every frame: restart the timer.
            // A blocked manual reveal needs nothing, the disguise keeps its remaining time.
            if (ev.Forced && !ev.IsAllowed && exiledEv.Scp3114 is { } scp3114)
            {
                scp3114.Identity.RemainingDuration.Trigger(scp3114.Identity._disguiseDurationSeconds);
                scp3114.Identity.ServerResendIdentity();
            }
        }

        /// <summary>
        ///    Called before sending any SCP-3114 voicelines.
        /// </summary>
        /// <param name="ev">The <see cref="VoiceLinesEventArgs" /> instance.</param>
        public static void OnVoiceLines(VoiceLinesEventArgs ev) => VoiceLines.InvokeSafely(ev);

        /// <summary>
        /// Called before SCP-3314 changes its dancing status.
        /// </summary>
        /// <param name="ev">The <see cref="DancingEventArgs"/> instance.</param>
        public static void OnDancing(DancingEventArgs ev) => Dancing.InvokeSafely(ev);

        /// <summary>
        /// Called before strangling a player.
        /// </summary>
        /// <param name="ev">The <see cref="StranglingEventArgs"/> instance.</param>
        public static void OnStrangling(StranglingEventArgs ev) => Strangling.InvokeSafely(ev);
    }
}