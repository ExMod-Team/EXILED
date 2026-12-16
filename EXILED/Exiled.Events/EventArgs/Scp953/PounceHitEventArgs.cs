// -----------------------------------------------------------------------
// <copyright file="PounceHitEventArgs.cs" company="ExMod Team">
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
    /// Contains information before SCP-953 lands a regular pounce hit without grappling.
    /// </summary>
    public class PounceHitEventArgs : IScp953Event, IDeniableEvent
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PounceHitEventArgs"/> class.
        /// </summary>
        /// <param name="player"><inheritdoc cref="Player"/></param>
        /// <param name="target"><inheritdoc cref="Target"/></param>
        /// <param name="isAllowed"><inheritdoc cref="IsAllowed"/></param>
        public PounceHitEventArgs(Player player, Player target, bool isAllowed = true)
        {
            Player = player;
            Scp953 = player.Role.As<Scp953Role>();
            Target = target;
            IsAllowed = isAllowed;
        }

        /// <inheritdoc/>
        public Player Player { get; }

        /// <inheritdoc/>
        public Scp953Role Scp953 { get; }

        /// <summary>
        /// Gets the player hit by the pounce.
        /// </summary>
        public Player Target { get; }

        /// <summary>
        /// Gets or sets the damage dealt by this hit.
        /// </summary>
        public float Damage { get; set; } = Scp953GrappleHandler.RegularHitDamage;

        /// <summary>
        /// Gets or sets the Hume Shield granted on hit.
        /// </summary>
        public float HumeShieldBonus { get; set; } = Scp953GrappleHandler.PounceHitHumeShieldBonus;

        /// <summary>
        /// Gets or sets the essence granted if this hit kills the target.
        /// </summary>
        public float EssenceBonus { get; set; } = Scp953GrappleHandler.PounceKillEssenceBonus;

        /// <inheritdoc/>
        public bool IsAllowed { get; set; }
    }
}