// -----------------------------------------------------------------------
// <copyright file="PhoneType.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

#pragma warning disable SA1124 // Do not use regions
#pragma warning disable CS1591 // XML Comment Missing
#pragma warning disable SA1602 // Enumeration items should be documented

namespace Exiled.API.Enums
{
    using Features;

    /// <summary>
    /// Unique identifier for the different types of phones.
    /// </summary>
    /// <seealso cref="Phone.Type"/>
    /// <seealso cref="Phone.Get(PhoneType)"/>
    /// <seealso cref="Phone.TryGet(PhoneType, out Phone)"/>
    public enum PhoneType
    {
        /// <summary>
        /// Represents an unknown phone.
        /// </summary>
        Unknown,
        #region Lcz
        LczOffices,
        LczScp914Cont,
        LczArmory,
        LczPtRoom,
        LczGlassroom,
        TcControl,
        #endregion
        #region Hcz
        HczScp049Cc,
        HczScp939Lab,
        HczScp079Cc,
        HczScp096Cc,
        HczEzCheckpointA,
        HczEzCheckpointB,
        HczSegmentumLab,
        HczArmory,
        HczTestroom,
        HczJunkRoom,
        HczScp106Cc,
        #endregion
        #region Ez
        EzThreeWay,
        EzLargeOffice,
        EzIntercom,
        EzSmallOffice,
        EzTwoStoryOffice,
        #endregion
    }
}