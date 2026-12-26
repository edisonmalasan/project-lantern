using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// How bright each Spot of one rectangle of a World is, as whole numbers. It is what you see, not the Light a
    /// Lantern Spirit spends. Every PC works it out for itself and gets the same: it is never sent.
    ///
    /// Light walks from Spot to Spot, also on a slant and round corners, and a Spot has the brightest of what reaches
    /// it, never the sum. A Block takes five times what air takes as the light leaves it, so the first Block of ground
    /// is lit like the air beside it and what is behind sinks into the dark. A back wall takes nothing; it only stops
    /// daylight from being born there.
    ///
    /// Lamps and daylight are kept apart, for a picture shows the one warm and the other cool. The stronger of both is
    /// the same as if they had been worked out together, because nothing is ever added up. So a lamp that moves leaves
    /// the daylight alone.
    ///
    /// It remembers what it worked out, and the next Update works out again only what can have changed. Use one for
    /// each rectangle that is looked at, from one thread.
    /// </summary>
    public sealed class Light
    {
        /// <summary>As bright as it gets: six Blocks' worth, so the outer six Blocks of a light fade.</summary>
        public const int Full = 60;

        /// <summary>How far daylight reaches into ground and under roofs. Guesses.</summary>
        public const int DaylightInTheBright = 10, DaylightInTheDim = 3;

        /// <summary>The farthest anything can be said to reach, in Blocks.</summary>
        public const int MostReach = 32;

        /// <summary>What light loses as it leaves a Spot of air, or a Block, for the one beside it.</summary>
        internal const int Air = 10;
        private const int Solid = 5 * Air;

        private const int MostStrength = (MostReach + 1) * Air;

        // One kind of light, for each of the Spots worked on.
        private sealed class Layer
        {
            // What the World itself shines there, and how bright it is there.
            public int[] Own = new int[0], Level = new int[0];
            // The part to work out again: empty while FromX > ToX.
            public int FromX, FromY, ToX, ToY;
        }

        private readonly World world;
        private readonly int skyFrom;
        // Whether a Chunk is here, null when all are.
        private readonly Func<Chunk, bool> has;
        // For each kind of Block, how strong it shines by itself, and the strongest of these.
        private readonly int[] glow;
        private readonly int mostGlow;
        // For each kind of Block, what it takes from the light that goes through it.
        private readonly int[] solidTakes;

        // The rectangle the caller named. Nothing yet: a width of 0.
        private Spot corner;
        private int width, height;
        // What of it is in the World, up to but without inRight and inTop. Empty when one of these is not past the other.
        // All four are from 0 to the World's size.
        private int inLeft, inBottom, inRight, inTop;

        // The Spots worked on: that, and all round it from where light could come, but only in the World.
        private int left, bottom, across, up;
        // How far round, and how strong the daylight was.
        private int margin, sky;
        // For each of these Spots what light loses as it leaves it, and how bright it is of each kind. Lamps are all that
        // is not daylight.
        // The arrays only grow: beyond the first count places they hold what is left of before.
        private int count;
        private int[] take = new int[0];
        private readonly Layer lamps = new Layer(), day = new Layer();
        // The caller's sources, kept from one call to the next so that a frame makes no garbage.
        private readonly List<LightSource> shining = new List<LightSource>();
        // What they shine, by Spot.
        private Dictionary<int, int> lit = new Dictionary<int, int>(), before = new Dictionary<int, int>();
        // The versions of the World's Chunks under these Spots, and whether they were here, when they were last read.
        private readonly List<(Chunk Chunk, int Version, bool There)> seen = new List<(Chunk, int, bool)>();
        // Spots waiting to pass their light on, by how bright they are.
        private readonly List<int>[] buckets = new List<int>[MostStrength + 1];

        /// <summary>
        /// skyFrom is the lowest row that daylight is born in, so that a back wall missing deep down lets no sky in.
        /// glowOf says how far each kind of Block shines by itself; none of the game's does yet. has is
        /// ArrivedChunks.Has on a Guest's PC: ground that has not come takes what a Block takes and no day is born in it.
        /// </summary>
        public Light(World world, int skyFrom = 0, Func<BlockKind, int> glowOf = null, Func<Chunk, bool> has = null)
        {
            this.has = has;
            this.world = world ?? throw new ArgumentNullException(nameof(world));
            this.skyFrom = skyFrom;
            var kinds = (BlockKind[])Enum.GetValues(typeof(BlockKind));
            // By the kind's number: as long as the highest one, which GetValues puts last, so that a gap does no harm.
            glow = new int[(int)kinds[kinds.Length - 1] + 1];
            solidTakes = new int[glow.Length];
            foreach (BlockKind kind in kinds)
            {
                int reach = glowOf == null ? 0 : glowOf(kind);
                if (reach < 0 || reach > MostReach)
                    throw new ArgumentOutOfRangeException(nameof(glowOf), reach, "Light reaches 0 to 32 Blocks.");
                glow[(int)kind] = reach == 0 ? 0 : (reach + 1) * Air;
                mostGlow = Math.Max(mostGlow, glow[(int)kind]);
                // What glows takes what air takes, or it would be in its own way.
                solidTakes[(int)kind] = BlockType.Of(kind).LetsLightThrough || reach > 0 ? Air : Solid;
            }
            for (int i = 0; i < buckets.Length; i++)
                buckets[i] = new List<int>();
        }

        /// <summary>How many Spots the last Update worked out again, counting lamps and daylight each for itself.</summary>
        public int WorkedOut { get; private set; }

        /// <summary>
        /// Brings the light up to date: what has been dug or placed since last time, the sources as they are now, and
        /// how far daylight reaches. corner is the lowest Spot on the left of the rectangle to know about. Name only
        /// what is looked at, such as the screen and 16 Spots round it; what shines from outside it is seen all the
        /// same. Returns a rectangle outside which nothing has changed, empty when nothing has.
        /// </summary>
        public (Spot Corner, int Width, int Height) Update(Spot corner, int width, int height,
            IEnumerable<LightSource> sources, int daylight)
        {
            if (width < 1)
                throw new ArgumentOutOfRangeException(nameof(width), width, "A rectangle is at least one Spot wide.");
            if (height < 1)
                throw new ArgumentOutOfRangeException(nameof(height), height, "A rectangle is at least one Spot high.");
            if (daylight < 0 || daylight > MostReach)
                throw new ArgumentOutOfRangeException(nameof(daylight), daylight, "Daylight reaches 0 to 32 Blocks.");

            WorkedOut = 0;
            shining.Clear();
            shining.AddRange(sources); // Throws if there are none at all.
            // The one place where the named rectangle is cut to the World. Its far end can be more than an int holds,
            // so it is counted in long. What is left is small, and nothing after this can overflow.
            inLeft = Cut(corner.X, world.Width);
            inRight = Cut((long)corner.X + width, world.Width);
            inBottom = Cut(corner.Y, world.Height);
            inTop = Cut((long)corner.Y + height, world.Height);

            int skyNow = daylight == 0 ? 0 : (daylight + 1) * Air;
            int most = Math.Max(skyNow, mostGlow);
            foreach (LightSource source in shining)
                if (Reaches(source))
                    most = Math.Max(most, source.Strength);
            // No light goes further than one Spot for each ten of its strength. Never look less far round than a
            // lamp needs, or the first one placed would have everything worked out again.
            int needed = Math.Max(most, LightSource.LampStrength) / Air;

            bool anew = corner != this.corner || width != this.width || height != this.height || skyNow != sky || needed > margin;
            if (anew)
            {
                this.corner = corner;
                this.width = width;
                this.height = height;
                margin = needed;
                sky = skyNow;
                ReadEverything();
            }
            ForgetMarks(lamps);
            ForgetMarks(day);
            if (!anew)
                ReadWhatChanged();
            Take(anew);

            if (anew)
            {
                WorkOut(lamps, 0, 0, across - 1, up - 1);
                WorkOut(day, 0, 0, across - 1, up - 1);
                return (corner, width, height);
            }
            WorkOutMarked(lamps);
            WorkOutMarked(day);
            int fromX = Math.Min(lamps.FromX, day.FromX), toX = Math.Max(lamps.ToX, day.ToX);
            int fromY = Math.Min(lamps.FromY, day.FromY), toY = Math.Max(lamps.ToY, day.ToY);
            if (fromX > toX)
                return default;
            // Only what of it is in the named rectangle.
            int x = Math.Max(left + fromX, inLeft), y = Math.Max(bottom + fromY, inBottom);
            int wide = Math.Min(left + toX + 1, inRight) - x, high = Math.Min(bottom + toY + 1, inTop) - y;
            return wide > 0 && high > 0 ? (new Spot(x, y), wide, high) : default;
        }

        /// <summary>
        /// 0 is black and Full is as bright as it gets. Outside the World it is black; outside the named rectangle it
        /// is an error, so that nobody takes what was never worked out for darkness. As of the last Update.
        /// This is the stronger of LampsAt and DaylightAt: for rules, such as where Mobs come.
        /// </summary>
        public int this[Spot spot] => Math.Max(LampsAt(spot), DaylightAt(spot));

        /// <summary>For pictures: the same for all that shines except the sky.</summary>
        public int LampsAt(Spot spot) => At(lamps, spot);

        /// <summary>For pictures: the same for daylight alone. Divided by OpenSky it is 1 outdoors at any time of day.</summary>
        public int DaylightAt(Spot spot) => At(day, spot);

        /// <summary>What DaylightAt gives under the open sky: 60 in the Bright, 40 in the Dim, 0 without daylight.</summary>
        public int OpenSky => Math.Min(sky, Full);

        private int At(Layer layer, Spot spot)
        {
            long x = (long)spot.X - corner.X, y = (long)spot.Y - corner.Y;
            if (x < 0 || x >= width || y < 0 || y >= height)
                throw new ArgumentOutOfRangeException(nameof(spot), spot, "Not worked out: it is outside the named rectangle.");
            return world.Contains(spot) ? Math.Min(layer.Level[IndexOf(spot)], Full) : 0;
        }

        private static int Cut(long end, int size) => (int)Math.Max(0, Math.Min(end, size));

        // Whether it can shine as far as what is in the World of the named rectangle. Outside the World it shines
        // nowhere, and then it need not be looked for.
        private bool Reaches(LightSource source)
        {
            if (!world.Contains(source.At))
                return false;
            // How many Spots it is off, across and upwards: nothing or less when it is level with the rectangle.
            int x = Math.Max(inLeft - source.At.X, source.At.X - (inRight - 1));
            int y = Math.Max(inBottom - source.At.Y, source.At.Y - (inTop - 1));
            return Math.Max(x, y) <= (source.Strength - 1) / Air;
        }

        private bool Holds(Spot spot) => spot.X >= left && spot.X < left + across && spot.Y >= bottom && spot.Y < bottom + up;

        private int IndexOf(Spot spot) => (spot.Y - bottom) * across + spot.X - left;

        private void ReadEverything()
        {
            left = bottom = across = up = 0;
            // Nothing of the named rectangle in the World: nothing to read, whatever lies round it.
            if (inRight > inLeft && inTop > inBottom)
            {
                left = Math.Max(inLeft - margin, 0);
                bottom = Math.Max(inBottom - margin, 0);
                across = Math.Min(inRight + margin, world.Width) - left;
                up = Math.Min(inTop + margin, world.Height) - bottom;
            }
            count = across * up;
            if (take.Length < count)
            {
                take = new int[count];
                foreach (Layer layer in new[] { lamps, day })
                {
                    layer.Own = new int[count];
                    layer.Level = new int[count];
                }
            }
            for (int i = 0; i < count; i++)
                Read(new Spot(left + i % across, bottom + i / across), out take[i], out lamps.Own[i], out day.Own[i]);

            seen.Clear();
            Chunk first = Chunk.Of(new Spot(left, bottom)), last = Chunk.Of(new Spot(left + across - 1, bottom + up - 1));
            for (int y = first.Y; y <= last.Y; y++)
                for (int x = first.X; x <= last.X; x++)
                    seen.Add((new Chunk(x, y), world.VersionOf(new Chunk(x, y)), IsHere(new Chunk(x, y))));
        }

        private bool IsHere(Chunk chunk) => has == null || has(chunk);

        // What light needs to know of one Spot.
        private void Read(Spot spot, out int takes, out int glows, out int daylight)
        {
            if (!IsHere(Chunk.Of(spot)))
            {
                takes = Solid;
                glows = daylight = 0;
                return;
            }
            Block block = world[spot];
            // A Block takes the same whatever its shape. A Platform or one that is switched off lets light through.
            bool open = !block.IsSolid;
            glows = glow[(int)block.Kind];
            takes = open ? Air : solidTakes[(int)block.Kind];
            // Daylight is born in open air: nothing in front, and behind it no back wall or a window.
            daylight = open && WallType.Of(block.Wall).LetsDaylightThrough && spot.Y >= skyFrom ? sky : 0;
        }

        private void ReadWhatChanged()
        {
            for (int c = 0; c < seen.Count; c++)
            {
                (Chunk chunk, int version, bool there) = seen[c];
                int now = world.VersionOf(chunk);
                bool here = IsHere(chunk);
                // Ground that comes or goes need not change the World.
                if (now == version && here == there)
                    continue;
                seen[c] = (chunk, now, here);
                Spot start = chunk.Corner;
                for (int y = Math.Max(start.Y, bottom); y < Math.Min(start.Y + Chunk.Size, bottom + up); y++)
                    for (int x = Math.Max(start.X, left); x < Math.Min(start.X + Chunk.Size, left + across); x++)
                    {
                        int i = IndexOf(new Spot(x, y));
                        Read(new Spot(x, y), out int takes, out int glows, out int daylight);
                        bool other = takes != take[i];
                        take[i] = takes;
                        Change(lamps, i, glows, other);
                        Change(day, i, daylight, other);
                    }
            }
        }

        private void Change(Layer layer, int i, int shines, bool takesOther)
        {
            if (!takesOther && shines == layer.Own[i])
                return;
            layer.Own[i] = shines;
            Mark(layer, i, shines);
        }

        // The sources as they are now. Two on one Spot shine as the stronger of them, whatever their order.
        private void Take(bool anew)
        {
            (lit, before) = (before, lit);
            lit.Clear();
            foreach (LightSource source in shining)
                // One further off than the margin cannot reach the named rectangle.
                if (Holds(source.At) && IsHere(Chunk.Of(source.At)))
                {
                    int i = IndexOf(source.At);
                    lit[i] = lit.TryGetValue(i, out int other) ? Math.Max(other, source.Strength) : source.Strength;
                }
            if (anew)
                return;
            foreach (KeyValuePair<int, int> spot in lit)
                if (!before.TryGetValue(spot.Key, out int was) || was != spot.Value)
                    Mark(lamps, spot.Key, spot.Value);
            foreach (KeyValuePair<int, int> spot in before)
                if (!lit.ContainsKey(spot.Key))
                    Mark(lamps, spot.Key, 0);
        }

        private static void ForgetMarks(Layer layer)
        {
            layer.FromX = layer.FromY = int.MaxValue;
            layer.ToX = layer.ToY = int.MinValue;
        }

        // Something changed at a Spot. All marks are made before anything is worked out again, so level still holds
        // the old light. What came through here before, or can now, is no stronger than the old light on this Spot
        // (coming into it takes the same whatever is in it) or what newly shines here, and so much goes only so far.
        private void Mark(Layer layer, int i, int shines)
        {
            int x = i % across, y = i / across, most = Math.Max(shines, layer.Level[i]);
            if (most == 0)
                return;
            // One further, for light that passes this Spot's corner from the Spot beside it.
            int far = (most - 1) / Air + 1;
            layer.FromX = Math.Min(layer.FromX, Math.Max(x - far, 0));
            layer.FromY = Math.Min(layer.FromY, Math.Max(y - far, 0));
            layer.ToX = Math.Max(layer.ToX, Math.Min(x + far, across - 1));
            layer.ToY = Math.Max(layer.ToY, Math.Min(y + far, up - 1));
        }

        private void WorkOutMarked(Layer layer)
        {
            if (layer.FromX <= layer.ToX)
                WorkOut(layer, layer.FromX, layer.FromY, layer.ToX, layer.ToY);
        }

        // Works out a part of the Spots again, from what shines in it and what stays as it is all round it.
        private void WorkOut(Layer layer, int x0, int y0, int x1, int y1)
        {
            WorkedOut += (x1 - x0 + 1) * (y1 - y0 + 1);
            int[] level = layer.Level, own = layer.Own;
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                    level[y * across + x] = own[y * across + x];
            foreach (KeyValuePair<int, int> spot in lit)
            {
                int x = spot.Key % across, y = spot.Key / across;
                if (layer == lamps && x >= x0 && x <= x1 && y >= y0 && y <= y1)
                    level[spot.Key] = Math.Max(level[spot.Key], spot.Value);
            }

            // The part itself, and the ring of Spots just outside it, whose light comes in.
            for (int y = Math.Max(y0 - 1, 0); y <= Math.Min(y1 + 1, up - 1); y++)
                for (int x = Math.Max(x0 - 1, 0); x <= Math.Min(x1 + 1, across - 1); x++)
                    Put(level, y * across + x);

            // Brightest first, so that each Spot is passed on only once.
            for (int now = MostStrength; now > 0; now--)
            {
                foreach (int i in buckets[now])
                    if (level[i] == now)
                        PassOn(level, i, x0, y0, x1, y1);
                buckets[now].Clear();
            }
        }

        private void PassOn(int[] level, int from, int x0, int y0, int x1, int y1)
        {
            int x = from % across, y = from / across;
            for (int upBy = -1; upBy <= 1; upBy++)
                for (int acrossBy = -1; acrossBy <= 1; acrossBy++)
                {
                    int a = x + acrossBy, b = y + upBy;
                    if (a < x0 || b < y0 || a > x1 || b > y1)
                        continue;
                    int to = b * across + a;
                    int lost = take[from];
                    // On a slant the way is longer, 7 for 5. Between two Blocks it is as hard as through one.
                    if (acrossBy != 0 && upBy != 0)
                        lost = Math.Max(lost, Math.Min(take[from + acrossBy], take[to - acrossBy])) * 7 / 5;
                    if (level[from] - lost <= level[to])
                        continue;
                    level[to] = level[from] - lost;
                    Put(level, to);
                }
        }

        private void Put(int[] level, int i)
        {
            if (level[i] > 0)
                buckets[level[i]].Add(i);
        }
    }
}
