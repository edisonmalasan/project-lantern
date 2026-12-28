using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class SavedBagTests
    {
        private const ItemKind Stone = ItemKind.Stone, Hand = ItemKind.StrayHand;

        private static Bag Example()
        {
            var bag = new Bag();
            bag.Put(1, new Stack(new Thing(Hand, 3, Tuning.Airy, 5, Hand, new Thing(Hand, tuning: Tuning.Long)), 2), true);
            bag.Put(2, new Stack(Stone, 999));
            bag.Put(Bag.Places - 1, new Stack(ItemKind.BrassOre, 300));
            return bag;
        }

        private static void AssertSame(Bag expected, Bag actual)
        {
            for (int place = 0; place < Bag.Places; place++)
                Assert.AreEqual((expected[place], expected.IsFavourite(place)), (actual[place], actual.IsFavourite(place)), $"Place {place}.");
        }

        [Test]
        public void ASavedBagComesBackTheSame()
        {
            var opened = new Bag();
            opened.Put(7, new Stack(Stone, 1));

            opened.Unpack(Example().Pack());

            AssertSame(Example(), opened);
            Assert.AreNotEqual(new Bag().Version, opened.Version);
        }

        [Test]
        public void AnEmptyBagAndAFullOneComeBackToo()
        {
            Bag full = new Bag(), opened = Example();
            for (int place = 1; place < Bag.Places; place++)
                full.Put(place, new Stack(new Thing(Hand, 8, Tuning.Generous, 255, Enumerable.Repeat(ThingTests.Chain(4), 6).ToArray()), 99), place % 2 == 0);

            opened.Unpack(new Bag().Pack());
            AssertSame(new Bag(), opened);
            opened.Unpack(full.Pack());
            AssertSame(full, opened);
            opened.Put(1, new Stack(ThingTests.Chain(8), 1));
            full.Unpack(opened.Pack());
            AssertSame(opened, full);
        }

        [Test]
        public void ABagSavedByTheFirstVersionStillOpens()
        {
            // Written down on 2026-12-24. Never make it again: it stands for the characters players already have.
            const string saved = "QgEDAQECAAcAAwYFAgcAAQAAAAcAAQIAAAIA5wMBAAEAAAAvACwBBQACAAAA4crD7A==";
            var opened = new Bag();

            opened.Unpack(Convert.FromBase64String(saved));

            AssertSame(Example(), opened);
            Assert.AreEqual(((Thing)ItemKind.ScrapPick, (Thing)ItemKind.Axe), (opened.Worn(Tool.Pick), opened.Worn(Tool.Axe)), "What everybody had.");
            Assert.AreEqual((Thing)ItemKind.Hammer, opened.Worn(Tool.Hammer), "What everybody has.");
        }

        [Test]
        public void WornToolsComeBackToo()
        {
            Bag bag = Example(), opened = Bag.ToStartWith();
            opened.Unpack(bag.Pack());
            foreach (Tool tool in new[] { Tool.Pick, Tool.Axe, Tool.Hammer })
                Assert.IsNull(opened.Worn(tool), "Nothing was worn.");

            var red = new Thing(ItemKind.BellPick, colour: 3);
            bag.Add(new Stack(red, 1));
            bag.Add(new Stack(ItemKind.SnipperHammer, 1));
            opened.Unpack(bag.Pack());
            Assert.AreEqual((red, (Thing)ItemKind.SnipperHammer), (opened.Worn(Tool.Pick), opened.Worn(Tool.Hammer)));
            Assert.IsNull(opened.Worn(Tool.Axe));
            AssertSame(bag, opened);
        }

        // 'B', version 2, no places, how many tools, and each as a thing.
        [TestCase("50", ExpectedResult = true)]
        [TestCase("50 51 45", ExpectedResult = true)]
        [TestCase("1", ExpectedResult = false, Description = "stone")]
        [TestCase("50 50", ExpectedResult = false)]
        [TestCase("50 47", ExpectedResult = false, Description = "two picks")]
        [TestCase("51 50", ExpectedResult = false, Description = "not in order")]
        public bool EachToolIsWornOnceInOrder(string kinds)
        {
            byte[] tools = kinds.Split(' ').SelectMany(kind => new byte[] { byte.Parse(kind), 0, (byte)Item.Of((ItemKind)int.Parse(kind)).Stage, 0, 0, 0 }).ToArray();
            byte[] Bytes(int count) => Closed(new byte[] { (byte)'B', 2, 0, (byte)count }.Concat(tools).ToArray());
            AssertRefused(Bytes(tools.Length / 6 + 1), "one is missing");
            AssertRefused(Bytes(tools.Length / 6 - 1), "one too many");
            try
            {
                new Bag().Unpack(Bytes(tools.Length / 6));
                return true;
            }
            catch (InvalidDataException)
            {
                return false;
            }
        }

        [Test]
        public void ADamagedBagIsRefusedAndChangesNothing()
        {
            byte[] good = Example().Pack();
            for (int i = 0; i < good.Length; i++)
            {
                AssertRefused(good.Take(i).ToArray(), $"cut off after {i} bytes");
                foreach (int wrong in new[] { 0x01, 0x80, 0xFF })
                {
                    var bad = (byte[])good.Clone();
                    bad[i] ^= (byte)wrong;
                    AssertRefused(bad, $"byte {i} changed by {wrong}");
                }
            }
            AssertRefused(good.Concat(new byte[] { 0 }).ToArray(), "one byte too many");
            AssertRefused(new byte[good.Length], "filled with zeros, as after a crash");
            Assert.Throws<ArgumentNullException>(() => new Bag().Unpack(null));
        }

        // The bytes of a bag: 'B', version, how many places are used, and for each: place, favourite, count (2 bytes),
        // then the thing: kind (2 bytes), stage, Tuning, colour, how many parts, and each part like a thing.
        private static readonly byte[] OneStone = { (byte)'B', 1, 1, 3, 0, 7, 0, 1, 0, 1, 0, 0, 0 };

        [Test]
        public void AForgedBagWithNothingWrongIsAccepted()
        {
            var bag = new Bag();
            bag.Unpack(Closed(OneStone));
            Assert.AreEqual(new Stack(Stone, 7), bag[3]);
        }

        [TestCase(0, 'C', "not a bag")]
        [TestCase(1, 5, "a newer format")]
        [TestCase(1, 4, "no Accessory places")]
        [TestCase(1, 3, "no word about what is worn")]
        [TestCase(1, 2, "no word about tools")]
        [TestCase(1, 0, "format 0")]
        [TestCase(2, 0, "bytes left over")]
        [TestCase(2, 2, "a place is missing")]
        [TestCase(3, 0, "the tools' place")]
        [TestCase(3, 48, "a place outside")]
        [TestCase(4, 2, "a mark from a newer game")]
        [TestCase(5, 0, "a stack of none")]
        [TestCase(6, 4, "a stack too large")]
        [TestCase(7, 0, "no kind")]
        [TestCase(8, 200, "a far kind")]
        [TestCase(9, 0, "stage 0")]
        [TestCase(9, 9, "stage 9")]
        [TestCase(10, 18, "the next Tuning")]
        [TestCase(12, 1, "a part is missing")]
        [TestCase(12, 7, "too many parts")]
        public void AnUndamagedBagThatCannotBeIsRefused(int at, int number, string what)
        {
            byte[] wrong = (byte[])OneStone.Clone();
            wrong[at] = (byte)number;
            AssertRefused(Closed(wrong), what);
        }

        [Test]
        public void ABagOfAnotherVersionIsRefusedThoughAllElseIsRight([Values(0, 5)] int version)
        {
            // How versions 2 and 3 end: nothing worn.
            byte[] bag = OneStone.Append((byte)0).ToArray();
            bag[1] = 2;
            Assert.DoesNotThrow(() => new Bag().Unpack(Closed(bag)));
            bag[1] = 3;
            Assert.DoesNotThrow(() => new Bag().Unpack(Closed(bag)));
            if (version > 4)
            {
                // Three open places, none hidden and nothing worn. Only the version will be wrong.
                bag = OneStone.Concat(new byte[] { 3, 0, 0 }).ToArray();
                bag[1] = 4;
                Assert.DoesNotThrow(() => new Bag().Unpack(Closed(bag)));
            }
            bag[1] = (byte)version;
            AssertRefused(Closed(bag), "version " + version);
        }

        [Test]
        public void ABagWithTheNextKindIsFromANewerGame()
        {
            byte[] wrong = (byte[])OneStone.Clone();
            wrong[7] = (byte)(Enum.GetValues(typeof(ItemKind)).Cast<ItemKind>().Max() + 1);
            AssertRefused(Closed(wrong), "the next kind");
        }

        [Test]
        public void ABagWithTheSamePlaceTwiceIsRefused()
        {
            byte[] twice = OneStone.Concat(OneStone.Skip(3)).ToArray();
            twice[2] = 2;
            AssertRefused(Closed(twice), "one stack would hide the other");
            twice[OneStone.Length] = 4;
            Assert.DoesNotThrow(() => new Bag().Unpack(Closed(twice)));
            twice[OneStone.Length] = 2;
            AssertRefused(Closed(twice), "place 2 after place 3");
            byte[] apart = twice.Concat(OneStone.Skip(3)).ToArray();
            apart[2] = 3;
            apart[OneStone.Length] = 4;
            AssertRefused(Closed(apart), "place 3, place 4 and place 3 again");
        }

        [Test]
        public void ManyThingsJoinedIntoEachOtherAreRefusedNotFollowedForEver()
        {
            var deep = new List<byte>(OneStone.Take(7));
            for (int i = 0; i < 100_000; i++)
                deep.AddRange(new byte[] { 7, 0, 1, 0, 0, 1 });
            AssertRefused(Closed(deep.ToArray()), "a crash of the stack cannot be caught");
        }

        [Test]
        public void AForgedBagCannotFillTheMemory()
        {
            // One Stray Hand, count 1, and then its parts.
            byte[] Forge(Action<List<byte>> parts)
            {
                var bytes = new List<byte> { (byte)'B', 1, 1, 3, 0, 1, 0 };
                parts(bytes);
                return Closed(bytes.ToArray());
            }
            // 6 parts, each of 6 parts, and so on.
            void Tree(List<byte> bytes, int depth)
            {
                bytes.AddRange(new byte[] { 7, 0, 1, 0, 0, (byte)(depth == 0 ? 0 : 6) });
                for (int i = 0; depth > 0 && i < 6; i++)
                    Tree(bytes, depth - 1);
            }
            byte[] forged = Forge(bytes => Tree(bytes, 6));
            // 255 parts, each of them small enough by itself.
            byte[] wide = Forge(bytes =>
            {
                bytes.AddRange(new byte[] { 7, 0, 1, 0, 0, 255 });
                for (int i = 0; i < 255; i++)
                {
                    bytes.AddRange(new byte[] { 7, 0, 1, 0, 0, 4 });
                    for (int j = 0; j < 4; j++)
                        Tree(bytes, 1);
                }
            });

            foreach (byte[] packed in new[] { forged, wide })
            {
                var bag = new Bag();
                long before = GC.GetAllocatedBytesForCurrentThread();
                Assert.Throws<InvalidDataException>(() => bag.Unpack(packed));
                Assert.Less(GC.GetAllocatedBytesForCurrentThread() - before, 50_000);
            }
        }

        [Test]
        public void AChunkOfAWorldIsNotABag()
        {
            AssertRefused(new World(40, 40).Pack(new Chunk(0, 0)), "a Chunk");
        }

        /// <summary>With a right check number, as another game could make it.</summary>
        internal static byte[] Closed(byte[] open)
        {
            uint check = 2166136261;
            foreach (byte one in open)
                check = unchecked((check ^ one) * 16777619);
            return open.Concat(BitConverter.GetBytes(check)).ToArray();
        }

        private static void AssertRefused(byte[] packed, string what)
        {
            Bag bag = Example();
            int before = bag.Version;
            Assert.Throws<InvalidDataException>(() => bag.Unpack(packed), what);
            AssertSame(Example(), bag);
            Assert.AreEqual(before, bag.Version, what);
        }
    }
}
