// -----------------------------------------------------------------------
// <copyright file="BewitchingEventArgs.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.EventArgs.Scp953
{
    using System.Collections.Generic;
    using System.Linq;

    using Exiled.API.Features;
    using Exiled.API.Features.Roles;
    using Exiled.Events.EventArgs.Interfaces;

    /// <summary>
    /// Contains information before SCP-953 spends essence and activates Bewitch.
    /// </summary>
    public class BewitchingEventArgs : IScp953Event, IDeniableEvent
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BewitchingEventArgs"/> class.
        /// </summary>
        /// <param name="player"><inheritdoc cref="Player"/></param>
        /// <param name="isAllowed"><inheritdoc cref="IsAllowed"/></param>
        public BewitchingEventArgs(Player player, bool isAllowed = true)
        {
            Player = player;
            Scp953 = player.Role.As<Scp953Role>();
            Players = ReferenceHub.AllHubs.Select(Player.Get).Where(target => target is not null && target != player).ToHashSet();
            EssenceCost = Scp953.BewitchAbility.EssenceCost;
            UsageCooldown = Scp953.BewitchAbility.OnUsageCooldown;
            AbilityRange = Scp953.BewitchAbility.AbilityRange;
            IsAllowed = isAllowed;
        }

        /// <inheritdoc/>
        public Player Player { get; }

        /// <inheritdoc/>
        public Scp953Role Scp953 { get; }

        /// <summary>
        /// Gets the candidates for Bewitch, excluding the caster.
        /// The game still checks whether each candidate is an enemy within <see cref="AbilityRange"/>.
        /// </summary>
        public HashSet<Player> Players { get; }

        /// <summary>
        /// Gets or sets the essence spent on this use of Bewitch.
        /// </summary>
        public float EssenceCost { get; set; }

        /// <summary>
        /// Gets or sets the cooldown in seconds after using Bewitch.
        /// </summary>
        public float UsageCooldown { get; set; }

        /// <summary>
        /// Gets or sets the range of Bewitch in meters.
        /// </summary>
        public float AbilityRange { get; set; }

        /// <inheritdoc/>
        public bool IsAllowed { get; set; }

        /// <summary>
        /// Gets the hubs of the remaining Bewitch candidates.
        /// </summary>
        internal HashSet<ReferenceHub> PlayerHubs => Players.Select(player => player.ReferenceHub).ToHashSet();
    }
}