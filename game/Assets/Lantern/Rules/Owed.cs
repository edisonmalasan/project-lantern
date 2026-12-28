using System;
using System.Collections.Generic;
using System.IO;

namespace Lantern.Rules
{
    /// <summary>
    /// What belongs to a character and has no place in their bag now: a thief holds it, or the bag was full. It is part of
    /// the character and is saved, sent and taken over together with the bag. So whichever copy of them counts after a
    /// crash, a thing is in the bag or here, never in both and never in neither.
    /// </summary>
    public sealed class Owed
    {
        private const char Mark = 'S';

        private List<Stack> things = new List<Stack>();

        public IReadOnlyList<Stack> Things => things;

        public int Coins { get; private set; }

        public bool IsNothing => things.Count == 0 && Coins == 0;

        public void Add(Stack stack)
        {
            if (Item.IsBun(stack.Kind))
                throw new ArgumentException("The bun cannot be owed.", nameof(stack));
            for (int i = 0; i < things.Count; i++)
            {
                Stack there = things[i];
                Stack.Pour(ref stack, ref there);
                things[i] = there;
            }
            if (!stack.IsNothing)
                things.Add(stack);
        }

        public void AddCoins(int coins) => Coins = Sum(Coins, coins);

        /// <summary>
        /// Out of here again, for Thefts, which puts it into the bag or the World in the same step. All of it must be here.
        /// </summary>
        internal void Take(IEnumerable<Stack> taken, int coins)
        {
            foreach (Stack stack in taken)
            {
                int left = stack.Count;
                for (int i = things.Count - 1; i >= 0 && left > 0; i--)
                {
                    if (things[i].Thing != stack.Thing)
                        continue;
                    int many = Math.Min(left, things[i].Count);
                    left -= many;
                    things[i] = things[i].With(things[i].Count - many);
                    if (things[i].IsNothing)
                        things.RemoveAt(i);
                }
            }
            Coins -= coins;
        }

        /// <summary>
        /// The coins go into the purse, and into the bag what has room there. The rest stays here. True if something moved.
        /// </summary>
        internal bool GiveTo(Bag bag, ref int purse)
        {
            bool moved = Coins > 0;
            purse = Sum(purse, Coins);
            Coins = 0;
            var left = new List<Stack>();
            foreach (Stack stack in things)
            {
                Stack rest = bag.Add(stack);
                moved |= rest != stack;
                if (!rest.IsNothing)
                    left.Add(rest);
            }
            things = left;
            return moved;
        }

        // Never less than nothing, and nobody has more coins than a number can hold.
        internal static int Sum(int coins, int more) => more >= 0
            ? (int)Math.Min((long)coins + more, int.MaxValue)
            : throw new ArgumentOutOfRangeException(nameof(more), more, "Nobody is owed less than nothing.");

        /// <summary>A PackedRecord with the letter S: the coins, how many things, and each as in a bag, its number first.</summary>
        public byte[] Pack() => PackedRecord.Write(Mark, writer =>
        {
            writer.Write(Coins);
            writer.Write(things.Count);
            foreach (Stack stack in things)
            {
                writer.Write((ushort)stack.Count);
                PackedBag.Write(writer, stack.Thing);
            }
        });

        /// <summary>Throws InvalidDataException, and changes nothing, if the bytes are not what Pack writes.</summary>
        public void Unpack(byte[] packed) => (Coins, things) = PackedRecord.Read(packed, Mark, reader =>
        {
            int coins = PackedRecord.ReadCount(reader);
            var read = new List<Stack>();
            for (int left = PackedRecord.ReadCount(reader); left > 0; left--)
            {
                int count = reader.ReadUInt16(), partsLeft = Thing.MostPartsInAll;
                // Stack refuses what no place could hold.
                var stack = new Stack(PackedBag.ReadThing(reader, ref partsLeft), count);
                if (Item.IsBun(stack.Kind))
                    throw new InvalidDataException("The bun cannot be owed.");
                read.Add(stack);
            }
            return (coins, read);
        });
    }
}
