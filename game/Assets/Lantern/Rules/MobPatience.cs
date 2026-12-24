namespace Lantern.Rules
{
    public sealed class MobPatience
    {
        public bool IsToBeTakenAway => false;
        public bool HasLostInterest => false;
        public void Passes(double seconds, bool onAScreen, bool hasAWay) { }
    }

    public sealed class StillWatch
    {
        public bool HasStoodStill => false;
        public void Passes(double seconds, float nowX, float nowY) { }
    }
}
