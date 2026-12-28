using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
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
            // The list says whether there is one, as it does for the player. If all that is there is damaged, begin anew.
            SavedCharacter character = saves.ListCharacters().Any(info => info.Refusal == null) ? saves.OpenCharacter(Id).It : Character();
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

        // Where things are in a file: mark 0, kind 4, version 5, known kinds 6, id 8, number 24, time 32, name 40.
        private const int KnownAt = 6, NumberAt = 24, TimeAt = 32, NameAt = 40;

        /// <summary>The same file with another save number, and perhaps something else changed.</summary>
        private static byte[] AsNumber(byte[] file, long number, Action<byte[]> changed = null)
        {
            byte[] bytes = file.Take(file.Length - 4).ToArray();
            BitConverter.GetBytes(number).CopyTo(bytes, NumberAt);
            changed?.Invoke(bytes);
            return Closed(bytes);
        }

        /// <summary>A whole file, but the length of its bag is less than nothing.</summary>
        private static byte[] WithUnreadableBag(byte[] file, long number) => AsNumber(file, number, bytes =>
            BitConverter.GetBytes(-1).CopyTo(bytes, NameAt + 1 + "Wren".Length + 8));

        private static IEnumerable<byte> Part(byte[] record) => BitConverter.GetBytes(record.Length).Concat(record);

        /// <summary>What versions 4 to 10 added, with nothing in it: to a World, and to a character.</summary>
        private static readonly byte[] NoFinds = Part(new WorldFinds().Pack()).Concat(Part(new LooseItems().Pack())).Concat(Part(new LastLamps().Pack())).Concat(new byte[3]).Concat(SavedBossesTests.NoneYet).ToArray(),
            NothingNew = Part(new CharacterFinds().Pack()).Concat(Part(new BossGifts().Pack())).Concat(Part(new Owed().Pack())).Concat(new byte[4 + 27 + 3])
                .Concat(Part(new SavedCharacter(Guid.NewGuid(), "Wren", new Bag()).PackKnown()))
                .Concat(Part(new Met().Pack())).ToArray();

        private static byte[] Closed(byte[] bytes)
        {
            uint number = 2166136261;
            foreach (byte one in bytes)
                number = unchecked((number ^ one) * 16777619);
            return bytes.Concat(BitConverter.GetBytes(number)).ToArray();
        }

        // Written by version 11, by a GitHub run, before anything was bought or known. Never make them again.
        private const string BeforeTheShopWorld = "TE5UTgELBQBODw4rXJ0+TZpXbx9qDCoRAQAAAAAAAAAAIHnER2PfCAtPbGQgSGFyYm91cgAAAAAAAAAADAAQAF8AAAABDAAQAAAAAABiQAKMWACSNAMWacZReUQIDMXwwebmUbGREwKI1DvKGg2B0RAYDYHREBgNgdEQGA2B0RAYDYHREBgNgdEQGA2B0RAYDYHREBgNgdEQAGy4hQAAs5oIVQAAAAAAAAAAAA4AAABGAQAAAAAAAAAAKMQDTAoAAABMAQAAAAB+IaoUCgAAAFcBAAAAAMVo/oAAAAAAAAAAAAAAAAgAAABWAQAAePAKZAAAAAAHAAAAUgEA1EU61wEAAAAAkArODg==",
            BeforeTheShopCharacter = "TE5UTgILBQAdO4pcQnoLT48OPSybfkoiAQAAAAAAAAAAIHnER2PfCARXcmVuAAAAAAAAAAA+AAAAQgMDAQABAAcAAQAAAAIAAgAGAAEAAAAKAAMAFQABAAAAAwQAMgABAAAABQAzAAEAAAAGAFkAAQAAAOJt2s4AAAAAAAAAAAAAAAAAAAAAEwAAAEgBCAAAAE0BAABTofFvAEAIcxYKAAAARwEBTQAAKyPc/RYAAABTAQAAAAABAAAAAgAPAAEAAAB8DxZTKQAAAAAAAAHR+NE=";

        [Test]
        public void TheFilesFromBeforeTheShopStillOpen()
        {
            var world = new Guid("2b0e0f4e-9d5c-4d3e-9a57-6f1f6a0c2a11");
            var who = new Guid("5c8a3b1d-7a42-4f0b-8f0e-3d2c9b7e4a22");
            byte[] first = Convert.FromBase64String(BeforeTheShopWorld), second = Convert.FromBase64String(BeforeTheShopCharacter);
            Assert.AreEqual((11, 11), (first[5], second[5]));
            var saves = new Saves(new PretendDisk(new Dictionary<string, byte[]>
            {
                [world.ToString("N") + ".world"] = first,
                [who.ToString("N") + ".character"] = second,
            }));
            Assert.AreEqual(0, saves.OpenWorld(world).It.Shop.Bought(who, ItemKind.RestPotion, 0));
            SavedCharacter it = saves.OpenCharacter(who).It;
            Assert.AreEqual(41, it.Coins);
            // What is in the bag, on them, owed to them and what bosses gave.
            CollectionAssert.AreEquivalent(new[]
            {
                ItemKind.StrayHand, ItemKind.Lamp, ItemKind.Felt, ItemKind.ScrapPick, ItemKind.Axe, ItemKind.Hammer,
                ItemKind.Scrap, ItemKind.SoftLanding
            }, it.Known);
        }

        // The fixed FirstBaker file with the empty personal chests, shop and traps of the pre-Quest layout.
        private const string BeforeQuests = "TE5UTgEQBQCSysVx8agsS4MQaZzP2SigAgAAAAAAAAAAYA+afmLfCAVDcnVtYgAAAAAAAAAADAAQAGIAAAABDAAQAAAAAABiQAKMWAATEsAizYiknWFUHjMEBnv4YLp4VGQkhQBy+hxlj4bAaAiMhsBoCIyGwGgIjIbAaAiMhsBoCIyGwGgIjIbAaAiMhsBoCIyGwGgIADa8QgAA0SYjNQAAAAABAAAAAAAAAA0AAABPAQEAGwUCAgD0V0jwAQAAAAAAAAAAAAAAAAwAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAMAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAABQAAAAsAAAABAAAAAQAAAAIAAAACAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAEAAAAOBQAAAAIAAAABAAAAAAAAAAAAAAAAAAAAAAAAAA4AAABGAQAAAAAAAAAAKMQDTAoAAABMAQAAAAB+IaoUCgAAAFcBAAAAAMVo/oAAAAAAAAAAAAAAAAgAAABWAQAAePAKZAAAAAAHAAAAUgEA1EU61wcAAAABAQEFAAIAAAAAAAoAAABIAQAAAABiAQIGDAAAAAAAAAAAAAAAAAAAAPeH1tY=";

        [Test]
        public void AWorldFromBeforePegsQuestsReopensWithoutACellar()
        {
            var id = new Guid("71c5ca92-a8f1-4b2c-8310-699ccfd928a0");
            string name = id.ToString("N") + ".world";
            var disk = new PretendDisk(new Dictionary<string, byte[]> { [name] = Convert.FromBase64String(BeforeQuests) });
            Assert.AreEqual(16, disk.Files[name][5]);
            var saves = new Saves(disk);
            SavedWorld world = saves.OpenWorld(id).It;
            Assert.AreEqual(new Spot(5, 2), world.Residents.Crumb.Value.Feet);
            Assert.IsFalse(world.Residents.All.ContainsKey(ResidentKind.Peg));
            Assert.IsNull(world.Quests.Mark);
            saves.Save(world, Evening);
            Assert.AreEqual(23, disk.Files[name][5]);
            Assert.AreEqual(1, saves.OpenWorld(id).It.Residents.All.Count);
        }

        // Written by version 19, by GitHub run 52313934120, before anybody had a bed of their own. Wren touched a lamp at 5, 1
        // and then a bed at 3, 1. Never make it again.
        private const string BeforeOwnBeds = "TE5UTgETBQARERERERERERERERERERERAQAAAAAAAAAAFKuu/GHfCAtPbGQgSGFyYm91cgAAAAAAAAAAKAAjAGEAAAACKAAjAAAAAABiGAWjITAaAqMhMBoCoyEwGgKjITAaAqMhMBoCoyEwGgKjITAaAqMhMBoCoyEwGgKjITAaAqMhMBoCoyEwGgKjITAaAqMhMBoCoyEwGgKADfkQAACHMKAneQAAAAIoACMAAQAAAGKAAkYcACrNgEOacVQeEgKj4YM9BCChwzCafrAHz6DJP7B4GqVHQ2A0BEZDYDQERkNgNARGQ2A0BEZDYDQERkNgNARGQ2A0BEZDYDQERkNgNARGQ2A0BEZDYDQERkNgNARGQ2A0BAAbuiEAAFFwV4VnAAAAAigAIwAAAAEAYqAxYBwFoyEwGgKDNgRonP1HjR8NgdEQGA2B0RAYDYHREBgNgdEQGA2B0RAYDYHREBgNgdEQGA2B0RAYDYHREBgNgdEQGA2B0RAYDYHREBgNgdEQAIyOIQAABor9wXIAAAACKAAjAAEAAQBigAJGHAAqzYBDmpGQPC59o+KjITAaAgMfArD8O0qPhsBoCIyGwGgIjIbAaAiMhsBoCIyGwGgIjIbAaAiMhsBoCIyGwGgIjIbAaAiMhsBoCIyGwGgIjIbAaAiMhsBoCAA29EMAAGj7/zwAAAAAAAAAAAAOAAAARgEAAAAAAAAAACjEA0wKAAAATAEAAAAAfiGqFCsAAABXAQEAAABbrY8Py9mfRqFlcIZ3KJUOAgMAAAABAAAABQAAAAEAAADValj5AAAAAAAAAAAAAAAIAAAAVgEAAHjwCmQAAAAABwAAAFIBANRFOtcBAAAAAAAAAAAKAAAASAEAAAAAYgECBgwAAAAAAAAAAAAAAAAAAAAJAAAAUQEAAADNUjjcCgAAAFABAAAAACrBsehOAAAATgEA////////////////////////////////AAAAAP////////////////////8AAAAAAAAAAAAAAAABAAAAAQAAAAAAAAAAAADoUdgHPcSSXw==";

        [Test]
        public void AWorldFromBeforeOwnBedsOpensAndATouchedBedIsNobodysOwn()
        {
            var id = new Guid("11111111-1111-1111-1111-111111111111");
            byte[] file = Convert.FromBase64String(BeforeOwnBeds);
            Assert.AreEqual(19, file[5]);
            var disk = new PretendDisk(new Dictionary<string, byte[]> { [id.ToString("N") + ".world"] = file });
            SavedWorld world = new Saves(disk).OpenWorld(id).It;
            var wren = new Guid("0f8fad5b-d9cb-469f-a165-70867728950e");
            Assert.AreEqual(new[] { new Spot(3, 1), new Spot(5, 1) }, world.Lamps.Of(wren));
            Assert.IsNull(world.Beds.Of(wren));
        }

        [Test]
        public void TheTrapsOfAWorldAreKept()
        {
            SavedWorld before = SmallWorld();
            int thread = before.Traps.AddThread(new Spot(8, 1), new Spot(8, 4));
            int organ = before.Traps.AddOrgan(new Spot(2, 1), true, thread);
            var disk = new PretendDisk();
            new Saves(disk).Save(before, Evening);
            Assert.AreEqual(23, disk.Files[Id.ToString("N") + ".world"][5]);
            SavedWorld after = new Saves(disk).OpenWorld(before.Id).It;
            CollectionAssert.AreEqual(new[] { thread, organ }, after.Traps.All.Select(one => one.Number));
            Assert.AreEqual(thread, after.Traps.Find(organ).TiedTo);
        }

        [Test]
        public void AWorldFromBeforeTheTrapsHasNone()
        {
            SavedWorld before = SmallWorld();
            var disk = new PretendDisk();
            new Saves(disk).Save(before, Evening);
            string name = Id.ToString("N") + ".world";
            byte[] file = disk.Files[name].SkipLast(4 + Part(before.Traps.Pack()).Count() + Part(before.Quests.Pack()).Count() + Part(before.Been.Pack()).Count() + Part(before.Night.Pack()).Count() + Part(before.Named.Pack()).Count() + Part(before.Beds.Pack()).Count()).ToArray();
            file[5] = 14;
            disk.Files[name] = Closed(file);

            Assert.IsEmpty(new Saves(disk).OpenWorld(before.Id).It.Traps.All);
        }

        private static readonly Spot AChest = new Spot(5, 1), APlayersChest = new Spot(7, 1);

        // Version 21 added this part; only the beds come after it.
        private static SavedWorld WithNamed(params Spot[] chests)
        {
            SavedWorld world = SmallWorld();
            world.Objects.Put(new WorldObject(ObjectKind.Chest, AChest));
            world.Objects.Put(new WorldObject(ObjectKind.Pot, new Spot(9, 1)));
            world.Objects.Put(new WorldObject(ItemKind.Chest, APlayersChest, Other));
            world.Named.Unpack(NamesOf(chests));
            return world;
        }

        private static byte[] NamesOf(params Spot[] chests) => Closed(new byte[] { (byte)'C', 1 }.Concat(BitConverter.GetBytes(chests.Length))
            .Concat(chests.SelectMany((spot, i) => new Guid(i + 1, 0, 0, new byte[8]).ToByteArray()
                .Concat(BitConverter.GetBytes(spot.X)).Concat(BitConverter.GetBytes(spot.Y)))).ToArray());

        [Test]
        public void TheChestsThatMapLettersNamedAreKept()
        {
            var disk = new PretendDisk();
            SavedWorld before = WithNamed(AChest, AChest);
            new Saves(disk).Save(before, Evening);
            string name = Id.ToString("N") + ".world";
            Assert.AreEqual(23, disk.Files[name][5]);
            CollectionAssert.AreEqual(Part(NamesOf(AChest, AChest)), disk.Files[name].SkipLast(4 + Part(before.Beds.Pack()).Count()).TakeLast(4 + 6 + 2 * 24 + 4));
            NamedChests after = new Saves(disk).OpenWorld(Id).It.Named;
            Assert.AreEqual(((Spot?)AChest, (Spot?)AChest, (Spot?)null),
                (after.Of(new Guid(1, 0, 0, new byte[8])), after.Of(new Guid(2, 0, 0, new byte[8])), after.Of(new Guid(3, 0, 0, new byte[8]))));
        }

        [TestCase((byte)19)]
        [TestCase((byte)20)]
        public void AWorldFromBeforeTheMapLettersNamesNoChest(byte older)
        {
            SavedWorld before = WithNamed(AChest);
            var disk = new PretendDisk();
            new Saves(disk).Save(before, Evening);
            string name = Id.ToString("N") + ".world";
            byte[] file = disk.Files[name].SkipLast(4 + Part(before.Named.Pack()).Count() + Part(before.Beds.Pack()).Count()).ToArray();
            file[5] = older;
            disk.Files[name] = Closed(file);
            SavedWorld after = new Saves(disk).OpenWorld(Id).It;
            Assert.IsNull(after.Named.Of(new Guid(1, 0, 0, new byte[8])));
            CollectionAssert.AreEqual(before.Night.Pack(), after.Night.Pack());
        }

        // Version 22 has both, the names first. Whoever has a chest named may have a bed too, and lamps stand there of kinds that
        // came later than either.
        [Test]
        public void ANamedChestAndABedOfOnesOwnAreKeptTogetherAndVersion21HasTheNameAlone()
        {
            var who = new Guid(1, 0, 0, new byte[8]);
            Spot bed = new Spot(11, 1), lamp = new Spot(14, 1);
            SavedWorld before = WithNamed(AChest);
            before.Objects.Put(new WorldObject(new Thing(ItemKind.HouseBed), bed));
            before.Objects.Put(new WorldObject(new Thing(ItemKind.ShadeLamp), lamp));
            before.Beds.Unpack(Closed(new byte[] { (byte)'Z', 1 }.Concat(BitConverter.GetBytes(1)).Concat(who.ToByteArray())
                .Concat(BitConverter.GetBytes(bed.X)).Concat(BitConverter.GetBytes(bed.Y)).ToArray()));
            var disk = new PretendDisk();
            new Saves(disk).Save(before, Evening);
            string name = Id.ToString("N") + ".world";
            byte[] file = disk.Files[name];
            SavedWorld after = new Saves(disk).OpenWorld(Id).It;
            Assert.AreEqual(((Spot?)AChest, (Spot?)bed), (after.Named.Of(who), after.Beds.Of(who)));
            Assert.AreEqual((ObjectKind.Bed, ObjectKind.ShadeLamp), (after.Objects[bed].Kind, after.Objects[lamp].Kind));

            byte[] older = file.SkipLast(4 + Part(before.Beds.Pack()).Count()).ToArray();
            older[5] = 21;
            after = new Saves(new PretendDisk(new Dictionary<string, byte[]> { [name] = Closed(older) })).OpenWorld(Id).It;
            Assert.AreEqual(((Spot?)AChest, (Spot?)null), (after.Named.Of(who), after.Beds.Of(who)));
        }

        // Written by version 22, by GitHub run 52402378071, before a Small World's Plan was saved. Never make it again.
        private const string BeforeSmallPlans = "TE5UTgEWBQBbrY8Py9mfRqFlcIZ3KJUOAQAAAAAAAAAAFKuu/GHfCAtPbGQgSGFyYm91ck0OAAAAAAAAKAAjAGQAAAACKAAjAAAAAABiYhgFoyEwGgKjITAaAqMhMBoCIy0EGEeah0f9OxoCoyEwGgKjITAaAqMhMBoCoyEwGgKjITAaAqMhMBoCoyEwGgKjITAaAqMhMBoCoyEwGgKAjYAQAABHXrNnfQAAAAIoACMAAQAAAGKAABZGHAAizcCAQ5pxVB4SAqPhgz0EIKEzmn6whw7joMk/sHgapUdDYDQERkNgNARGQ2A0BEZDYDQERkNgNASGfQgwDXsfjnpwNARGQ2A0BEZDYDQERkNgNARGQ2A0BEZDYDQERkNgNAQAG8EhAADseWYuZwAAAAIoACMAAAABAGKgMWAcBaMhMBoCgzYEaJz9R40fDYHREBgNgdEQGA2B0RAYDYHREBgNgdEQGA2B0RAYDYHREBgNgdEQGA2B0RAYDYHREBgNgdEQGA2B0RAYDYHREACMjiEAAAaK/cF4AAAAAigAIwABAAEAYoACRhwAKs2AQ5oRKs+KS35UfDQERkNg8IYANP+OUqMhMBoCoyEwGgKjITAaAqMhMBoCoyEwGgKjITAaAqMhMBoCoyFAKAQ4CCkYlR8NgdEQGA2B0RAYDYHREBgNgdEQGA2B0RAAbOBDAACyk7fUAAAAAAEAAAAAAAAAUAAAAE8BBAAMBQEBAAgAAABDAQAAMSOZzwwHAQEFHgABAAAAeWaefCV03kCUS+B/wfkK5wgAAABDAQAAMSOZzwgJAQEAFAsBAQGfAAIAAADMJLB2Ak0AAAAAAAAAAwAAACgAAAAUAAAAFQAAABYAAAAUAAAAFQAAABYAAAAUAAAAFQAAABYAAAAUAAAAFQAAABYAAAAUAAAAFQAAABYAAAAUAAAAFQAAABYAAAAUAAAAFQAAABYAAAAUAAAAFQAAABYAAAAUAAAAFQAAABYAAAAUAAAAFQAAABYAAAAUAAAAFQAAABYAAAAUAAAAFQAAABYAAAAUAAAAFQAAABYAAAAUAAAAKAAAAAoAAAAKAAAACgAAAAoAAAAKAAAACgAAAAoAAAAKAAAACgAAAAoAAAAKAAAACgAAAAoAAAAKAAAACgAAAAoAAAAKAAAACgAAAAoAAAAKAAAACgAAAAoAAAAKAAAACgAAAAoAAAAKAAAACgAAAAoAAAAKAAAACgAAAAoAAAAKAAAACgAAAAoAAAAKAAAACgAAAAoAAAAKAAAACgAAAAoAAAAFAAAAFQAAABQAAAATAAAACAAAAAoAAAAYAAAAFQAAAAAAAAABAAAAAgAAABIAAAAHAAAACQAAAAAAAAAAAAAAAAAAAAAAAAACAAAAFgAAAAMAAAAMAAAABwAAAAEAAAAAAAAAAAADAAAAAwAAAAgAAAAGAAAAAAAAAAABAAAAAAEAAAAMAAAABAAAAAkAAAADAAAAAAEAAAADDwAAABUAAAAGAAAABQAAAAEAAAAhAAAABAAAABAADgAAAEYBAAAAAAAAAAAoxANMCgAAAEwBAAAAAH4hqhQKAAAAVwEAAAAAxWj+gAAAAAAAAAAAAAAACAAAAFYBAAB48ApkAAAAAAcAAABSAQDURTrXAQAAAAAAAAAACgAAAEgBAAAAAGIBAgYMAAAAAAAAAAAAAAAAAAAACQAAAFEBAAAAzVI43AoAAABQAQAAAAAqwbHoTgAAAE4BAP///////////////////////////////wAAAAD/////////////////////AAAAAAAAAAAAAAAAAQAAAAEAAAAAAAAAAAAA6FHYByIAAABDAQEAAAABAAAAAAAAAAAAAAAAAAAABQAAAAEAAADd2oKPIgAAAFoBAQAAAHlmnnwldN5AlEvgf8H5CucLAAAAAQAAAERm5O0NTBDQ";

        // The World in BeforeSmallPlans: every part up to the beds has something in it that a wrong step would move.
        private static SavedWorld OfVersion22()
        {
            SavedWorld world = WithNamed(AChest);
            Spot bed = new Spot(11, 1);
            world.Objects.Put(new WorldObject(new Thing(ItemKind.HouseBed), bed));
            world.Beds.Unpack(Closed(new byte[] { (byte)'Z', 1 }.Concat(BitConverter.GetBytes(1)).Concat(Other.ToByteArray())
                .Concat(BitConverter.GetBytes(bed.X)).Concat(BitConverter.GetBytes(bed.Y)).ToArray()));
            var plan = new WorldPlan
            {
                Seed = 77, Attempt = 3, Surface = Enumerable.Range(0, 40).Select(x => 20 + x % 3).ToArray(),
                LayerBorder = Enumerable.Repeat(10, 40).ToArray(), Start = new Spot(5, 21), Belfry = new Area(20, 19, 8, 10),
                BelfryFloor = new Spot(24, 21), GrumpyBoxChest = AChest, LowNoteChest = new Spot(33, 4)
            };
            plan.Reserved.Add(new Area(2, 18, 7, 9));
            plan.Ways.Add(new Way(new Area(12, 4, 9, 3), false));
            plan.Finds.Add(new Find(FindKind.Tree, new Spot(15, 21), 6));
            var lake = new Chamber(new Area(22, 3, 12, 7), 1, false, false);
            typeof(Chamber).GetProperty(nameof(Chamber.Kind)).SetValue(lake, ChamberKind.DryLake);
            plan.Chambers.Add(lake);
            plan.Chambers.Add(new Chamber(new Area(3, 3, 8, 6), 0, false, true));
            typeof(SavedWorld).GetProperty(nameof(SavedWorld.Plan)).SetValue(world, plan);
            return world;
        }

        [Test]
        public void AFileFromBeforeSmallPlansOpensUnchangedAndIsWrittenAsItWas()
        {
            byte[] file = Convert.FromBase64String(BeforeSmallPlans);
            Assert.AreEqual(22, file[5]);
            string name = Id.ToString("N") + ".world";
            var disk = new PretendDisk(new Dictionary<string, byte[]> { [name] = file });
            var saves = new Saves(disk);
            SavedWorld opened = saves.OpenWorld(Id).It, expected = OfVersion22();

            AssertSame(expected.World, opened.World);
            Assert.AreEqual(((Spot?)AChest, (Spot?)new Spot(11, 1)), (opened.Named.Of(new Guid(1, 0, 0, new byte[8])), opened.Beds.Of(Other)));
            Assert.IsNull(opened.Plan.Small);
            CollectionAssert.AreEqual(new[] { ChamberKind.DryLake, ChamberKind.None }, opened.Plan.Chambers.Select(chamber => chamber.Kind));
            CollectionAssert.AreEqual(expected.Plan.Surface, opened.Plan.Surface);

            // All but the head and the check number: no byte of an older World moves.
            saves.Save(opened, Evening);
            Assert.AreEqual(23, disk.Files[name][5]);
            Assert.AreEqual(file.Skip(NameAt).SkipLast(4).ToArray(), disk.Files[name].Skip(NameAt).SkipLast(4).ToArray());
        }

        [Test]
        public void ANameWithoutAChestOfTheWorldIsDamage()
        {
            foreach (Spot wrong in new[] { new Spot(6, 1), APlayersChest, new Spot(9, 1), new Spot(400, 1), new Spot(-1, 1) })
            {
                var disk = new PretendDisk();
                new Saves(disk).Save(WithNamed(AChest, wrong), Evening);
                Refused(SaveRefusal.Damaged, () => new Saves(disk).OpenWorld(Id), wrong.ToString());
            }
        }

        [Test]
        public void ADamagedListOfNamesChangesNothing()
        {
            SavedWorld world = WithNamed(AChest);
            byte[] good = NamesOf(AChest, AChest), twice = good.SkipLast(4).ToArray(), fewer = good.SkipLast(4).ToArray(), other = good.SkipLast(4).ToArray();
            twice[6 + 24] = 1;
            fewer[2] = 1;
            other[0] = (byte)'W';
            foreach (byte[] bad in new[] { good.SkipLast(1).ToArray(), Closed(twice), Closed(fewer), Closed(other) })
                Assert.Throws<InvalidDataException>(() => world.Named.Unpack(bad));
            Assert.AreEqual((Spot?)AChest, world.Named.Of(new Guid(1, 0, 0, new byte[8])));
            Assert.IsNull(world.Named.Of(new Guid(2, 0, 0, new byte[8])));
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
            disk.Files[Guid.Empty.ToString("N") + ".world"] = new byte[3];
            disk.Files[Other.ToString("N") + ".worldly"] = new byte[3];
            disk.Files[Other.ToString("N") + ".world.done"] = new byte[1];
            disk.Files.Remove(Main);

            CollectionAssert.AreEqual(new[] { Id }, saves.ListWorlds().Select(info => info.Id));
            CollectionAssert.AreEquivalent(new[] { Id, Other }, saves.ListCharacters().Select(info => info.Id));
        }

        [Test]
        public void TheListTellsWhatAPlayerChoosesBy()
        {
            var disk = new PretendDisk();
            SavedCharacter wren = Character(59);
            SavedWorld harbour = SmallWorld();
            harbour.Visits.Enter(wren, Other);
            new Saves(disk).Save(wren, harbour, Evening);

            SaveInfo world = new Saves(disk).ListWorlds().Single(), character = new Saves(disk).ListCharacters().Single();

            Assert.AreEqual((Id, (SaveRefusal?)null, "Old Harbour", 3661L, Evening, 40, 35),
                (world.Id, world.Refusal, world.Name, world.SecondsPlayed, world.SavedAt, world.Width, world.Height));
            Assert.AreEqual((Id, (SaveRefusal?)null, "Wren", 59L, Evening, 0, 0),
                (character.Id, character.Refusal, character.Name, character.SecondsPlayed, character.SavedAt, character.Width, character.Height));
            Assert.AreEqual(DateTimeKind.Utc, world.SavedAt.Kind);
        }

        [Test]
        public void TheListSaysWhatCannotBeOpenedAndShowsTheNewestThatCan()
        {
            PretendDisk disk = SavedOften(3);
            SaveInfo Listed() => new Saves(disk).ListCharacters().Single();

            disk.Files[Main] = Broken(disk.Files[Main]);
            Assert.AreEqual(((SaveRefusal?)null, 2L), (Listed().Refusal, Listed().SecondsPlayed), "the backup");

            byte[] next = SavedOften(4).Files[Main];
            foreach (Action<byte[]> wrong in new Action<byte[]>[]
            {
                bytes => bytes[NameAt] = 200, // longer than the file
                bytes => bytes[NameAt + 1] = (byte)'\n',
                bytes => bytes[NameAt + 1 + "Wren".Length + 7] = 0xFF, // played less than nothing
            })
            {
                disk.Files[Main] = AsNumber(next, 4, wrong);
                Assert.AreEqual(((SaveRefusal?)null, 2L), (Listed().Refusal, Listed().SecondsPlayed));
            }

            byte[] backup = disk.Files[Main + ".bak"];
            disk.Files[Main + ".bak"] = FromVersion(backup, 250);
            Assert.AreEqual(SaveRefusal.NewerGame, Listed().Refusal);

            foreach (string name in disk.Files.Keys.ToArray())
                disk.Files[name] = backup.Take(backup.Length - 1).Append((byte)(backup[backup.Length - 1] ^ 1)).ToArray();
            Assert.AreEqual(SaveRefusal.Damaged, Listed().Refusal, "Its name can be read, but it is not to be trusted.");
            foreach (string name in disk.Files.Keys.ToArray())
                disk.Files[name] = new byte[50];
            Assert.AreEqual(SaveRefusal.Damaged, Listed().Refusal);
        }

        [Test]
        public void AWorldOfASizeThatCannotBeDoesNotHideItsBackupInTheList()
        {
            var disk = new PretendDisk();
            var saves = new Saves(disk);
            SavedWorld harbour = SmallWorld();
            saves.Save(harbour, Evening);
            saves.Save(harbour, Evening);
            string name = Id.ToString("N") + ".world";
            byte[] main = disk.Files[name];
            // Long enough for all the Chunks of 8000 x 6000, which is still more than a World can have.
            byte[] large = main.Concat(new byte[1_000_000]).ToArray();
            foreach ((ushort width, ushort height) in new (ushort, ushort)[] { (0, 0), (0, 35), (40, 0), (65535, 65535), (65535, 610), (400, 350), (8000, 6000) })
            {
                disk.Files[name] = AsNumber(width == 8000 ? large : main, 9, bytes =>
                {
                    int at = NameAt + 1 + "Old Harbour".Length + 8;
                    BitConverter.GetBytes(width).CopyTo(bytes, at);
                    BitConverter.GetBytes(height).CopyTo(bytes, at + 2);
                });

                SaveInfo listed = new Saves(disk).ListWorlds().Single();
                Assert.AreEqual(((SaveRefusal?)null, 40, 35), (listed.Refusal, listed.Width, listed.Height), $"{width} x {height}");
                Assert.AreEqual(OpenedAs.OlderCopy, new Saves(disk).OpenWorld(Id).As, $"{width} x {height}");
            }
        }

        [Test]
        public void TheListDoesNotUnpackTheWorlds()
        {
            var disk = new PretendDisk();
            new Saves(disk).Save(new SavedWorld(Id, "Wide", new World(4000, 1000)), Evening);
            var saves = new Saves(disk);
            long before = GC.GetAllocatedBytesForCurrentThread();

            Assert.AreEqual(4000, saves.ListWorlds().Single().Width);

            // Its Blocks alone take 24 million.
            Assert.Less(GC.GetAllocatedBytesForCurrentThread() - before, 3_000_000);
        }

        [Test]
        public void ANameIsShortAndReadableAndTimePlayedNeverRunsBackwardsBelowZero()
        {
            foreach (string name in new[] { "", "  ", "a\nb", "a\ud800", new string('x', Saved.LongestName + 1) })
                Assert.Throws<ArgumentException>(() => new SavedCharacter(Id, name, new Bag()), name);
            Assert.Throws<ArgumentNullException>(() => new SavedCharacter(Id, null, new Bag()));
            Assert.Throws<ArgumentException>(() => new SavedCharacter(Guid.Empty, "Wren", new Bag()));
            Assert.Throws<ArgumentNullException>(() => new SavedCharacter(Id, "Wren", null));
            Assert.Throws<ArgumentNullException>(() => new SavedWorld(Id, "Wren", (World)null));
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
            CollectionAssert.AreEquivalent(new[] { "", ".bak", ".old1", ".old2", ".old3", ".done", ".lock" }.Select(ending => Main + ending), disk.Files.Keys);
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
        public void AfterAFullDiskTheSaveOfAnotherCopyIsStillNotOverwritten()
        {
            PretendDisk disk = SavedOften(2);
            var saves = new Saves(disk);
            SavedCharacter mine = saves.OpenCharacter(Id).It;
            saves.Save(mine, Evening);
            disk.Before = _ => throw new IOException("The disk is full.");
            Assert.Throws<IOException>(() => saves.Save(mine, Evening));
            Assert.Throws<IOException>(() => saves.Save(mine, Evening));
            disk.Before = _ => { };
            SaveNext(disk, 50);

            Refused(SaveRefusal.SavedElsewhere, () => saves.Save(mine, Evening));

            Assert.AreEqual(50, new Saves(disk).OpenCharacter(Id).It.SecondsPlayed);
        }

        [Test]
        public void ASaveOfMyOwnThatWasNotFinishedIsKnownAgain()
        {
            foreach (string step in new[] { $"move {Main} to {Main}.bak", $"move {Main}.new to {Main}", $"write {Main}.done" })
            {
                PretendDisk disk = SavedOften(2);
                var saves = new Saves(disk);
                SavedCharacter mine = saves.OpenCharacter(Id).It;
                mine.SecondsPlayed = 3;
                disk.Before = now =>
                {
                    if (now == step)
                        throw new IOException("Held by another program.");
                };
                Assert.Throws<IOException>(() => saves.Save(mine, Evening), step);
                mine.SecondsPlayed = 4;
                Assert.Throws<IOException>(() => saves.Save(mine, Evening), step + ", again");
                disk.Before = _ => { };
                mine.SecondsPlayed = 5;

                saves.Save(mine, Evening);

                Opened<SavedCharacter> opened = new Saves(disk).OpenCharacter(Id);
                Assert.AreEqual((5L, OpenedAs.Fine), (opened.It.SecondsPlayed, opened.As), step);
            }
        }

        [Test]
        public void ASaveOfMyOwnThatCouldNotBeReadBackIsKnownAgain()
        {
            PretendDisk disk = SavedOften(2);
            var saves = new Saves(disk);
            SavedCharacter mine = saves.OpenCharacter(Id).It;
            // It is whole on the disk, but reading it back failed.
            disk.Reading = name => name == Main + ".new" ? new IOException("Not now.") : null;
            Assert.Throws<IOException>(() => saves.Save(mine, Evening));
            disk.Reading = _ => null;
            mine.SecondsPlayed = 7;

            saves.Save(mine, Evening);

            Assert.AreEqual(7, new Saves(disk).OpenCharacter(Id).It.SecondsPlayed);
        }

        [Test]
        public void ButWhatAnotherCopySavedOnTopOfItIsNotMine()
        {
            PretendDisk disk = SavedOften(2);
            var saves = new Saves(disk);
            SavedCharacter mine = saves.OpenCharacter(Id).It;
            disk.Before = step =>
            {
                if (step.StartsWith($"move {Main} "))
                    throw new IOException("Held by another program.");
            };
            Assert.Throws<IOException>(() => saves.Save(mine, Evening));
            disk.Before = _ => { };
            SaveNext(disk, 50);

            Refused(SaveRefusal.SavedElsewhere, () => saves.Save(mine, Evening));
        }

        [Test]
        public void WhoOpenedMyUnfinishedSaveCannotSaveOverTheNextOne()
        {
            PretendDisk disk = SavedOften(2);
            Saves saves = new Saves(disk), others = new Saves(disk);
            SavedCharacter mine = saves.OpenCharacter(Id).It;
            disk.Before = step =>
            {
                if (step.StartsWith($"move {Main} "))
                    throw new IOException("Held by another program.");
            };
            Assert.Throws<IOException>(() => saves.Save(mine, Evening));
            disk.Before = _ => { };
            SavedCharacter theirs = others.OpenCharacter(Id).It;
            mine.SecondsPlayed = 8;
            saves.Save(mine, Evening);

            Refused(SaveRefusal.SavedElsewhere, () => others.Save(theirs, Evening));

            Assert.AreEqual(8, new Saves(disk).OpenCharacter(Id).It.SecondsPlayed);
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
        public void TheWorldIsSavedBeforeTheCharacter()
        {
            var disk = new PretendDisk();
            SavedCharacter wren = Character();
            SavedWorld harbour = SmallWorld();
            harbour.Visits.Enter(wren, Other);
            new Saves(disk).Save(wren, harbour, Evening);

            int world = disk.Steps.FindLastIndex(step => step.Contains(".world")), character = disk.Steps.FindIndex(step => step.Contains(".character"));
            Assert.That(world, Is.GreaterThanOrEqualTo(0));
            Assert.That(character, Is.GreaterThan(world));
        }

        // The power goes

        [Test]
        public void APowerCutAtAnyMomentCostsAtMostTheTimeSinceTheLastSave()
        {
            int looked = 0;
            for (int saved = 0; saved <= 5; saved++)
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
            // 0: there was no save before, so there need not be one now.
            if (before == 0 && new Saves(disk).ListCharacters().All(info => info.Refusal == SaveRefusal.Damaged))
                return 0;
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
                disk.Files[Main + ending] = FromVersion(disk.Files[Main], 250, 1, 2, 3);
                int steps = disk.Steps.Count;

                Refused(SaveRefusal.NewerGame, () => saves.OpenCharacter(Id), ending);
                Refused(SaveRefusal.NewerGame, () => saves.Save(mine, Evening), ending);
                Assert.AreEqual(steps, disk.Steps.Count, ending);
            }
        }

        [Test]
        public void AFileThatNeedsNewerKindsIsFromANewerGameToo()
        {
            foreach (string ending in new[] { "", ".new", ".bak", ".old1", ".old2", ".old3" })
            {
                PretendDisk disk = SavedOften(6);
                var saves = new Saves(disk);
                SavedCharacter mine = saves.OpenCharacter(Id).It;
                // The format is the same, but it says that it may hold an Item which this game does not have.
                byte[] newer = AsNumber(disk.Files[Main], 1, bytes => BitConverter.GetBytes((ushort)(Saves.KnownKinds + 1)).CopyTo(bytes, KnownAt));
                disk.Files[Main + ending] = newer;
                int steps = disk.Steps.Count;

                Refused(SaveRefusal.NewerGame, () => saves.OpenCharacter(Id), ending);
                Refused(SaveRefusal.NewerGame, () => saves.Save(mine, Evening), ending);
                Refused(SaveRefusal.NewerGame, () => SavedCharacter.Visitor(newer), ending);
                Assert.AreEqual(steps, disk.Steps.Count, ending);
            }
        }

        /// <summary>
        /// What each number of Saves.KnownKinds stands for: everything a file may hold. If this fails, you added
        /// something. Raise the number by one and add a line here. Never change a line of a game that players have.
        /// </summary>
        private static readonly string[] Known =
        {
            null,
            "ItemKind Stone:1:999 Rubble:1:999 Silt:1:999 Timber:1:999 BrassOre:2:999 Lamp:1:999 StrayHand:1:99 HardStone:1:999 ColdIronOre:3:999; "
                + "Tuning None Snappy Long Shoving Biting Glowing Airy Taut Waiting Stubborn Giving Jingling Friendly Sturdy Striding Beaming Muffled Generous; "
                + "BlockKind None Frame Stone Rubble Silt Timber BrassOre HardStone ColdIronOre; "
                + "WallKind None Stone; "
                + "BlockShape Full RisesRight RisesLeft CeilingRisesRight CeilingRisesLeft Half; "
                + "Sickness None Hush Crumble Hurry; "
                + "marks 15; "
                + "stages 8; "
                + "parts 6 8 32; "
                + "places 48; "
                + "name 32; "
                + "World 40000000",
            // Crafting, platforms, objects, the Plan of the World maker, tools to wear, house timber, brick and glass.
            "ItemKind Stone:1:999 Rubble:1:999 Silt:1:999 Timber:1:999 BrassOre:2:999 Lamp:1:999 StrayHand:1:99 HardStone:1:999 ColdIronOre:3:999"
                + " FlatStone:1:999 CandleWax:1:999 BedSpring:1:999 LampOil:1:999 Lampcap:1:999 Scrap:1:999"
                + " SnipperIron:2:999 LeadPipe:2:999 SiltPearl:2:999 PaperWing:2:999 Button:2:999 Felt:1:999"
                + " ThreadWax:2:999 BellBronze:3:999 Workbench:1:99 Platform:1:999 Springbow:1:99"
                + " PocketCandle:1:99 WalkingKettle:1:99 NineSkips:1:99 Chest:1:99 Door:1:99 Table:1:99"
                + " Chair:1:99 Bed:2:99 PracticeDummy:1:99 Forge2:1:99 BrassBar:2:999 Glass:1:999 Brick:1:999"
                + " Hook:2:99 LampPost:2:99 PaperLantern:2:99 PearlLamp:2:99 SnipperAxe:2:99"
                + " SnipperHammer:2:99 RopeShot:2:999 BellPick:3:99 Popper:2:99 DinnerBell:2:99 ScrapPick:1:99 Axe:1:99 StreetLamp:2:99 LowNote:2:99 GrumpyBox:2:99 FeltSoles:1:99 SecondKnot:2:99 SpareFuse:2:99 PorchLight:2:99 ButtonMice:2:99 LamplighterCage:2:99; "
                + "Tuning None Snappy Long Shoving Biting Glowing Airy Taut Waiting Stubborn Giving Jingling Friendly Sturdy Striding Beaming Muffled Generous; "
                + "BlockKind None Frame Stone Rubble Silt Timber BrassOre HardStone ColdIronOre HouseTimber Brick Glass; "
                + "WallKind None Stone; "
                + "BlockShape Full RisesRight RisesLeft CeilingRisesRight CeilingRisesLeft Half Platform; "
                + "Sickness None Hush Crumble Hurry; "
                + "marks 15; "
                + "stages 8; "
                + "parts 6 8 32; "
                + "places 48; "
                + "name 32; "
                + "World 40000000; "
                + "ObjectKind None Start Tree ScrapHeap Glowbud OldBed Lampcap FlatStone Pot SpareFlame StreetLamp PipeMouth"
                + " Chest Lamp Hook Workbench Forge2 Door Table Chair Bed PracticeDummy LampPost PaperLantern PearlLamp DinnerBell Popper; "
                + "FindKind Start Lamp Hook Tree ScrapHeap Glowbud Bed Lampcap FlatStone Pot Chest SpareFlame StreetLamp PipeMouth",
            // The Doorknocker, and the lands of fixed places.
            "ItemKind Stone:1:999 Rubble:1:999 Silt:1:999 Timber:1:999 BrassOre:2:999 Lamp:1:999 StrayHand:1:99 HardStone:1:999 ColdIronOre:3:999"
                + " FlatStone:1:999 CandleWax:1:999 BedSpring:1:999 LampOil:1:999 Lampcap:1:999 Scrap:1:999"
                + " SnipperIron:2:999 LeadPipe:2:999 SiltPearl:2:999 PaperWing:2:999 Button:2:999 Felt:1:999"
                + " ThreadWax:2:999 BellBronze:3:999 Workbench:1:99 Platform:1:999 Springbow:1:99"
                + " PocketCandle:1:99 WalkingKettle:1:99 NineSkips:1:99 Chest:1:99 Door:1:99 Table:1:99"
                + " Chair:1:99 Bed:2:99 PracticeDummy:1:99 Forge2:1:99 BrassBar:2:999 Glass:1:999 Brick:1:999"
                + " Hook:2:99 LampPost:2:99 PaperLantern:2:99 PearlLamp:2:99 SnipperAxe:2:99"
                + " SnipperHammer:2:99 RopeShot:2:999 BellPick:3:99 Popper:2:99 DinnerBell:2:99 ScrapPick:1:99 Axe:1:99 StreetLamp:2:99 LowNote:2:99 GrumpyBox:2:99 FeltSoles:1:99 SecondKnot:2:99 SpareFuse:2:99 PorchLight:2:99 ButtonMice:2:99 LamplighterCage:2:99 Doorknocker:2:99"
                + " Jelly:1:999 FlowerSeed:1:999 Honey:1:999 BouncingBoots:1:99 Glowbud:1:999; "
                + "Tuning None Snappy Long Shoving Biting Glowing Airy Taut Waiting Stubborn Giving Jingling Friendly Sturdy Striding Beaming Muffled Generous; "
                + "BlockKind None Frame Stone Rubble Silt Timber BrassOre HardStone ColdIronOre HouseTimber Brick Glass; "
                + "WallKind None Stone; "
                + "BlockShape Full RisesRight RisesLeft CeilingRisesRight CeilingRisesLeft Half Platform; "
                + "Sickness None Hush Crumble Hurry; "
                + "marks 15; "
                + "stages 8; "
                + "parts 6 8 32; "
                + "places 48; "
                + "name 32; "
                + "World 40000000; "
                + "ObjectKind None Start Tree ScrapHeap Glowbud OldBed Lampcap FlatStone Pot SpareFlame StreetLamp PipeMouth"
                + " Chest Lamp Hook Workbench Forge2 Door Table Chair Bed PracticeDummy LampPost PaperLantern PearlLamp DinnerBell Popper; "
                + "FindKind Start Lamp Hook Tree ScrapHeap Glowbud Bed Lampcap FlatStone Pot Chest SpareFlame StreetLamp PipeMouth; "
                + "LandKind None Caverns LongMeadow SunkCity OpenSky",
            // Meadow soil, and Crumb of the larger World. And what the Hill Ram,
            // the Crowcoat and the Chimney Mole leave, and acorns.
            "ItemKind Stone:1:999 Rubble:1:999 Silt:1:999 Timber:1:999 BrassOre:2:999 Lamp:1:999 StrayHand:1:99 HardStone:1:999 ColdIronOre:3:999"
                + " FlatStone:1:999 CandleWax:1:999 BedSpring:1:999 LampOil:1:999 Lampcap:1:999 Scrap:1:999"
                + " SnipperIron:2:999 LeadPipe:2:999 SiltPearl:2:999 PaperWing:2:999 Button:2:999 Felt:1:999"
                + " ThreadWax:2:999 BellBronze:3:999 Workbench:1:99 Platform:1:999 Springbow:1:99"
                + " PocketCandle:1:99 WalkingKettle:1:99 NineSkips:1:99 Chest:1:99 Door:1:99 Table:1:99"
                + " Chair:1:99 Bed:2:99 PracticeDummy:1:99 Forge2:1:99 BrassBar:2:999 Glass:1:999 Brick:1:999"
                + " Hook:2:99 LampPost:2:99 PaperLantern:2:99 PearlLamp:2:99 SnipperAxe:2:99"
                + " SnipperHammer:2:99 RopeShot:2:999 BellPick:3:99 Popper:2:99 DinnerBell:2:99 ScrapPick:1:99 Axe:1:99 StreetLamp:2:99 LowNote:2:99 GrumpyBox:2:99 FeltSoles:1:99 SecondKnot:2:99 SpareFuse:2:99 PorchLight:2:99 ButtonMice:2:99 LamplighterCage:2:99 Doorknocker:2:99"
                + " Jelly:1:999 FlowerSeed:1:999 Honey:1:999 BouncingBoots:1:99 Glowbud:1:999 MeadowSoil:1:999"
                + " MossWool:1:999 RootHorn:1:999 HardHead:1:99 PatchCloth:1:999 TurnipLantern:1:999 TurnipGrin:1:99 Velvet:1:999 DirtyFingernails:1:99 Acorn:1:999; "
                + "Tuning None Snappy Long Shoving Biting Glowing Airy Taut Waiting Stubborn Giving Jingling Friendly Sturdy Striding Beaming Muffled Generous; "
                + "BlockKind None Frame Stone Rubble Silt Timber BrassOre HardStone ColdIronOre HouseTimber Brick Glass MeadowSoil; "
                + "WallKind None Stone; "
                + "BlockShape Full RisesRight RisesLeft CeilingRisesRight CeilingRisesLeft Half Platform; "
                + "Sickness None Hush Crumble Hurry; "
                + "marks 15; "
                + "stages 8; "
                + "parts 6 8 32; "
                + "places 48; "
                + "name 32; "
                + "World 40000000; "
                + "ObjectKind None Start Tree ScrapHeap Glowbud OldBed Lampcap FlatStone Pot SpareFlame StreetLamp PipeMouth"
                + " Chest Lamp Hook Workbench Forge2 Door Table Chair Bed PracticeDummy LampPost PaperLantern PearlLamp DinnerBell Popper Crumb; "
                + "FindKind Start Lamp Hook Tree ScrapHeap Glowbud Bed Lampcap FlatStone Pot Chest SpareFlame StreetLamp PipeMouth Crumb; "
                + "LandKind None Caverns LongMeadow SunkCity OpenSky",
            // What came after the last game with players: the first Armour (#76), the things of the meadow Mobs (#70), what Great-Uncle Gulp gives (#74), the places
            // of the Long Meadow (#72), Peg (#73) and the ground and plants of the side lands (#81), what the Dandelion Owlet leaves (#71), the first things of the Whitewood's Mobs (#85), the Reel with Old Hush's memory lamp (#86), those of the Singing Dunes (#87), the built back walls with the first hammer (#89), the faces (#88), who lives in a room (#90), and Old Hush's own weapons (#80).
            "ItemKind Stone:1:999 Rubble:1:999 Silt:1:999 Timber:1:999 BrassOre:2:999 Lamp:1:999 StrayHand:1:99 HardStone:1:999"
                + " ColdIronOre:3:999 FlatStone:1:999 CandleWax:1:999 BedSpring:1:999 LampOil:1:999 Lampcap:1:999 Scrap:1:999"
                + " SnipperIron:2:999 LeadPipe:2:999 SiltPearl:2:999 PaperWing:2:999 Button:2:999 Felt:1:999 ThreadWax:2:999"
                + " BellBronze:3:999 Workbench:1:99 Platform:1:999 Springbow:1:99 PocketCandle:1:99 WalkingKettle:1:99 NineSkips:1:99"
                + " Chest:1:99 Door:1:99 Table:1:99 Chair:1:99 Bed:2:99 PracticeDummy:1:99 Forge2:1:99 BrassBar:2:999 Glass:1:999"
                + " Brick:1:999 Hook:2:99 LampPost:2:99 PaperLantern:2:99 PearlLamp:2:99 SnipperAxe:2:99 SnipperHammer:2:99 RopeShot:2:999"
                + " BellPick:3:99 Popper:2:99 DinnerBell:2:99 ScrapPick:1:99 Axe:1:99 StreetLamp:2:99 LowNote:2:99 GrumpyBox:2:99"
                + " FeltSoles:1:99 SecondKnot:2:99 SpareFuse:2:99 PorchLight:2:99 ButtonMice:2:99 LamplighterCage:2:99 Doorknocker:2:99"
                + " Jelly:1:999 FlowerSeed:1:999 Honey:1:999 BouncingBoots:1:99 Glowbud:1:999 MeadowSoil:1:999"
                + " MossWool:1:999 RootHorn:1:999 HardHead:1:99 PatchCloth:1:999 TurnipLantern:1:999 TurnipGrin:1:99 Velvet:1:999 DirtyFingernails:1:99 Acorn:1:999"
                + " SoftLanding:2:99 PondOnAStick:2:99 StayThere:2:99 TenDrops:2:99 LittleUncle:2:99 Boat:2:99 AppleTree:2:99 LamplighterCoat:2:99"
                + " LamplighterBoots:2:99 RestPotion:1:99 SleepyBells:2:99 Reel:2:99 Hammer:1:99 Snow:1:999 FrozenSoil:1:999 Ice:1:999 Sand:1:999 Sandstone:1:999 CutSandstone:1:999"
                + " FirCone:2:999 Cactus:2:999 FrostMint:3:999 Saltwort:3:999 DandelionDown:1:999 RoundEyes:1:99 Fur:2:999 OneMoreCoat:2:99 SnowRoller:2:99 WhiteHide:2:999 Claw:2:999 HoldYourBreath:2:99 SummerGem:2:999 ThumbSkates:2:99 Icicle:2:99 BucketAndSpade:2:99 Bandage:2:999 ShoppingList:2:99 StoneWall:1:999 TimberWall:1:999 BrickWall:1:999 GlassWall:1:999 Bone:2:999 ThighBone:2:99 StripedSkin:2:999 LongBone:2:999 ParasolHat:2:99 BellPull:2:99 UnderGlass:2:99 Sacking:2:999 WoodenHead:2:99 CamelSpit:2:99 Bun:2:1 ColdBun:2:1 PaintPot:2:99 Brush:2:1 PaintRoller:2:1 Scraper:2:1 Stamp:3:999 MapLetter:3:99 ReturnedPost:3:99 OtherBoot:3:99 Forge3:3:99 ColdIronBar:3:999 Chestnut:1:999 Conker:2:99 ColdNose:2:99 LongSting:2:99 ClaimTicket:3:999 HouseNail:2:999 Latchkey:2:99 HouseDoor:2:99 HouseTable:2:99 HouseChair:2:99 HouseBed:2:99 HouseChest:2:99 HouseLamp:2:99 TurnipLamp:1:999 ConeLamp:2:999 ShadeLamp:2:999; "
                + "Tuning None Snappy Long Shoving Biting Glowing Airy Taut Waiting Stubborn Giving Jingling Friendly Sturdy Striding"
                + " Beaming Muffled Generous; "
                + "BlockKind None Frame Stone Rubble Silt Timber BrassOre HardStone ColdIronOre HouseTimber Brick Glass MeadowSoil Snow"
                + " FrozenSoil Ice Sand Sandstone PackedSand CutSandstone ClearIce; "
                + "WallKind None Stone FrozenSoil Sandstone BuiltStone BuiltTimber BuiltBrick BuiltGlass; "
                + "BlockShape Full RisesRight RisesLeft CeilingRisesRight CeilingRisesLeft Half Platform; "
                + "Sickness None Hush Crumble Hurry; "
                + "marks 15; "
                + "stages 8; "
                + "parts 6 8 32; "
                + "places 48; "
                + "name 32; "
                + "World 40000000; "
                + "ObjectKind None Start Tree ScrapHeap Glowbud OldBed Lampcap FlatStone Pot SpareFlame StreetLamp PipeMouth Chest Lamp"
                + " Hook Workbench Forge2 Door Table Chair Bed PracticeDummy LampPost PaperLantern PearlLamp DinnerBell Popper Crumb"
                + " Boat AppleTree EmptyPlot UnlitLamp Signpost Peg Fir Palm Cactus FrostMint Saltwort MemoryLamp Forge3 TurnipLamp ConeLamp ShadeLamp; "
                + "FindKind Start Lamp Hook Tree ScrapHeap Glowbud Bed Lampcap FlatStone Pot Chest SpareFlame StreetLamp PipeMouth Crumb"
                + " EmptyPlot UnlitLamp Signpost Peg Fir Palm Cactus FrostMint Saltwort; "
                + "LandKind None Caverns LongMeadow SunkCity OpenSky Whitewood SingingDunes; "
                + "WearKind None Cage Coat Boots Pick Axe Hammer Accessory; "
                + "MaskShape Wick Reed Tallow Glim; "
                + "FlameShape Wick Reed Tallow Glim; "
                + "FlameColour Gold Green CandleWhite Blue; "
                + "ResidentKind None Crumb Peg; TrapKind PinOrgan TripThread",
        };

        [Test]
        public void WhoAddsAKindAlsoRaisesTheNumber()
        {
            int Internal(Type type, string name) => Convert.ToInt32(type.GetField(name, BindingFlags.NonPublic | BindingFlags.Static).GetRawConstantValue());
            string Names<T>() => typeof(T).Name + " " + string.Join(" ", Enum.GetValues(typeof(T)).Cast<T>());
            string now = string.Join("; ",
                "ItemKind " + string.Join(" ", Enum.GetValues(typeof(ItemKind)).Cast<ItemKind>().Skip(1).Select(kind => $"{kind}:{Item.Of(kind).Stage}:{Item.Of(kind).Largest}")),
                Names<Tuning>(), Names<BlockKind>(), Names<WallKind>(), Names<BlockShape>(), Names<Sickness>(),
                "marks " + Internal(typeof(Block), "EveryMark"),
                "stages " + Internal(typeof(Thing), "LastStage"),
                $"parts {Internal(typeof(Thing), "MostParts")} {Internal(typeof(Thing), "MostJoins")} {Internal(typeof(Thing), "MostPartsInAll")}",
                "places " + Bag.Places,
                "name " + Saved.LongestName,
                "World " + Internal(typeof(World), "MostBlocks"),
                Names<ObjectKind>(), Names<FindKind>(), Names<LandKind>(), Names<WearKind>(),
                Names<MaskShape>(), Names<FlameShape>(), Names<FlameColour>(), Names<ResidentKind>(), Names<TrapKind>());

            Assert.AreEqual(Known.Length - 1, Saves.KnownKinds);
            Assert.AreEqual(Known[Saves.KnownKinds], now);
        }

        [Test]
        public void AWholeFileThatCannotBeReadIsDamagedForOpeningAndForSaving()
        {
            byte[] next = SavedOften(4).Files[Main];
            foreach (byte[] broken in new[]
            {
                // Version 0 with nothing else wrong: it ends with the bag, as version 1 did.
                FromVersion(next, 2, 7), FromVersion(Convert.FromBase64String(FirstCharacter), 0), WithUnreadableBag(next, 4),
                AsNumber(next, 4, bytes => BitConverter.GetBytes((ushort)0).CopyTo(bytes, KnownAt)),
                AsNumber(next, 0), AsNumber(next, -5), AsNumber(next, long.MaxValue), AsNumber(next, long.MinValue),
            })
            {
                Refused(SaveRefusal.Damaged, () => new Saves(new PretendDisk(new Dictionary<string, byte[]> { [Main] = broken })).OpenCharacter(Id));

                PretendDisk disk = SavedOften(4);
                byte[] backup = disk.Files[Main + ".bak"];
                disk.Files[Main] = broken;
                disk.Steps.Clear();
                var saves = new Saves(disk);
                Opened<SavedCharacter> opened = saves.OpenCharacter(Id);
                Assert.AreEqual((3L, OpenedAs.OlderCopy), (opened.It.SecondsPlayed, opened.As));
                Assert.AreEqual(0, disk.Steps.Count, "Opening only reads.");

                opened.It.SecondsPlayed = 5;
                saves.Save(opened.It, Evening);

                Assert.AreEqual(broken, disk.Files[Main + ".damaged"]);
                Assert.AreEqual(backup, disk.Files[Main + ".bak"]);
                opened = new Saves(disk).OpenCharacter(Id);
                Assert.AreEqual((5L, OpenedAs.Fine), (opened.It.SecondsPlayed, opened.As));
            }
        }

        [Test]
        public void AnUnreadableFileThatIsNotTheNewestIsNotMadeTheBackupEither()
        {
            PretendDisk disk = SavedOften(3);
            byte[] backup = disk.Files[Main + ".bak"], broken = WithUnreadableBag(disk.Files[Main], 3);
            disk.Files[Main + ".new"] = SavedOften(4).Files[Main];
            disk.Files[Main] = broken;
            disk.Before = step =>
            {
                if (step == "write " + Main + ".done")
                    throw new IOException("Stop here.");
            };

            Assert.Throws<IOException>(() => SaveNext(disk, 5));

            Assert.AreEqual(broken, disk.Files[Main + ".damaged"]);
            Assert.AreEqual(backup, disk.Files[Main + ".bak"]);
        }

        [Test]
        public void ANumberThatCannotGoHigherIsNotSavedOver()
        {
            const long highest = 1L << 48;
            PretendDisk disk = SavedOften(2);
            byte[] last = AsNumber(disk.Files[Main], highest);
            disk.Files[Main] = last;
            var saves = new Saves(disk);
            SavedCharacter character = saves.OpenCharacter(Id).It;
            int steps = disk.Steps.Count;

            Refused(SaveRefusal.Damaged, () => saves.Save(character, Evening));

            Assert.AreEqual(steps, disk.Steps.Count);
            disk.Files[Main] = AsNumber(last, highest - 1);
            character = saves.OpenCharacter(Id).It;
            character.SecondsPlayed = 9;
            saves.Save(character, Evening);
            Assert.AreEqual(9, new Saves(disk).OpenCharacter(Id).It.SecondsPlayed);
        }

        [Test]
        public void ACharacterThatWasNeverSavedMayVisit()
        {
            byte[] packed = Character().Pack();

            Assert.AreEqual("Wren", SavedCharacter.Visitor(packed).Name);
            Refused(SaveRefusal.Damaged, () => SavedCharacter.Visitor(AsNumber(packed, -1)));
        }

        [Test]
        public void AForgedSizeTakesNoMemory()
        {
            var disk = new PretendDisk();
            new Saves(disk).Save(SmallWorld(), Evening);
            string name = Id.ToString("N") + ".world";
            byte[] forged = disk.Files[name].Take(NameAt + 1 + "Old Harbour".Length + 8).Concat(BitConverter.GetBytes((ushort)65535)).Concat(BitConverter.GetBytes((ushort)610)).ToArray();
            disk.Files[name] = Closed(forged);
            long before = GC.GetAllocatedBytesForCurrentThread();

            Refused(SaveRefusal.Damaged, () => new Saves(disk).OpenWorld(Id));

            Assert.Less(GC.GetAllocatedBytesForCurrentThread() - before, 1_000_000);
        }

        [Test]
        public void AFileUnderAWrongNameIsNotOpened()
        {
            PretendDisk disk = SavedOften(1);
            disk.Files[Other.ToString("N") + ".character"] = disk.Files[Main];
            disk.Files[Id.ToString("N") + ".world"] = disk.Files[Main];

            Refused(SaveRefusal.Damaged, () => new Saves(disk).OpenCharacter(Other), "another character's file");
            Refused(SaveRefusal.Damaged, () => new Saves(disk).OpenWorld(Id), "a character is not a World");
            Assert.AreEqual(SaveRefusal.Damaged, new Saves(disk).ListWorlds().Single().Refusal, "nor is it listed as one");
            var worlds = new PretendDisk();
            new Saves(worlds).Save(SmallWorld(), Evening);
            worlds.Files[Main] = worlds.Files[Id.ToString("N") + ".world"];
            Assert.AreEqual(SaveRefusal.Damaged, new Saves(worlds).ListCharacters().Single().Refusal, "a World is not a character");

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
                time[TimeAt + 7] = highest;
                Refused(SaveRefusal.Damaged, () => SavedCharacter.Visitor(Closed(time)), "a time before or after all times");
            }

            // Before the bag is written how long it is, and after it come the visit and what is new.
            byte[] huge = character.Take(character.Length - 4).ToArray();
            BitConverter.GetBytes(500_000_000).CopyTo(huge, huge.Length - NothingNew.Length - 16 - new Bag().Pack().Length - 4);
            huge = Closed(huge);
            long before = GC.GetAllocatedBytesForCurrentThread();
            Refused(SaveRefusal.Damaged, () => SavedCharacter.Visitor(huge), "a bag longer than the file");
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
            byte[] nothingElse = new byte[2 + 2 + 4 + 1].Concat(NoFinds).ToArray(); // no visits, the sky from row 0, no objects, no Plan, no finds, nothing loose, no last lamps, the ground from row 0, no fixed places, the first hour, no bosses
            IEnumerable<byte> start = file.Take(file.Length - 4 - nothingElse.Length - parts.Sum(part => part.Length));
            Assert.AreEqual(file, Closed(start.Concat(parts.SelectMany(part => part)).Concat(nothingElse).ToArray()), "This is how a World is written.");

            parts[2] = parts[1];
            disk.Files[name] = Closed(start.Concat(parts.SelectMany(part => part)).Concat(nothingElse).ToArray());

            Refused(SaveRefusal.Damaged, () => new Saves(disk).OpenWorld(Id));
        }

        // Where the sky begins

        /// <summary>40 x 35. The ground is 10 high, and some columns are open further down.</summary>
        private static SavedWorld WithHoles()
        {
            var world = new World(40, 35) { SkyFrom = 21 };
            for (int x = 0; x < 40; x++)
                for (int y = 0; y < 10; y++)
                    if (x != 9 || y < 5)
                        world[new Spot(x, y)] = new Block(BlockKind.Stone);
            // Column 9 is open down to row 5, with a platform across.
            world[new Spot(9, 12)] = new Block(BlockKind.Timber, BlockShape.Platform);
            // Deeper, but with a back wall, and a cave that nobody sees from above.
            for (int y = 2; y < 10; y++)
                world[new Spot(5, y)] = new Block(BlockKind.None, wall: WallKind.Stone);
            world[new Spot(20, 1)] = default;
            return new SavedWorld(Id, "Old Harbour", world);
        }

        [Test]
        public void TheRowWhereTheSkyBeginsIsInTheFileWhateverWasDugSince([Values(0, 21, 35)] int row)
        {
            var disk = new PretendDisk();
            SavedWorld saved = WithHoles();
            saved.World.SkyFrom = row;
            new Saves(disk).Save(saved, Evening);
            Assert.AreEqual(row, new Saves(disk).OpenWorld(Id).It.World.SkyFrom);
        }

        [Test]
        public void ASkyAboveTheWorldIsDamage()
        {
            var disk = new PretendDisk();
            new Saves(disk).Save(WithHoles(), Evening);
            string name = Id.ToString("N") + ".world";
            byte[] body = disk.Files[name].SkipLast(4).ToArray();
            // Behind it are the number of Chunks with objects, the Plan, the finds and what lies loose.
            int at = body.Length - NoFinds.Length - 1 - 4 - 2;
            Assert.AreEqual(21, body[at]);
            body[at] = 36;
            disk.Files[name] = Closed(body);
            Refused(SaveRefusal.Damaged, () => new Saves(disk).OpenWorld(Id));
        }

        [Test]
        public void AnOlderFileHasNoDaylightBelowItsLowestOpenColumn()
        {
            var disk = new PretendDisk();
            string name = Id.ToString("N") + ".world";
            int SkyOfVersion2(SavedWorld world)
            {
                new Saves(disk).Save(world, Evening);
                // Version 2 ends behind the visits.
                byte[] body = disk.Files[name].SkipLast(4 + NoFinds.Length + 1 + 4 + 2).ToArray();
                body[5] = 2;
                disk.Files[name] = Closed(body);
                return new Saves(disk).OpenWorld(Id).It.World.SkyFrom;
            }

            Assert.AreEqual(5, SkyOfVersion2(WithHoles()));

            disk = new PretendDisk();
            var full = new World(3, 4);
            for (int x = 0; x < 3; x++)
                full[new Spot(x, 3)] = new Block(BlockKind.Stone);
            Assert.AreEqual(4, SkyOfVersion2(new SavedWorld(Id, "Old Harbour", full)), "no daylight at all");
        }

        // Files written by the first version

        // Written down on 2026-12-24. Never make them again: they stand for what players already have.
        private const string FirstCharacter = "TE5UTgIBAQBbrY8Py9mfRqFlcIZ3KJUOAQAAAAAAAAAAFKuu/GHfCARXcmVuOwAAAAAAAAARAAAAQgEBAwEMAAEAAQAAAOMeQ3eNT23y";
        private const string FirstWorld = "TE5UTgEBAQBbrY8Py9mfRqFlcIZ3KJUOAQAAAAAAAAAAFKuu/GHfCAtPbGQgSGFyYm91ck0OAAAAAAAAKAAjAFAAAAABKAAjAAAAAABiYhgFoyEwGgKjITAaAqMhMBoCIy0EGEeah0f9OxoCoyEwGgKjITAaAqMhMBoCoyEwGgKjITAaAqMhMBoCgI3AEAAAZIlVeWsAAAABKAAjAAEAAABigAAWRhwAIs3AgEOacVQeEgKj4YM9BCChM5p+sIcO46DJP7B4GqVHQ2A0BEZDYDQERkNgNARGQ2A0BEZDYDQEhn0IMA17H456cDQERkNgNARGQ2A0BEZDADB4CAAAhUNX+1MAAAABKAAjAAAAAQBioDFgHAWjITAaAoM2BGic/UeNHw2B0RAYDYHREBgNgdEQGA2B0RAYDYHREBgNgdEQGA2B0RAYDYHREBgNgdEQAGwAQwAAp9e6F2QAAAABKAAjAAEAAQBigAJGHAAqzYBDmhEqz4pLflR8NARGQ2DwhgA0/45SoyEwGgKjITAaAqMhMBoCoyEwGgKjITAaAqMhMBoCoyEwGgKjIUAoBDgIKRiVHw2B0RAAbPCFAACTx5n1mWaoCA==";

        // GitHub run 51859821748, before paint was saved.
        private const string BeforePaint = "TE5UTgILBQBbrY8Py9mfRqFlcIZ3KJUOAQAAAAAAAAAAFKuu/GHfCARXcmVuOwAAAAAAAAAIAAAAQgMAAEJixR8AAAAAAAAAAAAAAAAAAAAAEwAAAEgBCAAAAE0BAABTofFvAEAIcxYIAAAARwEAAO0m6I4OAAAAUwEAAAAAAAAAADlqqCA5AAAAAAAAQDPkjA==";

        [Test]
        public void PaintPotsFollowTheCoins()
        {
            var disk = new PretendDisk(new Dictionary<string, byte[]> { [Main] = Convert.FromBase64String(BeforePaint) });
            var saves = new Saves(disk);
            SavedCharacter character = saves.OpenCharacter(Id).It;
            Assert.AreEqual((57, 59L), (character.Coins, character.SecondsPlayed));
            for (int colour = 1; colour <= 27; colour++)
            {
                Assert.AreEqual(0, character.PaintPots[colour]);
                character.PaintPots[colour] = (byte)(colour + 2);
            }
            saves.Save(character, Evening);
            byte[] file = disk.Files[Main];
            Assert.AreEqual(23, file[5]);
            int first = file.Length - 4 - Part(character.Met.Pack()).Count() - Part(character.PackKnown()).Count() - 3 - 27;
            Assert.AreEqual(57, BitConverter.ToInt32(file, first - 4));
            CollectionAssert.AreEqual(Enumerable.Range(3, 27).Select(i => (byte)i), file.Skip(first).Take(27));
            SavedCharacter again = new Saves(disk).OpenCharacter(Id).It;
            for (int colour = 1; colour <= 27; colour++)
                Assert.AreEqual(colour + 2, again.PaintPots[colour]);
            foreach (int index in new[] { 0, 12, 26 })
                Refused(SaveRefusal.Damaged, () => SavedCharacter.Visitor(AsNumber(file, 1, bytes => bytes[first + index] = 30)));
        }

        [Test]
        public void ACharacterFromBeforeTheShopKeepsPotsAndFaceAndKnowsWhatTheyHave()
        {
            SavedCharacter before = Character();
            before.Face = new Face(MaskShape.Tallow, FlameShape.Reed, FlameColour.Blue);
            before.Coins = 57;
            before.PaintPots[1] = 29;
            before.PaintPots[27] = 3;
            before.Bag.Put(10, new Stack(ItemKind.Felt, 2));
            before.Owed.Add(new Stack(ItemKind.BedSpring, 1));
            var disk = new PretendDisk();
            new Saves(disk).Save(before, Evening);
            byte[] file = disk.Files[Main].SkipLast(4 + Part(before.PackKnown()).Count() + Part(before.Met.Pack()).Count()).ToArray();
            file[5] = 13;
            disk.Files[Main] = Closed(file);

            for (int turn = 0; turn < 2; turn++)
            {
                var saves = new Saves(disk);
                SavedCharacter it = saves.OpenCharacter(Id).It;
                Assert.AreEqual((before.Face, 57, 29, 0, 3), (it.Face, it.Coins, it.PaintPots[1], it.PaintPots[2], it.PaintPots[27]));
                CollectionAssert.IsSubsetOf(new[] { ItemKind.Felt, ItemKind.BedSpring }, it.Known);
                Assert.IsFalse(it.Known.Contains(ItemKind.Button));
                saves.Save(it, Evening);
                Assert.AreEqual(23, disk.Files[Main][5]);
            }
        }

        [TestCase(ItemKind.Bun)]
        [TestCase(ItemKind.ColdBun)]
        public void BunCannotComeInAsSomethingOwed(ItemKind kind)
        {
            var owed = new Owed();
            owed.Add(new Stack(ItemKind.RestPotion, 1));
            byte[] bytes = owed.Pack().SkipLast(4).ToArray();
            // Record header, coins, number of piles, pile size, then the kind.
            const int where = 2 + 4 + 4 + 2;
            Assert.AreEqual((ushort)ItemKind.RestPotion, BitConverter.ToUInt16(bytes, where));
            // Of the same stage as the bun, or its stage would be refused and not the bun.
            bytes[where + 2] = 2;
            BitConverter.GetBytes((ushort)ItemKind.Fur).CopyTo(bytes, where);
            var other = new Owed();
            other.Unpack(Closed(bytes));
            Assert.AreEqual(ItemKind.Fur, other.Things.Single().Kind, "This is how it is forged.");
            BitConverter.GetBytes((ushort)kind).CopyTo(bytes, where);
            Assert.Throws<InvalidDataException>(() => owed.Unpack(Closed(bytes)));
            Assert.AreEqual(ItemKind.RestPotion, owed.Things.Single().Kind);
        }

        [TestCase(ItemKind.Bun)]
        [TestCase(ItemKind.ColdBun)]
        public void BunTravelsOnTheLineButNeverInTheCharacterFile(ItemKind kind)
        {
            var disk = new PretendDisk();
            var who = Character();
            who.Bag.Put(1, new Stack(ItemKind.Button, 6), favourite: true);
            who.Bag.Put(47, new Stack(kind, 1), favourite: true);
            who.PaintPots[27] = 12;
            int before = who.Bag.Version;
            new Saves(disk).Save(who, Evening);
            var read = new Saves(disk).OpenCharacter(Id).It;
            Assert.IsTrue(read.Bag[47].IsNothing);
            Assert.IsFalse(read.Bag.IsFavourite(47));
            Assert.AreEqual((6, true, 12), (read.Bag.CountOf(ItemKind.Button), read.Bag.IsFavourite(1), (int)read.PaintPots[27]));
            Assert.AreEqual(before, who.Bag.Version);
            Assert.AreEqual(kind, SavedCharacter.Visitor(who.Pack()).Bag[47].Kind);
        }

        [Test]
        public void BunIsLeftOutOfTheWorldOnTheGroundAndOnAMouse(
            [Values(ItemKind.Bun, ItemKind.ColdBun)] ItemKind kind, [Values] bool carried)
        {
            var disk = new PretendDisk();
            var world = SmallWorld();
            var loose = world.Loose;
            loose.Add(new Stack(ItemKind.Felt, 3), new Spot(3, 5));
            int id = loose.Add(new Stack(kind, 1), new Spot(4, 5));
            if (carried)
                loose.Carry(id);
            loose.Add(new Stack(ItemKind.Scrap, 2), new Spot(5, 5));
            new Saves(disk).Save(world, Evening);
            Assert.AreEqual((kind, carried), (loose[id].Kind, loose.IsCarried(id)));
            var again = new Saves(disk).OpenWorld(Id).It.Loose;
            CollectionAssert.AreEqual(new[] { new Stack(ItemKind.Felt, 3), new Stack(ItemKind.Scrap, 2) },
                again.Ids.Select(i => again[i]));
        }

        [Test]
        public void BunIsAbsentFromTheVisitBytesAlreadyBeforeEnteringAgain(
            [Values(ItemKind.Bun, ItemKind.ColdBun)] ItemKind kind, [Values] bool leave)
        {
            var disk = new PretendDisk();
            var world = SmallWorld();
            var visitor = SavedCharacter.Visitor(Character().Pack());
            world.Visits.Enter(visitor, Other);
            visitor.PaintPots[1] = 24;
            visitor.Bag.Put(12, new Stack(ItemKind.Felt, 4));
            byte[] without = visitor.Pack();
            visitor.Bag.Put(1, new Stack(kind, 1));
            if (leave)
                world.Visits.Leave(Id);
            new Saves(disk).Save(world, Evening);
            Assert.AreEqual(leave ? 0 : 1, visitor.Bag.CountOf(kind));
            byte[] file = disk.Files[Id.ToString("N") + ".world"];
            Assert.That(file.AsSpan().IndexOf(without), Is.GreaterThanOrEqualTo(0));
            var back = Character();
            Assert.AreEqual(Entered.AsKept, new Saves(disk).OpenWorld(Id).It.Visits.Enter(back, Guid.NewGuid()));
            Assert.AreEqual((0, 4, 24), (back.Bag.CountOf(kind), back.Bag.CountOf(ItemKind.Felt), (int)back.PaintPots[1]));
        }

        [TestCase(ItemKind.Bun)]
        [TestCase(ItemKind.ColdBun)]
        public void BunFromAnOldVisitCannotComeBackWhenItsBagWins(ItemKind kind)
        {
            var disk = new PretendDisk();
            var world = SmallWorld();
            var visitor = SavedCharacter.Visitor(Character().Pack());
            world.Visits.Enter(visitor, Other);
            visitor.Bag.Put(9, new Stack(ItemKind.Felt, 7));
            visitor.PaintPots[14] = 11;
            byte[] clean = visitor.Pack();
            new Saves(disk).Save(world, Evening);
            // Make an older World which wrote the entire network character into its visit.
            visitor.Bag.Put(6, new Stack(kind, 1));
            string name = Id.ToString("N") + ".world";
            byte[] file = disk.Files[name];
            byte[] part = Part(clean).ToArray();
            int at = file.AsSpan().IndexOf(part);
            Assert.GreaterOrEqual(at, 0);
            disk.Files[name] = Closed(file.Take(at).Concat(Part(visitor.Pack()))
                .Concat(file.Skip(at + part.Length).Take(file.Length - at - part.Length - 4)).ToArray());
            var old = new Saves(disk).OpenWorld(Id).It;
            new Saves(disk).Save(old, Evening.AddMinutes(1));
            Assert.GreaterOrEqual(disk.Files[name].AsSpan().IndexOf(part), 0, "the old visit is clean even if nobody returns");
            var back = Character();
            back.Bag.Put(6, new Stack(ItemKind.Button, 12));
            Assert.AreEqual(Entered.AsKept, old.Visits.Enter(back, Guid.NewGuid()));
            Assert.IsTrue(back.Bag[6].IsNothing);
            Assert.AreEqual((7, 11), (back.Bag.CountOf(ItemKind.Felt), (int)back.PaintPots[14]));
        }

        [Test]
        public void TheWorldKeepsAllTheVisitorsOpenPaintPots()
        {
            var world = SmallWorld();
            SavedCharacter visitor = SavedCharacter.Visitor(Character().Pack());
            world.Visits.Enter(visitor, Other);
            for (int colour = 1; colour <= 27; colour++)
                visitor.PaintPots[colour] = (byte)(30 - colour);
            var disk = new PretendDisk();
            new Saves(disk).Save(world, Evening);
            var back = Character();
            Assert.AreEqual(Entered.AsKept, new Saves(disk).OpenWorld(Id).It.Visits.Enter(back, Guid.NewGuid()));
            for (int colour = 1; colour <= 27; colour++)
                Assert.AreEqual(30 - colour, back.PaintPots[colour]);
        }

        [Test]
        public void AnUntouchedOldWorldRewritesEveryChunkWithPaintRows([Values] bool incremental)
        {
            string name = Id.ToString("N") + ".world";
            var disk = new PretendDisk(new Dictionary<string, byte[]> { [name] = Convert.FromBase64String(FirstWorld) });
            var saves = new Saves(disk);
            SavedWorld world = saves.OpenWorld(Id).It;
            AssertSame(SmallWorld().World, world.World);
            if (incremental)
            {
                SavedCharacter player = Character();
                world.Visits.Enter(player, Other);
                var saver = new Saver(saves, player, world);
                saver.Ask();
                saver.Continue(Evening, 1);
                Assert.AreEqual(3, saver.ChunksLeft);
                saver.Finish(Evening);
            }
            else
                saves.Save(world, Evening);
            byte[] file = disk.Files[name];
            Assert.AreEqual(23, file[5]);
            int offset = NameAt + 1 + "Old Harbour".Length + 8 + 4;
            foreach (Chunk chunk in world.World.Chunks)
            {
                Assert.AreEqual(2, file[offset + 4], chunk.ToString());
                offset += 4 + BitConverter.ToInt32(file, offset);
            }
            AssertSame(SmallWorld().World, new Saves(disk).OpenWorld(Id).It.World);
        }

        [Test]
        public void NobodyPrizeAnOlderCharacterAndWorldCanSaveTheNewItems()
        {
            var disk = new PretendDisk(new Dictionary<string, byte[]>
            {
                [Main] = Convert.FromBase64String(FirstCharacter),
                [Id.ToString("N") + ".world"] = Convert.FromBase64String(FirstWorld)
            });
            var saves = new Saves(disk);
            SavedCharacter character = saves.OpenCharacter(Id).It;
            SavedWorld world = saves.OpenWorld(Id).It;
            character.Bag.Add(new Stack(ItemKind.Latchkey, 1));
            world.Loose.Add(new Stack(ItemKind.HouseNail, 12), new Spot(3, 4));
            saves.Save(character, Evening.AddDays(1));
            saves.Save(world, Evening.AddDays(1));
            var again = new Saves(new PretendDisk(disk.Files));
            Assert.AreEqual(1, again.OpenCharacter(Id).It.Bag.CountOf(ItemKind.Latchkey));
            LooseItems loose = again.OpenWorld(Id).It.Loose;
            Assert.IsTrue(loose.Ids.Any(id => loose[id].Kind == ItemKind.HouseNail && loose[id].Count == 12));
        }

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
            LandFactsTests.AssertIsAllSunkCity(world.It.World);
            Assert.AreEqual(Guid.Empty, character.It.Visit);
            Assert.AreEqual(Entered.AsBrought, world.It.Visits.Enter(character.It, Other), "Nobody visited it.");
            Assert.IsEmpty(world.It.Objects.All);
            Assert.IsNull(world.It.Plan);
        }

        // The same with version 2: Wren is in the World, and Other was their visit.
        private const string SecondCharacter = "TE5UTgICAQBbrY8Py9mfRqFlcIZ3KJUOAQAAAAAAAAAAFKuu/GHfCARXcmVuOwAAAAAAAAARAAAAQgEBAwEMAAEAAQAAAOMeQ3d5Zp58JXTeQJRL4H/B+Qrnt64nLw==";
        private const string SecondWorld = "TE5UTgECAQBbrY8Py9mfRqFlcIZ3KJUOAQAAAAAAAAAAFKuu/GHfCAtPbGQgSGFyYm91ck0OAAAAAAAAKAAjAFAAAAABKAAjAAAAAABiYhgFoyEwGgKjITAaAqMhMBoCIy0EGEeah0f9OxoCoyEwGgKjITAaAqMhMBoCoyEwGgKjITAaAqMhMBoCgI3AEAAAZIlVeWsAAAABKAAjAAEAAABigAAWRhwAIs3AgEOacVQeEgKj4YM9BCChM5p+sIcO46DJP7B4GqVHQ2A0BEZDYDQERkNgNARGQ2A0BEZDYDQEhn0IMA17H456cDQERkNgNARGQ2A0BEZDADB4CAAAhUNX+1MAAAABKAAjAAAAAQBioDFgHAWjITAaAoM2BGic/UeNHw2B0RAYDYHREBgNgdEQGA2B0RAYDYHREBgNgdEQGA2B0RAYDYHREBgNgdEQAGwAQwAAp9e6F2QAAAABKAAjAAEAAQBigAJGHAAqzYBDmhEqz4pLflR8NARGQ2DwhgA0/45SoyEwGgKjITAaAqMhMBoCoyEwGgKjITAaAqMhMBoCoyEwGgKjIUAoBDgIKRiVHw2B0RAAbPCFAACTx5n1AQB5Zp58JXTeQJRL4H/B+QrnAAAAAAAAAAAAAAAAAAAAAF4AAABMTlROAgIBAFutjw/L2Z9GoWVwhncolQ4AAAAAAAAAAAAAAAAAAAAABFdyZW47AAAAAAAAABEAAABCAQEDAQwAAQABAAAA4x5Dd3lmnnwldN5AlEvgf8H5CufnJYJGSnxtqQ==";

        [Test]
        public void FilesOfTheSecondVersionStillOpen()
        {
            var disk = new PretendDisk(new Dictionary<string, byte[]>
            {
                [Main] = Convert.FromBase64String(SecondCharacter),
                [Id.ToString("N") + ".world"] = Convert.FromBase64String(SecondWorld),
            });

            SavedCharacter character = new Saves(disk).OpenCharacter(Id).It;
            SavedWorld world = new Saves(disk).OpenWorld(Id).It;

            Assert.AreEqual(("Wren", 59L, Other), (character.Name, character.SecondsPlayed, character.Visit));
            Assert.AreEqual((new Stack(ItemKind.Stone, 12), true), (character.Bag[3], character.Bag.IsFavourite(3)));
            Assert.AreEqual(("Old Harbour", 3661L), (world.Name, world.SecondsPlayed));
            AssertSame(SmallWorld().World, world.World);
            LandFactsTests.AssertIsAllSunkCity(world.World);
            Assert.IsEmpty(world.Objects.All);
            Assert.IsNull(world.Plan);
            character.Bag.Put(3, default);
            Assert.AreEqual(Entered.AsKept, world.Visits.Enter(character, Guid.NewGuid()));
            Assert.AreEqual(new Stack(ItemKind.Stone, 12), character.Bag[3]);
        }

        // Characters from before there were hammers (decision 45)

        private static readonly ItemKind[] Hammers = { ItemKind.Hammer, ItemKind.SnipperHammer };

        /// <summary>The character as a file of a game that knew so many kinds has them, opened by this one.</summary>
        private static SavedCharacter OpenedFrom(ushort kinds, Bag bag, params Stack[] owed)
        {
            var disk = new PretendDisk();
            var character = new SavedCharacter(Id, "Wren", bag);
            foreach (Stack stack in owed)
                character.Owed.Add(stack);
            new Saves(disk).Save(character, Evening);
            disk.Files[Main] = AsNumber(disk.Files[Main], 1, bytes => BitConverter.GetBytes(kinds).CopyTo(bytes, KnownAt));
            Opened<SavedCharacter> opened = new Saves(disk).OpenCharacter(Id);
            Assert.AreEqual(OpenedAs.Fine, opened.As);
            return opened.It;
        }

        private static Bag FullBag(params ItemKind[] worn)
        {
            var bag = new Bag();
            for (int place = 1; place < Bag.Places; place++)
                bag.Put(place, new Stack(ItemKind.Stone, 999));
            foreach (ItemKind kind in worn)
                Assert.IsTrue(bag.Add(new Stack(kind, 1)).IsNothing, "Nothing is worn yet, so it goes on.");
            return bag;
        }

        private static ItemKind[] HammersOf(SavedCharacter who) => Hammers.Where(kind =>
            who.Bag.CountOf(kind) > 0 || who.Bag.Worn(Tool.Hammer)?.Kind == kind || who.Owed.Things.Any(stack => stack.Kind == kind)).ToArray();

        [Test]
        public void AnOlderCharacterGetsTheHammerAlsoWithAFullBag([Values((ushort)1, (ushort)4)] ushort kinds)
        {
            SavedCharacter who = OpenedFrom(kinds, FullBag(ItemKind.ScrapPick, ItemKind.Axe));

            Assert.AreEqual((Thing)ItemKind.Hammer, who.Bag.Worn(Tool.Hammer));
            CollectionAssert.AreEqual(new[] { ItemKind.Hammer }, HammersOf(who));
            Assert.AreEqual(((Thing)ItemKind.ScrapPick, (Thing)ItemKind.Axe), (who.Bag.Worn(Tool.Pick), who.Bag.Worn(Tool.Axe)));
            for (int place = 1; place < Bag.Places; place++)
                Assert.AreEqual(new Stack(ItemKind.Stone, 999), who.Bag[place], place.ToString());
            Assert.IsTrue(who.Owed.IsNothing);
        }

        [Test]
        public void AnOlderCharacterWithTheSnipperAxeGetsItsHammerWhereverTheAxeIs(
            [Values("worn", "in the bag", "owed")] string where, [Values] bool hasTheFirstHammer)
        {
            Bag bag = FullBag(where == "worn" ? ItemKind.SnipperAxe : ItemKind.Axe);
            if (hasTheFirstHammer)
                bag.Add(new Stack(ItemKind.Hammer, 1));
            var axe = new Stack(ItemKind.SnipperAxe, 1);
            if (where == "in the bag")
                bag.Put(Bag.Places - 1, axe);

            SavedCharacter who = OpenedFrom(4, bag, where == "owed" ? new[] { axe } : new Stack[0]);

            Assert.AreEqual((Thing)ItemKind.SnipperHammer, who.Bag.Worn(Tool.Hammer));
            CollectionAssert.AreEqual(new[] { ItemKind.SnipperHammer }, HammersOf(who), "In place of the first one.");
            for (int place = 1; place < Bag.Places - 1; place++)
                Assert.AreEqual(new Stack(ItemKind.Stone, 999), who.Bag[place], place.ToString());
            Assert.AreEqual(where == "in the bag" ? axe : new Stack(ItemKind.Stone, 999), who.Bag[Bag.Places - 1]);
        }

        [Test]
        public void WhoeverHasAHammerGetsNoSecondOne([Values] bool isSnipper, [Values("worn", "in the bag", "owed")] string where)
        {
            ItemKind has = isSnipper ? ItemKind.SnipperHammer : ItemKind.Hammer;
            Bag bag = FullBag(isSnipper ? ItemKind.SnipperAxe : ItemKind.Axe);
            var hammer = new Stack(has, 1);
            if (where == "worn")
                bag.Add(hammer);
            else if (where == "in the bag")
                bag.Put(20, hammer);

            SavedCharacter who = OpenedFrom(4, bag, where == "owed" ? new[] { hammer } : new Stack[0]);

            CollectionAssert.AreEqual(new[] { has }, HammersOf(who));
            Assert.AreEqual((where == "worn" ? (Thing)has : null, where == "in the bag" ? 1 : 0), (who.Bag.Worn(Tool.Hammer), who.Bag.CountOf(has)));
        }

        [Test]
        public void WhoeverPutsTheirHammerIntoAChestGetsNoSecondOne([Values] bool isSnipper)
        {
            var bag = new Bag();
            bag.Add(new Stack(isSnipper ? ItemKind.SnipperAxe : ItemKind.Axe, 1));
            SavedCharacter who = OpenedFrom(4, bag);
            Thing hammer = who.Bag.Worn(Tool.Hammer);
            Assert.AreEqual(isSnipper ? ItemKind.SnipperHammer : ItemKind.Hammer, hammer.Kind);

            var chest = new Chest();
            Assert.IsTrue(who.Bag.TakeOff(WearPlace.Of(Tool.Hammer), hammer));
            Assert.AreEqual(1, chest.PutAllIn(who.Bag));
            SavedCharacter again = OpenedFrom(Saves.KnownKinds, who.Bag);

            Assert.AreEqual(1, Enumerable.Range(0, Chest.Places).Count(place => chest[place].Kind == hammer.Kind));
            Assert.IsNull(again.Bag.Worn(Tool.Hammer));
            CollectionAssert.IsEmpty(HammersOf(again));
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

        [Test]
        public void AccessoryPlacesOpenACharacterFromVersion17AndMigrateOnlyOnce()
        {
            // Version 17 fixture with a v3 bag. Soles, Soft Landing, Parasol Hat and Second Knot.
            const string old = "TE5UTgIRBQBbrY8Py9mfRqFlcIZ3KJUOAQAAAAAAAAAAFKuu/GHfCARXcmVuOwAAAAAAAAAwAAAAQgMECgABADcAAQAAABQAAQBNAAIAAAAZAAEAgwACAAAAHgABADgAAgAAAAB7ZcyTAAAAAAAAAAAAAAAAAAAAABMAAABIAQgAAABNAQAAU6HxbwBACHMWCAAAAEcBAADtJuiODgAAAFMBAAAAAAAAAAA5aqggOQAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAABIAAABLAQQAAAA3ADgATQCDAFxZbfwzYFU4";
            var disk = new PretendDisk(new Dictionary<string, byte[]> { [Main] = Convert.FromBase64String(old) });
            var saves = new Saves(disk);
            var who = saves.OpenCharacter(Id).It;
            var bag = who.Bag;
            CollectionAssert.AreEqual(new[] { ItemKind.SoftLanding, ItemKind.ParasolHat, ItemKind.FeltSoles },
                bag.Gear.Select(p => p.Value.Kind));
            Assert.AreEqual(ItemKind.SecondKnot, bag[30].Kind);
            Assert.IsTrue(bag.IsWearing(ItemKind.SoftLanding));
            Assert.AreEqual(10, ParasolHat.FallLimit(bag, 20, true, false, false));
            var first = new WearPlace(WearKind.Accessory);
            Assert.IsTrue(bag.TakeOff(first, ItemKind.SoftLanding));
            bag.SetHidden(first, true);
            saves.Save(who, Evening);
            Bag again = new Saves(disk).OpenCharacter(Id).It.Bag;
            Assert.IsNull(again.Worn(first));
            Assert.IsTrue(again.IsHidden(first));
            Assert.AreEqual(1, again.CountOf(ItemKind.SoftLanding));
        }
    }
}
