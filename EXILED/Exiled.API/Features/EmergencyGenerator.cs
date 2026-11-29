// -----------------------------------------------------------------------
// <copyright file="EmergencyGenerator.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.API.Features
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Enums;

    using Exiled.API.Interfaces;

    using Interactables.Interobjects.DoorUtils;

    using MapGeneration.Distributors;

    using UnityEngine;

    using BaseEmergencyGenerator = MapGeneration.Distributors.EmergencyGenerator;

    /// <summary>
    /// Wrapper class for <see cref="BaseEmergencyGenerator"/>.
    /// </summary>
    public class EmergencyGenerator : IWrapper<BaseEmergencyGenerator>, IWorldSpace, IStructureSync
    {
        /// <summary>
        /// A <see cref="List{T}"/> of <see cref="EmergencyGenerator"/> on the map.
        /// </summary>
        internal static readonly Dictionary<BaseEmergencyGenerator, EmergencyGenerator> BaseEmergencyGeneratorToEmergencyGenerator = new(new ComponentsEqualityComparer());

        /// <summary>
        /// Initializes a new instance of the <see cref="EmergencyGenerator"/> class.
        /// </summary>
        /// <param name="baseEmergencyGenerator">The <see cref="BaseEmergencyGenerator"/>.</param>
        internal EmergencyGenerator(BaseEmergencyGenerator baseEmergencyGenerator)
        {
            Base = baseEmergencyGenerator;
            PositionSync = baseEmergencyGenerator.GetComponent<SpawnableStructure>();
            BaseEmergencyGeneratorToEmergencyGenerator.Add(baseEmergencyGenerator, this);
        }

        /// <summary>
        /// Gets a <see cref="IEnumerable{T}"/> of <see cref="EmergencyGenerator"/> which contains all the <see cref="EmergencyGenerator"/> instances.
        /// </summary>
        public static IReadOnlyCollection<EmergencyGenerator> List => BaseEmergencyGeneratorToEmergencyGenerator.Values;

        /// <summary>
        /// Gets the base <see cref="BaseEmergencyGenerator"/>.
        /// </summary>
        public BaseEmergencyGenerator Base { get; }

        /// <summary>
        /// Gets the <see cref="UnityEngine.GameObject"/> of the emergencyGenerator.
        /// </summary>
        public GameObject GameObject => Base.gameObject;

        /// <summary>
        /// Gets the <see cref="UnityEngine.Transform"/> of the emergencyGenerator.
        /// </summary>
        public Transform Transform => Base.transform;

        /// <summary>
        /// Gets the emergencyGenerator's <see cref="Room"/>.
        /// </summary>
        public Room Room => field ??= Room.FindParentRoom(GameObject);

        /// <summary>
        /// Gets or sets the emergencyGenerator' state.
        /// </summary>
        public GeneratorState State
        {
            get => (GeneratorState)Base.Network_flags;
            set => Base.Network_flags = (byte)value;
        }

        /// <summary>
        /// Gets or sets the emergencyGenerator's current time.
        /// </summary>
        public short CurrentTime
        {
            get => Base.Network_syncTime;
            set => Base.Network_syncTime = value;
        }

        /// <summary>
        /// Gets the emergencyGenerator's dropdown speed.
        /// </summary>
        public float DropdownSpeed => Base.DropdownSpeed;

        /// <summary>
        /// Gets a value indicating whether the emergencyGenerator is ready to be activated.
        /// </summary>
        public bool IsReady => Base.ActivationReady;

        /// <summary>
        /// Gets or sets a value indicating whether the emergencyGenerator is engaged.
        /// </summary>
        public bool IsEngaged
        {
            get => Base.Engaged;
            set => Base.Engaged = value;
        }

        /// <summary>
        /// Gets or sets a value indicating whether the emergencyGenerator is activating.
        /// </summary>
        public bool IsActivating
        {
            get => Base.Activating;
            set => Base.Activating = value;
        }

        /// <summary>
        /// Gets or sets a value indicating whether the emergencyGenerator is open.
        /// </summary>
        public bool IsOpen
        {
            get => Base.HasFlag(Base.Network_flags, BaseEmergencyGenerator.GeneratorFlags.Open);
            set => Base.ServerSetFlag(BaseEmergencyGenerator.GeneratorFlags.Open, value);
        }

        /// <summary>
        /// Gets or sets a value indicating whether the emergencyGenerator is unlocked.
        /// </summary>
        public bool IsUnlocked
        {
            get => Base.HasFlag(Base.Network_flags, BaseEmergencyGenerator.GeneratorFlags.Unlocked);
            set => Base.ServerSetFlag(BaseEmergencyGenerator.GeneratorFlags.Unlocked, value);
        }

        /// <summary>
        /// Gets or sets the emergencyGenerator's lever delay.
        /// </summary>
        public float LeverDelay
        {
            get => Base._leverDelay;
            set => Base._leverDelay = value;
        }

        /// <summary>
        /// Gets or sets current interaction cooldown.
        /// </summary>
        public float InteractionCooldown
        {
            get => Base._targetCooldown;
            set => Base._targetCooldown = value;
        }

        /// <summary>
        /// Gets or sets the emergencyGenerator's activation time.
        /// </summary>
        public float ActivationTime
        {
            get => Base._totalActivationTime;
            set => Base._totalActivationTime = value;
        }

        /// <summary>
        /// Gets or sets the emergencyGenerator's deactivation time.
        /// </summary>
        public float DeactivationTime
        {
            get => Base._totalDeactivationTime;
            set => Base._totalDeactivationTime = value;
        }

        /// <summary>
        /// Gets or sets the cooldown to wait before toggling the emergencyGenerator's panel.
        /// </summary>
        public float TogglePanelCooldown
        {
            get => Base._doorToggleCooldownTime;
            set => Base._doorToggleCooldownTime = value;
        }

        /// <summary>
        /// Gets or sets the interaction cooldown to wait after unlocking the emergencyGenerator.
        /// </summary>
        public float UnlockCooldown
        {
            get => Base._unlockCooldownTime;
            set => Base._unlockCooldownTime = value;
        }

        /// <summary>
        /// Gets or sets the interaction cooldown to wait after failing the emergencyGenerator's unlock interaction.
        /// </summary>
        public float DeniedUnlockCooldown
        {
            get => Base._deniedCooldownTime;
            set => Base._deniedCooldownTime = value;
        }

        /// <summary>
        /// Gets or sets the last activator for the emergencyGenerator.
        /// </summary>
        public Player LastActivator
        {
            get => Player.Get(Base.LastActivator.Hub);
            set => Base.LastActivator = value.Footprint;
        }

        /// <summary>
        /// Gets or sets the position of the emergencyGenerator.
        /// </summary>
        public Vector3 Position
        {
            get => Base.transform.position;
            set
            {
                Base.transform.position = value;
                ((IStructureSync)this).Respawn();
            }
        }

        /// <summary>
        /// Gets or sets the rotation of the emergencyGenerator.
        /// </summary>
        /// <remarks>The setter only works in the y-axis (left to right) due to base game limitations.</remarks>
        public Quaternion Rotation
        {
            get => Base.transform.rotation;
            set
            {
                Base.transform.rotation = Quaternion.Euler(0, value.eulerAngles.y, 0);
                ((IStructureSync)this).Respawn();
            }
        }

        /// <inheritdoc cref="IStructureSync.PositionSync"/>
        public SpawnableStructure PositionSync { get; }

        /// <summary>
        /// Gets or sets the required permissions to interact with the emergencyGenerator.
        /// </summary>
        public KeycardPermissions KeycardPermissions
        {
            get => (KeycardPermissions)Base._requiredPermission;
            set => Base._requiredPermission = (DoorPermissionFlags)value;
        }

        /// <summary>
        /// Gets the <see cref="EmergencyGenerator"/> belonging to the <see cref="BaseEmergencyGenerator"/>, if any.
        /// </summary>
        /// <param name="baseEmergencyGenerator">The <see cref="BaseEmergencyGenerator"/> instance.</param>
        /// <returns>A <see cref="EmergencyGenerator"/> or <see langword="null"/> if not found.</returns>
        public static EmergencyGenerator Get(BaseEmergencyGenerator baseEmergencyGenerator)
        {
            if (baseEmergencyGenerator == null)
                return null;

            if (BaseEmergencyGeneratorToEmergencyGenerator.TryGetValue(baseEmergencyGenerator, out EmergencyGenerator emergencyGenerator))
                return emergencyGenerator;

            return new(baseEmergencyGenerator);
        }

        /// <summary>
        /// Gets a <see cref="IEnumerable{T}"/> of <see cref="EmergencyGenerator"/> given the specified <see cref="GeneratorState"/>.
        /// </summary>
        /// <param name="state">The <see cref="GeneratorState"/> to search for.</param>
        /// <returns>The <see cref="EmergencyGenerator"/> with the given <see cref="GeneratorState"/> or <see langword="null"/> if not found.</returns>
        public static IEnumerable<EmergencyGenerator> Get(GeneratorState state)
            => List.Where(emergencyGenerator => emergencyGenerator.Base.HasFlag(emergencyGenerator.Base.Network_flags, (BaseEmergencyGenerator.GeneratorFlags)state));

        /// <summary>
        /// Gets a <see cref="IEnumerable{T}"/> of <see cref="EmergencyGenerator"/> filtered based on a predicate.
        /// </summary>
        /// <param name="predicate">The condition to satify.</param>
        /// <returns>A <see cref="IEnumerable{T}"/> of <see cref="EmergencyGenerator"/> which contains elements that satify the condition.</returns>
        public static IEnumerable<EmergencyGenerator> Get(Func<EmergencyGenerator, bool> predicate) => List.Where(predicate);

        /// <summary>
        /// Try-get a <see cref="EmergencyGenerator"/> belonging to the <see cref="BaseEmergencyGenerator"/>, if any.
        /// </summary>
        /// <param name="baseEmergencyGenerator">The <see cref="BaseEmergencyGenerator"/> instance.</param>
        /// <param name="emergencyGenerator">A <see cref="EmergencyGenerator"/> or <see langword="null"/> if not found.</param>
        /// <returns>Whether a emergencyGenerator was found.</returns>
        public static bool TryGet(BaseEmergencyGenerator baseEmergencyGenerator, out EmergencyGenerator emergencyGenerator)
        {
            emergencyGenerator = Get(baseEmergencyGenerator);
            return emergencyGenerator is not null;
        }

        /// <summary>
        /// Try-get a <see cref="IEnumerable{T}"/> of <see cref="EmergencyGenerator"/> given the specified <see cref="GeneratorState"/>.
        /// </summary>
        /// <param name="state">The <see cref="GeneratorState"/> to search for.</param>
        /// <param name="emergencyGenerators">A <see cref="IEnumerable{T}"/> of <see cref="EmergencyGenerator"/> matching the <see cref="GeneratorState"/>.</param>
        /// <returns>Whether at least one emergencyGenerator was found.</returns>
        public static bool TryGet(GeneratorState state, out IEnumerable<EmergencyGenerator> emergencyGenerators)
        {
            emergencyGenerators = Get(state);
            return emergencyGenerators.Any();
        }

        /// <summary>
        /// Try-get a <see cref="IEnumerable{T}"/> of <see cref="EmergencyGenerator"/> filtered based on a predicate.
        /// </summary>
        /// <param name="predicate">The condition to satify.</param>
        /// <param name="emergencyGenerators">A <see cref="IEnumerable{T}"/> of <see cref="EmergencyGenerator"/> which contains elements that satify the condition.</param>
        /// <returns>Whether at least one emergencyGenerator was found.</returns>
        public static bool TryGet(Func<EmergencyGenerator, bool> predicate, out IEnumerable<EmergencyGenerator> emergencyGenerators)
        {
            emergencyGenerators = Get(predicate);
            return emergencyGenerators.Any();
        }

        /// <summary>
        /// Denies the unlock.
        /// </summary>
        public void DenyUnlock() => Base.RpcDenied(DoorPermissionFlags.None);

        /// <summary>
        /// Denies the unlock.
        /// </summary>
        /// <param name="doorPermission">.</param>
        public void DenyUnlock(KeycardPermissions doorPermission) => Base.RpcDenied((Interactables.Interobjects.DoorUtils.DoorPermissionFlags)doorPermission);

        /// <summary>
        /// Denies the unlock and resets the interaction cooldown.
        /// </summary>
        public void DenyUnlockAndResetCooldown()
        {
            InteractionCooldown = UnlockCooldown;
            DenyUnlock();
        }

        /// <summary>
        /// Sets the specified <see cref="KeycardPermissions"/> flag.
        /// </summary>
        /// <param name="flag">The flag to set.</param>
        /// <param name="isEnabled">A value indicating whether the flag is enabled.</param>
        public void SetPermissionFlag(KeycardPermissions flag, bool isEnabled)
        {
            DoorPermissionFlags permission = (DoorPermissionFlags)flag;

            if (isEnabled)
                Base._requiredPermission |= permission;
            else
                Base._requiredPermission &= ~permission;
        }

        /// <summary>
        /// Returns the EmergencyGenerator in a human-readable format.
        /// </summary>
        /// <returns>A string containing EmergencyGenerator-related data.</returns>
        public override string ToString() => $"{State} ({KeycardPermissions})";
    }
}