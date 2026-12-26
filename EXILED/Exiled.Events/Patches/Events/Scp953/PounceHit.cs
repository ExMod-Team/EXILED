// -----------------------------------------------------------------------
// <copyright file="PounceHit.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Events.Scp953
{
    using Exiled.API.Enums;
    using Exiled.API.Features;
    using Exiled.Events.Attributes;
    using Exiled.Events.EventArgs.Scp953;

    using HarmonyLib;

    using PlayerRoles;
    using PlayerRoles.PlayableScps.Scp953;

    using PlayerStatsSystem;

    using UnityEngine;

    /// <summary>
    /// Patches <see cref="Scp953GrappleHandler.ServerApplyDamage"/> to raise the pounce hit and grapple events.
    /// </summary>
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.PounceHit))]
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.Grappling))]
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.Grappled))]
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.GainingEssence))]
    [HarmonyPatch(typeof(Scp953GrappleHandler), nameof(Scp953GrappleHandler.ServerApplyDamage))]
    internal static class PounceHit
    {
        private static bool Prefix(
            [HarmonyArgument("__instance")] Scp953GrappleHandler handler,
            Vector3 ownPos,
            ReferenceHub target,
            Vector3 targetPos,
            bool wantsToGrapple,
            out bool grappleFailed)
        {
            if (Physics.Linecast(ownPos, targetPos, PlayerRolesUtils.AttackMask))
            {
                grappleFailed = true;
                return false;
            }

            Player player = Player.Get(handler.Owner);
            Player victim = Player.Get(target);

            if (wantsToGrapple && Scp953GrappleHandler.ValidateGrappling(target))
            {
                GrapplingEventArgs grab = new(player, victim);
                Handlers.Scp953.OnGrappling(grab);

                grappleFailed = !grab.IsAllowed;

                if (grappleFailed)
                {
                    handler._pounce.State = Scp953PounceState.LandMiss;
                    return false;
                }

                handler.ServerInitializeGrapple(target);
                Handlers.Scp953.OnGrappled(new GrappledEventArgs(player, victim));
                return false;
            }

            grappleFailed = wantsToGrapple;

            PounceHitEventArgs hit = new(player, victim);
            Handlers.Scp953.OnPounceHit(hit);

            if (!hit.IsAllowed)
            {
                handler._pounce.State = Scp953PounceState.LandMiss;
                return false;
            }

            handler.GrantBonus<HumeShieldStat>(hit.HumeShieldBonus);

            bool damaged = target.playerStats.DealDamage(
                new Scp953DamageHandler(handler.CastRole, hit.Damage, Scp953DamageType.Pounce));

            Hitmarker.SendHitmarkerDirectly(handler.Owner, 1f);
            handler._pounce.State = Scp953PounceState.LandHitRegular;

            if (damaged && !target.IsAlive())
                hit.Scp953.GrantEssence(hit.EssenceBonus, EssenceGainReason.PounceKill);

            return false;
        }
    }
}