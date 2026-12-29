using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// One shot or flame on its way. Every PC flies its own from the same Blow, so nothing is sent while it flies. It
    /// stops where this PC sees a Block.
    /// </summary>
    public sealed partial class Shot
    {
        /// <summary>How wide it is for Blocks, so that it fits through a tunnel.</summary>
        public const float Radius = 0.1f;

        // The longest piece of its curve that is flown as a straight line.
        internal const double Piece = 0.02;

        /// <summary>A shot of the weapon whose blow this is, as strong as the blow.</summary>
        public Shot(Blow blow) : this(blow, PowerOf(blow))
        {
        }

        public Shot(Blow blow, Power power)
        {
            Blow = blow;
            Power = power;
            Path = new ShotPath(blow, power);
            X = blow.X;
            Y = blow.Y;
            StartFollowing();
        }

        public Blow Blow { get; }
        public Power Power { get; }
        public ShotPath Path { get; }
        /// <summary>How long it has flown, in seconds.</summary>
        public double Age { get; private set; }
        public float X { get; private set; }
        public float Y { get; private set; }
        /// <summary>The cell that stopped it, if one did.</summary>
        public CellHit? Stuck { get; private set; }
        public bool Gone => Stuck.HasValue || (Follows.IsNobody ? Age >= Power.Life : HasFollowed);
        /// <summary>A big flame goes on through what it hits, each target once.</summary>
        public bool GoesThrough => Blow.IsBig;

        /// <summary>Whether it is on this target now. A big flame is as large as a player. Of one that follows somebody ask Struck.</summary>
        public bool Strikes(Body target) => !Follows.IsNobody ? false : Blow.IsBig
            ? target.Overlaps(X - BigSpark.FlameWide / 2, Y - BigSpark.FlameHigh / 2, X + BigSpark.FlameWide / 2, Y + BigSpark.FlameHigh / 2)
            : target.Touches(X, Y, Power.Round);

        /// <summary>
        /// Takes it on until it has flown this long; never back. For one that follows somebody: seen is all that can be hit, where
        /// this PC has it now, and ways that of all its shots. With objects a shut door stops it.
        /// </summary>
        public void FlyTo(World world, double age, IReadOnlyList<(HitTarget Target, Body Body)> seen = null, ShotWays ways = null,
            WorldObjects objects = null)
        {
            if (!Follows.IsNobody)
            {
                if (!Gone)
                    Follow(world, age, seen, ways ?? new ShotWays(), objects);
                return;
            }
            double end = Math.Min(age, Power.Life);
            while (!Gone && Age < end)
            {
                double next = Math.Min(Age + Piece, end);
                (float x, float y) = Path.At(next);
                float radius = Blow.Weapon == ItemKind.CamelSpit ? Power.Round : Radius;
                Stuck = CellCast.First(world, X, Y, x, y, radius, false, objects: objects);
                if (Stuck is CellHit hit)
                {
                    Age += (next - Age) * hit.Along;
                    X = hit.X;
                    Y = hit.Y;
                }
                else
                {
                    Age = next;
                    X = x;
                    Y = y;
                }
            }
        }

        private static Power PowerOf(Blow blow)
        {
            Weapon weapon = Weapon.Find(blow.Weapon);
            // The moths of a Big Spark are the Host's to fly.
            if (weapon == null || !weapon.Shoots || blow.IsBig && weapon.Style == HandStyle.Hang)
                throw new ArgumentException($"{blow.Weapon} shoots nothing.");
            return weapon.Of(blow);
        }
    }

    /// <summary>The shots that are flying on this PC.</summary>
    public sealed class ShotsInTheAir
    {
        /// <summary>For each player. A stuck shot is no longer in the air.</summary>
        public const int Most = 8;

        private readonly List<Shot> flying = new List<Shot>();

        /// <summary>In the order in which they were fired.</summary>
        public IReadOnlyList<Shot> Flying => flying;

        /// <summary>For the Aim of a blow, and for the flight of all of them.</summary>
        public ShotWays Ways { get; } = new ShotWays();

        /// <summary>
        /// If its player has 8 in the air already, the oldest of them vanishes. One of the same use takes the place of the first:
        /// WorldGuest.ShotFliesStraight.
        /// </summary>
        public void Add(Shot shot)
        {
            Remove(shot.Blow.Player, shot.Blow.Use);
            int count = 0, oldest = -1;
            for (int i = flying.Count - 1; i >= 0; i--)
                if (flying[i].Blow.Player == shot.Blow.Player)
                {
                    count++;
                    oldest = i;
                }
            if (count >= Most)
                flying.RemoveAt(oldest);
            flying.Add(shot);
        }

        /// <summary>
        /// Flies every shot up to now, and gives back those that have ended: stuck or spent, or with Struck for the Host. seen is
        /// all that can be hit, where this PC has it: without it whatever follows somebody is over. objects:
        /// WorldGuest.Objects, for a shut door stops every shot.
        /// </summary>
        public IReadOnlyList<Shot> Advance(World world, double now, IReadOnlyList<(HitTarget Target, Body Body)> seen = null,
            WorldObjects objects = null)
        {
            // No list until one has ended, which in most steps none has.
            List<Shot> ended = null;
            foreach (Shot shot in flying)
            {
                shot.FlyTo(world, now - shot.Blow.Time, seen, Ways, objects);
                if (shot.Gone)
                    (ended ?? (ended = new List<Shot>())).Add(shot);
            }
            if (ended == null)
                return Array.Empty<Shot>();
            flying.RemoveAll(shot => shot.Gone);
            return ended;
        }

        /// <summary>A shot that hit its target is gone. False if it is not flying here.</summary>
        public bool Remove(int player, int use) =>
            flying.RemoveAll(shot => shot.Blow.Player == player && shot.Blow.Use == use) > 0;
    }
}
