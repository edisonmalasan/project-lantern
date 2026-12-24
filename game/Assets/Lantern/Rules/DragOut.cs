namespace Lantern.Rules
{
    /// <summary>
    /// What a thread does to a Mob that digs, one for each, the Host's: a tap drags it out, and on the Chimney Mole a
    /// hold keeps it up for a while. docs/sandbox/mob-numbers.md, "The thread on a Mob".
    /// </summary>
    public sealed class DragOut
    {
        /// <summary>So long one that was dragged out lies there, and can neither dig nor attack.</summary>
        public const double LiesFor = 3;

        private readonly double keptUpFor;
        private double lies, kept;
        private bool wasDragged, hasBurst;

        public DragOut(Mob digger) => keptUpFor = digger.KeptUpFor;

        public bool IsLying => lies > 0;

        /// <summary>
        /// A tap has taken it. True if that drags it out, only once until it has burst again: then stop its attack, and
        /// if it was in the ground it comes up (SiltDiver.ComesUpAt) without a burst.
        /// </summary>
        public bool Tapped()
        {
            if (wasDragged)
                return false;
            wasDragged = true;
            // It lies instead of being kept up.
            hasBurst = false;
            lies = LiesFor;
            return true;
        }

        public void Burst()
        {
            wasDragged = false;
            hasBurst = true;
            kept = 0;
        }

        public void Passes(double seconds) => lies -= seconds;

        /// <summary>
        /// Its rest after a burst is over: call it in every step until it dives. True while the thread on it keeps it up.
        /// </summary>
        public bool KeptUp(double seconds, bool isHeld)
        {
            if (!hasBurst || !isHeld)
                return false;
            kept += seconds;
            return kept < keptUpFor;
        }
    }
}
