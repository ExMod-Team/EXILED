// -----------------------------------------------------------------------
// <copyright file="EmergencyGeneratorActivatingEventArgs.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.EventArgs.Map
{
    using Exiled.API.Features;
    using Exiled.Events.EventArgs.Interfaces;

    /// <summary>
    /// Contains information before an emergency generator engages at the end of its countdown.
    /// </summary>
    public class EmergencyGeneratorActivatingEventArgs : IEmergencyGeneratorEvent, IDeniableEvent
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EmergencyGeneratorActivatingEventArgs"/> class.
        /// </summary>
        /// <param name="generator"><inheritdoc cref="Generator"/></param>
        /// <param name="isAllowed"><inheritdoc cref="IsAllowed"/></param>
        public EmergencyGeneratorActivatingEventArgs(EmergencyGenerator generator, bool isAllowed = true)
        {
            Generator = generator;
            IsAllowed = isAllowed;
        }

        /// <inheritdoc/>
        public EmergencyGenerator Generator { get; }

        /// <summary>
        /// Gets or sets a value indicating whether the generator can engage.
        /// </summary>
        /// <remarks>Denying activation restarts the lever delay before the next attempt.</remarks>
        public bool IsAllowed { get; set; }
    }
}