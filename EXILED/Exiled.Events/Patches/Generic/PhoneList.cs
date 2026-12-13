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
    [HarmonyPatch(typeof(LandlinePhone), nameof(LandlinePhone.Start))]
    internal class PhoneList
    {
        private static void Postfix([HarmonyArgument("__instance")] LandlinePhone phone) => _ = new Phone(phone);
    }
}