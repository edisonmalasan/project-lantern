using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>
    /// Slice 2 of docs/sandbox/ticket-ask-crumb.md (#100): Met, WorldBeen, SaveFile version 18, older characters
    /// and damaged records.
    /// </summary>
    public sealed class MetTests
    {
        private static readonly DateTime Evening = new DateTime(2026, 12, 28, 20, 30, 0, DateTimeKind.Utc);
        private static readonly Guid HarbourId = new Guid("0f8fad5b-d9cb-469f-a165-70867728950e");
        private static readonly Guid OtherWorldId = new Guid("7c9e6679-7425-40de-944b-e07fc1f90ae7");
        private static readonly Guid CharacterId = new Guid("6ba7b810-9dad-11d1-80b4-00c04fd430c8");
        private static readonly string WorldName = HarbourId.ToString("N") + ".world";
        private static readonly string CharacterName = CharacterId.ToString("N") + ".character";

        // Real version 11 files written by a GitHub run before Shop, Traps and Ask Crumb. Never make them again.
        // The character has SoftLanding in Gifts.Given.
        private const string RealBeforeAskWorld = "TE5UTgELBQBODw4rXJ0+TZpXbx9qDCoRAQAAAAAAAAAAIHnER2PfCAtPbGQgSGFyYm91cgAAAAAAAAAADAAQAF8AAAABDAAQAAAAAABiQAKMWACSNAMWacZReUQIDMXwwebmUbGREwKI1DvKGg2B0RAYDYHREBgNgdEQGA2B0RAYDYHREBgNgdEQGA2B0RAYDYHREBgNgdEQAGy4hQAAs5oIVQAAAAAAAAAAAA4AAABGAQAAAAAAAAAAKMQDTAoAAABMAQAAAAB+IaoUCgAAAFcBAAAAAMVo/oAAAAAAAAAAAAAAAAgAAABWAQAAePAKZAAAAAAHAAAAUgEA1EU61wEAAAAAkArODg==";
        private const string RealBeforeAskCharacter = "TE5UTgILBQAdO4pcQnoLT48OPSybfkoiAQAAAAAAAAAAIHnER2PfCARXcmVuAAAAAAAAAAA+AAAAQgMDAQABAAcAAQAAAAIAAgAGAAEAAAAKAAMAFQABAAAAAwQAMgABAAAABQAzAAEAAAAGAFkAAQAAAOJt2s4AAAAAAAAAAAAAAAAAAAAAEwAAAEgBCAAAAE0BAABTofFvAEAIcxYKAAAARwEBTQAAKyPc/RYAAABTAQAAAAABAAAAAgAPAAEAAAB8DxZTKQAAAAAAAAHR+NE=";

        private static SavedWorld SmallWorld(Guid? id = null)
        {
            var world = new World(40, 35);
            for (int x = 0; x < 40; x++)
                for (int y = 0; y < 5; y++)
                    world[new Spot(x, y)] = new Block(BlockKind.Stone, wall: WallKind.Stone);
            return new SavedWorld(id ?? HarbourId, "Old Harbour", world);
        }

        private static SavedCharacter NewCharacter(Guid? id = null) =>
            new SavedCharacter(id ?? CharacterId, "Wren", Bag.ToStartWith());

        private static byte[] Closed(IEnumerable<byte> bytes)
        {
            byte[] data = bytes.ToArray();
            uint number = 2166136261;
            foreach (byte one in data)
                number = unchecked((number ^ one) * 16777619);
            return data.Concat(BitConverter.GetBytes(number)).ToArray();
        }

        private static byte[] Record(char mark, Action<BinaryWriter> write, byte version = 1)
        {
            using var bytes = new MemoryStream();
            using var writer = new BinaryWriter(bytes);
            writer.Write((byte)mark);
            writer.Write(version);
            write(writer);
            return Closed(bytes.ToArray());
        }

        private static byte[] MetRecord(byte[] mobs, ushort[] bosses) => Record('E', writer =>
        {
            writer.Write(mobs.Length);
            foreach (byte mob in mobs)
                writer.Write(mob);
            writer.Write(bosses.Length);
            foreach (ushort boss in bosses)
                writer.Write(boss);
        });

        private static byte[] BeenRecord(params byte[] places) => Record('P', writer =>
        {
            writer.Write(places.Length);
            foreach (byte place in places)
                writer.Write(place);
        });

        private static SavedCharacter OpenOlderCharacter(SavedCharacter before, byte oldVersion = 15)
        {
            var disk = new PretendDisk();
            new Saves(disk).Save(before, Evening);
            byte[] met = before.Met.Pack();
            byte[] file = disk.Files[CharacterName].SkipLast(4 + 4 + met.Length).ToArray();
            file[5] = oldVersion;
            disk.Files[CharacterName] = Closed(file);
            return new Saves(disk).OpenCharacter(before.Id).It;
        }

        private static SavedWorld OpenOlderWorld(SavedWorld before, byte oldVersion = 15)
        {
            var disk = new PretendDisk();
            new Saves(disk).Save(before, Evening);
            byte[] been = before.Been.Pack();
            byte[] file = disk.Files[WorldName].SkipLast(4 + 4 + before.Named.Pack().Length + 4 + before.Beds.Pack().Length + 4 + before.Night.Pack().Length + 4 + been.Length + (oldVersion < 17 ? 4 + before.Quests.Pack().Length : 0)).ToArray();
            file[5] = oldVersion;
            disk.Files[WorldName] = Closed(file);
            return new Saves(disk).OpenWorld(before.Id).It;
        }

        // ---- Met and WorldBeen records

        [Test]
        public void MetRoundTripsThroughPackAndRejectsUnsorted()
        {
            var before = new Met();
            before.Unpack(MetRecord(new[] { (byte)MobKind.Trundler, (byte)MobKind.LostPostman, (byte)MobKind.Gulp },
                new[] { (ushort)Hush.Number, (ushort)Uncle.Number }));
            var after = new Met();
            after.Unpack(before.Pack());
            CollectionAssert.AreEqual(new[] { MobKind.Trundler, MobKind.LostPostman, MobKind.Gulp }, after.Mobs);
            CollectionAssert.AreEqual(new[] { Hush.Number, Uncle.Number }, after.Bosses);
            Assert.Throws<InvalidDataException>(() =>
                before.Unpack(MetRecord(new[] { (byte)MobKind.Gulp, (byte)MobKind.Trundler }, Array.Empty<ushort>())));
        }

        [Test]
        public void MetAndBeenSurviveReloadAndAnotherWorld()
        {
            SavedCharacter before = NewCharacter();
            before.Met.Unpack(MetRecord(new[] { (byte)MobKind.Trundler, (byte)MobKind.Gulp }, new[] { (ushort)Hush.Number }));
            SavedWorld world = SmallWorld();
            Assert.IsTrue(world.Been.Visit(AdviceLine.RingingWood));
            Assert.IsFalse(world.Been.Visit(AdviceLine.RingingWood));
            Assert.IsTrue(world.Been.Visit(AdviceLine.Sandglass));

            var disk = new PretendDisk();
            var saves = new Saves(disk);
            saves.Save(before, Evening);
            saves.Save(world, Evening);

            Assert.AreEqual(25, disk.Files[CharacterName][5]);
            Assert.AreEqual(25, disk.Files[WorldName][5]);

            SavedCharacter reopened = new Saves(disk).OpenCharacter(CharacterId).It;
            CollectionAssert.AreEqual(new[] { MobKind.Trundler, MobKind.Gulp }, reopened.Met.Mobs);
            CollectionAssert.AreEqual(new[] { Hush.Number }, reopened.Met.Bosses);
            Assert.IsTrue(reopened.Met.Has(MobKind.Gulp));
            Assert.IsFalse(reopened.Met.Has(MobKind.HillRam));
            Assert.IsTrue(reopened.Met.HasBoss(Hush.Number));
            Assert.IsFalse(reopened.Met.HasBoss(Uncle.Number));

            SavedWorld reopenedWorld = new Saves(disk).OpenWorld(HarbourId).It;
            CollectionAssert.AreEqual(new[] { AdviceLine.RingingWood, AdviceLine.Sandglass }, reopenedWorld.Been.Places);
            Assert.IsTrue(reopenedWorld.Been.Has(AdviceLine.RingingWood));
            Assert.IsTrue(reopenedWorld.Been.Has(AdviceLine.Sandglass));

            // Taking the character into another World keeps what they have met.
            SavedWorld elsewhere = SmallWorld(OtherWorldId);
            Assert.AreEqual(Entered.AsBrought, elsewhere.Visits.Enter(reopened, Guid.NewGuid()));
            CollectionAssert.AreEqual(new[] { MobKind.Trundler, MobKind.Gulp }, reopened.Met.Mobs);
            CollectionAssert.AreEqual(new[] { Hush.Number }, reopened.Met.Bosses);
            Assert.IsEmpty(elsewhere.Been.Places);
        }

        [Test]
        public void TwoCopiesMeetingKeepWhatEitherHasMet()
        {
            SavedWorld world = SmallWorld();
            SavedCharacter first = NewCharacter();
            first.Met.Unpack(MetRecord(new[] { (byte)MobKind.Gulp }, new[] { (ushort)Hush.Number }));
            Guid visit = Guid.NewGuid();
            Assert.AreEqual(Entered.AsBrought, world.Visits.Enter(first, visit));
            world.Visits.Leave(first.Id);

            // Another copy of the same character met the Hill Ram and Great-Uncle Gulp elsewhere.
            SavedCharacter second = NewCharacter();
            second.Met.Unpack(MetRecord(new[] { (byte)MobKind.HillRam }, new[] { (ushort)Uncle.Number }));
            Assert.AreEqual(Entered.AsKept, world.Visits.Enter(second, Guid.NewGuid()));

            CollectionAssert.AreEqual(new[] { MobKind.Gulp, MobKind.HillRam }, second.Met.Mobs);
            CollectionAssert.AreEqual(new[] { Hush.Number, Uncle.Number }, second.Met.Bosses);
        }

        [Test]
        public void FollowLearnsNewMetAndNeverDropsWhatWasAlreadyKnown()
        {
            SavedCharacter own = NewCharacter();
            own.Met.Unpack(MetRecord(new[] { (byte)MobKind.Gulp }, Array.Empty<ushort>()));

            SavedCharacter hostCopy = NewCharacter();
            hostCopy.Met.Unpack(MetRecord(new[] { (byte)MobKind.HillRam }, new[] { (ushort)Uncle.Number }));

            own.Follow(hostCopy.Pack());

            CollectionAssert.AreEqual(new[] { MobKind.Gulp, MobKind.HillRam }, own.Met.Mobs);
            CollectionAssert.AreEqual(new[] { Uncle.Number }, own.Met.Bosses);
        }

        // ---- Older files (before version 18)

        [Test]
        public void RealFilesFromBeforeAskCrumbStillOpenWithExpectedMetAndEmptyBeen()
        {
            var worldId = new Guid("2b0e0f4e-9d5c-4d3e-9a57-6f1f6a0c2a11");
            var whoId = new Guid("5c8a3b1d-7a42-4f0b-8f0e-3d2c9b7e4a22");
            byte[] worldBytes = Convert.FromBase64String(RealBeforeAskWorld);
            byte[] charBytes = Convert.FromBase64String(RealBeforeAskCharacter);
            Assert.AreEqual((11, 11), (worldBytes[5], charBytes[5]));

            var saves = new Saves(new PretendDisk(new Dictionary<string, byte[]>
            {
                [worldId.ToString("N") + ".world"] = worldBytes,
                [whoId.ToString("N") + ".character"] = charBytes
            }));

            SavedWorld world = saves.OpenWorld(worldId).It;
            Assert.IsEmpty(world.Been.Places);

            SavedCharacter who = saves.OpenCharacter(whoId).It;
            Assert.IsEmpty(who.Met.Mobs);
            // This real version 11 character has SoftLanding in Gifts.Given: Great-Uncle Gulp's first-win gift.
            CollectionAssert.AreEqual(new[] { Uncle.Number }, who.Met.Bosses);
        }

        [TestCase((byte)15)]
        [TestCase((byte)16)]
        [TestCase((byte)17)]
        public void OlderCharacterWithDoorknockerGivenHasMetOldHushAndNoMob(byte oldVersion)
        {
            SavedCharacter before = NewCharacter();
            before.Gifts.Unpack(new BossGifts(new[] { ItemKind.Doorknocker }, Array.Empty<ItemKind>()).Pack());

            SavedCharacter opened = OpenOlderCharacter(before, oldVersion);

            Assert.IsEmpty(opened.Met.Mobs);
            CollectionAssert.AreEqual(new[] { Hush.Number }, opened.Met.Bosses);
        }

        [Test]
        public void OlderCharacterWithReelAndOpenCardsHasMetOldHush()
        {
            SavedCharacter before = NewCharacter();
            before.Gifts.Unpack(new BossGifts(new[] { ItemKind.Reel }, new[] { ItemKind.Doorknocker, ItemKind.SleepyBells }).Pack());

            SavedCharacter opened = OpenOlderCharacter(before);

            Assert.IsEmpty(opened.Met.Mobs);
            CollectionAssert.AreEqual(new[] { Hush.Number }, opened.Met.Bosses);
        }

        [Test]
        public void OlderCharacterWithOnlyTheReelHasMetNobody()
        {
            SavedCharacter before = NewCharacter();
            before.Gifts.Unpack(new BossGifts(new[] { ItemKind.Reel }, Array.Empty<ItemKind>()).Pack());

            SavedCharacter opened = OpenOlderCharacter(before);

            Assert.IsEmpty(opened.Met.Mobs);
            Assert.IsEmpty(opened.Met.Bosses);
        }

        [Test]
        public void OlderCharacterWithDoorknockerOnlyInBagHasMetNobody()
        {
            SavedCharacter before = NewCharacter();
            before.Bag.Put(10, new Stack(ItemKind.Doorknocker, 1));

            SavedCharacter opened = OpenOlderCharacter(before);

            Assert.IsEmpty(opened.Met.Mobs);
            Assert.IsEmpty(opened.Met.Bosses);
        }

        [TestCase((byte)15)]
        [TestCase((byte)16)]
        [TestCase((byte)17)]
        public void OlderWorldHasBeenNowhereAndSavesAtTheNewestVersion(byte oldVersion)
        {
            SavedWorld before = SmallWorld();
            SavedWorld opened = OpenOlderWorld(before, oldVersion);
            Assert.IsEmpty(opened.Been.Places);

            var disk = new PretendDisk();
            new Saves(disk).Save(opened, Evening);
            Assert.AreEqual(25, disk.Files[WorldName][5]);
        }

        [TestCase(22)]
        [TestCase(23)]
        [TestCase(24)]
        public void TheCaveFollowsBedsAndLeavesTheTwoInterveningFormatsAlone(int version)
        {
            SavedWorld world = SmallWorld();
            var disk = new PretendDisk();
            world.Been.Visit(AdviceLine.RingingWood);
            world.Been.Visit(AdviceLine.Sandglass);
            new Saves(disk).Save(world, Evening);
            byte[] file = disk.Files[WorldName];
            file[5] = (byte)version;
            disk.Files[WorldName] = Closed(file.SkipLast(4));
            var saves = new Saves(disk);
            if (version != 22)
            {
                Assert.AreEqual(SaveRefusal.NewerGame, Assert.Throws<SaveRefusedException>(() => saves.OpenWorld(HarbourId)).Why);
                return;
            }
            saves.Save(saves.OpenWorld(HarbourId).It, Evening);
            Assert.AreEqual(25, disk.Files[WorldName][5]);
            CollectionAssert.AreEqual(world.Been.Places, new Saves(disk).OpenWorld(HarbourId).It.Been.Places);
        }

        [Test]
        public void ACharacterFromBeforeTheCaveIsReadAsBefore()
        {
            SavedCharacter before = NewCharacter();
            before.Met.Unpack(MetRecord(new[] { (byte)MobKind.Trundler }, new[] { (ushort)Hush.Number }));
            var disk = new PretendDisk();
            var saves = new Saves(disk);
            saves.Save(before, Evening);
            byte[] file = disk.Files[CharacterName];
            file[5] = 22;
            disk.Files[CharacterName] = Closed(file.SkipLast(4));
            SavedCharacter after = new Saves(disk).OpenCharacter(CharacterId).It;
            CollectionAssert.AreEqual(before.Pack().Skip(40).SkipLast(4), after.Pack().Skip(40).SkipLast(4));
        }

        [TestCase(AdviceLine.CaveUnderSnow)]
        [TestCase(AdviceLine.CaveUnderSand)]
        public void AFileFromBeforeTheCaveCannotNameIt(AdviceLine line)
        {
            SavedWorld world = SmallWorld();
            world.Been.Visit(line);
            var disk = new PretendDisk();
            new Saves(disk).Save(world, Evening);
            byte[] file = disk.Files[WorldName];
            file[5] = 22;
            disk.Files[WorldName] = Closed(file.SkipLast(4));
            Assert.AreEqual(SaveRefusal.Damaged,
                Assert.Throws<SaveRefusedException>(() => new Saves(disk).OpenWorld(HarbourId)).Why);
        }

        // ---- Numbers of a later game

        [Test]
        public void NumbersThisGameDoesNotKnowAreKeptAndPassedOver()
        {
            // 8 is no Mob's either.
            byte[] later = MetRecord(new byte[] { (byte)MobKind.Trundler, 8, 200 }, new ushort[] { (ushort)Hush.Number, 60_000 });
            SavedCharacter before = NewCharacter();
            var disk = new PretendDisk();
            new Saves(disk).Save(before, Evening);
            byte[] stripped = disk.Files[CharacterName].SkipLast(4 + 4 + before.Met.Pack().Length).ToArray();
            disk.Files[CharacterName] = Closed(stripped.Concat(BitConverter.GetBytes(later.Length)).Concat(later));

            var saves = new Saves(disk);
            SavedCharacter opened = saves.OpenCharacter(CharacterId).It;
            CollectionAssert.AreEqual(new[] { MobKind.Trundler }, opened.Met.Mobs);
            CollectionAssert.AreEqual(new[] { Hush.Number }, opened.Met.Bosses);
            Assert.IsFalse(opened.Met.HasBoss(60_000));
            Assert.IsFalse(opened.Met.Has((MobKind)200));
            saves.Save(opened, Evening);
            saves.Close(opened);

            Assert.AreEqual(later, new Saves(disk).OpenCharacter(CharacterId).It.Met.Pack(), "still in it");

            // And they go along when two copies meet.
            SavedCharacter other = NewCharacter();
            other.Follow(opened.Pack());
            Assert.AreEqual(later, other.Met.Pack());
        }

        // ---- Damaged records are refused

        [Test]
        public void DamagedMetIsRefusedWithoutChangingIt()
        {
            var met = new Met();
            met.Unpack(MetRecord(new[] { (byte)MobKind.Trundler }, new[] { (ushort)Hush.Number }));

            byte[][] bad =
            {
                MetRecord(new byte[] { 0 }, Array.Empty<ushort>()), // MobKind.None
                MetRecord(new[] { (byte)MobKind.Trundler, (byte)MobKind.Trundler }, Array.Empty<ushort>()), // duplicate Mob
                MetRecord(new[] { (byte)MobKind.Gulp, (byte)MobKind.Trundler }, Array.Empty<ushort>()), // Mob out of order
                MetRecord(Array.Empty<byte>(), new ushort[] { 0 }), // boss 0
                MetRecord(Array.Empty<byte>(), new[] { (ushort)Hush.Number, (ushort)Hush.Number }), // duplicate boss
                MetRecord(Array.Empty<byte>(), new[] { (ushort)Uncle.Number, (ushort)Hush.Number }), // boss out of order
                Record('X', writer => { writer.Write(0); writer.Write(0); }), // wrong mark
                Record('E', writer => { writer.Write(0); writer.Write(0); }, version: 2), // wrong version
                Record('E', writer => { writer.Write(-1); writer.Write(0); }), // negative count
                Record('E', writer => { writer.Write(0); writer.Write(-1); }), // negative boss count
                Record('E', writer => { writer.Write(0); writer.Write(0); writer.Write((byte)1); }) // trailing byte
            };

            foreach (byte[] bytes in bad)
                Assert.Throws<InvalidDataException>(() => met.Unpack(bytes));

            // A bad record leaves what was there untouched.
            CollectionAssert.AreEqual(new[] { MobKind.Trundler }, met.Mobs);
            CollectionAssert.AreEqual(new[] { Hush.Number }, met.Bosses);

            // In a character file, that is SaveRefusal.Damaged.
            SavedCharacter saved = NewCharacter();
            var disk = new PretendDisk();
            new Saves(disk).Save(saved, Evening);
            byte[] badMet = MetRecord(new byte[] { 0 }, Array.Empty<ushort>());
            byte[] stripped = disk.Files[CharacterName].SkipLast(4 + 4 + saved.Met.Pack().Length).ToArray();
            disk.Files[CharacterName] = Closed(stripped.Concat(BitConverter.GetBytes(badMet.Length)).Concat(badMet));
            Assert.AreEqual(SaveRefusal.Damaged,
                Assert.Throws<SaveRefusedException>(() => new Saves(disk).OpenCharacter(CharacterId)).Why);
        }

        [Test]
        public void DamagedBeenAndNonPlaceAdviceLinesAreRefused()
        {
            var been = new WorldBeen();
            Assert.Throws<ArgumentOutOfRangeException>(() => been.Visit(AdviceLine.Room));
            Assert.Throws<ArgumentOutOfRangeException>(() => been.Visit(AdviceLine.OldHush));
            Assert.Throws<ArgumentOutOfRangeException>(() => been.Visit((AdviceLine)99));

            been.Visit(AdviceLine.RingingWood);

            byte[][] bad =
            {
                BeenRecord(0),
                BeenRecord((byte)AdviceLine.Room),
                BeenRecord((byte)AdviceLine.Forge),
                BeenRecord((byte)AdviceLine.OldHush),
                BeenRecord((byte)AdviceLine.AllTold),
                BeenRecord(99),
                BeenRecord((byte)AdviceLine.RingingWood, (byte)AdviceLine.RingingWood),
                BeenRecord((byte)AdviceLine.Sandglass, (byte)AdviceLine.RingingWood),
                Record('X', writer => writer.Write(0)),
                Record('P', writer => writer.Write(-1)),
                Record('P', writer => { writer.Write(0); writer.Write((byte)1); })
            };

            foreach (byte[] bytes in bad)
                Assert.Throws<InvalidDataException>(() => been.Unpack(bytes));

            CollectionAssert.AreEqual(new[] { AdviceLine.RingingWood }, been.Places);

            // In a World file, a damaged Been record is SaveRefusal.Damaged.
            SavedWorld world = SmallWorld();
            var disk = new PretendDisk();
            new Saves(disk).Save(world, Evening);
            byte[] badBeen = BeenRecord(9);
            byte[] stripped = disk.Files[WorldName].SkipLast(4 + 4 + world.Been.Pack().Length + 4 + world.Night.Pack().Length + 4 + world.Named.Pack().Length + 4 + world.Beds.Pack().Length).ToArray();
            disk.Files[WorldName] = Closed(stripped.Concat(BitConverter.GetBytes(badBeen.Length)).Concat(badBeen)
                .Concat(BitConverter.GetBytes(world.Night.Pack().Length)).Concat(world.Night.Pack())
                .Concat(BitConverter.GetBytes(world.Named.Pack().Length)).Concat(world.Named.Pack())
                .Concat(BitConverter.GetBytes(world.Beds.Pack().Length)).Concat(world.Beds.Pack()));
            Assert.AreEqual(SaveRefusal.Damaged,
                Assert.Throws<SaveRefusedException>(() => new Saves(disk).OpenWorld(HarbourId)).Why);
        }
    }
}
