// -----------------------------------------------------------------------
// <copyright file="AddingPickupOutlineEventArgs.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.EventArgs.Item
{
    using Effects.Outlines;

    using Exiled.API.Features.Pickups;
    using Exiled.Events.EventArgs.Interfaces;

    /// <summary>
    /// Contains information before an outline is added to a pickup.
    /// </summary>
    public class AddingPickupOutlineEventArgs : IPickupEvent, IOutlineEvent, IDeniableEvent
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AddingPickupOutlineEventArgs"/> class.
        /// </summary>
        /// <param name="pickup"><inheritdoc cref="Pickup"/></param>
        /// <param name="effect"><inheritdoc cref="Effect"/></param>
        /// <param name="isAllowed"><inheritdoc cref="IsAllowed"/></param>
        public AddingPickupOutlineEventArgs(Pickup pickup, OutlineEffect effect, bool isAllowed = true)
        {
            Pickup = pickup;
            Effect = effect;
            IsAllowed = isAllowed;
        }

        /// <inheritdoc/>
        public Pickup Pickup { get; }

        /// <summary>
        /// Gets the outline effect. Its properties can be changed before it is applied.
        /// </summary>
        public OutlineEffect Effect { get; }

        /// <inheritdoc/>
        public int OutlineId => Effect.OutlineId;

        /// <summary>
        /// Gets or sets a value indicating whether the outline can be added to the pickup.
        /// </summary>
        public bool IsAllowed { get; set; }
    }
}