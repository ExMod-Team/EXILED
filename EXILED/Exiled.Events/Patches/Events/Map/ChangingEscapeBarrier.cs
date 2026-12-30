// -----------------------------------------------------------------------
// <copyright file="ChangingEscapeBarrier.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Events.Map
{
#pragma warning disable SA1313

    using Exiled.API.Enums;
    using Exiled.API.Features;
    using Exiled.Events.Attributes;
    using Exiled.Events.EventArgs.Map;

    using HarmonyLib;

    using BaseEscapeBarrier = global::EscapeBarrier;

    /// <summary>
    /// Patches the <see cref="BaseEscapeBarrier.Network_barrierOpenBitmask"/> setter to raise <see cref="Handlers.Map.ChangingEscapeBarrier"/> and <see cref="Handlers.Map.ChangedEscapeBarrier"/>.
    /// </summary>
    [EventPatch(typeof(Handlers.Map), nameof(Handlers.Map.ChangingEscapeBarrier))]
    [EventPatch(typeof(Handlers.Map), nameof(Handlers.Map.ChangedEscapeBarrier))]
    [HarmonyPatch(typeof(BaseEscapeBarrier), nameof(BaseEscapeBarrier.Network_barrierOpenBitmask), MethodType.Setter)]
    internal static class ChangingEscapeBarrier
    {
        private static bool Prefix(BaseEscapeBarrier __instance, ref byte value, out (EscapeBarrier Barrier, byte Changed) __state)
        {
            EscapeBarrier barrier = EscapeBarrier.Get(__instance);
            int requested = __instance._barrierOpenBitmask ^ value;
            byte changed = 0;

            for (int i = 0; i < barrier.Barriers.Count; i++)
            {
                EscapeBarrierArm arm = barrier.Barriers[i];
                if ((requested & arm.Mask) == 0 || arm.IsChanging)
                    continue;

                bool automatic = arm.Reason != EscapeBarrierChangeReason.Custom;
                bool open = (value & arm.Mask) != 0;
                if (open == arm.IsOpen || (automatic && arm.IsLocked))
                    continue;

                arm.IsChanging = true;

                ChangingEscapeBarrierEventArgs ev = new(arm, open, arm.Reason);
                Handlers.Map.OnChangingEscapeBarrier(ev);

                if (!ev.IsAllowed || ev.IsOpening != open || (automatic && arm.IsLocked))
                {
                    if (automatic)
                        arm.DeniedReason = arm.Reason;

                    arm.IsChanging = false;
                    continue;
                }

                changed |= (byte)arm.Mask;
            }

            __state = (barrier, changed);
            value = (byte)(__instance._barrierOpenBitmask ^ changed);
            return changed != 0;
        }

        private static void Postfix(bool __runOriginal, (EscapeBarrier Barrier, byte Changed) __state)
        {
            (EscapeBarrier barrier, byte changed) = __state;
            if (changed == 0)
                return;

            for (int i = 0; i < barrier.Barriers.Count; i++)
            {
                EscapeBarrierArm arm = barrier.Barriers[i];
                if ((changed & arm.Mask) == 0)
                    continue;

                if (__runOriginal)
                    Handlers.Map.OnChangedEscapeBarrier(new ChangedEscapeBarrierEventArgs(arm, arm.IsOpen, arm.Reason));

                arm.IsChanging = false;
            }
        }
    }
}