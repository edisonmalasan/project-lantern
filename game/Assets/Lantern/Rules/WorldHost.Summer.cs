using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    // What becomes of a Summer Beetle: its case opens for whoever held still, or somebody hits it.
    public sealed partial class WorldHost
    {
        /// <summary>Every standing player within this of an open case takes a summer gem out of it.</summary>
        public const float CaseFar = 10;

        /// <summary>How much glass is left of one that was hit, for all together.</summary>
        public const int CaseGlass = 3;

        /// <summary>SummerBeetle.Melts says which. Nothing comes out of clear ice, and what a player had put on it falls.</summary>
        public void Melt(IEnumerable<Spot> spots)
        {
            foreach (Spot spot in spots.Where(one => world[one].Kind == BlockKind.ClearIce).ToList())
            {
                if (objects[new Spot(spot.X, spot.Y + 1)]?.Kind is ObjectKind.Crumb or ObjectKind.Peg)
                    continue;
                world[spot] = world[spot].Dug();
                Chunk[] letGo = objects.LetGo(spot, loose).Select(drop => Chunk.Of(drop.Spot)).Distinct().ToArray();
                Tell((new[] { spot }, letGo));
            }
        }

        /// <summary>SummerBeetle.Passes says that its case is open. With that it is gone.</summary>
        public void CaseOpens(int mob)
        {
            MobState it = MobsThere[mob];
            MobBeaten(mob, guests.Where(one => one.Value.Stands && one.Value.Seen is Body seen && seen.IsWithin(CaseFar, it.X, it.Y))
                .Select(one => one.Key).ToArray(), Rolls, Luck);
        }

        private void SummerGoesOut(int mob)
        {
            MobState it = MobsThere[mob];
            loose.Add(new Stack(ItemKind.Glass, CaseGlass), InTheWorld(it.X, it.Y));
            Remove(mob, MobEnd.Beaten);
        }
    }
}
