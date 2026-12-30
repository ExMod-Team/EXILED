// -----------------------------------------------------------------------
// <copyright file="Phone.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.API.Features
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics.CodeAnalysis;
    using System.Linq;

    using Enums;

    using Interfaces;

    using PlayerRoles.Voice.LandlinePhones;

    using UnityEngine;

    /// <summary>
    /// The wrapper for <see cref="LandlinePhone"/>.
    /// </summary>
    public class Phone : IWrapper<LandlinePhone>, IWorldSpace
    {
        /// <summary>
        /// A <see cref="Dictionary{TKey,TValue}"/> containing all known <see cref="LandlinePhone"/>s and their corresponding <see cref="Phone"/>.
        /// </summary>
        internal static readonly Dictionary<LandlinePhone, Phone> LandlinePhoneToPhone = new(32, new ComponentsEqualityComparer());

        private static readonly Dictionary<string, PhoneType> NameToPhoneType = new()
        {
            ["LCZ OFFICES"] = PhoneType.LczOffices,
            ["SCP-914 CONT"] = PhoneType.LczScp914Cont,
            ["LCZ ARMORY"] = PhoneType.LczArmory,
            ["PT ROOM"] = PhoneType.LczPtRoom,
            ["GLASSROOM"] = PhoneType.LczGlassroom,
            ["TC CONTROL"] = PhoneType.TcControl,
            ["SCP-049 CC"] = PhoneType.HczScp049Cc,
            ["SCP-939 LAB"] = PhoneType.HczScp939Lab,
            ["SCP-079 CC"] = PhoneType.HczScp079Cc,
            ["SCP-096 CC"] = PhoneType.HczScp096Cc,
            ["SEGMENTUM LAB"] = PhoneType.HczSegmentumLab,
            ["HCZ ARMORY"] = PhoneType.HczArmory,
            ["TESTROOM"] = PhoneType.HczTestroom,
            ["JUNK ROOM"] = PhoneType.HczJunkRoom,
            ["SCP-106 CC"] = PhoneType.HczScp106Cc,
            ["EZ LARGE OFFICE"] = PhoneType.EzLargeOffice,
            ["INTERCOM"] = PhoneType.EzIntercom,
            ["THREE WAY"] = PhoneType.EzThreeWay,
            ["EZ SMALL OFFICE"] = PhoneType.EzSmallOffice,
            ["EZ TWO-STORY OFFICE"] = PhoneType.EzTwoStoryOffice,
        };

        /// <summary>
        /// Initializes a new instance of the <see cref="Phone"/> class.
        /// </summary>
        /// <param name="phone">The base phone.</param>
        internal Phone(LandlinePhone phone)
        {
            Base = phone;
            LandlinePhoneToPhone.Add(phone, this);
            Type = GetPhoneType();

            if (Type is PhoneType.Unknown)
                Log.Warn($"[Phone] Add PhoneType entry for: [Room: {Room?.Type ?? RoomType.Unknown} Name: {Name}]");
        }

        /// <summary>
        /// Gets a <see cref="IEnumerable{T}"/> of <see cref="Phone"/> which contains all the <see cref="Phone"/> instances.
        /// </summary>
        public static IReadOnlyCollection<Phone> List => LandlinePhoneToPhone.Values;

        /// <summary>
        /// Gets the base <see cref="LandlinePhone"/>.
        /// </summary>
        public LandlinePhone Base { get; }

        /// <summary>
        /// Gets the phone's <see cref="UnityEngine.GameObject"/>.
        /// </summary>
        public GameObject GameObject => Base.gameObject;

        /// <summary>
        /// Gets the phone's <see cref="UnityEngine.Transform"/>.
        /// </summary>
        public Transform Transform => Base.transform;

        /// <summary>
        /// Gets or sets the phone's position.
        /// </summary>
        public Vector3 Position
        {
            get => Base.Position;

            set
            {
                Base.Position = value;
                Transform.position = value;
                Map.Respawn(Base);
            }
        }

        /// <summary>
        /// Gets or sets the phone's rotation.
        /// </summary>
        public Quaternion Rotation
        {
            get => Transform.rotation;

            set
            {
                Transform.rotation = value;
                Map.Respawn(Base);
            }
        }

        /// <summary>
        /// Gets the phone's <see cref="Room"/>.
        /// </summary>
        public Room? Room => field ??= Room.Get(Base.Position);

        /// <summary>
        /// Gets the phone's <see cref="PhoneType"/>.
        /// </summary>
        public PhoneType Type { get; }

        /// <summary>
        /// Gets or sets the name of the phone.
        /// </summary>
        public string Name
        {
            get => Base.PhoneName;
            set => Base.PhoneName = value;
        }

        /// <summary>
        /// Gets or sets the current state of the phone.
        /// </summary>
        public LandlinePhone.PhoneState State
        {
            get => Base.CurState;
            set => Base.CurState = value;
        }

        /// <summary>
        /// Gets the player currently using this phone.
        /// </summary>
        /// <remarks>Can be <see langword="null"/>.</remarks>
        public Player? CurrentUser => Player.Get(LandlineCallManager.ServerGetPhoneUsers(Base));

        /// <summary>
        /// Gets a <see cref="IEnumerable{T}"/> of <see cref="Phone"/> which contains all the <see cref="Phone"/> instances given a <see cref="IEnumerable{T}"/> of <see cref="LandlinePhone"/>.
        /// </summary>
        /// <param name="phones">The <see cref="IEnumerable{T}"/> of <see cref="LandlinePhone"/>.</param>
        /// <returns>A <see cref="IEnumerable{T}"/> of <see cref="Phone"/>.</returns>
        public static IEnumerable<Phone> Get(IEnumerable<LandlinePhone> phones) => phones.Select(Get)!;

        /// <summary>
        /// Gets the <see cref="Phone"/> belonging to the <see cref="LandlinePhone"/>, if any.
        /// </summary>
        /// <param name="landlinePhone">The base <see cref="LandlinePhone"/>.</param>
        /// <returns>A <see cref="Phone"/> or <see langword="null"/> if not found.</returns>
        [return: NotNullIfNotNull(nameof(landlinePhone))]
        public static Phone? Get(LandlinePhone? landlinePhone)
        {
            if (landlinePhone == null)
                return null;

            if (LandlinePhoneToPhone.TryGetValue(landlinePhone, out Phone phone))
                return phone;

            return new Phone(landlinePhone);
        }

        /// <summary>
        /// Gets the <see cref="Phone"/> belonging to the <see cref="UnityEngine.GameObject"/>, if any.
        /// </summary>
        /// <param name="gameObject">The base <see cref="UnityEngine.GameObject"/>.</param>
        /// <returns>A <see cref="Phone"/> or <see langword="null"/> if not found.</returns>
        public static Phone? Get(GameObject? gameObject) => gameObject ? Get(gameObject.GetComponentInParent<LandlinePhone>(false)) : null;

        /// <summary>
        /// Gets a <see cref="Phone"/> given the specified <paramref name="phoneName"/>.
        /// </summary>
        /// <param name="phoneName">The name of the phone.</param>
        /// <returns>The <see cref="Phone"/> or <see langword="null"/> if not found.</returns>
        public static Phone? Get(string phoneName) => List.FirstOrDefault(phone => phone.Name == phoneName);

        /// <summary>
        /// Gets a <see cref="Phone"/> given the specified <paramref name="phoneType"/>.
        /// </summary>
        /// <param name="phoneType">The <see cref="PhoneType"/> to search for.</param>
        /// <returns>The <see cref="Phone"/> with the given <see cref="PhoneType"/> or <see langword="null"/> if not found.</returns>
        public static Phone? Get(PhoneType phoneType) => List.FirstOrDefault(phone => phone.Type == phoneType);

        /// <summary>
        /// Gets a <see cref="IEnumerable{T}"/> of <see cref="Phone"/> filtered based on a predicate.
        /// </summary>
        /// <param name="predicate">The condition to satisfy.</param>
        /// <returns>A <see cref="IEnumerable{T}"/> of <see cref="Phone"/> which contains elements that satisfy the condition.</returns>
        public static IEnumerable<Phone> Get(Func<Phone, bool> predicate) => List.Where(predicate);

        /// <summary>
        /// Get a <see cref="IEnumerable{T}"/> of <see cref="Phone"/> which contains all the <see cref="Phone"/> instance given a <see cref="IEnumerable{T}"/> of <see cref="LandlinePhone"/>.
        /// </summary>
        /// <param name="phones">the <see cref="IEnumerable{T}"/> of <see cref="LandlinePhone"/>.</param>
        /// <param name="result">return a <see cref="IEnumerable{T}"/> of <see cref="Phone"/>, it's can be valid, or <see langword="null"/>, depending if <see cref="LandlinePhone"/> it's null.</param>
        /// <returns>a bool result if return sequence contain valid element.</returns>
        public static bool TryGet(IEnumerable<LandlinePhone> phones, out IEnumerable<Phone> result) => (result = Get(phones)).Any();

        /// <summary>
        /// Gets the <see cref="Phone"/> belonging to the <see cref="LandlinePhone"/>, if any.
        /// </summary>
        /// <param name="phone">The base <see cref="LandlinePhone"/>.</param>
        /// <param name="result">The instance of <see cref="Phone"/> which <see cref="LandlinePhone"/> base.</param>
        /// <returns><see langword="true"/> if <see cref="Phone"/> is not <see langword="null"/>, or <see langword="false"/> if <see cref="Phone"/> is <see langword="null"/>.</returns>
        public static bool TryGet(LandlinePhone phone, [NotNullWhen(true)] out Phone? result) => (result = Get(phone)) != null;

        /// <summary>
        /// Gets the <see cref="Phone"/> belonging to the <see cref="LandlinePhone"/>, if any.
        /// </summary>
        /// <param name="gameObject">The <see cref="GameObject"/> of the phone.</param>
        /// <param name="result">The instance of <see cref="Phone"/> which <see cref="LandlinePhone"/> base.</param>
        /// <returns><see langword="true"/> if <see cref="Phone"/> is not <see langword="null"/>, or <see langword="false"/> if <see cref="Phone"/> is <see langword="null"/>.</returns>
        public static bool TryGet(GameObject gameObject, [NotNullWhen(true)] out Phone? result) => (result = Get(gameObject)) != null;

        /// <summary>
        /// Gets a <see cref="Phone"/> given the specified <paramref name="phoneName"/>.
        /// </summary>
        /// <param name="phoneName">The name of the phone.</param>
        /// <param name="result">The <see cref="Phone"/>, if <paramref name="phoneName"/> is valid.</param>
        /// <returns><see langword="true"/> if <see cref="Phone"/> is not <see langword="null"/>, or <see langword="false"/> if <see cref="Phone"/> is <see langword="null"/>.</returns>
        public static bool TryGet(string phoneName, [NotNullWhen(true)] out Phone? result) => (result = Get(phoneName)) != null;

        /// <summary>
        /// Gets a <see cref="Phone"/> given the specified <paramref name="phoneType"/>.
        /// </summary>
        /// <param name="phoneType">The <see cref="PhoneType"/> to search for.</param>
        /// <param name="result">The <see cref="Phone"/> with the given <see cref="PhoneType"/>.</param>
        /// <returns><see langword="true"/> if <see cref="Phone"/> is not <see langword="null"/>, or <see langword="false"/> if <see cref="Phone"/> is <see langword="null"/>.</returns>
        public static bool TryGet(PhoneType phoneType, [NotNullWhen(true)] out Phone? result) => (result = Get(phoneType)) != null;

        /// <summary>
        /// Gets a <see cref="IEnumerable{T}"/> of <see cref="Phone"/> filtered based on a predicate.
        /// </summary>
        /// <param name="predicate">The condition to satisfy.</param>
        /// <param name="result">A <see cref="IEnumerable{T}"/> of <see cref="Phone"/> which contains elements that satisfy the condition.</param>
        /// <returns><see langword="true"/> if <see cref="Phone"/> is not <see langword="null"/>, or <see langword="false"/> if <see cref="Phone"/> is <see langword="null"/>.</returns>
        public static bool TryGet(Func<Phone, bool> predicate, out IEnumerable<Phone> result) => (result = Get(predicate)).Any();

        /// <summary>
        /// Returns the Phone in a human-readable format.
        /// </summary>
        /// <returns>A string containing Phone-related data.</returns>
        public override string ToString() => $"({Type}) [{Room}] *{Name}* |{State}| ={CurrentUser?.ToString() ?? "null"}=";

        private PhoneType GetPhoneType()
        {
            if (Name is "UNNAMED PHONE" && Room?.Type is RoomType.HczEzCheckpointA or RoomType.HczEzCheckpointB)
                return PhoneType.HczEzCheckpoint;
            return NameToPhoneType.GetValueOrDefault(Name, PhoneType.Unknown);
        }
    }
}