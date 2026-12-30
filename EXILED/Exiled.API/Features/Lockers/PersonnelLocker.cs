// -----------------------------------------------------------------------
// <copyright file="PersonnelLocker.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.API.Features.Lockers
{
    using Exiled.API.Interfaces;

    using MapGeneration.Distributors;

    using BasePersonnelLocker = MapGeneration.Distributors.PersonnelLocker;

    /// <summary>
    /// Represents a facility personnel locker.
    /// </summary>
    public class PersonnelLocker : Locker, IWrapper<BasePersonnelLocker>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PersonnelLocker"/> class.
        /// </summary>
        /// <param name="locker">The base <see cref="BasePersonnelLocker"/>.</param>
        internal PersonnelLocker(BasePersonnelLocker locker)
            : base(locker)
        {
            Base = locker;
        }

        /// <summary>
        /// Gets the base <see cref="BasePersonnelLocker"/>.
        /// </summary>
        public new BasePersonnelLocker Base { get; }

        /// <summary>
        /// Gets the type of staff member assigned to this locker, or <see cref="PersonnelLockerOwner.Vacant"/> if unassigned.
        /// </summary>
        public PersonnelLockerOwner Owner => Base.Owner;

        /// <summary>
        /// Gets or sets the loot table used when the server fills the chambers.
        /// Changing the table does not replace items already spawned.
        /// </summary>
        public PersonnelLockerLoot[] Loots
        {
            get => Base.Loots;
            set => Base.Loots = value;
        }
    }
}