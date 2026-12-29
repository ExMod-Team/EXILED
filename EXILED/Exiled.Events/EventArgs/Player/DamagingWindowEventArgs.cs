// -----------------------------------------------------------------------
// <copyright file="DamagingWindowEventArgs.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.EventArgs.Player
{
    using Exiled.API.Features;
    using Exiled.API.Features.DamageHandlers;

    using Interfaces;

    using MapGeneration.Spawnables;

    using AttackerDamageHandler = PlayerStatsSystem.AttackerDamageHandler;
    using DamageHandlerBase = PlayerStatsSystem.DamageHandlerBase;

    /// <summary>
    /// Contains all information before damage is dealt to a <see cref="BreakableGlass" />.
    /// </summary>
    // TODO: the hell is the damage handler system (I HAVE to specify a player as a target???)
    public class DamagingWindowEventArgs : IPlayerEvent, IDeniableEvent
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DamagingWindowEventArgs" /> class.
        /// </summary>
        /// <param name="window">
        /// <inheritdoc cref="Window" />
        /// </param>
        /// <param name="damage">The damage being dealt.</param>
        /// <param name="handler">
        /// <inheritdoc cref="Handler" />
        /// </param>
        public DamagingWindowEventArgs(BreakableGlass window, float damage, DamageHandlerBase handler)
        {
            Window = Window.Get(window);
            Handler = new DamageHandler(handler is AttackerDamageHandler attackerDamageHandler ? Player.Get(attackerDamageHandler.Attacker.Hub) : Server.Host, handler)
            {
                Damage = damage,
            };
            Player = Handler.Attacker;
        }

        /// <summary>
        /// Gets the <see cref="Window" /> object that is damaged.
        /// </summary>
        /// <remarks>Can be null if the window was spawned by a plugin.</remarks>
        public Window? Window { get; }

        /// <summary>
        /// Gets or sets the damage handler for this event.
        /// </summary>
        public DamageHandler Handler { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the window can be broken.
        /// </summary>
        public bool IsAllowed { get; set; } = true;

        /// <summary>
        /// Gets the <see cref="API.Features.Player" /> causing the damage.
        /// </summary>
        public Player? Player { get; }
    }
}