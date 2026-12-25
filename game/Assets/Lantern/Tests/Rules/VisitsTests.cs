using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>
    /// Two PCs hold a copy of a visiting character, and either may crash. The copy that fits the World counts, as long
    /// as the character has not played anywhere else since (decision 58).
    /// </summary>
    public sealed class VisitsTests
    {
        private static readonly DateTime Evening = new DateTime(2026, 12, 24, 20, 30, 0, DateTimeKind.Utc);

        private SavedWorld harbour;
        private SavedCharacter guest, visitor;

        [SetUp]
        public void AWorldAndAGuestWithFiveStones()
        {
            harbour = NewWorld("Old Harbour");
            guest = NewCharacter("Reed", 5);
        }

        private static SavedCharacter NewCharacter(string name, int stones)
        {
            var bag = new Bag();
            if (stones > 0)
                bag.Add(new Stack(ItemKind.Stone, stones));
            return new SavedCharacter(Guid.NewGuid(), name, bag);
        }

        /// <summary>400 stones, and air above them.</summary>
        private static SavedWorld NewWorld(string name)
        {
            var world = new World(40, 35);
            for (int y = 0; y < 10; y++)
                for (int x = 0; x < 40; x++)
                    world[new Spot(x, y)] = new Block(BlockKind.Stone);
            return new SavedWorld(Guid.NewGuid(), name, world);
        }

        private static int Stones(SavedCharacter character) => character.Bag.CountOf(ItemKind.Stone);

        private static int Stones(SavedWorld world)
        {
            int count = world.Objects.All.Where(it => it.Chest != null)
                .SelectMany(it => Enumerable.Range(0, Chest.Places).Select(place => it.Chest[place]))
                .Concat(world.Loose.Ids.Select(id => world.Loose[id]))
                .Where(stack => stack.Kind == ItemKind.Stone).Sum(stack => stack.Count);
            for (int y = 0; y < 35; y++)
                for (int x = 0; x < 40; x++)
                    if (world.World[new Spot(x, y)].Kind == BlockKind.Stone)
                        count++;
            return count;
        }

        /// <summary>The Guest's PC sends the character, and the Host lets it in. Gives back the visit.</summary>
        private Guid Join(SavedWorld world, Entered expected)
        {
            var visit = Guid.NewGuid();
            visitor = SavedCharacter.Visitor(guest.Pack());
            Assert.AreEqual(expected, world.Visits.Enter(visitor, visit));
            guest.StartVisit(visit, visitor.Pack());
            return visit;
        }

        /// <summary>What the Guest's PC would find in its file after a crash, if it had saved just now.</summary>
        private static SavedCharacter Copy(SavedCharacter character)
        {
            var disk = new PretendDisk();
            new Saves(disk).Save(character, Evening);
            return new Saves(disk).OpenCharacter(character.Id).It;
        }

        private static SavedWorld SavedAndOpened(SavedWorld world)
        {
            var disk = new PretendDisk();
            new Saves(disk).Save(world, Evening);
            return new Saves(disk).OpenWorld(world.Id).It;
        }

        private static void Refused(SaveRefusal why, TestDelegate what) =>
            Assert.AreEqual(why, Assert.Throws<SaveRefusedException>(what).Why);

        // Coming and coming back

        [Test]
        public void WhoComesForTheFirstTimeIsAsTheyCame()
        {
            Guid visit = Join(harbour, Entered.AsBrought);

            Assert.IsTrue(harbour.Visits.IsHere(guest.Id));
            Assert.AreEqual((5, 5), (Stones(visitor), Stones(guest)));
            Assert.AreEqual(Guid.Empty, guest.Visit, "The file does not carry it yet.");
            guest.VisitIsSaved(visit);
            Assert.AreEqual(visit, guest.Visit);
            guest.VisitIsSaved(Guid.Empty);
            Assert.AreEqual(visit, guest.Visit);
        }

        [Test]
        public void WhoComesStraightBackGetsWhatTheWorldKept()
        {
            guest.VisitIsSaved(Join(harbour, Entered.AsBrought));
            SavedCharacter older = Copy(guest);
            visitor.Bag.Add(new Stack(ItemKind.Stone, 4));
            harbour.Visits.Leave(guest.Id);
            Assert.IsFalse(harbour.Visits.IsHere(guest.Id));

            guest = older;
            Join(SavedAndOpened(harbour), Entered.AsKept);

            Assert.AreEqual((9, 9), (Stones(visitor), Stones(guest)));
        }

        [Test]
        public void ALaterFileOfTheSameVisitDoesNotCountEither()
        {
            guest.VisitIsSaved(Join(harbour, Entered.AsBrought));
            SavedWorld older = SavedAndOpened(harbour);
            guest.Bag.Add(new Stack(ItemKind.Stone, 4));

            Join(older, Entered.AsKept);

            Assert.AreEqual((5, 5), (Stones(visitor), Stones(guest)), "The World went back, and the bag with it.");
        }

        [Test]
        public void WhoseFileDoesNotKnowOfTheVisitYetIsKnownByTheOneBefore([Values(0, 1, 3)] int savesOfTheHost)
        {
            guest.VisitIsSaved(Join(harbour, Entered.AsBrought));
            harbour.Visits.Leave(guest.Id);
            SavedCharacter file = Copy(guest);
            Join(harbour, Entered.AsKept);
            visitor.Bag.Add(new Stack(ItemKind.Stone, 4));
            for (int i = 0; i < savesOfTheHost; i++)
                harbour = SavedAndOpened(harbour);
            if (savesOfTheHost == 0)
                harbour.Visits.Leave(guest.Id);

            // The Guest's PC crashed before it saved anything.
            guest = file;
            Join(harbour, Entered.AsKept);

            Assert.AreEqual(9, Stones(visitor));
        }

        [Test]
        public void WhoHasPlayedElsewhereSinceKeepsTheirOwn()
        {
            guest.VisitIsSaved(Join(harbour, Entered.AsBrought));
            visitor.Bag.Add(new Stack(ItemKind.Stone, 4));
            harbour.Visits.Leave(guest.Id);
            SavedWorld elsewhere = NewWorld("Elsewhere");
            guest.VisitIsSaved(Join(elsewhere, Entered.AsBrought));
            elsewhere.Visits.Leave(guest.Id);
            guest.Bag.Add(new Stack(ItemKind.Stone, 1));

            Join(harbour, Entered.AsBrought);

            Assert.AreEqual((6, 6), (Stones(visitor), Stones(guest)));
            harbour.Visits.Leave(guest.Id);
            guest = Copy(SameCharacter(guest));
            Join(harbour, Entered.AsBrought);
        }

        // The same id and bag, but no visit at all in its file.
        private static SavedCharacter SameCharacter(SavedCharacter character)
        {
            var bag = new Bag();
            bag.Unpack(character.Bag.Pack());
            return new SavedCharacter(character.Id, character.Name, bag);
        }

        [Test]
        public void OnesOwnWorldIsElsewhereToo()
        {
            guest.VisitIsSaved(Join(harbour, Entered.AsBrought));
            harbour.Visits.Leave(guest.Id);
            SavedWorld own = NewWorld("Own");
            own.Visits.Enter(guest, Guid.NewGuid());
            guest.Bag.Add(new Stack(ItemKind.Stone, 2));
            new Saves(new PretendDisk()).Save(guest, own, Evening);

            Join(harbour, Entered.AsBrought);

            Assert.AreEqual(7, Stones(visitor));
        }

        [Test]
        public void WhatWasLearnedIsNeverTakenBack()
        {
            guest.VisitIsSaved(Join(harbour, Entered.AsBrought));
            visitor.SecondsPlayed = 100;
            harbour.Visits.Leave(guest.Id);

            guest.SecondsPlayed = 60;
            guest.VisitIsSaved(Join(harbour, Entered.AsKept));
            Assert.AreEqual((100, 100), (visitor.SecondsPlayed, guest.SecondsPlayed), "The World knew more.");

            harbour.Visits.Leave(guest.Id);
            guest.SecondsPlayed = 170;
            guest.VisitIsSaved(Join(harbour, Entered.AsKept));
            Assert.AreEqual((170, 170), (visitor.SecondsPlayed, guest.SecondsPlayed), "The file knew more.");

            harbour.Visits.Leave(guest.Id);
            SavedCharacter played = SameCharacter(guest);
            SavedWorld own = NewWorld("Own");
            own.Visits.Enter(played, Guid.NewGuid());
            new Saves(new PretendDisk()).Save(played, own, Evening);
            guest = played;
            Join(harbour, Entered.AsBrought);
            Assert.AreEqual((170, 170), (visitor.SecondsPlayed, guest.SecondsPlayed), "Their own bag counts, but the World knew more.");
        }

        [Test]
        public void NobodyIsHereTwice()
        {
            SavedCharacter host = NewCharacter("Wren", 0);
            harbour.Visits.Enter(host, Guid.NewGuid());
            Join(harbour, Entered.AsBrought);
            visitor.Bag.Add(new Stack(ItemKind.Stone, 4));

            SavedCharacter again = SavedCharacter.Visitor(SameCharacter(guest).Pack()), asHost = SavedCharacter.Visitor(SameCharacter(host).Pack());
            Assert.AreEqual(Entered.AlreadyHere, harbour.Visits.Enter(again, Guid.NewGuid()));
            Assert.AreEqual(Entered.AlreadyHere, harbour.Visits.Enter(asHost, Guid.NewGuid()));

            Assert.AreEqual(5, Stones(again));
            harbour.Visits.Leave(guest.Id);
            Assert.AreEqual(Entered.AsKept, harbour.Visits.Enter(again, Guid.NewGuid()));
            Assert.AreEqual(9, Stones(again), "It was the first one that stayed.");
        }

        // The file of the World

        [Test]
        public void TheWorldKeepsTheBagsOfThoseWhoAreHereAndOfThoseWhoLeft()
        {
            SavedCharacter host = NewCharacter("Wren", 1);
            harbour.Visits.Enter(host, Guid.NewGuid());
            guest.VisitIsSaved(Join(harbour, Entered.AsBrought));
            visitor.Bag.Add(new Stack(ItemKind.Stone, 4));
            harbour.Visits.Leave(guest.Id);
            host.Bag.Add(new Stack(ItemKind.Stone, 1));

            SavedWorld opened = SavedAndOpened(SavedAndOpened(harbour));

            Assert.IsFalse(opened.Visits.IsHere(host.Id) || opened.Visits.IsHere(guest.Id), "Everybody has to enter again.");
            Join(opened, Entered.AsKept);
            Assert.AreEqual(9, Stones(visitor));
            SavedCharacter file = SavedCharacter.Visitor(SameCharacter(host).Pack());
            Assert.AreEqual(Entered.AsKept, opened.Visits.Enter(file, Guid.NewGuid()));
            Assert.AreEqual(2, Stones(file));
        }

        [Test]
        public void AWorldWithABrokenOrDoubledVisitIsDamaged()
        {
            Join(harbour, Entered.AsBrought);
            harbour.Visits.Leave(guest.Id);
            var disk = new PretendDisk();
            new Saves(disk).Save(harbour, Evening);
            string name = harbour.Id.ToString("N") + ".world";
            // Behind the visits: the sky from row 0, no objects, no Plan, no finds, nothing loose and no last lamps, all
            // three with their length, the ground from row 0 with no fixed places, the first hour and no bosses.
            byte[] end = new byte[2 + 4 + 1].Concat(new[] { new WorldFinds().Pack(), new LooseItems().Pack(), new LastLamps().Pack() }
                .SelectMany(part => BitConverter.GetBytes(part.Length).Concat(part))).Concat(new byte[3]).Concat(SavedBossesTests.NoneYet).ToArray();
            byte[] whole = disk.Files[name].Take(disk.Files[name].Length - 4 - end.Length).ToArray();
            // Two ids, how long the packed character is, and the character.
            byte[] entry = whole.Skip(whole.Length - 16 - 16 - 4 - visitor.Pack().Length).ToArray();
            int count = whole.Length - entry.Length - 2;
            Assert.AreEqual((1, 0), (whole[count], whole[count + 1]), "This is where their number is.");

            byte[] twice = whole.Concat(entry).ToArray();
            twice[count] = 2;
            byte[] broken = (byte[])whole.Clone();
            broken[broken.Length - 20] ^= 1;
            foreach (byte[] bytes in new[] { twice, broken })
            {
                disk.Files[name] = Closed(bytes.Concat(end).ToArray());
                Refused(SaveRefusal.Damaged, () => new Saves(disk).OpenWorld(harbour.Id));
            }
            disk.Files[name] = Closed(whole.Concat(end).ToArray());
            Assert.AreEqual(harbour.Id, new Saves(disk).OpenWorld(harbour.Id).It.Id);
        }

        private static byte[] Closed(byte[] bytes)
        {
            uint number = 2166136261;
            foreach (byte one in bytes)
                number = unchecked((number ^ one) * 16777619);
            return bytes.Concat(BitConverter.GetBytes(number)).ToArray();
        }

        // Who may save, and when

        [Test]
        public void TheGuestsPCSavesNothingBeforeTheHostHas()
        {
            var disk = new PretendDisk();
            var saves = new Saves(disk);
            Guid visit = Join(harbour, Entered.AsBrought);
            guest.VisitIsSaved(Guid.NewGuid()); // Of another visit, that came late.

            Refused(SaveRefusal.VisitNotSaved, () => saves.Save(guest, Evening));
            var saver = new Saver(saves, guest);
            Saving saving = saver.Ask();
            saver.Finish(Evening);
            Assert.AreEqual(SaveRefusal.VisitNotSaved, ((SaveRefusedException)saving.Wrong).Why);
            Assert.AreEqual(0, disk.Steps.Count);

            guest.VisitIsSaved(visit);
            saving = saver.Ask();
            saver.Finish(Evening);
            Assert.IsNull(saving.Wrong);
            Assert.AreEqual(visit, saves.OpenCharacter(guest.Id).It.Visit);
        }

        [Test]
        public void ASaveTellsWhoseVisitsAreOnTheDisk()
        {
            var disk = new PretendDisk();
            var saves = new Saves(disk);
            SavedCharacter host = NewCharacter("Wren", 0);
            Guid own = Guid.NewGuid();
            harbour.Visits.Enter(host, own);
            var saver = new Saver(saves, host, harbour);
            disk.Before = _ => throw new IOException("The disk is full.");
            Saving failed = saver.Ask();
            saver.Finish(Evening);
            CollectionAssert.IsEmpty(failed.VisitsSaved);
            Assert.AreEqual(Guid.Empty, host.Visit);

            disk.Before = step =>
            {
                if (step.Contains(".character"))
                    throw new IOException("Held by another program.");
            };
            Saving half = saver.Ask();
            saver.Continue(Evening, 1);
            Guid late = Join(harbour, Entered.AsBrought);
            CollectionAssert.IsEmpty(half.VisitsSaved);
            while (!half.IsOver)
                saver.Continue(Evening, 100);
            Assert.IsInstanceOf<IOException>(half.Wrong);
            CollectionAssert.AreEqual(new[] { own }, half.VisitsSaved, "The World is saved, but without the one who came late.");
            Assert.AreEqual(own, host.Visit);
            Assert.AreEqual(Entered.AsBrought, saves.OpenWorld(harbour.Id).It.Visits.Enter(SameCharacter(guest), Guid.NewGuid()), "Nor is their bag in it.");

            disk.Before = _ => { };
            Saving all = saver.Ask();
            saver.Finish(Evening);
            Assert.IsNull(all.Wrong);
            CollectionAssert.AreEquivalent(new[] { own, late }, all.VisitsSaved);

            disk.Before = _ => throw new IOException("The disk is full.");
            failed = saver.Ask();
            saver.Finish(Evening);
            CollectionAssert.IsEmpty(failed.VisitsSaved, "Nothing of the save before is left.");
        }

        [Test]
        public void WhoLeavesWhileASaveRunsHasTheirVisitSavedToo()
        {
            var saves = new Saves(new PretendDisk());
            SavedCharacter host = NewCharacter("Wren", 1);
            Guid own = Guid.NewGuid();
            harbour.Visits.Enter(host, own);
            var saver = new Saver(saves, host, harbour);
            Saving saving = saver.Ask();
            saver.Continue(Evening, 1);

            harbour.Visits.Leave(host.Id);
            Assert.Throws<InvalidOperationException>(() => harbour.Visits.Enter(host, Guid.NewGuid()), "Not before it is known how the last visit ended.");
            Assert.IsFalse(harbour.Visits.IsHere(host.Id));
            saver.Finish(Evening);

            Assert.IsNull(saving.Wrong);
            Assert.AreEqual(own, host.Visit);
            Assert.AreEqual(own, saves.OpenCharacter(host.Id).It.Visit);
            saves.Save(host, Evening);
            Assert.AreEqual(Entered.AsKept, harbour.Visits.Enter(host, Guid.NewGuid()));
        }

        public enum LastSave
        {
            AskedBeforeLeaving,
            AskedAfterLeaving,
            AskedAgainWhileOneRuns,
            WithoutASaver,
        }

        /// <summary>In whichever order the Host leaves and saves, and if the disk fails at any step of the first try.</summary>
        [Test]
        public void TheLastSaveOfAHostWhoLeavesHoldsEverything([Values] LastSave order, [Values] bool savedBefore, [Range(-1, 5)] int failsAt)
        {
            var disk = new PretendDisk();
            var saves = new Saves(disk);
            SavedCharacter host = NewCharacter("Wren", 1);
            harbour.Visits.Enter(host, Guid.NewGuid());
            var saver = new Saver(saves, host, harbour);
            if (savedBefore)
                saves.Save(host, harbour, Evening);
            if (order == LastSave.AskedAgainWhileOneRuns)
            {
                saver.Ask();
                saver.Continue(Evening, 1);
            }
            host.Bag.Add(Item.Dug(harbour.World[new Spot(0, 0)]));
            harbour.World[new Spot(0, 0)] = harbour.World[new Spot(0, 0)].Dug();
            bool fails = failsAt >= 0;
            int step = 0;
            disk.Before = _ =>
            {
                if (fails && step++ == failsAt)
                    throw new IOException("The disk is full.");
            };

            Exception Try()
            {
                if (order == LastSave.WithoutASaver)
                {
                    try
                    {
                        saves.Save(host, harbour, Evening);
                        return null;
                    }
                    catch (IOException wrong)
                    {
                        return wrong;
                    }
                }
                Saving last = saver.Ask();
                if (harbour.Visits.IsHere(host.Id))
                    harbour.Visits.Leave(host.Id);
                saver.Finish(Evening);
                return last.Wrong;
            }

            if (order == LastSave.AskedAfterLeaving || order == LastSave.WithoutASaver)
                harbour.Visits.Leave(host.Id);
            Exception first = Try();
            // With one save running before it, the first six steps are that one's.
            if (order != LastSave.AskedAgainWhileOneRuns)
                Assert.AreEqual(fails, first is IOException);
            fails = false;
            Assert.IsNull(Try(), "Tried again.");

            var after = new Saves(new PretendDisk(disk.Files));
            SavedCharacter character = after.OpenCharacter(host.Id).It;
            SavedWorld world = after.OpenWorld(harbour.Id).It;
            Assert.AreEqual((2, 399), (Stones(character), Stones(world)));
            Assert.AreEqual(Entered.AsKept, world.Visits.Enter(character, Guid.NewGuid()));
            Assert.AreEqual(2, Stones(character));
        }

        /// <summary>The same visit, but the bag of another moment: World and bag would no longer fit together.</summary>
        [Test]
        public void ACharacterOpenedAgainDuringItsVisitIsNotSavedWithTheWorld()
        {
            var saves = new Saves(new PretendDisk());
            SavedCharacter host = NewCharacter("Wren", 1);
            harbour.Visits.Enter(host, Guid.NewGuid());
            saves.Save(host, harbour, Evening);
            SavedCharacter copy = saves.OpenCharacter(host.Id).It;
            Assert.AreEqual(host.Visit, copy.Visit);

            Assert.Throws<ArgumentException>(() => saves.Save(copy, harbour, Evening));
            saves.Save(host, harbour, Evening);
        }

        [Test]
        public void WhoLeftEntersNoOtherWorldBeforeTheOldOneIsSaved()
        {
            var saves = new Saves(new PretendDisk());
            SavedCharacter host = NewCharacter("Wren", 1);
            SavedWorld elsewhere = NewWorld("Elsewhere");
            harbour.Visits.Enter(host, Guid.NewGuid());
            saves.Save(host, harbour, Evening);
            Assert.Throws<InvalidOperationException>(() => elsewhere.Visits.Enter(host, Guid.NewGuid()), "They are still here.");

            // This save begins before they leave, so it does not hold what they did last.
            var saver = new Saver(saves, host, harbour);
            saver.Ask();
            saver.Continue(Evening, 1);
            harbour.Visits.Leave(host.Id);
            saver.Finish(Evening);
            Assert.Throws<InvalidOperationException>(() => elsewhere.Visits.Enter(host, Guid.NewGuid()));
            Assert.IsFalse(elsewhere.Visits.IsHere(host.Id));

            saver.Ask();
            saver.Finish(Evening);
            Assert.AreEqual(Entered.AsBrought, elsewhere.Visits.Enter(host, Guid.NewGuid()));
            Assert.Throws<ArgumentException>(() => saves.Save(host, harbour, Evening), "They belong to the other World now.");
            saver.Ask();
            Assert.Throws<ArgumentException>(() => saver.Finish(Evening), "Nor through the Saver that still waits for the old one.");
            saves.Save(host, elsewhere, Evening);
            saves.Save(harbour, Evening);
            Assert.Throws<InvalidOperationException>(() => harbour.Visits.Enter(host, Guid.NewGuid()), "That save says nothing of where they are now.");
            elsewhere.Visits.Leave(host.Id);
            saves.Save(host, elsewhere, Evening);
            Assert.AreEqual(Entered.AsBrought, harbour.Visits.Enter(host, Guid.NewGuid()), "And back again.");
        }

        [Test]
        public void TheHostsOwnBagAlwaysFitsTheWorldWhereverThePowerGoes([Values] bool withSaver)
        {
            var disk = new PretendDisk();
            SavedCharacter host = NewCharacter("Wren", 0);
            SavedWorld own = NewWorld("Own");
            new Saves(disk).Save(host, Evening);
            new Saves(disk).Save(own, Evening);
            // How often the World was new already and the character's file still old, after digging and after placing.
            var between = new int[2];
            for (int session = 0; session < 3; session++)
            {
                var saves = new Saves(disk);
                host = saves.OpenCharacter(host.Id).It;
                own = saves.OpenWorld(own.Id).It;
                own.Visits.Enter(host, Guid.NewGuid());
                var saver = new Saver(saves, host, own);
                for (int save = 0; save < 4; save++)
                {
                    // Dig two, place one, dig one.
                    bool places = save == 2;
                    int before = Stones(host);
                    var spot = places ? new Spot(session, 20) : new Spot(session, save);
                    if (places)
                    {
                        int place = Enumerable.Range(1, Bag.Places - 1).First(i => host.Bag[i].Kind == ItemKind.Stone);
                        Assert.IsTrue(host.Bag.Use(place, host.Bag[place].Thing));
                        own.World[spot] = own.World[spot].Placed(BlockKind.Stone);
                    }
                    else
                    {
                        host.Bag.Add(Item.Dug(own.World[spot]));
                        own.World[spot] = own.World[spot].Dug();
                    }
                    disk.AfterPowerCut.Clear();
                    if (withSaver)
                    {
                        Saving saving = saver.Ask();
                        saver.Finish(Evening);
                        Assert.IsNull(saving.Wrong);
                    }
                    else
                        saves.Save(host, own, Evening);
                    foreach (Dictionary<string, byte[]> cut in disk.AfterPowerCut)
                    {
                        var after = new Saves(new PretendDisk(cut));
                        SavedCharacter character = after.OpenCharacter(host.Id).It;
                        SavedWorld world = after.OpenWorld(own.Id).It;
                        if (Stones(character) == before && Stones(world) != 400 - before)
                            between[places ? 1 : 0]++;
                        world.Visits.Enter(character, Guid.NewGuid());
                        Assert.AreEqual(400, Stones(character) + Stones(world), $"session {session}, save {save}");
                    }
                }
                own.Visits.Leave(host.Id);
            }
            Assert.That(between, Is.All.GreaterThan(0), "The power never went between the two files.");
        }

        [Test]
        public void WhatMakesNoSenseIsRefused()
        {
            var saves = new Saves(new PretendDisk());
            var visit = Guid.NewGuid();
            Assert.Throws<ArgumentNullException>(() => harbour.Visits.Enter(null, visit));
            Assert.Throws<ArgumentException>(() => harbour.Visits.Enter(guest, Guid.Empty));
            Assert.Throws<ArgumentException>(() => harbour.Visits.Leave(guest.Id), "never came");
            Assert.Throws<ArgumentException>(() => saves.Save(guest, harbour, Evening), "never entered");

            visit = Join(harbour, Entered.AsBrought);
            Assert.Throws<ArgumentException>(() => harbour.Visits.Enter(NewCharacter("Wren", 0), visit), "one visit for each");
            Assert.Throws<ArgumentException>(() => saves.Save(SameCharacter(guest), harbour, Evening), "the same id, but not the one that is here");
            Assert.Throws<InvalidOperationException>(() => guest.Pack(), "Half in a visit, nobody goes to the next.");
            Assert.Throws<InvalidOperationException>(() => guest.StartVisit(Guid.NewGuid(), visitor.Pack()));
            harbour.Visits.Leave(guest.Id);
            Assert.Throws<ArgumentException>(() => harbour.Visits.Leave(guest.Id), "left already");

            SavedCharacter host = NewCharacter("Wren", 0);
            SavedCharacter other = NewCharacter("Wren", 0);
            Assert.Throws<ArgumentException>(() => other.StartVisit(Guid.NewGuid(), visitor.Pack()), "somebody else's");
            Assert.Throws<ArgumentException>(() => other.StartVisit(Guid.Empty, other.Pack()));
            Assert.Throws<InvalidOperationException>(() => visitor.StartVisit(Guid.NewGuid(), visitor.Pack()), "Only on their own PC.");
            Assert.Throws<InvalidOperationException>(() => SavedCharacter.Visitor(other.Pack()).StartVisit(Guid.NewGuid(), other.Pack()), "Before they enter, too.");
        }

        // Whoever crashes

        [Test]
        public void EachItemIsThereExactlyOnceWhoeverCrashes([Range(1, 40)] int seed) => new Evenings(seed, false).Play();

        [Test]
        public void WhoPlaysElsewhereAfterACrashGainsOrLosesAtMostWhatWasNotSaved([Range(1, 40)] int seed) => new Evenings(seed, true).Play();

        /// <summary>
        /// A Host and a Guest who dig, place, share a chest, empty their own found ones, are robbed, take flames, win
        /// weapons, save, leave and crash at any moment, and always come back. Everything either PC knows after a crash
        /// comes from its disk.
        /// </summary>
        private sealed class Evenings
        {
            private readonly Random random;
            private readonly bool maybeElsewhere;
            private readonly Guid harbourId, hostId, guestId, ownId;
            private readonly int stones;

            // Iron and coins only go between a character and what they are owed. So, whatever happens, each has always this many.
            private const int Iron = 20, Coins = 100;
            private static readonly ItemKind[] Weapons = { ItemKind.Springbow, ItemKind.LowNote };

            private Dictionary<string, byte[]> hostsFiles, guestsFiles;

            private PretendDisk hostsDisk, guestsDisk;
            private SavedWorld harbour;
            private SavedCharacter host, visitor, guest;
            private Saver saver;
            private Thefts thefts;

            // How many stones the Guest moved between what is there now and what is in the Host's file, in the Guest's
            // file, and in what the Guest's PC last heard: at most.
            private int fromHostsFile, fromGuestsFile, fromHeard;
            // By how many stones all of it may be wrong, because the Guest played elsewhere after a crash.
            private int mayBeWrong;

            public Evenings(int seed, bool maybeElsewhere)
            {
                random = new Random(seed);
                this.maybeElsewhere = maybeElsewhere;
                SavedWorld world = NewWorld("Old Harbour"), own = NewWorld("Own");
                SavedCharacter wren = NewCharacter("Wren", 3), reed = NewCharacter("Reed", 5);
                foreach (SavedWorld one in new[] { world, own })
                    one.Objects.Put(new WorldObject(ObjectKind.Chest, new Spot(20, 20)));
                foreach (SavedCharacter one in new[] { wren, reed })
                {
                    one.Bag.Add(new Stack(ItemKind.SnipperIron, Iron));
                    one.Coins = Coins;
                }
                (harbourId, hostId, guestId, ownId) = (world.Id, wren.Id, reed.Id, own.Id);
                hostsDisk = new PretendDisk();
                new Saves(hostsDisk).Save(world, Evening);
                new Saves(hostsDisk).Save(wren, Evening);
                hostsFiles = hostsDisk.Files;
                guestsDisk = new PretendDisk();
                new Saves(guestsDisk).Save(own, Evening);
                new Saves(guestsDisk).Save(reed, Evening);
                guestsFiles = guestsDisk.Files;
                stones = 400 + 400 + 3 + 5;
            }

            public void Play()
            {
                StartHost();
                Join();
                for (int i = 0; i < 80; i++)
                {
                    if (random.Next(3) == 0)
                        SomethingElseHappens(random.Next(3) == 0 ? host : visitor);
                    switch (random.Next(17))
                    {
                        case 0:
                        case 1:
                            Save(told: random.Next(4) > 0);
                            break;
                        case 2:
                        case 3:
                            guest.Follow(visitor.Pack());
                            fromHeard = 0;
                            break;
                        case 4:
                        case 5:
                            GuestSaves();
                            break;
                        case 6:
                            LeaveInPeace();
                            Join();
                            break;
                        case 7:
                            // The connection breaks: both save what they have.
                            GuestSaves();
                            harbour.Visits.Leave(guestId);
                            Save(told: false);
                            guestsFiles = guestsDisk.Files;
                            Join();
                            break;
                        case 8:
                            GuestCrashes();
                            Join();
                            break;
                        case 9:
                            HostCrashes();
                            GuestSaves();
                            guestsFiles = guestsDisk.Files;
                            StartHost();
                            Join();
                            break;
                        case 10:
                            // Both at once, as in one house.
                            GuestCrashesOnly();
                            HostCrashes();
                            StartHost();
                            Join();
                            break;
                        case 11:
                            HostLeaves();
                            GuestSaves();
                            guestsFiles = guestsDisk.Files;
                            StartHost();
                            Join();
                            break;
                        default:
                            MoveStones(random.Next(3) == 0 ? host : visitor, harbour);
                            break;
                    }
                }
                LeaveInPeace();
                Join();
            }

            private void StartHost()
            {
                hostsDisk = new PretendDisk(hostsFiles);
                var saves = new Saves(hostsDisk);
                host = saves.OpenCharacter(hostId).It;
                harbour = saves.OpenWorld(harbourId).It;
                Assert.AreNotEqual(Entered.AlreadyHere, harbour.Visits.Enter(host, Guid.NewGuid()));
                saver = new Saver(saves, host, harbour);
                visitor = null;
                thefts = new Thefts();
                // The World went back to its file, and the bag that it kept too.
                fromGuestsFile += fromHostsFile;
                fromHostsFile = 0;
            }

            private void Join()
            {
                bool elsewhere = maybeElsewhere && random.Next(2) == 0;
                if (elsewhere)
                    PlayInTheirOwnWorld();
                guestsDisk = new PretendDisk(guestsFiles);
                guest = new Saves(guestsDisk).OpenCharacter(guestId).It;
                Spot[] flames = Flames.Where(flame => guest.Finds.HasTaken(harbourId, flame)).ToArray();
                visitor = SavedCharacter.Visitor(guest.Pack());
                var visit = Guid.NewGuid();
                Entered entered = harbour.Visits.Enter(visitor, visit);
                Assert.AreNotEqual(Entered.AlreadyHere, entered);
                if (elsewhere)
                    Assert.AreEqual(Entered.AsBrought, entered);
                guest.StartVisit(visit, visitor.Pack());
                fromHeard = 0;
                Count();
                Assert.IsTrue(flames.All(flame => visitor.Finds.HasTaken(harbourId, flame) && guest.Finds.HasTaken(harbourId, flame)), "Flames are never taken back.");

                // The Host saves at once. That, too, may be cut off, or the Guest never hears of it.
                Save(told: random.Next(4) > 0);
            }

            private void Count()
            {
                SavedWorld own = new Saves(new PretendDisk(guestsFiles)).OpenWorld(ownId).It;
                int now = Stones(harbour) + Stones(own) + Found(harbour) + Found(own) + Stones(host) + Stones(visitor);
                Assert.That(Math.Abs(now - stones), Is.LessThanOrEqualTo(mayBeWrong));
                foreach (SavedCharacter one in new[] { host, visitor, guest })
                {
                    int iron = one.Bag.CountOf(ItemKind.SnipperIron) + one.Owed.Things.Where(stack => stack.Kind == ItemKind.SnipperIron).Sum(stack => stack.Count);
                    Assert.AreEqual((Iron, Coins), (iron, one.Coins + one.Owed.Coins), one.Name);
                    foreach (ItemKind weapon in Weapons)
                        Assert.AreEqual(one.Gifts.Given.Contains(weapon) ? 1 : 0, one.Bag.CountOf(weapon), $"{weapon} of {one.Name}");
                }
                Assert.IsEmpty(visitor.Gifts.Cards);
            }

            private static readonly Spot FoundChest = new Spot(30, 20);
            private static readonly Spot[] Flames = Enumerable.Range(0, 8).Select(x => new Spot(x, 12)).ToArray();

            /// <summary>The stones in the found chest, in everybody's own of it.</summary>
            private int Found(SavedWorld world) => new[] { hostId, guestId }.Where(id => world.Finds.HasOpened(id, FoundChest))
                .Select(id => world.Finds.Open(id, FoundChest, null, out _))
                .Sum(chest => Enumerable.Range(0, Chest.Places).Where(place => chest[place].Kind == ItemKind.Stone).Sum(place => chest[place].Count));

            private void SomethingElseHappens(SavedCharacter to)
            {
                switch (random.Next(6))
                {
                    case 0:
                    case 1:
                        thefts.Grab(random.Next(1, 4), to, new Rolls(random.Next));
                        break;
                    case 2:
                        int thief = random.Next(1, 4);
                        if (random.Next(3) == 0)
                            to.TakeOwed();
                        else if (thefts.Holds(thief))
                        {
                            SavedCharacter owner = thefts.OwnerOf(thief) == hostId ? host : visitor;
                            // Whatever falls at its feet, its owner picks up at once: all else here counts on that.
                            foreach (int id in thefts.GiveUp(thief, random.Next(2) == 0, harbour.Loose, new Spot(1, 34), new Spot(2, 34)))
                                Assert.AreEqual(3, harbour.Loose.PickUp(id, owner.Bag, 1, 0));
                        }
                        break;
                    case 3:
                        to.Finds.TakeFlame(harbourId, Flames[random.Next(Flames.Length)]);
                        break;
                    case 4:
                        // A boss falls. If cards still lay open, the first of them comes now.
                        Give(to, to.Gifts.Offer(Weapons, kind => to.Bag.CountOf(kind) > 0).Settled);
                        break;
                    default:
                        Give(to, to.Gifts.Choose(Weapons[random.Next(2)]));
                        break;
                }
            }

            private static void Give(SavedCharacter to, ItemKind weapon)
            {
                if (weapon != ItemKind.None)
                    to.Bag.Add(new Stack(weapon, 1));
            }

            private void PlayInTheirOwnWorld()
            {
                // Now their own file counts, however far it is from what the World kept.
                mayBeWrong += fromGuestsFile;
                fromGuestsFile = 0;
                var disk = new PretendDisk(guestsFiles);
                var saves = new Saves(disk);
                SavedCharacter character = saves.OpenCharacter(guestId).It;
                SavedWorld own = saves.OpenWorld(ownId).It;
                own.Visits.Enter(character, Guid.NewGuid());
                for (int i = random.Next(5); i > 0; i--)
                    MoveStones(character, own);
                saves.Save(character, own, Evening);
                guestsFiles = disk.Files;
            }

            private void LeaveInPeace()
            {
                harbour.Visits.Leave(guestId);
                Save(told: true);
                guest.Follow(visitor.Pack());
                fromHeard = 0;
                GuestSaves();
                Assert.AreEqual(0, fromGuestsFile);
                guestsFiles = guestsDisk.Files;
            }

            private void Save(bool told)
            {
                Saving saving = saver.Ask();
                saver.Finish(Evening);
                Assert.IsNull(saving.Wrong);
                fromHostsFile = 0;
                if (told)
                    foreach (Guid visit in saving.VisitsSaved)
                        guest?.VisitIsSaved(visit);
            }

            /// <summary>In any order, and the disk may be full at first.</summary>
            private void HostLeaves()
            {
                bool runs = random.Next(2) == 0, asksFirst = random.Next(2) == 0;
                int failsAt = random.Next(10), step = 0;
                hostsDisk.Before = _ =>
                {
                    if (step++ == failsAt)
                        throw new IOException("The disk is full.");
                };
                if (runs)
                {
                    saver.Ask();
                    saver.Continue(Evening, 1);
                    MoveStones(host, harbour);
                }
                Saving last = asksFirst ? saver.Ask() : null;
                harbour.Visits.Leave(hostId);
                last ??= saver.Ask();
                saver.Finish(Evening);
                if (last.Wrong != null)
                {
                    Assert.IsInstanceOf<IOException>(last.Wrong);
                    hostsDisk.Before = _ => { };
                    last = saver.Ask();
                    saver.Finish(Evening);
                }
                Assert.IsNull(last.Wrong);
                string left = Convert.ToBase64String(host.Bag.Pack());
                hostsFiles = hostsDisk.Files;
                fromHostsFile = 0;
                var saves = new Saves(new PretendDisk(hostsFiles));
                Assert.AreEqual(left, Convert.ToBase64String(saves.OpenCharacter(hostId).It.Bag.Pack()));
                Assert.AreEqual(host.Visit, saves.OpenCharacter(hostId).It.Visit);
            }

            private void HostCrashes()
            {
                hostsDisk.AfterPowerCut.Clear();
                Saving saving = saver.Ask();
                saver.Finish(Evening);
                Assert.IsNull(saving.Wrong);
                hostsFiles = hostsDisk.AfterPowerCut[random.Next(hostsDisk.AfterPowerCut.Count)];
            }

            private void GuestSaves()
            {
                try
                {
                    new Saves(guestsDisk).Save(guest, Evening);
                    fromGuestsFile = fromHeard;
                }
                catch (SaveRefusedException tooEarly)
                {
                    // Nobody told this PC that the visit is saved. Its file stays as it was before.
                    Assert.AreEqual(SaveRefusal.VisitNotSaved, tooEarly.Why);
                }
            }

            private void GuestCrashes()
            {
                GuestCrashesOnly();
                harbour.Visits.Leave(guestId);
                Save(told: false);
            }

            private void GuestCrashesOnly()
            {
                int before = fromGuestsFile;
                guestsDisk.AfterPowerCut.Clear();
                guestsDisk.AfterPowerCut.Add(new Dictionary<string, byte[]>(guestsDisk.Files));
                GuestSaves();
                fromGuestsFile = Math.Max(before, fromGuestsFile);
                guestsFiles = guestsDisk.AfterPowerCut[random.Next(guestsDisk.AfterPowerCut.Count)];
            }

            private void MoveStones(SavedCharacter character, SavedWorld world)
            {
                int before = Stones(character);
                if (random.Next(3) == 0)
                    UseTheChest(character.Bag, random.Next(2) == 0
                        ? world.Objects[new Spot(20, 20)].Chest
                        : world.Finds.Open(character.Id, FoundChest, () => new Loot(), out _));
                else if (random.Next(3) == 0)
                    ThrowOrPickUp(character.Bag, world.Loose);
                else
                    DigOrPlace(character, world.World);
                if (character == visitor)
                {
                    int moved = Math.Abs(Stones(character) - before);
                    fromHostsFile += moved;
                    fromGuestsFile += moved;
                    fromHeard += moved;
                }
            }

            private void ThrowOrPickUp(Bag bag, LooseItems loose)
            {
                int[] ids = loose.Ids.ToArray();
                if (ids.Length > 0 && random.Next(2) == 0)
                {
                    Assert.Greater(loose.PickUp(ids[random.Next(ids.Length)], bag, 1, 0), 0);
                    return;
                }
                int place = Enumerable.Range(1, Bag.Places - 1).FirstOrDefault(i => bag[i].Kind == ItemKind.Stone);
                if (place > 0)
                    // The next evening nobody remembers who threw it.
                    Assert.AreNotEqual(0, loose.Throw(bag, place, bag[place].Thing, random.Next(1, 30), 2, 0, new Spot(random.Next(40), 34)));
            }

            /// <summary>A whole stack or half of one, into the chest or out of it.</summary>
            private void UseTheChest(Bag bag, Chest chest)
            {
                Place[] inBag = Enumerable.Range(1, Bag.Places - 1).Where(i => bag[i].Kind == ItemKind.Stone).Select(Place.InBag).ToArray();
                Place[] inChest = Enumerable.Range(0, Chest.Places).Where(i => chest[i].Kind == ItemKind.Stone).Select(Place.InChest).ToArray();
                Place[] all = inBag.Concat(inChest).ToArray();
                if (all.Length == 0)
                    return;
                Place from = all[random.Next(all.Length)];
                Thing seen = from.IsInChest ? chest[from.Number].Thing : bag[from.Number].Thing;
                if (random.Next(2) == 0)
                {
                    Assert.IsTrue(chest.Send(bag, from, seen));
                    return;
                }
                Place to = from.IsInChest
                    ? Place.InBag(Enumerable.Range(1, Bag.Places - 1).First(i => bag[i].IsNothing))
                    : Place.InChest(Enumerable.Range(0, Chest.Places).First(i => chest[i].IsNothing));
                Assert.IsTrue(chest.MoveHalf(bag, from, seen, to, null));
            }

            private void DigOrPlace(SavedCharacter character, World world)
            {
                var spot = new Spot(random.Next(40), random.Next(10));
                Block block = world[spot];
                if (block.Kind == BlockKind.Stone)
                {
                    Assert.IsTrue(character.Bag.Add(Item.Dug(block)).IsNothing);
                    world[spot] = block.Dug();
                }
                else if (Stones(character) > 0)
                {
                    int place = Enumerable.Range(1, Bag.Places - 1).First(i => character.Bag[i].Kind == ItemKind.Stone);
                    Assert.IsTrue(character.Bag.Use(place, character.Bag[place].Thing));
                    world[spot] = block.Placed(BlockKind.Stone);
                }
            }
        }
    }
}
