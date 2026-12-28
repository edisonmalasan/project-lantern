using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// The bed in which each character rested last in one World. It is in the World's file. Touching a bed only changes
    /// LastLamps. Whether the bed still stands is asked only when somebody goes home, so one that is put back counts
    /// again. Only the Host has this.
    /// </summary>
    public sealed class OwnBeds
    {
        private const char Mark = 'Z';

        private Dictionary<Guid, Spot> beds = new Dictionary<Guid, Spot>();

        /// <summary>
        /// The bed that this body reaches into, either half will do; of two the nearer. Null if there is none. An old bed
        /// for springs is none.
        /// </summary>
        public static WorldObject At(WorldObjects objects, Body body)
        {
            float left = body.X - body.Width / 2f, bottom = body.Y - body.Height / 2f;
            WorldObject nearest = null;
            for (int y = (int)Math.Floor(bottom); y < bottom + body.Height; y++)
                for (int x = (int)Math.Floor(left); x < left + body.Width; x++)
                    if (objects[new Spot(x, y)] is WorldObject it && IsIn(it, body) && (nearest == null || Away(it) < Away(nearest)))
                        nearest = it;
            return nearest;

            float Away(WorldObject bed) => Math.Abs(bed.Spot.X + bed.Type.Width / 2f - body.X);
        }

        /// <summary>Whether this is a bed for sleeping in, and that body reaches into it.</summary>
        public static bool IsIn(WorldObject it, Body body) => it != null && it.Kind == ObjectKind.Bed
            && body.Overlaps(it.Spot.X, it.Spot.Y, it.Spot.X + it.Type.Width, it.Spot.Y + it.Type.Height);

        /// <summary>The lower left Spot of their bed, or null if they never rested here. The bed may be gone.</summary>
        public Spot? Of(Guid character) => beds.TryGetValue(character, out Spot bed) ? bed : (Spot?)null;

        /// <summary>They rested in it: it is theirs from now on, and the one before is not. False if it was already.</summary>
        internal bool Rest(Guid character, WorldObject bed)
        {
            if (Of(character) is Spot before && before == bed.Spot)
                return false;
            beds[character] = bed.Spot;
            return true;
        }

        /// <summary>Whether everybody rested at a Spot of this World.</summary>
        internal bool AreIn(World world) => beds.Values.All(world.Contains);

        /// <summary>
        /// A PackedRecord with the letter Z: how many characters, and for each, ordered by their id, the id and the Spot.
        /// </summary>
        public byte[] Pack() => PackedRecord.Write(Mark, writer =>
        {
            writer.Write(beds.Count);
            foreach (Guid character in beds.Keys.OrderBy(id => id))
                PackedRecord.Write(writer, character, beds[character]);
        });

        /// <summary>Throws InvalidDataException, and changes nothing, if the bytes are not what Pack writes.</summary>
        public void Unpack(byte[] packed) => beds = PackedRecord.Read(packed, Mark, reader =>
        {
            var read = new Dictionary<Guid, Spot>();
            Guid? last = null;
            for (int left = PackedRecord.ReadCount(reader); left > 0; left--)
            {
                (Guid character, Spot bed) = PackedRecord.ReadPlace(reader);
                if (last != null && character.CompareTo(last.Value) <= 0)
                    throw new InvalidDataException($"{character} is there twice or not in order.");
                last = character;
                read.Add(character, bed);
            }
            return read;
        });
    }
}
