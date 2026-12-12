// -----------------------------------------------------------------------
// <copyright file="Scp096.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Handlers
{
#pragma warning disable SA1623 // Property summary documentation should match accessors

    using Exiled.Events.EventArgs.Scp096;
    using Exiled.Events.Features;

    using LabApi.Events.Arguments.Scp096Events;

    /// <summary>
    /// SCP-096 related events.
    /// </summary>
    public static class Scp096
    {
        /// <summary>
        /// Invoked before SCP-096 is enraged.
        /// </summary>
        public static Event<EnragingEventArgs> Enraging { get; set; } = new();

        /// <summary>
        /// Invoked before SCP-096 calms down.
        /// </summary>
        public static Event<CalmingDownEventArgs> CalmingDown { get; set; } = new();

        /// <summary>
        /// Invoked before adding a target to SCP-096.
        /// </summary>
        public static Event<AddingTargetEventArgs> AddingTarget { get; set; } = new();

        /// <summary>
        /// Invoked before removing a target from SCP-096.
        /// </summary>
        public static Event<RemovingTargetEventArgs> RemovingTarget { get; set; } = new();

        /// <summary>
        /// Invoked before SCP-096 begins prying open a gate.
        /// </summary>
        public static Event<StartPryingGateEventArgs> StartPryingGate { get; set; } = new();

        /// <summary>
        /// Invoked before SCP-096 begins charging.
        /// </summary>
        public static Event<ChargingEventArgs> Charging { get; set; } = new();

        /// <summary>
        /// Invoked before SCP-096 tries not to cry.
        /// </summary>
        public static Event<TryingNotToCryEventArgs> TryingNotToCry { get; set; } = new();

        /// <summary>
        /// Called before SCP-096 is enraged.
        /// </summary>
        /// <param name="ev">The <see cref="Scp096EnragingEventArgs" /> instance.</param>
        public static void OnEnraging(Scp096EnragingEventArgs ev)
        {
            if (!Enraging.Patched)
                return;

            EnragingEventArgs exiledEv = new(API.Features.Player.Get(ev.Player.ReferenceHub), ev.InitialDuration, ev.IsAllowed);
            Enraging.InvokeSafely(exiledEv);

            ev.InitialDuration = exiledEv.InitialDuration;
            ev.IsAllowed = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called before SCP-096 calms down.
        /// </summary>
        /// <param name="ev">The <see cref="CalmingDownEventArgs" /> instance.</param>
        public static void OnCalmingDown(CalmingDownEventArgs ev) => CalmingDown.InvokeSafely(ev);

        /// <summary>
        /// Called before adding a target to SCP-096.
        /// </summary>
        /// <param name="ev">The <see cref="Scp096AddingTargetEventArgs" /> instance.</param>
        public static void OnAddingTarget(Scp096AddingTargetEventArgs ev)
        {
            if (!AddingTarget.Patched)
                return;

            AddingTargetEventArgs exiledEv = new(API.Features.Player.Get(ev.Player.ReferenceHub), API.Features.Player.Get(ev.Target.ReferenceHub), ev.WasLooking, ev.IsAllowed);
            AddingTarget.InvokeSafely(exiledEv);

            ev.IsAllowed = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called before removing a target from SCP-096.
        /// </summary>
        /// <param name="ev">The <see cref="RemovingTargetEventArgs" /> instance.</param>
        public static void OnRemovingTarget(RemovingTargetEventArgs ev) => RemovingTarget.InvokeSafely(ev);

        /// <summary>
        /// Called before SCP-096 begins prying open a gate.
        /// </summary>
        /// <param name="ev">The <see cref="Scp096PryingGateEventArgs" /> instance.</param>
        public static void OnStartPryingGate(Scp096PryingGateEventArgs ev)
        {
            // LabAPI also raises this when the Gate.TryPry API is used without SCP-096 (the player can be null); the old patch only covered SCP-096's ability.
            if (!StartPryingGate.Patched || ev.Player?.Role != PlayerRoles.RoleTypeId.Scp096)
                return;

            StartPryingGateEventArgs exiledEv = new(API.Features.Player.Get(ev.Player.ReferenceHub), ev.Gate.Base, ev.IsAllowed);
            StartPryingGate.InvokeSafely(exiledEv);

            ev.IsAllowed = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called before SCP-096 begins charging.
        /// </summary>
        /// <param name="ev">The <see cref="Scp096ChargingEventArgs" /> instance.</param>
        public static void OnCharging(Scp096ChargingEventArgs ev)
        {
            if (!Charging.Patched)
                return;

            ChargingEventArgs exiledEv = new(API.Features.Player.Get(ev.Player.ReferenceHub), ev.IsAllowed);
            Charging.InvokeSafely(exiledEv);

            ev.IsAllowed = exiledEv.IsAllowed;
        }

        /// <summary>
        /// Called before SCP-096 starts trying not to cry.
        /// </summary>
        /// <param name="ev">The <see cref="Scp096TryingNotToCryEventArgs" /> instance.</param>
        public static void OnTryingNotToCry(Scp096TryingNotToCryEventArgs ev)
        {
            if (!TryingNotToCry.Patched)
                return;

            TryingNotToCryEventArgs exiledEv = new(API.Features.Player.Get(ev.Player.ReferenceHub), ev.IsAllowed);
            TryingNotToCry.InvokeSafely(exiledEv);

            ev.IsAllowed = exiledEv.IsAllowed;
        }
    }
}