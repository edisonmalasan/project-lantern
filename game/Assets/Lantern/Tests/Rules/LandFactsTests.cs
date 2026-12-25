using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>What a World knows of its lands, in its file and on its way to a Guest (#66).</summary>
    public sealed class LandFactsTests
    {
        private static readonly DateTime Evening = new DateTime(2026, 12, 24, 20, 30, 0, DateTimeKind.Utc);
        private static readonly Guid Harbour = new Guid("0f8fad5b-d9cb-469f-a165-70867728950e");
        private static readonly string Name = Harbour.ToString("N") + ".world";

        /// <summary>A World of an older file.</summary>
        internal static void AssertIsAllSunkCity(World world)
        {
            Assert.AreEqual(world.SkyFrom, world.LowestGround);
            Assert.AreEqual($"SunkCity {new Area(0, 0, world.Width, world.Height)}", string.Join("; ", world.FixedPlaces));
        }

        private static World Sixth()
        {
            var world = new World(40, 35) { SkyFrom = 12, LowestGround = 17 };
            world.Fix(LandKind.SunkCity, new Area(3, 2, 30, 9));
            world.Fix(LandKind.LongMeadow, new Area(39, 34, 1, 1));
            return world;
        }

        private static string Text(World world) => $"{world.Width} x {world.Height}, {world.SkyFrom}, {world.LowestGround}: {string.Join("; ", world.FixedPlaces)}";

        private static byte[] FileOf(World world)
        {
            var disk = new PretendDisk();
            new Saves(disk).Save(new SavedWorld(Harbour, "Old Harbour", world), Evening);
            return disk.Files[Name];
        }

        private static World Open(byte[] file) =>
            new Saves(new PretendDisk(new Dictionary<string, byte[]> { [Name] = file })).OpenWorld(Harbour).It.World;

        [Test]
        public void TheyAreInTheFileAndOnTheirWayToAGuest()
        {
            const string Expected = "40 x 35, 12, 17: SunkCity (3, 2) to (32, 10); LongMeadow (39, 34) to (39, 34)";
            Assert.AreEqual(Expected, Text(Sixth()));
            Assert.AreEqual(Expected, Text(Open(FileOf(Sixth()))));
            Assert.AreEqual(Expected, Text(World.FromFacts(Sixth().PackFacts())));
        }

        [Test]
        public void TheBytesAreTheSameInTheFileAndForAGuest()
        {
            byte[] facts = Sixth().PackFacts(), file = FileOf(Sixth());

            Assert.AreEqual(new byte[] { 40, 0, 35, 0, 12, 0, 17, 0, 2, 3, 3, 0, 2, 0, 30, 0, 9, 0, 2, 39, 0, 34, 0, 1, 0, 1, 0 }, facts);
            Assert.AreEqual(facts.Skip(6), file.SkipLast(4 + SavedBossesTests.NoneYet.Length).TakeLast(facts.Length - 6));
        }

        [Test]
        public void AMadeWorldIsTheSunkCityEverywhere()
        {
            MadeWorld made = WorldMaker.Make(1, WorldRecipe.First);
            AssertIsAllSunkCity(made.World);
            Assert.AreEqual(made.Plan.SkyFrom, made.World.LowestGround);
        }

        /// <summary>What no World can have. X, Y, width and height.</summary>
        private static readonly int[][] Wrong =
        {
            new[] { 0, 0, 0, 5 }, new[] { 0, 0, 5, 0 }, new[] { 1, 0, 40, 1 }, new[] { 0, 1, 1, 35 }, new[] { 40, 0, 1, 1 }, new[] { 0, 35, 1, 1 },
            // Added up in 16 bits these would be small again.
            new[] { 1, 0, 65535, 1 }, new[] { 0, 1, 1, 65535 }
        };

        private static LandKind FirstUnknown => Enum.GetValues(typeof(LandKind)).Cast<LandKind>().Max() + 1;

        [Test]
        public void TheWorldMakerCannotSetWhatNobodyCouldOpen()
        {
            var world = new World(40, 35);
            foreach (int[] wrong in Wrong.Append(new[] { -1, 0, 5, 5 }).Append(new[] { 0, -1, 5, 5 }).Append(new[] { 1, 0, int.MaxValue, 1 }).Append(new[] { 0, 1, 1, int.MaxValue }))
                Assert.Throws<ArgumentOutOfRangeException>(() => world.Fix(LandKind.SunkCity, new Area(wrong[0], wrong[1], wrong[2], wrong[3])), string.Join(" ", wrong));
            foreach (LandKind unknown in new[] { LandKind.None, FirstUnknown, (LandKind)255 })
                Assert.Throws<ArgumentOutOfRangeException>(() => world.Fix(unknown, new Area(0, 0, 1, 1)), unknown.ToString());
            Assert.Throws<ArgumentOutOfRangeException>(() => world.LowestGround = -1);
            Assert.Throws<ArgumentOutOfRangeException>(() => world.LowestGround = 36);
            Assert.AreEqual("40 x 35, 0, 0: ", Text(world));

            world.LowestGround = 35;
            for (int i = 0; i < 255; i++)
                world.Fix(LandKind.SunkCity, new Area(i % 40, i / 40, 1, 1));
            Assert.Throws<InvalidOperationException>(() => world.Fix(LandKind.SunkCity, new Area(0, 0, 1, 1)));
            Assert.AreEqual(Text(world), Text(Open(FileOf(world))), "255 are written and read");
            Assert.AreEqual(Text(world), Text(World.FromFacts(world.PackFacts())));
        }

        private static byte[] Closed(IEnumerable<byte> bytes)
        {
            uint number = 2166136261;
            foreach (byte one in bytes)
                number = unchecked((number ^ one) * 16777619);
            return bytes.Concat(BitConverter.GetBytes(number)).ToArray();
        }

        private static byte[] Lands(int lowest, int count, params byte[][] places) =>
            BitConverter.GetBytes((ushort)lowest).Append((byte)count).Concat(places.SelectMany(place => place)).ToArray();

        private static byte[] Place(int land, params int[] area) =>
            new[] { (byte)land }.Concat(area.SelectMany(number => BitConverter.GetBytes((ushort)number))).ToArray();

        [Test]
        public void DamagedFactsAreRefusedInAFileAndByAGuest()
        {
            byte[] good = Lands(17, 1, Place(3, 0, 0, 40, 35)), start = FileOf(new World(40, 35)).SkipLast(4 + SavedBossesTests.NoneYet.Length + 3).ToArray(),
                size = new World(40, 35).PackFacts().Take(6).ToArray();
            // A file of version 6 ends with them.
            start[5] = 6;
            Assert.AreEqual("40 x 35, 0, 17: SunkCity (0, 0) to (39, 34)", Text(Open(Closed(start.Concat(good)))), "This is how it is written.");
            Assert.AreEqual("40 x 35, 0, 17: SunkCity (0, 0) to (39, 34)", Text(World.FromFacts(size.Concat(good).ToArray())));

            void Refused(byte[] lands, string what)
            {
                Assert.AreEqual(SaveRefusal.Damaged, Assert.Throws<SaveRefusedException>(() => Open(Closed(start.Concat(lands))), what).Why, what);
                Assert.Throws<InvalidDataException>(() => World.FromFacts(size.Concat(lands).ToArray()), what);
            }
            for (int length = 0; length < good.Length; length++)
                Refused(good.Take(length).ToArray(), $"{length} bytes of it");
            Refused(good.Append((byte)0).ToArray(), "a byte more");
            Refused(Lands(36, 0), "ground above the World");
            Refused(Lands(17, 2, Place(3, 0, 0, 1, 1)), "one place too few");
            Refused(Lands(17, 0, Place(3, 0, 0, 1, 1)), "one place too many");
            foreach (int land in new[] { 0, (int)FirstUnknown, 255 })
                Refused(Lands(17, 1, Place(land, 0, 0, 1, 1)), $"land {land}");
            foreach (int[] wrong in Wrong)
                Refused(Lands(17, 1, Place(3, wrong)), string.Join(" ", wrong));
        }

        [Test]
        public void AnOlderWorldIsTheSunkCityAndItsGroundBeginsWhereItsSkyDoes()
        {
            byte[] fifth = FileOf(Sixth()).SkipLast(4 + SavedBossesTests.NoneYet.Length + 3 + 2 * 9).ToArray();
            fifth[5] = 5;

            World opened = Open(Closed(fifth));

            Assert.AreEqual(12, opened.LowestGround);
            AssertIsAllSunkCity(opened);
            Assert.AreEqual(new LandHere(LandKind.SunkCity), LandTable.Real.At(opened, new WorldObjects(opened), new Spot(39, 34)), "the sky too");
        }

        // Written by version 6, by a GitHub run. Never make it again: it stands for what players already have.
        internal const string SixthWorld = "TE5UTgEGAwBbrY8Py9mfRqFlcIZ3KJUOAQAAAAAAAAAAFKuu/GHfCAtPbGQgSGFyYm91cgAAAAAAAAAAKAAjAE0AAAABKAAjAAAAAABiGAWjITAaAqMhMBoCoyEwGgKjITAaAqMhMBoCoyEwGgKjITAaAqMhMBoCoyEwGgKjITAaAqMhMBoCgA27EAAAaM6sYmUAAAABKAAjAAEAAABigAJGHAAqzYBDmnFUHhICo+GDPQQgocMwmn6wB8+gyT+weBqlR0NgNARGQ2A0BEZDYDQERkNgNARGQ2A0BEZDYDQERkNgNARGQ2A0BEZDYDQEABs+IQAAdFYR0lMAAAABKAAjAAAAAQBioDFgHAWjITAaAoM2BGic/UeNHw2B0RAYDYHREBgNgdEQGA2B0RAYDYHREBgNgdEQGA2B0RAYDYHREBgNgdEQAGwAQwAAp9e6F14AAAABKAAjAAEAAQBigAJGHAAqzYBDmpGQPC59o+KjITAaAgMfArD8O0qPhsBoCIyGwGgIjIbAaAiMhsBoCIyGwGgIjIbAaAiMhsBoCIyGwGgIjIbAaAgANvxCAAAQ6CrRAAAMAAAAAAAADgAAAEYBAAAAAAAAAAAoxANMCgAAAEwBAAAAAH4hqhQKAAAAVwEAAAAAxWj+gBEAAgMDAAIAHgAJAAInACIAAQABAKPRHOI=";

        [Test]
        public void AFileOfTheSixthVersionStillOpens()
        {
            Assert.IsNotEmpty(SixthWorld, "Write this down: " + Convert.ToBase64String(FileOf(Sixth())));
            Assert.AreEqual(Text(Sixth()), Text(Open(Convert.FromBase64String(SixthWorld))));
        }
    }
}
