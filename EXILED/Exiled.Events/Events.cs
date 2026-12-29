// -----------------------------------------------------------------------
// <copyright file="Events.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events
{
    using System;
    using System.Diagnostics;

    using CentralAuth;

    using Exiled.API.Enums;
    using Exiled.API.Features;
    using Exiled.Events.Features;

    using PlayerRoles.RoleAssign;

    /// <summary>
    /// Patch and unpatch events into the game.
    /// </summary>
    public sealed class Events : Plugin<Config>
    {
        /// <summary>
        /// Gets the plugin instance.
        /// </summary>
        public static Events? Instance { get; private set; }

        /// <inheritdoc/>
        public override PluginPriority Priority { get; } = PluginPriority.First;

        /// <summary>
        /// Gets the <see cref="Features.Patcher"/> used to employ all patches.
        /// </summary>
        public Patcher Patcher { get; private set; } = null!;

        /// <inheritdoc/>
        public override void OnEnabled()
        {
            Instance = this;
            base.OnEnabled();

            Stopwatch watch = Stopwatch.StartNew();

            Patch();

            watch.Stop();

            Log.Info($"{(Config.UseDynamicPatching ? "Non-event" : "All")} patches completed in {watch.Elapsed}");
            PlayerAuthenticationManager.OnInstanceModeChanged -= RoleAssigner.CheckLateJoin;

            Handlers.Internal.Registration.InternalHandlers.Register();
            Handlers.Internal.Registration.EventRegistration.Register();

            ServerConsole.ReloadServerName();
        }

        /// <inheritdoc/>
        public override void OnDisabled()
        {
            base.OnDisabled();

            Unpatch();

            Handlers.Internal.Registration.InternalHandlers.Unregister();
            Handlers.Internal.Registration.EventRegistration.Unregister();
        }

        /// <summary>
        /// Patches all events.
        /// </summary>
        public void Patch()
        {
            try
            {
                Patcher = new Patcher();
#if DEBUG
                bool lastDebugStatus = HarmonyLib.Harmony.DEBUG;
                HarmonyLib.Harmony.DEBUG = true;
#endif
                Patcher.PatchAll(!Config.UseDynamicPatching, out int failedPatch);

                if (failedPatch == 0)
                    Log.Debug("Events patched successfully!");
                else
                    Log.Error($"Patching failed! There are {failedPatch} broken patches.");
#if DEBUG
                HarmonyLib.Harmony.DEBUG = lastDebugStatus;
#endif
            }
            catch (Exception exception)
            {
                Log.Error($"Patching failed!\n{exception}");
            }
        }

        /// <summary>
        /// Unpatches all events.
        /// </summary>
        public void Unpatch()
        {
            Log.Debug("Unpatching events...");
            Patcher.UnpatchAll();
            Patcher = null!;
            Log.Debug("All events have been unpatched complete. Goodbye!");
        }
    }
}