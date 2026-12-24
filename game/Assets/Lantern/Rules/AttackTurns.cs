namespace Lantern.Rules
{
    public sealed class AttackTurns
    {
        public bool TryTake(int mob, int player) => false;
        public void Give(int mob) { }
        public void Forget(int player) { }
        public bool Has(int mob) => false;
    }
}
