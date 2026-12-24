// -----------------------------------------------------------------------
// <copyright file="FirearmDamageHandler.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.API.Features.DamageHandlers
{
    using System;

    using Items;

    using BaseFirearmHandler = PlayerStatsSystem.FirearmDamageHandler;
    using BaseHandler = PlayerStatsSystem.DamageHandlerBase;

    /// <summary>
    /// A wrapper to easily manipulate the behavior of <see cref="BaseHandler"/>.
    /// </summary>
    public sealed class FirearmDamageHandler : AttackerDamageHandler
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FirearmDamageHandler"/> class.
        /// </summary>
        /// <param name="baseHandler"><inheritdoc cref="DamageHandlerBase.Base"/></param>
        /// <param name="item">The <see cref="Items.Item"/> to be set.</param>
        /// <param name="target">The target to be set.</param>
        public FirearmDamageHandler(Item item, Player target, BaseHandler baseHandler)
            : base(target, baseHandler)
        {
            Item = item;
        }

        /// <summary>
        /// Gets or sets the <see cref="Items.Item"/> used by the damage handler.
        /// </summary>
        public Item Item { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="HitboxType"/>.
        /// </summary>
        public HitboxType Hitbox
        {
            get => Base is not BaseFirearmHandler firearmDamageHandler ? throw new InvalidOperationException() : firearmDamageHandler.Hitbox;
            set
            {
                if (Base is not BaseFirearmHandler firearmDamageHandler)
                    throw new InvalidOperationException();

                firearmDamageHandler.Hitbox = value;
            }
        }

        /// <summary>
        /// Gets the penetration.
        /// </summary>
        public float Penetration => Base is not BaseFirearmHandler firearmDamageHandler ? throw new InvalidOperationException() : firearmDamageHandler._penetration;

        /// <summary>
        /// Gets a value indicating whether the human hitboxes should be used.
        /// </summary>
        public bool UseHumanHitboxes => Base is not BaseFirearmHandler firearmDamageHandler ? throw new InvalidOperationException() : firearmDamageHandler._useHumanHitboxes;

        /// <inheritdoc/>
        public override void ProcessDamage(Player player)
        {
            if (Base is not BaseFirearmHandler firearmDamageHandler)
                throw new InvalidOperationException();

            firearmDamageHandler.ProcessDamage(player.ReferenceHub);
        }

        /// <inheritdoc/>
        public override string ToString() => $"{Target} {Damage} ({Type}) {(Attacker is not null ? Attacker.Nickname : "No one")} {(Item is not null ? Item.ToString() : "No item")}";
    }
}