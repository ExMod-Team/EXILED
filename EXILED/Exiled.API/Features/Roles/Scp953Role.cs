// -----------------------------------------------------------------------
// <copyright file="Scp953Role.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.API.Features.Roles
{
    using System.Collections.Generic;

    using Footprinting;

    using PlayerRoles;
    using PlayerRoles.PlayableScps;
    using PlayerRoles.PlayableScps.HumeShield;
    using PlayerRoles.PlayableScps.Scp953;
    using PlayerRoles.PlayableScps.Scp953.Disguises;
    using PlayerRoles.Subroutines;

    using Mathf = UnityEngine.Mathf;
    using Scp953GameRole = PlayerRoles.PlayableScps.Scp953.Scp953Role;

    /// <summary>
    /// Defines a role that represents SCP-953.
    /// </summary>
    public class Scp953Role : FpcRole, ISubroutinedScpRole, IHumeShieldRole, ISpawnableScp
    {
        private (float Essence, float HumeShield)? originalAssistRewards;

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
        public Scp953MovementModule MovementModule => PounceAbility._movementModule;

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
        /// Gets a value indicating whether SCP-953 has finished assuming a disguise.
        /// </summary>
        public bool IsDisguised => DisguiseController.CurrentDisguise != null && Base.FullyDisguised;

        /// <summary>
        /// Gets a value indicating whether SCP-953 is fully revealed.
        /// </summary>
        public bool IsRevealed => Base.FullyRevealed;

        /// <summary>
        /// Gets a value indicating whether SCP-953 is transitioning between forms.
        /// </summary>
        public bool IsChangingDisguise => Base.CurDisguiseProcess.InProgress;

        /// <summary>
        /// Gets the role SCP-953 is assuming, or <see langword="null"/> when revealing or revealed.
        /// </summary>
        public RoleTypeId? DisguisedRole => DisguiseController.CurrentDisguise is Scp953RoleDisguise disguise && disguise is not Scp953RevealForm ? disguise.TargetRole : null;

        /// <summary>
        /// Gets the nickname displayed by the current disguise, or <see langword="null"/> if there is no disguise.
        /// </summary>
        public string DisguisedNickname => DisguisedRole.HasValue ? DisguiseController.CurrentNickname : null;

        /// <summary>
        /// Gets a value indicating whether SCP-953 is fully in Fox Hunt.
        /// </summary>
        public bool IsHunting => FoxHuntAbility.IsHunting.FullyTrue;

        /// <summary>
        /// Gets a value indicating whether SCP-953 can activate Bewitch.
        /// </summary>
        public bool CanBewitch => BewitchAbility.CanActivate;

        /// <summary>
        /// Gets a value indicating whether SCP-953 is in flight during a pounce.
        /// </summary>
        public bool IsPouncing => PounceState == Scp953PounceState.Triggered;

        /// <summary>
        /// Gets the current state of SCP-953's pounce.
        /// </summary>
        public Scp953PounceState PounceState => PounceAbility.State;

        /// <summary>
        /// Gets the charge of the current pounce, from zero to one.
        /// </summary>
        public float PounceCharge => PounceAbility.PounceChargeNormalized;

        /// <summary>
        /// Gets the player currently grappled by SCP-953, or <see langword="null"/> if there is none.
        /// </summary>
        public Player GrappleTarget => PounceState == Scp953PounceState.LandGrapple ? Player.Get(GrappleHandler._grappledPlayerFootprint.Hub) : null;

        /// <summary>
        /// Gets or sets SCP-953's current essence.
        /// </summary>
        /// <remarks>Use <see cref="AddEssence"/> to apply a gain and update the regeneration timer.</remarks>
        public float Essence
        {
            get => EssenceStat.CurValue;
            set => EssenceStat.CurValue = Mathf.Clamp(value, EssenceStat.MinValue, MaxEssence);
        }

        /// <summary>
        /// Gets or sets the maximum amount of essence SCP-953 can store.
        /// </summary>
        public float MaxEssence
        {
            get => EssenceStat.MaxValue;
            set => EssenceStat.MaxValue = Mathf.Clamp(value, EssenceStat.MinValue, ushort.MaxValue);
        }

        /// <summary>
        /// Gets or sets the remaining time in seconds before essence can decay again.
        /// </summary>
        public float EssenceDrainCooldown
        {
            get => EssenceController.DrainCooldown;
            set => EssenceController.DrainCooldown = value;
        }

        /// <summary>
        /// Gets a value indicating whether SCP-953 can regenerate essence.
        /// </summary>
        public bool CanRegenerateEssence => EssenceController.IsEssenceRegenerationAllowed;

        /// <summary>
        /// Gets a value indicating whether SCP-953 is the last remaining SCP.
        /// </summary>
        public bool IsLastScpStanding => EssenceController.IsLastScpStanding;

        /// <summary>
        /// Gets the regeneration settings currently used by SCP-953.
        /// </summary>
        public Scp953EssenceController.RegenerationSettings RegenerationSettings => EssenceController.CurRegenSettings;

        /// <summary>
        /// Gets the bonus essence per second from nearby humans before the regeneration cap is applied.
        /// </summary>
        public float NearbyHumansBonusRegeneration => EssenceController.NearbyHumansBonusRegeneration;

        /// <summary>
        /// Gets the number of seconds SCP-953 has continuously had full essence.
        /// </summary>
        public float TimeSinceFullEssence => EssenceStat.TimeSinceFull;

        /// <summary>
        /// Gets the number of seconds since the last essence gain.
        /// </summary>
        public float TimeSinceLastRegeneration => EssenceStat.TimeSinceLastRegen;

        /// <summary>
        /// Gets or sets the essence granted for a kill assist on a hexed player.
        /// </summary>
        public float HexedKillEssenceGain
        {
            get => KillAssistTracker.HexedKillEssenceGain;
            set
            {
                if (TrySaveAssistRewards())
                    KillAssistTracker.HexedKillEssenceGain = value;
            }
        }

        /// <summary>
        /// Gets or sets the Hume Shield granted for a kill assist on a hexed player.
        /// </summary>
        public float HexedKillHumeGain
        {
            get => KillAssistTracker.HexedKillHumeGain;
            set
            {
                if (TrySaveAssistRewards())
                    KillAssistTracker.HexedKillHumeGain = value;
            }
        }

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
        /// Tries to assume an unlocked disguise using the normal essence and cooldown requirements.
        /// </summary>
        /// <param name="role">The role to impersonate.</param>
        /// <param name="nickname">The nickname to display. Leave it unset to let the game choose an identity.</param>
        /// <returns>Whether the request was queued. The transition may finish later.</returns>
        public bool TryDisguise(RoleTypeId role, string nickname = null)
        {
            if (!Scp953DisguiseRegistry.TryGetDisguise(role, out Scp953RoleDisguise disguise) || disguise is Scp953RevealForm || !TryChangeDisguise(disguise))
                return false;

            if (!string.IsNullOrEmpty(nickname))
            {
                // The game chooses the identity when it processes the queue, just before sending the RPC.
                DisguiseController.DisguiseChanged += ApplyNickname;
                Base.OnRoleDisabled += Unsubscribe;
            }

            return true;

            void ApplyNickname(Scp953DisguiseBase previous, Scp953DisguiseBase current)
            {
                Unsubscribe(RoleTypeId.None);
                if (current != disguise)
                    return;

                DisguiseController._stolenNickname = nickname;
                DisguiseController.HasStolenNickname = true;
            }

            void Unsubscribe(RoleTypeId newRole)
            {
                DisguiseController.DisguiseChanged -= ApplyNickname;
                Base.OnRoleDisabled -= Unsubscribe;
            }
        }

        /// <summary>
        /// Tries to assume another player's role, display name and unit using the normal disguise requirements.
        /// </summary>
        /// <param name="player">The player whose current identity to use.</param>
        /// <returns>Whether the request was queued.</returns>
        public bool TryDisguise(Player player)
        {
            if (player is not { IsConnected: true } || player == Owner)
                return false;

            Footprint identity = new(player.ReferenceHub);
            if (!TryDisguise(identity.Role))
                return false;

            DisguiseController._identityOverride = identity;
            return true;
        }

        /// <summary>
        /// Tries to reveal SCP-953 using the normal essence and cooldown requirements.
        /// </summary>
        /// <returns>Whether the request was queued.</returns>
        public bool TryReveal() => TryChangeDisguise(Scp953DisguiseRegistry.RevealForm);

        /// <summary>
        /// Adds essence using the game's regeneration and capacity rules.
        /// </summary>
        /// <param name="amount">The amount to add. Negative values drain essence.</param>
        public void AddEssence(float amount) => EssenceStat.AddAmount(amount);

        /// <summary>
        /// Gets the Spawn Chance of SCP-953.
        /// </summary>
        /// <param name="alreadySpawned">The List of Roles already spawned.</param>
        /// <returns>The Spawn Chance.</returns>
        public float GetSpawnChance(List<RoleTypeId> alreadySpawned) => Base.GetSpawnChance(alreadySpawned);

        private bool TryChangeDisguise(Scp953DisguiseBase disguise)
        {
            if (!IsValid || Base.Pooled || DisguiseController.CurrentDisguise == null || DisguiseController._queuedDisguise != null)
                return false;

            PolymorphicAbility.ServerRequestDisguise(disguise);
            return IsValid && DisguiseController._queuedDisguise == disguise;
        }

        private bool TrySaveAssistRewards()
        {
            if (!IsValid || Base.Pooled)
                return false;

            if (!originalAssistRewards.HasValue)
            {
                originalAssistRewards = (HexedKillEssenceGain, HexedKillHumeGain);
                Base.OnRoleDisabled += RestoreAssistRewards;
            }

            return true;
        }

        private void RestoreAssistRewards(RoleTypeId newRole)
        {
            Base.OnRoleDisabled -= RestoreAssistRewards;
            (KillAssistTracker.HexedKillEssenceGain, KillAssistTracker.HexedKillHumeGain) = originalAssistRewards.Value;
            originalAssistRewards = null;
        }
    }
}