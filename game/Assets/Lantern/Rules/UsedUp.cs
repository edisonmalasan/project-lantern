namespace Lantern.Rules
{
    // A stand-in: the tests come first (#77).
    public static class UsedUp
    {
        public static int HealsPercent(ItemKind kind) => 0;
        public static bool Is(ItemKind kind) => false;
        public static int? BestHealing(Bag bag) => null;
    }

    public sealed partial class WorldGuest
    {
        public Refusal UseUp(int bagPlace, Body player) => Refusal.Changed;
    }
}
