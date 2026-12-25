using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    // What is warm for Nine Breaths, and what its burst does to it.
    public sealed partial class WorldHost
    {
        /// <summary>All lit lamps of the World: those that were put down, the World's own, the planted and the hung ones.</summary>
        public IEnumerable<Warm> WarmLamps =>
            objects.LitLamps.Select(it => Warm.Lamp(it.Spot.X + it.Type.Width / 2f, it.Spot.Y + it.Height / 2f, it.IsOfTheWorld ? it.Spot : (Spot?)null))
                .Concat(Weapons.Lamps.All.Select(lamp => Warm.Lamp(lamp.Foot.X + 0.5f, lamp.Foot.Y + StreetLamp.Spots / 2f)))
                .Concat(Weapons.HungLamps.All.Select(lamp => Warm.Lamp(lamp.X, lamp.Y)));

        /// <summary>
        /// This burst has just come up. A lamp in it that somebody put down lies there as a thing, and a planted or hung one is
        /// back in its player's hand. Gives those of the World, which stay: for NineBreaths.LeavesAlone.
        /// </summary>
        public IReadOnlyList<Spot> BurstsAtLamps(Burst burst)
        {
            WorldObject[] hit = objects.LitLamps.Where(it => it.Spots.Any(burst.Covers)).ToArray();
            foreach (WorldObject it in hit.Where(it => !it.IsOfTheWorld))
            {
                objects.Fall(it, loose);
                TellObjects(Chunk.Of(it.Spot));
            }
            foreach (PlantedLamp lamp in Weapons.Lamps.All.ToArray())
                if (Enumerable.Range(0, StreetLamp.Spots).Any(up => burst.Covers(new Spot(lamp.Foot.X, lamp.Foot.Y + up))))
                    Weapons.Lamps.Remove(lamp.Player);
            foreach (HungLamp lamp in Weapons.HungLamps.All.ToArray())
                if (burst.Covers(InTheWorld(lamp.X, lamp.Y)))
                    Weapons.HungLamps.Remove(lamp.Player);
            TellLoose();
            TellWhatStands();
            TellPorchLights();
            return hit.Where(it => it.IsOfTheWorld).Select(it => it.Spot).ToArray();
        }
    }
}
