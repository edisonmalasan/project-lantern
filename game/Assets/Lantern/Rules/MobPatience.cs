namespace Lantern.Rules
{
    /// <summary>How long the Host's one Mob has been off every screen, and without a way to whom it wants.</summary>
    public sealed class MobPatience
    {
        /// <summary>In seconds.</summary>
        public const double TakenAwayAfter = 30, InterestLostAfter = 8;

        private double offScreen, noWay;

        public bool IsToBeTakenAway => offScreen >= TakenAwayAfter;
        /// <summary>It goes back to its job.</summary>
        public bool HasLostInterest => noWay >= InterestLostAfter;

        public void Passes(double seconds, bool onAScreen, bool hasAWay)
        {
            offScreen = onAScreen ? 0 : offScreen + seconds;
            noWay = hasAWay ? 0 : noWay + seconds;
        }
    }

    /// <summary>Whether one player has stood still so long that nothing new comes to them.</summary>
    public sealed class StillWatch
    {
        public const double StillAfter = 120;

        /// <summary>Who has not gone further than this has stood still. In no sheet: a proposal, asked on #48.</summary>
        public const float StillWithin = 2;

        // Where they stopped.
        private float x, y;
        private double still;
        private bool looked;

        public bool HasStoodStill => still >= StillAfter;

        /// <summary>So many seconds have passed, and the player's middle is now here.</summary>
        public void Passes(double seconds, float nowX, float nowY)
        {
            if (looked && (nowX - x) * (nowX - x) + (nowY - y) * (nowY - y) <= StillWithin * StillWithin)
            {
                still += seconds;
                return;
            }
            looked = true;
            x = nowX;
            y = nowY;
            still = 0;
        }
    }
}
