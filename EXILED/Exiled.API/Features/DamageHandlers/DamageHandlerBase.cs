// -----------------------------------------------------------------------
// <copyright file="DamageHandlerBase.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.API.Features.DamageHandlers
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Linq;

    using Enums;

    using Extensions;

    using PlayerStatsSystem;

    using BaseHandler = PlayerStatsSystem.DamageHandlerBase;

    /// <summary>
    /// A wrapper to easily manipulate the behavior of <see cref="BaseHandler"/>.
    /// </summary>
    public abstract class DamageHandlerBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DamageHandlerBase"/> class.
        /// </summary>
        protected DamageHandlerBase()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DamageHandlerBase"/> class.
        /// </summary>
        /// <param name="baseHandler">The base <see cref="BaseHandler"/>.</param>
        protected DamageHandlerBase(BaseHandler? baseHandler)
        {
            Base = baseHandler;
        }

        /// <summary>
        /// All available <see cref="DamageHandler"/> actions.
        /// </summary>
        public enum Action : byte
        {
            /// <summary>
            /// None.
            /// </summary>
            None,

            /// <summary>
            /// The result is determined by a damage action.
            /// </summary>
            Damage,

            /// <summary>
            /// The result is determined by a death action.
            /// </summary>
            Death,
        }

        /// <summary>
        /// Gets or sets the base <see cref="BaseHandler"/>.
        /// </summary>
        public BaseHandler? Base { get; protected set; }

        /// <summary>
        /// Gets or sets the <see cref="CassieAnnouncement"/> belonging to this <see cref="DamageHandler"/> instance.
        /// </summary>
        public virtual CassieAnnouncement? CassieDeathAnnouncement
        {
            get
            {
                if (field is not null)
                    return field;

                if (Base?.CassieDeathAnnouncement is null)
                    return null;

                return Base.CassieDeathAnnouncement;
            }
            protected set;
        }

        /// <summary>
        /// Gets the text to show in the server logs.
        /// </summary>
        public virtual string ServerLogsText => Base?.ServerLogsText ?? "Unknown";

        /// <summary>
        /// Gets or sets the <see cref="DamageType"/> for the damage handler.
        /// </summary>
        public virtual DamageType Type
        {
            get
            {
                if (field != DamageType.Unknown)
                    return field;

                field = DamageTypeExtensions.GetDamageType(Base);
                return field;
            }

            protected set
            {
                if (!Enum.IsDefined(typeof(DamageType), value))
                    throw new InvalidEnumArgumentException(nameof(value), (int)value, typeof(DamageType));

                field = value;
            }
        }

        /// <summary>
        /// Gets the <see cref="PlayerStatsSystem.DeathTranslation"/>.
        /// </summary>
        public virtual DeathTranslation DeathTranslation => DamageTypeExtensions.TranslationConversion.FirstOrDefault(translation => translation.Value == Type).Key;

        /// <summary>
        /// Implicitly converts the given <see cref="DamageHandlerBase"/> instance to a <see cref="BaseHandler"/> object.
        /// </summary>
        /// <param name="damageHandlerBase">The <see cref="DamageHandlerBase"/> instance.</param>
        public static implicit operator BaseHandler?(DamageHandlerBase damageHandlerBase) => damageHandlerBase.Base;

        /// <summary>
        /// Applies the damage to the specified <see cref="Player"/>.
        /// </summary>
        /// <param name="player">The <see cref="Player"/> to damage.</param>
        /// <returns>The <see cref="Action"/> of the call to this method.</returns>
        public abstract Action ApplyDamage(Player player);

        /// <summary>
        /// Computes and processes the damage.
        /// </summary>
        /// <param name="player">The <see cref="Player"/> to damage.</param>
        public virtual void ProcessDamage(Player player)
        {
        }

        /// <summary>
        /// A wrapper to easily manipulate the behavior of <see cref="BaseHandler.CassieAnnouncement"/>.
        /// </summary>
        public class CassieAnnouncement
        {
            /// <summary>
            /// Initializes a new instance of the <see cref="CassieAnnouncement"/> class.
            /// </summary>
            /// <param name="announcement">The announcement to be set.</param>
            public CassieAnnouncement(string announcement)
            {
                Announcement = announcement;
                SubtitleParts = [];
            }

            /// <summary>
            /// Initializes a new instance of the <see cref="CassieAnnouncement"/> class.
            /// </summary>
            /// <param name="announcement">The announcement to be set.</param>
            /// <param name="subtitleParts">The subtitles to be set.</param>
            public CassieAnnouncement(string announcement, IEnumerable<Subtitles.SubtitlePart> subtitleParts)
                : this(announcement)
            {
                SubtitleParts = subtitleParts;
            }

            /// <summary>
            /// Gets the default announcement.
            /// </summary>
            public static CassieAnnouncement Default => BaseHandler.CassieAnnouncement.Default;

            /// <summary>
            /// Gets or sets the announcement.
            /// </summary>
            public string Announcement { get; set; }

            /// <summary>
            /// Gets or sets a <see cref="IEnumerable{T}"/> of <see cref="Subtitles.SubtitlePart"/> which determines the result of the subtitle belonging to this <see cref="CassieAnnouncement"/> instance.
            /// </summary>
            public IEnumerable<Subtitles.SubtitlePart> SubtitleParts { get; set; }

            /// <summary>
            /// Implicitly converts the given <see cref="CassieAnnouncement"/> instance to a <see cref="BaseHandler.CassieAnnouncement"/> object.
            /// </summary>
            /// <param name="cassieAnnouncement">The <see cref="CassieAnnouncement"/> instance.</param>
            public static implicit operator BaseHandler.CassieAnnouncement(CassieAnnouncement cassieAnnouncement) =>
                new()
                {
                    Announcement = cassieAnnouncement.Announcement,
                    SubtitleParts = cassieAnnouncement.SubtitleParts.ToArray(),
                };

            /// <summary>
            /// Implicitly converts the given <see cref="BaseHandler.CassieAnnouncement"/> instance to a <see cref="CassieAnnouncement"/> object.
            /// </summary>
            /// <param name="cassieAnnouncement">The <see cref="CassieAnnouncement"/> instance.</param>
            public static implicit operator CassieAnnouncement(BaseHandler.CassieAnnouncement cassieAnnouncement) =>
                new(cassieAnnouncement.Announcement, cassieAnnouncement.SubtitleParts);
        }
    }
}