using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>What lies loose in a World, in its file. That nothing is there twice after a crash: VisitsTests.</summary>
    public sealed class SavedLooseTests
    {
        private static readonly DateTime Evening = new DateTime(2026, 12, 24, 20, 30, 0, DateTimeKind.Utc);
        private static readonly Guid Harbour = new Guid("0f8fad5b-d9cb-469f-a165-70867728950e");
        private static readonly string Name = Harbour.ToString("N") + ".world";
        private const ItemKind Stone = ItemKind.Stone, Hand = ItemKind.StrayHand;

        private static SavedWorld World(int width = 40, int height = 35) => new SavedWorld(Harbour, "Old Harbour", new World(width, height));

        private static byte[] FileOf(SavedWorld world)
        {
            var disk = new PretendDisk();
            new Saves(disk).Save(world, Evening);
            return disk.Files[Name];
        }

        private static SavedWorld Open(byte[] file) =>
            new Saves(new PretendDisk(new Dictionary<string, byte[]> { [Name] = file })).OpenWorld(Harbour).It;

        private static string[] Text(LooseItems loose) => loose.Ids.Select(id => $"{id}: {loose[id]} at {loose.At(id)}").ToArray();

        private static byte[] Closed(IEnumerable<byte> bytes)
        {
            uint number = 2166136261;
            foreach (byte one in bytes)
                number = unchecked((number ^ one) * 16777619);
            return bytes.Concat(BitConverter.GetBytes(number)).ToArray();
        }

        private static IEnumerable<byte> Part(byte[] record) => BitConverter.GetBytes(record.Length).Concat(record);

        /// <summary>Behind what lies loose: nobody touched a lamp, and no boss was beaten.</summary>
        private static readonly byte[] NoLamps = Part(new LastLamps().Pack()).Concat(new byte[3]).Concat(SavedBossesTests.NoneYet).ToArray();

        /// <summary>The file with another record where what lies loose is.</summary>
        private static byte[] With(byte[] file, byte[] loose) =>
            Closed(file.Take(file.Length - 4 - NoLamps.Length - 4 - new LooseItems().Pack().Length).Concat(Part(loose)).Concat(NoLamps));

        private static byte[] Record(char mark, int count, params byte[][] things) =>
            Closed(new[] { (byte)mark, (byte)1 }.Concat(BitConverter.GetBytes(count)).Concat(things.SelectMany(thing => thing)));

        [Test]
        public void WhatLiesThereIsThereTheNextEveningOldestFirst()
        {
            SavedWorld world = World();
            var special = new Thing(Hand, tuning: Tuning.Airy, parts: new Thing[] { Hand, Hand });
            int gone = world.Loose.Add(new Stack(Stone, 1), new Spot(1, 1));
            world.Loose.Add(new Stack(Stone, 999), new Spot(39, 34));
            world.Loose.Add(new Stack(special, 1), new Spot(0, 0));
            var bag = new Bag();
            bag.Put(1, new Stack(ItemKind.Lamp, 5));
            world.Loose.Throw(bag, 1, ItemKind.Lamp, 5, 1, 1000, new Spot(7, 9));
            world.Loose.PickUp(gone, new Bag(), 1, 0);
            world.Loose.MoveTo(4, new Spot(7, 1));

            LooseItems opened = Open(FileOf(world)).Loose;

            // The ids begin again at 1.
            Assert.AreEqual(new[] { $"1: {new Stack(Stone, 999)} at (39, 34)", $"2: {new Stack(special, 1)} at (0, 0)", $"3: {new Stack(ItemKind.Lamp, 5)} at (7, 1)" },
                Text(opened));
            Assert.IsTrue(opened.MayPickUp(3, 1, 0), "Nobody waits for what they threw yesterday.");
            Assert.AreEqual(4, opened.Add(new Stack(Stone, 1), default));
        }

        [Test]
        public void MoreThanTheLimitOfWhatStaysForGoodIsAllThere()
        {
            SavedWorld world = World();
            world.Loose.Add(new Stack(Stone, 1), default);
            for (int i = 0; i < LooseItems.Most + 50; i++)
                world.Loose.Add(new Stack(Hand, 1), new Spot(i % 40, 3));

            Assert.AreEqual(LooseItems.Most + 50, Open(FileOf(world)).Loose.Ids.Count());
        }

        [TestCase(-1, 5, 0, 5)]
        [TestCase(40, 5, 39, 5)]
        [TestCase(5, -1, 5, 0)]
        [TestCase(5, 35, 5, 34)]
        [TestCase(int.MinValue, int.MaxValue, 0, 34)]
        [TestCase(39, 34, 39, 34)]
        public void WhatLiesOutsideTheWorldComesToItsEdge(int x, int y, int thenX, int thenY)
        {
            SavedWorld world = World();
            world.Loose.Add(new Stack(Hand, 1), new Spot(x, y));

            Assert.AreEqual(new Spot(thenX, thenY), Open(FileOf(world)).Loose.At(1));
        }

        [Test]
        public void WhatLiesInABlockComesToTheNearestFreeSpot([Range(1, 10)] int seed)
        {
            var random = new Random(seed);
            SavedWorld world = World();
            for (int y = 0; y < 35; y++)
                for (int x = 0; x < 40; x++)
                    if (random.Next(60) > 0)
                        world.World[new Spot(x, y)] = new Block(BlockKind.Stone);
            for (int i = 0; i < 60; i++)
                world.Loose.Add(new Stack(Hand, 1), new Spot(random.Next(40), random.Next(35)));
            Spot[] free = Enumerable.Range(0, 40 * 35).Select(i => new Spot(i % 40, i / 40)).Where(spot => world.World[spot].Kind == BlockKind.None).ToArray();
            int Steps(Spot a, Spot b) => Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y);

            LooseItems opened = Open(FileOf(world)).Loose;

            Assert.AreEqual(60, opened.Ids.Count());
            foreach (int id in opened.Ids)
            {
                CollectionAssert.Contains(free, opened.At(id));
                Assert.AreEqual(free.Min(spot => Steps(spot, world.Loose.At(id))), Steps(opened.At(id), world.Loose.At(id)), $"{id} from {world.Loose.At(id)} to {opened.At(id)}");
            }
        }

        [Test]
        public void APlatformHidesNothingAndAWorldWithoutAnyRoomKeepsItsThings()
        {
            SavedWorld world = World();
            var spot = new Spot(5, 5);
            world.World[spot] = new Block(BlockKind.Timber, BlockShape.Platform);
            world.Loose.Add(new Stack(Hand, 1), spot);
            Assert.AreEqual(spot, Open(FileOf(world)).Loose.At(1));

            for (int y = 0; y < 35; y++)
                for (int x = 0; x < 40; x++)
                    world.World[new Spot(x, y)] = new Block(BlockKind.Stone);
            world.Loose.Add(new Stack(Hand, 1), new Spot(5, 99));
            LooseItems opened = Open(FileOf(world)).Loose;
            Assert.AreEqual((spot, new Spot(5, 34)), (opened.At(1), opened.At(2)));

            // Now the only room is where a Platform is.
            world.World[spot] = new Block(BlockKind.Timber, BlockShape.Platform);
            Assert.AreEqual(spot, Open(FileOf(world)).Loose.At(2));
        }

        /// <summary>A file that somebody made to stop the game: the largest World, one free Spot, and things far from it.</summary>
        [Test]
        public void AFullWorldWithManyThingsInItsBlocksOpensInTime()
        {
            SavedWorld world = World(1000, 1000);
            for (int y = 0; y < 1000; y++)
                for (int x = 0; x < 1000; x++)
                    if ((x, y) != (0, 0))
                        world.World[new Spot(x, y)] = new Block(BlockKind.Stone);
            for (int i = 0; i < 1000; i++)
                world.Loose.Add(new Stack(Hand, 1), new Spot(999 - i % 30, 999 - i / 30));
            byte[] file = FileOf(world);

            var watch = Stopwatch.StartNew();
            LooseItems opened = Open(file).Loose;

            Assert.IsTrue(opened.Ids.All(id => opened.At(id) == new Spot(0, 0)));
            // A thousand searches of a million Spots each would take minutes. Seconds are far more than it needs.
            Assert.Less(watch.Elapsed.TotalSeconds, 20);
        }

        [Test]
        public void AnOlderWorldHasNothingLying()
        {
            byte[] file = FileOf(World());
            int added = 4 + new WorldFinds().Pack().Length + 4 + new LooseItems().Pack().Length + NoLamps.Length;
            byte[] third = file.Take(file.Length - 4 - added).ToArray();
            third[5] = 3;

            Assert.IsEmpty(Open(Closed(third)).Loose.Ids);
        }

        [Test]
        public void WhatCannotLieThereIsDamageAndTakesNoMemory()
        {
            byte[] file = FileOf(World()), empty = new LooseItems().Pack();
            var one = new LooseItems();
            one.Add(new Stack(Stone, 3), new Spot(1, 2));
            byte[] good = one.Pack(), thing = good.Skip(6).Take(good.Length - 6 - 4).ToArray();
            Assert.AreEqual(file, With(file, empty), "This is how it is written.");
            Assert.AreEqual(good, Record('L', 1, thing), "And so is one thing.");
            Assert.AreEqual(1, Open(With(file, good)).Loose.Ids.Count());

            void Damaged(byte[] loose, string what)
            {
                byte[] bytes = With(file, loose);
                Assert.AreEqual(SaveRefusal.Damaged, Assert.Throws<SaveRefusedException>(() => Open(bytes), what).Why, what);
            }
            byte[] Counted(int count) => BitConverter.GetBytes((ushort)count).Concat(thing.Skip(2)).ToArray();
            Damaged(new byte[0], "nothing at all");
            Damaged(Record('F', 1, thing), "another record");
            Damaged(Record('L', -1), "fewer than none");
            Damaged(Record('L', 2, thing), "one too few");
            Damaged(Record('L', 0, thing), "one too many");
            Damaged(Record('L', 1, Counted(0)), "none of something");
            Damaged(Record('L', 1, Counted(1000)), "more than a place holds");
            Damaged(good.SkipLast(1).Append((byte)(good[^1] ^ 1)).ToArray(), "a wrong check number");

            byte[] forged = With(file, Record('L', int.MaxValue));
            long before = GC.GetAllocatedBytesForCurrentThread();
            Assert.Throws<SaveRefusedException>(() => Open(forged));
            Assert.Less(GC.GetAllocatedBytesForCurrentThread() - before, 5_000_000);
        }

        [Test]
        public void WhatIsDugOrFallsLiesWhereItWas()
        {
            SavedWorld world = World();
            var ground = new Spot(5, 0);
            var above = new Spot(5, 1);
            world.World[ground] = new Block(BlockKind.Stone);
            world.Objects.Put(new WorldObject((Thing)ItemKind.Lamp, above));
            var host = new BlockHost(world.World, world.Objects, world.Loose);
            var player = new Body(5.5f, 2f, 0.6f, 1.6f);

            BlockAnswer answer = host.Decide(1, BlockRequest.Dig(1, ground, player.X, player.Y, 1, world.World[ground]), player, new Body[0]);

            Assert.AreEqual(Refusal.None, answer.Refusal);
            Assert.AreEqual(new[] { ground, above }, world.Loose.Ids.Select(world.Loose.At).ToArray());
        }
    }
}
