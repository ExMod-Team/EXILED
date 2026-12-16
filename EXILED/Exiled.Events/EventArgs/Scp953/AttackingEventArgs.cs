// -----------------------------------------------------------------------
// <copyright file="AttackingEventArgs.cs" company="ExMod Team">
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
    /// Contains information before SCP-953 damages a player with a slash or a pounce.
    /// </summary>
    public class AttackingEventArgs : IScp953Event, IDeniableEvent
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AttackingEventArgs"/> class.
        /// </summary>
        /// <param name="player"><inheritdoc cref="Player"/></param>
        /// <param name="target"><inheritdoc cref="Target"/></param>
        /// <param name="damageType"><inheritdoc cref="DamageType"/></param>
        /// <param name="damage"><inheritdoc cref="Damage"/></param>
        /// <param name="isAllowed"><inheritdoc cref="IsAllowed"/></param>
        public AttackingEventArgs(Player player, Player target, Scp953DamageType damageType, float damage, bool isAllowed = true)
        {
            Player = player;
            Scp953 = player.Role.As<Scp953Role>();
            Target = target;
            DamageType = damageType;
            Damage = damage;
            IsAllowed = isAllowed;
        }

        /// <inheritdoc/>
        public Player Player { get; }

        /// <inheritdoc/>
        public Scp953Role Scp953 { get; }

        /// <summary>
        /// Gets the player hit by SCP-953.
        /// </summary>
        public Player Target { get; }

        /// <summary>
        /// Gets the type of attack.
        /// </summary>
        public Scp953DamageType DamageType { get; }

        /// <summary>
        /// Gets or sets the damage to apply.
        /// </summary>
        public float Damage { get; set; }

        /// <inheritdoc/>
        public bool IsAllowed { get; set; }
    }
}