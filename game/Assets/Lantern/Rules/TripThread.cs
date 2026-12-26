namespace Lantern.Rules
{
    /// <summary>The Trip thread (docs/sandbox/step-3-numbers.md, 3C).</summary>
    public static class TripThread
    {
        public const int Longest = 16;
        public const double ResetsFor = 1;

        public static bool MayStretch(Spot from, Spot to) => false;

        public static bool Crosses(Spot from, Spot to, Body was, Body now) => false;
    }
}
