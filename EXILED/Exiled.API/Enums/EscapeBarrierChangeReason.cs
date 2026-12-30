// -----------------------------------------------------------------------
// <copyright file="EscapeBarrierChangeReason.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.API.Enums
{
    /// <summary>
    /// The reason an escape barrier arm is changing its target state.
    /// </summary>
    public enum EscapeBarrierChangeReason
    {
        /// <summary>
        /// A Class-D or scientist is within the detection bounds.
        /// </summary>
        Civilian,

        /// <summary>
        /// The Chaos car animation has reached this arm's opening interval.
        /// </summary>
        ChaosCar,

        /// <summary>
        /// A plugin requested a manual change.
        /// </summary>
        Custom,

        /// <summary>
        /// Neither a civilian nor the Chaos car requires the arm to stay open.
        /// </summary>
        AutomaticClose,
    }
}