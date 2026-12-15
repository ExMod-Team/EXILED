// -----------------------------------------------------------------------
// <copyright file="Generator.cs" company="ExMod Team">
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

    using Exiled.API.Extensions;
    using Exiled.API.Interfaces;

    using Interactables.Interobjects.DoorUtils;

    using MapGeneration.Distributors;

    using UnityEngine;

    /// <summary>
    /// Wrapper class for <see cref="Scp079Generator"/>.
    /// </summary>
    public class Generator : IWrapper<Scp079Generator>, IWorldSpace
    {
        /// <summary>
        /// A <see cref="List{T}"/> of <see cref="Generator"/> on the map.
        /// </summary>
        internal static readonly Dictionary<Scp079Generator, Generator> Scp079GeneratorToGenerator = new(new ComponentsEqualityComparer());

        /// <summary>
        /// Initializes a new instance of the <see cref="Generator"/> class.
        /// </summary>
        /// <param name="generator">The <see cref="Scp079Generator"/>.</param>
        internal Generator(Scp079Generator generator)
        {
            Base = generator;
            Scp079GeneratorToGenerator.Add(generator, this);
        }

        /// <summary>
        /// Gets the prefab's type.
        /// </summary>
        public static PrefabType PrefabType => PrefabType.GeneratorStructure;

        /// <summary>
        /// Gets the prefab's object.
        /// </summary>
        public static GameObject PrefabObject => PrefabHelper.PrefabToGameObject[PrefabType];

        /// <summary>
        /// Gets a <see cref="IEnumerable{T}"/> of <see cref="Generator"/> which contains all the <see cref="Generator"/> instances.
        /// </summary>
        public static IReadOnlyCollection<Generator> List => Scp079GeneratorToGenerator.Values;

        /// <summary>
        /// Gets a randomly selected <see cref="Generator"/>.
        /// </summary>
        /// <returns>A randomly selected <see cref="Generator"/> object.</returns>
        public static Generator Random => List.Random();

        /// <summary>
        /// Gets the base <see cref="Scp079Generator"/>.
        /// </summary>
        public Scp079Generator Base { get; }

        /// <summary>
        /// Gets the <see cref="UnityEngine.GameObject"/> of the generator.
        /// </summary>
        public GameObject GameObject => Base.gameObject;

        /// <summary>
        /// Gets the <see cref="UnityEngine.Transform"/> of the generator.
        /// </summary>
        public Transform Transform => Base.transform;

        /// <summary>
        /// Gets the generator's <see cref="Room"/>.
        /// </summary>
        public Room Room => field ??= Room.FindParentRoom(GameObject);

        /// <summary>
        /// Gets or sets the generator's state.
        /// </summary>
        public GeneratorState State
        {
            get => (GeneratorState)Base.Network_flags;
            set => Base.Network_flags = (byte)value;
        }

        /// <summary>
        /// Gets or sets the generator's current time.
        /// </summary>
        public short CurrentTime
        {
            get => Base.Network_syncTime;
            set => Base.Network_syncTime = value;
        }

        /// <summary>
        /// Gets the generator's dropdown speed.
        /// </summary>
        public float DropdownSpeed => Base.DropdownSpeed;

        /// <summary>
        /// Gets a value indicating whether the generator is ready to be activated.
        /// </summary>
        public bool IsReady => Base.ActivationReady;

        /// <summary>
        /// Gets or sets a value indicating whether the generator is engaged.
        /// </summary>
        public bool IsEngaged
        {
            get => Base.Engaged;
            set => Base.Engaged = value;
        }

        /// <summary>
        /// Gets or sets a value indicating whether the generator is activating.
        /// </summary>
        public bool IsActivating
        {
            get => Base.Activating;
            set => Base.Activating = value;
        }

        /// <summary>
        /// Gets or sets a value indicating whether the generator is open.
        /// </summary>
        public bool IsOpen
        {
            get => GeneratorBase.HasFlag(Base.Network_flags, GeneratorBase.GeneratorFlags.Open);
            set => Base.ServerSetFlag(GeneratorBase.GeneratorFlags.Open, value);
        }

        /// <summary>
        /// Gets or sets a value indicating whether the generator is unlocked.
        /// </summary>
        public bool IsUnlocked
        {
            get => GeneratorBase.HasFlag(Base.Network_flags, GeneratorBase.GeneratorFlags.Unlocked);
            set => Base.ServerSetFlag(GeneratorBase.GeneratorFlags.Unlocked, value);
        }

        /// <summary>
        /// Gets or sets the generator's lever delay.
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
        /// Gets or sets the generator's activation time.
        /// </summary>
        public float ActivationTime
        {
            get => Base._totalActivationTime;
            set => Base._totalActivationTime = value;
        }

        /// <summary>
        /// Gets or sets the generator's deactivation time.
        /// </summary>
        public float DeactivationTime
        {
            get => Base._totalDeactivationTime;
            set => Base._totalDeactivationTime = value;
        }

        /// <summary>
        /// Gets or sets the cooldown to wait before toggling the generator's panel.
        /// </summary>
        public float TogglePanelCooldown
        {
            get => Base._doorToggleCooldownTime;
            set => Base._doorToggleCooldownTime = value;
        }

        /// <summary>
        /// Gets or sets the interaction cooldown to wait after unlocking the generator.
        /// </summary>
        public float UnlockCooldown
        {
            get => Base._unlockCooldownTime;
            set => Base._unlockCooldownTime = value;
        }

        /// <summary>
        /// Gets or sets the interaction cooldown to wait after failing the generator's unlock interaction.
        /// </summary>
        public float DeniedUnlockCooldown
        {
            get => Base._deniedCooldownTime;
            set => Base._deniedCooldownTime = value;
        }

        /// <summary>
        /// Gets or sets the last activator for the generator.
        /// </summary>
        public Player LastActivator
        {
            get => Player.Get(Base.LastActivator.Hub);
            set => Base.LastActivator = value.Footprint;
        }

        /// <summary>
        /// Gets or sets the position of the generator.
        /// </summary>
        public Vector3 Position
        {
            get => Transform.position;
            set
            {
                Transform.position = value;
                Map.Respawn(Base);
            }
        }

        /// <summary>
        /// Gets or sets the rotation of the generator.
        /// </summary>
        public Quaternion Rotation
        {
            get => Transform.rotation;
            set
            {
                Transform.rotation = value;
                Map.Respawn(Base);
            }
        }

        /// <summary>
        /// Gets or sets the required permissions to interact with the generator.
        /// </summary>
        public DoorPermissionFlags KeycardPermissions
        {
            get => Base._requiredPermission;
            set => Base._requiredPermission = value;
        }

        /// <summary>
        /// Spawns a <see cref="Generator"/>.
        /// </summary>
        /// <param name="position">The position to spawn it at.</param>
        /// <param name="rotation">The rotation to spawn it as.</param>
        /// <returns>The <see cref="Generator"/> that was spawned.</returns>
        public static Scp079Generator Spawn(Vector3 position, Quaternion? rotation = null) => PrefabHelper.Spawn<Scp079Generator>(PrefabType, position, rotation ?? Quaternion.identity);

        /// <summary>
        /// Gets the <see cref="Generator"/> belonging to the <see cref="Scp079Generator"/>, if any.
        /// </summary>
        /// <param name="scp079Generator">The <see cref="Scp079Generator"/> instance.</param>
        /// <returns>A <see cref="Generator"/> or <see langword="null"/> if not found.</returns>
        public static Generator Get(Scp079Generator scp079Generator)
        {
            if (scp079Generator == null)
                return null;

            if (Scp079GeneratorToGenerator.TryGetValue(scp079Generator, out Generator generator))
                return generator;

            return new(scp079Generator);
        }

        /// <summary>
        /// Gets a <see cref="IEnumerable{T}"/> of <see cref="Generator"/> given the specified <see cref="GeneratorState"/>.
        /// </summary>
        /// <param name="state">The <see cref="GeneratorState"/> to search for.</param>
        /// <returns>The <see cref="Generator"/> with the given <see cref="GeneratorState"/> or <see langword="null"/> if not found.</returns>
        public static IEnumerable<Generator> Get(GeneratorState state)
            => List.Where(generator => GeneratorBase.HasFlag(generator.Base.Network_flags, (GeneratorBase.GeneratorFlags)state));

        /// <summary>
        /// Gets a <see cref="IEnumerable{T}"/> of <see cref="Generator"/> filtered based on a predicate.
        /// </summary>
        /// <param name="predicate">The condition to satisfy.</param>
        /// <returns>A <see cref="IEnumerable{T}"/> of <see cref="Generator"/> which contains elements that satisfy the condition.</returns>
        public static IEnumerable<Generator> Get(Func<Generator, bool> predicate) => List.Where(predicate);

        /// <summary>
        /// Try-get a <see cref="Generator"/> belonging to the <see cref="Scp079Generator"/>, if any.
        /// </summary>
        /// <param name="scp079Generator">The <see cref="Scp079Generator"/> instance.</param>
        /// <param name="generator">A <see cref="Generator"/> or <see langword="null"/> if not found.</param>
        /// <returns>Whether a generator was found.</returns>
        public static bool TryGet(Scp079Generator scp079Generator, out Generator generator)
        {
            generator = Get(scp079Generator);
            return generator is not null;
        }

        /// <summary>
        /// Try-get a <see cref="IEnumerable{T}"/> of <see cref="Generator"/> given the specified <see cref="GeneratorState"/>.
        /// </summary>
        /// <param name="state">The <see cref="GeneratorState"/> to search for.</param>
        /// <param name="generators">A <see cref="IEnumerable{T}"/> of <see cref="Generator"/> matching the <see cref="GeneratorState"/>.</param>
        /// <returns>Whether at least one generator was found.</returns>
        public static bool TryGet(GeneratorState state, out IEnumerable<Generator> generators)
        {
            generators = Get(state);
            return generators.Any();
        }

        /// <summary>
        /// Try-get a <see cref="IEnumerable{T}"/> of <see cref="Generator"/> filtered based on a predicate.
        /// </summary>
        /// <param name="predicate">The condition to satisfy.</param>
        /// <param name="generators">A <see cref="IEnumerable{T}"/> of <see cref="Generator"/> which contains elements that satisfy the condition.</param>
        /// <returns>Whether at least one generator was found.</returns>
        public static bool TryGet(Func<Generator, bool> predicate, out IEnumerable<Generator> generators)
        {
            generators = Get(predicate);
            return generators.Any();
        }

        /// <summary>
        /// Denies the unlock.
        /// </summary>
        public void DenyUnlock() => Base.RpcDenied(DoorPermissionFlags.None);

        /// <summary>
        /// Denies the unlock.
        /// </summary>
        /// <param name="doorPermission">.</param>
        public void DenyUnlock(DoorPermissionFlags doorPermission) => Base.RpcDenied(doorPermission);

        /// <summary>
        /// Denies the unlock and resets the interaction cooldown.
        /// </summary>
        public void DenyUnlockAndResetCooldown()
        {
            InteractionCooldown = UnlockCooldown;
            DenyUnlock();
        }

        /// <summary>
        /// Sets the specified <see cref="DoorPermissionFlags"/> flag.
        /// </summary>
        /// <param name="flag">The flag to set.</param>
        /// <param name="isEnabled">A value indicating whether the flag is enabled.</param>
        public void SetPermissionFlag(DoorPermissionFlags flag, bool isEnabled)
        {
            DoorPermissionFlags permission = flag;

            Base._requiredPermission = Base._requiredPermission.ModifyFlags(isEnabled, permission);
        }

        /// <summary>
        /// Returns the Generator in a human-readable format.
        /// </summary>
        /// <returns>A string containing Generator-related data.</returns>
        public override string ToString() => $"{State} ({KeycardPermissions})";
    }
}