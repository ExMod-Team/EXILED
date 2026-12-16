// -----------------------------------------------------------------------
// <copyright file="ChangingChaosCarSettingsEventArgs.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.EventArgs.Player
{
    using Exiled.API.Features;
    using Exiled.API.Features.Roles;
    using Exiled.Events.EventArgs.Interfaces;

    /// <summary>
    /// Contains the settings requested by the driver. Changes made through <see cref="ChaosCarRole"/> bypass this event.
    /// </summary>
    public class ChangingChaosCarSettingsEventArgs : IPlayerEvent, IDeniableEvent
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ChangingChaosCarSettingsEventArgs"/> class.
        /// </summary>
        /// <param name="player"><inheritdoc cref="Player"/></param>
        /// <param name="freeFlight"><inheritdoc cref="FreeFlight"/></param>
        /// <param name="scale"><inheritdoc cref="Scale"/></param>
        /// <param name="motorTorque"><inheritdoc cref="MotorTorque"/></param>
        /// <param name="brakeTorque"><inheritdoc cref="BrakeTorque"/></param>
        /// <param name="isAllowed"><inheritdoc cref="IsAllowed"/></param>
        public ChangingChaosCarSettingsEventArgs(Player player, bool freeFlight, float scale, float motorTorque, float brakeTorque, bool isAllowed = true)
        {
            Player = player;
            ChaosCar = player.Role.As<ChaosCarRole>();
            FreeFlight = freeFlight;
            Scale = scale;
            MotorTorque = motorTorque;
            BrakeTorque = brakeTorque;
            IsAllowed = isAllowed;
        }

        /// <inheritdoc/>
        public Player Player { get; }

        /// <summary>
        /// Gets the car with its current settings.
        /// </summary>
        public ChaosCarRole ChaosCar { get; }

        /// <inheritdoc cref="ChaosCarRole.FreeFlight"/>
        public bool FreeFlight { get; set; }

        /// <inheritdoc cref="ChaosCarRole.Scale"/>
        public float Scale { get; set; }

        /// <inheritdoc cref="ChaosCarRole.MotorTorque"/>
        public float MotorTorque { get; set; }

        /// <inheritdoc cref="ChaosCarRole.BrakeTorque"/>
        public float BrakeTorque { get; set; }

        /// <inheritdoc/>
        public bool IsAllowed { get; set; }
    }
}