using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>Slice 3 of docs/sandbox/ticket-small-world.md: the Plan of a Small World is in its file.</summary>
    public sealed class SmallPlanSavedTests
    {
        private static readonly Guid Id = new Guid("3d1f0c52-8a6e-4c0b-9b7a-51c2e6f3a904");
        private static readonly DateTime Evening = new DateTime(2026, 12, 29, 20, 30, 0, DateTimeKind.Utc);
        private static readonly string Name = Id.ToString("N") + ".world";

        // Easy to find in a file. In front of it is the way in which the Plan is written.
        private const ulong Seed = 0xA1B2C3D4E5F60718;

        private static SmallPlan Draw(ulong seed, bool isMirrored)
        {
            for (int attempt = 0; attempt < 20; attempt++)
                if (SmallPlan.Draw(seed, attempt, isMirrored, out _) is SmallPlan plan)
                    return plan;
            throw new InvalidOperationException($"Seed {seed} has no Plan.");
        }

        private static string Text(SmallPlan plan) =>
            $"{plan.Mirrored} {plan.Start} {plan.Crumb} {plan.Belfry} {plan.CrumbPocket}\n{string.Join("\n", plan.Places)}\n{string.Join("\n", plan.Basins)}";

        /// <summary>An empty World with this Plan, and a chamber of each of these kinds.</summary>
        private static SavedWorld WorldWith(SmallPlan small, int width = 2000, int height = 600, params ChamberKind[] kinds)
        {
            var plan = new WorldPlan
            {
                Seed = Seed, Surface = Enumerable.Repeat(420, width).ToArray(), LayerBorder = Enumerable.Repeat(350, width).ToArray(), Small = small
            };
            foreach (ChamberKind kind in kinds)
            {
                var chamber = new Chamber(new Area(300, 200, 30, 20), 1, false, false);
                typeof(Chamber).GetProperty(nameof(Chamber.Kind)).SetValue(chamber, kind);
                plan.Chambers.Add(chamber);
            }
            var world = new SavedWorld(Id, "Old Harbour", new World(width, height));
            typeof(SavedWorld).GetProperty(nameof(SavedWorld.Plan)).SetValue(world, plan);
            return world;
        }

        private static byte[] FileOf(SavedWorld world)
        {
            var disk = new PretendDisk();
            new Saves(disk).Save(world, Evening);
            return disk.Files[Name];
        }

        private static SavedWorld Opened(byte[] file) =>
            new Saves(new PretendDisk(new Dictionary<string, byte[]> { [Name] = file })).OpenWorld(Id).It;

        // Without the head, where the number of the save is, and the check number.
        private static byte[] BodyOf(byte[] file) => file.Skip(40).SkipLast(4).ToArray();

        private static int WayAt(byte[] file)
        {
            int seed = file.AsSpan().IndexOf(BitConverter.GetBytes(Seed));
            Assert.Greater(seed, 0);
            return seed - 1;
        }

        // ---- There and back

        [Test]
        public void ItComesBackWholeEitherWayRound([Values(1ul, 2ul, 42ul)] ulong seed, [Values] bool isMirrored)
        {
            SmallPlan plan = Draw(seed, isMirrored);
            SmallPlan opened = Opened(FileOf(WorldWith(plan))).Plan.Small;

            Assert.IsNotNull(opened);
            Assert.AreEqual(isMirrored, opened.Mirrored);
            Assert.AreEqual(Text(plan), Text(opened));
            CollectionAssert.AreEqual(plan.Places.Select(plan.FootOf), opened.Places.Select(opened.FootOf));
        }

        // A list without chambers alone would not show a kind that is missing.
        [TestCase]
        [TestCase(ChamberKind.None)]
        [TestCase(ChamberKind.None, ChamberKind.DryLake)]
        public void SavedOpenedAndSavedAgainItIsTheSame(params ChamberKind[] kinds)
        {
            SmallPlan small = Draw(7, false);
            byte[] file = FileOf(WorldWith(small, kinds: kinds));
            Assert.AreEqual((23, 3), ((int)file[5], (int)file[WayAt(file)]));

            SavedWorld opened = Opened(file);
            Assert.AreEqual((Seed, 2000, 600), (opened.Plan.Seed, opened.World.Width, opened.World.Height));
            CollectionAssert.AreEqual(kinds, opened.Plan.Chambers.Select(chamber => chamber.Kind));
            Assert.AreEqual(Text(small), Text(opened.Plan.Small));
            Assert.AreEqual(BodyOf(file), BodyOf(FileOf(opened)));
        }

        [Test]
        public void AVisitAndAnOwnBedSurviveOnEitherSideOfTheSmallPlanInTheFile()
        {
            SmallPlan small = Draw(7, true);
            SavedWorld world = WorldWith(small, kinds: new[] { ChamberKind.DryLake });
            world.Plan.Start = small.Start;
            world.Plan.Belfry = small.Belfry;
            // Beyond the width of the older Worlds. A player's bed stays at the chosen end of a turned World.
            var bed = new Spot(1850, 421);
            for (int x = bed.X - 1; x <= bed.X + 2; x++)
                world.World[new Spot(x, bed.Y - 1)] = new Block(BlockKind.Stone);
            world.Objects.Put(new WorldObject(new Thing(ItemKind.Bed), bed));
            var body = new Body(bed.X + 0.5f, bed.Y + 0.4f, 0.8f, 0.8f);
            var soles = new WearPlace(WearKind.Accessory, 1);
            var wick = new SavedCharacter(Guid.NewGuid(), "Wick", new Bag());
            wick.Bag.Put(10, new Stack(ItemKind.HardHead, 1));
            wick.Bag.Put(11, new Stack(ItemKind.FeltSoles, 1));
            Assert.IsTrue(wick.Bag.Wear(10, ItemKind.HardHead));
            Assert.IsTrue(wick.Bag.Wear(11, ItemKind.FeltSoles, soles));
            Assert.IsTrue(wick.Bag.SetHidden(soles, true));
            var host = new WorldHost(world);
            Assert.IsTrue(host.JoinHere(1, wick, body).Rest(body));
            Assert.AreEqual(bed, world.Beds.Of(wick.Id));

            // The World's last visit must restore the gear even if the player's file still has an empty bag.
            SavedWorld opened = Opened(FileOf(world));
            var back = new SavedCharacter(wick.Id, "Wick", new Bag());
            Assert.AreEqual(Entered.AsKept, opened.Visits.Enter(back, Guid.NewGuid()));
            Assert.IsTrue(back.Bag.IsWearing(ItemKind.HardHead));
            Assert.AreEqual(ItemKind.FeltSoles, back.Bag.Worn(soles).Kind);
            Assert.IsTrue(back.Bag.IsHidden(soles));
            Assert.AreEqual(Text(small), Text(opened.Plan.Small));
            Assert.AreEqual(ChamberKind.DryLake, opened.Plan.Chambers.Single().Kind);
            Assert.AreEqual(bed, opened.Beds.Of(back.Id));
            Assert.AreEqual(ObjectKind.Bed, opened.Objects[bed].Kind);
        }

        [Test]
        public void AWorldWithoutOneIsWrittenAsBefore()
        {
            foreach ((int way, ChamberKind kind) in new[] { (1, ChamberKind.None), (2, ChamberKind.DryLake) })
            {
                byte[] file = FileOf(WorldWith(null, 60, 50, kind));
                Assert.AreEqual(way, file[WayAt(file)]);
                Assert.IsNull(Opened(file).Plan.Small);
            }
        }

        // ---- Damage

        /// <summary>
        /// What is in the file, in this order, so that each part can be wrong alone. Written here by hand and not with the
        /// game's own code: these bytes will be in players' files.
        /// </summary>
        private sealed class Forged
        {
            public byte Mirrored;
            public Spot Start, Crumb;
            public Area Belfry, CrumbPocket;
            public readonly List<(byte Kind, string Name, Area Bounds, byte Side, string For)> Places = new List<(byte, string, Area, byte, string)>();
            public readonly List<(string Name, byte Kind, Area[] Fills)> Basins = new List<(string, byte, Area[])>();

            public Forged(SmallPlan plan)
            {
                Mirrored = plan.Mirrored ? (byte)1 : (byte)0;
                (Start, Crumb, Belfry, CrumbPocket) = (plan.Start, plan.Crumb, plan.Belfry, plan.CrumbPocket);
                Places.AddRange(plan.Places.Select(place => ((byte)place.Kind, place.Name, place.Bounds, (byte)place.Side, place.For)));
                Basins.AddRange(plan.Basins.Select(basin => (basin.Name, (byte)basin.Kind, basin.Fills.ToArray())));
            }

            public int IndexOf(string name) => Places.FindIndex(place => place.Name == name);

            public void Place(string name, Func<(byte Kind, string Name, Area Bounds, byte Side, string For), (byte, string, Area, byte, string)> change) =>
                Places[IndexOf(name)] = change(Places[IndexOf(name)]);

            public byte[] Bytes()
            {
                using var bytes = new MemoryStream();
                using var writer = new BinaryWriter(bytes, Encoding.UTF8);
                void WriteSpot(Spot spot)
                {
                    writer.Write(spot.X);
                    writer.Write(spot.Y);
                }
                void WriteArea(Area area)
                {
                    WriteSpot(new Spot(area.X, area.Y));
                    writer.Write(area.Width);
                    writer.Write(area.Height);
                }
                writer.Write(Mirrored);
                WriteSpot(Start);
                WriteSpot(Crumb);
                WriteArea(Belfry);
                WriteArea(CrumbPocket);
                writer.Write(Places.Count);
                foreach ((byte kind, string name, Area bounds, byte side, string isFor) in Places)
                {
                    writer.Write(kind);
                    writer.Write(name);
                    WriteArea(bounds);
                    writer.Write(side);
                    writer.Write(isFor != null);
                    if (isFor != null)
                        writer.Write(isFor);
                }
                writer.Write(Basins.Count);
                foreach ((string name, byte kind, Area[] fills) in Basins)
                {
                    writer.Write(name);
                    writer.Write(kind);
                    writer.Write(fills.Length);
                    foreach (Area fill in fills)
                        WriteArea(fill);
                }
                writer.Flush();
                return bytes.ToArray();
            }
        }

        private static readonly SmallPlan Good = Draw(1, false);
        private static byte[] goodFile;
        private static int plannedAt;

        // The same file with this Plan in place of the good one, and a right check number.
        private static byte[] With(Forged plan)
        {
            byte[] good = new Forged(Good).Bytes();
            if (goodFile == null)
            {
                byte[] file = FileOf(WorldWith(Good));
                plannedAt = file.AsSpan().IndexOf(good);
                Assert.Greater(plannedAt, 0, "This is how a Small World's Plan is written.");
                goodFile = file;
            }
            return SavedBagTests.Closed(goodFile.Take(plannedAt).Concat(plan.Bytes()).Concat(goodFile.Skip(plannedAt + good.Length).SkipLast(4)).ToArray());
        }

        // The outer check number is right, so it is the Plan that is asked about.
        private static bool IsWhole(byte[] file)
        {
            Type type = typeof(Saves).Assembly.GetType("Lantern.Rules.SaveFile");
            System.Reflection.ConstructorInfo made = type.GetConstructors().Single();
            object world = Enum.ToObject(made.GetParameters()[1].ParameterType, 1);
            return (bool)type.GetProperty("IsWhole").GetValue(made.Invoke(new[] { file, world, Id, 1L }));
        }

        private static void IsDamaged(byte[] file, string what)
        {
            Assert.IsTrue(IsWhole(file), what);
            Assert.AreEqual(SaveRefusal.Damaged, Assert.Throws<SaveRefusedException>(() => Opened(file), what).Why, what);
        }

        private static void IsDamaged(string what, Action<Forged> change)
        {
            var plan = new Forged(Good);
            change(plan);
            IsDamaged(With(plan), what);
        }

        [Test]
        public void ThePlanThatIsForgedBelowOpensAsLongAsNothingInItIsWrong()
        {
            Assert.AreEqual(Text(Good), Text(Opened(With(new Forged(Good))).Plan.Small));

            // As far out as it may be, and a basin filled to its brim.
            var plan = new Forged(Good);
            plan.Place("road_street", place => (place.Kind, place.Name, new Area(0, 0, 2000, 600), place.Side, place.For));
            (plan.Start, plan.Crumb) = (new Spot(0, 0), new Spot(1999, 599));
            plan.Basins[0] = (plan.Basins[0].Name, plan.Basins[0].Kind, new[] { plan.Places[plan.IndexOf(plan.Basins[0].Name)].Bounds });
            SmallPlan opened = Opened(With(plan)).Plan.Small;
            Assert.AreEqual((plan.Start, plan.Crumb, "(0, 0) to (1999, 599)"), (opened.Start, opened.Crumb, opened.Places[0].Bounds.ToString()));
        }

        [Test]
        public void AnythingThatThereIsNotIsDamage()
        {
            IsDamaged("neither round nor not", plan => plan.Mirrored = 2);
            IsDamaged("a kind of place", plan => plan.Place("road_street", place => (7, place.Name, place.Bounds, place.Side, place.For)));
            IsDamaged("a side", plan => plan.Place("road_street", place => (place.Kind, place.Name, place.Bounds, 8, place.For)));
            IsDamaged("a kind of basin", plan => plan.Basins[0] = (plan.Basins[0].Name, 2, plan.Basins[0].Fills));
            IsDamaged("a basin that is no place", plan => plan.Basins[0] = ("basin_9", plan.Basins[0].Kind, plan.Basins[0].Fills));
        }

        [Test]
        public void APlaceOutOfTheWorldOrWithoutRoomIsDamage()
        {
            foreach (Area wrong in new[]
            {
                new Area(-1, 350, 9, 7), new Area(276, -1, 9, 7), new Area(1992, 350, 9, 7), new Area(276, 594, 9, 7),
                new Area(276, 350, 0, 7), new Area(276, 350, 9, 0), new Area(276, 350, -1, 7), new Area(276, 350, 9, -1),
                new Area(276, 350, int.MaxValue, 7), new Area(int.MaxValue, 350, 9, 7)
            })
                IsDamaged($"a road at {wrong}", plan => plan.Place("road_street", place => (place.Kind, place.Name, wrong, place.Side, place.For)));

            IsDamaged("the Belfry", plan => plan.Belfry = new Area(1980, 419, 32, 17));
            IsDamaged("the pocket", plan => plan.CrumbPocket = new Area(902, 595, 7, 7));
            foreach (Spot wrong in new[] { new Spot(-1, 421), new Spot(2000, 421), new Spot(905, -1), new Spot(905, 600) })
            {
                IsDamaged($"the start at {wrong}", plan => plan.Start = wrong);
                IsDamaged($"Crumb at {wrong}", plan => plan.Crumb = wrong);
            }
        }

        [Test]
        public void AFillOutsideItsBasinIsDamage()
        {
            Area basin = Good.Places.Single(place => place.Name == Good.Basins[0].Name).Bounds;
            foreach (Area wrong in new[]
            {
                new Area(basin.X - 1, basin.Y, 5, 5), new Area(basin.X, basin.Y - 1, 5, 5), new Area(basin.Right - 3, basin.Y, 5, 5),
                new Area(basin.X, basin.Top - 3, 5, 5), new Area(basin.X, basin.Y, 0, 5)
            })
                IsDamaged($"a fill at {wrong}", plan => plan.Basins[0] = (plan.Basins[0].Name, plan.Basins[0].Kind, new[] { wrong }));
        }

        [Test]
        public void ThereAre23NooksAndAtMost1000Places()
        {
            IsDamaged("22 nooks", plan => plan.Place("flame_1", place => ((byte)SmallKind.Road, place.Name, place.Bounds, place.Side, place.For)));
            IsDamaged("24 nooks", plan => plan.Place("road_street", place => ((byte)SmallKind.Nook, place.Name, place.Bounds, place.Side, place.For)));

            var many = new Forged(Good);
            while (many.Places.Count < 1000)
                many.Places.Add(((byte)SmallKind.Road, $"more_{many.Places.Count}", new Area(5, 5, 1, 1), 0, null));
            Assert.AreEqual(1000, Opened(With(many)).Plan.Small.Places.Count);
            many.Places.Add(((byte)SmallKind.Road, "one too many", new Area(5, 5, 1, 1), 0, null));
            IsDamaged(With(many), "1001 places");
        }

        [Test]
        public void AFileThatEndsInThePlanIsDamage()
        {
            With(new Forged(Good));
            foreach (int kept in new[] { 0, 1, 30, 500, new Forged(Good).Bytes().Length - 1 })
                IsDamaged(SavedBagTests.Closed(goodFile.Take(plannedAt + kept).ToArray()), $"{kept} bytes of the Plan");

            // And one that was cut off on the disk, without a check number.
            byte[] cut = goodFile.Take(plannedAt + 500).ToArray();
            Assert.IsFalse(IsWhole(cut));
            Assert.AreEqual(SaveRefusal.Damaged, Assert.Throws<SaveRefusedException>(() => Opened(cut)).Why);
        }

        [Test]
        public void ThisWayOfWritingBelongsToVersion23AndToTheSizeOfASmallWorld()
        {
            byte[] good = With(new Forged(Good));
            byte[] Changed(int at, byte to)
            {
                byte[] bytes = good.SkipLast(4).ToArray();
                bytes[at] = to;
                return SavedBagTests.Closed(bytes);
            }
            IsDamaged(Changed(5, 22), "version 22 had no such Plan");
            IsDamaged(Changed(WayAt(good), 4), "a way of writing that nobody knows");
            IsDamaged(FileOf(WorldWith(Good, 2000, 601)), "a World that is higher");
            IsDamaged(FileOf(WorldWith(Good, 2001, 600)), "a World that is wider");
        }

        // ---- A newer game

        [Test]
        public void TheWorldOfANewerGameIsLeftAsItIs()
        {
            byte[] newer = FileOf(WorldWith(null, 60, 50)).SkipLast(4).Concat(new byte[] { 1, 2, 3 }).ToArray();
            newer[5] = 24;
            newer = SavedBagTests.Closed(newer);
            var disk = new PretendDisk(new Dictionary<string, byte[]> { [Name] = newer });
            var saves = new Saves(disk);

            Assert.AreEqual(SaveRefusal.NewerGame, Assert.Throws<SaveRefusedException>(() => saves.OpenWorld(Id)).Why);
            Assert.AreEqual(SaveRefusal.NewerGame, Assert.Throws<SaveRefusedException>(() => saves.Save(WorldWith(Good, 60, 50), Evening)).Why);
            Assert.IsFalse(disk.Files.ContainsKey(Name + ".new") || disk.Files.ContainsKey(Name + ".bak"));
            Assert.AreEqual(newer, disk.Files[Name]);
        }
    }
}
