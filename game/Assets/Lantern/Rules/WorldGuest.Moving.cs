namespace Lantern.Rules
{
    // Not written yet: the tests come first.
    public sealed partial class WorldGuest
    {
        public bool IsMoving(int bagPlace) => false;
        public bool IsMoving(Spot chest, int place) => false;
        public bool IsPickingUp(int id) => false;
        public bool IsMaking(int recipe) => false;
    }
}
