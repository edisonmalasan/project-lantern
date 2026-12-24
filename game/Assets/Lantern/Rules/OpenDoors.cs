namespace Lantern.Rules
{
    public sealed class OpenDoors
    {
        public const int Knocks = 3;
        public const double Within = 1.0, Open = 3.0, BossOpen = 1.5, Again = 5.0;

        public bool Knock(int target, bool boss, double struck, double now) => false;
        public bool TryOpen(int target, bool boss, double now) => false;
        public bool IsOpen(int target, double now) => false;
        public int Raised(int target, int damage, double now) => damage;
        public void Gone(int target) { }
        public void Clear() { }
    }
}
