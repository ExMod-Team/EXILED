// -----------------------------------------------------------------------
// <copyright file="AttackedEventArgs.cs" company="ExMod Team">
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
    /// Contains information after SCP-953 successfully damages a player with a slash or a pounce.
    /// </summary>
    public class AttackedEventArgs : IScp953Event
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AttackedEventArgs"/> class.
        /// </summary>
        /// <param name="player"><inheritdoc cref="Player"/></param>
        /// <param name="target"><inheritdoc cref="Target"/></param>
        /// <param name="damageType"><inheritdoc cref="DamageType"/></param>
        /// <param name="damage"><inheritdoc cref="Damage"/></param>
        public AttackedEventArgs(Player player, Player target, Scp953DamageType damageType, float damage)
        {
            Player = player;
            Scp953 = player.Role.As<Scp953Role>();
            Target = target;
            DamageType = damageType;
            Damage = damage;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AttackedEventArgs"/> class.
        /// </summary>
        /// <param name="ev">The attack that dealt damage.</param>
        internal AttackedEventArgs(AttackingEventArgs ev)
            : this(ev.Player, ev.Target, ev.DamageType, ev.Damage)
        {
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
        /// Gets the damage submitted to the game.
        /// </summary>
        public float Damage { get; }
    }
}