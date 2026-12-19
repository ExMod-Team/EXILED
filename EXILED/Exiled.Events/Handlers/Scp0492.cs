// -----------------------------------------------------------------------
// <copyright file="Scp0492.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Handlers
{
#pragma warning disable SA1623 // Property summary documentation should match accessors

    using Exiled.Events.EventArgs.Scp0492;
    using Exiled.Events.Features;

    using LabApi.Events.Arguments.Scp0492Events;

    /// <summary>
    /// <see cref="API.Features.Roles.Scp0492Role"/> related events.
    /// </summary>
    public class Scp0492
    {
        /// <summary>
        /// Invoked before a player triggers the bloodlust effect for 049-2.
        /// </summary>
        public static Event<TriggeringBloodlustEventArgs> TriggeringBloodlust { get; set; } = new();

        /// <summary>
        /// Called after 049-2 gets his benefits from consumed ability.
        /// </summary>
        public static Event<ConsumedCorpseEventArgs> ConsumedCorpse { get; set; } = new();

        /// <summary>
        /// Called before 049-2 gets his benefits from consuming ability.
        /// </summary>
        public static Event<ConsumingCorpseEventArgs> ConsumingCorpse { get; set; } = new();

        /// <summary>
        /// Called before a player triggers the bloodlust effect for 049-2.
        /// </summary>
        /// <param name="ev">The <see cref="TriggeringBloodlustEventArgs"/> instance.</param>
        public static void OnTriggeringBloodlust(TriggeringBloodlustEventArgs ev) => TriggeringBloodlust.InvokeSafely(ev);

        /// <summary>
        /// Invokes after 049-2 gets his benefits from consumed ability.
        /// </summary>
        /// <param name="ev">The <see cref="Scp0492ConsumingCorpseEventArgs"/> instance.</param>
        public static void OnConsumedCorpse(Scp0492ConsumingCorpseEventArgs ev)
        {
            if (!ConsumedCorpse.Patched)
                return;

            // The game heals by LabAPI's HealAmount right after this event, so ConsumeHeal is written back to it.
            ConsumedCorpseEventArgs exiledEv = new(ev.Player.ReferenceHub, ev.Ragdoll?.Base) { ConsumeHeal = ev.HealAmount };
            ConsumedCorpse.InvokeSafely(exiledEv);

            ev.HealAmount = exiledEv.ConsumeHeal;
        }

        /// <summary>
        /// Invokes before 049-2 gets his benefits from consuming ability.
        /// </summary>
        /// <param name="ev">The <see cref="Scp0492StartingConsumingCorpseEventArgs"/> instance.</param>
        public static void OnConsumingCorpse(Scp0492StartingConsumingCorpseEventArgs ev)
        {
            if (!ConsumingCorpse.Patched)
                return;

            ConsumingCorpseEventArgs exiledEv = new(ev.Player.ReferenceHub, ev.Ragdoll.Base, ev.Error);
            ConsumingCorpse.InvokeSafely(exiledEv);

            ev.Error = exiledEv.ErrorCode;
        }
    }
}