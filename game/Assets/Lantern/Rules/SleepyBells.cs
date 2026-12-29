using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>What one bell is doing, as it is shown. The numbers are sent: never change one.</summary>
    public enum BellMood : byte
    {
        /// <summary>It sleeps under the ceiling, or floats where there is none.</summary>
        Hangs = 0,
        /// <summary>It comes along to where it should hang.</summary>
        Glides = 1,
        /// <summary>It has seen somebody, and lets go in a moment.</summary>
        Wakes = 2,
        Falls = 3,
        /// <summary>It has hit something, and hops back up.</summary>
        Returns = 4
    }

    /// <summary>One of the three, for a picture.</summary>
    public readonly struct SleepyBell
    {
        /// <summary>Its middle.</summary>
        public readonly float X, Y;
        public readonly BellMood Mood;
        /// <summary>By the Host's clock, since when.</summary>
        public readonly double Since;
        /// <summary>There is no ceiling for it: it is unhappy, and does less.</summary>
        public readonly bool Floats;

        public SleepyBell(float x, float y, BellMood mood, double since, bool floats)
        {
            X = x;
            Y = y;
            Mood = mood;
            Since = since;
            Floats = floats;
        }

        /// <summary>Whether it can be rung: it is up there and comes along with nobody.</summary>
        public bool IsUp => Mood == BellMood.Hangs || Mood == BellMood.Wakes;

        /// <summary>Whether nothing but its place is different.</summary>
        public bool DiffersOnlyInPlace(SleepyBell other) => Mood == other.Mood && Since == other.Since && Floats == other.Floats;
    }

    /// <summary>What one bell hit, and where that bell was.</summary>
    public readonly struct BellHit
    {
        public readonly int Enemy, Damage;
        public readonly float X, Y;
        /// <summary>The column it fell from: where it came from, for a Mob with a weak back.</summary>
        public readonly float FromX;

        public BellHit(int enemy, int damage, float x, float y, float fromX)
        {
            FromX = fromX;
            Enemy = enemy;
            Damage = damage;
            X = x;
            Y = y;
        }
    }

    /// <summary>
    /// The Sleepy Bells of one player: three that sleep under the ceiling and drop on what walks below
    /// (docs/sandbox/weapons-by-step.md, "Sleepy Bells, exactly"). The Host alone steps them.
    /// </summary>
    public sealed class SleepyBells
    {
        public const int Many = 3;
        /// <summary>From one bell's place to the next, across.</summary>
        public const float Apart = 2f;
        /// <summary>How far over your head a ceiling may be, and how far down a bell sees.</summary>
        public const float Ceiling = 12f, Sees = 12f;
        /// <summary>Without a ceiling it floats so high over your head.</summary>
        public const float FloatsAbove = 3f;
        public const int Damage = 8, FloatingDamage = 5;
        /// <summary>Further than this from its place it glides there, so fast.</summary>
        public const float Follows = 1.5f, GlideSpeed = 12f;
        /// <summary>Further than this it does not glide but hangs there at once: its player woke elsewhere or used a door.</summary>
        public const float LeftBehind = 30f;
        /// <summary>How far to the side it sees and bends; and how far once somebody has rung it.</summary>
        public const float Bends = 1.5f, BendsRung = 4f;
        public const float FallSpeed = 20f;
        public const double Wakes = 0.40, HangsAgain = 1.4, WakesEvery = 2, RingsEvery = 3;
        /// <summary>Whoever swings by with their body this near rings it.</summary>
        public const float RingNear = 0.6f;
        /// <summary>Half as wide and as high as it is. The game's own guess.</summary>
        public const float Radius = 0.3f;

        // The longest step they take at once, and how thick a bell is for Blocks.
        private const double Longest = 0.02, Same = 1e-6;
        private const float Thin = 0.1f;

        private sealed class Bell
        {
            public float Aside, X, Y;
            public BellMood Mood;
            public double Since, WokeAt = double.NegativeInfinity;
            public bool Floats;
            // Of a fall: from where, for whom, and how far to the side it may go.
            public float FromX, FromY, Bend;
            public int? Target;
        }

        private readonly Bell[] bells = { new Bell(), new Bell { Aside = -Apart }, new Bell { Aside = Apart } };
        private SleepyBell[] shown = Array.Empty<SleepyBell>();
        private bool placed;
        private int? marked;
        private double rungAt = double.NegativeInfinity;

        internal SleepyBells(int owner) => Owner = owner;

        public int Owner { get; }

        /// <summary>The one over its player, the left and the right one; none before the first step.</summary>
        public IReadOnlyList<SleepyBell> Bells => shown;

        /// <summary>Its player hit this enemy with a baton: whichever bell sees it takes it first.</summary>
        public void Mark(int enemy) => marked = enemy;

        internal void Unmark() => marked = null;

        /// <summary>
        /// Somebody who swings on a thread touched one: all that hang drop at once. False if none that hangs is so near, or
        /// they were rung too short a time ago.
        /// </summary>
        public bool Ring(Body swinger, double now)
        {
            if (!placed || now < rungAt + RingsEvery - Same
                || !Array.Exists(bells, bell => IsUp(bell) && WeaponHost.Gap(swinger, bell.X, bell.Y) <= RingNear))
                return false;
            rungAt = now;
            foreach (Bell bell in bells)
                if (IsUp(bell))
                {
                    bell.WokeAt = now;
                    bell.Target = null;
                    Drop(bell, BendsRung, now);
                }
            Show();
            return true;
        }

        /// <summary>
        /// Goes on by dt seconds, to the time now. enemies: all that can be hit, where the Host has them. stands: their
        /// player is no Ghost. What they hit.
        /// </summary>
        public IReadOnlyList<BellHit> Step(World world, Body owner, bool stands,
            IReadOnlyList<(int Enemy, Body Body)> enemies, double now, double dt)
        {
            var hits = new List<BellHit>();
            int steps = Math.Max(1, (int)Math.Ceiling(dt / Longest - Same));
            double step = dt / steps;
            foreach (Bell bell in bells)
            {
                // They wait for a Ghost where they are.
                (float X, float Y, bool Floats)? place = stands ? PlaceOf(world, owner, bell.Aside) : ((float, float, bool)?)null;
                if (!placed && place is { } first)
                    HangAt(bell, first, now - dt);
                for (int i = 1; i <= steps; i++)
                    Go(world, bell, place, enemies, now - dt + i * step, step, hits);
            }
            placed |= stands;
            if (placed)
                Show();
            return hits;
        }

        private void Go(World world, Bell bell, (float X, float Y, bool Floats)? place, IReadOnlyList<(int Enemy, Body Body)> enemies,
            double now, double dt, List<BellHit> hits)
        {
            if (bell.Mood == BellMood.Falls)
            {
                Fall(world, bell, enemies, now, dt, hits);
                return;
            }
            if (bell.Mood == BellMood.Returns)
            {
                if (now >= bell.Since + HangsAgain - Same)
                    Hang(bell, bell.FromX, bell.FromY, now);
                return;
            }
            if (!(place is { } there))
            {
                // Nobody it could wake for.
                if (bell.Mood == BellMood.Wakes)
                    Hang(bell, bell.X, bell.Y, now);
                return;
            }
            if (bell.Mood == BellMood.Wakes)
            {
                if (now >= bell.Since + Wakes - Same)
                    Drop(bell, Bends, now);
                return;
            }

            float across = there.X - bell.X, up = there.Y - bell.Y, far = (float)Math.Sqrt(across * across + up * up);
            if (far > LeftBehind)
            {
                HangAt(bell, there, now);
                return;
            }
            if (bell.Mood == BellMood.Hangs && (far > Follows || far > Thin && IsInABlock(world, bell) || HasAnotherCeiling(world, bell, there)))
            {
                bell.Mood = BellMood.Glides;
                bell.Since = now;
            }
            if (bell.Mood == BellMood.Glides)
            {
                float go = (float)(GlideSpeed * dt);
                if (go >= far)
                    HangAt(bell, there, now);
                else
                {
                    bell.X += across / far * go;
                    bell.Y += up / far * go;
                }
                return;
            }
            if (now >= bell.WokeAt + WakesEvery - Same && Choose(world, bell, Bends, enemies) is int target)
            {
                bell.Mood = BellMood.Wakes;
                bell.Since = bell.WokeAt = now;
                bell.Target = target;
            }
        }

        private void Fall(World world, Bell bell, IReadOnlyList<(int Enemy, Body Body)> enemies, double now, double dt, List<BellHit> hits)
        {
            // Whoever rang it said nobody in particular.
            bell.Target ??= Choose(world, bell, bell.Bend, enemies);
            float down = (float)(FallSpeed * dt), toX = bell.X;
            foreach ((int enemy, Body body) in enemies)
                if (enemy == bell.Target && body.Y < bell.Y)
                {
                    float wanted = Math.Max(bell.FromX - bell.Bend, Math.Min(bell.FromX + bell.Bend, body.X));
                    toX += (wanted - bell.X) * Math.Min(1f, down / (bell.Y - body.Y));
                }
            float toY = bell.Y - down;
            CellHit? block = CellCast.First(world, bell.X, bell.Y, toX, toY, Thin, platformsStop: false);
            bell.X = block?.X ?? toX;
            bell.Y = block?.Y ?? toY;

            (int Enemy, float Top)? met = null;
            foreach ((int enemy, Body body) in enemies)
                if (body.Overlaps(bell.X - Radius, bell.Y - Radius, bell.X + Radius, bell.Y + Radius)
                    && !(met?.Top >= body.Y + body.Height / 2f))
                    met = (enemy, body.Y + body.Height / 2f);
            if (met is { } one)
                hits.Add(new BellHit(one.Enemy, bell.Floats ? FloatingDamage : Damage, bell.X, bell.Y, bell.FromX));
            if (met != null || block != null || bell.FromY - bell.Y > Sees)
            {
                bell.Mood = BellMood.Returns;
                bell.Since = now;
            }
        }

        private static bool IsUp(Bell bell) => bell.Mood == BellMood.Hangs || bell.Mood == BellMood.Wakes;

        private static void Hang(Bell bell, float x, float y, double now)
        {
            bell.X = x;
            bell.Y = y;
            bell.Mood = BellMood.Hangs;
            bell.Since = now;
        }

        // It says at once whether it has a ceiling there.
        private static void HangAt(Bell bell, (float X, float Y, bool Floats) place, double now)
        {
            Hang(bell, place.X, place.Y, now);
            bell.Floats = place.Floats;
        }

        private static void Drop(Bell bell, float bend, double now)
        {
            bell.FromX = bell.X;
            bell.FromY = bell.Y;
            bell.Bend = bend;
            bell.Mood = BellMood.Falls;
            bell.Since = now;
        }

        // Under the first ceiling over their head; without one it floats.
        private static (float X, float Y, bool Floats) PlaceOf(World world, Body owner, float aside)
        {
            float x = owner.X + aside, head = owner.Y + owner.Height / 2f;
            // From a little lower, or a ceiling that the head touches would be rock around it.
            CellHit? ceiling = CellCast.First(world, x, head - 2 * CellCast.Hair, x, head + Ceiling + CellCast.Hair, 0f, platformsStop: false);
            return ceiling is CellHit met && met.Along > 0 && world.Contains(met.Spot)
                ? (x, met.Y - Radius, false)
                : (x, head + FloatsAbove, true);
        }

        // Its own was dug away, or it floats and now there is one over it. What is over its player alone changes nothing: it
        // stays where it is for a small step.
        private static bool HasAnotherCeiling(World world, Bell bell, (float X, float Y, bool Floats) place) => bell.Floats
            ? !place.Floats && Math.Abs(place.X - bell.X) <= Thin
            : CellCast.First(world, bell.X, bell.Y, bell.X, bell.Y + Radius + Thin, 0f, platformsStop: false) == null;

        private static bool IsInABlock(World world, Bell bell) => CellCast.First(world, bell.X, bell.Y, bell.X, bell.Y, 0f, false) != null;

        // Below it, down to the first Block, and in clear view: the one its player hit, else the nearest.
        private int? Choose(World world, Bell bell, float bend, IReadOnlyList<(int Enemy, Body Body)> enemies)
        {
            float floor = CellCast.First(world, bell.X, bell.Y, bell.X, bell.Y - Sees, 0f, platformsStop: false)?.Y ?? bell.Y - Sees;
            int? nearest = null;
            double best = double.MaxValue;
            foreach ((int enemy, Body body) in enemies)
            {
                double across = body.X - bell.X, down = bell.Y - body.Y, away = enemy == marked ? -1 : across * across + down * down;
                if (Math.Abs(across) > bend || down <= 0 || body.Y < floor || away >= best
                    || CellCast.First(world, bell.X, bell.Y, body.X, body.Y, 0f, platformsStop: false) != null)
                    continue;
                best = away;
                nearest = enemy;
            }
            return nearest;
        }

        private void Show() => shown = Array.ConvertAll(bells, bell => new SleepyBell(bell.X, bell.Y, bell.Mood, bell.Since, bell.Floats));
    }
}
