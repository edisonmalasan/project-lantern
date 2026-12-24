namespace Lantern.Rules
{
    /// <summary>Something that shines, from one Spot.</summary>
    public readonly struct LightSource
    {
        public readonly Spot At;

        /// <summary>What is left of it at its own Spot: ten for each Block it reaches, and ten.</summary>
        internal readonly int Strength;

        private LightSource(Spot at, int tenthsOfABlock)
        {
            At = at;
            Strength = tenthsOfABlock + Light.Air;
        }

        public static LightSource Lamp(Spot at) => new LightSource(at, 120);
    }
}
