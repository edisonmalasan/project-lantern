using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// Everything a blow is told: who, from where, which way, how strong, how large, which use, and whose numbers. It
    /// is also what the Use message says. A blow never asks what is in the player's hand, and keeps nothing there.
    /// </summary>
    public readonly struct Blow
    {
        public readonly int Player, Use;
        /// <summary>The weapon in the hand, and the one whose blow this is: the same, unless it is a part of the first.</summary>
        public readonly ItemKind Held, Weapon;
        public readonly float X, Y, DirX, DirY, Size;
        /// <summary>Network time, in seconds.</summary>
        public readonly double Time;
        public readonly int Strength;
        /// <summary>Which way the player faced. It matters only where the direction is straight up or down.</summary>
        public readonly bool FacesLeft;
        /// <summary>Its player threw their Light: this is the weapon's Big Spark.</summary>
        public readonly bool IsBig;

        /// <summary>
        /// What the player hung from, or had just let go of, and how fast they moved, in Blocks a second. Nothing and 0 for an
        /// ordinary use. The player's PC asks WorldGuest.OnThread for it.
        /// </summary>
        public readonly ThreadEnd Thread;
        public readonly float MovesX, MovesY;

        private readonly IReadOnlyList<HitTarget> aims;

        /// <summary>
        /// For each piece whom it follows, chosen once by the attacker's PC; the target that is nobody (HitTarget.IsNobody)
        /// where it flies straight on. Empty for a weapon that follows nobody.
        /// </summary>
        public IReadOnlyList<HitTarget> Aims => aims ?? Array.Empty<HitTarget>();

        public Blow(int player, int use, ItemKind held, ItemKind weapon, float x, float y, float dirX, float dirY, double time,
            int strength = 1, float size = 1f, bool facesLeft = false, bool isBig = false, IReadOnlyList<HitTarget> aims = null,
            ThreadEnd thread = default, float movesX = 0f, float movesY = 0f)
        {
            Thread = thread;
            MovesX = movesX;
            MovesY = movesY;
            IsBig = isBig;
            this.aims = aims;
            FacesLeft = facesLeft;
            Player = player;
            Use = use;
            Held = held;
            Weapon = weapon;
            X = x;
            Y = y;
            DirX = dirX;
            DirY = dirY;
            Time = time;
            Strength = strength;
            Size = size;
        }

        internal Blow By(int player) =>
            new Blow(player, Use, Held, Weapon, X, Y, DirX, DirY, Time, Strength, Size, FacesLeft, IsBig, aims, Thread, MovesX, MovesY);

        /// <summary>The same made on this thread, with this speed.</summary>
        internal Blow On(ThreadEnd thread, float movesX, float movesY) =>
            new Blow(Player, Use, Held, Weapon, X, Y, DirX, DirY, Time, Strength, Size, FacesLeft, IsBig, aims, thread, movesX, movesY);

        /// <summary>The same, whose shot follows this one. Nobody: it flies straight.</summary>
        internal Blow Following(HitTarget target) => new Blow(Player, Use, Held, Weapon, X, Y, DirX, DirY, Time, Strength, Size, FacesLeft, IsBig,
            target.IsNobody ? null : new[] { target }, Thread, MovesX, MovesY);

        /// <summary>The same with these aims.</summary>
        internal Blow Aiming(IReadOnlyList<HitTarget> at) =>
            new Blow(Player, Use, Held, Weapon, X, Y, DirX, DirY, Time, Strength, Size, FacesLeft, IsBig, at, Thread, MovesX, MovesY);

        internal Blow Towards(float dirX, float dirY) =>
            new Blow(Player, Use, Held, Weapon, X, Y, dirX, dirY, Time, Strength, Size, FacesLeft, IsBig, aims, Thread, MovesX, MovesY);
    }
}
