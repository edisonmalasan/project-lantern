namespace Lantern.Rules
{
    /// <summary>
    /// Whether a Mob that is calm by day is cross: one for each, the Host's. A hit makes it cross with everybody. In the
    /// dark, which is the Dim and everywhere below ground, it is cross from the start. One that stamps (Mob.StampsFor)
    /// is also cross with whoever it still sees when it has stamped.
    /// </summary>
    public sealed class Temper
    {
        // While it is cross.
        private double noWay;
        // How long it stamps before it is cross (Mob.StampsFor), and how long it has.
        private readonly double stamps;
        private double stamped;

        public bool IsCross { get; private set; }

        /// <summary>It has seen somebody, and will be cross if it still does when it has stamped.</summary>
        public bool IsStamping { get; private set; }

        public Temper(bool inTheDark, double stamps = 0)
        {
            IsCross = inTheDark;
            this.stamps = stamps;
        }

        public void Hit() => Rouse();

        private void Rouse()
        {
            IsCross = true;
            IsStamping = false;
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
            else if (inTheDark)
            {
                // Nothing stamps in the dark, also one that had begun by day.
                IsStamping = false;
                if (sees && hasAWay)
                    Rouse();
            }
            else if (stamps > 0)
                Stamp(seconds, sees);
        }

        private void Stamp(double seconds, bool sees)
        {
            if (!IsStamping)
            {
                IsStamping = sees;
                stamped = 0;
            }
            else if ((stamped += seconds) >= stamps)
            {
                IsStamping = false;
                if (sees)
                    Rouse();
            }
        }
    }
}
