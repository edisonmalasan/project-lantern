using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// Crumble before the Turning Point (3f.1). One per World. Keep Ticks and Remainder with the World seed.
    /// Advance by Host play time only. Nobody away from the game earns a tick.
    /// </summary>
    public sealed class CrumbleSpread
    {
        private const int Seconds = 30, Odds = 40, Reach = 3, LampRadius = 12;
        private readonly ulong seed;

        public int Ticks { get; private set; }
        public double Remainder { get; private set; }

        public CrumbleSpread(ulong seed, int ticks = 0, double remainder = 0)
        {
            if (ticks < 0)
                throw new ArgumentOutOfRangeException(nameof(ticks));
            if (!(remainder >= 0 && remainder < Seconds))
                throw new ArgumentOutOfRangeException(nameof(remainder));
            this.seed = seed;
            Ticks = ticks;
            Remainder = remainder;
        }

        /// <summary>
        /// Give the whole World, membership of a Base and the centres of lit lamps (WorldHost.WarmLamps).
        /// Returns just the Spots to announce and recount, in the order they were claimed.
        /// </summary>
        public IReadOnlyList<Spot> Advance(World world, double seconds, Predicate<Spot> inBase, IEnumerable<Warm> litLamps)
        {
            if (!(seconds >= 0 && double.IsFinite(seconds)))
                throw new ArgumentOutOfRangeException(nameof(seconds));
            if (seconds == 0)
                return Array.Empty<Spot>();
            double elapsed = Remainder + seconds;
            // 1,500 Host steps of 0.02 s can add up to just under thirty.
            int count = checked((int)((elapsed + 1e-9) / Seconds));
            if (count == 0)
            {
                Remainder = elapsed;
                return Array.Empty<Spot>();
            }

            int until = checked(Ticks + count);
            Warm[] lamps = litLamps.ToArray();
            var changes = new List<Spot>();
            while (Ticks < until)
                Spread(world, inBase, lamps, new Chance(seed, step: ++Ticks), changes);
            Remainder = Math.Max(0, elapsed - (double)count * Seconds);
            return changes;
        }

        // The unchanged World is the snapshot. Only the list of claims grows during the scan.
        private static void Spread(World world, Predicate<Spot> inBase, Warm[] lamps, Chance chance, List<Spot> changes)
        {
            int first = changes.Count;
            var claimed = new HashSet<Spot>();
            var choices = new List<Spot>(48);
            for (int y = 0; y < world.Height; y++)
                for (int x = 0; x < world.Width; x++)
                {
                    Block source = world[new Spot(x, y)];
                    if (source.Sickness != Sickness.Crumble || !IsGround(source) || !chance.OneIn(Odds))
                        continue;

                    choices.Clear();
                    for (int row = y - Reach; row <= y + Reach; row++)
                        for (int column = x - Reach; column <= x + Reach; column++)
                        {
                            // The source is sick. Outside the World is Frame. Neither can be a choice.
                            var at = new Spot(column, row);
                            Block block = world[at];
                            if (block.Sickness == Sickness.None && IsGround(block) && !claimed.Contains(at)
                                && !inBase(at) && !NearLamp(at, lamps))
                                choices.Add(at);
                        }

                    if (choices.Count == 0)
                        continue;
                    Spot turn = choices[chance.Range(0, choices.Count - 1)];
                    claimed.Add(turn);
                    changes.Add(turn);
                }

            for (int i = first; i < changes.Count; i++)
            {
                Spot at = changes[i];
                world[at] = world[at].Turned(Sickness.Crumble);
            }
        }

        private static bool IsGround(Block block) =>
            block.IsSolid && !block.IsPlaced && BlockType.Of(block.Kind).IsNatural;

        private static bool NearLamp(Spot at, Warm[] lamps)
        {
            foreach (Warm lamp in lamps)
            {
                float dx = at.X + 0.5f - lamp.X, dy = at.Y + 0.5f - lamp.Y;
                if (dx * dx + dy * dy <= LampRadius * LampRadius)
                    return true;
            }
            return false;
        }
    }
}
