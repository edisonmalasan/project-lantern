using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// The lit lamps and beds that each character touched in one World, the newest first: where they wake after falling.
    /// It is in the World's file. Whether a lamp still stands is asked only when somebody wakes, so one that comes back
    /// counts again. Only the Host has this.
    /// </summary>
    public sealed class LastLamps
    {
        /// <summary>For each character. The oldest is forgotten first.</summary>
        public const int Most = 16;

        private const char Mark = 'W';

        private Dictionary<Guid, List<Spot>> touched = new Dictionary<Guid, List<Spot>>();

        /// <summary>Whether one can wake there: a lamp that is lit, or a bed of a player's.</summary>
        public static bool Counts(World world, WorldObject it) => it.Kind switch
        {
            ObjectKind.Bed => true,
            // A mushroom, not a lamp.
            ObjectKind.Lampcap => false,
            // One wakes at the lamp by his door.
            ObjectKind.MemoryLamp => false,
            // A Street Lamp shines only once it is dug out.
            _ => it.Type.Shines > 0 && world[it.Spot].Kind == BlockKind.None
        };

        /// <summary>They touched it: it is the first they wake at from now on. False if it is no lit lamp and no bed.</summary>
        public bool Touch(Guid character, World world, WorldObject it)
        {
            if (!Counts(world, it))
                return false;
            if (!touched.TryGetValue(character, out List<Spot> lamps))
                touched.Add(character, lamps = new List<Spot>());
            lamps.Remove(it.Spot);
            lamps.Insert(0, it.Spot);
            if (lamps.Count > Most)
                lamps.RemoveAt(Most);
            return true;
        }

        /// <summary>The newest first. Some may be gone.</summary>
        public IReadOnlyList<Spot> Of(Guid character) =>
            touched.TryGetValue(character, out List<Spot> lamps) ? lamps : (IReadOnlyList<Spot>)Array.Empty<Spot>();

        /// <summary>Whether everything was touched at a Spot of this World.</summary>
        internal bool AreIn(World world) => touched.Values.All(lamps => lamps.All(world.Contains));

        /// <summary>
        /// A PackedRecord with the letter W: how many characters, and for each, ordered by their id, the id, how many lamps
        /// and the Spot of each, the newest first.
        /// </summary>
        public byte[] Pack() => PackedRecord.Write(Mark, writer =>
        {
            writer.Write(touched.Count);
            foreach (Guid character in touched.Keys.OrderBy(id => id))
            {
                writer.Write(character.ToByteArray());
                writer.Write((byte)touched[character].Count);
                foreach (Spot spot in touched[character])
                {
                    writer.Write(spot.X);
                    writer.Write(spot.Y);
                }
            }
        });

        /// <summary>Throws InvalidDataException, and changes nothing, if the bytes are not what Pack writes.</summary>
        public void Unpack(byte[] packed) => touched = PackedRecord.Read(packed, Mark, reader =>
        {
            var read = new Dictionary<Guid, List<Spot>>();
            Guid? last = null;
            for (int left = PackedRecord.ReadCount(reader); left > 0; left--)
            {
                var character = new Guid(reader.ReadBytes(16));
                if (last != null && character.CompareTo(last.Value) <= 0)
                    throw new InvalidDataException($"{character} is there twice or not in order.");
                last = character;
                int count = reader.ReadByte();
                if (count < 1 || count > Most)
                    throw new InvalidDataException($"Nobody remembers {count} lamps.");
                var lamps = new List<Spot>();
                while (lamps.Count < count)
                {
                    var spot = new Spot(reader.ReadInt32(), reader.ReadInt32());
                    if (lamps.Contains(spot))
                        throw new InvalidDataException($"{character} touched the lamp at {spot} last, and before that too.");
                    lamps.Add(spot);
                }
                read.Add(character, lamps);
            }
            return read;
        });
    }
}
