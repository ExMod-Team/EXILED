// -----------------------------------------------------------------------
// <copyright file="DecidingGrappleEventArgs.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.EventArgs.Scp953
{
    using Exiled.API.Features;
    using Exiled.API.Features.Roles;
    using Exiled.Events.EventArgs.Interfaces;

    using GrappleDecision = PlayerRoles.PlayableScps.Scp953.Scp953GrappleHandler.GrappleDecision;

    /// <summary>
    /// Contains information before SCP-953 acts on a grappled player.
    /// </summary>
    /// <remarks>
    /// Both decisions kill the target after the animation. Use <see cref="Handlers.Scp953.Grappling"/>
    /// to prevent the grab.
    /// </remarks>
    public class DecidingGrappleEventArgs : IScp953Event
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DecidingGrappleEventArgs"/> class.
        /// </summary>
        /// <param name="player"><inheritdoc cref="Player"/></param>
        /// <param name="target"><inheritdoc cref="Target"/></param>
        /// <param name="decision"><inheritdoc cref="Decision"/></param>
        public DecidingGrappleEventArgs(Player player, Player target, GrappleDecision decision)
        {
            Player = player;
            Scp953 = player.Role.As<Scp953Role>();
            Target = target;
            Decision = decision;
        }

        /// <inheritdoc/>
        public Player Player { get; }

        /// <inheritdoc/>
        public Scp953Role Scp953 { get; }

        /// <summary>
        /// Gets the grappled player, or <see langword="null"/> if they disconnected.
        /// </summary>
        public Player Target { get; }

        /// <summary>
        /// Gets or sets the grapple decision. Only <see cref="GrappleDecision.Kill"/> and
        /// <see cref="GrappleDecision.Disguise"/> are accepted.
        /// </summary>
        public GrappleDecision Decision
        {
            get;
            set
            {
                if (value is GrappleDecision.Kill or GrappleDecision.Disguise)
                    field = value;
            }
        }
    }
}