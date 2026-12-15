// -----------------------------------------------------------------------
// <copyright file="ChaosCarRole.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.API.Features.Roles
{
    using PlayerRoles;

    using ChaosCarGameRole = PlayerRoles.ChaosCar.ChaosCarRole;

    /// <summary>
    /// Represents the base-game FilmMaker role.
    /// </summary>
    public class ChaosCarRole : Role
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ChaosCarRole"/> class.
        /// </summary>
        /// <param name="filmmakerRole">the base <see cref="ChaosCarGameRole"/>.</param>
        internal ChaosCarRole(ChaosCarGameRole filmmakerRole)
            : base(filmmakerRole)
        {
            Base = filmmakerRole;
        }

        /// <inheritdoc/>
        public override RoleTypeId Type { get; } = RoleTypeId.DrivableChaosCar;

        /// <summary>
        /// Gets the base <see cref="ChaosCarGameRole"/>.
        /// </summary>
        public new ChaosCarGameRole Base { get; }
    }
}