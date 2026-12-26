// -----------------------------------------------------------------------
// <copyright file="RemovingOutline.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

#pragma warning disable SA1313 // Parameter names should begin with lower-case letter

namespace Exiled.Events.Patches.Events.Outlines
{
    using System.Collections.Generic;
    using System.Reflection;

    using Effects.Outlines;

    using Exiled.API.Features;
    using Exiled.API.Features.Pickups;
    using Exiled.Events.Attributes;
    using Exiled.Events.EventArgs.Interfaces;
    using Exiled.Events.EventArgs.Item;
    using Exiled.Events.EventArgs.Player;

    using HarmonyLib;

    using InventorySystem.Items.Pickups;

    using static HarmonyLib.AccessTools;

    /// <summary>
    /// Patches both overloads of <see cref="OutlineEffectController.TryRemoveOutline(int)"/> to raise player and pickup outline events.
    /// </summary>
    [EventPatch(typeof(Handlers.Player), nameof(Handlers.Player.RemovingOutline))]
    [EventPatch(typeof(Handlers.Player), nameof(Handlers.Player.RemovedOutline))]
    [EventPatch(typeof(Handlers.Item), nameof(Handlers.Item.RemovingPickupOutline))]
    [EventPatch(typeof(Handlers.Item), nameof(Handlers.Item.RemovedPickupOutline))]
    [HarmonyPatch]
    internal static class RemovingOutline
    {
        private static IEnumerable<MethodBase> TargetMethods()
        {
            yield return Method(typeof(OutlineEffectController), nameof(OutlineEffectController.TryRemoveOutline), new[] { typeof(int) });
            yield return Method(typeof(OutlineEffectController), nameof(OutlineEffectController.TryRemoveOutline), new[] { typeof(OutlineEffect) });
        }

        private static bool Prefix(OutlineEffectController __instance, object __0, out IDeniableEvent __state)
        {
            __state = null;

            // if (effect.IsServerCreated) return TryRemoveOutline(effect.OutlineId);
            if (__0 is OutlineEffect { IsServerCreated: true })
                return true;

            OutlineEffect effect = __0 as OutlineEffect;
            if (__0 is int id && !__instance.TryGetOutline(id, out effect))
                return true;

            if (__instance.Target is ReferenceHub hub && Player.TryGet(hub, out Player player))
            {
                RemovingOutlineEventArgs ev = new(player, effect);
                Handlers.Player.OnRemovingOutline(ev);
                __state = ev;
            }
            else if (__instance.TryGetComponent(out ItemPickupBase pickup))
            {
                RemovingPickupOutlineEventArgs ev = new(Pickup.Get(pickup), effect);
                Handlers.Item.OnRemovingPickupOutline(ev);
                __state = ev;
            }

            return __state?.IsAllowed ?? true;
        }

        private static void Postfix(bool __result, IDeniableEvent __state)
        {
            if (!__result)
                return;

            if (__state is RemovingOutlineEventArgs player)
                Handlers.Player.OnRemovedOutline(new(player.Player, player.Effect));
            else if (__state is RemovingPickupOutlineEventArgs pickup)
                Handlers.Item.OnRemovedPickupOutline(new(pickup.Pickup, pickup.Effect));
        }
    }
}