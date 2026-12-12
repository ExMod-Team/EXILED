// -----------------------------------------------------------------------
// <copyright file="Scp939.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Handlers
{
#pragma warning disable SA1623 // Property summary documentation should match accessors
    using Exiled.API.Features.Hazards;

    using Exiled.Events.EventArgs.Scp939;
    using Exiled.Events.Features;

    using LabApi.Events.Arguments.Scp939Events;

    /// <summary>
    /// Handles SCP-939 related events.
    /// </summary>
    public static class Scp939
    {
        /// <summary>
        /// Invoked before SCP-939 changes its target focus.
        /// </summary>
        public static Event<ChangingFocusEventArgs> ChangingFocus { get; set; } = new();

        /// <summary>
        /// Invoked before SCP-939 uses its lunge ability.
        /// </summary>
        public static Event<LungingEventArgs> Lunging { get; set; } = new();

        /// <summary>
        /// Invoked before SCP-939 uses its amnestic cloud ability.
        /// </summary>
        public static Event<PlacingAmnesticCloudEventArgs> PlacingAmnesticCloud { get; set; } = new();

        /// <summary>
        /// Invoked after SCP-939 used its amnestic cloud ability.
        /// </summary>
        public static Event<PlacedAmnesticCloudEventArgs> PlacedAmnesticCloud { get; set; } = new();

        /// <summary>
        /// Invoked after SCP-939 <see cref="AmnesticCloudHazard"/> is state updated.
        /// </summary>
        public static Event<UpdatedCloudStateEventArgs> UpdatedCloudState { get; set; } = new();

        /// <summary>
        /// Invoked before SCP-939 plays a stolen voice.
        /// </summary>
        public static Event<PlayingVoiceEventArgs> PlayingVoice { get; set; } = new();

        /// <summary>
        /// Invoked before footstep displayed to SCP-939.
        /// </summary>
        public static Event<PlayingFootstepEventArgs> PlayingFootstep { get; set; } = new();

        /// <summary>
        /// Invoked before SCP-939 will save Human voice.
        /// </summary>
        public static Event<SavingVoiceEventArgs> SavingVoice { get; set; } = new();

        /// <summary>
        /// Invoked before SCP-939 plays a sound effect.
        /// </summary>
        public static Event<PlayingSoundEventArgs> PlayingSound { get; set; } = new();

        /// <summary>
        /// Invoked after SCP-939 attack.
        /// </summary>
        /// <remarks>This event is calling only when attack doesn't have target.</remarks>
        public static Event<ClawedEventArgs> Clawed { get; set; } = new();

        /// <summary>
        /// Invoked before validating visibility.
        /// </summary>
        public static Event<ValidatingVisibilityEventArgs> ValidatingVisibility { get; set; } = new();

        /// <summary>
        /// Invoked before mimicry point is placed.
        /// </summary>
        public static Event<PlacingMimicPointEventArgs> PlacingMimicPoint { get; set; } = new();

        /// <summary>
        /// Called before SCP-939 changes its target focus.
        /// </summary>
        /// <param name="ev">The <see cref="ChangingFocusEventArgs" /> instance.</param>
        public static void OnChangingFocus(ChangingFocusEventArgs ev) => ChangingFocus.InvokeSafely(ev);

        /// <summary>
        /// Called before SCP-939 uses its lunge ability.
        /// </summary>
        /// <param name="ev">The <see cref="Scp939LungingEventArgs" /> instance.</param>
        public static void OnLunging(Scp939LungingEventArgs ev)
        {
            // LabAPI raises this for every lunge state change; EXILED only for the trigger.
            if (!Lunging.Patched || ev.LungeState != PlayerRoles.PlayableScps.Scp939.Scp939LungeState.Triggered)
                return;

            Lunging.InvokeSafely(new LungingEventArgs(API.Features.Player.Get(ev.Player.ReferenceHub)));
        }

        /// <summary>
        /// Called before SCP-939 uses its amnestic cloud ability.
        /// </summary>
        /// <param name="ev">The <see cref="PlacingAmnesticCloudEventArgs" /> instance.</param>
        public static void OnPlacingAmnesticCloud(PlacingAmnesticCloudEventArgs ev) => PlacingAmnesticCloud.InvokeSafely(ev);

        /// <summary>
        /// Called after SCP-939 used its amnestic cloud ability.
        /// </summary>
        /// <param name="ev">The <see cref="Scp939CreatedAmnesticCloudEventArgs" /> instance.</param>
        public static void OnPlacedAmnesticCloud(Scp939CreatedAmnesticCloudEventArgs ev)
        {
            if (!PlacedAmnesticCloud.Patched)
                return;

            PlacedAmnesticCloud.InvokeSafely(new PlacedAmnesticCloudEventArgs(ev.Player.ReferenceHub, ev.AmnesticCloud.Base));
        }

        /// <summary>
        /// Called after <see cref="AmnesticCloudHazard"/> is state updated.
        /// </summary>
        /// <param name="ev">The <see cref="UpdatedCloudStateEventArgs" /> instance.</param>
        public static void OnUpdatedCloudState(UpdatedCloudStateEventArgs ev) => UpdatedCloudState.InvokeSafely(ev);

        /// <summary>
        /// Called before SCP-939 plays a stolen voice.
        /// </summary>
        /// <param name="ev">The <see cref="PlacingAmnesticCloudEventArgs" /> instance.</param>
        public static void OnPlayingVoice(PlayingVoiceEventArgs ev) => PlayingVoice.InvokeSafely(ev);

        /// <summary>
        /// Called before SCP-939 plays a stolen voice.
        /// </summary>
        /// <param name="ev">The <see cref="PlacingAmnesticCloudEventArgs" /> instance.</param>
        public static void OnSavingVoice(SavingVoiceEventArgs ev) => SavingVoice.InvokeSafely(ev);

        /// <summary>
        /// Called before SCP-939 plays a sound.
        /// </summary>
        /// <param name="ev">The <see cref="PlayingSoundEventArgs"/> instance.</param>
        public static void OnPlayingSound(PlayingSoundEventArgs ev) => PlayingSound.InvokeSafely(ev);

        /// <summary>
        /// Called before footstep displayed to SCP-939.
        /// </summary>
        /// <param name="ev">The <see cref="PlayingFootstepEventArgs" /> instance.</param>
        public static void OnPlayingFootstep(PlayingFootstepEventArgs ev) => PlayingFootstep.InvokeSafely(ev);

        /// <summary>
        /// Called after SCP-939 attacks.
        /// </summary>
        /// <param name="ev">The <see cref="ClawedEventArgs"/> instance.</param>
        public static void OnClawed(ClawedEventArgs ev) => Clawed.InvokeSafely(ev);

        /// <summary>
        /// Called before validating visibility.
        /// </summary>
        /// <param name="ev">The <see cref="ValidatingVisibilityEventArgs"/> instance.</param>
        public static void OnValidatingVisibility(ValidatingVisibilityEventArgs ev) => ValidatingVisibility.InvokeSafely(ev);

        /// <summary>
        /// Called before mimicry point is placed.
        /// </summary>
        /// <param name="ev">The <see cref="PlacingMimicPointEventArgs"/> instance.</param>
        public static void OnPlacingMimicPoint(PlacingMimicPointEventArgs ev) => PlacingMimicPoint.InvokeSafely(ev);
    }
}