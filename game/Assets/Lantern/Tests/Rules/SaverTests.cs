using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class SaverTests
    {
        private static readonly Guid Id = new Guid("0f8fad5b-d9cb-469f-a165-70867728950e");
        private static readonly DateTime Evening = new DateTime(2026, 12, 24, 20, 30, 0, DateTimeKind.Utc);

        private PretendDisk disk;
        private Saves saves;
        private SavedCharacter character;
        private SavedWorld world;
        private Saver saver;

        /// <summary>Four Chunks across and three up, those at the edges only partly inside: stone below, air above.</summary>
        [SetUp]
        public void AnEvening()
        {
            disk = new PretendDisk();
            saves = new Saves(disk);
            character = new SavedCharacter(Id, "Wren", new Bag());
            world = new SavedWorld(Id, "Old Harbour", new World(100, 70));
            for (int y = 0; y < 40; y++)
                for (int x = 0; x < 100; x++)
                    world.World[new Spot(x, y)] = new Block(BlockKind.Stone, wall: WallKind.Stone);
            world.Objects.Put(new WorldObject(ItemKind.Chest, ChestSpot));
            character.Bag.Add(new Stack(ItemKind.Lamp, 1));
            world.Visits.Enter(character, Guid.NewGuid());
            saver = new Saver(saves, character, world);
        }

        private static readonly Spot ChestSpot = new Spot(50, 40);

        /// <summary>Everything that is saved, as text, so that two moments can be compared.</summary>
        private static string Moment(SavedCharacter character, SavedWorld world) =>
            $"{character.Name} {character.SecondsPlayed} {Convert.ToBase64String(character.Bag.Pack())}\n"
            + $"{world.Name} {world.SecondsPlayed} {string.Join(" ", world.World.Chunks.Select(chunk => Convert.ToBase64String(world.World.Pack(chunk))))}\n"
            + string.Join(" ", world.World.Chunks.Select(chunk => Convert.ToBase64String(world.Objects.Pack(chunk))));

        private string Now => Moment(character, world);

        private string OnDisk()
        {
            var again = new Saves(new PretendDisk(disk.Files));
            return Moment(again.OpenCharacter(Id).It, again.OpenWorld(Id).It);
        }

        /// <summary>
        /// Digs a stone into the bag, or places one out of it. And a lamp goes from the bag into the chest, or back: it
        /// must never be saved in both.
        /// </summary>
        private void MoveAStone(Random random)
        {
            var spot = new Spot(random.Next(100), random.Next(40));
            Block block = world.World[spot];
            if (block.Kind == BlockKind.Stone)
            {
                Assert.IsTrue(character.Bag.Add(Item.Dug(block)).IsNothing);
                world.World[spot] = block.Dug();
            }
            else
            {
                int place = Enumerable.Range(1, Bag.Places - 1).First(i => character.Bag[i].Kind == ItemKind.Stone);
                Assert.IsTrue(character.Bag.Use(place, character.Bag[place].Thing));
                world.World[spot] = block.Placed(BlockKind.Stone);
            }
            Chest chest = world.Objects[ChestSpot].Chest;
            if (chest.IsEmpty)
                Assert.IsTrue(chest.Send(character.Bag, Place.InBag(Enumerable.Range(1, Bag.Places - 1).First(i => character.Bag[i].Kind == ItemKind.Lamp)), ItemKind.Lamp));
            else
                Assert.AreEqual(1, chest.TakeAll(character.Bag));
            character.SecondsPlayed++;
            world.SecondsPlayed++;
        }

        private void Until(Saving saving)
        {
            for (int tries = 0; !saving.IsOver; tries++)
            {
                Assert.Less(tries, 5000, "It never ended.");
                saver.Continue(Evening, 100);
                Thread.Sleep(1);
            }
        }

        // One moment

        [Test]
        public void WhatIsDugWhileASaveIsMadeIsNotInIt([Range(1, 20)] int seed)
        {
            var random = new Random(seed);
            for (int save = 0; save < 4; save++)
            {
                for (int i = random.Next(4); i > 0; i--)
                    MoveAStone(random);
                Saving saving = saver.Ask();
                string moment = Now;
                saver.Continue(Evening, 1);
                while (saver.ChunksLeft > 0)
                {
                    for (int i = random.Next(6); i > 0; i--)
                        MoveAStone(random);
                    saver.Continue(Evening, 1);
                }
                for (int i = random.Next(6); i > 0; i--)
                    MoveAStone(random);

                Until(saving);

                Assert.IsNull(saving.Wrong);
                Assert.AreEqual(moment, OnDisk(), $"save {save}");
            }
        }

        [Test]
        public void WhatIsDugWhileTheFilesAreWrittenIsNotInThemEither()
        {
            using var written = new ManualResetEventSlim();
            using var begun = new ManualResetEventSlim();
            disk.Before = _ =>
            {
                begun.Set();
                Assert.IsTrue(written.Wait(10_000));
            };
            Saving saving = saver.Ask();
            string moment = Now;
            saver.Continue(Evening, 100);
            Assert.IsTrue(begun.Wait(10_000));
            for (int i = 0; i < 50; i++)
                MoveAStone(new Random(i));
            Assert.IsFalse(saving.IsOver);
            written.Set();

            Until(saving);

            Assert.AreEqual(moment, OnDisk());
            Saving next = saver.Ask();
            moment = Now;
            Until(next);
            Assert.AreEqual(moment, OnDisk(), "The next one has it all.");
        }

        [Test]
        public void NothingIsWrittenBeforeAllIsCopiedAndTheWorldGoesFirst()
        {
            saver.Ask();
            while (true)
            {
                saver.Continue(Evening, 1);
                if (saver.ChunksLeft == 0)
                    break;
                Assert.AreEqual(0, disk.Steps.Count);
            }
            saver.Finish(Evening);

            int lastOfWorld = disk.Steps.FindLastIndex(step => step.Contains(".world"));
            int firstOfCharacter = disk.Steps.FindIndex(step => step.Contains(".character"));
            Assert.That(lastOfWorld, Is.GreaterThanOrEqualTo(0));
            Assert.That(firstOfCharacter, Is.GreaterThan(lastOfWorld));
        }

        // Little at a time

        [Test]
        public void OnePictureCopiesNoMoreThanItMay()
        {
            saver.Ask();
            Assert.AreEqual(0, saver.ChunksLeft, "It begins with the next picture.");
            for (int left = 11; left >= 0; left--)
            {
                saver.Continue(Evening, 1);
                Assert.AreEqual(left, saver.ChunksLeft);
            }
            saver.Finish(Evening);
        }

        /// <summary>Else the clean-up of memory would stop the game, which this is all about.</summary>
        [Test]
        public void TheNextSaveUsesTheSameMemoryForItsCopies()
        {
            long Taken()
            {
                foreach (Chunk chunk in world.World.Chunks)
                    world.World[chunk.Corner] = new Block(world.World[chunk.Corner].Kind == BlockKind.Timber ? BlockKind.Stone : BlockKind.Timber);
                saver.Ask();
                long before = GC.GetAllocatedBytesForCurrentThread();
                saver.Continue(Evening, 11);
                long taken = GC.GetAllocatedBytesForCurrentThread() - before;
                Assert.AreEqual(1, saver.ChunksLeft);
                saver.Finish(Evening);
                Assert.AreEqual(Now, OnDisk());
                return taken;
            }

            // A Chunk is 6 KB, and all but the copies takes 26.3 KB, always the same. An empty part more takes about 1 KB: one new copy is too much, a part or two are not.
            Assert.Greater(Taken(), 60_000);
            // The middle one of five: once on GitHub .NET counted 24 KB more in a single save, which were no copies.
            // Saves that do not use the same memory show it in every one.
            long[] later = Enumerable.Range(0, 5).Select(i => Taken()).OrderBy(taken => taken).ToArray();
            Assert.Less(later[2], 29_000, string.Join(", ", later));
        }

        [Test]
        public void PaintTheBagAndTheOpenPotAreOfOneMoment()
        {
            var at = new Spot(99, 39);
            world.World[at] = world.World[at].Painted(27);
            character.PaintPots[27] = 17;
            saver.Ask();
            saver.Continue(Evening, 1);
            Assert.Greater(saver.ChunksLeft, 0);
            world.World[at] = world.World[at].WallPainted(27);
            character.PaintPots[27]--;
            character.Bag.Add(new Stack(ItemKind.Stone, 1));
            saver.Finish(Evening);

            var again = new Saves(new PretendDisk(disk.Files));
            var ground = again.OpenWorld(Id).It;
            var player = again.OpenCharacter(Id).It;
            Assert.AreEqual(27, ground.World[at].Paint);
            Assert.AreEqual(0, ground.World[at].WallPaint);
            Assert.AreEqual(17, player.PaintPots[27]);
            Assert.AreEqual(0, player.Bag.CountOf(ItemKind.Stone));
            Assert.AreEqual(Entered.AsKept, ground.Visits.Enter(character: player, visit: Guid.NewGuid()));
            Assert.AreEqual(17, player.PaintPots[27]);
        }

        [Test]
        public void OnlyWhatChangedIsCopiedAgain()
        {
            saver.Ask();
            saver.Finish(Evening);
            var spots = new[] { new Spot(0, 0), new Spot(99, 69), new Spot(1, 1) };
            foreach (Spot spot in spots)
                world.World[spot] = new Block(BlockKind.Timber);
            string moment = Now;

            saver.Ask();
            saver.Continue(Evening, 1);
            Assert.AreEqual(1, saver.ChunksLeft, "Two Chunks changed.");
            saver.Finish(Evening);

            Assert.AreEqual(moment, OnDisk());
        }

        [Test]
        public void AWorldFromAFileIsNotCopiedAgainEither()
        {
            saves.Save(character, world, Evening);
            saves = new Saves(disk);
            character = saves.OpenCharacter(Id).It;
            world = saves.OpenWorld(Id).It;
            world.Visits.Enter(character, Guid.NewGuid());
            saver = new Saver(saves, character, world);
            world.World[new Spot(50, 50)] = new Block(BlockKind.Timber);
            string moment = Now;

            saver.Ask();
            saver.Continue(Evening, 1);
            Assert.AreEqual(0, saver.ChunksLeft);
            saver.Finish(Evening);

            Assert.AreEqual(moment, OnDisk());
        }

        [Test]
        public void ASaveWithoutTheSaverHasEveryChangeToo()
        {
            for (int i = 0; i < 5; i++)
            {
                MoveAStone(new Random(i));
                saves.Save(character, world, Evening);
                Assert.AreEqual(Now, OnDisk());
                MoveAStone(new Random(i + 100));
                saver.Ask();
                saver.Finish(Evening);
                Assert.AreEqual(Now, OnDisk());
            }
        }

        [Test]
        public void TheFilesAreTheSameAsWithoutTheSaver()
        {
            var plain = new PretendDisk();
            var visit = Guid.NewGuid();
            var wren = new SavedCharacter(Id, "Wren", new Bag());
            var harbour = new SavedWorld(Id, "Old Harbour", world.World);
            harbour.Visits.Enter(wren, visit);
            new Saves(plain).Save(wren, harbour, Evening);
            character = new SavedCharacter(Id, "Wren", new Bag());
            world = new SavedWorld(Id, "Old Harbour", world.World);
            world.Visits.Enter(character, visit);
            saver = new Saver(saves, character, world);

            saver.Ask();
            saver.Finish(Evening);

            foreach (string name in plain.Files.Keys)
                Assert.AreEqual(plain.Files[name], disk.Files[name], name);
        }

        // One result for each

        [Test]
        public void WhoAsksWhileOneRunsGetsTheNextOne()
        {
            Saving first = saver.Ask();
            Assert.AreSame(first, saver.Ask(), "It has not begun, so it will hold this too.");
            saver.Continue(Evening, 1);
            string firstMoment = Now;
            MoveAStone(new Random(1));

            Saving second = saver.Ask();
            Assert.AreNotSame(first, second);
            Assert.AreSame(second, saver.Ask());
            Until(first);
            Assert.IsFalse(second.IsOver);
            Assert.AreEqual(firstMoment, OnDisk());

            string secondMoment = Now;
            Until(second);
            Assert.AreEqual(secondMoment, OnDisk());
            Assert.AreNotSame(second, saver.Ask(), "It is over.");
        }

        [Test]
        public void AFullDiskIsToldAndTheOneThatWaitsStillGoesOn()
        {
            bool full = true;
            disk.Before = _ =>
            {
                if (full)
                    throw new IOException("The disk is full.");
            };
            Saving failed = saver.Ask();
            saver.Continue(Evening, 1);
            Saving next = saver.Ask();
            Until(failed);
            Assert.IsInstanceOf<IOException>(failed.Wrong);
            Assert.AreEqual("The disk is full.", failed.Wrong.Message);

            full = false;
            string moment = Now;
            Until(next);
            Assert.IsNull(next.Wrong);
            Assert.AreEqual(moment, OnDisk());
        }

        [Test]
        public void ARefusalIsToldToo()
        {
            saves.Save(character, world, Evening);
            var other = new Saves(disk);
            SavedCharacter elsewhere = other.OpenCharacter(Id).It;
            other.Save(elsewhere, Evening);

            Saving saving = saver.Ask();
            Until(saving);

            Assert.AreEqual(SaveRefusal.SavedElsewhere, ((SaveRefusedException)saving.Wrong).Why);
        }

        [Test]
        public void LeavingWaitsForEverySaveThatWasAskedFor()
        {
            disk.Before = _ => Thread.Sleep(5);
            Saving first = saver.Ask();
            saver.Continue(Evening, 1);
            MoveAStone(new Random(1));
            Saving second = saver.Ask();
            string moment = Now;

            saver.Finish(Evening);

            Assert.IsTrue(first.IsOver && second.IsOver);
            Assert.IsNull(first.Wrong ?? second.Wrong);
            Assert.AreEqual(moment, OnDisk());

            int steps = disk.Steps.Count;
            saver.Finish(Evening);
            saver.Continue(Evening);
            Assert.AreEqual(steps, disk.Steps.Count, "Nobody asked again.");
        }

        [Test]
        public void LeavingWithAFullDiskEndsToo()
        {
            disk.Before = _ => throw new IOException("The disk is full.");
            Saving saving = saver.Ask();

            saver.Finish(Evening);

            Assert.IsTrue(saving.IsOver);
            Assert.IsInstanceOf<IOException>(saving.Wrong);
        }

        [Test]
        public void TheTimeInTheFileIsThatOfTheMoment()
        {
            saver.Ask();
            saver.Continue(Evening, 1);
            saver.Finish(Evening.AddHours(1));

            Assert.AreEqual(Evening, saves.OpenWorld(Id).SavedAt);
            Assert.AreEqual(Evening, saves.OpenCharacter(Id).SavedAt);
        }

        [Test]
        public void AGuestHasOnlyTheirCharacterToSave()
        {
            character = new SavedCharacter(Id, "Wren", new Bag());
            character.Bag.Add(new Stack(ItemKind.Stone, 5));
            saver = new Saver(saves, character);
            saver.Ask();
            saver.Finish(Evening);

            Assert.AreEqual(5, saves.OpenCharacter(Id).It.Bag.CountOf(ItemKind.Stone));
            Assert.AreEqual(0, saves.ListWorlds().Count);
        }

        // Mistakes of the caller

        [Test]
        public void WhileItWorksNobodyElseSavesTheSame()
        {
            saver.Ask();
            saver.Continue(Evening, 1);
            int steps = disk.Steps.Count;

            // Other Saves, or it would be them that refuse.
            var others = new Saves(disk);
            Assert.Throws<InvalidOperationException>(() => others.Save(world, Evening));
            Assert.Throws<InvalidOperationException>(() => others.Save(character, Evening));
            var second = new Saver(others, character, world);
            second.Ask();
            Assert.Throws<InvalidOperationException>(() => second.Continue(Evening, 1));
            var reed = new SavedCharacter(Guid.NewGuid(), "Reed", new Bag());
            var copy = new SavedWorld(Guid.NewGuid(), "Copy", world.World);
            copy.Visits.Enter(reed, Guid.NewGuid());
            var sameWorld = new Saver(others, reed, copy);
            sameWorld.Ask();
            Assert.Throws<InvalidOperationException>(() => sameWorld.Continue(Evening, 1));
            Assert.AreEqual(steps, disk.Steps.Count);

            saver.Finish(Evening);
            saves.Save(character, world, Evening);
            Assert.AreEqual(Now, OnDisk());
        }

        [Test]
        public void WhileItWorksNobodyElseUsesTheSameSaves()
        {
            var reed = new SavedCharacter(Guid.NewGuid(), "Reed", new Bag());
            saves.Save(reed, Evening);
            saver.Ask();
            saver.Continue(Evening, 1);
            int steps = disk.Steps.Count;

            Assert.Throws<InvalidOperationException>(() => saves.ListWorlds());
            Assert.Throws<InvalidOperationException>(() => saves.ListCharacters());
            Assert.Throws<InvalidOperationException>(() => saves.OpenWorld(Id));
            Assert.Throws<InvalidOperationException>(() => saves.OpenCharacter(reed.Id));
            Assert.Throws<InvalidOperationException>(() => saves.Save(reed, Evening));
            var other = new Saver(saves, reed);
            Saving waits = other.Ask();
            Assert.Throws<InvalidOperationException>(() => other.Continue(Evening));
            Assert.AreEqual(steps, disk.Steps.Count);

            saver.Finish(Evening);
            other.Finish(Evening);
            Assert.IsTrue(waits.IsOver && waits.Wrong == null);
            Assert.AreEqual(2, saves.ListCharacters().Count);
        }

        [Test]
        public void HowOftenItWasSavedIsNotInAPackedCharacter()
        {
            // The other thread counts it up while the game may be packing.
            var reed = new SavedCharacter(Guid.NewGuid(), "Reed", new Bag());
            byte[] before = reed.Pack();
            saves.Save(reed, Evening);
            CollectionAssert.AreEqual(before, reed.Pack());
        }

        [Test]
        public void NorDoesAnotherSaverWhileTheFilesAreWritten()
        {
            using var written = new ManualResetEventSlim();
            disk.Before = _ => Assert.IsTrue(written.Wait(10_000));
            Saving saving = saver.Ask();
            saver.Continue(Evening, 100);
            Assert.AreEqual(0, saver.ChunksLeft, "The World itself is free again.");
            var reed = new SavedCharacter(Guid.NewGuid(), "Reed", new Bag());
            world.Visits.Enter(reed, Guid.NewGuid());

            foreach (Saver other in new[] { new Saver(new Saves(disk), character), new Saver(new Saves(disk), reed, world) })
            {
                other.Ask();
                Assert.Throws<InvalidOperationException>(() => other.Continue(Evening));
            }

            written.Set();
            Until(saving);
            Assert.IsNull(saving.Wrong);
        }

        [Test]
        public void WhatMakesNoSenseIsRefusedAtOnce()
        {
            Assert.Throws<ArgumentNullException>(() => new Saver(null, character));
            Assert.Throws<ArgumentNullException>(() => new Saver(saves, null, world));
            Assert.AreEqual(SaveRefusal.Visitor, Assert.Throws<SaveRefusedException>(() => new Saver(saves, SavedCharacter.Visitor(new SavedCharacter(Id, "Wren", new Bag()).Pack()), world)).Why);
            Assert.Throws<ArgumentException>(() => new Saver(saves, new SavedCharacter(Guid.NewGuid(), "Reed", new Bag()), world), "never entered");
            Assert.Throws<ArgumentException>(() => saver.Continue(Evening.ToLocalTime()));
            Assert.Throws<ArgumentException>(() => saver.Finish(Evening.ToLocalTime()));
            Assert.Throws<ArgumentOutOfRangeException>(() => saver.Continue(Evening, 0));
        }
    }
}
