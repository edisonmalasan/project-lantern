using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// A Slam or a Sweep of Old Hush on the ground there is. Every PC makes it once, from its own World, when the warning
    /// begins; after that it does not change, so what was warned is what hurts. Times count from the start of the warning.
    /// </summary>
    public abstract class HushAttack
    {
        // Between two looks he moves less than his own size.
        private const float Look = 1f / 120;

        protected static readonly DangerStrip[] Nothing = { };

        /// <summary>Everything that will hurt.</summary>
        public abstract IReadOnlyList<DangerStrip> Warned { get; }

        /// <summary>When nothing hurts yet, and when all of it is over.</summary>
        public float Warning { get; protected set; }
        public float Length { get; protected set; }

        /// <summary>What hurts at this moment: always a piece of Warned.</summary>
        public abstract IEnumerable<DangerStrip> Hurting(float time);

        /// <summary>Where the middle of the bell's lower edge is.</summary>
        public abstract (float X, float Y) Rim(float time);

        /// <summary>What hurts and breaks Blocks: his body, not his waves.</summary>
        protected abstract IEnumerable<DangerStrip> Crushing(float time);

        /// <summary>
        /// The Host's: the placed Blocks he breaks from one moment to another, each once. He breaks them on his way to
        /// where he strikes too. What belongs to the World stays.
        /// </summary>
        public IReadOnlyCollection<Spot> Shattered(World world, float since, float now)
        {
            var broken = new HashSet<Spot>();
            for (float time = Math.Max(since, 0); ; time += Look)
            {
                time = Math.Min(time, now);
                foreach (DangerStrip strip in Crushing(time).Append(BodyAt(time)))
                    for (int x = (int)Math.Floor(strip.Left); x < strip.Right; x++)
                        for (int y = (int)Math.Floor(Math.Min(strip.BottomLeft, strip.BottomRight)); y < Math.Max(strip.TopLeft, strip.TopRight); y++)
                            if (world[new Spot(x, y)].IsPlaced && strip.Meets(new Spot(x, y)))
                                broken.Add(new Spot(x, y));
                if (time >= now)
                    return broken;
            }
        }

        private DangerStrip BodyAt(float time)
        {
            (float x, float y) = Rim(time);
            float half = Hush.Width / 2f - Hush.Margin, bottom = y + Hush.Margin, top = y + Hush.Height - Hush.Margin;
            return new DangerStrip(x - half, x + half, bottom, bottom, top, top);
        }

        protected static float Between(float from, float to, float share) => from + (to - from) * share;

        /// <summary>From 0 to 1, slow at both ends.</summary>
        protected static float Smooth(float share)
        {
            share = Math.Max(0, Math.Min(1, share));
            return share * share * (3 - 2 * share);
        }
    }

    /// <summary>He rises over a place, falls, and sends a low wave along the ground both ways.</summary>
    public sealed class HushSlam : HushAttack
    {
        private const float Half = Hush.Width / 2f - Hush.Margin;

        private readonly HushHall hall;
        private readonly float fromX, toX, high, stuck;
        private readonly List<DangerStrip> column;
        private readonly List<DangerStrip>[] ways = new List<DangerStrip>[2];

        /// <summary>From where he hangs, and over whom: he strikes there, or as near as the walls let him.</summary>
        public HushSlam(World world, HushHall hall, float fromX, float targetX)
        {
            this.hall = hall;
            this.fromX = fromX;
            toX = hall.AtMost(targetX);
            high = hall.Floor + Hush.HangHeight + Hush.SlamRaise;
            column = GroundLine.Fill(world, toX - Half, toX + Half, high + Hush.Height - Hush.Margin);
            LandsOn = column.Select(strip => Math.Max(strip.BottomLeft, strip.BottomRight)).DefaultIfEmpty(hall.Floor).Max();
            stuck = LandsOn + Hush.SlamStuckHeight;

            // His waves start when he lands: what he has broken by then does not stop them.
            IReadOnlyCollection<Spot> broken = Shattered(world, 0, Lands);
            for (int side = 0; side < 2; side++)
            {
                float start = WaveMiddle(side, Lands) - Way(side) * Hush.WaveWidth / 2f;
                float level = column.Where(strip => start >= strip.Left && start <= strip.Right)
                    .Select(strip => strip.BottomAt(start)).DefaultIfEmpty(LandsOn).First();
                // Close to a wall there is no room for a wave on that side.
                ways[side] = IsInside(WaveMiddle(side, Lands))
                    ? GroundLine.Run(world, start, side == 0 ? hall.LeftWall : hall.RightWall, level, hall.Inside.Top, Hush.WaveHeight, broken.Contains)
                    : new List<DangerStrip>();
            }
            Warned = column.Concat(ways[0]).Concat(ways[1]).ToList();
            Warning = Hush.SlamWarning;
            float furthest = Math.Max(toX - hall.LeftWall, hall.RightWall - toX);
            Length = Math.Max(Lands + Hush.SlamStuck + Hush.SlamRise, Lands + furthest / Hush.WaveSpeed);
        }

        public override IReadOnlyList<DangerStrip> Warned { get; }

        /// <summary>The highest ground under him that he cannot break.</summary>
        public float LandsOn { get; }

        /// <summary>The moment he reaches the ground.</summary>
        public float Lands => Hush.SlamWarning + Hush.SlamDrop;

        /// <summary>Where he will fall, down to the bottom of every hole under him.</summary>
        public IReadOnlyList<DangerStrip> Column => column;

        /// <summary>Where a wave will run: 0 is the left one, 1 the right one.</summary>
        public IReadOnlyList<DangerStrip> WayOf(int side) => ways[side];

        /// <summary>One wave now. Empty before he lands, and when it has reached the wall.</summary>
        public IEnumerable<DangerStrip> Wave(int side, float time)
        {
            float middle = WaveMiddle(side, time);
            return time < Lands || !IsInside(middle)
                ? Nothing
                : DangerStrip.Cut(ways[side], middle - Hush.WaveWidth / 2f, middle + Hush.WaveWidth / 2f);
        }

        /// <summary>Whether a wave ran past this place, so near, from one moment to another: for a Ghost's shove.</summary>
        public bool PassedBy(int side, float x, float y, float reach, float since, float now)
        {
            if (now < Lands)
                return false;
            float from = WaveMiddle(side, Math.Max(since, Lands)), to = WaveMiddle(side, now), wide = Hush.WaveWidth / 2f;
            return DangerStrip.Cut(ways[side], Math.Min(from, to) - wide, Math.Max(from, to) + wide)
                .Any(strip => strip.DistanceTo(x, y) <= reach);
        }

        public override IEnumerable<DangerStrip> Hurting(float time) => Crushing(time).Concat(Wave(0, time)).Concat(Wave(1, time));

        public override (float X, float Y) Rim(float time)
        {
            float hang = hall.Floor + Hush.HangHeight;
            if (time < Hush.SlamWarning)
            {
                float share = time / Hush.SlamWarning;
                return (Between(fromX, toX, Smooth(share * 1.4f)), Between(hang, high, Smooth(share)));
            }
            if (time < Lands)
            {
                float fallen = (time - Hush.SlamWarning) / Hush.SlamDrop;
                return (toX, Between(high, stuck, fallen * fallen));
            }
            return (toX, Between(stuck, hang, Smooth((time - Lands - Hush.SlamStuck) / Hush.SlamRise)));
        }

        protected override IEnumerable<DangerStrip> Crushing(float time)
        {
            // Only the fall crushes. One may stand beside him while he is stuck, and hit him.
            if (time < Hush.SlamWarning || time >= Lands + Hush.SlamImpact)
                return Nothing;
            float rim = Rim(time).Y;
            // Once down he crushes what is in a hole under him too.
            return DangerStrip.Between(column, time < Lands ? rim + Hush.Margin : float.NegativeInfinity, rim + Hush.Height - Hush.Margin);
        }

        private bool IsInside(float x) => x > hall.LeftWall && x < hall.RightWall;

        private static int Way(int side) => side * 2 - 1;

        private float WaveMiddle(int side, float time) =>
            toX + Way(side) * (Hush.Width / 2f + Hush.WaveSpeed * (time - Lands));
    }

    /// <summary>He goes to one side and swings low through the whole hall, over holes and through walls.</summary>
    public sealed class HushSweep : HushAttack
    {
        private readonly HushHall hall;
        private readonly float fromX, startX, endX, seconds;
        private readonly List<DangerStrip> path;

        public HushSweep(World world, HushHall hall, float fromX, bool toTheRight, bool withoutClapper)
        {
            this.hall = hall;
            this.fromX = fromX;
            float left = hall.AtMost(float.NegativeInfinity), right = hall.AtMost(float.PositiveInfinity);
            (startX, endX) = toTheRight ? (left, right) : (right, left);
            seconds = (right - left) / (Hush.SweepSpeed * (withoutClapper ? Hush.SweepFasterWithoutClapper : 1));
            path = GroundLine.Fill(world, hall.LeftWall + Hush.Margin, hall.RightWall - Hush.Margin,
                hall.Floor + Hush.SweepHeight + Hush.Height - Hush.Margin);
            Warning = Hush.SweepWarning;
            Length = Warning + seconds + Hush.SweepRise;
        }

        public override IReadOnlyList<DangerStrip> Warned => path;

        public override IEnumerable<DangerStrip> Hurting(float time)
        {
            if (time < Warning || time >= Warning + seconds)
                return Nothing;
            float middle = Rim(time).X, half = Hush.Width / 2f - Hush.Margin;
            return DangerStrip.Cut(path, middle - half, middle + half);
        }

        public override (float X, float Y) Rim(float time)
        {
            float hang = hall.Floor + Hush.HangHeight, low = hall.Floor + Hush.SweepHeight;
            if (time < Warning)
            {
                float share = time / Warning;
                return (Between(fromX, startX, Smooth(share * 1.5f)), Between(hang, low, Smooth(share * 2 - 1)));
            }
            if (time < Warning + seconds)
                return (Between(startX, endX, (time - Warning) / seconds), low);
            return (endX, Between(low, hang, Smooth((time - Warning - seconds) / Hush.SweepRise)));
        }

        protected override IEnumerable<DangerStrip> Crushing(float time) => Hurting(time);
    }
}
