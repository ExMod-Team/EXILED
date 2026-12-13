// -----------------------------------------------------------------------
// <copyright file="StayingOnEnvironmentalHazardEventArgs.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.EventArgs.Player
{
    using System.Collections.Generic;

    using Exiled.API.Features;
    using Exiled.API.Features.Hazards;

    using Hazards;

    using Interfaces;

    /// <summary>
    /// Contains all information when a player stays on an environmental hazard.
    /// </summary>
    public class StayingOnEnvironmentalHazardEventArgs : IHazardEvent
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="StayingOnEnvironmentalHazardEventArgs"/> class.
        /// </summary>
        /// <param name="affectedPlayers"><inheritdoc cref="AffectedPlayers"/></param>
        /// <param name="environmentalHazard"><inheritdoc cref="EnvironmentalHazard"/></param>
        public StayingOnEnvironmentalHazardEventArgs(List<Player> affectedPlayers, EnvironmentalHazard environmentalHazard)
        {
            AffectedPlayers = affectedPlayers;
            Hazard = Hazard.Get(environmentalHazard);
        }

        /// <summary>
        /// Gets the player who's staying on the environmental hazard.
        /// </summary>
        public List<Player> AffectedPlayers { get; }

        /// <inheritdoc cref="EnvironmentalHazard"/>
        public Hazard Hazard { get; }
    }
}