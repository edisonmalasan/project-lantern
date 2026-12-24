namespace Lantern.Rules
{
    public sealed class Swing
    {
        public Swing(SwingShape shape, Body mob, Body player) { }
        public bool IsToRight => false;
        public bool IsOver => false;
        public bool Covers(Body body) => false;
        public bool TryHit(int player, Body body) => false;
        public void Passes(double seconds) { }
    }
}
