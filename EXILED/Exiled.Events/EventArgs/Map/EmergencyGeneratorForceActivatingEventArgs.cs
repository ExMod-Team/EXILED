// -----------------------------------------------------------------------
// <copyright file="EmergencyGeneratorForceActivatingEventArgs.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.EventArgs.Map
{
    using Exiled.API.Features;
    using Exiled.Events.EventArgs.Interfaces;

    /// <summary>
    /// Contains information before an emergency generator enters its forced countdown.
    /// </summary>
    public class EmergencyGeneratorForceActivatingEventArgs : IEmergencyGeneratorEvent, IDeniableEvent
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EmergencyGeneratorForceActivatingEventArgs"/> class.
        /// </summary>
        /// <param name="generator"><inheritdoc cref="Generator"/></param>
        /// <param name="isAllowed"><inheritdoc cref="IsAllowed"/></param>
        public EmergencyGeneratorForceActivatingEventArgs(EmergencyGenerator generator, bool isAllowed = true)
        {
            Generator = generator;
            IsAllowed = isAllowed;
        }

        /// <inheritdoc/>
        public EmergencyGenerator Generator { get; }

        /// <summary>
        /// Gets or sets a value indicating whether the generator can enter its forced countdown.
        /// </summary>
        /// <remarks>Denying forced activation ends the post-warhead timer and leaves any manual countdown running.</remarks>
        public bool IsAllowed { get; set; }
    }
}