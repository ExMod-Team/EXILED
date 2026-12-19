// -----------------------------------------------------------------------
// <copyright file="ClearingOutlines.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

#pragma warning disable SA1313 // Parameter names should begin with lower-case letter

namespace Exiled.Events.Patches.Events.Outlines
{
    using System.Linq;

    using Effects.Outlines;

    using Exiled.Events.Attributes;

    using HarmonyLib;

    /// <summary>
    /// Patches <see cref="OutlineEffectController.ClearAllOutlines"/> to allow cancelling individual removals.
    /// </summary>
    [EventPatch(typeof(Handlers.Player), nameof(Handlers.Player.RemovingOutline))]
    [EventPatch(typeof(Handlers.Player), nameof(Handlers.Player.RemovedOutline))]
    [EventPatch(typeof(Handlers.Item), nameof(Handlers.Item.RemovingPickupOutline))]
    [EventPatch(typeof(Handlers.Item), nameof(Handlers.Item.RemovedPickupOutline))]
    [HarmonyPatch(typeof(OutlineEffectController), nameof(OutlineEffectController.ClearAllOutlines))]
    internal static class ClearingOutlines
    {
        private static bool Prefix(OutlineEffectController __instance, bool removeEachOutline)
        {
            if (!removeEachOutline || !ServerStatic.IsDedicated)
                return true;

            foreach (OutlineEffect effect in __instance.AllAvailableOutlines.ToArray())
            {
                if (!__instance.TryRemoveOutline(effect) || __instance._activeOutlines.Count == __instance._allOutlines.Count)
                    continue;

                // OutlineEffect.CompareTo compares only Priority.
                __instance._activeOutlines.UnionWith(__instance._allOutlines);
                __instance._maxCached = __instance._activeOutlines.Max;
                OutlineEffectController.ActiveControllers.Add(__instance);
            }

            return false;
        }
    }
}