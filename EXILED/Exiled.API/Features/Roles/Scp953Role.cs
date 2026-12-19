// -----------------------------------------------------------------------
// <copyright file="Scp953Role.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.API.Features.Roles
{
    using System.Collections.Generic;

    using PlayerRoles;
    using PlayerRoles.PlayableScps;
    using PlayerRoles.PlayableScps.HumeShield;
    using PlayerRoles.PlayableScps.Scp953;
    using PlayerRoles.Subroutines;

    using Scp953GameRole = PlayerRoles.PlayableScps.Scp953.Scp953Role;

    /// <summary>
    /// Defines a role that represents SCP-953.
    /// </summary>
    public class Scp953Role : FpcRole, ISubroutinedScpRole, IHumeShieldRole, ISpawnableScp
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Scp953Role"/> class.
        /// </summary>
        /// <param name="baseRole">the base <see cref="Scp953GameRole"/>.</param>
        internal Scp953Role(Scp953GameRole baseRole)
            : base(baseRole)
        {
            Base = baseRole;
            SubroutineModule = baseRole.SubroutineModule;
            HumeShieldModule = baseRole.HumeShieldModule;
            EssenceStat = baseRole._essenceController.Essence;
            DisguiseController = baseRole._disguiseController;

            if (!SubroutineModule.TryGetSubroutine(out Scp953BewitchAbility scp953BewitchAbility))
                Log.Error("Scp953BewitchAbility not found in Scp953Role::ctor");

            BewitchAbility = scp953BewitchAbility;

            if (!SubroutineModule.TryGetSubroutine(out Scp953DisguiseExpirationModule scp953DisguiseExpirationModule))
                Log.Error("Scp953DisguiseExpirationModule not found in Scp953Role::ctor");

            DisguiseExpirationModule = scp953DisguiseExpirationModule;

            EssenceController = baseRole._essenceController;

            if (!SubroutineModule.TryGetSubroutine(out Scp953FoxHuntAbility scp953FoxHuntAbility))
                Log.Error("Scp953FoxHuntAbility not found in Scp953Role::ctor");

            FoxHuntAbility = scp953FoxHuntAbility;

            if (!SubroutineModule.TryGetSubroutine(out Scp953GrappleHandler scp953GrappleHandler))
                Log.Error("Scp953GrappleHandler not found in Scp953Role::ctor");

            GrappleHandler = scp953GrappleHandler;

            if (!SubroutineModule.TryGetSubroutine(out Scp953InventoryAbility scp953InventoryAbility))
                Log.Error("Scp953InventoryAbility not found in Scp953Role::ctor");

            InventoryAbility = scp953InventoryAbility;

            if (!SubroutineModule.TryGetSubroutine(out Scp953KillAssistTracker scp953KillAssistTracker))
                Log.Error("Scp953KillAssistTracker not found in Scp953Role::ctor");

            KillAssistTracker = scp953KillAssistTracker;

            if (!SubroutineModule.TryGetSubroutine(out Scp953PolymorphicAbility scp953PolymorphicAbility))
                Log.Error("Scp953PolymorphicAbility not found in Scp953Role::ctor");

            PolymorphicAbility = scp953PolymorphicAbility;

            if (!SubroutineModule.TryGetSubroutine(out Scp953PounceAbility scp953PounceAbility))
                Log.Error("Scp953PounceAbility not found in Scp953Role::ctor");

            PounceAbility = scp953PounceAbility;

            if (!SubroutineModule.TryGetSubroutine(out Scp953SlashAbility scp953SlashAbility))
                Log.Error("Scp953SlashAbility not found in Scp953Role::ctor");

            SlashAbility = scp953SlashAbility;
        }

        /// <inheritdoc/>
        public override RoleTypeId Type { get; } = RoleTypeId.Scp953;

        /// <inheritdoc/>
        public SubroutineManagerModule SubroutineModule { get; }

        /// <inheritdoc/>
        public HumeShieldModuleBase HumeShieldModule { get; }

        /// <summary>
        /// Gets SCP-953's <see cref="EssenceStat"/>.
        /// </summary>
        public EssenceStat EssenceStat { get; }

        /// <summary>
        /// Gets SCP-953's <see cref="Scp953MovementModule"/>.
        /// </summary>
        public new Scp953MovementModule MovementModule => PounceAbility._movementModule;

        /// <summary>
        /// Gets SCP-953's <see cref="Scp953DisguiseController"/>.
        /// </summary>
        public Scp953DisguiseController DisguiseController { get; }

        /// <summary>
        /// Gets SCP-953's <see cref="Scp953BewitchAbility"/>.
        /// </summary>
        public Scp953BewitchAbility BewitchAbility { get; }

        /// <summary>
        /// Gets SCP-953's <see cref="Scp953DisguiseExpirationModule"/>.
        /// </summary>
        public Scp953DisguiseExpirationModule DisguiseExpirationModule { get; }

        /// <summary>
        /// Gets SCP-953's <see cref="Scp953EssenceController"/>.
        /// </summary>
        public Scp953EssenceController EssenceController { get; }

        /// <summary>
        /// Gets SCP-953's <see cref="Scp953FoxHuntAbility"/>.
        /// </summary>
        public Scp953FoxHuntAbility FoxHuntAbility { get; }

        /// <summary>
        /// Gets SCP-953's <see cref="Scp953GrappleHandler"/>.
        /// </summary>
        public Scp953GrappleHandler GrappleHandler { get; }

        /// <summary>
        /// Gets SCP-953's <see cref="Scp953InventoryAbility"/>.
        /// </summary>
        public Scp953InventoryAbility InventoryAbility { get; }

        /// <summary>
        /// Gets SCP-953's <see cref="Scp953KillAssistTracker"/>.
        /// </summary>
        public Scp953KillAssistTracker KillAssistTracker { get; }

        /// <summary>
        /// Gets SCP-953's <see cref="Scp953PolymorphicAbility"/>.
        /// </summary>
        public Scp953PolymorphicAbility PolymorphicAbility { get; }

        /// <summary>
        /// Gets SCP-953's <see cref="Scp953PounceAbility"/>.
        /// </summary>
        public Scp953PounceAbility PounceAbility { get; }

        /// <summary>
        /// Gets SCP-953's <see cref="Scp953SlashAbility"/>.
        /// </summary>
        public Scp953SlashAbility SlashAbility { get; }

        /// <summary>
        /// Gets a value indicating whether .
        /// </summary>
        public bool RespectPreferences => true;

        /// <summary>
        /// Gets a value indicating whether .
        /// </summary>
        public bool AllowFallback => true;

        /// <summary>
        /// Gets or sets the amount of time before SCP-953 can attack again.
        /// </summary>
        public float AttackCooldown
        {
            get => SlashAbility.Cooldown.Remaining;
            set
            {
                SlashAbility.Cooldown.Remaining = value;
                SlashAbility.ServerSendRpc(true);
            }
        }

        /// <summary>
        /// Gets the <see cref="Scp953GameRole"/> instance.
        /// </summary>
        public new Scp953GameRole Base { get; }

        /// <summary>
        /// Gets the Spawn Chance of SCP-953.
        /// </summary>
        /// <param name="alreadySpawned">The List of Roles already spawned.</param>
        /// <returns>The Spawn Chance.</returns>
        public float GetSpawnChance(List<RoleTypeId> alreadySpawned) => Base.GetSpawnChance(alreadySpawned);
    }
}