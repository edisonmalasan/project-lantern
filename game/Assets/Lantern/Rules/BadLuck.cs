using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// One character's misses in a row, for every chance whose bad luck has an end. It goes with the character into
    /// every World, so it belongs in the character's file.
    /// </summary>
    public sealed class BadLuck
    {
        private const byte Mark = (byte)'M', Version = 1;
        private const int CheckBytes = 4;

        private Dictionary<Counter, int> misses = new Dictionary<Counter, int>();

        public int Misses(Counter counter) => misses.TryGetValue(counter, out int missed) ? missed : 0;

        /// <summary>
        /// Whether it comes this time. With a counter the miss is counted, or the count starts again; at the odds' sure
        /// try it comes without a draw.
        /// </summary>
        public bool Happens(Odds odds, Counter? counter, Rolls rolls, int luck)
        {
            if (rolls == null)
                throw new ArgumentNullException(nameof(rolls));
            int missed = counter is { } key ? Misses(key) : 0;
            bool yes = odds.SureAt > 0 && missed + 1 >= odds.SureAt || rolls.Happens(odds.A, odds.B, luck);
            if (counter is { } counted)
            {
                if (yes)
                    misses.Remove(counted);
                else
                    misses[counted] = Math.Min(missed + 1, ushort.MaxValue);
            }
            return yes;
        }

        /// <summary>The thing came from somewhere else: its count ends.</summary>
        public void Forget(Counter counter) => misses.Remove(counter);

        /// <summary>The letter M, version 1, how many counts, those counts, and a check number.</summary>
        public byte[] Pack()
        {
            using var packed = new MemoryStream();
            using var writer = new BinaryWriter(packed);
            writer.Write(Mark);
            writer.Write(Version);
            writer.Write((ushort)misses.Count);
            foreach (KeyValuePair<Counter, int> one in misses.OrderBy(one => Order(one.Key)))
            {
                writer.Write(one.Key.What);
                writer.Write(one.Key.Which);
                writer.Write((ushort)one.Value);
            }
            writer.Write(PackedBag.CheckNumber(packed.ToArray(), (int)packed.Length));
            return packed.ToArray();
        }

        /// <summary>Throws InvalidDataException, and changes nothing, if the bytes are not what Pack writes.</summary>
        public void Unpack(byte[] packed)
        {
            if (packed == null)
                throw new ArgumentNullException(nameof(packed));
            int length = packed.Length - CheckBytes;
            if (length < 0 || BitConverter.ToUInt32(packed, length) != PackedBag.CheckNumber(packed, length))
                throw new InvalidDataException("These counts are damaged.");

            using var reader = new BinaryReader(new MemoryStream(packed, 0, length));
            var read = new Dictionary<Counter, int>();
            try
            {
                if (reader.ReadByte() != Mark || reader.ReadByte() != Version)
                    throw new InvalidDataException("These are no counts of bad luck that this game reads.");
                int last = -1;
                for (int left = reader.ReadUInt16(); left > 0; left--)
                {
                    var counter = new Counter(reader.ReadByte(), reader.ReadUInt16());
                    int missed = reader.ReadUInt16();
                    // Each once, in order.
                    if (counter.What < 1 || counter.What > Counter.Kinds || Order(counter) <= last || missed == 0)
                        throw new InvalidDataException($"There is no such count: {counter}, {missed} misses.");
                    last = Order(counter);
                    read.Add(counter, missed);
                }
            }
            catch (EndOfStreamException wrong)
            {
                throw new InvalidDataException("These counts end too soon.", wrong);
            }
            if (reader.BaseStream.Position != length)
                throw new InvalidDataException("There is more in these counts than they say.");
            misses = read;
        }

        private static int Order(Counter counter) => counter.What << 16 | counter.Which;
    }
}
