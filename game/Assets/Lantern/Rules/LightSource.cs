using System;

namespace Lantern.Rules
{
    /// <summary>
    /// Something that shines, from one Spot: a lamp, a Lantern Spirit, a lampcap. How far it reaches is in Blocks of
    /// open air.
    /// </summary>
    public readonly struct LightSource
    {
        public readonly Spot At;

        internal const int LampStrength = 120 + Light.Air;

        /// <summary>What is left of it at its own Spot: ten for each Block it reaches, and ten.</summary>
        internal readonly int Strength;
        public float Reach => (Strength - Light.Air) / (float)Light.Air;

        private LightSource(Spot at, int tenthsOfABlock)
        {
            At = at;
            Strength = tenthsOfABlock + Light.Air;
        }

        /// <summary>docs/sandbox/crafting-and-home.md: 12 Blocks.</summary>
        public static LightSource Lamp(Spot at) => new LightSource(at, LampStrength - Light.Air);

        /// <summary>A glowing fungus. A guess: 3 Blocks.</summary>
        public static LightSource Lampcap(Spot at) => new LightSource(at, 30);

        /// <summary>
        /// A player's own circle, which grows with their Light: from 4 Blocks with none to 8 when full. A guess.
        /// At is the Spot their middle is in.
        /// </summary>
        public static LightSource Spirit(Spot at, int light, int mostLight, bool fused = false)
        {
            if (mostLight < 1)
                throw new ArgumentOutOfRangeException(nameof(mostLight), mostLight, "A Lantern Spirit holds 1 Light or more.");
            long held = Math.Max(0, Math.Min(light, mostLight));
            int reach = 40 + (int)(40 * held / mostLight);
            return new LightSource(at, fused ? 2 * reach : reach);
        }

        /// <summary>Anything else that shines, 0 to Light.MostReach Blocks. 0 lights its own Spot and no other.</summary>
        public static LightSource Round(Spot at, int blocks) => blocks >= 0 && blocks <= Light.MostReach
            ? new LightSource(at, blocks * Light.Air)
            : throw new ArgumentOutOfRangeException(nameof(blocks), blocks, "Light reaches 0 to 32 Blocks.");
    }
}
