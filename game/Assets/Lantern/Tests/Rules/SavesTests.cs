using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class SavesTests
    {
        private static readonly Guid Id = new Guid("0f8fad5b-d9cb-469f-a165-70867728950e");
        private static readonly Guid Other = new Guid("7c9e6679-7425-40de-944b-e07fc1f90ae7");
        private static readonly DateTime Evening = new DateTime(2026, 12, 24, 20, 30, 0, DateTimeKind.Utc);
        private static readonly string Main = Id.ToString("N") + ".character";

        private static SavedCharacter Character(long seconds = 0) => new SavedCharacter(Id, "Wren", new Bag(), seconds);

        private static SavedWorld SmallWorld()
        {
            var world = new World(40, 35);
            world[new Spot(0, 0)] = new Block(BlockKind.Stone, wall: WallKind.Stone);
            world[new Spot(39, 0)] = new Block(BlockKind.Silt, BlockShape.RisesLeft);
            world[new Spot(39, 34)] = default(Block).Placed(BlockKind.Timber);
            return new SavedWorld(Id, "Old Harbour", world, 3661);
        }

        private static void AssertSame(World expected, World actual)
        {
            Assert.AreEqual((expected.Width, expected.Height), (actual.Width, actual.Height));
            for (int y = 0; y < expected.Height; y++)
                for (int x = 0; x < expected.Width; x++)
                    Assert.AreEqual(expected[new Spot(x, y)], actual[new Spot(x, y)], $"({x}, {y})");
        }

        private static void Refused(SaveRefusal why, TestDelegate what, string when = null) =>
            Assert.AreEqual(why, Assert.Throws<SaveRefusedException>(what, when).Why, when);

        /// <summary>One disk on which the character was saved this often, each time a second older, in one session each.</summary>
        private static PretendDisk SavedOften(int times)
        {
            var disk = new PretendDisk();
            for (int i = 1; i <= times; i++)
                SaveNext(disk, i);
            return disk;
        }

        /// <summary>Opens the character, or makes them, and saves them with this many seconds: one session.</summary>
        private static void SaveNext(PretendDisk disk, long seconds)
        {
            var saves = new Saves(disk);
            SavedCharacter character = saves.Characters.Count == 0 ? Character() : saves.OpenCharacter(Id).It;
            character.SecondsPlayed = seconds;
            saves.Save(character, Evening.AddMinutes(seconds));
        }

        private static byte[] Broken(byte[] bytes)
        {
            var broken = (byte[])bytes.Clone();
            broken[broken.Length / 2] ^= 1;
            return broken;
        }

        /// <summary>The same file as a game with this format version would write it: its check number is right.</summary>
        private static byte[] FromVersion(byte[] file, byte version, params byte[] more)
        {
            byte[] bytes = file.Take(file.Length - 4).Concat(more).ToArray();
            bytes[5] = version;
            return Closed(bytes);
        }

        private static byte[] Closed(byte[] bytes)
        {
            uint number = 2166136261;
            foreach (byte one in bytes)
                number = unchecked((number ^ one) * 16777619);
            return bytes.Concat(BitConverter.GetBytes(number)).ToArray();
        }

        // What is in the files

        [Test]
        public void AWorldComesBackTheSame()
        {
            var disk = new PretendDisk();
            SavedWorld saved = SmallWorld();
            new Saves(disk).Save(saved, Evening);

            Opened<SavedWorld> opened = new Saves(disk).OpenWorld(Id);

            Assert.AreEqual((Id, "Old Harbour", 3661L), (opened.It.Id, opened.It.Name, opened.It.SecondsPlayed));
            Assert.AreEqual((OpenedAs.Fine, Evening), (opened.As, opened.SavedAt));
            Assert.AreEqual(DateTimeKind.Utc, opened.SavedAt.Kind);
            AssertSame(saved.World, opened.It.World);
        }

        [Test]
        public void ACharacterComesBackTheSame()
        {
            var disk = new PretendDisk();
            SavedCharacter saved = Character(59);
            saved.Bag.Put(3, new Stack(ItemKind.Stone, 12), true);
            new Saves(disk).Save(saved, Evening);

            Opened<SavedCharacter> opened = new Saves(disk).OpenCharacter(Id);

            Assert.AreEqual((Id, "Wren", 59L), (opened.It.Id, opened.It.Name, opened.It.SecondsPlayed));
            Assert.AreEqual((new Stack(ItemKind.Stone, 12), true), (opened.It.Bag[3], opened.It.Bag.IsFavourite(3)));
            Assert.IsFalse(opened.It.IsVisitor);
        }

        [Test]
        public void WorldsAndCharactersAreListedApartEvenIfOnlyACopyIsLeft()
        {
            var disk = new PretendDisk();
            var saves = new Saves(disk);
            SavedWorld harbour = SmallWorld();
            saves.Save(harbour, Evening);
            saves.Save(harbour, Evening);
            saves.Save(new SavedCharacter(Other, "Reed", new Bag()), Evening);
            SavedCharacter wren = Character();
            saves.Save(wren, Evening);
            saves.Save(wren, Evening);
            disk.Files["notes.txt"] = new byte[3];
            disk.Files["x.world"] = new byte[3];
            disk.Files[Other.ToString("N") + ".worldly"] = new byte[3];
            disk.Files[Other.ToString("N") + ".world.done"] = new byte[1];
            disk.Files.Remove(Main);

            CollectionAssert.AreEqual(new[] { Id }, saves.Worlds);
            CollectionAssert.AreEquivalent(new[] { Id, Other }, saves.Characters);
        }

        [Test]
        public void ANameIsShortAndReadableAndTimePlayedNeverRunsBackwardsBelowZero()
        {
            foreach (string name in new[] { "", "  ", "a\nb", "a\ud800", new string('x', Saved.LongestName + 1) })
                Assert.Throws<ArgumentException>(() => new SavedCharacter(Id, name, new Bag()), name);
            Assert.Throws<ArgumentNullException>(() => new SavedCharacter(Id, null, new Bag()));
            Assert.Throws<ArgumentException>(() => new SavedCharacter(Guid.Empty, "Wren", new Bag()));
            Assert.Throws<ArgumentNullException>(() => new SavedCharacter(Id, "Wren", null));
            Assert.Throws<ArgumentNullException>(() => new SavedWorld(Id, "Wren", null));
            Assert.Throws<ArgumentOutOfRangeException>(() => Character(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => Character().SecondsPlayed = -1);
            Assert.AreEqual(Saved.LongestName, new SavedCharacter(Id, new string('ñ', Saved.LongestName), new Bag()).Name.Length);
            Assert.AreEqual("Wren \ud83d\udd6f", SavedCharacter.Visitor(new SavedCharacter(Id, "Wren \ud83d\udd6f", new Bag()).Pack()).Name, "with a candle");
        }

        // Saving

        [Test]
        public void TheSaveBeforeAndTheStartOfTheLastThreeSessionsAreKept()
        {
            PretendDisk disk = SavedOften(5);
            var saves = new Saves(disk);
            SavedCharacter character = saves.OpenCharacter(Id).It;
            for (int i = 6; i <= 8; i++)
            {
                character.SecondsPlayed = i;
                saves.Save(character, Evening);
            }

            foreach ((string ending, long seconds) in new[] { ("", 8L), (".bak", 7L), (".old1", 5L), (".old2", 4L), (".old3", 3L) })
            {
                var alone = new PretendDisk(new Dictionary<string, byte[]> { [Main] = disk.Files[Main + ending] });
                Assert.AreEqual(seconds, new Saves(alone).OpenCharacter(Id).It.SecondsPlayed, ending);
            }
            Assert.AreEqual(6, disk.Files.Count, "These, and .done.");
        }

        [Test]
        public void ASaveThatIsReadBackWrongTakesNoPlace()
        {
            PretendDisk disk = SavedOften(2);
            byte[] main = disk.Files[Main];
            disk.Written = Broken;

            Assert.Throws<IOException>(() => SaveNext(disk, 3));

            Assert.AreEqual(main, disk.Files[Main]);
            disk.Written = bytes => bytes;
            Assert.AreEqual(2, new Saves(disk).OpenCharacter(Id).It.SecondsPlayed);
        }

        [Test]
        public void AFullDiskCostsNothingAndTheGameCanTryAgain()
        {
            int steps = Steps(SavedOften(4), 5);
            for (int failing = 0; failing < steps; failing++)
            {
                PretendDisk disk = SavedOften(4);
                var saves = new Saves(disk);
                SavedCharacter character = saves.OpenCharacter(Id).It;
                character.SecondsPlayed = 5;
                int step = 0;
                disk.Before = _ =>
                {
                    if (step++ >= failing)
                        throw new IOException("The disk is full.");
                };

                Assert.Throws<IOException>(() => saves.Save(character, Evening), $"step {failing}");
                Assert.That(new Saves(disk).OpenCharacter(Id).It.SecondsPlayed, Is.EqualTo(4).Or.EqualTo(5), $"step {failing}");

                disk.Before = _ => { };
                character.SecondsPlayed = 6;
                saves.Save(character, Evening);
                Opened<SavedCharacter> opened = new Saves(disk).OpenCharacter(Id);
                Assert.AreEqual((6L, OpenedAs.Fine), (opened.It.SecondsPlayed, opened.As), $"step {failing}");
            }
        }

        private static int Steps(PretendDisk disk, long seconds)
        {
            int before = disk.Steps.Count;
            SaveNext(disk, seconds);
            return disk.Steps.Count - before;
        }

        [Test]
        public void IfAnotherCopyOfTheGameHasSavedNothingIsWritten()
        {
            PretendDisk disk = SavedOften(1);
            var saves = new Saves(disk);
            SavedCharacter mine = saves.OpenCharacter(Id).It;
            SaveNext(disk, 2);
            int steps = disk.Steps.Count;

            Refused(SaveRefusal.SavedElsewhere, () => saves.Save(mine, Evening));
            Refused(SaveRefusal.SavedElsewhere, () => saves.Save(Character(9), Evening), "a new one with the id of an old one");

            Assert.AreEqual(steps, disk.Steps.Count);
        }

        [Test]
        public void ADamagedFileIsPutAsideAndNeverMadeTheBackup()
        {
            PretendDisk disk = SavedOften(3);
            byte[] backup = disk.Files[Main + ".bak"], damaged = Broken(disk.Files[Main]);
            disk.Files[Main] = damaged;

            SaveNext(disk, 4);

            Assert.AreEqual(damaged, disk.Files[Main + ".damaged"]);
            Assert.AreEqual(backup, disk.Files[Main + ".bak"]);
            Assert.AreEqual(4, new Saves(disk).OpenCharacter(Id).It.SecondsPlayed);
        }

        [Test]
        public void TheStartOfASessionIsKeptFromTheBackupIfTheFileWasDamaged()
        {
            PretendDisk disk = SavedOften(2);
            var saves = new Saves(disk);
            SavedCharacter character = saves.OpenCharacter(Id).It;
            saves.Save(character, Evening);
            saves.Save(character, Evening);
            byte[] backup = disk.Files[Main + ".bak"];
            disk.Files[Main] = Broken(disk.Files[Main]);

            SaveNext(disk, 3);

            Assert.AreEqual(backup, disk.Files[Main + ".old1"]);
        }

        [Test]
        public void ASaveThatMissedItsPlaceBecomesTheBackupOfTheNext()
        {
            foreach (bool isThere in new[] { false, true })
            {
                PretendDisk disk = SavedOften(3);
                byte[] missed = disk.Files[Main];
                disk.Files[Main + ".new"] = missed;
                disk.Files.Remove(Main);
                if (isThere)
                    disk.Files[Main] = Broken(missed);

                SaveNext(disk, 4);

                Assert.AreEqual(missed, disk.Files[Main + ".bak"], $"A damaged file in its place: {isThere}.");
            }
        }

        [Test]
        public void TheCharacterIsSavedBeforeTheWorld()
        {
            var disk = new PretendDisk();
            new Saves(disk).Save(Character(), SmallWorld(), Evening);

            int character = disk.Steps.FindLastIndex(step => step.Contains(".character")), world = disk.Steps.FindIndex(step => step.Contains(".world"));
            Assert.That(character, Is.GreaterThanOrEqualTo(0));
            Assert.That(world, Is.GreaterThan(character));
        }

        // The power goes

        [Test]
        public void APowerCutAtAnyMomentCostsAtMostTheTimeSinceTheLastSave()
        {
            int looked = 0;
            for (int saved = 1; saved <= 5; saved++)
            {
                PretendDisk disk = SavedOften(saved);
                disk = new PretendDisk(disk.Files);
                SaveNext(disk, 10);
                foreach (Dictionary<string, byte[]> first in disk.AfterPowerCut)
                {
                    long had = OpenAfterCut(first, saved, 10);
                    // And again, while the next save is written.
                    var again = new PretendDisk(first);
                    SaveNext(again, 20);
                    Assert.AreEqual(20, OpenAfterCut(again.Files, 20, 20));
                    foreach (Dictionary<string, byte[]> second in again.AfterPowerCut)
                    {
                        long still = OpenAfterCut(second, had, 20);
                        var third = new PretendDisk(second);
                        SaveNext(third, 30);
                        foreach (Dictionary<string, byte[]> last in third.AfterPowerCut)
                        {
                            OpenAfterCut(last, still, 30);
                            looked++;
                        }
                    }
                }
            }
            Assert.That(looked, Is.GreaterThan(5000));
        }

        private static long OpenAfterCut(Dictionary<string, byte[]> files, long before, long after)
        {
            var disk = new PretendDisk(files);
            Opened<SavedCharacter> opened = new Saves(disk).OpenCharacter(Id);
            Assert.That(opened.It.SecondsPlayed, Is.EqualTo(before).Or.EqualTo(after));
            Assert.AreNotEqual(OpenedAs.OlderCopy, opened.As);
            Assert.AreEqual(0, disk.Steps.Count, "Opening only reads.");
            return opened.It.SecondsPlayed;
        }

        [Test]
        public void APowerCutDuringTheSecondSaveOfASessionCostsNoMoreEither()
        {
            PretendDisk start = SavedOften(3);
            var disk = new PretendDisk(start.Files);
            var saves = new Saves(disk);
            SavedCharacter character = saves.OpenCharacter(Id).It;
            for (int i = 4; i <= 6; i++)
            {
                character.SecondsPlayed = i;
                disk.AfterPowerCut.Clear();
                saves.Save(character, Evening);
                foreach (Dictionary<string, byte[]> cut in disk.AfterPowerCut)
                    OpenAfterCut(cut, i - 1, i);
            }
        }

        [Test]
        public void APowerCutNeverCostsTheCopiesOfEarlierSessions()
        {
            var disk = new PretendDisk(SavedOften(5).Files);
            SaveNext(disk, 6);
            foreach (Dictionary<string, byte[]> cut in disk.AfterPowerCut)
            {
                // Two cuts in the same place, and then a save that ends.
                var again = new PretendDisk(cut);
                SaveNext(again, 7);
                foreach (Dictionary<string, byte[]> second in again.AfterPowerCut)
                {
                    var last = new PretendDisk(second);
                    SaveNext(last, 8);
                    var kept = new List<long>();
                    foreach (string ending in new[] { ".old1", ".old2", ".old3" })
                        if (last.Files.TryGetValue(Main + ending, out byte[] copy))
                            kept.Add(new Saves(new PretendDisk(new Dictionary<string, byte[]> { [Main] = copy })).OpenCharacter(Id).It.SecondsPlayed);
                    CollectionAssert.IsOrdered(kept.AsEnumerable().Reverse());
                    CollectionAssert.AllItemsAreUnique(kept);
                    Assert.That(kept.Count, Is.GreaterThanOrEqualTo(2));
                    Assert.That(kept.Last(), Is.GreaterThanOrEqualTo(2));
                }
            }
        }

        [Test]
        public void ASaveThatWasCutOffIsToldAndOneThatOnlyMissedItsPlaceIsNotLost()
        {
            PretendDisk disk = SavedOften(2);
            byte[] next = SavedOften(3).Files[Main];

            disk.Files[Main + ".new"] = next.Take(next.Length / 2).ToArray();
            Opened<SavedCharacter> cutOff = new Saves(disk).OpenCharacter(Id);
            disk.Files[Main + ".new"] = next;
            Opened<SavedCharacter> whole = new Saves(disk).OpenCharacter(Id);

            Assert.AreEqual((2L, OpenedAs.LastSaveCutOff), (cutOff.It.SecondsPlayed, cutOff.As));
            Assert.AreEqual((3L, OpenedAs.Fine), (whole.It.SecondsPlayed, whole.As));
        }

        [Test]
        public void AMistakeOfTheCallerWritesNothing()
        {
            var disk = new PretendDisk();
            var saves = new Saves(disk);

            Assert.Throws<ArgumentNullException>(() => saves.Save(null, Evening));
            Assert.Throws<ArgumentNullException>(() => saves.Save(Character(), null, Evening));
            Assert.Throws<ArgumentNullException>(() => saves.Save(null, SmallWorld(), Evening));
            Assert.Throws<ArgumentException>(() => saves.Save(Character(), Evening.ToLocalTime()), "the time of this place");
            Assert.Throws<ArgumentNullException>(() => new Saves(null));
            Assert.Throws<ArgumentNullException>(() => SavedCharacter.Visitor(null));
            Assert.AreEqual(0, disk.Steps.Count);
        }

        // Damaged, newer, not ours

        [Test]
        public void OfTheWholeCopiesTheNewestIsOpenedAndTheGameIsToldFromWhen()
        {
            PretendDisk disk = SavedOften(6);
            string[] newestFirst = { "", ".bak", ".old1", ".old2", ".old3" };
            long[] seconds = { 6, 5, 5, 4, 3 };
            for (int broken = 1; broken < newestFirst.Length; broken++)
            {
                disk.Files[Main + newestFirst[broken - 1]] = Broken(disk.Files[Main + newestFirst[broken - 1]]);
                Opened<SavedCharacter> opened = new Saves(disk).OpenCharacter(Id);
                Assert.AreEqual((seconds[broken], OpenedAs.OlderCopy, Evening.AddMinutes(seconds[broken])),
                    (opened.It.SecondsPlayed, opened.As, opened.SavedAt), newestFirst[broken]);
            }
            disk.Files[Main + ".old3"] = new byte[0];
            Refused(SaveRefusal.Damaged, () => new Saves(disk).OpenCharacter(Id));
            Refused(SaveRefusal.NotThere, () => new Saves(disk).OpenCharacter(Other));
            Refused(SaveRefusal.NotThere, () => new Saves(disk).OpenWorld(Id));

            PretendDisk gone = SavedOften(3);
            gone.Files.Remove(Main);
            Assert.AreEqual(OpenedAs.OlderCopy, new Saves(gone).OpenCharacter(Id).As);
        }

        [Test]
        public void AnyDamageIsNoticed()
        {
            byte[] good = SavedOften(1).Files[Main];
            for (int i = 0; i < good.Length; i++)
            {
                Damaged(good.Take(i).ToArray(), $"cut off after {i} bytes");
                foreach (int wrong in new[] { 0x01, 0x80, 0xFF })
                {
                    var bad = (byte[])good.Clone();
                    bad[i] ^= (byte)wrong;
                    Damaged(bad, $"byte {i} changed by {wrong}");
                }
            }
            Damaged(good.Concat(new byte[] { 0 }).ToArray(), "one byte too many");
            Damaged(new byte[good.Length], "filled with zeros, as after a crash");

            void Damaged(byte[] bytes, string what)
            {
                var disk = new PretendDisk(new Dictionary<string, byte[]> { [Main] = bytes });
                Refused(SaveRefusal.Damaged, () => new Saves(disk).OpenCharacter(Id), what);
                Refused(SaveRefusal.Damaged, () => SavedCharacter.Visitor(bytes), what);
            }
        }

        [Test]
        public void AFileFromANewerGameIsRefusedAndNothingIsTouched()
        {
            foreach (string ending in new[] { "", ".new", ".bak", ".old1", ".old2", ".old3" })
            {
                PretendDisk disk = SavedOften(6);
                var saves = new Saves(disk);
                SavedCharacter mine = saves.OpenCharacter(Id).It;
                // Something is behind what this version knows, as rule 6 says.
                disk.Files[Main + ending] = FromVersion(disk.Files[Main], 2, 1, 2, 3);
                int steps = disk.Steps.Count;

                Refused(SaveRefusal.NewerGame, () => saves.OpenCharacter(Id), ending);
                Refused(SaveRefusal.NewerGame, () => saves.Save(mine, Evening), ending);
                Assert.AreEqual(steps, disk.Steps.Count, ending);
            }
        }

        [Test]
        public void AWholeFileWithSomethingUnknownInItIsFromANewerGameToo()
        {
            // The same format, but there is something in it that this game cannot have written.
            byte[] file = SavedOften(1).Files[Main];
            foreach (byte[] unknown in new[] { FromVersion(file, 1, 7), FromVersion(file, 0) })
            {
                var disk = new PretendDisk(new Dictionary<string, byte[]> { [Main] = unknown, [Main + ".bak"] = file });
                Refused(SaveRefusal.NewerGame, () => new Saves(disk).OpenCharacter(Id));
                Refused(SaveRefusal.NewerGame, () => SavedCharacter.Visitor(unknown));
                Assert.AreEqual(0, disk.Steps.Count);
            }
        }

        [Test]
        public void AFileUnderAWrongNameIsNotOpened()
        {
            PretendDisk disk = SavedOften(1);
            disk.Files[Other.ToString("N") + ".character"] = disk.Files[Main];
            disk.Files[Id.ToString("N") + ".world"] = disk.Files[Main];

            Refused(SaveRefusal.Damaged, () => new Saves(disk).OpenCharacter(Other), "another character's file");
            Refused(SaveRefusal.Damaged, () => new Saves(disk).OpenWorld(Id), "a character is not a World");

            // Nor does it hide a copy of the right one, though it was saved more often.
            PretendDisk often = SavedOften(5);
            var other = new SavedCharacter(Other, "Reed", new Bag(), 77);
            new Saves(often).Save(other, Evening);
            often.Files[Other.ToString("N") + ".character.bak"] = often.Files[Other.ToString("N") + ".character"];
            often.Files[Other.ToString("N") + ".character"] = often.Files[Main];
            Assert.AreEqual(77, new Saves(often).OpenCharacter(Other).It.SecondsPlayed);
        }

        [Test]
        public void AWholeFileThatCannotBeIsRefused()
        {
            byte[] character = SavedOften(1).Files[Main];

            byte[] notOurs = character.Take(character.Length - 4).ToArray();
            notOurs[0] ^= 1;
            Refused(SaveRefusal.Damaged, () => SavedCharacter.Visitor(Closed(notOurs)), "another mark");

            foreach (byte highest in new byte[] { 0xFF, 0x7F })
            {
                byte[] time = character.Take(character.Length - 4).ToArray();
                time[37] = highest;
                Refused(SaveRefusal.NewerGame, () => SavedCharacter.Visitor(Closed(time)), "a time before or after all times");
            }

            // The bag is last, and before it is written how long it is.
            byte[] huge = character.Take(character.Length - 4).ToArray();
            BitConverter.GetBytes(500_000_000).CopyTo(huge, huge.Length - new Bag().Pack().Length - 4);
            huge = Closed(huge);
            long before = GC.GetAllocatedBytesForCurrentThread();
            Refused(SaveRefusal.NewerGame, () => SavedCharacter.Visitor(huge), "a bag longer than the file");
            Assert.Less(GC.GetAllocatedBytesForCurrentThread() - before, 1_000_000);
        }

        [Test]
        public void AWorldWithOneChunkTwiceAndAnotherMissingIsRefused()
        {
            var disk = new PretendDisk();
            SavedWorld saved = SmallWorld();
            new Saves(disk).Save(saved, Evening);
            string name = Id.ToString("N") + ".world";
            byte[][] parts = saved.World.Chunks.Select(chunk => saved.World.Pack(chunk)).Select(part => BitConverter.GetBytes(part.Length).Concat(part).ToArray()).ToArray();
            byte[] file = disk.Files[name];
            IEnumerable<byte> start = file.Take(file.Length - 4 - parts.Sum(part => part.Length));
            Assert.AreEqual(file, Closed(start.Concat(parts.SelectMany(part => part)).ToArray()), "This is how a World is written.");

            parts[2] = parts[1];
            disk.Files[name] = Closed(start.Concat(parts.SelectMany(part => part)).ToArray());

            Refused(SaveRefusal.NewerGame, () => new Saves(disk).OpenWorld(Id));
        }

        // Files written by the first version

        // Written down on 2026-12-24. Never make them again: they stand for what players already have.
        private const string FirstCharacter = "TE5UTgIBW62PD8vZn0ahZXCGdyiVDgEAAAAAAAAAABSrrvxh3wgEV3JlbjsAAAAAAAAAEQAAAEIBAQMBDAABAAEAAADjHkN3RKPXgw==";
        private const string FirstWorld = "TE5UTgEBW62PD8vZn0ahZXCGdyiVDgEAAAAAAAAAABSrrvxh3wgLT2xkIEhhcmJvdXJNDgAAAAAAACgAIwBQAAAAASgAIwAAAAAAYmIYBaMhMBoCoyEwGgKjITAaAiMtBBhHmodH/TsaAqMhMBoCoyEwGgKjITAaAqMhMBoCoyEwGgKjITAaAoCNwBAAAGSJVXlrAAAAASgAIwABAAAAYoAAFkYcACLNwIBDmnFUHhICo+GDPQQgoTOafrCHDuOgyT+weBqlR0NgNARGQ2A0BEZDYDQERkNgNARGQ2A0BIZ9CDANex+OenA0BEZDYDQERkNgNARGQwAweAgAAIVDV/tTAAAAASgAIwAAAAEAYqAxYBwFoyEwGgKDNgRonP1HjR8NgdEQGA2B0RAYDYHREBgNgdEQGA2B0RAYDYHREBgNgdEQGA2B0RAYDYHREABsAEMAAKfXuhdkAAAAASgAIwABAAEAYoACRhwAKs2AQ5oRKs+KS35UfDQERkNg8IYANP+OUqMhMBoCoyEwGgKjITAaAqMhMBoCoyEwGgKjITAaAqMhMBoCoyFAKAQ4CCkYlR8NgdEQAGzwhQAAk8eZ9aB34H8=";

        [Test]
        public void FilesOfTheFirstVersionStillOpen()
        {
            var disk = new PretendDisk(new Dictionary<string, byte[]>
            {
                [Main] = Convert.FromBase64String(FirstCharacter),
                [Id.ToString("N") + ".world"] = Convert.FromBase64String(FirstWorld),
            });

            Opened<SavedCharacter> character = new Saves(disk).OpenCharacter(Id);
            Opened<SavedWorld> world = new Saves(disk).OpenWorld(Id);

            Assert.AreEqual(("Wren", 59L, OpenedAs.Fine, Evening), (character.It.Name, character.It.SecondsPlayed, character.As, character.SavedAt));
            Assert.AreEqual((new Stack(ItemKind.Stone, 12), true), (character.It.Bag[3], character.It.Bag.IsFavourite(3)));
            Assert.AreEqual(("Old Harbour", 3661L, OpenedAs.Fine, Evening), (world.It.Name, world.It.SecondsPlayed, world.As, world.SavedAt));
            AssertSame(SmallWorld().World, world.It.World);
        }

        // Host and Guest

        [Test]
        public void AGuestTakesTheirCharacterToAnotherWorldAndTheHostNeverWritesIt()
        {
            PretendDisk guests = SavedOften(1), hosts = new PretendDisk();
            SavedCharacter own = new Saves(guests).OpenCharacter(Id).It;
            own.Bag.Put(1, new Stack(ItemKind.Stone, 5));

            SavedCharacter visitor = SavedCharacter.Visitor(own.Pack());

            Assert.AreEqual((Id, "Wren", 1L, 5), (visitor.Id, visitor.Name, visitor.SecondsPlayed, visitor.Bag[1].Count));
            Assert.IsTrue(visitor.IsVisitor);
            Refused(SaveRefusal.Visitor, () => new Saves(hosts).Save(visitor, Evening));
            Refused(SaveRefusal.Visitor, () => new Saves(hosts).Save(visitor, SmallWorld(), Evening));
            Assert.AreEqual(0, hosts.Steps.Count);

            // Their own PC writes them, whichever World they are in.
            new Saves(guests).Save(own, Evening);
            Assert.AreEqual(5, new Saves(guests).OpenCharacter(Id).It.Bag[1].Count);
        }
    }
}
