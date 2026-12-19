// -----------------------------------------------------------------------
// <copyright file="MetalGate.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.API.Features.Hazards
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Exiled.API.Features.Core;
    using Exiled.API.Features.Pickups;
    using Exiled.API.Interfaces;

    using global::Hazards;

    using PlayerRoles;

    using UnityEngine;

    /// <summary>
    /// A wrapper for <see cref="MetalGateHazard"/>.
    /// </summary>
    public class MetalGate : TypeCastObject<MetalGate>, IWrapper<MetalGateHazard>, IWorldSpace
    {
        /// <summary>
        /// <see cref="Dictionary{TKey,TValue}"/> with <see cref="MetalGateHazard"/> to it's <see cref="Hazard"/>.
        /// </summary>
        internal static readonly Dictionary<MetalGateHazard, MetalGate> MetalGateHazardToMetalGate = new(new ComponentsEqualityComparer());

        /// <summary>
        /// Initializes a new instance of the <see cref="MetalGate"/> class.
        /// </summary>
        /// <param name="hazard">The <see cref="MetalGateHazard"/> instance.</param>
        public MetalGate(MetalGateHazard hazard)
        {
            Base = hazard;
            MetalGateHazardToMetalGate.Add(hazard, this);
        }

        /// <summary>
        /// Gets the list of all <see cref="MetalGate"/>.
        /// </summary>
        public static IReadOnlyCollection<MetalGate> List => MetalGateHazardToMetalGate.Values;

        /// <summary>
        /// Gets the <see cref="MetalGateHazard"/>.
        /// </summary>
        public MetalGateHazard Base { get; }

        /// <summary>
        /// Gets the gate's <see cref="UnityEngine.GameObject"/>.
        /// </summary>
        public GameObject GameObject => Base.gameObject;

        /// <summary>
        /// Gets the gate's <see cref="UnityEngine.Transform"/>.
        /// </summary>
        public Transform Transform => Base.transform;

        /// <summary>
        /// Gets or sets the metal gate's position.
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
        /// Gets or sets the metal gate's rotation.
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
        /// Gets the room at the gate's current position, or <see langword="null"/> if none is found.
        /// </summary>
        public Room Room => Room.Get(Position);

        /// <summary>
        /// Gets or sets the teams that trigger the alarm regardless of their inventory.
        /// </summary>
        public Team[] Teams
        {
            get => Base.Teams;
            set => Base.Teams = value;
        }

        /// <summary>
        /// Gets or sets the roles that trigger the alarm regardless of their inventory.
        /// </summary>
        public RoleTypeId[] Roles
        {
            get => Base.Roles;
            set => Base.Roles = value;
        }

        /// <summary>
        /// Gets or sets a value indicating whether <see cref="RoleTypeId.Scp3114"/> or
        /// <see cref="RoleTypeId.Scp953"/> trigger the gate as if they were disguised.
        /// </summary>
        public bool TriggerOnDisguisedRoles
        {
            get => Base.TriggerOnDisguisedRoles;
            set => Base.TriggerOnDisguisedRoles = value;
        }

        /// <summary>
        /// Gets or sets the callback for manual alarms requested for a player.
        /// </summary>
        internal static Func<MetalGate, Player, bool> PlayerAlarmRequested { get; set; }

        /// <summary>
        /// Gets or sets the callback for manual alarms requested for a pickup.
        /// </summary>
        internal static Func<MetalGate, Pickup, bool> PickupAlarmRequested { get; set; }

        /// <summary>
        /// Gets the wrapper for a <see cref="MetalGateHazard"/>.
        /// </summary>
        /// <param name="hazard">The base-game gate.</param>
        /// <returns>The corresponding <see cref="MetalGate"/>, or <see langword="null"/> if the gate does not exist.</returns>
        public static MetalGate Get(MetalGateHazard hazard)
        {
            if (hazard == null)
                return null;

            return MetalGateHazardToMetalGate.TryGetValue(hazard, out MetalGate gate) ? gate : new MetalGate(hazard);
        }

        /// <summary>
        /// Gets the metal gates that match a predicate.
        /// </summary>
        /// <param name="predicate">The condition each gate must satisfy.</param>
        /// <returns>The matching metal gates.</returns>
        public static IEnumerable<MetalGate> Get(Func<MetalGate, bool> predicate) => List.Where(predicate);

        /// <summary>
        /// Tries to get the wrapper for a <see cref="MetalGateHazard"/>.
        /// </summary>
        /// <param name="hazard">The base-game gate.</param>
        /// <param name="gate">The corresponding <see cref="MetalGate"/>, or <see langword="null"/> if the gate does not exist.</param>
        /// <returns>Whether the metal gate was found.</returns>
        public static bool TryGet(MetalGateHazard hazard, out MetalGate gate) => (gate = Get(hazard)) is not null;

        /// <summary>
        /// Tries to get the metal gates that match a predicate.
        /// </summary>
        /// <param name="predicate">The condition each gate must satisfy.</param>
        /// <param name="gates">The matching metal gates.</param>
        /// <returns>Whether at least one metal gate was found.</returns>
        public static bool TryGet(Func<MetalGate, bool> predicate, out IEnumerable<MetalGate> gates) => (gates = Get(predicate)).Any();

        /// <summary>
        /// Checks the player's role, team, items and ammunition against the gate's detection rules.
        /// <see cref="TriggerOnDisguisedRoles"/> controls which role and team the gate checks for disguised players.
        /// </summary>
        /// <param name="player">The player to check.</param>
        public void Detect(Player player) => Base.OnPlayerDetected(player.ReferenceHub);

        /// <summary>
        /// Checks the pickup for metal without applying the collision cooldown.
        /// </summary>
        /// <param name="pickup">The pickup to check.</param>
        public void Detect(Pickup pickup) => Base.OnPickupDetected(pickup.Base);

        /// <summary>
        /// Checks whether this gate is ignoring repeated collisions with a pickup.
        /// </summary>
        /// <remarks>Cancelling an alarm does not clear the pickup's cooldown.</remarks>
        /// <param name="pickup">The pickup to check.</param>
        /// <returns>Whether the pickup is on cooldown at this gate.</returns>
        public bool IsPickupOnCooldown(Pickup pickup) => Base._pickupsEntered.ContainsKey(pickup.Serial);

        /// <summary>
        /// Clears a pickup's cooldown so this gate can detect its next collision.
        /// </summary>
        /// <param name="pickup">The pickup whose cooldown to clear.</param>
        /// <returns>Whether a cooldown was removed.</returns>
        public bool ResetPickupCooldown(Pickup pickup) => Base._pickupsEntered.Remove(pickup.Serial);

        /// <summary>
        /// Requests an alarm without raising the player or pickup events.
        /// </summary>
        public void Trigger() => Base.ServerActivateAlarm(null);

        /// <summary>
        /// Requests a cancellable alarm for a player without running the detection checks.
        /// </summary>
        /// <param name="player">The player triggering the alarm.</param>
        public void Trigger(Player player)
        {
            if (PlayerAlarmRequested?.Invoke(this, player) ?? true)
                Base.ServerActivateAlarm(player.ReferenceHub);
        }

        /// <summary>
        /// Requests a cancellable alarm for a pickup without running the detection checks.
        /// </summary>
        /// <param name="pickup">The pickup triggering the alarm.</param>
        public void Trigger(Pickup pickup)
        {
            if (PickupAlarmRequested?.Invoke(this, pickup) ?? true)
                Base.ServerActivateAlarm(pickup.Base);
        }
    }
}