// -----------------------------------------------------------------------
// <copyright file="BarbedWire.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.API.Features.Hazards
{
    using System.Collections.Generic;

    using Exiled.API.Features.Core;
    using Exiled.API.Interfaces;

    using global::Hazards;

    /// <summary>
    /// A wrapper for <see cref="BarbedWireHazard"/>.
    /// </summary>
    public class BarbedWire : TypeCastObject<BarbedWire>, IWrapper<BarbedWireHazard>
    {
        /// <summary>
        /// A dictionary mapping each <see cref="BarbedWireHazard"/> to its
        /// corresponding <see cref="BarbedWire"/>.
        /// </summary>
        internal static readonly Dictionary<BarbedWireHazard, BarbedWire> BarbedWireHazardToBarbedWire = new(new ComponentsEqualityComparer());

        /// <summary>
        /// Initializes a new instance of the <see cref="BarbedWire"/> class.
        /// </summary>
        /// <param name="hazard">The <see cref="BarbedWireHazard"/> instance.</param>
        public BarbedWire(BarbedWireHazard hazard)
        {
            Base = hazard;
            BarbedWireHazardToBarbedWire.Add(hazard, this);
        }

        /// <summary>
        /// Gets the list of all <see cref="BarbedWire"/>.
        /// </summary>
        public static IReadOnlyCollection<BarbedWire> List => BarbedWireHazardToBarbedWire.Values;

        /// <summary>
        /// Gets the <see cref="BarbedWireHazard"/>.
        /// </summary>
        public BarbedWireHazard Base { get; }
    }
}