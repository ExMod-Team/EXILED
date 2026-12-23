// -----------------------------------------------------------------------
// <copyright file="LightControllersList.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Handlers.Internal
{
    using Exiled.API.Features;

    /// <summary>
    /// Handles adding and removing from <see cref="LightController.RoomLightControllerToLightController"/>.
    /// </summary>
    internal static class LightControllersList
    {
        /// <summary>
        /// Called after a RoomLightController is spawned. Hooked to <see cref="RoomLightController.OnAdded"/>.
        /// </summary>
        /// <param name="roomlightController">The spawned RoomLightController.</param>
        public static void OnSpawnedLightController(RoomLightController roomlightController) => LightController.Get(roomlightController);

        /// <summary>
        /// Called before a RoomLightController is destroyed. Hooked to <see cref="RoomLightController.OnRemoved"/>.
        /// </summary>
        /// <param name="roomLightController">The destroyed RoomLightController.</param>
        public static void OnRemovedLightController(RoomLightController roomLightController) => LightController.RoomLightControllerToLightController.Remove(roomLightController);
    }
}