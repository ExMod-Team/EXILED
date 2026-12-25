// -----------------------------------------------------------------------
// <copyright file="GeneratorActivatingEventArgs.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.EventArgs.Map
{
    using Exiled.API.Features;

    using Interfaces;

    using MapGeneration.Distributors;

    /// <summary>
    /// Contains information before an SCP-079 generator engages at the end of its countdown.
    /// </summary>
    public class GeneratorActivatingEventArgs : IGeneratorEvent, IDeniableEvent
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GeneratorActivatingEventArgs" /> class.
        /// </summary>
        /// <param name="generator">
        /// <inheritdoc cref="Generator" />
        /// </param>
        /// <param name="isAllowed">
        /// <inheritdoc cref="IsAllowed" />
        /// </param>
        public GeneratorActivatingEventArgs(Scp079Generator generator, bool isAllowed = true)
        {
            Generator = Generator.Get(generator);
            IsAllowed = isAllowed;
        }

        /// <summary>
        /// Gets the generator.
        /// </summary>
        public Generator Generator { get; }

        /// <summary>
        /// Gets or sets a value indicating whether the generator can be activated.
        /// </summary>
        public bool IsAllowed { get; set; }
    }
}