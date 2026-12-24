using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    public sealed class Light
    {
        public const int Full = 60;

        /// <summary>What light loses as it leaves a Spot of air, or a Block, to the one beside it.</summary>
        internal const int Air = 10;
        private const int Solid = 5 * Air;

        private readonly World world;
        private int[] level;
        // What light loses as it leaves each Spot.
        private int[] take;
        private List<int>[] buckets;

        public Light(World world) => this.world = world;

        public void Update(Spot corner, int width, int height, IEnumerable<LightSource> sources, int daylight)
        {
            level = new int[world.Width * world.Height];
            take = new int[level.Length];
            for (int i = 0; i < take.Length; i++)
                take[i] = TakeOf(world[new Spot(i % world.Width, i / world.Width)]);
            int most = 0;
            foreach (LightSource source in sources)
            {
                level[source.At.Y * world.Width + source.At.X] = source.Strength;
                most = Math.Max(most, source.Strength);
            }
            Spread(most);
        }

        public int this[Spot spot] => Math.Min(level[spot.Y * world.Width + spot.X], Full);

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
            int x = from % world.Width, y = from / world.Width;
            for (int upBy = -1; upBy <= 1; upBy++)
                for (int acrossBy = -1; acrossBy <= 1; acrossBy++)
                {
                    int toX = x + acrossBy, toY = y + upBy;
                    if (toX < 0 || toY < 0 || toX >= world.Width || toY >= world.Height)
                        continue;
                    int to = toY * world.Width + toX;
                    int lost = take[from];
                    // On a slant the way is longer, 7 for 5. Between two Blocks it is as hard as through one.
                    if (acrossBy != 0 && upBy != 0)
                        lost = Math.Max(lost, Math.Min(take[from + acrossBy], take[to - acrossBy])) * 7 / 5;
                    int left = level[from] - lost;
                    if (left <= level[to])
                        continue;
                    level[to] = left;
                    Put(to);
                }
        }

        // A Block takes the same whatever its shape. Switched off, it is see-through.
        private static int TakeOf(Block block) => block.Kind == BlockKind.None || block.IsOff ? Air : Solid;

        private void Put(int i) => (buckets[level[i]] ??= new List<int>()).Add(i);
    }
}
