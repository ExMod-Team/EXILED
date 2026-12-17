// -----------------------------------------------------------------------
// <copyright file="ChangedDisguiseEventArgs.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.EventArgs.Scp953
{
    using Exiled.API.Features;
    using Exiled.API.Features.Roles;
    using Exiled.Events.EventArgs.Interfaces;

    using PlayerRoles;
    using PlayerRoles.PlayableScps.Scp953.Disguises;

    /// <summary>
    /// Contains information when SCP-953 changes its target form, even if the transition is still in progress.
    /// </summary>
    public class ChangedDisguiseEventArgs : IScp953Event
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ChangedDisguiseEventArgs"/> class.
        /// </summary>
        /// <param name="player"><inheritdoc cref="Player"/></param>
        /// <param name="oldDisguise"><inheritdoc cref="OldDisguise"/></param>
        /// <param name="newDisguise"><inheritdoc cref="NewDisguise"/></param>
        public ChangedDisguiseEventArgs(Player player, Scp953DisguiseBase oldDisguise, Scp953DisguiseBase newDisguise)
        {
            Player = player;
            Scp953 = player.Role.As<Scp953Role>();
            OldDisguise = oldDisguise;
            NewDisguise = newDisguise;
        }

        /// <inheritdoc/>
        public Player Player { get; }

        /// <inheritdoc/>
        public Scp953Role Scp953 { get; }

        /// <summary>
        /// Gets the previous form, or <see langword="null"/> for the initial form.
        /// </summary>
        public Scp953DisguiseBase OldDisguise { get; }

        /// <summary>
        /// Gets the target form, including the revealed form.
        /// </summary>
        public Scp953DisguiseBase NewDisguise { get; }

        /// <summary>
        /// Gets the previous role type, or <see cref="RoleTypeId.Scp953"/> if SCP-953 was not disguised.
        /// </summary>
        public RoleTypeId OldRoleType => OldDisguise is Scp953RoleDisguise disguise ? disguise.TargetRole : RoleTypeId.Scp953;

        /// <summary>
        /// Gets the target role type, or <see cref="RoleTypeId.Scp953"/> when SCP-953 reveals itself.
        /// </summary>
        public RoleTypeId NewRoleType => NewDisguise is Scp953RoleDisguise disguise ? disguise.TargetRole : RoleTypeId.Scp953;
    }
}