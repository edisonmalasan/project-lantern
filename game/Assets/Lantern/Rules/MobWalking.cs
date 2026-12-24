namespace Lantern.Rules
{
    public readonly struct MobWay
    {
        public readonly bool Reaches;
        public readonly Spot Next;

        public MobWay(bool reaches, Spot next)
        {
            Reaches = reaches;
            Next = next;
        }
    }

    public static class MobWalking
    {
        public static bool CanStand(World world, Mob mob, Spot at)
        {
            for (int x = 0; x < mob.Columns; x++)
                for (int y = 0; y < mob.Rows; y++)
                    if (world[new Spot(at.X + x, at.Y + y)].IsSolid)
                        return false;
            for (int x = 0; x < mob.Columns; x++)
                if (world[new Spot(at.X + x, at.Y - 1)].CarriesFeet)
                    return true;
            return false;
        }

        public static Spot PlaceOf(Mob mob, Body body) => default;
        public static MobWay Way(World world, Mob mob, Spot from, Body player) => default;
    }
}
