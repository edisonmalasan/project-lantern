using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// What each character has found in one World: their own contents of every found chest they opened, and the heaps,
    /// beds and Street Lamps they took from. It is in the World's file, saved with the World and with the bags the
    /// World keeps for visitors, so that a thing is never in a chest and in a bag after a crash. Only the Host asks.
    /// </summary>
    public sealed class WorldFinds
    {
        private const char Mark = 'F';

        private Dictionary<(Guid, Spot), Chest> chests = new Dictionary<(Guid, Spot), Chest>();
        private HashSet<(Guid, Spot)> taken = new HashSet<(Guid, Spot)>();

        public bool HasOpened(Guid character, Spot chest) => chests.ContainsKey((character, chest));

        /// <summary>
        /// This character's own contents of the found chest there: rolled the first time, and after that what they left
        /// in it. The coins are handed over that first time only.
        /// </summary>
        public Chest Open(Guid character, Spot chest, Func<Loot> roll, out int coins)
        {
            coins = 0;
            if (chests.TryGetValue((character, chest), out Chest found))
                return found;
            if (roll == null)
                throw new ArgumentNullException(nameof(roll));
            Loot loot = roll();
            found = new Chest();
            for (int place = 0; place < loot.Things.Count; place++)
                found.Put(place, loot.Things[place]);
            coins = loot.Coins;
            chests.Add((character, chest), found);
            return found;
        }

        /// <summary>Whether such a thing still lies in one of their found chests. They have it, so to say.</summary>
        public bool Holds(Guid character, ItemKind kind) => chests.Any(one => one.Key.Item1 == character
            && Enumerable.Range(0, Chest.Places).Any(place => one.Value[place].Thing?.Kind == kind));

        /// <summary>What is there for each player (ObjectType.IsForEach): true the first time for each character.</summary>
        public bool TakeOnce(Guid character, Spot find) => taken.Add((character, find));

        public bool HasTaken(Guid character, Spot find) => taken.Contains((character, find));

        /// <summary>All that this character took once.</summary>
        internal IEnumerable<Spot> TakenBy(Guid character) => taken.Where(one => one.Item1 == character).Select(one => one.Item2);

        /// <summary>Whether everything was found at a Spot of this World.</summary>
        internal bool AreIn(World world) => chests.Keys.Concat(taken).All(one => world.Contains(one.Item2));

        public byte[] Pack() => PackedRecord.Write(Mark, writer =>
        {
            writer.Write(chests.Count);
            foreach (var one in Ordered(chests.Keys))
            {
                PackedRecord.Write(writer, one.Item1, one.Item2);
                PackedRecord.WritePart(writer, PackedChest.Write(chests[one]));
            }
            writer.Write(taken.Count);
            foreach (var one in Ordered(taken))
                PackedRecord.Write(writer, one.Item1, one.Item2);
        });

        /// <summary>Throws InvalidDataException, and changes nothing, if the bytes are not what Pack writes.</summary>
        public void Unpack(byte[] packed) => (chests, taken) = PackedRecord.Read(packed, Mark, reader =>
        {
            var opened = new Dictionary<(Guid, Spot), Chest>();
            for (int left = PackedRecord.ReadCount(reader); left > 0; left--)
            {
                (Guid, Spot) place = PackedRecord.ReadPlace(reader);
                // Add throws if a chest is there twice.
                opened.Add(place, PackedChest.Read(PackedRecord.ReadPart(reader)));
            }
            var once = new HashSet<(Guid, Spot)>();
            for (int left = PackedRecord.ReadCount(reader); left > 0; left--)
                if (!once.Add(PackedRecord.ReadPlace(reader)))
                    throw new InvalidDataException("A find is taken twice.");
            return (opened, once);
        });

        // Always written in the same order.
        private static IEnumerable<(Guid, Spot)> Ordered(IEnumerable<(Guid, Spot)> places) =>
            places.OrderBy(one => one.Item1).ThenBy(one => one.Item2.Y).ThenBy(one => one.Item2.X);
    }
}
