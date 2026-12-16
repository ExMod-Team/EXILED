// -----------------------------------------------------------------------
// <copyright file="StartingFoxHuntEventArgs.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.EventArgs.Scp953
{
    using Exiled.API.Features;
    using Exiled.Events.EventArgs.Interfaces;

    using PlayerRoles.PlayableScps.Scp953;

    using Scp953Role = API.Features.Roles.Scp953Role;

    /// <summary>
    /// Contains information before SCP-953 starts entering Fox Hunt.
    /// </summary>
    public class StartingFoxHuntEventArgs : IScp953Event, IDeniableEvent
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="StartingFoxHuntEventArgs"/> class.
        /// </summary>
        /// <param name="player"><inheritdoc cref="Player"/></param>
        /// <param name="isAllowed"><inheritdoc cref="IsAllowed"/></param>
        public StartingFoxHuntEventArgs(Player player, bool isAllowed = true)
        {
            Player = player;
            Scp953 = player.Role.As<Scp953Role>();
            Cooldown = Scp953FoxHuntAbility.ManualExitCooldown;
            IsAllowed = isAllowed;
        }

        /// <inheritdoc/>
        public Player Player { get; }

        /// <inheritdoc/>
        public Scp953Role Scp953 { get; }

        /// <summary>
        /// Gets or sets the cooldown in seconds applied when SCP-953 manually exits this Fox Hunt.
        /// </summary>
        public float Cooldown { get; set; }

        /// <inheritdoc/>
        public bool IsAllowed { get; set; }
    }
}