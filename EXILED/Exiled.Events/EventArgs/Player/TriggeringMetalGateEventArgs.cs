// -----------------------------------------------------------------------
// <copyright file="TriggeringMetalGateEventArgs.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.EventArgs.Player
{
    using Exiled.API.Features;
    using Exiled.API.Features.Hazards;
    using Exiled.Events.EventArgs.Interfaces;

    /// <summary>
    /// Contains information about a player triggering a metal gate before the server sends the alarm.
    /// </summary>
    public class TriggeringMetalGateEventArgs : IPlayerEvent, IMetalGateEvent, IDeniableEvent
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TriggeringMetalGateEventArgs"/> class.
        /// </summary>
        /// <param name="player"><inheritdoc cref="Player"/></param>
        /// <param name="metalGate"><inheritdoc cref="MetalGate"/></param>
        /// <param name="isAllowed"><inheritdoc cref="IsAllowed"/></param>
        public TriggeringMetalGateEventArgs(Player player, MetalGate metalGate, bool isAllowed = true)
        {
            Player = player;
            MetalGate = metalGate;
            IsAllowed = isAllowed;
        }

        /// <inheritdoc/>
        public Player Player { get; }

        /// <inheritdoc/>
        public MetalGate MetalGate { get; }

        /// <inheritdoc/>
        public bool IsAllowed { get; set; }
    }
}