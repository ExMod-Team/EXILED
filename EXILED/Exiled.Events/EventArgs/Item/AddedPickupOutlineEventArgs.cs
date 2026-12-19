// -----------------------------------------------------------------------
// <copyright file="AddedPickupOutlineEventArgs.cs" company="ExMod Team">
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
    /// Contains information after an outline is added to a pickup.
    /// </summary>
    public class AddedPickupOutlineEventArgs : IPickupEvent, IOutlineEvent
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AddedPickupOutlineEventArgs"/> class.
        /// </summary>
        /// <param name="pickup"><inheritdoc cref="Pickup"/></param>
        /// <param name="effect"><inheritdoc cref="Effect"/></param>
        public AddedPickupOutlineEventArgs(Pickup pickup, OutlineEffect effect)
        {
            Pickup = pickup;
            Effect = effect;
        }

        /// <inheritdoc/>
        public Pickup Pickup { get; }

        /// <inheritdoc/>
        public OutlineEffect Effect { get; }

        /// <inheritdoc/>
        public int OutlineId => Effect.OutlineId;
    }
}