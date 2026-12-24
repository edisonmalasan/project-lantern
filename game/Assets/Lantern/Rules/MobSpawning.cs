using System.Collections.Generic;

namespace Lantern.Rules
{
    public enum MobPlace { LitSurface, DimOrUnderground, Deep }

    public readonly struct PlayerThere
    {
        public readonly Body Body;
        public readonly MobPlace Place;
        public readonly bool HasStoodStill;

        public PlayerThere(Body body, MobPlace place, bool hasStoodStill = false)
        {
            Body = body;
            Place = place;
            HasStoodStill = hasStoodStill;
        }
    }

    public static class MobSpawning
    {
        public static int MostNear(MobPlace place, int friends) => 0;

        public static bool MayAppear(World world, Mob mob, Spot at, IReadOnlyList<PlayerThere> players,
            IEnumerable<Body> mobs, IEnumerable<Spot> lamps) => false;

        public static bool MayComeAt(World world, Body mob, IReadOnlyList<PlayerThere> players, IEnumerable<Body> mobs,
            IEnumerable<Spot> lamps) => false;
    }
}
