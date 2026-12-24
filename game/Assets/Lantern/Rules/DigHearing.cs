namespace Lantern.Rules
{
    /// <summary>What one Silt Diver hears: the last Block dug near it, for a while.</summary>
    public sealed class DigHearing
    {
        public const double LastsFor = 8;

        private Spot dug;
        private double left;

        /// <summary>Where it swims to for what it heard, or null.</summary>
        public Spot? Following => left > 0 ? dug : (Spot?)null;

        /// <summary>Somebody dug here, and the Diver was there.</summary>
        public void Dug(Spot at, Body diver)
        {
            if (!diver.IsWithin(SiltDiver.DiggingHeard, at.X + 0.5f, at.Y + 0.5f))
                return;
            dug = at;
            left = LastsFor;
        }

        public void Passes(double seconds) => left -= seconds;
    }
}
