// -----------------------------------------------------------------------
// <copyright file="Scp953.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Handlers
{
#pragma warning disable SA1623 // Property summary documentation should match accessors

    using Exiled.Events.EventArgs.Scp953;
    using Exiled.Events.Features;

    /// <summary>
    /// SCP-953 related events.
    /// </summary>
    public static class Scp953
    {
        /// <summary>
        /// Invoked before SCP-953 spends essence on a voluntary disguise or reveal request.
        /// </summary>
        public static Event<ChangingDisguiseEventArgs> ChangingDisguise { get; set; } = new();

        /// <summary>
        /// Invoked when SCP-953 changes its target form, even if the transition is still in progress.
        /// </summary>
        public static Event<ChangedDisguiseEventArgs> ChangedDisguise { get; set; } = new();

        /// <summary>
        /// Invoked after the pounce state changes.
        /// </summary>
        /// <remarks>
        /// The owning client predicts the jump. Use <see cref="PounceHit"/> to cancel a regular hit
        /// or <see cref="Grappling"/> to prevent a grab.
        /// </remarks>
        public static Event<PounceStateChangedEventArgs> PounceStateChanged { get; set; } = new();

        /// <summary>
        /// Invoked before a regular pounce hit grants Hume Shield and deals damage.
        /// </summary>
        public static Event<PounceHitEventArgs> PounceHit { get; set; } = new();

        /// <summary>
        /// Invoked before the server broadcasts the start of a slash.
        /// </summary>
        /// <remarks>
        /// Cancelling prevents the broadcast and hit, but the owning client already plays the animation locally.
        /// Use <see cref="Player.Hurting"/> to change the damage once a target is known.
        /// </remarks>
        public static Event<SlashEventArgs> Slash { get; set; } = new();

        /// <summary>
        /// Invoked after SCP-953 successfully damages a player with a slash.
        /// </summary>
        public static Event<SlashedEventArgs> Slashed { get; set; } = new();

        /// <summary>
        /// Invoked before SCP-953 grabs a player during a pounce.
        /// </summary>
        public static Event<GrapplingEventArgs> Grappling { get; set; } = new();

        /// <summary>
        /// Invoked after SCP-953 grabs a player during a pounce.
        /// </summary>
        public static Event<GrappledEventArgs> Grappled { get; set; } = new();

        /// <summary>
        /// Invoked before the server applies a grapple decision, including the default decision on timeout.
        /// </summary>
        public static Event<DecidingGrappleEventArgs> DecidingGrapple { get; set; } = new();

        /// <summary>
        /// Invoked before SCP-953 spends essence and activates Bewitch.
        /// </summary>
        public static Event<BewitchingEventArgs> Bewitching { get; set; } = new();

        /// <summary>
        /// Invoked after SCP-953 applies Bewitch to nearby targets.
        /// </summary>
        public static Event<BewitchedEventArgs> Bewitched { get; set; } = new();

        /// <summary>
        /// Invoked before SCP-953 starts entering Fox Hunt.
        /// </summary>
        public static Event<StartingFoxHuntEventArgs> StartingFoxHunt { get; set; } = new();

        /// <summary>
        /// Invoked after SCP-953 has fully entered Fox Hunt.
        /// </summary>
        public static Event<StartedFoxHuntEventArgs> StartedFoxHunt { get; set; } = new();

        /// <summary>
        /// Invoked when SCP-953 starts leaving Fox Hunt.
        /// </summary>
        public static Event<EndingFoxHuntEventArgs> EndingFoxHunt { get; set; } = new();

        /// <summary>
        /// Invoked after SCP-953 has fully left Fox Hunt.
        /// </summary>
        public static Event<EndedFoxHuntEventArgs> EndedFoxHunt { get; set; } = new();

        /// <summary>
        /// Invoked before SCP-953 gains essence.
        /// </summary>
        /// <remarks>
        /// Passive regeneration can raise this event every frame for each SCP-953.
        /// Use <see cref="GainingEssenceEventArgs.Reason"/> to distinguish sources.
        /// Setting <see cref="API.Features.Roles.Scp953Role.Essence"/> directly bypasses this event.
        /// </remarks>
        public static Event<GainingEssenceEventArgs> GainingEssence { get; set; } = new();

        /// <summary>
        /// Raises the <see cref="ChangingDisguise"/> event.
        /// </summary>
        /// <param name="ev">The <see cref="ChangingDisguiseEventArgs"/> instance.</param>
        public static void OnChangingDisguise(ChangingDisguiseEventArgs ev) => ChangingDisguise.InvokeSafely(ev);

        /// <summary>
        /// Raises the <see cref="ChangedDisguise"/> event.
        /// </summary>
        /// <param name="ev">The <see cref="ChangedDisguiseEventArgs"/> instance.</param>
        public static void OnChangedDisguise(ChangedDisguiseEventArgs ev) => ChangedDisguise.InvokeSafely(ev);

        /// <summary>
        /// Raises the <see cref="PounceStateChanged"/> event.
        /// </summary>
        /// <param name="ev">The <see cref="PounceStateChangedEventArgs"/> instance.</param>
        public static void OnPounceStateChanged(PounceStateChangedEventArgs ev) => PounceStateChanged.InvokeSafely(ev);

        /// <summary>
        /// Raises the <see cref="PounceHit"/> event.
        /// </summary>
        /// <param name="ev">The <see cref="PounceHitEventArgs"/> instance.</param>
        public static void OnPounceHit(PounceHitEventArgs ev) => PounceHit.InvokeSafely(ev);

        /// <summary>
        /// Raises the <see cref="Slash"/> event.
        /// </summary>
        /// <param name="ev">The <see cref="SlashEventArgs"/> instance.</param>
        public static void OnSlash(SlashEventArgs ev) => Slash.InvokeSafely(ev);

        /// <summary>
        /// Raises the <see cref="Slashed"/> event.
        /// </summary>
        /// <param name="ev">The <see cref="SlashedEventArgs"/> instance.</param>
        public static void OnSlashed(SlashedEventArgs ev) => Slashed.InvokeSafely(ev);

        /// <summary>
        /// Raises the <see cref="Grappling"/> event.
        /// </summary>
        /// <param name="ev">The <see cref="GrapplingEventArgs"/> instance.</param>
        public static void OnGrappling(GrapplingEventArgs ev) => Grappling.InvokeSafely(ev);

        /// <summary>
        /// Raises the <see cref="Grappled"/> event.
        /// </summary>
        /// <param name="ev">The <see cref="GrappledEventArgs"/> instance.</param>
        public static void OnGrappled(GrappledEventArgs ev) => Grappled.InvokeSafely(ev);

        /// <summary>
        /// Raises the <see cref="DecidingGrapple"/> event.
        /// </summary>
        /// <param name="ev">The <see cref="DecidingGrappleEventArgs"/> instance.</param>
        public static void OnDecidingGrapple(DecidingGrappleEventArgs ev) => DecidingGrapple.InvokeSafely(ev);

        /// <summary>
        /// Raises the <see cref="Bewitching"/> event.
        /// </summary>
        /// <param name="ev">The <see cref="BewitchingEventArgs"/> instance.</param>
        public static void OnBewitching(BewitchingEventArgs ev) => Bewitching.InvokeSafely(ev);

        /// <summary>
        /// Raises the <see cref="Bewitched"/> event.
        /// </summary>
        /// <param name="ev">The <see cref="BewitchedEventArgs"/> instance.</param>
        public static void OnBewitched(BewitchedEventArgs ev) => Bewitched.InvokeSafely(ev);

        /// <summary>
        /// Raises the <see cref="StartingFoxHunt"/> event.
        /// </summary>
        /// <param name="ev">The <see cref="StartingFoxHuntEventArgs"/> instance.</param>
        public static void OnStartingFoxHunt(StartingFoxHuntEventArgs ev) => StartingFoxHunt.InvokeSafely(ev);

        /// <summary>
        /// Raises the <see cref="StartedFoxHunt"/> event.
        /// </summary>
        /// <param name="ev">The <see cref="StartedFoxHuntEventArgs"/> instance.</param>
        public static void OnStartedFoxHunt(StartedFoxHuntEventArgs ev) => StartedFoxHunt.InvokeSafely(ev);

        /// <summary>
        /// Raises the <see cref="EndingFoxHunt"/> event.
        /// </summary>
        /// <param name="ev">The <see cref="EndingFoxHuntEventArgs"/> instance.</param>
        public static void OnEndingFoxHunt(EndingFoxHuntEventArgs ev) => EndingFoxHunt.InvokeSafely(ev);

        /// <summary>
        /// Raises the <see cref="EndedFoxHunt"/> event.
        /// </summary>
        /// <param name="ev">The <see cref="EndedFoxHuntEventArgs"/> instance.</param>
        public static void OnEndedFoxHunt(EndedFoxHuntEventArgs ev) => EndedFoxHunt.InvokeSafely(ev);

        /// <summary>
        /// Raises the <see cref="GainingEssence"/> event.
        /// </summary>
        /// <param name="ev">The <see cref="GainingEssenceEventArgs"/> instance.</param>
        public static void OnGainingEssence(GainingEssenceEventArgs ev) => GainingEssence.InvokeSafely(ev);
    }
}