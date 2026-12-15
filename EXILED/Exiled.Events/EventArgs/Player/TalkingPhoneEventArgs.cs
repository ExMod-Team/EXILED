// -----------------------------------------------------------------------
// <copyright file="TalkingPhoneEventArgs.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.EventArgs.Player
{
    using Exiled.API.Features;

    using Interfaces;

    /// <summary>
    /// Contains all information before a player talks through a phone.
    /// </summary>
    public class TalkingPhoneEventArgs : IPlayerEvent, IDeniableEvent
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TalkingPhoneEventArgs" /> class.
        /// </summary>
        /// <param name="player">
        /// <inheritdoc cref="Player" />
        /// </param>
        /// <param name="phone">
        /// <inheritdoc cref="Phone" />
        /// </param>
        /// <param name="volume">
        /// <inheritdoc cref="Volume" />
        /// </param>
        /// <param name="isAllowed">
        /// <inheritdoc cref="IsAllowed" />
        /// </param>
        public TalkingPhoneEventArgs(Player player, Phone phone, float volume, bool isAllowed = true)
        {
            Player = player;
            Phone = phone;
            Volume = volume;
            IsAllowed = isAllowed;
        }

        /// <summary>
        /// Gets the player who's talking through the phone.
        /// </summary>
        public Player Player { get; }

        /// <summary>
        /// Gets the phone the player is talking through.
        /// </summary>
        public Phone Phone { get; }

        /// <summary>
        /// Gets the player's transmit volume (0..1), based on the distance to the phone.
        /// </summary>
        public float Volume { get; }

        /// <summary>
        /// Gets or sets a value indicating whether the player can talk through the phone.
        /// </summary>
        public bool IsAllowed { get; set; }
    }
}