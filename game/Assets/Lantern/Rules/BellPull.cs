using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>A lit lamp that a pull reaches: the Spot it is known by, and where its light is.</summary>
    public readonly struct PullLamp
    {
        public readonly Spot Spot;
        public readonly float X, Y;

        internal PullLamp(Spot spot, Spot light)
        {
            Spot = spot;
            X = light.X + 0.5f;
            Y = light.Y + 0.5f;
        }
    }

    /// <summary>
    /// One pull of the Bell Pull (docs/sandbox/weapons-by-step.md, "Bell Pull, exactly"): where its cord hangs, and which
    /// lamps strike with it. Every PC makes it from the Blow, at the blow.
    /// </summary>
    public sealed class BellPull
    {
        /// <summary>So near to the cord a plain pull hurts, and so near to the cord or a lamp a Big Spark.</summary>
        public const float CordRound = 1.5f, StrikeRound = 2.5f;
        /// <summary>The lamps are looked for in this box round its player's middle.</summary>
        public const float BoxWide = 25, BoxHigh = 14;
        public const int MostLamps = 8;
        /// <summary>
        /// Two players who pull so soon after each other, in seconds, make the lamps they share flash once more, so long after
        /// the second.
        /// </summary>
        public const double Apart = 0.5, FlashAfter = 0.3;
        public const int FlashDamage = 33;

        // The cord hangs so far from a Block, or it would see nothing.
        private const float OffTheBlock = 0.05f;
        // Times are sums of broken numbers: this near is the same moment.
        private const double Same = 1e-6;

        private readonly World world;

        public Blow Blow { get; }
        /// <summary>Where the cord hangs.</summary>
        public (float X, float Y) Cord { get; }
        /// <summary>Those that strike, the nearest to its player first. None at a plain pull.</summary>
        public IReadOnlyList<PullLamp> Lamps { get; }

        /// <summary>
        /// targets: whatever it can hit, for the cord hangs at the first. How much of its 6 Blocks it may go is the Size of the
        /// Blow: with the mouse only as far as the pointer.
        /// </summary>
        public BellPull(World world, WorldObjects objects, Blow blow, IEnumerable<Body> targets)
        {
            this.world = world ?? throw new ArgumentNullException(nameof(world));
            if (objects == null)
                throw new ArgumentNullException(nameof(objects));
            Blow = blow;
            Lamps = blow.IsBig ? Near(objects, blow.X, blow.Y) : Array.Empty<PullLamp>();
            (float wayX, float wayY) = ShotPath.Way(blow.DirX, blow.DirY);
            float far = ReachOf(blow);
            if (CellCast.First(world, blow.X, blow.Y, blow.X + wayX * far, blow.Y + wayY * far, OffTheBlock, platformsStop: false) is CellHit met)
                far *= met.Along;
            foreach (Body target in targets ?? throw new ArgumentNullException(nameof(targets)))
                far = Math.Min(far, Enters(target, blow.X, blow.Y, wayX, wayY));
            Cord = (blow.X + wayX * far, blow.Y + wayY * far);
        }

        /// <summary>
        /// By what this pull hits the target, for WeaponHit.Piece: 0 is the cord, else a lamp. The nearest to it of those that
        /// have it in clear view. Null if none has. It hits a target once, however many reach it.
        /// </summary>
        public int? By(Body target)
        {
            float best = Away(world, Cord.X, Cord.Y, RoundOf(Blow), target);
            int? by = best < float.PositiveInfinity ? 0 : (int?)null;
            foreach (PullLamp lamp in Lamps)
            {
                float away = Away(world, lamp.X, lamp.Y, StrikeRound, target);
                if (away >= best)
                    continue;
                best = away;
                by = PieceOf(world, lamp.Spot);
            }
            return by;
        }

        /// <summary>
        /// The lamps that flash once more because of these two pulls, FlashAfter the later one. Empty if they are of one
        /// player, too far apart in time, or share none. For the picture: what the flash hurts the Host says.
        /// </summary>
        public IReadOnlyList<PullLamp> SharedWith(BellPull other) =>
            Blow.Player == other.Blow.Player || !(Math.Abs(Blow.Time - other.Blow.Time) <= Apart + Same)
                ? Array.Empty<PullLamp>()
                : (IReadOnlyList<PullLamp>)Lamps.Where(lamp => other.Lamps.Any(one => one.Spot.Equals(lamp.Spot))).ToArray();

        // ---- For the Host as well

        internal static float RoundOf(Blow blow) => blow.IsBig ? StrikeRound : CordRound;

        internal static float ReachOf(Blow blow) => Weapon.BellPull.Of(blow).Reach * Math.Max(0f, Math.Min(1f, blow.Size));

        /// <summary>
        /// Whatever counts as a lit lamp for Mobs, whoever put it there, and planted Street Lamps. A lamp is known by its lowest
        /// Spot.
        /// </summary>
        internal static IEnumerable<PullLamp> Lit(WorldObjects objects) =>
            objects.LitLamps.Select(it => new PullLamp(it.Spot, new Spot(it.Spot.X, it.Spot.Y + it.Height - 1)))
                .Concat(objects.Lamps.All.Select(lamp => new PullLamp(lamp.Foot, lamp.Top)));

        internal static bool IsInBox(PullLamp lamp, float x, float y, float spare = 0) =>
            Math.Abs(lamp.X - x) <= BoxWide / 2 + spare && Math.Abs(lamp.Y - y) <= BoxHigh / 2 + spare;

        /// <summary>How a hit names its lamp. A number for each Spot of the World, after that of the cord.</summary>
        internal static int PieceOf(World world, Spot lamp) => 1 + lamp.Y * world.Width + lamp.X;

        internal static Spot SpotOf(World world, int piece) => new Spot((piece - 1) % world.Width, (piece - 1) / world.Width);

        /// <summary>Of these lamps the nearest to the target that strikes it; null if none does.</summary>
        internal static PullLamp? Striking(World world, IEnumerable<PullLamp> lamps, Body target)
        {
            PullLamp? striking = null;
            float best = float.PositiveInfinity;
            foreach (PullLamp lamp in lamps)
            {
                float away = Away(world, lamp.X, lamp.Y, StrikeRound, target);
                if (away >= best)
                    continue;
                best = away;
                striking = lamp;
            }
            return striking;
        }

        // The same on every PC, also of lamps that are as near as each other.
        private static PullLamp[] Near(WorldObjects objects, float x, float y) => Lit(objects).Where(lamp => IsInBox(lamp, x, y))
            .OrderBy(lamp => (lamp.X - x) * (lamp.X - x) + (lamp.Y - y) * (lamp.Y - y)).ThenBy(lamp => lamp.Spot.Y).ThenBy(lamp => lamp.Spot.X)
            .Take(MostLamps).ToArray();

        // From there to the target, or without end if it is out of reach or something solid hides all of it.
        private static float Away(World world, float x, float y, float round, Body target)
        {
            float away = WeaponHost.Gap(target, x, y);
            if (!(away <= round))
                return float.PositiveInfinity;
            float nearX = Math.Max(target.X - target.Width / 2, Math.Min(target.X + target.Width / 2, x));
            float nearY = Math.Max(target.Y - target.Height / 2, Math.Min(target.Y + target.Height / 2, y));
            return MobSight.IsClear(world, x, y, target.X, target.Y) || MobSight.IsClear(world, x, y, nearX, nearY)
                ? away
                : float.PositiveInfinity;
        }

        // How far along its way the line comes into this box: 0 if it begins there, without end if it misses.
        private static float Enters(Body box, float x, float y, float wayX, float wayY)
        {
            float from = 0, to = float.PositiveInfinity;
            foreach ((float at, float way, float middle, float size) in new[] { (x, wayX, box.X, box.Width), (y, wayY, box.Y, box.Height) })
            {
                float low = middle - size / 2 - at, high = middle + size / 2 - at;
                if (way == 0)
                {
                    if (low > 0 || high < 0)
                        return float.PositiveInfinity;
                    continue;
                }
                from = Math.Max(from, Math.Min(low / way, high / way));
                to = Math.Min(to, Math.Max(low / way, high / way));
            }
            return from <= to ? from : float.PositiveInfinity;
        }
    }
}
