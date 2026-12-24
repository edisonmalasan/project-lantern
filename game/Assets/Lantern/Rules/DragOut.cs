namespace Lantern.Rules
{
    public sealed class DragOut
    {
        public const double LiesFor = 0;
        public DragOut(Mob digger) { }
        public bool IsLying => false;
        public bool Tapped() => false;
        public void Burst() { }
        public void Passes(double seconds) { }
        public bool KeptUp(double seconds, bool isHeld) => false;
    }
}
