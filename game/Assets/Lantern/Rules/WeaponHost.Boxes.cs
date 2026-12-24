namespace Lantern.Rules
{
    public sealed partial class WeaponHost
    {
        public OpenDoors Doors { get; } = new OpenDoors();
        public GrumpyBoxes Boxes { get; private set; } = new GrumpyBoxes();

        public HitRefusal PlaceBox(int player, int use, World world, Spot cell, ILampRoom room, Body seen, double now) =>
            HitRefusal.UnknownUse;
        public HitRefusal StartBox(int owner, double at, Body seen, double now) => HitRefusal.UnknownUse;
        public HitAnswer BoxHit(int enemy, double now) => default;
        public bool CheckBox(int player, Bag bag) => false;
    }
}
