// -----------------------------------------------------------------------
// <copyright file="ChangingChaosCarSettings.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

#pragma warning disable SA1313 // Parameter names should begin with lower-case letter

namespace Exiled.Events.Patches.Events.Player
{
    using Exiled.API.Features;
    using Exiled.Events.Attributes;
    using Exiled.Events.EventArgs.Player;

    using HarmonyLib;

    using Mirror;

    using PlayerRoles.ChaosCar;

    /// <summary>
    /// Patches <see cref="ChaosCarSettings.ServerProcessCmd"/> to add <see cref="Handlers.Player.ChangingChaosCarSettings"/>.
    /// </summary>
    [EventPatch(typeof(Handlers.Player), nameof(Handlers.Player.ChangingChaosCarSettings))]
    [HarmonyPatch(typeof(ChaosCarSettings), nameof(ChaosCarSettings.ServerProcessCmd))]
    internal static class ChangingChaosCarSettings
    {
        private static bool Prefix(ChaosCarSettings __instance, NetworkReader reader)
        {
            int position = reader.Position;
            bool freeFlight = reader.ReadBool();
            float scale = ChaosCarSettings.ServerReadSetting(reader, ChaosCarSettings.ServerScaleRange);
            float motorTorque = ChaosCarSettings.ServerReadSetting(reader, ChaosCarSettings.ServerMotorTorqueRange);
            float brakeTorque = ChaosCarSettings.ServerReadSetting(reader, ChaosCarSettings.ServerBrakeTorqueRange);

            ChangingChaosCarSettingsEventArgs ev = new(Player.Get(__instance.Owner), freeFlight, scale, motorTorque, brakeTorque);
            Handlers.Player.OnChangingChaosCarSettings(ev);

            if (!ev.IsAllowed)
                return false;

            if (ev.FreeFlight == freeFlight && ev.Scale == scale && ev.MotorTorque == motorTorque && ev.BrakeTorque == brakeTorque)
            {
                reader.Position = position;
                return true;
            }

            ev.ChaosCar.SetSettings(ev.FreeFlight, ev.Scale, ev.MotorTorque, ev.BrakeTorque);
            return false;
        }
    }
}