using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    // Sand and rubble fall when they are undercut: ticket-lands-maker.md, ticket 2d.
    public sealed partial class WorldHost
    {
        private readonly LooseFalls falls;

        /// <summary>
        /// All loose ground that falls, or is about to, is down at once. Before every save of the World, or what is in the air
        /// would be in no file. At the last one after GroundGoesBackNow.
        /// </summary>
        public void LooseGroundLandsNow() => Tell(falls.LandNow(clock));

        private void Tell((IReadOnlyList<Spot> Blocks, IReadOnlyCollection<Chunk> Objects) changed)
        {
            foreach (Spot spot in changed.Blocks)
                TellChanged(spot, null);
            foreach (Chunk chunk in changed.Objects)
                TellObjects(chunk);
        }

        // Nobody puts anything there: a boss keeps it, or something falls through it.
        private bool IsTaken(Spot spot) => IsKept(spot) || falls.IsInTheWay(spot);
    }
}
