using System;
using System.IO;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>Each player's own finds: docs/sandbox/finds.md, sections 3 and 4.</summary>
    public sealed class WorldFindsTests
    {
        private static readonly Guid Anna = new Guid("11111111-1111-1111-1111-111111111111"),
            Ben = new Guid("22222222-2222-2222-2222-222222222222"), Town = new Guid("33333333-3333-3333-3333-333333333333");

        private static readonly Spot Here = new Spot(40, 7), There = new Spot(300, 90);

        // Seven lamps and 12 coins, and a count of how often it was rolled.
        private int rolled;

        [SetUp]
        public void NothingRolledYet() => rolled = 0;

        private Loot Roll()
        {
            rolled++;
            return Finds.Chest(Finds.Roofline, 2, true, kind => true, new BadLuck(), new Rolls(below => 0), 0);
        }

        private static string Inside(Chest chest) =>
            string.Join(" ", Enumerable.Range(0, Chest.Places).Where(place => !chest[place].IsNothing)
                .Select(place => $"{place}:{chest[place].Thing.Kind}x{chest[place].Count}"));

        private static int Count(Bag bag) => Enumerable.Range(1, Bag.Places - 1).Sum(place => bag[place].Count);

        private static void Refused(Action unpack)
        {
            Assert.Throws<InvalidDataException>(() => unpack());
        }

        private static byte[][] Damaged(byte[] good) => new[]
        {
            new byte[0], good.Take(good.Length - 1).ToArray(), good.Concat(new byte[1]).ToArray(),
            good.Select((one, i) => i == 0 ? (byte)'x' : one).ToArray(),
            good.Select((one, i) => i == good.Length / 2 ? (byte)(one ^ 1) : one).ToArray()
        };

        // The same bytes with something changed and the check number made right again, as a newer game could write them.
        private static byte[] Changed(byte[] good, Func<byte[], byte[]> change)
        {
            byte[] body = change(good.Take(good.Length - 4).ToArray());
            uint number = 2166136261;
            foreach (byte one in body)
                number = unchecked((number ^ one) * 16777619);
            return body.Concat(BitConverter.GetBytes(number)).ToArray();
        }

        private static byte[] Version(byte[] good, byte version) => Changed(good, body => body.Select((one, i) => i == 1 ? version : one).ToArray());

        [Test]
        public void AFoundChestIsRolledOnceForEachCharacter()
        {
            var finds = new WorldFinds();
            Assert.IsFalse(finds.HasOpened(Anna, Here));

            Chest first = finds.Open(Anna, Here, Roll, out int coins);
            Chest again = finds.Open(Anna, Here, Roll, out int none);

            Assert.AreSame(first, again);
            Assert.AreEqual((1, 3 * Finds.M[0], 0), (rolled, coins, none), "Coins are handed over once.");
            Assert.IsNotEmpty(Inside(first));
            Assert.IsTrue(finds.HasOpened(Anna, Here));
            Assert.IsFalse(finds.HasOpened(Anna, There));
            Assert.IsFalse(finds.HasOpened(Ben, Here));
        }

        [Test]
        public void WhoComesLaterFindsTheirOwn()
        {
            var finds = new WorldFinds();
            var bag = new Bag();
            Chest annas = finds.Open(Anna, Here, Roll, out _);
            string whole = Inside(annas);
            annas.TakeAll(bag);

            Chest bens = finds.Open(Ben, Here, Roll, out int coins);

            Assert.AreNotSame(annas, bens);
            Assert.AreEqual(whole, Inside(bens));
            Assert.Greater(coins, 0);
            Assert.IsEmpty(Inside(finds.Open(Anna, Here, Roll, out _)), "What was taken is gone for Anna.");
            Assert.AreEqual(2, rolled);
        }

        [Test]
        public void ARollThatFailsRecordsNothing()
        {
            var finds = new WorldFinds();

            Assert.Throws<InvalidOperationException>(() => finds.Open(Anna, Here, () => throw new InvalidOperationException(), out _));

            Assert.IsFalse(finds.HasOpened(Anna, Here));
        }

        [Test]
        public void WhatLiesInOnesOwnFoundChestsIsKnown()
        {
            var finds = new WorldFinds();
            Chest chest = finds.Open(Anna, Here, () => Finds.FixedChest(ItemKind.LowNote, Finds.UnderStreets, 1, true,
                kind => false, new Rolls(below => 0), 0), out _);

            Assert.IsTrue(finds.Holds(Anna, ItemKind.LowNote));
            Assert.IsFalse(finds.Holds(Ben, ItemKind.LowNote));
            Assert.IsFalse(finds.Holds(Anna, ItemKind.GrumpyBox));
            chest.TakeAll(new Bag());
            Assert.IsFalse(finds.Holds(Anna, ItemKind.LowNote));
        }

        [Test]
        public void AHeapOrABedIsTakenOnceByEachCharacter()
        {
            var finds = new WorldFinds();

            Assert.IsFalse(finds.HasTaken(Anna, Here));
            Assert.IsTrue(finds.TakeOnce(Anna, Here));
            Assert.IsFalse(finds.TakeOnce(Anna, Here));
            Assert.IsTrue(finds.HasTaken(Anna, Here));
            Assert.IsTrue(finds.TakeOnce(Ben, Here));
            Assert.IsTrue(finds.TakeOnce(Anna, There));
        }

        [Test]
        public void NobodyGetsAChestTwiceByLeavingAndComingBack()
        {
            var finds = new WorldFinds();
            var visits = new Visits();
            var bag = new Bag();
            byte[] file = new SavedCharacter(Anna, "Anna", bag).Pack();
            SavedCharacter first = SavedCharacter.Visitor(file);
            visits.Enter(first, Guid.NewGuid());
            finds.Open(first.Id, Here, Roll, out _).TakeAll(first.Bag);
            int got = Count(first.Bag);
            visits.Leave(first.Id);

            // They come with the file they had before, as after a crash of their own PC.
            SavedCharacter back = SavedCharacter.Visitor(file);
            Assert.AreEqual(Entered.AsKept, visits.Enter(back, Guid.NewGuid()));
            finds.Open(back.Id, Here, Roll, out _).TakeAll(back.Bag);

            Assert.AreEqual((got, 1), (Count(back.Bag), rolled));
        }

        [Test]
        public void TheFindsAreKeptAsBytesForTheWorldsFile()
        {
            var finds = new WorldFinds();
            Chest annas = finds.Open(Anna, Here, Roll, out _);
            annas.Put(0, default);
            annas.SetNotForCrafting(true);
            finds.Open(Ben, There, Roll, out _).TakeAll(new Bag());
            finds.TakeOnce(Ben, Here);

            var read = new WorldFinds();
            read.Unpack(finds.Pack());

            Assert.AreEqual(Inside(annas), Inside(read.Open(Anna, Here, Roll, out _)));
            Assert.IsTrue(read.Open(Anna, Here, Roll, out _).NotForCrafting);
            Assert.IsEmpty(Inside(read.Open(Ben, There, Roll, out _)), "An emptied chest stays opened.");
            Assert.AreEqual((true, false, 2), (read.HasTaken(Ben, Here), read.HasTaken(Anna, Here), rolled));
            CollectionAssert.AreEqual(finds.Pack(), read.Pack());
        }

        [Test]
        public void DamagedFindsAreRefusedAndChangeNothing()
        {
            var finds = new WorldFinds();
            finds.Open(Anna, Here, Roll, out _);
            finds.TakeOnce(Anna, There);
            byte[] good = finds.Pack();
            var read = new WorldFinds();
            read.TakeOnce(Ben, Here);
            byte[] before = read.Pack();

            foreach (byte[] bad in Damaged(good))
                Refused(() => read.Unpack(bad));
            Refused(() => read.Unpack(Version(good, 2)));
            Refused(() => read.Unpack(Changed(good, body => { body[0] = (byte)'x'; return body; })));
            Refused(() => read.Unpack(Changed(good, body => body.Concat(new byte[1]).ToArray())));
            Refused(() => read.Unpack(Changed(good, body => body.Take(body.Length - 1).ToArray())));
            // A count of chests that the bytes cannot hold.
            Refused(() => read.Unpack(Changed(good, body => { body[5] = 0x7f; return body; })));
            Assert.Throws<ArgumentNullException>(() => read.Unpack(null));

            CollectionAssert.AreEqual(before, read.Pack());
        }

        private static byte[] With(byte[] good, int at, int number) => Changed(good, body =>
        {
            BitConverter.GetBytes(number).CopyTo(body, at);
            return body;
        });

        // The count at this place made 2, and the one entry after it once more.
        private static byte[] Twice(byte[] good, int countAt, int entryAt) => Changed(good, body =>
        {
            body[countAt]++;
            return body.Concat(body.Skip(entryAt).ToArray()).ToArray();
        });

        // Refused without first setting aside what the record only says it holds.
        private static void RefusedCheaply(Action unpack)
        {
            long before = GC.GetAllocatedBytesForCurrentThread();
            Refused(unpack);
            Assert.Less(GC.GetAllocatedBytesForCurrentThread() - before, 1_000_000);
        }

        [Test]
        public void ALengthLongerThanTheRecordTakesNoMemory()
        {
            var finds = new WorldFinds();
            finds.Open(Anna, Here, Roll, out _);
            var anna = new CharacterFinds();
            const int Huge = 200_000_000;

            // After the letter and the version: the count of chests, whose and where, and the length of the first.
            RefusedCheaply(() => new WorldFinds().Unpack(With(finds.Pack(), 2 + 4 + 24, Huge)));
            // After the letter and the version: the length of the counts of bad luck.
            RefusedCheaply(() => new CharacterFinds().Unpack(With(anna.Pack(), 2, Huge)));
            Refused(() => new WorldFinds().Unpack(With(finds.Pack(), 2 + 4 + 24, -1)));
            Refused(() => new CharacterFinds().Unpack(With(anna.Pack(), 2, -1)));
        }

        [Test]
        public void ACountBelowNothingIsDamage()
        {
            byte[] empty = new WorldFinds().Pack();

            Refused(() => new WorldFinds().Unpack(With(empty, 2, -1)));
            Refused(() => new WorldFinds().Unpack(With(empty, 6, int.MinValue)));
        }

        [Test]
        public void WhatIsThereTwiceIsDamage()
        {
            var finds = new WorldFinds();
            finds.TakeOnce(Anna, There);
            var anna = new CharacterFinds();
            anna.TakeFlame(Town, There);
            byte[] flames = anna.Pack();
            // The count of flames stands before the one flame at the end of the record.
            int countAt = flames.Length - 4 - 24 - 1;

            Refused(() => new WorldFinds().Unpack(Twice(finds.Pack(), 6, 10)));
            Refused(() => new CharacterFinds().Unpack(Twice(flames, countAt, countAt + 1)));
        }

        [Test]
        public void ASpareFlameGivesHealthOnceAndTenAtMost()
        {
            var anna = new CharacterFinds();
            Assert.AreEqual((0, 100), (anna.Flames, anna.Health));

            Assert.IsTrue(anna.TakeFlame(Town, Here));
            Assert.IsFalse(anna.TakeFlame(Town, Here));
            Assert.IsTrue(anna.TakeFlame(Ben, Here), "The same Spot of another World is another flame.");

            Assert.AreEqual((2, 140), (anna.Flames, anna.Health));
            for (int x = 0; x < 8; x++)
                Assert.IsTrue(anna.TakeFlame(Town, new Spot(x, 0)));
            Assert.IsFalse(anna.TakeFlame(Town, There));
            Assert.IsFalse(anna.HasTaken(Town, There), "It stays where it is.");
            Assert.IsTrue(anna.HasTaken(Town, Here));
            Assert.AreEqual((10, 300), (anna.Flames, anna.Health));
        }

        [Test]
        public void TheCharactersFindsAreKeptAsBytes()
        {
            var anna = new CharacterFinds();
            anna.TakeFlame(Town, Here);
            anna.TakeFlame(Ben, There);
            anna.BadLuck.Happens(Odds.SecondThing, Counter.ChestSpecial, new Rolls(below => below - 1), 0);

            var read = new CharacterFinds();
            read.Unpack(anna.Pack());

            Assert.AreEqual((2, true, true), (read.Flames, read.HasTaken(Town, Here), read.HasTaken(Ben, There)));
            Assert.AreEqual(1, read.BadLuck.Misses(Counter.ChestSpecial));
            CollectionAssert.AreEqual(anna.Pack(), read.Pack());

            byte[] good = anna.Pack();
            var other = new CharacterFinds();
            byte[] before = other.Pack();
            foreach (byte[] bad in Damaged(good))
                Refused(() => other.Unpack(bad));
            Refused(() => other.Unpack(Version(good, 2)));
            Refused(() => other.Unpack(Changed(good, body => body.Concat(new byte[1]).ToArray())));
            Refused(() => other.Unpack(Changed(good, body => body.Take(body.Length - 1).ToArray())));
            Assert.Throws<ArgumentNullException>(() => other.Unpack(null));
            // An eleventh flame, as a changed game could write it: the count of flames follows the bad luck.
            for (int x = 0; x < 8; x++)
                anna.TakeFlame(Town, new Spot(x, 0));
            byte[] ten = anna.Pack();
            Refused(() => other.Unpack(Changed(ten, body =>
            {
                body[6 + BitConverter.ToInt32(body, 2)]++;
                // One that is not among the ten: (99, 0).
                return body.Concat(Town.ToByteArray()).Concat(BitConverter.GetBytes(99)).Concat(new byte[4]).ToArray();
            })));
            CollectionAssert.AreEqual(before, other.Pack());
        }
    }
}
