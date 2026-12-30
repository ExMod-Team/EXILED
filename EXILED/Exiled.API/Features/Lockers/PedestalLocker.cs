// -----------------------------------------------------------------------
// <copyright file="PedestalLocker.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.API.Features.Lockers
{
    using Exiled.API.Interfaces;

    using MapGeneration.Distributors;

    using UnityEngine;

    /// <summary>
    /// Represents an SCP item pedestal with a separate drawer.
    /// </summary>
    public class PedestalLocker : Locker, IWrapper<PedestalScpLocker>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PedestalLocker"/> class.
        /// </summary>
        /// <param name="locker">The base <see cref="PedestalScpLocker"/>.</param>
        internal PedestalLocker(PedestalScpLocker locker)
            : base(locker)
        {
            Base = locker;
        }

        /// <summary>
        /// Gets the base <see cref="PedestalScpLocker"/>.
        /// </summary>
        public new PedestalScpLocker Base { get; }

        /// <summary>
        /// Gets or sets a value indicating whether the drawer is open.
        /// Setting this directly bypasses player interaction events and the drawer cooldown.
        /// </summary>
        public bool IsDrawerOpen
        {
            get => Base._drawerOpen;
            set => Base.Network_drawerOpen = value;
        }

        /// <summary>
        /// Gets or sets the minimum time in seconds between player interactions with the drawer.
        /// </summary>
        public float DrawerCooldown
        {
            get => Base._drawerInteractionCooldown;
            set => Base._drawerInteractionCooldown = value;
        }

        /// <summary>
        /// Gets a value indicating whether the drawer cooldown has elapsed.
        /// </summary>
        public bool CanInteractWithDrawer => Time.time - Base._lastDrawerInteractionTime >= DrawerCooldown;
    }
}