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
        /// Invoked before SCP-953 launches a charged pounce.
        /// </summary>
        public static Event<PouncingEventArgs> Pouncing { get; set; } = new();

        /// <summary>
        /// Invoked after the pounce state changes.
        /// </summary>
        public static Event<PounceStateChangedEventArgs> PounceStateChanged { get; set; } = new();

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
        /// Raises the <see cref="Pouncing"/> event.
        /// </summary>
        /// <param name="ev">The <see cref="PouncingEventArgs"/> instance.</param>
        public static void OnPouncing(PouncingEventArgs ev) => Pouncing.InvokeSafely(ev);

        /// <summary>
        /// Raises the <see cref="PounceStateChanged"/> event.
        /// </summary>
        /// <param name="ev">The <see cref="PounceStateChangedEventArgs"/> instance.</param>
        public static void OnPounceStateChanged(PounceStateChangedEventArgs ev) => PounceStateChanged.InvokeSafely(ev);
    }
}