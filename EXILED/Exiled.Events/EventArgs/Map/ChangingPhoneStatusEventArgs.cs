// -----------------------------------------------------------------------
// <copyright file="ChangingPhoneStatusEventArgs.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.EventArgs.Map
{
    using Exiled.API.Features;

    using Interfaces;

    using PlayerRoles.Voice.LandlinePhones;

    /// <summary>
    /// Contains all information before a phone changes its status.
    /// </summary>
    public class ChangingPhoneStatusEventArgs : IDeniableEvent
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ChangingPhoneStatusEventArgs" /> class.
        /// </summary>
        /// <param name="phone">
        /// <inheritdoc cref="Phone" />
        /// </param>
        /// <param name="newStatus">
        /// <inheritdoc cref="NewStatus" />
        /// </param>
        /// <param name="isAllowed">
        /// <inheritdoc cref="IsAllowed" />
        /// </param>
        public ChangingPhoneStatusEventArgs(Phone phone, LandlinePhone.PhoneState newStatus, bool isAllowed = true)
        {
            Phone = phone;
            OldStatus = phone.State;
            NewStatus = newStatus;
            IsAllowed = isAllowed;
        }

        /// <summary>
        /// Gets the phone whose status is changing.
        /// </summary>
        public Phone Phone { get; }

        /// <summary>
        /// Gets the current status of the phone.
        /// </summary>
        public LandlinePhone.PhoneState OldStatus { get; }

        /// <summary>
        /// Gets or sets the status the phone is changing to.
        /// </summary>
        public LandlinePhone.PhoneState NewStatus { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the phone status can be changed.
        /// </summary>
        public bool IsAllowed { get; set; }
    }
}