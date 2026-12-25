using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    public sealed partial class WorldHost
    {
        public IReadOnlyList<int> TryTracks(IReadOnlyList<Spot> places, IReadOnlyList<PlayerThere> players,
            IEnumerable<Spot> lamps) => Array.Empty<int>();
    }
}
