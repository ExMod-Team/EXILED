// -----------------------------------------------------------------------
// <copyright file="RestartingRound.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Events.Server
{
    using Exiled.Events.Attributes;

    using HarmonyLib;

    using RoundRestarting;

    /// <summary>
    /// Patches <see cref="RoundRestart.ServerRestartRound"/>.
    /// Adds the <see cref="Handlers.Server.RestartingRound" /> event.
    /// </summary>
    [EventPatch(typeof(Handlers.Server), nameof(Handlers.Server.RestartingRound))]
    [HarmonyPatch(typeof(RoundRestart), nameof(RoundRestart.ServerRestartRound))]
    internal static class RestartingRound
    {
        private static void Prefix()
        {
            Handlers.Server.OnRestartingRound();
        }
    }
}