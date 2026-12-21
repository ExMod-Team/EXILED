// -----------------------------------------------------------------------
// <copyright file="Consumable.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.API.Features.Items
{
    using Exiled.API.Interfaces;

    using InventorySystem.Items;

    using BaseConsumable = InventorySystem.Items.Usables.Consumable;

    /// <summary>
    /// A wrapper class for <see cref="BaseConsumable"/>.
    /// </summary>
    public class Consumable : Usable, IWrapper<BaseConsumable>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Consumable"/> class.
        /// </summary>
        /// <param name="itemBase">The base <see cref="BaseConsumable"/> class.</param>
        public Consumable(BaseConsumable itemBase)
            : base(itemBase)
        {
            Base = itemBase;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Consumable"/> class.
        /// </summary>
        /// <param name="type">The <see cref="ItemType"/> of the usable item.</param>
        /// <param name="player">The owner of the Consumable item. Leave <see langword="null"/> for no owner.</param>
        internal Consumable(ItemType type, Player player = null)
            : this((BaseConsumable)(player ?? Server.Host).Inventory.CreateItemInstance(new(type, 0), false))
        {
        }

        /// <summary>
        /// Gets the <see cref="BaseConsumable"/> that this class is encapsulating.
        /// </summary>
        public new BaseConsumable Base { get; }

        /// <inheritdoc/>
        internal override void ChangeOwner(Player oldOwner, Player newOwner)
        {
            // OnRemoved cancels whatever the old owner is using, so it must only run when the item really leaves a player's inventory.
            bool leavesInventory = oldOwner != newOwner
                && oldOwner != Server.Host
                && oldOwner.Inventory.UserInventory.Items.ContainsKey(Serial);

            if (leavesInventory)
                Base.OnRemoved(null);

            Base.Owner = newOwner.ReferenceHub;
        }
    }
}