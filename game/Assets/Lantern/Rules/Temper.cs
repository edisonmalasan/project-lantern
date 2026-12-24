namespace Lantern.Rules
{
    /// <summary>
    /// Whether a Mob that is calm by day is cross: one for each, the Host's. A hit makes it cross with everybody. In the
    /// dark, which is the Dim and everywhere below ground, it is cross from the start.
    /// </summary>
    public sealed class Temper
    {
        // While it is cross.
        private double noWay;

        public bool IsCross { get; private set; }

        public bool IsStamping => false;

        public Temper(bool inTheDark, double stamps = 0) => IsCross = inTheDark;

        public void Hit() => Rouse();

        private void Rouse()
        {
            IsCross = true;
            noWay = 0;
        }

        /// <summary>
        /// sees: it sees a player. hasAWay: it has a way to them. Without one for so long as MobPatience says it is calm
        /// again; in the dark until it sees somebody it can get to.
        /// </summary>
        public void Passes(double seconds, bool sees, bool hasAWay, bool inTheDark)
        {
            if (IsCross)
            {
                noWay = hasAWay ? 0 : noWay + seconds;
                IsCross = noWay < MobPatience.InterestLostAfter;
            }
            else if (inTheDark && sees && hasAWay)
                Rouse();
        }
    }
}
