// -----------------------------------------------------------------------
// <copyright file="GainingEssenceEventArgs.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.EventArgs.Scp953
{
    using Exiled.API.Enums;
    using Exiled.API.Features;
    using Exiled.API.Features.Roles;
    using Exiled.Events.EventArgs.Interfaces;

    /// <summary>
    /// Contains information about an incoming essence gain for SCP-953.
    /// </summary>
    /// <remarks>
    /// Passive regeneration can create a new event argument every frame for each SCP-953.
    /// Setting <see cref="Scp953Role.Essence"/> directly bypasses this event.
    /// </remarks>
    public class GainingEssenceEventArgs : IScp953Event, IDeniableEvent
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GainingEssenceEventArgs"/> class.
        /// </summary>
        /// <param name="player"><inheritdoc cref="Player"/></param>
        /// <param name="amount"><inheritdoc cref="Amount"/></param>
        /// <param name="isAllowed"><inheritdoc cref="IsAllowed"/></param>
        /// <param name="reason"><inheritdoc cref="Reason"/></param>
        public GainingEssenceEventArgs(Player player, float amount, bool isAllowed = true, EssenceGainReason reason = EssenceGainReason.Unknown)
        {
            Player = player;
            Scp953 = player.Role.As<Scp953Role>();
            Amount = amount;
            IsAllowed = isAllowed;
            Reason = reason;

            if (Scp953 is not null && reason == EssenceGainReason.Unknown)
            {
                Reason = Scp953.NextEssenceGainReason;
                Scp953.NextEssenceGainReason = EssenceGainReason.Unknown;
            }
        }

        /// <inheritdoc/>
        public Player Player { get; }

        /// <inheritdoc/>
        public Scp953Role Scp953 { get; }

        /// <summary>
        /// Gets the reason for the essence gain.
        /// </summary>
        public EssenceGainReason Reason { get; }

        /// <summary>
        /// Gets or sets the amount of essence to add before the maximum is applied.
        /// </summary>
        public float Amount { get; set; }

        /// <inheritdoc/>
        public bool IsAllowed { get; set; }
    }
}