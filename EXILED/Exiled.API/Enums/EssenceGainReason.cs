// -----------------------------------------------------------------------
// <copyright file="EssenceGainReason.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.API.Enums
{
    /// <summary>
    /// Specifies why SCP-953 gains essence.
    /// </summary>
    public enum EssenceGainReason
    {
        /// <summary>
        /// The source is unknown, including direct calls to the game's essence stat.
        /// </summary>
        Unknown,

        /// <summary>
        /// Passive regeneration and the bonus from nearby humans.
        /// </summary>
        Regeneration,

        /// <summary>
        /// Damage taken while disguised is converted to essence.
        /// </summary>
        DamageConversion,

        /// <summary>
        /// A slash hits a target.
        /// </summary>
        Slash,

        /// <summary>
        /// A pounce kills a target without grappling them.
        /// </summary>
        PounceKill,

        /// <summary>
        /// SCP-953 chooses to kill a grappled target.
        /// </summary>
        GrappleKill,

        /// <summary>
        /// SCP-953 earns an assist on a hexed target.
        /// </summary>
        KillAssist,

        /// <summary>
        /// Essence is granted through <see cref="Features.Roles.Scp953Role.AddEssence"/>.
        /// </summary>
        Custom,
    }
}