using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// The set slides from where it stands to the other end of the room: a BossStrike that whoever stands in its way meets.
    /// What it does to a player besides, and that its top carries them, is GustRide's.
    /// </summary>
    public sealed class NobodyGust : BossStrike
    {
        private const float Warn = 0.8f, Speed = 10;

        private readonly NobodyHouse house;
        private readonly float start, way, far;

        /// <summary>setLeft: the column of the set's left edge now. It goes to the end of the room that is said.</summary>
        public NobodyGust(NobodyHouse house, float setLeft, bool toTheRight)
        {
            this.house = house;
            ToTheRight = toTheRight;
            float end = toTheRight ? NobodyHouse.SetFurthest : 0;
            start = house.Whole.X + setLeft;
            way = Math.Sign(end - setLeft);
            far = Math.Abs(end - setLeft);
            Warning = Warn;
            Length = Warn + far / Speed;
            float left = house.Whole.X + Math.Min(setLeft, end), right = house.Whole.X + Math.Max(setLeft, end) + NobodyHouse.SetWide;
            Warned = Across(left, right);
        }

        public bool ToTheRight { get; }

        public override IReadOnlyList<DangerStrip> Warned { get; }

        /// <summary>Where the set's left edge is in the World so long after the warning began.</summary>
        public float LeftAt(float time) => start + way * Math.Min(Math.Max(time - Warning, 0) * Speed, far);

        /// <summary>
        /// When the front met this World's x between two steps, in seconds since the warning began.
        /// At a stop include the instant of contact. Only on leaving an end can it tip what is already under it.
        /// </summary>
        public float? Contact(float middle, float from, float through)
        {
            float distance = ToTheRight ? middle - start - NobodyHouse.SetWide : start - middle;
            if (distance <= 0)
                return far == NobodyHouse.SetFurthest && from <= Warning && through > Warning ? Warning : (float?)null;
            float at = Warning + distance / Speed;
            return distance <= far && from < at && at <= through ? at : (float?)null;
        }

        public override IEnumerable<DangerStrip> Hurting(float time) =>
            time >= Warning && time <= Length ? Across(LeftAt(time), LeftAt(time) + NobodyHouse.SetWide) : Nothing;

        // It passes in front of what players have put there.
        protected override IEnumerable<DangerStrip> Breaking(float time) => Nothing;

        // Inside the room, from the floor to the top of the set.
        private DangerStrip[] Across(float left, float right)
        {
            left = Math.Max(left + Boss.Margin, house.Inside.X);
            right = Math.Min(right - Boss.Margin, house.Inside.Right + 1);
            if (left >= right)
                return Nothing;
            float floor = house.Inside.Y, top = floor + NobodyHouse.SetHigh - Boss.Margin;
            return new[] { new DangerStrip(left, right, floor, floor, top, top) };
        }
    }

    /// <summary>
    /// One Gust for one PC's own player: whether it hits them, and where it takes them. The top of the set carries them
    /// unharmed. Hit from the side, they go along with its front until it stops or they jump; it hits them once.
    /// </summary>
    public sealed class GustRide
    {
        private readonly NobodyHouse house;
        private readonly NobodyGust gust;
        private readonly World world;
        private readonly WorldObjects objects;
        private readonly Func<Spot, bool> isUnknown;
        private bool isHit, isCarried;

        /// <summary>world and objects: what this PC knows of the ground and what stands on it. isUnknown is ArrivedChunks.IsUnknown on a Guest's PC, and null on
        /// the Host's.</summary>
        public GustRide(NobodyHouse house, NobodyGust gust, World world, WorldObjects objects, Func<Spot, bool> isUnknown = null)
        {
            this.house = house;
            this.gust = gust;
            this.world = world;
            this.objects = objects;
            this.isUnknown = isUnknown;
        }

        /// <summary>
        /// In every step, after the player's own movement. since and time: the step, counted from the start of the warning.
        /// jumps: they jump in this step. A Ghost, who does not stand, is left alone. Gives where they are now, and true in
        /// the one step in which it hits them: then tell the Host with WorldGuest.BeHit.
        /// </summary>
        public (Body At, bool IsHit) Step(Body own, float since, float time, bool jumps, bool stands)
        {
            if (jumps || !stands)
                isCarried = false;
            if (!stands || since >= gust.Length)
                return (own, false);
            float from = gust.LeftAt(since), to = Math.Min(time, gust.Length), left = gust.LeftAt(to);
            bool hits = false;
            if (!jumps && house.SetCarries(from - house.Whole.X, own))
            {
                if (left != from)
                    own = At(own, BeforeABlock(own, InTheRoom(own, own.X + left - from)));
            }
            else if (!isHit)
                foreach (DangerStrip strip in gust.Hurting(to))
                    if (strip.Meets(own))
                        hits = isHit = isCarried = true;
            if (isCarried)
            {
                float ahead = InTheRoom(own, gust.ToTheRight
                    ? Math.Max(own.X, left + NobodyHouse.SetWide + own.Width / 2f)
                    : Math.Min(own.X, left - own.Width / 2f));
                float reached = BeforeABlock(own, ahead);
                // A Block stops them short of the front: they are let go, and the set slides on.
                isCarried = reached == ahead;
                own = At(own, reached);
            }
            return (own, hits);
        }

        private float InTheRoom(Body body, float x) =>
            Math.Max(house.Inside.X + body.Width / 2f, Math.Min(house.Inside.Right + 1 - body.Width / 2f, x));

        private static Body At(Body body, float x) => new Body(x, body.Y, body.Width, body.Height);

        // How far towards x this body gets before a solid Block or a shut door is in its way. The Gust breaks nothing, so what was built
        // in the room stands.
        private float BeforeABlock(Body body, float x)
        {
            int way = Math.Sign(x - body.X);
            float half = way * body.Width / 2f, edge = body.X + half;
            int bottom = (int)Math.Floor(body.Y - body.Height / 2f), top = (int)Math.Floor(body.Y + body.Height / 2f);
            // Column by column from the body's own edge: the first face that it would cross.
            for (int face = way > 0 ? (int)Math.Ceiling(edge - Body.Touch) : (int)Math.Floor(edge + Body.Touch);
                way != 0 && way * (x + half - face) > Body.Touch; face += way)
                for (int row = bottom; row <= top; row++)
                {
                    var spot = new Spot(way > 0 ? face : face - 1, row);
                    if (IsInTheWay(body, spot))
                        return face - half;
                }
            return x;
        }

        private bool IsInTheWay(Body body, Spot spot)
        {
            BlockShape shape = BlockShape.Full;
            if (isUnknown?.Invoke(spot) != true && !objects.IsShutDoor(spot))
            {
                if (!world[spot].IsSolid)
                    return false;
                shape = world[spot].Shape;
            }
            // Only its height is in question here.
            return new Body(spot.X + 0.5f, body.Y, body.Width, body.Height).IsIn(spot, shape);
        }
    }
}
