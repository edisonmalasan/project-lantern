using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // 3I.1, proof 8. The Shelf, the bag, the ground and any chest have to agree at the instant of saving.
    public sealed class ShelfFileTests
    {
        private static readonly Spot Foot = new Spot(31, 1), ChestAt = new Spot(34, 1);
        private static readonly Body Here = new Body(31.5f, 1.4f, 0.8f, 0.8f);
        private static readonly DateTime Today = new DateTime(2026, 12, 29, 11, 0, 0, DateTimeKind.Utc);
        private static readonly int Rest = Recipe.All.Single(recipe => recipe.IsBatch).Number;
        private SavedWorld world;
        private SavedCharacter who;
        private PretendDisk disk;
        private ShelfHost host;
        private Shelf Shelf => world.Objects[Foot].Shelf;
        private string Name => world.Id.ToString("N") + ".world";

        [SetUp]
        public void EmptyShelf()
        {
            world = new SavedWorld(Guid.NewGuid(), "Haven", new World(96, 48));
            for (int x = 0; x < world.World.Width; x++)
                world.World[new Spot(x, 0)] = new Block(BlockKind.Stone);
            who = new SavedCharacter(Guid.NewGuid(), "Wren", new Bag());
            world.Visits.Enter(who, Guid.NewGuid());
            world.Objects.Put(new WorldObject(ItemKind.BrewingShelf, Foot));
            host = new ShelfHost(world.Objects);
            disk = new PretendDisk();
        }

        private void Start()
        {
            who.Bag.Put(11, new Stack(ItemKind.Glass, 1));
            who.Bag.Put(12, new Stack(new Thing(ItemKind.Glass, colour: 7), 1));
            who.Bag.Put(13, new Stack(ItemKind.Lampcap, 2));
            who.Bag.Put(14, new Stack(ItemKind.Glowbud, 1));
            Assert.AreEqual(Refusal.None, host.Start(Foot, Rest, Here, who.Bag));
        }

        private SavedWorld Reopen() => new Saves(new PretendDisk(disk.Files)).OpenWorld(world.Id).It;

        [Test]
        public void TheBottlesKeepTheirNumberAndTheIngredientsKeepTheirColour()
        {
            Start();
            host.Passes(20);
            new Saves(disk).Save(world, Today);
            Assert.AreEqual(24, disk.Files[Name][5]);
            SavedWorld opened = Reopen();
            Shelf shelf = opened.Objects[Foot].Shelf;
            Assert.AreEqual((Rest, 40.0), (shelf.Brews.Number, shelf.Left));
            CollectionAssert.AreEqual(Shelf.Paid, shelf.Paid);
            var next = new ShelfHost(opened.Objects);
            next.Passes(40);
            var bag = new Bag();
            for (int i = 1; i < Bag.Places; i++)
                bag.Put(i, new Stack(ItemKind.Brick, 1));
            bag.Put(20, new Stack(ItemKind.RestPotion, 98));
            Assert.AreEqual(Refusal.None, next.Take(Foot, bag));
            Assert.AreEqual(99, bag.CountOf(ItemKind.RestPotion));
            new Saves(disk).Save(opened, Today.AddDays(1));
            SavedWorld later = Reopen();
            var friend = new Bag();
            Assert.AreEqual(Refusal.None, new ShelfHost(later.Objects).Take(Foot, friend));
            Assert.AreEqual(1, friend.CountOf(ItemKind.RestPotion));
            Assert.IsTrue(later.Objects[Foot].Shelf.IsEmpty);
        }

        [Test]
        public void FiveDistinctStacksAndAFractionOfASecondSurvive()
        {
            who.Bag.Put(11, new Stack(ItemKind.Glass, 1));
            who.Bag.Put(12, new Stack(new Thing(ItemKind.Glass, colour: 7), 1));
            who.Bag.Put(13, new Stack(ItemKind.Lampcap, 1));
            who.Bag.Put(14, new Stack(new Thing(ItemKind.Lampcap, 2, Tuning.Generous, 3, ItemKind.Stone), 1));
            who.Bag.Put(15, new Stack(ItemKind.Glowbud, 1));
            Assert.AreEqual(Refusal.None, host.Start(Foot, Rest, Here, who.Bag));
            host.Passes(59.875);
            new Saves(disk).Save(world, Today);
            Shelf opened = Reopen().Objects[Foot].Shelf;
            Assert.AreEqual(5, opened.Paid.Count);
            CollectionAssert.AreEqual(Shelf.Paid, opened.Paid);
            Assert.AreEqual(0.125, opened.Left);
        }

        [Test]
        public void BreakingWhatWasLoadedReturnsExactlyThePaidStacks()
        {
            Start();
            new Saves(disk).Save(world, Today);
            SavedWorld opened = Reopen();
            Assert.AreEqual(60, opened.Objects[Foot].Shelf.Left);
            opened.World[new Spot(Foot.X, 0)] = default;
            opened.Objects.LetGo(new Spot(Foot.X, 0), opened.Loose);
            CollectionAssert.AreEquivalent(Shelf.Paid.Append(new Stack(ItemKind.BrewingShelf, 1)),
                opened.Loose.Ids.Select(id => opened.Loose[id]));
        }

        private void CopyAcross(Action change, Action<SavedWorld, Bag, bool> check)
        {
            var saver = new Saver(new Saves(disk), who, world);
            saver.Ask();
            saver.Continue(Today, 1);
            Assert.Greater(saver.ChunksLeft, 0);
            change();
            foreach (bool after in new[] { false, true })
            {
                if (after)
                    saver.Ask();
                saver.Finish(Today.AddMinutes(after ? 1 : 0));
                SavedWorld copy = Reopen();
                SavedCharacter character = new Saves(new PretendDisk(disk.Files)).OpenCharacter(who.Id).It;
                check(copy, character.Bag, after);
                copy.Visits.Enter(character, Guid.NewGuid());
                check(copy, character.Bag, after);
            }
        }

        [Test]
        public void TheTwoBottlesAreInExactlyOnePlaceDuringCopy([Values] bool take)
        {
            Start();
            host.Passes(60);
            CopyAcross(() =>
            {
                if (take)
                    Assert.AreEqual(Refusal.None, host.Take(Foot, who.Bag));
                else
                {
                    world.World[new Spot(32, 0)] = default;
                    world.Objects.LetGo(new Spot(32, 0), world.Loose);
                }
            }, (copy, bag, after) =>
            {
                Assert.AreEqual(after ? 0 : 2, copy.Objects[Foot]?.Shelf.Waiting.Count ?? 0);
                Assert.AreEqual(after && take ? 2 : 0, bag.CountOf(ItemKind.RestPotion));
                Assert.AreEqual(after && !take ? 2 : 0, copy.Loose.Ids.Select(id => copy.Loose[id])
                    .Where(stack => stack.Kind == ItemKind.RestPotion).Sum(stack => stack.Count));
            });
        }

        [Test]
        public void ASharedChestAndTheShelfAreCopiedAtTheSameInstant()
        {
            world.Objects.Put(new WorldObject(ItemKind.HouseChest, ChestAt));
            Chest chest = world.Objects[ChestAt].Chest;
            chest.Put(0, new Stack(ItemKind.Glass, 2));
            chest.Put(1, new Stack(ItemKind.Lampcap, 2));
            chest.Put(2, new Stack(ItemKind.Glowbud, 1));
            CopyAcross(() => Assert.AreEqual(Refusal.None, host.Start(Foot, Rest, Here, who.Bag)), (copy, bag, after) =>
            {
                Assert.AreEqual(after, copy.Objects[ChestAt].Chest.IsEmpty);
                Assert.AreEqual(!after, copy.Objects[Foot].Shelf.IsEmpty);
                Assert.AreEqual(after ? 5 : 0, copy.Objects[Foot].Shelf.Paid.Sum(stack => stack.Count));
            });
        }

        // Recompute both check numbers so that a malformed Shelf reaches the reader.
        private static byte[] Closed(IEnumerable<byte> data)
        {
            byte[] bytes = data.ToArray();
            uint number = 2166136261;
            foreach (byte b in bytes)
                number = unchecked((number ^ b) * 16777619);
            return bytes.Concat(BitConverter.GetBytes(number)).ToArray();
        }

        // One object. Header (4), kind, x, y, height, marks (5), placed Thing (6), then the Shelf.
        private const int State = 15, Stacks = State + 5, First = Stacks + 1;

        private static (int At, int Length) Record(byte[] file)
        {
            byte[] header = { (byte)'O', 2, 1, 0, (byte)ObjectKind.BrewingShelf };
            int at = Enumerable.Range(4, file.Length - 8).Single(i => file.AsSpan(i, header.Length).SequenceEqual(header));
            return (at, BitConverter.ToInt32(file, at - 4));
        }

        private byte[] Changed(Func<byte[], IEnumerable<byte>> change, byte version = 24)
        {
            byte[] file = disk.Files[Name].ToArray();
            file[5] = version;
            (int at, int length) = Record(file);
            byte[] record = Closed(change(file.Skip(at).Take(length - 4).ToArray()));
            return Closed(file.Take(at - 4).Concat(BitConverter.GetBytes(record.Length)).Concat(record)
                .Concat(file.Skip(at + length).SkipLast(4)));
        }

        private void Refused(Func<byte[], IEnumerable<byte>> change, byte version = 24)
        {
            var bad = new PretendDisk(new Dictionary<string, byte[]> { [Name] = Changed(change, version) });
            Assert.AreEqual(SaveRefusal.Damaged, Assert.Throws<SaveRefusedException>(() => new Saves(bad).OpenWorld(world.Id)).Why);
        }

        private static byte[] Set(byte[] bytes, int at, byte value)
        {
            bytes[at] = value;
            return bytes;
        }

        [Test]
        public void OnlyTheRestRecipeAndExactlyWhatItCostsMayBrew()
        {
            Start();
            new Saves(disk).Save(world, Today);
            Refused(b => Set(b, State, 3));
            Refused(b => Set(b, State + 1, (byte)(Rest + 1)));
            Refused(b => Set(b, Stacks, 6));
            Refused(b => Set(b, First + 1, (byte)ItemKind.Stone));
            Refused(b => Set(b, First, 2)); // an extra Glass
            Refused(b => Set(b, First + 14, 1)); // a Lampcap short
            Refused(b => Set(b, First + 3, 0)); // no such stage
            Refused(b => Set(b, Stacks, 3).Take(First + 21).Concat(b.TakeLast(8))); // no Glowbud
            Refused(b => Set(b, Stacks, 5).Take(First + 28).Concat(b.Skip(First).Take(7)).Concat(b.TakeLast(8)));
            Refused(b => b.SkipLast(1));
            Refused(b => b.Append((byte)0));
        }

        [Test]
        public void OnlyTimeLeftOnTheClockIsRead()
        {
            Start();
            new Saves(disk).Save(world, Today);
            foreach (double left in new[] { -1, 0, 60.001, double.NaN, double.PositiveInfinity, double.NegativeInfinity })
                Refused(b => b.SkipLast(8).Concat(BitConverter.GetBytes(left)));
        }

        [Test]
        public void AFinishedBatchIsOneOrTwoRestPotions()
        {
            Start();
            host.Passes(60);
            new Saves(disk).Save(world, Today);
            Refused(b => Set(b, State + 1, 0));
            Refused(b => Set(b, State + 1, 3));
            Refused(b => Set(b, State + 2, (byte)ItemKind.Glass));
            Refused(b => Set(b, State + 4, 0));
            Refused(b => Set(b, State + 6, 1)); // a dyed output cannot come from this recipe
        }

        [Test]
        public void AnOldFileCannotHaveAShelfAndOnlyPlayersPlaceThem()
        {
            new Saves(disk).Save(world, Today);
            Assert.IsTrue(Reopen().Objects[Foot].Shelf.IsEmpty);
            Refused(b => b, 22);
            Refused(b => Set(b, 1, 1).Take(State)); // version 1, no state
            Refused(b => Set(b, 1, 1)); // a Shelf record disguised as old data
            Refused(b => Set(b, 8, 0).Take(9).Concat(b.Skip(State))); // made by the World
            Refused(b => world.Objects.Pack(Chunk.Of(Foot)).SkipLast(4));
            Shelf before = Shelf;
            (int at, int length) = Record(disk.Files[Name]);
            byte[] record = disk.Files[Name].Skip(at).Take(length).ToArray();
            Assert.Throws<System.IO.InvalidDataException>(() => world.Objects.Unpack(Chunk.Of(Foot), record));
            Assert.AreSame(before, Shelf);
        }

        [Test]
        public void ShelfWireRequiresItsOwnFormatANumberAndAFiniteDeadline()
        {
            Start();
            Chunk chunk = Chunk.Of(Foot);
            byte[] record = world.Objects.Pack(chunk).SkipLast(4).ToArray();
            Shelf before = Shelf;
            void Reject(IEnumerable<byte> bad)
            {
                Assert.Throws<System.IO.InvalidDataException>(() => world.Objects.Unpack(chunk, Closed(bad)));
                Assert.AreSame(before, Shelf);
            }
            Reject(Set(record.ToArray(), 1, 1).Take(State));
            Reject(Set(record.ToArray(), 8, 0).Take(9).Concat(record.Skip(State)));
            foreach (int number in new[] { 0, -1 })
                Reject(record.Take(State).Concat(BitConverter.GetBytes(number)).Concat(record.Skip(State + 4)));
            foreach (double until in new[] { double.NaN, double.NegativeInfinity, double.PositiveInfinity })
                Reject(record.SkipLast(8).Concat(BitConverter.GetBytes(until)));
            Reject(record.SkipLast(1));
            Reject(record.Append((byte)0));
        }

        [Test]
        public void ACorruptClockFallsBackToThePreviousGoodBatch()
        {
            Start();
            var saves = new Saves(disk);
            host.Passes(20);
            saves.Save(world, Today);
            host.Passes(10);
            saves.Save(world, Today.AddMinutes(1));
            disk.Files[Name] = Changed(b => b.SkipLast(8).Concat(BitConverter.GetBytes(double.NaN)));
            var opened = new Saves(disk).OpenWorld(world.Id);
            Assert.AreEqual(OpenedAs.OlderCopy, opened.As);
            Assert.AreEqual(40, opened.It.Objects[Foot].Shelf.Left);
        }
    }
}
