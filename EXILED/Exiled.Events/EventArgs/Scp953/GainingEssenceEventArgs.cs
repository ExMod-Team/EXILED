// -----------------------------------------------------------------------
// <copyright file="GainingEssenceEventArgs.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.EventArgs.Scp953
{
    using Exiled.API.Features;
    using Exiled.API.Features.Roles;
    using Exiled.Events.EventArgs.Interfaces;

    /// <summary>
    /// Contains information before SCP-953 gains essence, including passive regeneration.
    /// </summary>
    public class GainingEssenceEventArgs : IScp953Event, IDeniableEvent
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GainingEssenceEventArgs"/> class.
        /// </summary>
        /// <param name="player"><inheritdoc cref="Player"/></param>
        /// <param name="amount"><inheritdoc cref="Amount"/></param>
        /// <param name="isAllowed"><inheritdoc cref="IsAllowed"/></param>
        public GainingEssenceEventArgs(Player player, float amount, bool isAllowed = true)
        {
            Player = player;
            Scp953 = player.Role.As<Scp953Role>();
            Amount = amount;
            IsAllowed = isAllowed;
        }

        /// <inheritdoc/>
        public Player Player { get; }

        /// <inheritdoc/>
        public Scp953Role Scp953 { get; }

        /// <summary>
        /// Gets or sets the amount of essence to add before the maximum is applied.
        /// </summary>
        public float Amount { get; set; }

        /// <inheritdoc/>
        public bool IsAllowed { get; set; }
    }
}