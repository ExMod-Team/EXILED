// -----------------------------------------------------------------------
// <copyright file="Scp953Role.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.API.Features.Roles
{
    using System.Collections.Generic;

    using Exiled.API.Enums;

    using Footprinting;

    using PlayerRoles;
    using PlayerRoles.PlayableScps;
    using PlayerRoles.PlayableScps.HumeShield;
    using PlayerRoles.PlayableScps.Scp953;
    using PlayerRoles.PlayableScps.Scp953.Disguises;
    using PlayerRoles.Subroutines;

    using Scp953GameRole = PlayerRoles.PlayableScps.Scp953.Scp953Role;

    /// <summary>
    /// Defines a role that represents SCP-953.
    /// </summary>
    public class Scp953Role : FpcRole, ISubroutinedScpRole, IHumeShieldRole, ISpawnableScp
    {
        private (Scp953RoleDisguise Disguise, string Nickname) pendingNickname;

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
        /// Gets a value indicating whether SCP-953 has finished assuming a disguise.
        /// </summary>
        public bool IsDisguised => DisguisedRole != Type && !IsChangingDisguise;

        /// <summary>
        /// Gets a value indicating whether SCP-953 is fully revealed.
        /// </summary>
        public bool IsRevealed => Base.FullyRevealed;

        /// <summary>
        /// Gets a value indicating whether SCP-953 is transitioning between forms.
        /// </summary>
        public bool IsChangingDisguise => Base.CurDisguiseProcess.InProgress;

        /// <summary>
        /// Gets the target role, or <see cref="RoleTypeId.Scp953"/> when no disguise is active.
        /// </summary>
        public RoleTypeId DisguisedRole => DisguiseController.CurrentDisguise is Scp953RoleDisguise disguise ? disguise.TargetRole : Type;

        /// <summary>
        /// Gets the nickname displayed by the current disguise, or the owner's <see cref="Player.CustomName"/> when revealed.
        /// </summary>
        public string DisguisedNickname => DisguisedRole == Type ? Owner.CustomName : DisguiseController.CurrentNickname;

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
        public Player GrappleTarget => PounceState == Scp953PounceState.LandGrapple ? Player.Get(GrappleHandler._grappledPlayerFootprint) : null;

        /// <summary>
        /// Gets or sets SCP-953's current essence.
        /// </summary>
        /// <remarks>
        /// Setting this property directly bypasses the GainingEssence event.
        /// Use <see cref="AddEssence"/> to apply the game's limits and update the regeneration timer.
        /// </remarks>
        public float Essence
        {
            get => EssenceStat.CurValue;
            set => EssenceStat.CurValue = value;
        }

        /// <summary>
        /// Gets or sets the maximum amount of essence SCP-953 can store.
        /// </summary>
        /// <remarks>The game synchronizes essence values as unsigned 16-bit integers.</remarks>
        public float MaxEssence
        {
            get => EssenceStat.MaxValue;
            set => EssenceStat.MaxValue = value;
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
        /// Gets or sets the round time in seconds at which essence regeneration becomes available before the first reveal.
        /// </summary>
        public float RegenerationActivateCountdown
        {
            get => EssenceController.RegenerationActivateCountdown;
            set => EssenceController.RegenerationActivateCountdown = value;
        }

        /// <summary>
        /// Gets the regeneration settings currently used by SCP-953.
        /// </summary>
        public Scp953EssenceController.RegenerationSettings RegenerationSettings => EssenceController.CurRegenSettings;

        /// <summary>
        /// Gets the regeneration settings used while other SCPs are alive.
        /// </summary>
        public Scp953EssenceController.RegenerationSettings NormalRegenerationSettings => EssenceController.NormalRegenerationSettings;

        /// <summary>
        /// Gets the regeneration settings used when SCP-953 is the last remaining SCP.
        /// </summary>
        public Scp953EssenceController.RegenerationSettings AloneRegenerationSettings => EssenceController.AloneRegenerationSettings;

        /// <summary>
        /// Gets or sets the essence lost per second while revealed outside Fox Hunt.
        /// </summary>
        public float RevealedDecayPerSecond
        {
            get => EssenceController.RevealedDecayPerSecond;
            set => EssenceController.RevealedDecayPerSecond = value;
        }

        /// <summary>
        /// Gets or sets the essence lost per second during Fox Hunt.
        /// </summary>
        public float HuntingDecayPerSecond
        {
            get => EssenceController.HuntingDecayPerSecond;
            set => EssenceController.HuntingDecayPerSecond = value;
        }

        /// <summary>
        /// Gets or sets the essence lost per second above the passive regeneration cap while disguised and idle.
        /// </summary>
        public float IdleDecayPerSecond
        {
            get => EssenceController.IdleDecayPerSecond;
            set => EssenceController.IdleDecayPerSecond = value;
        }

        /// <summary>
        /// Gets or sets the time in seconds after the last essence gain before idle decay starts.
        /// </summary>
        public float IdleDecayTimeThreshold
        {
            get => EssenceController.IdleDecayTimeThreshold;
            set => EssenceController.IdleDecayTimeThreshold = value;
        }

        /// <summary>
        /// Gets or sets the fraction of maximum essence retained during revealed decay as the last remaining SCP.
        /// </summary>
        public float LastStandingDecayCap
        {
            get => EssenceController.LastStandingDecayCap;
            set => EssenceController.LastStandingDecayCap = value;
        }

        /// <summary>
        /// Gets or sets the distance in meters at which humans contribute to essence regeneration.
        /// </summary>
        public float HumanDetectionDistanceMeters
        {
            get => EssenceController.HumanDetectionDistanceMeters;
            set => EssenceController.HumanDetectionDistanceMeters = value;
        }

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
            set => KillAssistTracker.HexedKillEssenceGain = value;
        }

        /// <summary>
        /// Gets or sets the Hume Shield granted for a kill assist on a hexed player.
        /// </summary>
        public float HexedKillHumeGain
        {
            get => KillAssistTracker.HexedKillHumeGain;
            set => KillAssistTracker.HexedKillHumeGain = value;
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
        /// Gets or sets the manual exit cooldown for the current Fox Hunt.
        /// </summary>
        internal float FoxHuntExitCooldown { get; set; } = Scp953FoxHuntAbility.ManualExitCooldown;

        /// <summary>
        /// Gets or sets the reason for the current Fox Hunt exit until the transition ends.
        /// </summary>
        internal FoxHuntExitReason PendingFoxHuntExitReason { get; set; }

        /// <summary>
        /// Gets or sets the essence reward for the current slash.
        /// </summary>
        internal float SlashEssenceGain
        {
            get => float.IsNaN(field) ? SlashAbility.EssenceGainPerHit : field;
            set;
        } = float.NaN;

        /// <summary>
        /// Gets or sets the source of the next essence gain for this SCP-953.
        /// </summary>
        internal EssenceGainReason NextEssenceGainReason { get; set; }

        /// <summary>
        /// Forces a registered disguise without checking unlocks or cooldowns, spending essence, or raising ChangingDisguise.
        /// </summary>
        /// <param name="role">The role to impersonate, or <see cref="RoleTypeId.Scp953"/> to reveal SCP-953.</param>
        /// <param name="nickname">The nickname to display while disguised. Leave it unset to keep the game's choice.</param>
        /// <returns>Whether the requested form was found and queued.</returns>
        /// <remarks>
        /// This replaces any queued request. The game can delay the transition until the current ability ends.
        /// Forcing the current form can update its nickname without raising ChangedDisguise.
        /// </remarks>
        public bool Disguise(RoleTypeId role, string nickname = null)
        {
            foreach (Scp953DisguiseBase form in Scp953DisguiseRegistry.All)
            {
                if (form is Scp953RoleDisguise disguise && disguise.TargetRole == role)
                    return TryChangeDisguise(disguise, nickname, force: true);
            }

            return false;
        }

        /// <summary>
        /// Tries to switch to a different unlocked disguise using the normal essence and cooldown requirements.
        /// </summary>
        /// <param name="role">The role to impersonate.</param>
        /// <param name="nickname">The nickname to display. Leave it unset to let the game choose an identity.</param>
        /// <returns>Whether the request was queued. The transition may finish later.</returns>
        /// <remarks>
        /// <see cref="Scp953PolymorphicAbility.ServerRequestDisguise"/> raises ChangingDisguise with a
        /// <see langword="null"/> RequestType before checking the final form and spending essence.
        /// </remarks>
        public bool TryDisguise(RoleTypeId role, string nickname = null) =>
            Scp953DisguiseRegistry.TryGetDisguise(role, out Scp953RoleDisguise disguise) &&
            disguise is not Scp953RevealForm &&
            TryChangeDisguise(disguise, nickname);

        /// <summary>
        /// Tries to assume another player's role, display name and unit using the normal disguise requirements.
        /// </summary>
        /// <param name="player">The player whose current identity to use.</param>
        /// <returns>Whether the request was queued.</returns>
        /// <remarks>
        /// <see cref="Scp953PolymorphicAbility.ServerRequestDisguise"/> raises ChangingDisguise with a
        /// <see langword="null"/> RequestType before checking the final form and spending essence.
        /// </remarks>
        public bool TryDisguise(Player player)
        {
            if (player is null)
                return false;

            Footprint identity = player.Footprint;
            if (!TryDisguise(identity.Role))
                return false;

            if (DisguiseController._queuedDisguise is Scp953RoleDisguise disguise && disguise.TargetRole == identity.Role)
                DisguiseController._identityOverride = identity;

            return true;
        }

        /// <summary>
        /// Tries to reveal SCP-953 using the normal essence and cooldown requirements.
        /// </summary>
        /// <returns>Whether the request was queued.</returns>
        /// <remarks>
        /// <see cref="Scp953PolymorphicAbility.ServerRequestDisguise"/> raises ChangingDisguise with a
        /// <see langword="null"/> RequestType before checking the final form and spending essence.
        /// </remarks>
        public bool TryReveal() => TryChangeDisguise(Scp953DisguiseRegistry.RevealForm);

        /// <summary>
        /// Adds essence using the game's regeneration and capacity rules.
        /// </summary>
        /// <param name="amount">The amount to add. Negative values drain essence.</param>
        /// <remarks>Positive amounts raise GainingEssence with <see cref="EssenceGainReason.Custom"/>.</remarks>
        public void AddEssence(float amount) => GrantEssence(amount, EssenceGainReason.Custom);

        /// <summary>
        /// Gets the Spawn Chance of SCP-953.
        /// </summary>
        /// <param name="alreadySpawned">The List of Roles already spawned.</param>
        /// <returns>The Spawn Chance.</returns>
        public float GetSpawnChance(List<RoleTypeId> alreadySpawned) => Base.GetSpawnChance(alreadySpawned);

        /// <summary>
        /// Applies an essence gain with its source.
        /// </summary>
        /// <param name="amount">The amount to add.</param>
        /// <param name="reason">The source of the gain.</param>
        internal void GrantEssence(float amount, EssenceGainReason reason)
        {
            EssenceGainReason previous = NextEssenceGainReason;
            NextEssenceGainReason = reason;

            try
            {
                EssenceStat.AddAmount(amount);
            }
            finally
            {
                NextEssenceGainReason = previous;
            }
        }

        private bool TryChangeDisguise(Scp953RoleDisguise disguise, string nickname = null, bool force = false)
        {
            if (!force && DisguiseController._queuedDisguise != null)
                return false;

            PolymorphicAbility.ServerRequestDisguise(disguise, useEssence: !force);
            disguise = DisguiseController._queuedDisguise as Scp953RoleDisguise;
            if (disguise == null)
                return false;

            ClearPendingNickname();
            if (disguise is Scp953RevealForm || string.IsNullOrEmpty(nickname))
                return true;

            if (disguise == DisguiseController.CurrentDisguise)
            {
                SetDisguiseNickname(nickname);
                DisguiseController.ServerSendRpc(true);
            }
            else
            {
                pendingNickname = (disguise, nickname);
                DisguiseController.DisguiseChanged += OnDisguiseChanged;
                Base.OnRoleDisabled += ClearPendingNickname;
            }

            return true;
        }

        private void SetDisguiseNickname(string nickname)
        {
            DisguiseController._stolenNickname = nickname;
            DisguiseController.HasStolenNickname = true;
        }

        private void OnDisguiseChanged(Scp953DisguiseBase previous, Scp953DisguiseBase current)
        {
            if (current == pendingNickname.Disguise)
                SetDisguiseNickname(pendingNickname.Nickname);

            ClearPendingNickname();
        }

        private void ClearPendingNickname(RoleTypeId newRole = RoleTypeId.None)
        {
            DisguiseController.DisguiseChanged -= OnDisguiseChanged;
            Base.OnRoleDisabled -= ClearPendingNickname;
            pendingNickname = default;
        }
    }
}