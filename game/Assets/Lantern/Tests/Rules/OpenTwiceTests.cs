using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>
    /// The same World or character in two copies of the game: the second is told when it opens it. But nobody is ever
    /// shut out of their own World by a lock that a crash left behind.
    /// </summary>
    public sealed class OpenTwiceTests
    {
        private static readonly DateTime Evening = new DateTime(2026, 12, 24, 20, 30, 0, DateTimeKind.Utc);
        private static readonly Guid Id = new Guid("0f8fad5b-d9cb-469f-a165-70867728950e");
        private static readonly string Lock = Id.ToString("N") + ".world.lock";

        private PretendDisk disk, others;
        private Saves saves, second;

        [SetUp]
        public void ASavedWorldAndCharacterAndTwoCopiesOfTheGame()
        {
            var first = new PretendDisk();
            new Saves(first).Save(Wren(), Evening);
            new Saves(first).Save(Harbour(), Evening);
            disk = new PretendDisk(first.Files);
            others = disk.OtherProgram();
            saves = new Saves(disk);
            second = new Saves(others);
        }

        private static SavedCharacter Wren() => new SavedCharacter(Id, "Wren", new Bag());
        private static SavedWorld Harbour() => new SavedWorld(Id, "Old Harbour", new World(40, 35));

        private static void Refused(TestDelegate what) =>
            Assert.AreEqual(SaveRefusal.OpenElsewhere, Assert.Throws<SaveRefusedException>(what).Why);

        [Test]
        public void TheSecondIsToldWhenOpeningAndNothingIsWritten()
        {
            SavedWorld world = saves.OpenWorld(Id).It;
            SavedCharacter character = saves.OpenCharacter(Id).It;
            Dictionary<string, byte[]> before = new Dictionary<string, byte[]>(disk.Files);

            Refused(() => second.OpenWorld(Id));
            Refused(() => second.OpenCharacter(Id));

            CollectionAssert.IsEmpty(others.Steps);
            CollectionAssert.AreEquivalent(before, disk.Files);
            Assert.AreEqual("Old Harbour", second.ListWorlds().Single().Name, "They may look at the list.");
            saves.Save(world, Evening);
            saves.Save(character, Evening);
        }

        [Test]
        public void AWorldAndACharacterWithTheSameIdAreTwoThings()
        {
            saves.OpenWorld(Id);
            Assert.AreEqual("Wren", second.OpenCharacter(Id).It.Name);
        }

        [Test]
        public void WhoClosesItLetsTheOtherIn()
        {
            SavedWorld world = saves.OpenWorld(Id).It;
            saves.OpenCharacter(Id);
            saves.Close(world);
            Assert.AreEqual("Old Harbour", second.OpenWorld(Id).It.Name);
            Refused(() => second.OpenCharacter(Id));

            Refused(() => saves.OpenWorld(Id));
            Refused(() => saves.Save(world, Evening));
            CollectionAssert.IsEmpty(disk.Steps, "Closed is closed: nothing is written behind the back of the other.");
        }

        [Test]
        public void ANewWorldBelongsToWhoSavedItFirst()
        {
            var id = Guid.NewGuid();
            saves.Save(new SavedWorld(id, "New", new World(40, 35)), Evening);
            Refused(() => second.OpenWorld(id));
        }

        [Test]
        public void TheSameGameMayOpenItAgain()
        {
            saves.OpenWorld(Id);
            saves.OpenWorld(Id);
            Refused(() => second.OpenWorld(Id));
        }

        [Test]
        public void ALockThatACrashLeftBehindShutsNobodyOut()
        {
            SavedWorld world = saves.OpenWorld(Id).It;
            Refused(() => second.OpenWorld(Id));

            disk.Crash();
            Assert.IsTrue(disk.Files.ContainsKey(Lock), "The file is still there. It only means something while a program holds it.");
            Assert.AreEqual("Old Harbour", second.OpenWorld(Id).It.Name);

            Assert.IsTrue(world.Id == Id && new Saves(new PretendDisk(disk.Files)).OpenWorld(Id).It.Id == Id, "Nor after the power went.");
        }

        [Test]
        public void WhatCannotBeOpenedIsNotHeld()
        {
            var nobody = Guid.NewGuid();
            Assert.AreEqual(SaveRefusal.NotThere, Assert.Throws<SaveRefusedException>(() => saves.OpenWorld(nobody)).Why);
            Assert.IsFalse(disk.Names.Any(name => name.StartsWith(nobody.ToString("N"))), "Not even a lock.");

            string main = Id.ToString("N") + ".world";
            byte[] whole = disk.Files[main];
            disk.Files[main] = new byte[100];
            Assert.AreEqual(SaveRefusal.Damaged, Assert.Throws<SaveRefusedException>(() => saves.OpenWorld(Id)).Why);
            disk.Files[main] = whole;
            Assert.AreEqual("Old Harbour", second.OpenWorld(Id).It.Name);

            // But one that was open already stays so.
            disk.Files[main] = new byte[100];
            Assert.AreEqual(SaveRefusal.Damaged, Assert.Throws<SaveRefusedException>(() => second.OpenWorld(Id)).Why);
            Refused(() => saves.OpenWorld(Id));
        }

        // A save that did not happen holds nothing

        [Test]
        public void ALateSaveAfterClosingShutsNobodyOut()
        {
            SavedWorld closed = saves.OpenWorld(Id).It;
            saves.Close(closed);
            SavedWorld world = second.OpenWorld(Id).It;
            second.Save(world, Evening);
            second.Close(world);

            Assert.AreEqual(SaveRefusal.SavedElsewhere, Assert.Throws<SaveRefusedException>(() => saves.Save(closed, Evening)).Why);

            Assert.AreEqual("Old Harbour", second.OpenWorld(Id).It.Name);
        }

        [Test]
        public void ASaveOverTheFileOfANewerGameShutsNobodyOut()
        {
            byte[] bytes = disk.Files[Id.ToString("N") + ".world"];
            // The version. Its check number, at the end, is made right again.
            bytes[5]++;
            uint number = 2166136261;
            foreach (byte one in bytes.Take(bytes.Length - 4))
                number = unchecked((number ^ one) * 16777619);
            BitConverter.GetBytes(number).CopyTo(bytes, bytes.Length - 4);

            Assert.AreEqual(SaveRefusal.NewerGame, Assert.Throws<SaveRefusedException>(() => saves.Save(Harbour(), Evening)).Why);

            Assert.IsTrue(others.Hold(Lock), "The newer game may open it.");
        }

        [Test]
        public void AFirstSaveOnAFullDiskShutsNobodyOutAndCanBeTriedAgain()
        {
            var world = new SavedWorld(Guid.NewGuid(), "New", new World(40, 35));
            string itsLock = world.Id.ToString("N") + ".world.lock";
            disk.Before = _ => throw new IOException("The disk is full.");

            Assert.Throws<IOException>(() => saves.Save(world, Evening));

            Assert.IsTrue(others.Hold(itsLock));
            Refused(() => saves.Save(world, Evening));
            others.LetGo(itsLock);
            disk.Before = _ => { };
            saves.Save(world, Evening);
            Assert.IsFalse(others.Hold(itsLock), "Now it is open here.");
        }

        [Test]
        public void WhatWasOpenStaysSoWhenASaveFails()
        {
            SavedWorld world = saves.OpenWorld(Id).It;
            disk.Before = _ => throw new IOException("The disk is full.");

            Assert.Throws<IOException>(() => saves.Save(world, Evening));

            Refused(() => second.OpenWorld(Id));
        }

        [Test]
        public void ItIsNotClosedWhileItIsSaved()
        {
            SavedWorld world = saves.OpenWorld(Id).It;
            SavedCharacter character = saves.OpenCharacter(Id).It;
            world.Visits.Enter(character, Guid.NewGuid());
            var saver = new Saver(saves, character, world);
            Saving saving = saver.Ask();
            saver.Continue(Evening, 1);

            Assert.Throws<InvalidOperationException>(() => saves.Close(world));
            Assert.Throws<ArgumentNullException>(() => new Saves(disk).Close(null));

            saver.Finish(Evening);
            Assert.IsNull(saving.Wrong);
            saves.Close(world);
            saves.Close(world);
            Assert.AreEqual("Old Harbour", second.OpenWorld(Id).It.Name);
        }

        [Test]
        public void ALockIsNoWorldOnTheList()
        {
            var empty = new PretendDisk(new Dictionary<string, byte[]> { [Lock] = new byte[0] });
            CollectionAssert.IsEmpty(new Saves(empty).ListWorlds());
        }
    }
}
