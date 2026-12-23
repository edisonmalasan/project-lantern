using System.Collections.Generic;
using UnityEngine;

namespace Lantern
{
    public enum BellMove
    {
        Slam,
        Sweep,
        Toll,
        Snare
    }

    /// <summary>
    /// What the Host sends, once, about one attack: everything a PC needs to play it. Positions are measured
    /// from the middle of the arena's floor.
    /// </summary>
    public struct BellOrder
    {
        public int Number;
        public BellMove Move;
        /// <summary>The network id of the player aimed at, or -1.</summary>
        public int TargetId;
        /// <summary>The Host's network tick at which the warning begins.</summary>
        public uint StartTick;
        public float FromX, ToX;
        /// <summary>How fast the attack is played compared with normal.</summary>
        public float Speed;
        /// <summary>Toll only: the direction of each ring's gap, in degrees.</summary>
        public float[] Gaps;
    }

    /// <summary>
    /// One attack as a timetable: where the bell is and what it touches at any moment since the warning began.
    /// It has no state of its own about the network, so every PC that has the same order plays the same thing.
    /// It also remembers what this PC's player has dashed through.
    /// A new attack is a new class here and a new line in For.
    /// </summary>
    public abstract class BellPattern
    {
        protected readonly BellSettings settings;

        protected BellPattern(BellOrder order, BellSettings settings)
        {
            Order = order;
            this.settings = settings;
        }

        public BellOrder Order { get; }

        /// <summary>Seconds of warning, in which nothing hurts.</summary>
        public float Warning { get; protected set; }

        /// <summary>Seconds from the start of the warning until nothing of this attack is left.</summary>
        public float Length { get; protected set; }

        public static BellPattern For(BellOrder order, BellSettings settings) => order.Move switch
        {
            BellMove.Slam => new SlamPattern(order, settings),
            BellMove.Sweep => new SweepPattern(order, settings),
            BellMove.Snare => new SnarePattern(order, settings),
            _ => new TollPattern(order, settings)
        };

        /// <summary>
        /// The parts of this attack that a Ghost's shove from that place would take away: rings or waves that
        /// were within reach of it at any moment from since until now.
        /// </summary>
        public virtual IEnumerable<int> Within(Vector2 place, float reach, float since, float now)
        {
            yield break;
        }

        /// <summary>Takes a ring or wave out of the attack: it is no longer drawn and hurts nobody.</summary>
        public virtual void Remove(int part)
        {
        }

        /// <summary>Where the middle of the bell's lower edge is.</summary>
        public abstract Vector2 Rim(float time);

        /// <summary>How far the bell leans, in degrees.</summary>
        public virtual float Tilt(float time) => 0f;

        /// <summary>
        /// Whether this attack hurts this PC's player, with this body, at this moment. A Sweep or a ring that
        /// meets a dashing player is dashed through: it can no longer hurt them, whichever way they dashed.
        /// </summary>
        public abstract bool Touches(float time, Bounds body, bool dashing);

        // A little smaller than it looks, so a near miss is a miss.
        protected Bounds BellBox(Vector2 rim) =>
            new Bounds(rim + Vector2.up * (settings.bellSize.y / 2f), settings.bellSize - Vector2.one * 0.3f);

        protected bool BellTouches(Vector2 rim, Bounds body) => Overlap(BellBox(rim), body);

        protected static bool Overlap(Bounds area, Bounds body) =>
            Mathf.Abs(area.center.x - body.center.x) < area.extents.x + body.extents.x &&
            Mathf.Abs(area.center.y - body.center.y) < area.extents.y + body.extents.y;

        protected static float Smooth(float share) => Mathf.SmoothStep(0f, 1f, share);
    }

    /// <summary>Rises and shakes over the target, drops, and sends a low wave both ways.</summary>
    public sealed class SlamPattern : BellPattern
    {
        /// <summary>How long after it lands the bell still crushes.</summary>
        internal const float ImpactSeconds = 0.05f;

        private readonly bool[] shovedAway = new bool[2];
        private float stuckUntil;

        public SlamPattern(BellOrder order, BellSettings settings) : base(order, settings)
        {
            Warning = settings.slamWarningSeconds;
            HoldDownUntil(0f);
        }

        /// <summary>The moment the bell reaches the floor.</summary>
        public float Lands => Warning + settings.slamDropSeconds;

        public bool IsStuck(float time) => time >= Lands && time < stuckUntil;

        /// <summary>The moment the bell starts to get up.</summary>
        internal float StuckUntil => stuckUntil;

        /// <summary>
        /// Keeps the bell in the floor until then. It never rises before its usual time, so an earlier time
        /// only undoes a longer hold.
        /// </summary>
        public void HoldDownUntil(float time)
        {
            stuckUntil = Mathf.Max(Lands + settings.slamStuckSeconds, time);
            float waveSeconds = (settings.arenaHalfWidth + Mathf.Abs(Order.ToX)) / settings.waveSpeed;
            Length = Mathf.Max(stuckUntil + settings.slamRiseSeconds, Lands + waveSeconds);
        }

        public override Vector2 Rim(float time)
        {
            float high = settings.hangHeight + settings.slamRaise;
            if (time < Warning)
            {
                float share = time / Warning;
                float shake = 0.12f * share * Mathf.Sin(time * 70f);
                return new Vector2(Mathf.Lerp(Order.FromX, Order.ToX, Smooth(share * 1.4f)) + shake,
                    Mathf.Lerp(settings.hangHeight, high, Smooth(share)));
            }

            if (time < Lands)
            {
                float fallen = (time - Warning) / settings.slamDropSeconds;
                return new Vector2(Order.ToX, Mathf.Lerp(high, settings.slamStuckHeight, fallen * fallen));
            }

            float risen = (time - stuckUntil) / settings.slamRiseSeconds;
            return new Vector2(Order.ToX,
                Mathf.Lerp(settings.slamStuckHeight, settings.hangHeight, Smooth(risen)));
        }

        /// <summary>The floor the waves will run along.</summary>
        public Bounds WavePath => new Bounds(new Vector3(0f, settings.waveSize.y / 2f),
            new Vector3(2f * settings.arenaHalfWidth, settings.waveSize.y));

        /// <summary>The waves on the floor at this moment.</summary>
        public IEnumerable<Bounds> Waves(float time)
        {
            if (time < Lands)
                yield break;

            for (int side = 0; side < 2; side++)
            {
                float x = WaveX(side, time);
                if (!shovedAway[side] && Mathf.Abs(x) < settings.arenaHalfWidth)
                    yield return new Bounds(new Vector3(x, settings.waveSize.y / 2f), settings.waveSize);
            }
        }

        private float WaveX(int side, float time) => Order.ToX
            + (side * 2 - 1) * (settings.bellSize.x / 2f + settings.waveSpeed * (time - Lands));

        public override IEnumerable<int> Within(Vector2 place, float reach, float since, float now)
        {
            if (now < Lands)
                yield break;

            for (int side = 0; side < 2; side++)
            {
                // The stretch of floor the wave has crossed since then.
                float from = WaveX(side, Mathf.Max(since, Lands)), to = WaveX(side, now);
                if (shovedAway[side] || Mathf.Abs(from) >= settings.arenaHalfWidth)
                    continue;

                float nearest = Mathf.Clamp(place.x, Mathf.Min(from, to), Mathf.Max(from, to));
                if (Vector2.Distance(place, new Vector2(nearest, settings.waveSize.y / 2f)) <= reach)
                    yield return side;
            }
        }

        public override void Remove(int part) => shovedAway[part] = true;

        public override bool Touches(float time, Bounds body, bool dashing)
        {
            // Only the fall crushes. A bell stuck in the floor is safe to stand by and hit.
            if (time >= Warning && time < Lands + ImpactSeconds && BellTouches(Rim(time), body))
                return true;

            foreach (Bounds wave in Waves(time))
                if (Overlap(wave, body))
                    return true;
            return false;
        }
    }

    /// <summary>Moves to one side, tilts, and swings low across the whole room.</summary>
    public sealed class SweepPattern : BellPattern
    {
        private const float Lean = 25f;

        private readonly float travelSeconds;
        private bool dashedThrough;

        public SweepPattern(BellOrder order, BellSettings settings) : base(order, settings)
        {
            Warning = settings.sweepWarningSeconds;
            travelSeconds = 2f * Mathf.Abs(order.ToX) / (settings.sweepSpeed * order.Speed);
            Length = Warning + travelSeconds + settings.sweepRiseSeconds;
        }

        /// <summary>Where the swing starts: the side opposite to where it ends.</summary>
        public float StartX => -Order.ToX;

        /// <summary>1 when it swings to the right, -1 to the left.</summary>
        public float Direction => Mathf.Sign(Order.ToX);

        public bool IsSwinging(float time) => time >= Warning && time < Warning + travelSeconds;

        /// <summary>Everywhere the swing will hurt.</summary>
        public Bounds Path
        {
            get
            {
                Bounds path = BellBox(new Vector2(StartX, settings.sweepHeight));
                path.Encapsulate(BellBox(new Vector2(Order.ToX, settings.sweepHeight)));
                return path;
            }
        }

        public override Vector2 Rim(float time)
        {
            if (time < Warning)
            {
                float share = time / Warning;
                return new Vector2(Mathf.Lerp(Order.FromX, StartX, Smooth(share * 1.5f)),
                    Mathf.Lerp(settings.hangHeight, settings.sweepHeight, Smooth(share * 2f - 1f)));
            }

            if (IsSwinging(time))
                return new Vector2(Mathf.Lerp(StartX, Order.ToX, (time - Warning) / travelSeconds),
                    settings.sweepHeight);

            float risen = (time - Warning - travelSeconds) / settings.sweepRiseSeconds;
            return new Vector2(Order.ToX, Mathf.Lerp(settings.sweepHeight, settings.hangHeight, Smooth(risen)));
        }

        public override float Tilt(float time)
        {
            // Leans back towards the side it will come from, like a pendulum pulled back, and is upright again
            // before it swings, so that it is drawn where it hurts.
            const float Release = 0.12f;
            float leaning = Smooth(time / Warning * 2f) * (1f - Smooth((time - Warning + Release) / Release));
            return -Direction * Lean * leaning;
        }

        public override bool Touches(float time, Bounds body, bool dashing)
        {
            if (dashedThrough || !IsSwinging(time) || !BellTouches(Rim(time), body))
                return false;

            dashedThrough = dashing;
            return !dashing;
        }
    }

    /// <summary>
    /// Hangs still while one player is marked and then held fast. The bell itself touches nobody; BellBoss
    /// holds, frees and hurts the player.
    /// </summary>
    public sealed class SnarePattern : BellPattern
    {
        public SnarePattern(BellOrder order, BellSettings settings) : base(order, settings)
        {
            Warning = settings.snareWarningSeconds;
            Length = Warning + settings.snareHoldSeconds;
        }

        public override Vector2 Rim(float time) => new Vector2(Order.ToX, settings.hangHeight);

        public override bool Touches(float time, Bounds body, bool dashing) => false;
    }

    /// <summary>Slides to the middle, glows, and sends out rings, each with a gap.</summary>
    public sealed class TollPattern : BellPattern
    {
        private readonly bool[] dashedThrough, shovedAway;

        public TollPattern(BellOrder order, BellSettings settings) : base(order, settings)
        {
            dashedThrough = new bool[order.Gaps.Length];
            shovedAway = new bool[order.Gaps.Length];
            Warning = settings.tollWarningSeconds;
            Length = Warning + (Count - 1) * settings.ringSpacingSeconds + settings.ringReach / settings.ringSpeed;
        }

        public int Count => Order.Gaps.Length;

        /// <summary>The middle of every ring.</summary>
        public Vector2 Centre => new Vector2(Order.ToX, settings.hangHeight + settings.bellSize.y / 2f);

        public override Vector2 Rim(float time) => new Vector2(
            Mathf.Lerp(Order.FromX, Order.ToX, Smooth(time / Warning)), settings.hangHeight);

        /// <summary>How big a ring is now, or less than zero if it is not out at this moment.</summary>
        public float Radius(int ring, float time)
        {
            float radius = settings.ringSpeed * (time - Warning - ring * settings.ringSpacingSeconds);
            return radius <= settings.ringReach && !shovedAway[ring] ? radius : -1f;
        }

        public override IEnumerable<int> Within(Vector2 place, float reach, float since, float now)
        {
            float distance = Vector2.Distance(place, Centre);
            for (int ring = 0; ring < Count; ring++)
            {
                float radius = Radius(ring, now);
                if (radius >= 0f && distance <= radius + reach
                    && distance >= Mathf.Max(0f, Radius(ring, since)) - reach)
                    yield return ring;
            }
        }

        public override void Remove(int part) => shovedAway[part] = true;

        /// <summary>Whether a direction from the middle, in degrees, is inside a ring's gap.</summary>
        public bool InGap(int ring, float degrees) =>
            Mathf.Abs(Mathf.DeltaAngle(degrees, Order.Gaps[ring])) <= settings.ringGapDegrees / 2f;

        public override bool Touches(float time, Bounds body, bool dashing)
        {
            Vector2 middle = (Vector2)body.center - Centre;
            var reach = new Vector2(Mathf.Abs(middle.x), Mathf.Abs(middle.y));
            float nearest = Vector2.Max(reach - (Vector2)body.extents, Vector2.zero).magnitude;
            float furthest = (reach + (Vector2)body.extents).magnitude;
            float degrees = Mathf.Atan2(middle.y, middle.x) * Mathf.Rad2Deg;
            float half = settings.ringThickness / 2f;

            bool hurts = false;
            for (int ring = 0; ring < Count; ring++)
            {
                float radius = Radius(ring, time);
                if (dashedThrough[ring] || radius < 0f || nearest > radius + half || furthest < radius - half
                    || InGap(ring, degrees))
                    continue;

                if (dashing)
                    dashedThrough[ring] = true;
                else
                    hurts = true;
            }
            return hurts;
        }
    }
}
