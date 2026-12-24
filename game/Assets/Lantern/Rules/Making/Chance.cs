using System;

namespace Lantern.Rules
{
    /// <summary>
    /// Random numbers of our own (SplitMix64), because .NET's may differ from one version to the next. Every step of
    /// every attempt has its own row of numbers, so a changed step does not move another one.
    /// </summary>
    public sealed class Chance
    {
        private const ulong Golden = 0x9E3779B97F4A7C15;
        private ulong state;

        public Chance(ulong seed, int attempt = 0, int step = 0)
        {
            unchecked
            {
                state = seed ^ (ulong)attempt * 0x100000001B3 ^ (ulong)step * Golden;
            }
        }

        public ulong Next()
        {
            unchecked
            {
                ulong mixed = state += Golden;
                mixed = (mixed ^ mixed >> 30) * 0xBF58476D1CE4E5B9;
                mixed = (mixed ^ mixed >> 27) * 0x94D049BB133111EB;
                return mixed ^ mixed >> 31;
            }
        }

        /// <summary>A whole number from least to most, both included.</summary>
        public int Range(int least, int most)
        {
            if (most < least)
                throw new ArgumentOutOfRangeException(nameof(most), most, $"Less than {least}.");
            return (int)(least + (long)(Next() % (ulong)((long)most - least + 1)));
        }

        /// <summary>Yes, once in so many times.</summary>
        public bool OneIn(int times) => Range(1, times) == 1;
    }
}
