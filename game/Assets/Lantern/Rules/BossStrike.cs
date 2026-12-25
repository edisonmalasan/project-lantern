using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// One attack of a boss on the ground there is. Every PC makes it once, from its own World, when the warning begins;
    /// after that it does not change, so what was warned is what hurts. Times count from the start of the warning.
    /// </summary>
    public abstract class BossStrike
    {
        // Between two looks it moves less than its own size.
        private const float Look = 1f / 120;

        protected static readonly DangerStrip[] Nothing = { };

        /// <summary>Everything that will hurt.</summary>
        public abstract IReadOnlyList<DangerStrip> Warned { get; }

        /// <summary>When nothing hurts yet, and when all of it is over.</summary>
        public float Warning { get; protected set; }
        public float Length { get; protected set; }

        /// <summary>What hurts at this moment: always a piece of Warned.</summary>
        public abstract IEnumerable<DangerStrip> Hurting(float time);

        /// <summary>What breaks placed Blocks at this moment.</summary>
        protected abstract IEnumerable<DangerStrip> Breaking(float time);

        /// <summary>
        /// The Host's: the placed Blocks it breaks from one moment to another, each once. What belongs to the World stays.
        /// </summary>
        public IReadOnlyCollection<Spot> Shattered(World world, float since, float now)
        {
            var broken = new HashSet<Spot>();
            for (float time = Math.Max(since, 0); ; time += Look)
            {
                time = Math.Min(time, now);
                foreach (DangerStrip strip in Breaking(time))
                    for (int x = (int)Math.Floor(strip.Left); x < strip.Right; x++)
                        for (int y = (int)Math.Floor(Math.Min(strip.BottomLeft, strip.BottomRight)); y < Math.Max(strip.TopLeft, strip.TopRight); y++)
                            if (world[new Spot(x, y)].IsPlaced && strip.Meets(new Spot(x, y)))
                                broken.Add(new Spot(x, y));
                if (time >= now)
                    return broken;
            }
        }

        protected static float Between(float from, float to, float share) => from + (to - from) * share;

        /// <summary>From 0 to 1, slow at both ends.</summary>
        protected static float Smooth(float share)
        {
            share = Math.Max(0, Math.Min(1, share));
            return share * share * (3 - 2 * share);
        }
    }
}
