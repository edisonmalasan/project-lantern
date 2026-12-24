using System.Collections.Generic;

namespace Lantern.Rules
{
    public sealed class SpawnClock
    {
        public bool Passes(double seconds, int player, IReadOnlyList<PlayerThere> players, IEnumerable<Body> mobs) => false;
        public void FoundNoPlace() { }
    }
}
