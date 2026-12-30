// -----------------------------------------------------------------------
// <copyright file="InteractableToy.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.API.Features.Toys
{
    using AdminToys;

    using Exiled.API.Enums;
    using Exiled.API.Interfaces;

    using UnityEngine;

    using static AdminToys.InvisibleInteractableToy;

    /// <summary>
    /// A wrapper class for <see cref="InvisibleInteractableToy"/>.
    /// </summary>
    public class InteractableToy : AdminToy, IWrapper<InvisibleInteractableToy>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="InteractableToy"/> class.
        /// </summary>
        /// <param name="invisibleInteractableToy">The <see cref="InvisibleInteractableToy"/> of the toy.</param>
        internal InteractableToy(InvisibleInteractableToy invisibleInteractableToy)
            : base(invisibleInteractableToy, AdminToyType.InvisibleInteractableToy) => Base = invisibleInteractableToy;

        /// <summary>
        /// Gets the prefab.
        /// </summary>
        public static InvisibleInteractableToy Prefab { get; internal set; } = null!;

        /// <summary>
        /// Gets the base <see cref="InvisibleInteractableToy"/>.
        /// </summary>
        public InvisibleInteractableToy Base { get; }

        /// <summary>
        /// Gets or sets the shape of the collider used for interactions.
        /// </summary>
        public ColliderShape Shape
        {
            get => Base.NetworkShape;
            set => Base.NetworkShape = value;
        }

        /// <summary>
        /// Gets or sets the interaction duration in seconds.
        /// </summary>
        /// <remarks>
        /// A value of 0 indicates that this toy is not searchable like a pickup and will only fire OnInteracted events.
        /// A value greater than 0 indicates that this toy is searchable like a pickup and will only fire OnSearch events.
        /// </remarks>
        public float InteractionDuration
        {
            get => Base.NetworkInteractionDuration;
            set => Base.NetworkInteractionDuration = value;
        }

        /// <summary>
        /// Gets or sets a value indicating whether the interactable is locked.
        /// </summary>
        /// <remarks>
        /// If the toy is considered searchable see <see cref="InteractionDuration"/>, this prevents a search from being initiated by the client if <see langword="true"/>.
        /// Useful if you want behaviour similar to pickups where only 1 player can search the toy at once.
        /// Note. Unlike pickups this property is not set automatically and by default is never used.
        /// </remarks>
        public bool IsLocked
        {
            get => Base.NetworkIsLocked;
            set => Base.NetworkIsLocked = value;
        }

        /// <summary>
        /// Creates a new <see cref="InteractableToy"/>.
        /// </summary>
        /// <param name="position">The local position of the <see cref="InteractableToy"/>.</param>
        /// <param name="shape">The shape of the collider.</param>
        /// <param name="interactionDuration">How long the interaction takes.</param>
        /// <returns>The new <see cref="InteractableToy"/>.</returns>
        public static InteractableToy Create(Vector3 position, ColliderShape shape, float interactionDuration) => Create(null, position: position, shape: shape, interactionDuration: interactionDuration, spawn: true);

        /// <summary>
        /// Creates a new <see cref="InteractableToy"/>.
        /// </summary>
        /// <param name="position">The local position of the <see cref="InteractableToy"/>.</param>
        /// <param name="shape">The shape of the collider.</param>
        /// <param name="interactionDuration">How long the interaction takes.</param>
        /// <param name="isLocked">Whether the object is locked.</param>
        /// <param name="spawn">Whether the <see cref="InteractableToy"/> should be initially spawned.</param>
        /// <returns>The new <see cref="InteractableToy"/>.</returns>
        public static InteractableToy Create(Vector3 position, ColliderShape shape = ColliderShape.Sphere, float interactionDuration = 1f, bool isLocked = false, bool spawn = true)
            => Create(null, position: position, shape: shape, interactionDuration: interactionDuration, isLocked: isLocked, spawn: spawn);

        /// <summary>
        /// Creates a new <see cref="InteractableToy"/>.
        /// </summary>
        /// <param name="parent">The transform to create this <see cref="InteractableToy"/> on.</param>
        /// <param name="position">The local position of the <see cref="InteractableToy"/>.</param>
        /// <param name="rotation">The local rotation of the <see cref="InteractableToy"/>.</param>
        /// <param name="scale">The local scale of the <see cref="InteractableToy"/>.</param>
        /// <param name="shape">The shape of the collider.</param>
        /// <param name="interactionDuration">How long the interaction takes.</param>
        /// <param name="isLocked">Whether the object is locked.</param>
        /// <param name="spawn">Whether the <see cref="InteractableToy"/> should be initially spawned.</param>
        /// <returns>The new <see cref="InteractableToy"/>.</returns>
        public static InteractableToy Create(Transform? parent = null, Vector3? position = null, Quaternion? rotation = null, Vector3? scale = null, ColliderShape shape = ColliderShape.Sphere, float interactionDuration = 1f, bool isLocked = false, bool spawn = true)
        {
            InteractableToy toy = new(Object.Instantiate(Prefab, parent))
            {
                Shape = shape,
                IsLocked = isLocked,
                InteractionDuration = interactionDuration,
                LocalPosition = position ?? Vector3.zero,
                LocalRotation = rotation ?? Quaternion.identity,
                Scale = scale ?? Vector3.one,
            };

            if (spawn)
                toy.Spawn();

            return toy;
        }
    }
}