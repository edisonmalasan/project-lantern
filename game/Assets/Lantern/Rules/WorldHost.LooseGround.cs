using System;
using System.Collections.Generic;
using System.Linq;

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

        // The landing row that everybody was told of each piece in the air.
        private readonly Dictionary<int, int> fallsTold = new Dictionary<int, int>();

        // A piece is said before the Spots it left, and is over after those it filled: so it is on no PC gone for a moment.
        private void Tell((IReadOnlyList<Spot> Blocks, IReadOnlyCollection<Chunk> Objects) changed)
        {
            IReadOnlyDictionary<int, LooseFall> pieces = falls.Pieces;
            foreach (KeyValuePair<int, LooseFall> one in pieces)
                if (!fallsTold.TryGetValue(one.Key, out int landing) || landing != one.Value.Landing)
                {
                    fallsTold[one.Key] = one.Value.Landing;
                    TellEverybody(AboutFall(one.Key, one.Value));
                }
            foreach (Spot spot in changed.Blocks)
                TellChanged(spot, null);
            foreach (Chunk chunk in changed.Objects)
                TellObjects(chunk);
            foreach (int number in fallsTold.Keys.Where(number => !pieces.ContainsKey(number)).ToList())
            {
                fallsTold.Remove(number);
                TellEverybody(AboutFall(number, null));
            }
            foreach (int number in struckBy.Keys.Where(number => !pieces.ContainsKey(number)).ToList())
                struckBy.Remove(number);
        }

        // Whoever comes in during a fall. Their Chunks have the hole already.
        private void TellAllFalls(Guest guest)
        {
            foreach (KeyValuePair<int, LooseFall> one in falls.Pieces)
                guest.Send(AboutFall(one.Key, one.Value));
        }

        // Null: it is over.
        private static byte[] AboutFall(int number, LooseFall fall) => Messages.Write(MessageKind.LooseFall, writer =>
        {
            writer.Write(number);
            writer.Write(fall != null);
            if (fall != null)
                Messages.Write(writer, fall);
        });

        // Nobody puts anything there: a boss keeps it, or something falls through it.
        private bool IsTaken(Spot spot) => IsKept(spot) || falls.IsInTheWay(spot);
    }
}
