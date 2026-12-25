// -----------------------------------------------------------------------
// <copyright file="FoxHuntExitReason.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.API.Enums
{
    /// <summary>
    /// Specifies why SCP-953 leaves Fox Hunt.
    /// </summary>
    public enum FoxHuntExitReason
    {
        /// <summary>
        /// The reason for leaving Fox Hunt is unknown.
        /// </summary>
        Unknown,

        /// <summary>
        /// SCP-953 manually toggled Fox Hunt off.
        /// </summary>
        Manual,

        /// <summary>
        /// A disguise change requires SCP-953 to leave Fox Hunt, including when essence runs out.
        /// </summary>
        Disguise,

        /// <summary>
        /// SCP-953 made a decision about a grappled player.
        /// </summary>
        GrappleDecision,
    }
}