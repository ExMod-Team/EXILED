// -----------------------------------------------------------------------
// <copyright file="AdminToy.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.API.Features.Toys
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using AdminToys;

    using Enums;

    using Exiled.API.Interfaces;

    using Footprinting;

    using Mirror;

    using UnityEngine;

    /// <summary>
    /// A wrapper class for <see cref="AdminToys.AdminToyBase"/>.
    /// </summary>
    public abstract class AdminToy : IWorldSpace
    {
        /// <summary>
        /// A dictionary of all <see cref="AdminToys.AdminToyBase"/>'s that have been converted into <see cref="AdminToy"/>.
        /// </summary>
        internal static readonly Dictionary<AdminToyBase, AdminToy> BaseToAdminToy = new(new ComponentsEqualityComparer());

        /// <summary>
        /// Initializes a new instance of the <see cref="AdminToy"/> class.
        /// </summary>
        /// <param name="toyAdminToyBase">The <see cref="AdminToys.AdminToyBase"/> to be wrapped.</param>
        /// <param name="type">The <see cref="AdminToyType"/> of the object.</param>
        internal AdminToy(AdminToyBase toyAdminToyBase, AdminToyType type)
        {
            AdminToyBase = toyAdminToyBase;
            ToyType = type;

            BaseToAdminToy.Add(toyAdminToyBase, this);
        }

        /// <summary>
        /// Gets a list of all <see cref="AdminToy"/>'s on the server.
        /// </summary>
        public static IReadOnlyCollection<AdminToy> List => BaseToAdminToy.Values;

        /// <summary>
        /// Gets the original <see cref="AdminToys.AdminToyBase"/>.
        /// </summary>
        public AdminToyBase AdminToyBase { get; }

        /// <summary>
        /// Gets the <see cref="AdminToyType"/>.
        /// </summary>
        public AdminToyType ToyType { get; }

        /// <summary>
        /// Gets or sets who spawn the Primitive AdminToy.
        /// </summary>
        public Player Player
        {
            get => Player.Get(Footprint);
            set => Footprint = value.Footprint;
        }

        /// <summary>
        /// Gets or sets the Footprint of the player who spawned the AdminToy.
        /// </summary>
        public Footprint Footprint
        {
            get => AdminToyBase.SpawnerFootprint;
            set => AdminToyBase.SpawnerFootprint = value;
        }

        /// <summary>
        /// Gets or sets the position of the toy.
        /// </summary>
        public Vector3 Position
        {
            get => Transform.position;
            set
            {
                Transform.position = value;
                AdminToyBase.NetworkPosition = Transform.localPosition;
            }
        }

        /// <summary>
        /// Gets or sets the rotation of the toy.
        /// </summary>
        public Quaternion Rotation
        {
            get => Transform.rotation;
            set
            {
                Transform.rotation = value;
                AdminToyBase.NetworkRotation = Transform.localRotation;
            }
        }

        /// <summary>
        /// Gets or sets the local position of the toy relative to its parent.
        /// </summary>
        public Vector3 LocalPosition
        {
            get => Transform.localPosition;
            set
            {
                Transform.localPosition = value;
                AdminToyBase.NetworkPosition = value;
            }
        }

        /// <summary>
        /// Gets or sets the local rotation of the toy relative to its parent.
        /// </summary>
        public Quaternion LocalRotation
        {
            get => Transform.localRotation;
            set
            {
                Transform.localRotation = value;
                AdminToyBase.NetworkRotation = value;
            }
        }

        /// <summary>
        /// Gets or sets the local scale of the toy.
        /// </summary>
        public Vector3 Scale
        {
            get => Transform.localScale;
            set
            {
                Transform.localScale = value;
                AdminToyBase.NetworkScale = value;
            }
        }

        /// <summary>
        /// Gets the <see cref="UnityEngine.GameObject"/> of the toy.
        /// </summary>
        public GameObject GameObject => AdminToyBase.gameObject;

        /// <summary>
        /// Gets the <see cref="UnityEngine.Transform"/> of the toy.
        /// </summary>
        public Transform Transform => AdminToyBase.transform;

        /// <summary>
        /// Gets or sets the movement smoothing value of the toy.
        /// <para>
        /// Higher values reflect smoother movements.
        /// <br /> - 60 is an ideal value.
        /// </para>
        /// </summary>
        public byte MovementSmoothing
        {
            get => AdminToyBase.NetworkMovementSmoothing;
            set => AdminToyBase.NetworkMovementSmoothing = value;
        }

        /// <summary>
        /// Gets or sets a value indicating whether the <see cref="AdminToy"/> should be network updated.
        /// </summary>
        public bool IsStatic
        {
            get => AdminToyBase.NetworkIsStatic;
            set => AdminToyBase.NetworkIsStatic = value;
        }

        /// <summary>
        /// Gets the <see cref="AdminToy"/> belonging to the <see cref="AdminToys.AdminToyBase"/>.
        /// </summary>
        /// <param name="adminToyBase">The <see cref="AdminToys.AdminToyBase"/> instance.</param>
        /// <returns>The corresponding <see cref="AdminToy"/> instance.</returns>
        public static AdminToy Get(AdminToyBase adminToyBase)
        {
            if (adminToyBase == null)
                return null;

            if (BaseToAdminToy.TryGetValue(adminToyBase, out AdminToy adminToy))
                return adminToy;

            return adminToyBase switch
            {
                LightSourceToy lightSourceToy => new Light(lightSourceToy),
                PrimitiveObjectToy primitiveObjectToy => new Primitive(primitiveObjectToy),
                ShootingTarget shootingTarget => new ShootingTargetToy(shootingTarget),
                SpeakerToy speakerToy => new Speaker(speakerToy),
                CapybaraToy capybaraToy => new Capybara(capybaraToy),
                Scp079CameraToy scp079CameraToy => new CameraToy(scp079CameraToy),
                InvisibleInteractableToy invisibleInteractableToy => new InteractableToy(invisibleInteractableToy),
                TextToy textToy => new Text(textToy),
                WaypointToy waypointToy => new Waypoint(waypointToy),
                _ => throw new NotImplementedException(),
            };
        }

        /// <summary>
        /// Gets the <see cref="AdminToy"/> by <see cref="AdminToys.AdminToyBase"/>.
        /// </summary>
        /// <param name="adminToyBase">The <see cref="AdminToys.AdminToyBase"/> to convert into an AdminToy.</param>
        /// <typeparam name="T">The specified <see cref="AdminToy"/> type.</typeparam>
        /// <returns>The AdminToy wrapper for the given <see cref="AdminToys.AdminToyBase"/>.</returns>
        public static T Get<T>(AdminToyBase adminToyBase)
            where T : AdminToy => Get(adminToyBase) as T;

        /// <summary>
        /// Gets the <see cref="AdminToy"/> by <see cref="GameObject"/>.
        /// </summary>
        /// <param name="gameObject">The <see cref="GameObject"/> to convert into AdminToy.</param>
        /// <typeparam name="T">The specified <see cref="AdminToy"/> type.</typeparam>
        /// <returns>The AdminToy wrapper for the given <see cref="AdminToys.AdminToyBase"/>.</returns>
        public static T Get<T>(GameObject gameObject)
            where T : AdminToy
            => Get(gameObject.GetComponent<AdminToyBase>()) as T;

        /// <summary>
        /// Gets a <see cref="IEnumerable{T}"/> of <see cref="AdminToy"/> filtered given a predicate.
        /// </summary>
        /// <param name="predicate">The condition to satisfy.</param>
        /// <returns>A <see cref="IEnumerable{T}"/> of <see cref="AdminToy"/> which contains elements that satisfy the condition.</returns>
        public static IEnumerable<AdminToy> Get(Func<AdminToy, bool> predicate) => List.Where(predicate);

        /// <summary>
        /// Spawns the toy into the game. Use <see cref="UnSpawn"/> to remove it.
        /// </summary>
        public void Spawn() => NetworkServer.Spawn(AdminToyBase.gameObject);

        /// <summary>
        /// Removes the toy from the game. Use <see cref="Spawn"/> to bring it back.
        /// </summary>
        public void UnSpawn() => NetworkServer.UnSpawn(AdminToyBase.gameObject);

        /// <summary>
        /// Destroys the toy.
        /// </summary>
        public void Destroy()
        {
            BaseToAdminToy.Remove(AdminToyBase);
            NetworkServer.Destroy(AdminToyBase.gameObject);
        }
    }
}