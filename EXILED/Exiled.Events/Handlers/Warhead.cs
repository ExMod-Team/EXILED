// -----------------------------------------------------------------------
// <copyright file="Warhead.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Handlers
{
#pragma warning disable SA1623 // Property summary documentation should match accessors

    using Exiled.Events.EventArgs.Warhead;
    using Exiled.Events.Features;

    using LabApi.Events.Arguments.PlayerEvents;
    using LabApi.Events.Arguments.ServerEvents;
    using LabApi.Events.Arguments.WarheadEvents;

    /// <summary>
    /// Handles warhead related events.
    /// </summary>
    public class Warhead
    {
        /// <summary>
        /// Invoked before stopping the warhead.
        /// </summary>
        public static Event<StoppingEventArgs> Stopping { get; set; } = new();

        /// <summary>
        /// Invoked before starting the warhead.
        /// </summary>
        public static Event<StartingEventArgs> Starting { get; set; } = new();

        /// <summary>
        /// Invoked before changing the warhead lever status.
        /// </summary>
        public static Event<ChangingLeverStatusEventArgs> ChangingLeverStatus { get; set; } = new();

        /// <summary>
        /// Invoked after the warhead has been detonated.
        /// </summary>
        public static Event Detonated { get; set; } = new();

        /// <summary>
        /// Invoked before the DeadmanSwitch is Initiated.
        /// </summary>
        public static Event<DeadmanSwitchInitiatingEventArgs> DeadmanSwitchInitiating { get; set; } = new();

        /// <summary>
        /// Invoked before detonating the warhead.
        /// </summary>
        public static Event<DetonatingEventArgs> Detonating { get; set; } = new();

        /// <summary>
        /// Called before stopping the warhead.
        /// </summary>
        /// <param name="ev">The <see cref="WarheadStoppingEventArgs" /> instance.</param>
        public static void OnStopping(WarheadStoppingEventArgs ev)
        {
            if (!Stopping.Patched)
                return;

            StoppingEventArgs exiledEv = new(API.Features.Player.Get(ev.Player.ReferenceHub), ev.IsAllowed);
            Stopping.InvokeSafely(exiledEv);

            ev.IsAllowed = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called before starting the warhead.
        /// </summary>
        /// <param name="ev">The <see cref="WarheadStartingEventArgs" /> instance.</param>
        public static void OnStarting(WarheadStartingEventArgs ev)
        {
            if (!Starting.Patched)
                return;

            StartingEventArgs exiledEv = new(API.Features.Player.Get(ev.Player?.ReferenceHub), ev.IsAutomatic, ev.IsAllowed);
            Starting.InvokeSafely(exiledEv);

            ev.IsAutomatic = exiledEv.IsAuto;
            ev.IsAllowed = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called before changing the warhead lever status.
        /// </summary>
        /// <param name="ev">The <see cref="PlayerInteractingWarheadLeverEventArgs" /> instance.</param>
        public static void OnChangingLeverStatus(PlayerInteractingWarheadLeverEventArgs ev)
        {
            if (!ChangingLeverStatus.Patched)
                return;

            // LabAPI gives the state the lever switches to; EXILED exposes the state before the switch.
            ChangingLeverStatusEventArgs exiledEv = new(API.Features.Player.Get(ev.Player?.ReferenceHub), !ev.Enabled, ev.IsAllowed);
            ChangingLeverStatus.InvokeSafely(exiledEv);

            ev.IsAllowed = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called after the warhead has been detonated.
        /// </summary>
        /// <param name="ev">The <see cref="WarheadDetonatedEventArgs" /> instance.</param>
#pragma warning disable IDE0060 // The EXILED event has no arguments.
        public static void OnDetonated(WarheadDetonatedEventArgs ev)
#pragma warning restore IDE0060
        {
            if (!Detonated.Patched)
                return;

            Detonated.InvokeSafely();
        }

        /// <summary>
        /// Called before the deadman switch sequence starts.
        /// </summary>
        /// <param name="ev">The <see cref="DeadmanSequenceActivatingEventArgs"/> instance.</param>
        public static void OnDeadmanSwitchInitiating(DeadmanSequenceActivatingEventArgs ev)
        {
            if (!DeadmanSwitchInitiating.Patched)
                return;

            DeadmanSwitchInitiatingEventArgs exiledEv = new() { IsAllowed = ev.IsAllowed };
            DeadmanSwitchInitiating.InvokeSafely(exiledEv);

            ev.IsAllowed = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called before detonating the warhead.
        /// </summary>
        /// <param name="ev">The <see cref="WarheadDetonatingEventArgs"/> instance.</param>
        public static void OnDetonating(WarheadDetonatingEventArgs ev)
        {
            if (!Detonating.Patched)
                return;

            bool wasAllowed = ev.IsAllowed;

            DetonatingEventArgs exiledEv = new() { IsAllowed = ev.IsAllowed };
            Detonating.InvokeSafely(exiledEv);

            ev.IsAllowed = exiledEv.IsAllowed;

            if (!wasAllowed || exiledEv.IsAllowed)
                return;

            // Same as the removed EXILED patch: reset the countdown when an EXILED plugin cancels the detonation.
            AlphaWarheadController controller = AlphaWarheadController.Singleton;
            controller.Info.StartTime = 0.0;
            controller.NetworkInfo = controller.Info;
        }
    }
}