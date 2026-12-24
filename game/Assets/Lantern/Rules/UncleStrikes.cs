using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// The hill leaps and falls on his belly. Only where he lands it hurts, down into the holes there, and only on his way
    /// down: he passes over whoever stands between.
    /// </summary>
    public sealed class UncleFlop : BossStrike
    {
        private readonly float fromX, floor, wide, high, takes;
        private readonly Arc arc;
        private readonly List<DangerStrip> landing;

        /// <summary>wide and high are his box, and fromX is its middle.</summary>
        public UncleFlop(World world, UncleGreen green, int wide, int high, float fromX, bool right)
            : this(world, green, wide, high, fromX, right, Uncle.FlopWarning, Uncle.FlopFar, Uncle.FlopHigh, Uncle.FlopTakes, Uncle.FlopOpen) { }

        /// <summary>One of the three little uncles.</summary>
        public static UncleFlop Little(World world, UncleGreen green, float fromX, bool right) => new UncleFlop(world, green, Uncle.LittleSize,
            Uncle.LittleSize, fromX, right, Uncle.LittleWarning, Uncle.LittleFar, Uncle.LittleHigh, Uncle.LittleTakes, Uncle.LittleOpen);

        private UncleFlop(World world, UncleGreen green, int wide, int high, float fromX, bool right, float warning, float far, float rises,
            float takes, float open)
        {
            this.takes = takes;
            arc = new Arc(rises, Arc.PullFor(rises, takes), 0);
            this.wide = wide;
            this.high = high;
            this.fromX = fromX;
            floor = green.Floor;
            LandsAt = green.AtMost(fromX + (right ? far : -far), wide);
            landing = GroundLine.Fill(world, LandsAt - Half, LandsAt + Half, floor + high - Boss.Margin);
            Warning = warning;
            Length = Lands + open;
        }

        public override IReadOnlyList<DangerStrip> Warned => landing;

        /// <summary>When he is down, and where his middle is then.</summary>
        public float Lands => Warning + takes;
        public float LandsAt { get; }

        /// <summary>His box at that moment.</summary>
        public Body BodyAt(float time)
        {
            float since = Math.Max(0, Math.Min(takes, time - Warning));
            float feet = floor + Math.Max(0, (float)arc.HeightAt(since));
            return new Body(Between(fromX, LandsAt, since / takes), feet + high / 2, wide, high);
        }

        public override IEnumerable<DangerStrip> Hurting(float time)
        {
            if (time < Warning + arc.Rises || time >= Lands + Uncle.Impact)
                return Nothing;
            Body body = BodyAt(time);
            IEnumerable<DangerStrip> under = DangerStrip.Cut(landing, body.X - Half, body.X + Half);
            return time < Lands ? DangerStrip.Between(under, body.Y - high / 2 + Boss.Margin, float.PositiveInfinity) : under;
        }

        protected override IEnumerable<DangerStrip> Breaking(float time)
        {
            Body body = BodyAt(time);
            float bottom = body.Y - high / 2 + Boss.Margin, top = body.Y + high / 2 - Boss.Margin;
            return Hurting(time).Append(new DangerStrip(body.X - Half, body.X + Half, bottom, bottom, top, top));
        }

        private float Half => wide / 2 - Boss.Margin;
    }

    /// <summary>
    /// The tower topples, or the pancake rears up and claps down: something long falls flat on the ground beside him. He
    /// stays rooted in his hole, and afterwards he stands there again.
    /// </summary>
    public sealed class UncleFall : BossStrike
    {
        private readonly float floor, takes, tall, high;
        private readonly Body stands, lies;
        private readonly List<DangerStrip> landing;

        // long: from his edge on. isStretched: he lies there with all of him.
        private UncleFall(World world, UncleGreen green, Body stands, bool right, float far, float high, bool isStretched,
            float warning, float takes, float open)
        {
            floor = green.Floor;
            this.takes = takes;
            this.high = high;
            this.stands = stands;
            tall = far;

            float left = stands.X - stands.Width / 2, end = stands.X + stands.Width / 2;
            float atLeft = Math.Min(far, left - green.LeftWall), atRight = Math.Min(far, green.RightWall - end);
            HasTurned = right ? atRight < Uncle.LeastRoom && atLeft > atRight : atLeft < Uncle.LeastRoom && atRight > atLeft;
            right ^= HasTurned;
            (float from, float to) = right ? (end, end + atRight) : (left - atLeft, left);
            landing = GroundLine.Fill(world, from + Boss.Margin, to - Boss.Margin, floor + high - Boss.Margin);
            if (isStretched)
                (from, to) = (Math.Min(from, left), Math.Max(to, end));
            lies = new Body((from + to) / 2, floor + high / 2, to - from, high);
            Warning = warning;
            Length = warning + takes + open;
        }

        /// <summary>x is his middle.</summary>
        public static UncleFall Topple(World world, UncleGreen green, float x, bool right, bool hasNotch) => new UncleFall(world, green,
            new Body(x, green.Floor + Uncle.TowerHigh / 2f, Uncle.TowerWide, Uncle.TowerHigh), right, Uncle.ToppleLong, Uncle.ToppleHigh, false,
            Uncle.ToppleWarning, Uncle.ToppleTakes, hasNotch ? Uncle.ToppleOpenWithNotch : Uncle.ToppleOpen);

        /// <summary>x is his middle, and wide his box. On his back one is safe.</summary>
        public static UncleFall Clap(World world, UncleGreen green, int wide, float x, bool right) => new UncleFall(world, green,
            new Body(x, green.Floor + Uncle.PancakeHigh / 2f, wide, Uncle.PancakeHigh), right, Uncle.ClapLong, Uncle.ClapHigh, true,
            Uncle.ClapWarning, Uncle.ClapTakes, Uncle.ClapOpen);

        public override IReadOnlyList<DangerStrip> Warned => landing;

        public float Lands => Warning + takes;

        /// <summary>A garden wall was too near, so he fell to his other side. Tell UncleChooser.Over.</summary>
        public bool HasTurned { get; }

        /// <summary>
        /// His box: as he stood until he is down, then as he lies while he is Open. At the end he stands again.
        /// </summary>
        public Body BodyAt(float time) => time >= Lands && time < Length ? lies : stands;

        public override IEnumerable<DangerStrip> Hurting(float time)
        {
            if (time < Warning || time >= Lands + Uncle.Impact)
                return Nothing;
            if (time >= Lands)
                return landing;
            // From as high as he is long, and faster and faster.
            float fallen = (time - Warning) / takes, bottom = floor + tall * (1 - fallen * fallen);
            return bottom < floor + high - Boss.Margin ? DangerStrip.Between(landing, bottom, float.PositiveInfinity) : Nothing;
        }

        protected override IEnumerable<DangerStrip> Breaking(float time) => Hurting(time);
    }

    /// <summary>
    /// Six apple pips and pebbles fall one after the other, in a row from him towards a player: one where they stood, the
    /// others so far apart that there is room between two. With more than two players there are two rows.
    /// </summary>
    public sealed class UnclePips : BossStrike
    {
        private readonly List<(DangerStrip Way, float Falls)> pips = new List<(DangerStrip, float)>();

        /// <summary>
        /// wide and high are his box, fromX its middle, and targets where the players stand: one, or two. things: what lies
        /// on the green. A cart and a boat stop a pip.
        /// </summary>
        public UnclePips(World world, UncleGreen green, int wide, int high, float fromX, IReadOnlyList<float> targets,
            IReadOnlyList<UncleProp> things = null)
        {
            high = Math.Min(high, Uncle.PipsHighest);
            // The rows keep step with each other, so that the room between two pips stays.
            int first = (int)Math.Floor(targets[0]);
            foreach (float target in targets)
            {
                bool right = target >= fromX;
                int step = right ? Uncle.PipEvery : -Uncle.PipEvery;
                int column = first + (int)Math.Round((Math.Floor(target) - first) / Uncle.PipEvery) * Uncle.PipEvery;
                // How many there is room for before them, up to his edge, and after them, up to the wall.
                float edge = fromX + (right ? wide : -wide) / 2f;
                int before = Math.Max(0, (int)Math.Floor((right ? column - edge : edge - column - 1) / Uncle.PipEvery));
                int after = Math.Max(0, (right ? green.Inside.Right - column : column - green.Inside.X) / Uncle.PipEvery);
                before = Math.Min(before, Math.Max(Uncle.Pips - 2, Uncle.Pips - 1 - after));
                for (int i = 0; i < Uncle.Pips; i++)
                    Add(world, green, things, column + (i - before) * step, high, Uncle.PipsWarning + i * Uncle.PipsApart);
            }
            Warned = pips.Select(pip => pip.Way).ToList();
            Warning = Uncle.PipsWarning;
            Length = Uncle.PipsWarning + (Uncle.Pips - 1) * Uncle.PipsApart + Uncle.PipFalls + Uncle.PipsOpen;
        }

        private void Add(World world, UncleGreen green, IReadOnlyList<UncleProp> things, int column, int high, float falls)
        {
            if (!green.Inside.HasColumn(column) || pips.Exists(pip => (int)pip.Way.Left == column))
                return;
            // That of the tree is where it stands, so it stops none.
            int roof = things == null ? 0 : things.Where(thing => thing.Covers(column)).Select(thing => thing.Top).DefaultIfEmpty(0).Max();
            if (roof < green.Floor + high)
                foreach (DangerStrip way in GroundLine.Fill(world, column + Boss.Margin, column + 1 - Boss.Margin, green.Floor + high))
                    pips.AddRange(DangerStrip.Between(new[] { way }, roof, float.PositiveInfinity).Select(open => (open, falls)));
        }

        public override IReadOnlyList<DangerStrip> Warned { get; }

        public override IEnumerable<DangerStrip> Hurting(float time)
        {
            foreach ((DangerStrip way, float falls) in pips)
            {
                if (time < falls || time >= falls + Uncle.PipFalls + Uncle.Impact)
                    continue;
                float ground = Math.Min(way.BottomLeft, way.BottomRight);
                float bottom = Between(way.TopLeft - 1, ground, Math.Min(1, (time - falls) / Uncle.PipFalls));
                foreach (DangerStrip strip in DangerStrip.Between(new[] { way }, bottom, bottom + 1))
                    yield return strip;
            }
        }

        protected override IEnumerable<DangerStrip> Breaking(float time) => Hurting(time);
    }

    /// <summary>
    /// He pours himself out and runs along the ground as a wave, into the hole that decides his next shape. It climbs over
    /// Blocks and breaks none.
    /// </summary>
    public sealed class UnclePour : BossStrike
    {
        private readonly float start;
        private readonly int way;
        private readonly List<DangerStrip> run;
        // What of a hole lies back under where he came from, and how far he has run when he comes in there.
        private readonly List<(DangerStrip Strip, float MouthX, float Gone)> back = new List<(DangerStrip, float, float)>();

        /// <summary>
        /// wide is his box, and fromX its middle: the wave begins there and runs so far beyond his edge. leaves: the
        /// mouth of the hole he stood in, which does not count this time.
        /// </summary>
        public UnclePour(World world, UncleGreen green, int wide, float fromX, bool right, int? leaves = null)
        {
            start = fromX;
            way = right ? 1 : -1;
            int first = right ? (int)Math.Floor(fromX) : (int)Math.Ceiling(fromX) - 1;
            Mould = Shape(world, green, wide, fromX, right, leaves);

            float end = right ? Math.Min(green.RightWall, first + Far(wide)) : Math.Max(green.LeftWall, first + 1 - Far(wide));
            if (Mould.Holes.Count > 0)
            {
                Area last = Mould.Holes[Mould.Holes.Count - 1].Area;
                end = right ? last.Right + 1 : last.X;
            }
            run = GroundLine.Run(world, start, end, green.Floor, green.Place.Top, Uncle.WaveHigh, spot => false);
            foreach (UncleHole hole in Mould.Holes)
                AddFloors(world, hole);
            Warned = run.Concat(back.Select(one => one.Strip)).ToList();

            float gone = Math.Abs(end - start);
            Warning = Uncle.PourWarning;
            Arrives = Warning + (Mould.Holes.Count > 0 ? GoneAt(MouthOf(Mould.Holes[0])) : gone) / Uncle.PourSpeed;
            Stops = Warning + gone / Uncle.PourSpeed;
            EndsAt = end;
            float over = back.Select(one => one.Gone + (one.MouthX - (way > 0 ? one.Strip.Left : one.Strip.Right)) * way)
                .Concat(run.Select(one => ((way > 0 ? one.Right : one.Left) - start) * way)).DefaultIfEmpty(0).Max() + Uncle.WaveLong;
            Length = Math.Max(Stops + Uncle.Sets, Warning + over / Uncle.PourSpeed);
        }

        /// <summary>
        /// What the holes in his way make of him now. The Host asks again when the wave Arrives, and that counts.
        /// </summary>
        public static UncleMould Shape(World world, UncleGreen green, int wide, float fromX, bool right, int? leaves = null) =>
            UncleMould.Of(world, green.Inside, green.Grass, right ? (int)Math.Floor(fromX) : (int)Math.Ceiling(fromX) - 1, right, Far(wide), leaves);

        private static int Far(int wide) => wide / 2 + Uncle.PourFar;

        /// <summary>As it was when the warning began: where the wave ends.</summary>
        public UncleMould Mould { get; }

        /// <summary>When the wave is at the first hole, or at its end without one; and when he begins to set.</summary>
        public float Arrives { get; }
        public float Stops { get; }
        /// <summary>Where its front stops: for UncleMould.Heaps.</summary>
        public float EndsAt { get; }

        public override IReadOnlyList<DangerStrip> Warned { get; }

        public override IEnumerable<DangerStrip> Hurting(float time)
        {
            if (time < Warning)
                return Nothing;
            float gone = Uncle.PourSpeed * (time - Warning);
            return Wave(run, start, way, gone).Concat(back.SelectMany(one => Wave(new[] { one.Strip }, one.MouthX, -way, gone - one.Gone)));
        }

        protected override IEnumerable<DangerStrip> Breaking(float time) => Nothing;

        // What of these the wave covers that has run so far from there.
        private static IEnumerable<DangerStrip> Wave(IEnumerable<DangerStrip> strips, float from, int way, float gone)
        {
            float front = from + way * Math.Max(0, gone), tail = from + way * Math.Max(0, gone - Uncle.WaveLong);
            return DangerStrip.Cut(strips, Math.Min(front, tail), Math.Max(front, tail));
        }

        private float MouthOf(UncleHole hole) => way > 0 ? hole.Mouth : hole.Mouth + 1;

        private float GoneAt(float x) => Math.Max(0, (x - start) * way);

        // Every floor that his water reaches and the run does not.
        private void AddFloors(World world, UncleHole hole)
        {
            float mouth = MouthOf(hole);
            foreach (Spot spot in hole.Water)
            {
                var below = new Spot(spot.X, spot.Y - 1);
                if (!world[below].IsSolid)
                    continue;
                DangerStrip strip = GroundLine.Over(world, below, Uncle.WaveHigh);
                if ((spot.X + 0.5f - mouth) * way < 0)
                    back.Add((strip, mouth, GoneAt(mouth)));
                else if (!run.Exists(one => (int)one.Left == spot.X && (int)Math.Floor(one.BottomLeft) == spot.Y))
                    run.AddRange(DangerStrip.Cut(new[] { strip }, way > 0 ? start : float.NegativeInfinity, way > 0 ? float.PositiveInfinity : start));
            }
        }
    }

    /// <summary>
    /// The ball rolls along the grass to a garden wall, or until he drops into a hole that is large enough for him. What is
    /// placed in his way breaks. In a narrow hole one is safe, if it is deep enough.
    /// </summary>
    public sealed class UncleRoll : BossStrike
    {
        private const float Half = Uncle.BallSize / 2f;

        private readonly float fromX, floor, speed;
        private readonly List<DangerStrip> path = new List<DangerStrip>();

        /// <summary>fromX is his middle. A hole he is over already does not stop him.</summary>
        public UncleRoll(World world, UncleGreen green, float fromX, bool right, bool hasNotch)
        {
            this.fromX = fromX;
            floor = green.Floor;
            speed = hasNotch ? Uncle.LimpSpeed : Uncle.RollSpeed;
            EndsAt = green.AtMost(right ? green.RightWall : green.LeftWall, Uncle.BallSize);
            List<float> edges = LargeHoles(world, green).Select(hole => right ? hole.Left : hole.Right)
                .Where(edge => right ? edge > fromX : edge < fromX).ToList();
            IsInHole = edges.Count > 0;
            if (IsInHole)
                EndsAt = right ? edges.Min() : edges.Max();

            float from = Math.Min(fromX, EndsAt) - Half + Boss.Margin, to = Math.Max(fromX, EndsAt) + Half - Boss.Margin;
            for (int x = (int)Math.Floor(from); x < to; x++)
            {
                // Where it is deeper he rolls over it.
                float bottom = Depth(world, green, x) == 1 ? floor - 1 : floor;
                path.AddRange(DangerStrip.Cut(new[] { new DangerStrip(x, x + 1, bottom, bottom, floor + Uncle.BallSize - Boss.Margin, floor + Uncle.BallSize - Boss.Margin) }, from, to));
            }
            Warning = Uncle.RollWarning;
            Stops = Warning + Math.Abs(EndsAt - fromX) / speed;
            Length = Stops + (hasNotch ? Uncle.DizzyWithNotch : Uncle.Dizzy);
        }

        public override IReadOnlyList<DangerStrip> Warned => path;

        /// <summary>When he stops, where his middle is then, and whether he has dropped into a hole there. Then he is dizzy.</summary>
        public float Stops { get; }
        public float EndsAt { get; }
        public bool IsInHole { get; }

        /// <summary>His middle.</summary>
        public float XAt(float time) => Stops > Warning
            ? Between(fromX, EndsAt, Math.Max(0, Math.Min(1, (time - Warning) / (Stops - Warning)))) : fromX;

        public override IEnumerable<DangerStrip> Hurting(float time)
        {
            if (time < Warning || time >= Stops + Uncle.Impact)
                return Nothing;
            float x = XAt(time);
            return DangerStrip.Cut(path, x - Half + Boss.Margin, x + Half - Boss.Margin);
        }

        protected override IEnumerable<DangerStrip> Breaking(float time) => Hurting(time);

        // From edge to edge.
        private static IEnumerable<(float Left, float Right)> LargeHoles(World world, UncleGreen green)
        {
            int since = green.Inside.X;
            for (int x = since; x <= green.Inside.Right + 1; x++)
                if (x > green.Inside.Right || Depth(world, green, x) < Uncle.HidesDeep)
                {
                    if (x - since >= Uncle.StopsWide)
                        yield return (since, x);
                    since = x + 1;
                }
        }

        // How far it is open under the grass, up to what hides a player.
        private static int Depth(World world, UncleGreen green, int x)
        {
            int deep = 0;
            while (deep < Uncle.HidesDeep && !world[new Spot(x, green.Grass - deep)].IsSolid)
                deep++;
            return deep;
        }
    }

    /// <summary>He bites a hole of his own shape out of the green, right in front of him.</summary>
    public sealed class UncleBite : BossStrike
    {
        private readonly DangerStrip[] mouth;

        /// <summary>wide is his box, and fromX its middle.</summary>
        public UncleBite(UncleGreen green, int wide, float fromX, bool right)
        {
            int left = right ? (int)Math.Ceiling(fromX + wide / 2f) : (int)Math.Floor(fromX - wide / 2f) - Uncle.BiteSize;
            left = Math.Max(green.Inside.X, Math.Min(green.Inside.Right + 1 - Uncle.BiteSize, left));
            Hole = new Area(left, green.Floor - Uncle.BiteSize, Uncle.BiteSize, Uncle.BiteSize);
            float top = green.Floor + Uncle.BiteSize - Boss.Margin;
            mouth = new[] { new DangerStrip(left + Boss.Margin, left + Uncle.BiteSize - Boss.Margin, Hole.Y, Hole.Y, top, top) };
            Warning = Uncle.BiteWarning;
            Length = Warning + Uncle.BiteOpen;
        }

        /// <summary>What he takes when the warning is over.</summary>
        public Area Hole { get; }

        public override IReadOnlyList<DangerStrip> Warned => mouth;

        public override IEnumerable<DangerStrip> Hurting(float time) =>
            time >= Warning && time < Warning + Uncle.Impact ? mouth : Nothing;

        /// <summary>
        /// The Host's: the ground he eats, which gives nothing. What players placed there is in Shattered, and gives what it
        /// always does.
        /// </summary>
        public IEnumerable<Spot> Eaten(World world)
        {
            for (int x = Hole.X; x <= Hole.Right; x++)
                for (int y = Hole.Y; y <= Hole.Top; y++)
                    if (world[new Spot(x, y)] is { IsPlaced: false } block && block.Kind != BlockKind.None && block.Kind != BlockKind.Frame)
                        yield return new Spot(x, y);
        }

        protected override IEnumerable<DangerStrip> Breaking(float time) => Hurting(time);
    }
}
