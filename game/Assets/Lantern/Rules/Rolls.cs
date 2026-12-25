using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// Every chance in the game is decided here, with the Luck of the player it is for. Only the Host rolls, once for
    /// each player. The rules are in docs/sandbox/gear-and-growing.md, section 1.
    /// </summary>
    public sealed class Rolls
    {
        public const int WorstLuck = -20, BestLuck = 50;

        /// <summary>The rarest chance that can be written down is 1 in this.</summary>
        private const int LargestOdds = int.MaxValue / 100;

        private readonly Func<int, int> draw;

        /// <summary>
        /// Draws come from this function: given n, a whole number from 0 to n - 1. In the game that is Next of a
        /// System.Random; a test hands in its own numbers.
        /// </summary>
        public Rolls(Func<int, int> draw) => this.draw = draw ?? throw new ArgumentNullException(nameof(draw));

        /// <summary>One of n, for what no Luck changes: a whole number from 0 to n - 1.</summary>
        internal int Pick(int n) => draw(n);

        /// <summary>A player's Luck: the sum of all that gives or takes some, from -20 to 50.</summary>
        public static int Luck(params int[] sources) => (int)Math.Max(WorstLuck, Math.Min(BestLuck, sources.Sum(source => (long)source)));

        /// <summary>
        /// Whether something with a chance of a in b happens. Each point of Luck makes the chance a hundredth larger
        /// than it was. After so many misses in a row that twice the odds are reached, it is certain, whatever the
        /// Luck; leave misses out where nobody counts them.
        /// </summary>
        public bool Happens(int a, int b, int luck, int misses = 0)
        {
            if (b < 1 || b > LargestOdds)
                throw new ArgumentOutOfRangeException(nameof(b), b, $"A chance is something in 1 to {LargestOdds}.");
            if (a < 0)
                throw new ArgumentOutOfRangeException(nameof(a), a, "A chance is never below 0.");
            if (misses < 0)
                throw new ArgumentOutOfRangeException(nameof(misses), misses, "Nobody misses less than never.");
            if (a == 0)
                return false;
            if (a >= b || (misses + 1L) * a >= 2L * b)
                return true;
            return draw(100 * b) < (long)a * (100 + Luck(luck));
        }

        /// <summary>Which of these, each as often as its weight says. Luck does not choose.</summary>
        public int OneOf(IReadOnlyList<int> weights)
        {
            if (weights == null)
                throw new ArgumentNullException(nameof(weights));
            int all = 0;
            foreach (int weight in weights)
                all = checked(all + (weight >= 0 ? weight : throw new ArgumentOutOfRangeException(nameof(weights), weight, "A weight is never below 0.")));
            if (all == 0)
                throw new ArgumentException("There is nothing to choose from.", nameof(weights));
            int at = draw(all), which = 0;
            while (at >= weights[which])
                at -= weights[which++];
            return which;
        }

        /// <summary>
        /// How many, from least to most. Good Luck sometimes draws again and keeps the higher, bad Luck the lower.
        /// </summary>
        public int HowMany(int least, int most, int luck)
        {
            if (most < least)
                throw new ArgumentOutOfRangeException(nameof(most), most, $"At least {least}.");
            if ((long)most - least >= int.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(most), most, $"Too far from {least} to draw.");
            if (most == least)
                return least;
            luck = Luck(luck);
            int first = least + draw(most - least + 1);
            if (luck == 0 || !Happens(Math.Abs(luck), 100, 0))
                return first;
            int second = least + draw(most - least + 1);
            return luck > 0 ? Math.Max(first, second) : Math.Min(first, second);
        }
    }
}
