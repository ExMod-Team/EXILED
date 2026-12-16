// -----------------------------------------------------------------------
// <copyright file="ChaosCarRole.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.API.Features.Roles
{
    using Exiled.API.Interfaces;

    using PlayerRoles;
    using PlayerRoles.ChaosCar;
    using PlayerRoles.Subroutines;

    using UnityEngine;

    using ChaosCarGameRole = PlayerRoles.ChaosCar.ChaosCarRole;

    /// <summary>
    /// Represents the drivable Chaos Insurgency car.
    /// </summary>
    public class ChaosCarRole : Role, IWorldSpace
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
            Synchronizer = SubroutineModule.GetSubroutine<ChaosCarSynchronizer>();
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
        /// Gets the car's movement synchronizer.
        /// </summary>
        public ChaosCarSynchronizer Synchronizer { get; }

        /// <summary>
        /// Gets the last frame received by the synchronizer.
        /// </summary>
        /// <remarks>Until the current driver's first update, this may be the default frame or the previous driver's last frame.</remarks>
        public ChaosCarFrame LastFrame => Synchronizer._frameToSend;

        /// <summary>
        /// Gets a value indicating whether the driver is braking.
        /// </summary>
        public bool IsBraking => LastFrame.IsBraking;

        /// <summary>
        /// Gets the steering angle in degrees.
        /// </summary>
        public float SteeringAngle => LastFrame.SteeringAngle;

        /// <summary>
        /// Gets the car's pose relative to its parent transform.
        /// </summary>
        public Pose LocalPose => LastFrame.Pose;

        /// <summary>
        /// Gets the car's pose in world space.
        /// </summary>
        /// <remarks>Before the current driver's first update, <see cref="LastFrame"/> may contain default or stale data.</remarks>
        public Pose WorldPose
        {
            get
            {
                Transform parent = Base._sharedInstance.parent;
                return parent == null ? LocalPose : LocalPose.GetTransformedBy(parent);
            }
        }

        /// <inheritdoc/>
        /// <remarks>This value may be inaccurate until the current driver sends the first frame.</remarks>
        public Vector3 Position => WorldPose.position;

        /// <inheritdoc/>
        /// <remarks>This value may be inaccurate until the current driver sends the first frame.</remarks>
        public Quaternion Rotation => WorldPose.rotation;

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
            SendSettings();
        }

        /// <summary>
        /// Restores the default driving settings and synchronizes them with all clients.
        /// </summary>
        public void ResetSettings()
        {
            Settings.ResetObject();
            SendSettings();
        }

        /// <summary>
        /// Sends the current driving settings to all ready clients.
        /// </summary>
        public void SendSettings() => Settings.ServerSendRpc(true);
    }
}