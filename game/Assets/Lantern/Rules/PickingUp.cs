namespace Lantern.Rules
{
    public sealed class PickingUp
    {
        public PickingUp(WorldGuest guest, SavedCharacter character) { }

        public Refusal Step(double seconds, Body player) => Refusal.None;
    }
}
