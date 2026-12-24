namespace Lantern.Rules
{
    /// <summary>How a floating Mob gets about: anywhere its body fits, over gaps and up shafts too.</summary>
    public static class MobFloating
    {
        public static bool HasRoom(World world, Mob mob, Spot at) => MobWalking.HasRoom(world, mob, at);

        /// <summary>
        /// Its next step to the place nearest to (x, y), or to the first that is no further from it than keepOff: where
        /// it is when it goes nowhere.
        /// </summary>
        public static Spot Way(World world, Mob mob, Spot from, float x, float y, float keepOff = 0) =>
            FreeWay.Towards(from, to => HasRoom(world, mob, to), to =>
            {
                Body there = mob.BodyAt(to);
                return (there.X - x) * (there.X - x) + (there.Y - y) * (there.Y - y);
            }, keepOff * keepOff);
    }
}
