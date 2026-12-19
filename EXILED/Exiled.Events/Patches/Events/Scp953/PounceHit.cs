// -----------------------------------------------------------------------
// <copyright file="PounceHit.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Events.Scp953
{
#pragma warning disable SA1313

    using Exiled.API.Enums;
    using Exiled.API.Features;
    using Exiled.Events.Attributes;
    using Exiled.Events.EventArgs.Scp953;

    using HarmonyLib;

    using Mirror;

    using PlayerRoles;
    using PlayerRoles.FirstPersonControl;
    using PlayerRoles.PlayableScps.Scp953;

    using PlayerStatsSystem;

    using RelativePositioning;

    using UnityEngine;

    using Utils.Networking;

    /// <summary>
    /// Patches <see cref="Scp953GrappleHandler.ServerProcessHit"/> to raise the pounce hit and grapple events.
    /// </summary>
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.PounceHit))]
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.Grappling))]
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.Grappled))]
    [EventPatch(typeof(Handlers.Scp953), nameof(Handlers.Scp953.GainingEssence))]
    [HarmonyPatch(typeof(Scp953GrappleHandler), nameof(Scp953GrappleHandler.ServerProcessHit))]
    internal static class PounceHit
    {
        private static bool Prefix(Scp953GrappleHandler __instance, NetworkReader reader, bool wantsToGrapple, ref bool __result)
        {
            __result = false;
            if (__instance._pounce.State != Scp953PounceState.Triggered)
                return false;

            ReferenceHub owner = __instance.Owner;
            Vector3 position = reader.ReadRelativePosition().Position;
            ReferenceHub target = reader.ReadReferenceHub();
            RelativePosition targetPosition = reader.ReadRelativePosition();

            if (target == null || !HitboxIdentity.IsEnemy(owner, target))
                return false;

            if (target.roleManager.CurrentRole is not FpcStandardRoleBase { FpcModule: var module })
                return false;

            using (new FpcBacktracker(target, targetPosition.Position))
            using (new FpcBacktracker(owner, module.Position, Quaternion.identity))
            {
                Vector3 offset = module.Position - __instance.CastRole.FpcModule.Position;
                if (offset.SqrMagnitudeIgnoreY() > __instance._overallTolerance * __instance._overallTolerance)
                    return false;

                if (offset.y > __instance._overallTolerance || offset.y < -__instance._bottomTolerance)
                    return false;
            }

            using (new FpcBacktracker(owner, position, Quaternion.identity))
                position = __instance.CastRole.FpcModule.Position;

            Transform transform = target.transform;
            Vector3 previousPosition = module.Position;
            Quaternion previousRotation = transform.rotation;
            bool damaged = false;
            __result = true;

            try
            {
                transform.forward = -owner.transform.forward;
                module.Position = new Vector3(position.x, previousPosition.y, position.z);

                if (Physics.Linecast(position, previousPosition, PlayerRolesUtils.AttackMask))
                    return false;

                Player player = Player.Get(owner);
                Player victim = Player.Get(target);
                if (wantsToGrapple && Scp953GrappleHandler.ValidateGrappling(target))
                {
                    GrapplingEventArgs grab = new(player, victim);
                    Handlers.Scp953.OnGrappling(grab);

                    if (!grab.IsAllowed)
                    {
                        __instance._pounce.State = Scp953PounceState.LandMiss;
                        __result = false;
                        return false;
                    }

                    __instance.ServerInitializeGrapple(target);
                    Handlers.Scp953.OnGrappled(new GrappledEventArgs(player, victim));
                    return false;
                }

                __result = !wantsToGrapple;
                PounceHitEventArgs hit = new(player, victim);
                Handlers.Scp953.OnPounceHit(hit);

                if (!hit.IsAllowed)
                {
                    __instance._pounce.State = Scp953PounceState.LandMiss;
                    return false;
                }

                __instance.GrantBonus<HumeShieldStat>(hit.HumeShieldBonus);
                damaged = target.playerStats.DealDamage(new Scp953DamageHandler(__instance.CastRole, hit.Damage, Scp953DamageType.Pounce));
                Hitmarker.SendHitmarkerDirectly(owner, 1f);
                __instance._pounce.State = Scp953PounceState.LandHitRegular;

                if (damaged && !target.IsAlive())
                    hit.Scp953.GrantEssence(hit.EssenceBonus, EssenceGainReason.PounceKill);

                return false;
            }
            finally
            {
                if (!damaged || target.IsAlive())
                {
                    module.Position = previousPosition;
                    transform.rotation = previousRotation;
                }
            }
        }
    }
}