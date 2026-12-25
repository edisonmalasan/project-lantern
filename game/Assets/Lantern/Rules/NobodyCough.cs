using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// Three soot balls out of the stove, at 0, 30 and 60 degrees above the floor to the right. They fly as a MothFan, which
    /// Blocks and shutters stop and furniture does not; no swarm of moths stops them. So nothing hurts as a strip: the fan
    /// says whom a ball meets (CoughFlight). Warned is the three ways, for the picture.
    /// </summary>
    public sealed class NobodyCough : BossStrike
    {
        private const float Warn = 0.7f, Far = 5, Speed = 9, Across = 0.4f, Degrees = 60, Aim = 30;
        private static readonly FanShape Shape = new FanShape(3, Degrees, Speed, Far, Across);

        private readonly float x, y;

        public NobodyCough(NobodyHouse house)
        {
            x = house.Whole.X + 5.5f;
            y = house.Inside.Y + 0.5f;
            Warning = Warn;
            // Over when the last ball is gone, whether or not a Block stopped one before.
            Length = Warn + Far / Speed;
            var ways = new DangerStrip[Shape.Shots];
            for (int i = 0; i < ways.Length; i++)
                ways[i] = Way(i * Degrees / (ways.Length - 1));
            Warned = ways;
        }

        public override IReadOnlyList<DangerStrip> Warned { get; }

        public override IEnumerable<DangerStrip> Hurting(float time) => Nothing;

        protected override IEnumerable<DangerStrip> Breaking(float time) => Nothing;

        /// <summary>The balls as they are when the warning is over.</summary>
        public MothFan Fan()
        {
            double aim = Aim * Math.PI / 180;
            return new MothFan(x, y, x + (float)Math.Cos(aim), y + (float)Math.Sin(aim), Shape);
        }

        // All that a ball covers on its way at so many degrees.
        private DangerStrip Way(float degrees)
        {
            double angle = degrees * Math.PI / 180;
            float across = (float)Math.Cos(angle), rises = (float)Math.Tan(angle), radius = Across / 2;
            float left = x - radius, right = x + Far * across + radius, off = radius / across;
            float At(float at) => y + (at - x) * rises;
            return new DangerStrip(left, right, At(left) - off, At(right) - off, At(left) + off, At(right) + off);
        }
    }

    /// <summary>One Cough for one PC's own player: whether a ball meets them. All three together hit them once.</summary>
    public sealed class CoughFlight
    {
        private readonly NobodyCough cough;
        private readonly World world;

        public CoughFlight(NobodyCough cough, World world)
        {
            this.cough = cough;
            this.world = world;
            Balls = cough.Fan();
        }

        /// <summary>For the picture too: where each ball is, and whether it still flies.</summary>
        public MothFan Balls { get; }

        /// <summary>
        /// In every step. since and time: the step, counted from the start of the warning. A Ghost, who does not stand, is
        /// not hit. True in the one step in which a ball hits them: then tell the Host with WorldGuest.BeHit.
        /// </summary>
        public bool Step(Body own, float since, float time, bool stands)
        {
            float flies = time - Math.Max(since, cough.Warning);
            if (flies <= 0)
                return false;
            Balls.Passes(world, flies);
            return stands && Balls.Hurts(0, own);
        }
    }
}
