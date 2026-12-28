using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>Which lamps a character remembers, and that the World's file holds them (#47).</summary>
    public sealed class LastLampsTests
    {
        private static readonly DateTime Evening = new DateTime(2026, 12, 24, 20, 30, 0, DateTimeKind.Utc);
        private static readonly Guid Wren = new Guid("0f8fad5b-d9cb-469f-a165-70867728950e"), Reed = new Guid("7c9e6679-7425-40de-944b-e07fc1f90ae7"),
            Harbour = new Guid("11111111-1111-1111-1111-111111111111");
        private static readonly string Name = Harbour.ToString("N") + ".world";

        // Written by version 5, by a GitHub run. Never make it again: it stands for what players already have.
        private const string FifthWorld = "TE5UTgEFAgARERERERERERERERERERERAQAAAAAAAAAAFKuu/GHfCAtPbGQgSGFyYm91cgAAAAAAAAAAKAAjAE0AAAABKAAjAAAAAABiGAWjITAaAqMhMBoCoyEwGgKjITAaAqMhMBoCoyEwGgKjITAaAqMhMBoCoyEwGgKjITAaAqMhMBoCgA27EAAAaM6sYmUAAAABKAAjAAEAAABigAJGHAAqzYBDmnFUHhICo+GDPQQgocMwmn6wB8+gyT+weBqlR0NgNARGQ2A0BEZDYDQERkNgNARGQ2A0BEZDYDQERkNgNARGQ2A0BEZDYDQEABs+IQAAdFYR0lMAAAABKAAjAAAAAQBioDFgHAWjITAaAoM2BGic/UeNHw2B0RAYDYHREBgNgdEQGA2B0RAYDYHREBgNgdEQGA2B0RAYDYHREBgNgdEQAGwAQwAAp9e6F14AAAABKAAjAAEAAQBigAJGHAAqzYBDmpGQPC59o+KjITAaAgMfArD8O0qPhsBoCIyGwGgIjIbAaAiMhsBoCIyGwGgIjIbAaAiMhsBoCIyGwGgIjIbAaAgANvxCAAAQ6CrRAAAAAAAAAAAADgAAAEYBAAAAAAAAAAAoxANMCgAAAEwBAAAAAH4hqhRMAAAAVwECAAAAW62PD8vZn0ahZXCGdyiVDgMnAAAAIgAAAAUAAAAiAAAAAwAAACIAAAB5Zp58JXTeQJRL4H/B+QrnAQAAAAAAAAAAOB188HyyqU8=";

        private static WorldObject Lamp(int x, int y = 1) => new WorldObject(ObjectKind.Lamp, new Spot(x, y));

        private static SavedWorld World() => new SavedWorld(Harbour, "Old Harbour", new World(40, 35));

        private static byte[] FileOf(SavedWorld world)
        {
            var disk = new PretendDisk();
            new Saves(disk).Save(world, Evening);
            return disk.Files[Name];
        }

        private static SavedWorld Open(byte[] file) =>
            new Saves(new PretendDisk(new Dictionary<string, byte[]> { [Name] = file })).OpenWorld(Harbour).It;

        private static byte[] Closed(IEnumerable<byte> bytes)
        {
            uint number = 2166136261;
            foreach (byte one in bytes)
                number = unchecked((number ^ one) * 16777619);
            return bytes.Concat(BitConverter.GetBytes(number)).ToArray();
        }

        private static byte[] Record(char mark, int count, params byte[][] parts) =>
            Closed(new[] { (byte)mark, (byte)1 }.Concat(BitConverter.GetBytes(count)).Concat(parts.SelectMany(part => part)).ToArray());

        private static byte[] Of(Guid character, params Spot[] spots) => character.ToByteArray().Append((byte)spots.Length)
            .Concat(spots.SelectMany(spot => BitConverter.GetBytes(spot.X).Concat(BitConverter.GetBytes(spot.Y)))).ToArray();

        [Test]
        public void TheOneTouchedLastIsFirstAndEachIsThereOnce()
        {
            World world = Drawing.Hall();
            var lamps = new LastLamps();
            foreach (int x in new[] { 3, 5, 7, 5, 5 })
                Assert.IsTrue(lamps.Touch(Wren, world, Lamp(x)));

            Assert.AreEqual(new[] { new Spot(5, 1), new Spot(7, 1), new Spot(3, 1) }, lamps.Of(Wren));
            Assert.IsEmpty(lamps.Of(Reed), "Everybody has their own.");
        }

        [Test]
        public void SixteenAreRememberedAndTheOldestIsForgotten()
        {
            World world = Drawing.Hall();
            var lamps = new LastLamps();
            for (int x = 1; x <= 16; x++)
                lamps.Touch(Wren, world, Lamp(x));
            lamps.Touch(Wren, world, Lamp(1));
            Assert.AreEqual(new Spot(2, 1), lamps.Of(Wren)[15], "Touching one again forgets none.");

            lamps.Touch(Wren, world, Lamp(17));

            Assert.AreEqual(new[] { 17, 1 }.Concat(Enumerable.Range(3, 14).Reverse()), lamps.Of(Wren).Select(spot => spot.X));
        }

        [Test]
        public void OnlyWhatIsALitLampOrABedCounts()
        {
            World world = Drawing.Hall();
            ObjectKind[] count = Enum.GetValues(typeof(ObjectKind)).Cast<ObjectKind>().Skip(1)
                .Where(kind => new LastLamps().Touch(Wren, world, new WorldObject(kind, new Spot(5, 1)))).ToArray();

            Assert.AreEqual(new[] { ObjectKind.StreetLamp, ObjectKind.Lamp, ObjectKind.Bed, ObjectKind.LampPost, ObjectKind.PaperLantern, ObjectKind.PearlLamp, ObjectKind.TurnipLamp, ObjectKind.ConeLamp, ObjectKind.ShadeLamp }, count);
        }

        [Test]
        public void AStreetLampCountsOnceItIsDugOut()
        {
            World world = Drawing.Hall();
            var lamps = new LastLamps();
            var lamp = new WorldObject(ObjectKind.StreetLamp, new Spot(5, 1));
            world[lamp.Spot] = new Block(BlockKind.Silt);
            Assert.IsFalse(lamps.Touch(Wren, world, lamp));
            Assert.IsEmpty(lamps.Of(Wren));

            world[lamp.Spot] = default;
            Assert.IsTrue(lamps.Touch(Wren, world, lamp));
        }

        // In the World's file

        private static SavedWorld Fifth()
        {
            SavedWorld world = World();
            foreach (int x in new[] { 3, 5, 39 })
                world.Lamps.Touch(Wren, world.World, Lamp(x, 34));
            world.Lamps.Touch(Reed, world.World, Lamp(0, 0));
            return world;
        }

        [Test]
        public void TheyAreThereTheNextEvening()
        {
            LastLamps opened = Open(FileOf(Fifth())).Lamps;

            Assert.AreEqual(new[] { new Spot(39, 34), new Spot(5, 34), new Spot(3, 34) }, opened.Of(Wren));
            Assert.AreEqual(new[] { new Spot(0, 0) }, opened.Of(Reed));
        }

        [Test]
        public void AFileOfTheFifthVersionStillOpens()
        {
            SavedWorld opened = Open(Convert.FromBase64String(FifthWorld));
            Assert.AreEqual(Fifth().Lamps.Pack(), opened.Lamps.Pack());
            LandFactsTests.AssertIsAllSunkCity(opened.World);
        }

        [Test]
        public void AnOlderWorldOpensAndNobodyTouchedALamp()
        {
            SavedWorld world = Fifth();
            byte[] file = FileOf(world), fourth = file.Take(file.Length - 4 - SavedBossesTests.NoneYet.Length - 3 - 4 - world.Lamps.Pack().Length).ToArray();
            fourth[5] = 4;

            Assert.IsEmpty(Open(Closed(fourth)).Lamps.Of(Wren));
        }

        [TestCase(-1, 1)]
        [TestCase(40, 1)]
        [TestCase(1, -1)]
        [TestCase(1, 35)]
        public void NobodyTouchedALampOutsideTheWorld(int x, int y)
        {
            SavedWorld world = Fifth();
            byte[] good = Of(Reed, new Spot(1, 1)), bad = Of(Wren, new Spot(1, 1), new Spot(x, y));
            world.Lamps.Unpack(Record('W', 2, Wren.CompareTo(Reed) < 0 ? new[] { bad, good } : new[] { good, bad }));
            byte[] file = FileOf(world);

            Assert.AreEqual(SaveRefusal.Damaged, Assert.Throws<SaveRefusedException>(() => Open(file)).Why);
        }

        [Test]
        public void WhatPackDoesNotWriteIsRefusedAndChangesNothing()
        {
            Spot one = new Spot(1, 2), two = new Spot(3, 4);
            LastLamps lamps = Fifth().Lamps;
            byte[] before = lamps.Pack();
            Assert.AreEqual(before, Record('W', 2, new[] { (Wren, Of(Wren, new Spot(39, 34), new Spot(5, 34), new Spot(3, 34))), (Reed, Of(Reed, new Spot(0, 0))) }
                .OrderBy(it => it.Item1).Select(it => it.Item2).ToArray()), "This is how it is written.");
            (Guid first, Guid second) = Wren.CompareTo(Reed) < 0 ? (Wren, Reed) : (Reed, Wren);

            void Refused(byte[] bytes, string what)
            {
                Assert.Throws<InvalidDataException>(() => lamps.Unpack(bytes), what);
                Assert.AreEqual(before, lamps.Pack(), what);
            }
            Refused(new byte[0], "nothing at all");
            Refused(Record('L', 1, Of(Wren, one)), "another record");
            Refused(Record('W', -1), "fewer than none");
            Refused(Record('W', 2, Of(first, one)), "one too few");
            Refused(Record('W', 0, Of(first, one)), "one too many");
            Refused(Record('W', 1, Of(first)), "somebody without a lamp");
            Refused(Record('W', 1, Of(first, Enumerable.Range(0, 17).Select(x => new Spot(x, 0)).ToArray())), "seventeen");
            Refused(Record('W', 1, Of(first, one, two, one)), "the same lamp twice");
            Refused(Record('W', 2, Of(first, one), Of(first, two)), "somebody twice");
            Refused(Record('W', 2, Of(second, one), Of(first, two)), "not in order");

            lamps.Unpack(Record('W', 2, Of(first, Enumerable.Range(0, 16).Select(x => new Spot(x, 0)).ToArray()), Of(second, one)));
            Assert.AreEqual((16, 1), (lamps.Of(first).Count, lamps.Of(second).Count));
        }
    }
}
