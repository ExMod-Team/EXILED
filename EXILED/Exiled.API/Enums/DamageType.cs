// -----------------------------------------------------------------------
// <copyright file="DamageType.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.API.Enums
{
    using Exiled.API.Features.Ragdoll;

    using Features;

    using InventorySystem.Items;
    using InventorySystem.Items.Firearms.Modules;
    using InventorySystem.Items.Jailbird;

    using PlayerRoles;
    using PlayerRoles.PlayableScps.Scp953;

    /// <summary>
    /// Identifiers for types of damage.
    /// </summary>
    /// <seealso cref="Player.Hurt(float, DamageType, string)"/>
    /// <seealso cref="Player.Hurt(Player, float, DamageType, Features.DamageHandlers.DamageHandlerBase.CassieAnnouncement, string, bool)"/>
    /// <seealso cref="Player.Kill(DamageType, string)"/>
    public enum DamageType
    {
        /// <summary>
        /// Unknown damage source.
        /// </summary>
        Unknown,

        /// <summary>
        /// Fall damage.
        /// </summary>
        Falldown,

        /// <summary>
        /// Alpha Warhead.
        /// </summary>
        Warhead,

        /// <summary>
        /// LCZ Decontamination.
        /// </summary>
        Decontamination,

        /// <summary>
        /// <see cref="EffectType.Asphyxiated"/>.
        /// </summary>
        Asphyxiation,

        /// <summary>
        /// <see cref="EffectType.Poisoned"/>.
        /// </summary>
        Poison,

        /// <summary>
        /// <see cref="EffectType.Bleeding"/>.
        /// </summary>
        Bleeding,

        /// <summary>
        /// Damage dealt by a <see cref="Features.Items.Firearm"/> when the <see cref="ItemType"/> used is not available.
        /// </summary>
        Firearm,

        /// <summary>
        /// Damage dealt by a <see cref="Features.Items.MicroHid"/> when <see cref="InventorySystem.Items.MicroHID.Modules.MicroHidFiringMode.PrimaryFire"/>.
        /// </summary>
        MicroHidPrimaryFire,

        /// <summary>
        /// Damage dealt by a Tesla Gate.
        /// </summary>
        Tesla,

        /// <summary>
        /// Damage is dealt by a <see cref="Side.Scp"/> when the <see cref="RoleTypeId"/> used is not available.
        /// </summary>
        Scp,

        /// <summary>
        /// Damage dealt by frag grenades.
        /// </summary>
        ExplosionGrenade,

        /// <summary>
        /// Damage dealt by SCP-018.
        /// </summary>
        Scp018,

        /// <summary>
        /// <see cref="EffectType.Scp207"/>.
        /// </summary>
        Scp207,

        /// <summary>
        /// Damage is dealt by SCP Recontainment procedure.
        /// </summary>
        Recontainment,

        /// <summary>
        /// Crushed by the checkpoint killer trigger.
        /// </summary>
        Crushed,

        /// <summary>
        /// Damage caused by the femur breaker.
        /// </summary>
        FemurBreaker,

        /// <summary>
        /// Damage caused by the pocket dimension.
        /// </summary>
        PocketDimension,

        /// <summary>
        /// Damage caused by the friendly fire detector.
        /// </summary>
        FriendlyFireDetector,

        /// <summary>
        /// Damage caused by severed hands.
        /// </summary>
        SeveredHands,

        /// <summary>
        /// Damage caused by severed eyes.
        /// </summary>
        SeveredEyes,

        /// <summary>
        /// Damage caused by a custom source.
        /// </summary>
        Custom,

        /// <summary>
        /// Damage caused by <see cref="RoleTypeId.Scp049"/>.
        /// </summary>
        Scp049,

        /// <summary>
        /// Damage caused by <see cref="RoleTypeId.Scp096"/> with unspecified <see cref="PlayerStatsSystem.Scp096DamageHandler.AttackType"/>..
        /// </summary>
        Scp096Other,

        /// <summary>
        /// Damage caused by <see cref="RoleTypeId.Scp173"/>.
        /// </summary>
        Scp173,

        /// <summary>
        /// Damage caused by <see cref="RoleTypeId.Scp939"/> with <see cref="PlayerRoles.PlayableScps.Scp939.Scp939DamageType.None"/> or Unknown.
        /// </summary>
        Scp939Other,

        /// <summary>
        /// Damage caused by <see cref="RoleTypeId.Scp0492"/>.
        /// </summary>
        Scp0492,

        /// <summary>
        /// Damage caused by <see cref="RoleTypeId.Scp106"/>.
        /// </summary>
        Scp106,

        /// <summary>
        /// Damage caused by <see cref="ItemType.GunCrossvec"/>.
        /// </summary>
        Crossvec,

        /// <summary>
        /// Damage caused by <see cref="ItemType.GunLogicer"/>.
        /// </summary>
        Logicer,

        /// <summary>
        /// Damage caused by <see cref="ItemType.GunRevolver"/>.
        /// </summary>
        Revolver,

        /// <summary>
        /// Damage caused by <see cref="ItemType.GunShotgun"/>.
        /// </summary>
        Shotgun,

        /// <summary>
        /// Damage caused by <see cref="ItemType.GunAK"/>.
        /// </summary>
        AK,

        /// <summary>
        /// Damage caused by <see cref="ItemType.GunCOM15"/>.
        /// </summary>
        Com15,

        /// <summary>
        /// Damage caused by <see cref="ItemType.GunCOM18"/>.
        /// </summary>
        Com18,

        /// <summary>
        /// Damage caused by <see cref="ItemType.GunFSP9"/>.
        /// </summary>
        Fsp9,

        /// <summary>
        /// Damage caused by <see cref="ItemType.GunE11SR"/>.
        /// </summary>
        E11Sr,

        /// <summary>
        /// <see cref="EffectType.Hypothermia"/>.
        /// </summary>
        Hypothermia,

        /// <summary>
        /// Damage caused by <see cref="ItemType.ParticleDisruptor"/> when <see cref="DisruptorActionModule.FiringState.None"/> or Unknown.
        /// </summary>
        ParticleDisruptorOther,

        /// <summary>
        /// Damage caused by <see cref="EffectType.CardiacArrest"/>.
        /// </summary>
        CardiacArrest,

        /// <summary>
        /// Damage caused by <see cref="ItemType.GunCom45"/>.
        /// </summary>
        Com45,

        /// <summary>
        /// Damage caused by <see cref="ItemType.Jailbird"/>.
        /// </summary>
        JailbirdOther,

        /// <summary>
        /// Damage caused by <see cref="ItemType.GunFRMG0"/>.
        /// </summary>
        Frmg0,

        /// <summary>
        /// Damage caused by <see cref="ItemType.GunA7"/>.
        /// </summary>
        A7,

        /// <summary>
        /// Damage caused by <see cref="RoleTypeId.Scp3114"/>.
        /// </summary>
        Scp3114,

        /// <summary>
        /// Damage caused by Scp3114's strangling ability.
        /// </summary>
        Strangled,

        /// <summary>
        /// Damage caused by the marshmallow man.
        /// </summary>
        Marshmallow,

        /// <summary>
        /// Damage caused by <see cref="RoleTypeId.Flamingo"/> ,<see cref="RoleTypeId.AlphaFlamingo"/> or <see cref="RoleTypeId.ZombieFlamingo"/>.
        /// </summary>
        Scp1507,

        /// <summary>
        /// Damage caused by Scp956 the pinata.
        /// </summary>
        Scp956,

        /// <summary>
        /// Damage caused by <see cref="ItemType.Snowball"/>.
        /// </summary>
        SnowBall,

        /// <summary>
        /// Damage caused by <see cref="ItemType.GunSCP127"/>.
        /// </summary>
        Scp127,

        /// <summary>
        /// Damage type for <see cref="PlayerStatsSystem.SilentDamageHandler"/>.
        /// </summary>
        Silent,

        /// <summary>
        /// Damage type for <see cref="PlayerStatsSystem.GrayCandyDamageHandler"/>.
        /// </summary>
        GrayCandy,

        /// <summary>
        /// Damage caused by <see cref="ItemType.SCP1509"/>.
        /// </summary>
        Scp1509,

        /// <summary>
        /// Damage caused by <see cref="RoleTypeId.Scp939"/> with <see cref="PlayerRoles.PlayableScps.Scp939.Scp939DamageType.Claw"/>.
        /// </summary>
        Scp939Claw,

        /// <summary>
        /// Damage caused by <see cref="RoleTypeId.Scp939"/> with <see cref="PlayerRoles.PlayableScps.Scp939.Scp939DamageType.LungeTarget"/>.
        /// </summary>
        Scp939LungeTarget,

        /// <summary>
        /// Damage caused by <see cref="RoleTypeId.Scp939"/> with <see cref="PlayerRoles.PlayableScps.Scp939.Scp939DamageType.LungeSecondary"/>.
        /// </summary>
        Scp939LungeSecondary,

        /// <summary>
        /// Damage caused by <see cref="RoleTypeId.Scp096"/> with <see cref="PlayerStatsSystem.Scp096DamageHandler.AttackType.GateKill"/>.
        /// </summary>
        Scp096GateKill,

        /// <summary>
        /// Damage caused by <see cref="RoleTypeId.Scp096"/> with <see cref="PlayerStatsSystem.Scp096DamageHandler.AttackType.SlapLeft"/>.
        /// </summary>
        Scp096SlapLeft,

        /// <summary>
        /// Damage caused by <see cref="RoleTypeId.Scp096"/> with <see cref="PlayerStatsSystem.Scp096DamageHandler.AttackType.SlapRight"/>.
        /// </summary>
        Scp096SlapRight,

        /// <summary>
        /// Damage caused by <see cref="RoleTypeId.Scp096"/> with <see cref="PlayerStatsSystem.Scp096DamageHandler.AttackType.Charge"/>.
        /// </summary>
        Scp096Charge,

        /// <summary>
        /// Damage caused by <see cref="RoleTypeId.Scp3114"/> when it's stealing the skin of a <see cref="Ragdoll.Ragdoll"/>.
        /// </summary>
        Scp3114SkinSteal,

        /// <summary>
        /// Damage cause by the <see cref="ExplosionType.SCP018"/> of <see cref="ItemType.SCP018"/>."/>.
        /// </summary>
        ExplosionScp018,

        /// <summary>
        /// Damage cause by the <see cref="ExplosionType.Cola"/> of combining <see cref="ItemType.SCP207"/> with <see cref="ItemType.AntiSCP207"/>."/>.
        /// </summary>
        ExplosionCola,

        /// <summary>
        /// Damage cause by the <see cref="ExplosionType.PinkCandy"/> of <see cref="InventorySystem.Items.Usables.Scp330.CandyKindID.Pink"/>."/>.
        /// </summary>
        ExplosionPinkCandy,

        /// <summary>
        /// Damage cause by the ray <see cref="ExplosionType.Disruptor"/> of <see cref="ItemType.ParticleDisruptor"/>."/>.
        /// </summary>
        ExplosionDisruptor,

        /// <summary>
        /// Damage cause by the <see cref="ExplosionType.Jailbird"/> of <see cref="ItemType.Jailbird"/>."/>.
        /// </summary>
        ExplosionJailbird,

        /// <summary>
        /// Damage cause by the explosion of <see cref="ExplosionType.Custom"/> or any other not valid ExplosionType."/>.
        /// </summary>
        ExplosionCustom,

        /// <summary>
        /// Damage dealt by a <see cref="Features.Items.MicroHid"/> when <see cref="InventorySystem.Items.MicroHID.Modules.MicroHidFiringMode.ChargeFire"/>.
        /// </summary>
        MicroHidChargeFire,

        /// <summary>
        /// Damage dealt by a <see cref="Features.Items.MicroHid"/> when <see cref="InventorySystem.Items.MicroHID.Modules.MicroHidFiringMode.BrokenFire"/>.
        /// </summary>
        MicroHidBrokenFire,

        /// <summary>
        /// Damage caused by <see cref="RoleTypeId.Scp953"/> with <see cref="Scp953DamageType.Slash"/>.
        /// </summary>
        Scp953Slash,

        /// <summary>
        /// Damage caused by <see cref="RoleTypeId.Scp953"/> with <see cref="Scp953DamageType.Pounce"/>.
        /// </summary>
        Scp953Pounce,

        /// <summary>
        /// Damage caused by <see cref="RoleTypeId.Scp953"/> with <see cref="Scp953DamageType.Grappled"/>.
        /// </summary>
        Scp953Grappled,

        /// <summary>
        /// Damage caused by <see cref="RoleTypeId.Scp953"/> with <see cref="Scp953DamageType.None"/> or Unknown.
        /// </summary>
        Scp953None,

        /// <summary>
        /// Damage caused by <see cref="ItemType.Jailbird"/> when <see cref="JailbirdItem._charging"/>.
        /// </summary>
        JailbirdCharged,

        /// <summary>
        /// Damage caused by <see cref="ItemType.Jailbird"/> when swinging.
        /// </summary>
        JailbirdSwing,

        /// <summary>
        /// Damage caused by <see cref="ItemType.ParticleDisruptor"/> when <see cref="DisruptorActionModule.FiringState.FiringRapid"/>.
        /// </summary>
        ParticleDisruptorRapidShot,

        /// <summary>
        /// Damage caused by <see cref="ItemType.ParticleDisruptor"/> when <see cref="DisruptorActionModule.FiringState.FiringSingle"/>.
        /// </summary>
        ParticleDisruptorSingleShot,
    }
}