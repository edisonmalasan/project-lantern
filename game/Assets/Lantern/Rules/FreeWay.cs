using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>The way of a Mob that goes up and down as well as across: through loose ground, or through the air.</summary>
    internal static class FreeWay
    {
        private static readonly (int X, int Y)[] Sides = { (1, 0), (-1, 0), (0, 1), (0, -1) };

        /// <summary>
        /// The next step, one Spot, on the way to the place that fits it, can be reached and is least far from its goal.
        /// The first place found that is no further from it than enough will do. The place it is at, when it goes
        /// nowhere. It looks no further than near: MobSpawning.NearAcross and NearUp.
        /// </summary>
        public static Spot Towards(Spot from, Func<Spot, bool> fits, Func<Spot, float> away, float enough)
        {
            var order = new List<Spot> { from };
            // For each place, the first step on the way there.
            var first = new Dictionary<Spot, Spot> { { from, from } };
            Spot best = from;
            float bestAway = away(from);
            for (int i = 0; i < order.Count && bestAway > enough; i++)
                foreach ((int X, int Y) side in Sides)
                {
                    var to = new Spot(order[i].X + side.X, order[i].Y + side.Y);
                    if (first.ContainsKey(to) || Math.Abs(to.X - from.X) > MobSpawning.NearAcross
                        || Math.Abs(to.Y - from.Y) > MobSpawning.NearUp || !fits(to))
                        continue;
                    first.Add(to, order[i] == from ? to : first[order[i]]);
                    order.Add(to);
                    float here = away(to);
                    if (here < bestAway && bestAway > enough)
                    {
                        best = to;
                        bestAway = here;
                    }
                }
            return first[best];
        }
    }
}
