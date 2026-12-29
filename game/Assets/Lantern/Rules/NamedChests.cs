using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// The chest that a map letter of the Lost Postman has named to each character in one World (#96), at most one. It is in
    /// the World's file, saved with the bags that the World keeps, so that no letter is gone without a name. Only the Host
    /// has this; a PC knows its own: WorldGuest.NamedChest.
    /// </summary>
    public sealed class NamedChests
    {
        private const char Mark = 'C';

        private Dictionary<Guid, Spot> named = new Dictionary<Guid, Spot>();

        /// <summary>Null if none is named to them.</summary>
        public Spot? Of(Guid character) => named.TryGetValue(character, out Spot chest) ? chest : (Spot?)null;

        /// <summary>
        /// The chest of the World maker that a letter read there would name: the nearest in a straight line that they have not
        /// opened. Null if none is left.
        /// </summary>
        public static Spot? Nearest(WorldObjects objects, WorldFinds finds, Guid character, float x, float y)
        {
            Spot[] left = objects.All.Where(it => IsOne(it) && !finds.HasOpened(character, it.Spot)).Select(it => it.Spot).ToArray();
            // Of two that are as far, always the same one.
            return left.Length == 0 ? (Spot?)null : left.OrderBy(Away).ThenBy(spot => spot.Y).ThenBy(spot => spot.X).First();

            double Away(Spot spot)
            {
                double across = spot.X + 0.5 - x, up = spot.Y + 0.5 - y;
                return across * across + up * up;
            }
        }

        internal void Name(Guid character, Spot chest) => named.Add(character, chest);

        /// <summary>They opened that chest, however they found it. True if it was the named one: now none is.</summary>
        internal bool Opened(Guid character, Spot chest) => Of(character) == chest && named.Remove(character);

        /// <summary>Whether every name is that of a chest of the World maker.</summary>
        internal bool AreAmong(WorldObjects objects) => named.Values.All(spot => objects[spot] is WorldObject it && IsOne(it));

        private static bool IsOne(WorldObject it) => it.IsOfTheWorld && it.Kind == ObjectKind.Chest;

        /// <summary>A PackedRecord with the letter C: how many, and for each, ordered by the character's id, the id and the Spot.</summary>
        public byte[] Pack() => PackedRecord.Write(Mark, writer =>
        {
            writer.Write(named.Count);
            foreach (KeyValuePair<Guid, Spot> one in named.OrderBy(one => one.Key))
                PackedRecord.Write(writer, one.Key, one.Value);
        });

        /// <summary>Throws InvalidDataException, and changes nothing, if the bytes are not what Pack writes.</summary>
        public void Unpack(byte[] packed) => named = PackedRecord.Read(packed, Mark, reader =>
        {
            var read = new Dictionary<Guid, Spot>();
            for (int left = PackedRecord.ReadCount(reader); left > 0; left--)
            {
                (Guid character, Spot chest) = PackedRecord.ReadPlace(reader);
                // Add throws if somebody is there twice.
                read.Add(character, chest);
            }
            return read;
        });
    }
}
