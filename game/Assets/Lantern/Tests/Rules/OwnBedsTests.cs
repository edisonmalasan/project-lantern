using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>Which bed is whose, and that the World's file holds it (#101).</summary>
    public sealed class OwnBedsTests
    {
        private static readonly DateTime Evening = new DateTime(2026, 12, 24, 20, 30, 0, DateTimeKind.Utc);
        private static readonly Guid First = new Guid("0f8fad5b-d9cb-469f-a165-70867728950e"), Second = new Guid("7c9e6679-7425-40de-944b-e07fc1f90ae7"),
            Harbour = new Guid("11111111-1111-1111-1111-111111111111");
        private static readonly string Name = Harbour.ToString("N") + ".world";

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
            byte[] all = bytes.ToArray();
            uint number = 2166136261;
            foreach (byte one in all)
                number = unchecked((number ^ one) * 16777619);
            return all.Concat(BitConverter.GetBytes(number)).ToArray();
        }

        private static byte[] Of(Guid character, int x, int y) =>
            character.ToByteArray().Concat(BitConverter.GetBytes(x)).Concat(BitConverter.GetBytes(y)).ToArray();

        private static byte[] Record(char mark, int count, params byte[][] beds) =>
            Closed(new[] { (byte)mark, (byte)1 }.Concat(BitConverter.GetBytes(count)).Concat(beds.SelectMany(bed => bed)));

        private static byte[] Two() => Record('Z', 2, Of(First, 39, 34), Of(Second, 0, 0));

        /// <summary>A World's file with this in place of its last part.</summary>
        private static byte[] FileWith(byte[] beds)
        {
            SavedWorld world = World();
            return Closed(FileOf(world).SkipLast(4 + 4 + world.Beds.Pack().Length).Concat(BitConverter.GetBytes(beds.Length)).Concat(beds));
        }

        [Test]
        public void OwnBedsAreThereTheNextEvening()
        {
            Assert.Less(First.CompareTo(Second), 0);
            SavedWorld world = World();
            world.Beds.Unpack(Two());
            byte[] file = FileOf(world);
            Assert.AreEqual(23, file[5]);
            Assert.AreEqual(FileWith(Two()).Skip(40).SkipLast(4), file.Skip(40).SkipLast(4), "It is the last part.");

            OwnBeds opened = Open(file).Beds;

            Assert.AreEqual((new Spot(39, 34), new Spot(0, 0), (Spot?)null), (opened.Of(First), opened.Of(Second), opened.Of(Harbour)));
            Assert.AreEqual(Two(), opened.Pack());
        }

        [Test]
        public void OwnBedIsNobodysInAWorldOfTheVersionBefore()
        {
            SavedWorld world = World();
            world.Lamps.Touch(First, world.World, new WorldObject(ObjectKind.Bed, new Spot(3, 1)));
            world.Beds.Unpack(Two());
            byte[] before = FileOf(world).SkipLast(4 + 4 + Two().Length).ToArray();
            before[5] = 21;

            SavedWorld opened = Open(Closed(before));

            Assert.IsNull(opened.Beds.Of(First));
            Assert.AreEqual(new[] { new Spot(3, 1) }, opened.Lamps.Of(First));
            Assert.AreEqual(23, FileOf(opened)[5]);
        }

        [TestCase(-1, 1)]
        [TestCase(40, 1)]
        [TestCase(1, -1)]
        [TestCase(1, 35)]
        public void OwnBedOutsideTheWorldIsDamage(int x, int y)
        {
            byte[] file = FileWith(Record('Z', 2, Of(First, 1, 1), Of(Second, x, y)));
            Assert.AreEqual(SaveRefusal.Damaged, Assert.Throws<SaveRefusedException>(() => Open(file)).Why);
        }

        [Test]
        public void OwnBedsThatPackDoesNotWriteAreRefusedAndChangeNothing()
        {
            var beds = new OwnBeds();
            beds.Unpack(Two());

            void Refused(byte[] bytes, string what)
            {
                Assert.Throws<InvalidDataException>(() => beds.Unpack(bytes), what);
                Assert.AreEqual(Two(), beds.Pack(), what);
                Assert.AreEqual(SaveRefusal.Damaged, Assert.Throws<SaveRefusedException>(() => Open(FileWith(bytes)), what).Why, what);
            }
            byte[] broken = Two();
            broken[10] ^= 1;
            Refused(broken, "a broken byte");
            Refused(new byte[0], "nothing at all");
            Refused(Two().SkipLast(1).ToArray(), "cut off");
            Refused(Record('W', 1, Of(First, 1, 1)), "another record");
            Refused(Record('Z', -1), "fewer than none");
            Refused(Record('Z', 2, Of(First, 1, 1)), "one too few");
            Refused(Record('Z', 0, Of(First, 1, 1)), "one too many");
            Refused(Record('Z', 2, Of(First, 1, 1), Of(First, 2, 1)), "somebody twice");
            Refused(Record('Z', 2, Of(Second, 1, 1), Of(First, 2, 1)), "not in order");
        }
    }
}
