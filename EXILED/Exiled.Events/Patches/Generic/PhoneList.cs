// -----------------------------------------------------------------------
// <copyright file="PhoneList.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Generic
{
    using Exiled.API.Features;

    using HarmonyLib;

    using PlayerRoles.Voice.LandlinePhones;

    /// <summary>
    /// Patches <see cref="LandlinePhone.Start"/>.
    /// </summary>
    [HarmonyPatch]
    internal class PhoneList
    {
        [HarmonyPatch(typeof(LandlinePhone), nameof(LandlinePhone.Start))]
        [HarmonyPostfix]
        private static void Adding([HarmonyArgument("__instance")] LandlinePhone phone) => new Phone(phone);

        [HarmonyPatch(typeof(LandlinePhone), nameof(LandlinePhone.OnDestroy))]
        [HarmonyPostfix]
        private static void Removing([HarmonyArgument("__instance")] LandlinePhone phone) => Phone.LandlinePhoneToPhone.Remove(phone);
    }
}