using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// What goes with a character from World to World: their bad luck and the spare flames they took. It is in the
    /// character's file, and a visit carries it (decision 58).
    /// </summary>
    public sealed class CharacterFinds
    {
        private const char Mark = 'H';

        // By the World's id and the Spot.
        private HashSet<(Guid, Spot)> flames = new HashSet<(Guid, Spot)>();

        public BadLuck BadLuck { get; private set; } = new BadLuck();

        public int Flames => flames.Count;

        public int Health => Finds.StartHealth + Flames * Finds.FlameHealth;

        /// <summary>
        /// True if it is theirs now: full health is larger and their health is full. False if they took this one before,
        /// or have all they can use: then it stays where it is.
        /// </summary>
        public bool TakeFlame(Guid world, Spot flame) => Flames < Finds.MostFlames && flames.Add((world, flame));

        public bool HasTaken(Guid world, Spot flame) => flames.Contains((world, flame));

        /// <summary>The spare flames they took in this World.</summary>
        internal IEnumerable<Spot> TakenIn(Guid world) => flames.Where(one => one.Item1 == world).Select(one => one.Item2);

        /// <summary>Spare flames are never taken back: those of both, each once, and ten at the most.</summary>
        internal void Join(CharacterFinds other)
        {
            foreach ((Guid world, Spot flame) in other.flames)
                TakeFlame(world, flame);
        }

        public byte[] Pack() => PackedRecord.Write(Mark, writer =>
        {
            PackedRecord.WritePart(writer, BadLuck.Pack());
            writer.Write((byte)flames.Count);
            foreach (var one in flames.OrderBy(one => one.Item1).ThenBy(one => one.Item2.Y).ThenBy(one => one.Item2.X))
                PackedRecord.Write(writer, one.Item1, one.Item2);
        });

        /// <summary>Throws InvalidDataException, and changes nothing, if the bytes are not what Pack writes.</summary>
        public void Unpack(byte[] packed) => (BadLuck, flames) = PackedRecord.Read(packed, Mark, reader =>
        {
            var counts = new BadLuck();
            counts.Unpack(PackedRecord.ReadPart(reader));
            int many = reader.ReadByte();
            if (many > Finds.MostFlames)
                throw new InvalidDataException($"Nobody uses {many} spare flames.");
            var taken = new HashSet<(Guid, Spot)>();
            for (; many > 0; many--)
                if (!taken.Add(PackedRecord.ReadPlace(reader)))
                    throw new InvalidDataException("A spare flame is taken twice.");
            return (counts, taken);
        });
    }
}
