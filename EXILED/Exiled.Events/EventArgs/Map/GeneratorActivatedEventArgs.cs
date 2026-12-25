// -----------------------------------------------------------------------
// <copyright file="GeneratorActivatedEventArgs.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.EventArgs.Map
{
    using Exiled.API.Features;
    using Exiled.Events.EventArgs.Interfaces;

    /// <summary>
    /// Contains information after an SCP-079 generator has engaged.
    /// </summary>
    public class GeneratorActivatedEventArgs : IGeneratorEvent
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GeneratorActivatedEventArgs"/> class.
        /// </summary>
        /// <param name="generator"><inheritdoc cref="Generator"/></param>
        public GeneratorActivatedEventArgs(Generator generator)
        {
            Generator = generator;
        }

        /// <inheritdoc/>
        public Generator Generator { get; }
    }
}