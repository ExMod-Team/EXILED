// -----------------------------------------------------------------------
// <copyright file="ChangingDisguiseEventArgs.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.EventArgs.Scp953
{
    using Exiled.API.Features;
    using Exiled.Events.EventArgs.Interfaces;

    using PlayerRoles;
    using PlayerRoles.PlayableScps.Scp953;
    using PlayerRoles.PlayableScps.Scp953.Disguises;

    using Scp953Role = API.Features.Roles.Scp953Role;

    /// <summary>
    /// Contains information before SCP-953 spends essence on a voluntary disguise or reveal request.
    /// </summary>
    public class ChangingDisguiseEventArgs : IScp953Event, IDeniableEvent
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ChangingDisguiseEventArgs"/> class.
        /// </summary>
        /// <param name="player"><inheritdoc cref="Player"/></param>
        /// <param name="oldDisguise"><inheritdoc cref="OldDisguise"/></param>
        /// <param name="newDisguise"><inheritdoc cref="NewDisguise"/></param>
        /// <param name="requestType"><inheritdoc cref="RequestType"/></param>
        /// <param name="isAllowed"><inheritdoc cref="IsAllowed"/></param>
        public ChangingDisguiseEventArgs(Player player, Scp953DisguiseBase oldDisguise, Scp953DisguiseBase newDisguise, ClientDisguiseRequestType? requestType, bool isAllowed = true)
        {
            Player = player;
            Scp953 = player.Role.As<Scp953Role>();
            OldDisguise = oldDisguise;
            NewDisguise = newDisguise;
            RequestType = requestType;
            IsAllowed = isAllowed;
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
        /// Gets the target form, or <see langword="null"/> if the requested role is unavailable.
        /// </summary>
        public Scp953DisguiseBase NewDisguise { get; private set; }

        /// <summary>
        /// Gets or sets the target role, or <see cref="RoleTypeId.Scp953"/> when no role disguise is set.
        /// </summary>
        /// <remarks>
        /// Set this to <see cref="RoleTypeId.Scp953"/> to reveal SCP-953.
        /// The game checks availability and essence requirements against the final form.
        /// </remarks>
        public RoleTypeId NewRole
        {
            get => NewDisguise is Scp953RoleDisguise disguise ? disguise.TargetRole : RoleTypeId.Scp953;
            set => NewDisguise = Scp953DisguiseRegistry.TryGetDisguise(value, out Scp953RoleDisguise disguise) ? disguise : null;
        }

        /// <summary>
        /// Gets the client request type, or <see langword="null"/> for a server request.
        /// </summary>
        public ClientDisguiseRequestType? RequestType { get; }

        /// <inheritdoc/>
        public bool IsAllowed { get; set; }
    }
}