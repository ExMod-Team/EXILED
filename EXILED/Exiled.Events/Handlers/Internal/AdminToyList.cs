// -----------------------------------------------------------------------
// <copyright file="AdminToyList.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Handlers.Internal
{
    using Exiled.API.Features.Toys;

    /// <summary>
    /// Handles adding and removing from <see cref="AdminToy.List"/>.
    /// </summary>
    internal static class AdminToyList
    {
        /// <summary>
        /// Called after a admin toy is spawned. Hooked to <see cref="AdminToys.AdminToyBase.OnAdded"/>.
        /// </summary>
        /// <param name="adminToy">The spawned admin toy.</param>
        public static void OnAddedAdminToys(AdminToys.AdminToyBase adminToy) => AdminToy.Get(adminToy);

        /// <summary>
        /// Called before a admin toy is destroyed. Hooked to <see cref="AdminToys.AdminToyBase.OnRemoved"/>.
        /// </summary>
        /// <param name="adminToy">The destroyed admin toy.</param>
        public static void OnRemovedAdminToys(AdminToys.AdminToyBase adminToy) => AdminToy.BaseToAdminToy.Remove(adminToy);
    }
}