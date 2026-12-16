// -----------------------------------------------------------------------
// <copyright file="PickupTriggeringMetalGateEventArgs.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.EventArgs.Item
{
    using Exiled.API.Features.Hazards;
    using Exiled.API.Features.Pickups;
    using Exiled.Events.EventArgs.Interfaces;

    /// <summary>
    /// Contains information about a pickup triggering a metal gate before the server sends the alarm.
    /// </summary>
    public class PickupTriggeringMetalGateEventArgs : IPickupEvent, IMetalGateEvent, IDeniableEvent
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PickupTriggeringMetalGateEventArgs"/> class.
        /// </summary>
        /// <param name="pickup"><inheritdoc cref="Pickup"/></param>
        /// <param name="metalGate"><inheritdoc cref="MetalGate"/></param>
        /// <param name="isAllowed"><inheritdoc cref="IsAllowed"/></param>
        public PickupTriggeringMetalGateEventArgs(Pickup pickup, MetalGate metalGate, bool isAllowed = true)
        {
            Pickup = pickup;
            MetalGate = metalGate;
            IsAllowed = isAllowed;
        }

        /// <inheritdoc/>
        public Pickup Pickup { get; }

        /// <inheritdoc/>
        public MetalGate MetalGate { get; }

        /// <inheritdoc/>
        public bool IsAllowed { get; set; }
    }
}