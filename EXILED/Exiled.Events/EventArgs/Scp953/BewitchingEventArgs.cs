// -----------------------------------------------------------------------
// <copyright file="BewitchingEventArgs.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.EventArgs.Scp953
{
    using System.Collections.Generic;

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
        /// Gets the players who will be affected by Bewitch. Defaults to enemies within <see cref="AbilityRange"/>.
        /// </summary>
        /// <remarks>Players added by plugins bypass the usual team and distance checks.</remarks>
        public HashSet<Player> Players { get; } = new();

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
        /// <remarks>Setting the range resets <see cref="Players"/>. Set it before adding or removing players.</remarks>
        public float AbilityRange
        {
            get;
            set
            {
                field = value;
                Players.Clear();

                float rangeSquared = value * value;

                foreach (ReferenceHub hub in ReferenceHub.AllHubs)
                {
                    if (Scp953.BewitchAbility.IsValidTarget(hub, rangeSquared) && Player.TryGet(hub, out Player target))
                        Players.Add(target);
                }
            }
        }

        /// <inheritdoc/>
        public bool IsAllowed { get; set; }
    }
}