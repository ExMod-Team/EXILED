// -----------------------------------------------------------------------
// <copyright file="InteractingPhoneEventArgs.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.EventArgs.Player
{
    using Exiled.API.Features;

    using Interfaces;

    /// <summary>
    /// Contains all information before a player interacts with a phone.
    /// </summary>
    public class InteractingPhoneEventArgs : IPlayerEvent, IDeniableEvent
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="InteractingPhoneEventArgs" /> class.
        /// </summary>
        /// <param name="player">
        /// <inheritdoc cref="Player" />
        /// </param>
        /// <param name="phone">
        /// <inheritdoc cref="Phone" />
        /// </param>
        /// <param name="colliderId">
        /// <inheritdoc cref="ColliderId" />
        /// </param>
        /// <param name="isAllowed">
        /// <inheritdoc cref="IsAllowed" />
        /// </param>
        public InteractingPhoneEventArgs(Player player, Phone phone, byte colliderId, bool isAllowed = true)
        {
            Player = player;
            Phone = phone;
            ColliderId = colliderId;
            IsAllowed = isAllowed;
        }

        /// <summary>
        /// Gets the player who's interacting with the phone.
        /// </summary>
        public Player Player { get; }

        /// <summary>
        /// Gets the phone being interacted with.
        /// </summary>
        public Phone Phone { get; }

        /// <summary>
        /// Gets the id of the collider used for the interaction.
        /// </summary>
        public byte ColliderId { get; }

        /// <summary>
        /// Gets or sets a value indicating whether the player can interact with the phone.
        /// </summary>
        public bool IsAllowed { get; set; }
    }
}