// -----------------------------------------------------------------------
// <copyright file="EmergencyGeneratorActivatedEventArgs.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.EventArgs.Map
{
    using Exiled.API.Features;
    using Exiled.Events.EventArgs.Interfaces;

    /// <summary>
    /// Contains information after an emergency generator has engaged.
    /// </summary>
    public class EmergencyGeneratorActivatedEventArgs : IEmergencyGeneratorEvent
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EmergencyGeneratorActivatedEventArgs"/> class.
        /// </summary>
        /// <param name="generator"><inheritdoc cref="Generator"/></param>
        public EmergencyGeneratorActivatedEventArgs(EmergencyGenerator generator)
        {
            Generator = generator;
        }

        /// <inheritdoc/>
        public EmergencyGenerator Generator { get; }
    }
}