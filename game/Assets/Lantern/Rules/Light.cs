using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    public sealed class Light
    {
        public const int Full = 60;
        public const int DaylightInTheBright = 10, DaylightInTheDim = 3;
        /// <summary>The farthest anything can be said to reach, in Blocks.</summary>
        public const int MostReach = 32;

        /// <summary>What light loses as it leaves a Spot of air, or a Block, to the one beside it.</summary>
        internal const int Air = 10;
        private const int Solid = 5 * Air;

        private readonly World world;
        private readonly int skyFrom;
        // For each kind of Block, how strong it shines by itself, and the strongest of these.
        private readonly int[] glow;
        private readonly int mostGlow;

        // The rectangle the caller named.
        private Spot corner;
        private int width, height;

        // The Spots worked on: the named rectangle and all round it from where light could come, but only in the World.
        private int left, bottom, across, up;
        // What light loses as it leaves each Spot.
        private int[] take;
        private int[] level;
        private List<int>[] buckets;

        /// <summary>
        /// skyFrom is the lowest row that daylight is born in, so that a back wall missing deep down lets no sky in.
        /// glowOf says how far each kind of Block shines by itself; none of the game's does yet.
        /// </summary>
        public Light(World world, int skyFrom = 0, Func<BlockKind, int> glowOf = null)
        {
            this.world = world ?? throw new ArgumentNullException(nameof(world));
            this.skyFrom = skyFrom;
            var kinds = (BlockKind[])Enum.GetValues(typeof(BlockKind));
            glow = new int[kinds.Length];
            foreach (BlockKind kind in kinds)
            {
                int reach = kind == BlockKind.None || glowOf == null ? 0 : glowOf(kind);
                if (reach < 0 || reach > MostReach)
                    throw new ArgumentOutOfRangeException(nameof(glowOf), reach, "Light reaches 0 to 32 Blocks.");
                glow[(int)kind] = reach == 0 ? 0 : (reach + 1) * Air;
                mostGlow = Math.Max(mostGlow, glow[(int)kind]);
            }
        }

        public void Update(Spot corner, int width, int height, IEnumerable<LightSource> sources, int daylight)
        {
            if (width < 1)
                throw new ArgumentOutOfRangeException(nameof(width), width, "A rectangle is at least one Spot wide.");
            if (height < 1)
                throw new ArgumentOutOfRangeException(nameof(height), height, "A rectangle is at least one Spot high.");
            if (sources == null)
                throw new ArgumentNullException(nameof(sources));
            if (daylight < 0 || daylight > MostReach)
                throw new ArgumentOutOfRangeException(nameof(daylight), daylight, "Daylight reaches 0 to 32 Blocks.");
            var shining = new List<LightSource>(sources);
            int sky = daylight == 0 ? 0 : (daylight + 1) * Air;
            int most = Math.Max(sky, mostGlow);
            foreach (LightSource source in shining)
                most = Math.Max(most, source.Strength);

            this.corner = corner;
            this.width = width;
            this.height = height;
            // No light goes further than one Spot for each ten of its strength.
            int margin = most / Air;
            left = Math.Max(corner.X - margin, 0);
            bottom = Math.Max(corner.Y - margin, 0);
            across = Math.Max(Math.Min(corner.X + width + margin, world.Width) - left, 0);
            up = Math.Max(Math.Min(corner.Y + height + margin, world.Height) - bottom, 0);

            take = new int[across * up];
            level = new int[across * up];
            for (int i = 0; i < take.Length; i++)
            {
                var spot = new Spot(left + i % across, bottom + i / across);
                Block block = world[spot];
                int shines = glow[(int)block.Kind];
                // What glows takes what air takes, or it would be in its own way.
                take[i] = shines > 0 ? Air : TakeOf(block);
                level[i] = shines;
                // Daylight is born in open air: nothing in front, no back wall behind.
                if (TakeOf(block) == Air && block.Wall == WallKind.None && spot.Y >= skyFrom)
                    level[i] = Math.Max(level[i], sky);
            }
            foreach (LightSource source in shining)
                if (Holds(source.At))
                    level[IndexOf(source.At)] = Math.Max(level[IndexOf(source.At)], source.Strength);
            Spread(most);
        }

        /// <summary>0 is black and Full is as bright as it gets. Outside the World it is black.</summary>
        public int this[Spot spot]
        {
            get
            {
                if (spot.X < corner.X || spot.X >= corner.X + width || spot.Y < corner.Y || spot.Y >= corner.Y + height)
                    throw new ArgumentOutOfRangeException(nameof(spot), spot, "Not worked out: it is outside the named rectangle.");
                return Holds(spot) ? Math.Min(level[IndexOf(spot)], Full) : 0;
            }
        }

        private bool Holds(Spot spot) => spot.X >= left && spot.X < left + across && spot.Y >= bottom && spot.Y < bottom + up;

        private int IndexOf(Spot spot) => (spot.Y - bottom) * across + spot.X - left;

        // Brightest first, so that each Spot is passed on only once.
        private void Spread(int most)
        {
            buckets = new List<int>[most + 1];
            for (int i = 0; i < level.Length; i++)
                if (level[i] > 0)
                    Put(i);
            for (int now = most; now > 0; now--)
            {
                List<int> bucket = buckets[now];
                if (bucket == null)
                    continue;
                foreach (int i in bucket)
                    if (level[i] == now)
                        PassOn(i);
            }
        }

        private void PassOn(int from)
        {
            int x = from % across, y = from / across;
            for (int upBy = -1; upBy <= 1; upBy++)
                for (int acrossBy = -1; acrossBy <= 1; acrossBy++)
                {
                    int toX = x + acrossBy, toY = y + upBy;
                    if (toX < 0 || toY < 0 || toX >= across || toY >= up)
                        continue;
                    int to = toY * across + toX;
                    int lost = take[from];
                    // On a slant the way is longer, 7 for 5. Between two Blocks it is as hard as through one.
                    if (acrossBy != 0 && upBy != 0)
                        lost = Math.Max(lost, Math.Min(take[from + acrossBy], take[to - acrossBy])) * 7 / 5;
                    int now = level[from] - lost;
                    if (now <= level[to])
                        continue;
                    level[to] = now;
                    Put(to);
                }
        }

        // A Block takes the same whatever its shape. Switched off, it is see-through.
        private static int TakeOf(Block block) => block.Kind == BlockKind.None || block.IsOff ? Air : Solid;

        private void Put(int i) => (buckets[level[i]] ??= new List<int>()).Add(i);
    }
}
