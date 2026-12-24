using System;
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
        public void Away() => Directory.Delete(Path.GetDirectoryName(path), true);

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
                // The World is made anew each time.
                foreach (string file in Directory.GetFiles(path, "*.world*"))
                    File.Delete(file);
            }

            string main = Path.Combine(path, id.ToString("N") + ".character");
            File.WriteAllBytes(main, new byte[File.ReadAllBytes(main).Length]);
            Opened<SavedCharacter> opened = new Saves(folder).OpenCharacter(id);
            Assert.AreEqual((5L, OpenedAs.OlderCopy), (opened.It.SecondsPlayed, opened.As));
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
