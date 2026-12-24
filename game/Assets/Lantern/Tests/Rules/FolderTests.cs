using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>The same promises as PretendDisk makes, on a real folder. A real power cut cannot be tried here.</summary>
    public sealed class FolderTests
    {
        private static readonly DateTime Evening = new DateTime(2026, 12, 24, 20, 30, 0, DateTimeKind.Utc);
        private static readonly byte[] Long = Enumerable.Range(0, 100_000).Select(i => (byte)i).ToArray(), Short = { 1, 2, 3 };

        private string path;
        private Folder folder;

        [SetUp]
        public void AnEmptyFolder()
        {
            path = Path.Combine(Path.GetTempPath(), "lantern-test-" + Guid.NewGuid().ToString("N"), "saves");
            folder = new Folder(path);
        }

        [TearDown]
        public void Away()
        {
            folder.Dispose();
            Directory.Delete(Path.GetDirectoryName(path), true);
        }

        [Test]
        public void WhatIsWrittenIsReadAndNothingOfALongerOneIsLeft()
        {
            Assert.IsNull(folder.Read("a"));
            folder.Write("a", Long);
            Assert.AreEqual(Long, folder.Read("a"));
            folder.Write("a", Short);
            Assert.AreEqual(Short, folder.Read("a"));
            CollectionAssert.AreEqual(new[] { "a" }, folder.Names);
        }

        [Test]
        public void AMoveTakesThePlaceOfAnotherFileOrAFreeOne()
        {
            folder.Write("a", Long);
            folder.Write("b", Short);

            folder.Move("a", "b");
            CollectionAssert.AreEqual(new[] { "b" }, folder.Names);
            Assert.AreEqual(Long, folder.Read("b"));

            folder.Move("b", "c");
            CollectionAssert.AreEqual(new[] { "c" }, folder.Names);
            Assert.AreEqual(Long, folder.Read("c"));
            Assert.Throws<FileNotFoundException>(() => folder.Move("b", "c"));
            Assert.AreEqual(Long, folder.Read("c"));
        }

        /// <summary>
        /// The same as when the file to be replaced goes away between the look and the Replace: "not found" is no
        /// reason to give up at once.
        /// </summary>
        [Test]
        public void AFileThatIsNotThereForAMomentIsWaitedFor()
        {
            folder.Write("b", Short);
            Task comes = Task.Run(async () =>
            {
                await Task.Delay(100);
                File.WriteAllBytes(Path.Combine(path, "half"), Long);
                File.Move(Path.Combine(path, "half"), Path.Combine(path, "a"));
            });

            folder.Move("a", "b");

            comes.Wait();
            Assert.AreEqual(Long, folder.Read("b"));
        }

        [Test]
        public void ManySessionsOnARealFolder()
        {
            Guid id = Guid.NewGuid();
            for (int i = 1; i <= 6; i++)
            {
                var saves = new Saves(new Folder(path));
                SavedCharacter character = i == 1 ? new SavedCharacter(id, "Wren", new Bag()) : saves.OpenCharacter(id).It;
                Assert.AreEqual(i - 1, character.SecondsPlayed);
                character.SecondsPlayed = i;
                var world = new SavedWorld(id, "Old Harbour", new World(70, 40));
                world.Visits.Enter(character, Guid.NewGuid());
                saves.Save(character, world, Evening);
                saves.Close(character);
                saves.Close(world);
                // The World is made anew each time.
                foreach (string file in Directory.GetFiles(path, "*.world*"))
                    File.Delete(file);
            }

            string main = Path.Combine(path, id.ToString("N") + ".character");
            File.WriteAllBytes(main, new byte[File.ReadAllBytes(main).Length]);
            var last = new Saves(folder);
            Opened<SavedCharacter> opened = last.OpenCharacter(id);
            Assert.AreEqual((5L, OpenedAs.OlderCopy), (opened.It.SecondsPlayed, opened.As));
            last.Close(opened.It);
        }

        // Virus scanners and backup programs hold a new file for a moment. Only Windows refuses then.

        [Test, Platform("Win")]
        public void AFileThatAnotherProgramHoldsForAMomentIsWaitedFor()
        {
            folder.Write("a", Short);
            folder.Write("b", Short);
            Task letGo = HoldFor(100, "b");
            folder.Move("a", "b");
            letGo.Wait();

            letGo = HoldFor(100, "b");
            folder.Write("b", Long);
            letGo.Wait();

            letGo = HoldFor(100, "b");
            Assert.AreEqual(Long, folder.Read("b"));
            letGo.Wait();
        }

        [Test, Platform("Win")]
        public void AFileThatIsNeverLetGoStopsTheSaveAndCostsNothing()
        {
            Guid id = Guid.NewGuid();
            var saves = new Saves(folder);
            var character = new SavedCharacter(id, "Wren", new Bag(), 1);
            saves.Save(character, Evening);
            character.SecondsPlayed = 2;

            // Others may read it, but it cannot be moved.
            using (new FileStream(Path.Combine(path, id.ToString("N") + ".character"), FileMode.Open, FileAccess.Read, FileShare.Read))
                Assert.That(() => saves.Save(character, Evening), Throws.InstanceOf<IOException>().Or.InstanceOf<UnauthorizedAccessException>());

            Assert.AreEqual(2, saves.OpenCharacter(id).It.SecondsPlayed, "It was written, only not put in its place.");
            character.SecondsPlayed = 3;
            saves.Save(character, Evening);
            Assert.AreEqual(3, saves.OpenCharacter(id).It.SecondsPlayed);
            saves.Close(character);
        }

        // Only Windows keeps others out of an open file in the way that Hold needs.

        [Test, Platform("Win")]
        public void OneProgramHoldsAFileUntilItLetsGo()
        {
            var other = new Folder(path);
            Assert.IsTrue(folder.Hold("a.lock"));
            Assert.IsTrue(folder.Hold("a.lock"), "It has it already.");
            Assert.IsFalse(other.Hold("a.lock"));
            Assert.IsTrue(other.Hold("b.lock"));
            other.LetGo("a.lock");
            Assert.IsFalse(other.Hold("a.lock"), "Nobody lets go for another.");

            folder.LetGo("a.lock");
            folder.LetGo("a.lock");
            Assert.IsTrue(other.Hold("a.lock"), "The file is still there, but that means nothing.");
            other.LetGo("a.lock");
            other.LetGo("b.lock");
        }

        [Test, Platform("Win")]
        public void AskingWhetherAnotherHoldsAFileWaitsForNothingAndMakesNoFile()
        {
            using var other = new Folder(path);
            Assert.IsFalse(folder.IsHeld("a.lock"));
            CollectionAssert.IsEmpty(folder.Names);

            other.Hold("a.lock");
            var clock = Stopwatch.StartNew();
            for (int i = 0; i < 5; i++)
                Assert.IsTrue(folder.IsHeld("a.lock"));
            Assert.Less(clock.ElapsedMilliseconds, 1000, "Waiting as for a save would take more than 2 seconds.");

            other.LetGo("a.lock");
            Assert.IsFalse(folder.IsHeld("a.lock"));
            Assert.IsTrue(folder.Hold("a.lock"), "Asking holds nothing.");
            Assert.IsFalse(folder.IsHeld("a.lock"), "One's own lock is not another's.");
            Assert.IsTrue(other.IsHeld("a.lock"));
        }

        // Unity's Editor goes on living after a game.
        [Test, Platform("Win")]
        public void AFolderThatIsNoLongerUsedLetsGoOfEverything()
        {
            using var other = new Folder(path);
            folder.Hold("a.lock");
            folder.Hold("b.lock");
            Assert.IsFalse(other.Hold("a.lock") || other.Hold("b.lock"));

            folder.Dispose();
            folder.Dispose();

            Assert.IsTrue(other.Hold("a.lock"));
            Assert.IsTrue(other.Hold("b.lock"));
        }

        [Test]
        public void NothingIsWrittenAfterwards()
        {
            folder.Write("a", Short);
            folder.Dispose();

            Assert.Throws<ObjectDisposedException>(() => folder.Write("a", Long));
            Assert.Throws<ObjectDisposedException>(() => folder.Move("a", "b"));
            Assert.Throws<ObjectDisposedException>(() => folder.Hold("a.lock"));
            using var again = new Folder(path);
            Assert.AreEqual(Short, again.Read("a"));
            CollectionAssert.AreEqual(new[] { "a" }, again.Names);
        }

        [Test, Platform("Win")]
        public void WindowsLetsGoWhenAProgramIsKilled()
        {
            string file = Path.Combine(path, "a.lock");
            var start = new ProcessStartInfo("powershell.exe",
                $"-NoProfile -Command \"$f = [IO.File]::Open('{file}', 'OpenOrCreate', 'ReadWrite', 'Read'); 'held'; Start-Sleep 60\"")
            {
                RedirectStandardOutput = true,
                UseShellExecute = false,
            };
            using Process program = Process.Start(start);
            try
            {
                Assert.AreEqual("held", program.StandardOutput.ReadLine());
                Assert.IsFalse(folder.Hold("a.lock"));
            }
            finally
            {
                program.Kill();
                program.WaitForExit();
            }

            Assert.IsTrue(File.Exists(file));
            Assert.IsTrue(folder.Hold("a.lock"));
            folder.LetGo("a.lock");
        }

        [Test, Platform("Win")]
        public void ALockThatSomebodyLooksAtForAMomentIsWaitedFor()
        {
            folder.Write("a.lock", Short);
            Task letGo = HoldFor(100, "a.lock");
            Assert.IsTrue(folder.Hold("a.lock"));
            letGo.Wait();
            folder.LetGo("a.lock");
        }

        [Test]
        public void AFileThatCannotBeMadeIsNotTakenForOneThatIsHeld() =>
            Assert.That(() => folder.Hold(Path.Combine("not there", "a.lock")), Throws.InstanceOf<IOException>());

        [Test]
        public void EverythingCanBeCopiedWhileItIsOpen()
        {
            Guid id = Guid.NewGuid();
            var saves = new Saves(folder);
            var world = new SavedWorld(id, "Old Harbour", new World(70, 40));
            saves.Save(world, Evening);
            string copy = Path.Combine(Path.GetDirectoryName(path), "copy");
            Directory.CreateDirectory(copy);

            foreach (string file in Directory.GetFiles(path))
                File.Copy(file, Path.Combine(copy, Path.GetFileName(file)));

            var backup = new Saves(new Folder(copy));
            SavedWorld opened = backup.OpenWorld(id).It;
            Assert.AreEqual("Old Harbour", opened.Name);
            backup.Close(opened);
            saves.Close(world);
        }

        private Task HoldFor(int milliseconds, string name)
        {
            var held = new FileStream(Path.Combine(path, name), FileMode.Open, FileAccess.Read, FileShare.None);
            return Task.Run(async () =>
            {
                await Task.Delay(milliseconds);
                held.Dispose();
            });
        }
    }
}
