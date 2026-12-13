// -----------------------------------------------------------------------
// <copyright file="ItemExtensions.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.API.Extensions
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Enums;

    using Features.Items;

    using InventorySystem;
    using InventorySystem.Items;
    using InventorySystem.Items.Firearms.Attachments;
    using InventorySystem.Items.Firearms.Modules;
    using InventorySystem.Items.Pickups;

    using Structs;

    /// <summary>
    /// A set of extensions for <see cref="ItemType"/>.
    /// </summary>
    public static class ItemExtensions
    {
        /// <summary>
        /// Check if an <see cref="ItemType">item</see> is an ammo.
        /// </summary>
        /// <param name="item">The item to be checked.</param>
        /// <returns>Returns whether the <see cref="ItemType"/> is an ammo.</returns>
        public static bool IsAmmo(this ItemType item) => item.GetAmmoType() is not (AmmoType.None or AmmoType.Custom);

        /// <summary>
        /// Check if an <see cref="ItemType">item</see> is a weapon.
        /// </summary>
        /// <param name="type">The item to be checked.</param>
        /// <param name="checkNonFirearm">Indicates whether the MicroHID and Jailbird item should be taken into account.</param>
        /// <returns>Returns whether the <see cref="ItemType"/> is a weapon.</returns>
        public static bool IsWeapon(this ItemType type, bool checkNonFirearm = true) => type.GetFirearmType() is not FirearmType.None || (checkNonFirearm && type is ItemType.MicroHID or ItemType.Jailbird or ItemType.SCP1509);

        /// <summary>
        /// Check if an <see cref="ItemType">item</see> is an SCP.
        /// </summary>
        /// <param name="type">The item to be checked.</param>
        /// <returns>Returns whether the <see cref="ItemType"/> is an SCP.</returns>
        public static bool IsScp(this ItemType type) => GetCategory(type) == ItemCategory.SCPItem;

        /// <summary>
        /// Check if an <see cref="ItemType">item</see> is a throwable item.
        /// </summary>
        /// <param name="type">The item to be checked.</param>
        /// <returns>Returns whether the <see cref="ItemType"/> is a throwable item.</returns>
        public static bool IsThrowable(this ItemType type) => type is ItemType.SCP018 or ItemType.GrenadeHE or ItemType.GrenadeFlash or ItemType.SCP2176 or ItemType.Coal or ItemType.SpecialCoal or ItemType.Snowball;

        /// <summary>
        /// Check if an <see cref="ItemType">item</see> is a medical item.
        /// </summary>
        /// <param name="type">The item to be checked.</param>
        /// <returns>Returns whether the <see cref="ItemType"/> is a medical item.</returns>
        public static bool IsMedical(this ItemType type) => GetCategory(type) == ItemCategory.Medical;

        /// <summary>
        /// Check if an <see cref="ItemType">item</see> is a utility item.
        /// </summary>
        /// <param name="type">The item to be checked.</param>
        /// <returns>Returns whether the <see cref="ItemType"/> is an utilty item.</returns>
        public static bool IsUtility(this ItemType type) => type is ItemType.Flashlight or ItemType.Radio;

        /// <summary>
        /// Check if a <see cref="ItemType"/> is an armor item.
        /// </summary>
        /// <param name="type">The item to be checked.</param>
        /// <returns>Returns whether the <see cref="ItemType"/> is an armor.</returns>
        public static bool IsArmor(this ItemType type) => GetCategory(type) == ItemCategory.Armor;

        /// <summary>
        /// Check if an <see cref="ItemType">item</see> is a keycard.
        /// </summary>
        /// <param name="type">The item to be checked.</param>
        /// <returns>Returns whether the <see cref="ItemType"/> is a keycard.</returns>
        public static bool IsKeycard(this ItemType type) => GetCategory(type) == ItemCategory.Keycard;

        /// <summary>
        /// Checks if an <see cref="ItemType"/> is a custom keycard.
        /// </summary>
        /// <param name="type">The item to be checked.</param>
        /// <returns>Returns where the <see cref="ItemType"/> is a custom keycard.</returns>
        /// <remarks>This just signifies whether the ItemType represents a keycard that has modifiable properties.</remarks>
        public static bool IsCustomKeycard(this ItemType type) => type is ItemType.KeycardCustomTaskForce or ItemType.KeycardCustomSite02 or ItemType.KeycardCustomManagement or ItemType.KeycardCustomMetalCase;

        /// <summary>
        /// Given an <see cref="ItemType"/>, returns the matching <see cref="ItemBase"/>.
        /// </summary>
        /// <param name="type">The <see cref="ItemType"/>.</param>
        /// <returns>The <see cref="ItemBase"/>, or <see langword="null"/> if not found.</returns>
        public static ItemBase GetItemBase(this ItemType type)
        {
            if (!InventoryItemLoader.AvailableItems.TryGetValue(type, out ItemBase itemBase))
                return null;

            return itemBase;
        }

        /// <summary>
        /// Given an <see cref="ItemType"/>, returns the matching <see cref="ItemPickupBase"/>.
        /// </summary>
        /// <param name="type">The <see cref="ItemType"/>.</param>
        /// <returns>The <see cref="ItemPickupBase"/>, or <see langword="null"/> if not found.</returns>
        public static ItemPickupBase GetPickupBase(this ItemType type) => GetItemBase(type)?.PickupDropModel;

        /// <summary>
        /// Given an <see cref="ItemType"/>, returns the matching <see cref="ItemBase"/>, casted to <typeparamref name="T"/>.
        /// </summary>
        /// <param name="type">The <see cref="ItemType"/>.</param>
        /// <typeparam name="T">The type to cast the <see cref="ItemBase"/> to.</typeparam>
        /// <returns>The <see cref="ItemBase"/> casted to <typeparamref name="T"/>, or <see langword="null"/> if not found or couldn't be casted.</returns>
        public static T GetItemBase<T>(this ItemType type)
            where T : ItemBase
        {
            if (!InventoryItemLoader.AvailableItems.TryGetValue(type, out ItemBase itemBase))
                return null;

            return itemBase as T;
        }

        /// <summary>
        /// Gets the maximum ammo of a weapon.
        /// </summary>
        /// <param name="item">The <see cref="FirearmType">weapon</see> that you want to get maximum of.</param>
        /// <returns>Returns the maximum.</returns>
        public static int GetMaxAmmo(this FirearmType item)
        {
            if (!InventoryItemLoader.AvailableItems.TryGetValue(item.GetItemType(), out ItemBase itemBase) || itemBase is not InventorySystem.Items.Firearms.Firearm firearm)
                return 0;

            return firearm.GetTotalMaxAmmo();
        }

        /// <summary>
        /// Returns the <see cref="AmmoType"/> of the weapon is using.
        /// </summary>
        /// <param name="type">The <see cref="FirearmType"/> to convert.</param>
        /// <returns>The given weapon's AmmoType.</returns>
        public static AmmoType GetWeaponAmmoType(this FirearmType type) => type switch
        {
            FirearmType.Com15 or FirearmType.Com18 or FirearmType.Com45 or FirearmType.Crossvec or FirearmType.FSP9 => AmmoType.Nato9,
            FirearmType.E11SR or FirearmType.FRMG0 => AmmoType.Nato556,
            FirearmType.A7 or FirearmType.AK or FirearmType.Logicer => AmmoType.Nato762,
            FirearmType.Revolver => AmmoType.Ammo44Cal,
            FirearmType.Shotgun => AmmoType.Ammo12Gauge,
            _ => AmmoType.None,
        };

        /// <summary>
        /// Converts a valid ammo <see cref="ItemType"/> into an <see cref="AmmoType"/>.
        /// </summary>
        /// <param name="type">The <see cref="ItemType"/> to convert.</param>
        /// <returns>The ammo type of the given item type.</returns>
        public static AmmoType GetAmmoType(this ItemType type) => type switch
        {
            ItemType.Ammo9x19 => AmmoType.Nato9,
            ItemType.Ammo556x45 => AmmoType.Nato556,
            ItemType.Ammo762x39 => AmmoType.Nato762,
            ItemType.Ammo12gauge => AmmoType.Ammo12Gauge,
            ItemType.Ammo44cal => AmmoType.Ammo44Cal,
            ItemType.None => AmmoType.None,
            _ => AmmoType.Custom,
        };

        /// <summary>
        /// Converts a valid firearm <see cref="ItemType"/> into a <see cref="FirearmType"/>.
        /// </summary>
        /// <param name="type">The <see cref="ItemType"/> to convert.</param>
        /// <returns>The firearm type of the given item.</returns>
        public static FirearmType GetFirearmType(this ItemType type) => type switch
        {
            ItemType.GunCOM15 => FirearmType.Com15,
            ItemType.GunCOM18 => FirearmType.Com18,
            ItemType.GunE11SR => FirearmType.E11SR,
            ItemType.GunCrossvec => FirearmType.Crossvec,
            ItemType.GunFSP9 => FirearmType.FSP9,
            ItemType.GunLogicer => FirearmType.Logicer,
            ItemType.GunRevolver => FirearmType.Revolver,
            ItemType.GunAK => FirearmType.AK,
            ItemType.GunA7 => FirearmType.A7,
            ItemType.GunShotgun => FirearmType.Shotgun,
            ItemType.GunCom45 => FirearmType.Com45,
            ItemType.GunFRMG0 => FirearmType.FRMG0,
            ItemType.ParticleDisruptor => FirearmType.ParticleDisruptor,
            ItemType.GunSCP127 => FirearmType.Scp127,
            _ => FirearmType.None,
        };

        /// <summary>
        /// Converts a valid firearm <see cref="ItemType"/> into a <see cref="WearableElementType"/>.
        /// </summary>
        /// <param name="type">The <see cref="ItemType"/> to convert.</param>
        /// <returns>The firearm type of the given item.</returns>
        public static WearableElementType GetWearableElementType(this ItemType type) => type switch
        {
            ItemType.SCP268 => WearableElementType.Scp268Hat,
            ItemType.ArmorLight => WearableElementType.ArmorLight,
            ItemType.ArmorCombat => WearableElementType.ArmorCombat,
            ItemType.ArmorHeavy => WearableElementType.ArmorHeavy,
            ItemType.SCP1344 => WearableElementType.Scp1344Goggles,
            _ => WearableElementType.None,
        };

        /// <summary>
        /// Converts an <see cref="AmmoType"/> into it's corresponding <see cref="ItemType"/>.
        /// </summary>
        /// <param name="type">The <see cref="AmmoType"/> to convert.</param>
        /// <returns>The Item type of the specified ammo.</returns>
        public static ItemType GetItemType(this AmmoType type) => type switch
        {
            AmmoType.Nato556 => ItemType.Ammo556x45,
            AmmoType.Nato762 => ItemType.Ammo762x39,
            AmmoType.Nato9 => ItemType.Ammo9x19,
            AmmoType.Ammo12Gauge => ItemType.Ammo12gauge,
            AmmoType.Ammo44Cal => ItemType.Ammo44cal,
            _ => ItemType.None,
        };

        /// <summary>
        /// Converts a <see cref="FirearmType"/> into it's corresponding <see cref="ItemType"/>.
        /// </summary>
        /// <param name="type">The <see cref="FirearmType"/> to convert.</param>
        /// <returns>The Item type of the specified firearm.</returns>
        public static ItemType GetItemType(this FirearmType type) => type switch
        {
            FirearmType.Com15 => ItemType.GunCOM15,
            FirearmType.Com18 => ItemType.GunCOM18,
            FirearmType.E11SR => ItemType.GunE11SR,
            FirearmType.Crossvec => ItemType.GunCrossvec,
            FirearmType.FSP9 => ItemType.GunFSP9,
            FirearmType.Logicer => ItemType.GunLogicer,
            FirearmType.Revolver => ItemType.GunRevolver,
            FirearmType.AK => ItemType.GunAK,
            FirearmType.A7 => ItemType.GunA7,
            FirearmType.Shotgun => ItemType.GunShotgun,
            FirearmType.Com45 => ItemType.GunCom45,
            FirearmType.FRMG0 => ItemType.GunFRMG0,
            FirearmType.ParticleDisruptor => ItemType.ParticleDisruptor,
            FirearmType.Scp127 => ItemType.GunSCP127,
            _ => ItemType.None,
        };

        /// <summary>
        /// Converts a valid projectile <see cref="ItemType"/> into a <see cref="ProjectileType"/>.
        /// </summary>
        /// <param name="type">The <see cref="ItemType"/> to convert.</param>
        /// <returns>The projectile type of the given item type, or <see cref="ProjectileType.None"/> if the provided item type is not a projectile.</returns>
        public static ProjectileType GetProjectileType(this ItemType type) => type switch
        {
            ItemType.GrenadeFlash => ProjectileType.Flashbang,
            ItemType.GrenadeHE => ProjectileType.FragGrenade,
            ItemType.SCP018 => ProjectileType.Scp018,
            ItemType.SCP2176 => ProjectileType.Scp2176,
#pragma warning disable CS0618
            ItemType.Coal => ProjectileType.Coal,
            ItemType.SpecialCoal => ProjectileType.SpecialCoal,
            ItemType.Snowball => ProjectileType.Snowball,
#pragma warning restore CS0618
            _ => ProjectileType.None,
        };

        /// <summary>
        /// Converts a <see cref="ProjectileType"/> into the corresponding <see cref="ItemType"/>.
        /// </summary>
        /// <param name="type">The <see cref="ProjectileType"/> to convert.</param>
        /// <returns>The Item type of the specified grenade.</returns>
        public static ItemType GetItemType(this ProjectileType type) => type switch
        {
            ProjectileType.Flashbang => ItemType.GrenadeFlash,
            ProjectileType.Scp018 => ItemType.SCP018,
            ProjectileType.FragGrenade => ItemType.GrenadeHE,
            ProjectileType.Scp2176 => ItemType.SCP2176,
#pragma warning disable CS0618
            ProjectileType.Coal => ItemType.Coal,
            ProjectileType.SpecialCoal => ItemType.SpecialCoal,
            ProjectileType.Snowball => ItemType.Snowball,
#pragma warning restore CS0618
            _ => ItemType.None,
        };

        /// <summary>
        /// Converts a <see cref="IEnumerable{T}"/> of <see cref="Item"/>s into the corresponding <see cref="IEnumerable{T}"/> of <see cref="ItemType"/>s.
        /// </summary>
        /// <param name="items">The items to convert.</param>
        /// <returns>A new <see cref="List{T}"/> of <see cref="ItemType"/>s.</returns>
        public static IEnumerable<ItemType> GetItemTypes(this IEnumerable<Item> items) => items.Select(item => item.Type);

        /// <summary>
        /// Gets all <see cref="AttachmentIdentifier"/>s present on a <see cref="FirearmType"/>.
        /// </summary>
        /// <param name="type">The <see cref="FirearmType"/> to iterate over.</param>
        /// <param name="code">The <see cref="uint"/> value which represents the attachments code to check.</param>
        /// <returns>A <see cref="IEnumerable{T}"/> of <see cref="AttachmentIdentifier"/> value which represents all the attachments present on the specified <see cref="ItemType"/>.</returns>
        public static IEnumerable<AttachmentIdentifier> GetAttachmentIdentifiers(this FirearmType type, uint code)
        {
            if (type.GetBaseCode() > code)
                code = type.GetBaseCode();

            if (!Firearm.ItemTypeToFirearmInstance.TryGetValue(type, out Firearm firearm))
                throw new ArgumentException($"Couldn't find a Firearm instance matching the ItemType value: {type}.");

            firearm.Base.ApplyAttachmentsCode(code, true);

            return firearm.AttachmentIdentifiers;
        }

        /// <summary>
        /// Tries to get all <see cref="AttachmentIdentifier"/>s present on a <see cref="FirearmType"/>.
        /// </summary>
        /// <param name="type">The <see cref="FirearmType"/> to iterate over.</param>
        /// <param name="code">The <see cref="uint"/> value which represents the attachments code to check.</param>
        /// <param name="identifiers">The attachments present on the specified <see cref="FirearmType"/>.</param>
        /// <returns><see langword="true"/> if the specified <see cref="FirearmType"/> is a weapon.</returns>
        public static bool TryGetAttachments(this FirearmType type, uint code, out IEnumerable<AttachmentIdentifier> identifiers)
        {
            identifiers = default;

            if (type is FirearmType.None)
                return false;

            identifiers = GetAttachmentIdentifiers(type, code);

            return true;
        }

        /// <summary>
        /// Gets the value resulting from the sum of all elements within a specific <see cref="IEnumerable{T}"/> of <see cref="AttachmentIdentifier"/>.
        /// </summary>
        /// <param name="identifiers">The <see cref="IEnumerable{T}"/> of <see cref="AttachmentIdentifier"/> to compute.</param>
        /// <returns>A <see cref="uint"/> value that represents the attachments code.</returns>
        public static uint GetAttachmentsCode(this IEnumerable<AttachmentIdentifier> identifiers) => identifiers.Aggregate<AttachmentIdentifier, uint>(0, (current, identifier) => current + identifier);

        /// <summary>
        /// Gets the base code of the specified <see cref="FirearmType"/>.
        /// </summary>
        /// <param name="type">The <see cref="FirearmType"/> to check.</param>
        /// <returns>The corresponding base code.</returns>
        public static uint GetBaseCode(this FirearmType type)
        {
            if (type is FirearmType.None)
                return 0;
            else if (Firearm.BaseCodesValue.TryGetValue(type, out uint baseCode))
                return baseCode;
            else
                throw new KeyNotFoundException($"Basecode for weapon {type} not found! Stored BaseCodesValue:\n{Firearm.BaseCodesValue.Keys.ToString(true)}\n{Firearm.BaseCodesValue.Values.ToString(true)}");
        }

        /// <summary>
        /// Gets the <see cref="ItemCategory"/> of the specified <see cref="ItemType"/>.
        /// </summary>
        /// <param name="type">The <see cref="ItemType"/> to check.</param>
        /// <returns><see cref="ItemCategory"/> of the specified <see cref="ItemType"/>.</returns>
        public static ItemCategory GetCategory(this ItemType type) => GetItemBase(type).Category;

        /// <summary>
        /// Gets the <see cref="GunSoundType"/> associated with a specific <see cref="ItemType"/> and sound index.
        /// </summary>
        /// <param name="type">The <see cref="ItemType"/> of the firearm.</param>
        /// <param name="index">The mapped index of the sound.</param>
        /// <returns>The mapped <see cref="GunSoundType"/>, or <see cref="GunSoundType.Unknown"/> if not found.</returns>
        public static GunSoundType GetGunSoundType(this ItemType type, int index) => type switch
        {
            ItemType.GunCOM15 => index switch
            {
                0 => GunSoundType.DryFire,
                1 => GunSoundType.Fire,
                2 => GunSoundType.SuppressedFire,
                4 => GunSoundType.Equip,
                5 => GunSoundType.MagInsert,
                6 => GunSoundType.MagRemove,
                7 => GunSoundType.Cock,
                8 => GunSoundType.BoltPull,
                9 => GunSoundType.BoltReturn,
                11 => GunSoundType.ChamberEject,
                _ => GunSoundType.Unknown,
            },

            ItemType.GunCOM18 => index switch
            {
                0 => GunSoundType.DryFire,
                1 => GunSoundType.Fire,
                2 => GunSoundType.SuppressedFire,
                3 => GunSoundType.Equip,
                4 => GunSoundType.MagInsert,
                5 => GunSoundType.MagRemove,
                6 => GunSoundType.BoltPull,
                7 => GunSoundType.BoltReturn,
                8 => GunSoundType.ChamberEject,
                9 => GunSoundType.EquipRare,
                _ => GunSoundType.Unknown,
            },

            ItemType.GunRevolver => index switch
            {
                0 => GunSoundType.DryFire,
                1 => GunSoundType.CylinderRotate,
                4 => GunSoundType.Fire,
                5 => GunSoundType.FireBuckshot,
                7 => GunSoundType.Equip,
                8 => GunSoundType.CylinderSpin,
                9 => GunSoundType.CockInitial,
                11 => GunSoundType.ReloadBuckshotEmpty,
                14 => GunSoundType.Reload,
                15 => GunSoundType.EquipRare,
                16 => GunSoundType.EjectBuckshot,
                _ => GunSoundType.Unknown,
            },

            ItemType.GunCom45 => index switch
            {
                0 => GunSoundType.DryFire,
                1 => GunSoundType.Fire,
                2 => GunSoundType.Equip,
                3 => GunSoundType.CockInitial,
                4 => GunSoundType.MagInsert,
                5 => GunSoundType.MagRemove,
                6 => GunSoundType.BoltPull,
                7 => GunSoundType.BoltReturn,
                _ => GunSoundType.Unknown,
            },

            ItemType.ParticleDisruptor => index switch
            {
                0 => GunSoundType.Reload,
                2 => GunSoundType.CockInitial,
                3 => GunSoundType.Inspect,
                4 => GunSoundType.Inspect,
                5 => GunSoundType.Inspect,
                6 => GunSoundType.Equip,
                7 => GunSoundType.FireDisintegrator,
                9 => GunSoundType.FireDisintegrator,
                8 => GunSoundType.FireDisintegratorLast,
                10 => GunSoundType.FireDisintegratorLast,
                11 => GunSoundType.FireBurst3x,
                13 => GunSoundType.FireBurst3x,
                12 => GunSoundType.FireBurst3xLast,
                14 => GunSoundType.FireBurst3xLast,
                _ => GunSoundType.Unknown,
            },

            ItemType.GunFSP9 => index switch
            {
                0 => GunSoundType.DryFire,
                1 => GunSoundType.Fire,
                2 => GunSoundType.SuppressedFire,
                3 => GunSoundType.WeaponHandling,
                4 => GunSoundType.Equip,
                5 => GunSoundType.WeaponHandling,
                7 => GunSoundType.MagRemove,
                8 => GunSoundType.BoltPull,
                9 => GunSoundType.StockExtend,
                11 => GunSoundType.BoltReturn,
                12 => GunSoundType.MagInsert,
                13 => GunSoundType.ChamberEject,
                _ => GunSoundType.Unknown,
            },

            ItemType.GunShotgun => index switch
            {
                0 => GunSoundType.FireDouble,
                1 => GunSoundType.Fire,
                2 => GunSoundType.DryFire,
                3 => GunSoundType.WeaponHandling,
                4 => GunSoundType.MagInsert,
                5 => GunSoundType.MagInsert,
                6 => GunSoundType.BoltPull,
                7 => GunSoundType.BoltReturn,
                8 => GunSoundType.UnloadComplete,
                9 => GunSoundType.ShellEject,
                10 => GunSoundType.Equip,
                _ => GunSoundType.Unknown,
            },

            ItemType.GunFRMG0 => index switch
            {
                0 => GunSoundType.DryFire,
                1 => GunSoundType.Fire,
                2 => GunSoundType.SuppressedFire,
                5 => GunSoundType.Equip,
                7 => GunSoundType.MagRemove,
                8 => GunSoundType.ReloadEjectDrum,
                9 => GunSoundType.Cock,
                10 => GunSoundType.MagInsert,
                11 => GunSoundType.ReloadInsertDrum,
                13 => GunSoundType.ReloadLock,
                14 => GunSoundType.ReloadLockDrum,
                16 => GunSoundType.ChamberEject,
                _ => GunSoundType.Unknown,
            },

            ItemType.GunAK => index switch
            {
                0 => GunSoundType.DryFire,
                1 => GunSoundType.Fire,
                2 => GunSoundType.SuppressedFire,
                6 => GunSoundType.Equip,
                7 => GunSoundType.MagRemove,
                8 => GunSoundType.ReloadEjectDrum,
                10 => GunSoundType.Cock,
                11 => GunSoundType.CockInitial,
                12 => GunSoundType.ReloadInsertDrum,
                14 => GunSoundType.MagInsert,
                19 => GunSoundType.ChamberEject,
                _ => GunSoundType.Unknown,
            },

            ItemType.GunA7 => index switch
            {
                0 => GunSoundType.DryFire,
                1 => GunSoundType.Fire,
                2 => GunSoundType.CockInitial,
                3 => GunSoundType.Equip,
                5 => GunSoundType.MagRemove,
                6 => GunSoundType.WeaponHandling,
                7 => GunSoundType.MagInsert,
                8 => GunSoundType.ChamberEject,
                _ => GunSoundType.Unknown,
            },

            ItemType.GunSCP127 => index switch
            {
                0 => GunSoundType.DryFire,
                1 => GunSoundType.Fire,
                2 => GunSoundType.CockInitial,
                4 => GunSoundType.Equip,
                5 => GunSoundType.Cock,
                6 => GunSoundType.WeaponHandling,
                _ => GunSoundType.Unknown,
            },

            ItemType.GunLogicer => index switch
            {
                0 => GunSoundType.DryFire,
                1 => GunSoundType.Fire,
                2 => GunSoundType.Equip,
                3 => GunSoundType.Cock,
                4 => GunSoundType.BoltPull,
                5 => GunSoundType.MagRemove,
                6 => GunSoundType.MagInsert,
                7 => GunSoundType.BoltReturn,
                8 => GunSoundType.WeaponHandling,
                _ => GunSoundType.Unknown,
            },

            ItemType.GunCrossvec => index switch
            {
                0 => GunSoundType.DryFire,
                1 => GunSoundType.Fire,
                2 => GunSoundType.SuppressedFire,
                4 => GunSoundType.Equip,
                5 => GunSoundType.StockExtend,
                6 => GunSoundType.BoltPull,
                7 => GunSoundType.BoltReturn,
                8 => GunSoundType.MagRemove,
                9 => GunSoundType.MagInsert,
                10 => GunSoundType.WeaponHandling,
                15 => GunSoundType.ChamberEject,
                _ => GunSoundType.Unknown,
            },

            _ => GunSoundType.Unknown,
        };

        /// <summary>
        /// Gets the mapped index associated with a specific <see cref="ItemType"/> and <see cref="GunSoundType"/>.
        /// </summary>
        /// <param name="type">The <see cref="ItemType"/> of the firearm.</param>
        /// <param name="soundType">The <see cref="GunSoundType"/> to find the index for.</param>
        /// <returns>The mapped index, or -1 if not found.</returns>
        public static int GetGunSoundIndex(this ItemType type, GunSoundType soundType) => type switch
        {
            ItemType.GunCOM15 => soundType switch
            {
                GunSoundType.DryFire => 0,
                GunSoundType.Fire => 1,
                GunSoundType.SuppressedFire => 2,
                GunSoundType.Equip => 4,
                GunSoundType.MagInsert => 5,
                GunSoundType.MagRemove => 6,
                GunSoundType.Cock => 7,
                GunSoundType.BoltPull => 8,
                GunSoundType.BoltReturn => 9,
                GunSoundType.ChamberEject => 11,
                _ => -1,
            },

            ItemType.GunCOM18 => soundType switch
            {
                GunSoundType.DryFire => 0,
                GunSoundType.Fire => 1,
                GunSoundType.SuppressedFire => 2,
                GunSoundType.Equip => 3,
                GunSoundType.MagInsert => 4,
                GunSoundType.MagRemove => 5,
                GunSoundType.BoltPull => 6,
                GunSoundType.BoltReturn => 7,
                GunSoundType.ChamberEject => 8,
                GunSoundType.EquipRare => 9,
                _ => -1,
            },

            ItemType.GunRevolver => soundType switch
            {
                GunSoundType.DryFire => 0,
                GunSoundType.CylinderRotate => 1,
                GunSoundType.Fire => 4,
                GunSoundType.FireBuckshot => 5,
                GunSoundType.Equip => 7,
                GunSoundType.CylinderSpin => 8,
                GunSoundType.CockInitial => 9,
                GunSoundType.ReloadBuckshotEmpty => 11,
                GunSoundType.Reload => 14,
                GunSoundType.EquipRare => 15,
                GunSoundType.EjectBuckshot => 16,
                _ => -1,
            },

            ItemType.GunCom45 => soundType switch
            {
                GunSoundType.DryFire => 0,
                GunSoundType.Fire => 1,
                GunSoundType.Equip => 2,
                GunSoundType.CockInitial => 3,
                GunSoundType.MagInsert => 4,
                GunSoundType.MagRemove => 5,
                GunSoundType.BoltPull => 6,
                GunSoundType.BoltReturn => 7,
                _ => -1,
            },

            ItemType.ParticleDisruptor => soundType switch
            {
                GunSoundType.Reload => 0,
                GunSoundType.CockInitial => 2,
                GunSoundType.Inspect => 3,
                GunSoundType.Equip => 6,
                GunSoundType.FireDisintegrator => 7,
                GunSoundType.FireDisintegratorLast => 8,
                GunSoundType.FireBurst3x => 11,
                GunSoundType.FireBurst3xLast => 12,
                _ => -1,
            },

            ItemType.GunFSP9 => soundType switch
            {
                GunSoundType.DryFire => 0,
                GunSoundType.Fire => 1,
                GunSoundType.SuppressedFire => 2,
                GunSoundType.WeaponHandling => 3,
                GunSoundType.Equip => 4,
                GunSoundType.MagRemove => 7,
                GunSoundType.BoltPull => 8,
                GunSoundType.StockExtend => 9,
                GunSoundType.BoltReturn => 11,
                GunSoundType.MagInsert => 12,
                GunSoundType.ChamberEject => 13,
                _ => -1,
            },

            ItemType.GunShotgun => soundType switch
            {
                GunSoundType.FireDouble => 0,
                GunSoundType.Fire => 1,
                GunSoundType.DryFire => 2,
                GunSoundType.WeaponHandling => 3,
                GunSoundType.MagInsert => 4,
                GunSoundType.BoltPull => 6,
                GunSoundType.BoltReturn => 7,
                GunSoundType.UnloadComplete => 8,
                GunSoundType.ShellEject => 9,
                GunSoundType.Equip => 10,
                _ => -1,
            },

            ItemType.GunFRMG0 => soundType switch
            {
                GunSoundType.DryFire => 0,
                GunSoundType.Fire => 1,
                GunSoundType.SuppressedFire => 2,
                GunSoundType.Equip => 5,
                GunSoundType.MagRemove => 7,
                GunSoundType.ReloadEjectDrum => 8,
                GunSoundType.Cock => 9,
                GunSoundType.MagInsert => 10,
                GunSoundType.ReloadInsertDrum => 11,
                GunSoundType.ReloadLock => 13,
                GunSoundType.ReloadLockDrum => 14,
                GunSoundType.ChamberEject => 16,
                _ => -1,
            },

            ItemType.GunAK => soundType switch
            {
                GunSoundType.DryFire => 0,
                GunSoundType.Fire => 1,
                GunSoundType.SuppressedFire => 2,
                GunSoundType.Equip => 6,
                GunSoundType.MagRemove => 7,
                GunSoundType.ReloadEjectDrum => 8,
                GunSoundType.Cock => 10,
                GunSoundType.CockInitial => 11,
                GunSoundType.ReloadInsertDrum => 12,
                GunSoundType.MagInsert => 14,
                GunSoundType.ChamberEject => 19,
                _ => -1,
            },

            ItemType.GunA7 => soundType switch
            {
                GunSoundType.DryFire => 0,
                GunSoundType.Fire => 1,
                GunSoundType.CockInitial => 2,
                GunSoundType.Equip => 3,
                GunSoundType.MagRemove => 5,
                GunSoundType.WeaponHandling => 6,
                GunSoundType.MagInsert => 7,
                GunSoundType.ChamberEject => 8,
                _ => -1,
            },

            ItemType.GunSCP127 => soundType switch
            {
                GunSoundType.DryFire => 0,
                GunSoundType.Fire => 1,
                GunSoundType.CockInitial => 2,
                GunSoundType.Equip => 4,
                GunSoundType.Cock => 5,
                GunSoundType.WeaponHandling => 6,
                _ => -1,
            },

            ItemType.GunLogicer => soundType switch
            {
                GunSoundType.DryFire => 0,
                GunSoundType.Fire => 1,
                GunSoundType.Equip => 2,
                GunSoundType.Cock => 3,
                GunSoundType.BoltPull => 4,
                GunSoundType.MagRemove => 5,
                GunSoundType.MagInsert => 6,
                GunSoundType.BoltReturn => 7,
                GunSoundType.WeaponHandling => 8,
                _ => -1,
            },

            ItemType.GunCrossvec => soundType switch
            {
                GunSoundType.DryFire => 0,
                GunSoundType.Fire => 1,
                GunSoundType.SuppressedFire => 2,
                GunSoundType.Equip => 4,
                GunSoundType.StockExtend => 5,
                GunSoundType.BoltPull => 6,
                GunSoundType.BoltReturn => 7,
                GunSoundType.MagRemove => 8,
                GunSoundType.MagInsert => 9,
                GunSoundType.WeaponHandling => 10,
                GunSoundType.ChamberEject => 15,
                _ => -1,
            },

            _ => -1,
        };

        /// <summary>
        /// Checks if the specified <see cref="Firearm"/> has the specified <see cref="AttachmentName"/>.
        /// </summary>
        /// <param name="firearm">Weapon to check.</param>
        /// <param name="attachment">Attachment to check.</param>
        /// <returns><c>true</c> if weapon has the specified attachment. Otherwise, <c>false</c>.</returns>
        public static bool HasAttachment(this Firearm firearm, AttachmentName attachment) => firearm.Attachments.FirstOrDefault(x => x.Name == attachment)?.IsEnabled ?? false;
    }
}