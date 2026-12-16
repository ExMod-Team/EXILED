// -----------------------------------------------------------------------
// <copyright file="ChaosCarRole.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.API.Features.Roles
{
    using PlayerRoles;
    using PlayerRoles.ChaosCar;
    using PlayerRoles.Subroutines;

    using UnityEngine;

    using ChaosCarGameRole = PlayerRoles.ChaosCar.ChaosCarRole;

    /// <summary>
    /// Represents the drivable Chaos Insurgency car.
    /// </summary>
    public class ChaosCarRole : Role
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ChaosCarRole"/> class.
        /// </summary>
        /// <param name="baseRole">The base <see cref="ChaosCarGameRole"/>.</param>
        internal ChaosCarRole(ChaosCarGameRole baseRole)
            : base(baseRole)
        {
            Base = baseRole;
            Settings = SubroutineModule.GetSubroutine<ChaosCarSettings>();
        }

        /// <inheritdoc/>
        public override RoleTypeId Type { get; } = RoleTypeId.DrivableChaosCar;

        /// <summary>
        /// Gets the base <see cref="ChaosCarGameRole"/>.
        /// </summary>
        public new ChaosCarGameRole Base { get; }

        /// <summary>
        /// Gets the car's subroutine manager.
        /// </summary>
        public SubroutineManagerModule SubroutineModule => Base.SubroutineModule;

        /// <summary>
        /// Gets the car's settings subroutine.
        /// </summary>
        public ChaosCarSettings Settings { get; }

        /// <summary>
        /// Gets the last frame reported by the driver, or the default frame before the first update.
        /// The pose is relative to the car's parent transform.
        /// </summary>
        public ChaosCarFrame LastFrame { get; internal set; }

        /// <summary>
        /// Gets or sets a value indicating whether the car can fly freely.
        /// </summary>
        public bool FreeFlight
        {
            get => Settings.FreeFlight;
            set => SetSettings(value, Scale, MotorTorque, BrakeTorque);
        }

        /// <summary>
        /// Gets or sets the car's scale.
        /// </summary>
        public float Scale
        {
            get => Settings.Scale;
            set => SetSettings(FreeFlight, value, MotorTorque, BrakeTorque);
        }

        /// <summary>
        /// Gets or sets the car's motor torque.
        /// </summary>
        public float MotorTorque
        {
            get => Settings.MotorTorque;
            set => SetSettings(FreeFlight, Scale, value, BrakeTorque);
        }

        /// <summary>
        /// Gets or sets the car's brake torque.
        /// </summary>
        public float BrakeTorque
        {
            get => Settings.BrakeTorque;
            set => SetSettings(FreeFlight, Scale, MotorTorque, value);
        }

        /// <summary>
        /// Applies the server limits and synchronizes all four settings in one RPC.
        /// </summary>
        /// <param name="freeFlight"><inheritdoc cref="FreeFlight"/></param>
        /// <param name="scale"><inheritdoc cref="Scale"/></param>
        /// <param name="motorTorque"><inheritdoc cref="MotorTorque"/></param>
        /// <param name="brakeTorque"><inheritdoc cref="BrakeTorque"/></param>
        public void SetSettings(bool freeFlight, float scale, float motorTorque, float brakeTorque)
        {
            Settings.FreeFlight = freeFlight;
            Settings.Scale = Mathf.Clamp(scale, ChaosCarSettings.ServerScaleRange.x, ChaosCarSettings.ServerScaleRange.y);
            Settings.MotorTorque = Mathf.Clamp(motorTorque, ChaosCarSettings.ServerMotorTorqueRange.x, ChaosCarSettings.ServerMotorTorqueRange.y);
            Settings.BrakeTorque = Mathf.Clamp(brakeTorque, ChaosCarSettings.ServerBrakeTorqueRange.x, ChaosCarSettings.ServerBrakeTorqueRange.y);
            Settings.ServerSendRpc(true);
        }

        /// <summary>
        /// Restores the default driving settings and synchronizes them with all clients.
        /// </summary>
        public void ResetSettings()
        {
            Settings.ResetObject();
            Settings.ServerSendRpc(true);
        }
    }
}