using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class SavedChestTests
    {
        private const ItemKind Stone = ItemKind.Stone, Hand = ItemKind.StrayHand;

        private static Chest Example()
        {
            var chest = new Chest();
            chest.Put(0, new Stack(new Thing(Hand, 3, Tuning.Airy, 5, Hand, new Thing(Hand, tuning: Tuning.Long)), 2));
            chest.Put(1, new Stack(Stone, 999));
            chest.Put(Chest.Places - 1, new Stack(ItemKind.BrassOre, 300));
            chest.SetNotForCrafting(true);
            return chest;
        }

        private static void AssertSame(Chest expected, Chest actual)
        {
            Assert.AreEqual(expected.NotForCrafting, actual.NotForCrafting);
            for (int place = 0; place < Chest.Places; place++)
                Assert.AreEqual(expected[place], actual[place], $"Place {place}.");
        }

        [Test]
        public void ASavedChestComesBackTheSame()
        {
            var opened = new Chest();
            opened.Put(7, new Stack(Stone, 1));
            int before = opened.Version;

            opened.Unpack(Example().Pack());

            AssertSame(Example(), opened);
            Assert.AreNotEqual(before, opened.Version);
        }

        [Test]
        public void AnEmptyChestAndAFullOneComeBackToo()
        {
            Chest full = new Chest(), opened = Example();
            for (int place = 0; place < Chest.Places; place++)
                full.Put(place, new Stack(new Thing(Hand, 8, Tuning.Generous, 255, Enumerable.Repeat(ThingTests.Chain(4), 6).ToArray()), 99));

            opened.Unpack(new Chest().Pack());
            AssertSame(new Chest(), opened);
            opened.Unpack(full.Pack());
            AssertSame(full, opened);
        }

        [Test]
        public void AChestSavedByTheFirstVersionStillOpens()
        {
            // Written down on 2026-12-24. Never make it again: it stands for the chests players already have.
            const string saved = "QwEBAwACAAcAAwYFAgcAAQAAAAcAAQIAAAHnAwEAAQAAACcsAQUAAgAAAKAHJPA=";
            var opened = new Chest();

            opened.Unpack(Convert.FromBase64String(saved));

            AssertSame(Example(), opened);
        }

        [Test]
        public void ADamagedChestIsRefusedAndChangesNothing()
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
            Assert.Throws<ArgumentNullException>(() => new Chest().Unpack(null));
        }

        // The bytes of a chest: 'C', version, not for crafting, how many places are used, and for each: place,
        // count (2 bytes), then the thing: kind (2 bytes), stage, Tuning, colour, how many parts, and each part.
        private static readonly byte[] OneStone = { (byte)'C', 1, 0, 1, 3, 7, 0, 1, 0, 1, 0, 0, 0 };

        [Test]
        public void AForgedChestWithNothingWrongIsAccepted()
        {
            var chest = new Chest();
            chest.Unpack(Closed(OneStone));
            Assert.AreEqual(new Stack(Stone, 7), chest[3]);
            Assert.IsFalse(chest.NotForCrafting);
        }

        [TestCase(0, 'B', "a bag")]
        [TestCase(1, 2, "a newer format")]
        [TestCase(1, 0, "format 0")]
        [TestCase(2, 2, "a mark from a newer game")]
        [TestCase(3, 0, "bytes left over")]
        [TestCase(3, 2, "a place is missing")]
        [TestCase(3, 255, "more places than a chest has")]
        [TestCase(4, 40, "a place outside")]
        [TestCase(5, 0, "a stack of none")]
        [TestCase(6, 4, "a stack too large")]
        [TestCase(7, 0, "no kind")]
        [TestCase(8, 200, "a far kind")]
        [TestCase(9, 0, "stage 0")]
        [TestCase(9, 9, "stage 9")]
        [TestCase(10, 18, "the next Tuning")]
        [TestCase(12, 1, "a part is missing")]
        [TestCase(12, 7, "too many parts")]
        public void AnUndamagedChestThatCannotBeIsRefused(int at, int number, string what)
        {
            byte[] wrong = (byte[])OneStone.Clone();
            wrong[at] = (byte)number;
            AssertRefused(Closed(wrong), what);
        }

        [Test]
        public void AChestWithTheNextKindIsFromANewerGame()
        {
            byte[] wrong = (byte[])OneStone.Clone();
            wrong[7] = (byte)(Enum.GetValues(typeof(ItemKind)).Cast<ItemKind>().Max() + 1);
            AssertRefused(Closed(wrong), "the next kind");
        }

        [Test]
        public void AChestWithTheSamePlaceTwiceOrOutOfOrderIsRefused()
        {
            byte[] twice = OneStone.Concat(OneStone.Skip(4)).ToArray();
            twice[3] = 2;
            AssertRefused(Closed(twice), "one stack would hide the other");
            twice[OneStone.Length] = 4;
            Assert.DoesNotThrow(() => new Chest().Unpack(Closed(twice)));
            twice[OneStone.Length] = 2;
            AssertRefused(Closed(twice), "place 2 after place 3");
        }

        [Test]
        public void AForgedChestCannotFillTheMemory()
        {
            // One Stray Hand, count 1, and then its parts.
            byte[] Forge(Action<List<byte>> parts)
            {
                var bytes = new List<byte> { (byte)'C', 1, 0, 1, 3, 1, 0 };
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
            byte[] deep = Forge(bytes => Tree(bytes, 6));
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

            foreach (byte[] packed in new[] { deep, wide })
            {
                var chest = new Chest();
                long before = GC.GetAllocatedBytesForCurrentThread();
                Assert.Throws<InvalidDataException>(() => chest.Unpack(packed));
                Assert.Less(GC.GetAllocatedBytesForCurrentThread() - before, 50_000);
            }
        }

        [Test]
        public void ABagIsNotAChestAndAChestIsNotABag()
        {
            AssertRefused(new Bag().Pack(), "a bag");
            Assert.Throws<InvalidDataException>(() => new Bag().Unpack(Example().Pack()));
        }

        /// <summary>With a right check number, as another game could make it.</summary>
        private static byte[] Closed(byte[] open)
        {
            uint check = 2166136261;
            foreach (byte one in open)
                check = unchecked((check ^ one) * 16777619);
            return open.Concat(BitConverter.GetBytes(check)).ToArray();
        }

        private static void AssertRefused(byte[] packed, string what)
        {
            Chest chest = Example();
            int before = chest.Version;
            Assert.Throws<InvalidDataException>(() => chest.Unpack(packed), what);
            AssertSame(Example(), chest);
            Assert.AreEqual(before, chest.Version, what);
        }
    }
}
