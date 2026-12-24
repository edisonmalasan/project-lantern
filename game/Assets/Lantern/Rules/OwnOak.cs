namespace Lantern.Rules
{
    /// <summary>The oak on one Hill Ram's back: WorldHost.ShakeOak puts what falls into the World.</summary>
    public sealed class OwnOak
    {
        public const int LeastAcorns = 2, MostAcorns = 4;

        /// <summary>So many times acorns fall, and then it has none left.</summary>
        public const int Times = 2;

        private int shaken;

        /// <summary>The ram has run into something solid: how many acorns fall.</summary>
        public int Shake(Rolls rolls)
        {
            if (shaken == Times)
                return 0;
            shaken++;
            return rolls.HowMany(LeastAcorns, MostAcorns, 0);
        }
    }
}
