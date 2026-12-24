using System.Collections.Generic;

namespace Lantern.Rules
{
    public static class PipeMouths
    {
        public static bool IsShut(World world, Spot mouth) => false;
        public static Spot? Choose(World world, IEnumerable<Spot> group, Body player, float within, Spot? last) => null;
        public static float SecondsBetween(Spot from, Spot to, float speed) => 0;
    }
}
