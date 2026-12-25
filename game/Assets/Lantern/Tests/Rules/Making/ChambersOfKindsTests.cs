using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>
    /// The kinds of chambers in whole Worlds: where each may be, its ledges, and what it puts there. Which Spots a kind takes is
    /// ChamberKindsTests', and that one walks to every floor and ledge is check C16.
    /// </summary>
    public sealed class ChambersOfKindsTests
    {
        private const int Seeds = 40;

        private static readonly ChamberKind[] Whitewood = { ChamberKind.IcicleHall, ChamberKind.FrozenStore, ChamberKind.SnowCellar, ChamberKind.Crevasse },
            Dunes = { ChamberKind.SandFunnel, ChamberKind.PaintedHall, ChamberKind.JarCellar, ChamberKind.WellShaft },
            City = { ChamberKind.Street, ChamberKind.PipeWorks, ChamberKind.Workshop, ChamberKind.StoreHouse, ChamberKind.PotRun, ChamberKind.ClockPit },
            Caverns = { ChamberKind.Dripstone, ChamberKind.DryLake, ChamberKind.OldMine, ChamberKind.GemGrotto, ChamberKind.TallShaft, ChamberKind.RubbleSlope };

        // One chamber of one World.
        private sealed class Place
        {
            public MadeWorld Made;
            public Chamber Chamber;
            public int Slot, Row;
            public Area Inside => Chamber.Inside;
            public ChamberKind Kind => Chamber.Kind;
            public bool IsWide => Inside.Width >= 28;
            public bool IsOnTheRoad => Row == 2 && (Slot < 4 || Slot > 11);
            public string Of => $"seed {Made.Plan.Seed}: {Kind} at {Inside}";
            // Columns from 0 and rows from 1, as on the sheet.
            public Spot At(int column, int row) => new Spot(Inside.X + column, Inside.Y + row - 1);
            public BlockKind BlockAt(int column, int row) => Made.World[At(column, row)].Kind;
            public bool IsWay(int column, int row) => Made.Plan.Ways.Any(way => way.Space.Contains(At(column, row)));
            public Spot[] All(FindKind kind) => Made.Plan.Finds.Where(find => find.Kind == kind && Inside.Contains(find.Spot)).Select(find => find.Spot).ToArray();
            // From its left wall, by row of the sheet.
            public (int From, int To, int Row)[] Ledges => Chamber.Ledges
                .Select(ledge => (ledge.X - Inside.X, ledge.Right - Inside.X, ledge.Y - Inside.Y + 1)).OrderBy(ledge => ledge.Item3).ThenBy(ledge => ledge.Item1).ToArray();
            public int[] LedgeRows => new[] { 3, 6, 9 }.Where(row => row + 2 <= Inside.Height).ToArray();
        }

        private static IEnumerable<Place> PlacesOf(int seed)
        {
            MadeWorld made = MeadowGroundTests.Make(seed);
            int[] floors = { 48, 84, 120, 156 };
            foreach (Chamber chamber in made.Plan.Chambers)
                yield return new Place { Made = made, Chamber = chamber, Slot = chamber.Slot, Row = floors.Count(floor => floor <= chamber.Floor) - 1 };
        }

        private static IEnumerable<Place> All(params ChamberKind[] kinds) =>
            Enumerable.Range(1, Seeds).SelectMany(PlacesOf).Where(place => kinds.Contains(place.Kind));

        [Test]
        public void EachKindIsInItsLandAndNoTwoBesideEachOtherAreAlike()
        {
            var seen = new HashSet<ChamberKind>();
            for (int seed = 1; seed <= Seeds; seed++)
            {
                Place[] places = PlacesOf(seed).ToArray();
                bool isWhitewoodEast = SideLayout.Draw(places[0].Made.Plan.Seed, places[0].Made.Plan.Attempt).Single(side => side.IsEast).Land == SideLand.Whitewood;
                foreach (Place place in places)
                {
                    if (place.Kind == ChamberKind.None)
                    {
                        Assert.IsTrue(place.Chamber.IsSmallRoom, place.Of);
                        continue;
                    }
                    Assert.IsFalse(place.Chamber.IsSmallRoom, place.Of);
                    // Those are GreatPlacesTests'.
                    if (place.Chamber.IsGreatPlace)
                        continue;
                    seen.Add(place.Kind);
                    bool isCity = place.Slot >= 4 && place.Slot <= 11;
                    ChamberKind[] allowed = isCity ? place.Row == 0 ? Caverns : City
                        : place.Row < 2 ? Caverns : place.Slot > 11 == isWhitewoodEast ? Whitewood : Dunes;
                    CollectionAssert.Contains(allowed, place.Kind, place.Of);
                    foreach (Place other in places)
                        if (other.Row == place.Row && other.Slot == place.Slot - 1 || other.Slot == place.Slot && other.Row == place.Row - 1)
                            Assert.AreNotEqual(other.Kind, place.Kind, $"{place.Of} and {other.Of}");
                    if (place.Kind == ChamberKind.ClockPit || place.Kind == ChamberKind.TallShaft)
                        Assert.GreaterOrEqual(place.Inside.Height, 11, place.Of);
                    if (place.IsOnTheRoad)
                        Assert.IsFalse(place.Kind == ChamberKind.Crevasse || place.Kind == ChamberKind.SandFunnel, place.Of);
                }
                Assert.AreEqual(1, places.Count(place => place.Kind == ChamberKind.PotRun), $"seed {seed}");
            }
            Assert.AreEqual(20, seen.Count, string.Join(", ", seen));
        }

        [Test]
        public void TheFirstWorldHasNoKinds() =>
            Assert.IsTrue(WorldMaker.Make(1, WorldRecipe.First).Plan.Chambers.All(chamber => chamber.Kind == ChamberKind.None));

        [Test]
        public void BridgesOfACrevasseGoFromWallToWall()
        {
            var thick = new HashSet<int>();
            foreach (Place place in All(ChamberKind.Crevasse))
            {
                int wide = place.Inside.Width, left = place.Ledges[0].From, right = wide - 1 - place.Ledges[0].To;
                for (int column = 0; column < wide; column++)
                    for (int row = 4; row <= place.Inside.Height; row++)
                        if ((column < left || column >= wide - right) && !place.IsWay(column, row))
                            Assert.AreEqual(BlockKind.Ice, place.BlockAt(column, row), $"{place.Of}: {column}, {row}");
                foreach (int wall in new[] { left, right })
                {
                    Assert.That(wall, place.IsWide ? Is.InRange(4, 6) : Is.EqualTo(2), place.Of);
                    thick.Add(wall);
                }
                CollectionAssert.AreEqual(place.LedgeRows.Select(row => (left, wide - 1 - right, row)), place.Ledges, place.Of);
                for (int column = 0; column < wide; column++)
                    if (!place.IsWay(column, 3))
                        Assert.AreEqual(BlockShape.Platform, place.Made.World[place.At(column, 3)].Shape, $"{place.Of}: {column}");
            }
            CollectionAssert.AreEquivalent(new[] { 2, 4, 5, 6 }, thick);
        }

        [Test]
        public void AWellHasALedgeOnEachWallAndOnTheRoadOnOnlyOne()
        {
            var sides = new HashSet<bool>();
            foreach (Place place in All(ChamberKind.WellShaft))
            {
                int last = place.Inside.Width - 1;
                foreach ((int from, int to, int _) in place.Ledges)
                {
                    Assert.IsTrue(from == 0 ^ to == last, place.Of);
                    Assert.That(to - from + 1, Is.InRange(5, 8), place.Of);
                }
                bool[] atTheLeft = place.Ledges.Select(ledge => ledge.From == 0).ToArray();
                CollectionAssert.AreEqual(place.LedgeRows.SelectMany(row => place.IsOnTheRoad ? new[] { row } : new[] { row, row }), place.Ledges.Select(ledge => ledge.Row), place.Of);
                if (place.IsOnTheRoad)
                {
                    Assert.AreEqual(1, atTheLeft.Distinct().Count(), place.Of);
                    sides.Add(atTheLeft[0]);
                }
                else
                    CollectionAssert.AreEqual(place.LedgeRows.SelectMany(_ => new[] { true, false }), atTheLeft, place.Of);
            }
            Assert.AreEqual(2, sides.Count, "the seed picks the wall");
        }

        [Test]
        public void ATallShaftGoesFromSideToSide()
        {
            foreach (Place place in All(ChamberKind.TallShaft))
            {
                int middle = place.Inside.Width / 2;
                CollectionAssert.AreEqual(new[] { (middle - 6, middle - 2, 3), (middle + 1, middle + 5, 6), (middle - 6, middle - 2, 9) }, place.Ledges, place.Of);
                Assert.AreEqual(1, place.All(FindKind.Hook).Length, place.Of);
            }
            Assert.IsTrue(All(ChamberKind.ClockPit).All(place => place.All(FindKind.Hook).Length == 1));
        }

        [Test]
        public void APaintedHallHasOneLedgeAHeight()
        {
            foreach (Place place in All(ChamberKind.PaintedHall))
                CollectionAssert.AreEqual(place.LedgeRows, place.Ledges.Select(ledge => ledge.Row), place.Of);
        }

        [Test]
        public void ThePotRunIsTheSameOnBothSides()
        {
            foreach (Place place in All(ChamberKind.PotRun))
            {
                int middle = place.Inside.Width / 2, length = Math.Min(middle - 1, place.Inside.Width - middle - 3);
                CollectionAssert.AreEqual(place.LedgeRows.SelectMany(row => new[] { (middle - 1 - length, middle - 2, row), (middle + 3, middle + 2 + length, row) }),
                    place.Ledges, place.Of);
                Spot[] pots = place.All(FindKind.Pot);
                foreach (int row in place.LedgeRows)
                    for (int i = 0; i < length; i += 2)
                        foreach (int column in new[] { middle - 1 - length + i, middle + 2 + length - i })
                            Assert.IsTrue(pots.Contains(place.At(column, row + 1)) || place.IsWay(column, row + 1) || place.IsWay(column, row), $"{place.Of}: {column}, {row}");
            }
        }

        // Its lowest Platform is one jump over the floor.
        [Test]
        public void NoFloorDipsBesideAWayThatComesDownToIt()
        {
            int sides = 0;
            foreach (Place place in All(ChamberKind.DryLake, ChamberKind.SandFunnel))
            {
                int middle = place.Inside.Width / 2;
                foreach ((int from, int to) in new[] { (0, middle - 2), (middle + 3, place.Inside.Width - 1) })
                {
                    var side = new Area(place.Inside.X + from - 1, place.Inside.Y, to - from + 3, 1);
                    if (!place.Made.Plan.Ways.Any(way => way.Space.Y == place.Inside.Y && way.Space.Top > place.Inside.Top && way.Space.ColumnsFrom(side) < 0))
                        continue;
                    sides++;
                    for (int column = from; column <= to; column++)
                        Assert.IsTrue(place.BlockAt(column, 0) != BlockKind.None || place.IsWay(column, 0), $"{place.Of}: {column}");
                }
            }
            Assert.Greater(sides, 50);
        }

        // What may lie in any stone, and the niches of clear ice.
        private static readonly BlockKind[] InTheGround =
            { BlockKind.BrassOre, BlockKind.ColdIronOre, BlockKind.Silt, BlockKind.Rubble, BlockKind.ClearIce, BlockKind.None };

        // The ground a kind changes, where no way is.
        [Test]
        public void FloorsAndCeilingsAreOfWhatTheKindSays()
        {
            foreach ((ChamberKind kind, BlockKind block, int[] ground) in new[]
            {
                (ChamberKind.IcicleHall, BlockKind.Ice, new[] { 1, 2 }), (ChamberKind.SnowCellar, BlockKind.Snow, new[] { 0, -1, -2 }),
                (ChamberKind.JarCellar, BlockKind.CutSandstone, new[] { 0 })
            })
                foreach (Place place in All(kind))
                    foreach (int from in ground)
                    {
                        int row = kind == ChamberKind.IcicleHall ? place.Inside.Height + from : from;
                        for (int column = 0; column < place.Inside.Width; column++)
                            // The ground round a niche stays as it was.
                            if (!place.IsWay(column, row) && !place.Made.Plan.Reserved.Any(area => area.Width == 5 && area.Height == 4 && area.Contains(place.At(column, row))) && !InTheGround.Contains(place.BlockAt(column, row)))
                                Assert.AreEqual(block, place.BlockAt(column, row), $"{place.Of}: {column}, {row}, {place.Made.World[place.At(column, row)].Shape}");
                    }
        }

        [Test]
        public void StoresAndCellarsHoldTheirPots()
        {
            int crates = 0;
            foreach (Place place in All(ChamberKind.StoreHouse))
                foreach (Spot pot in place.All(FindKind.Pot))
                {
                    var under = place.Made.World[new Spot(pot.X, pot.Y - 1)];
                    if (under.Kind == BlockKind.HouseTimber && under.Shape == BlockShape.Full)
                        crates++;
                }
            Assert.Greater(crates, 200);
            foreach (Place place in All(ChamberKind.JarCellar))
                Assert.GreaterOrEqual(place.All(FindKind.Pot).Length, place.IsWide ? 9 : 6, place.Of);
            foreach (Place place in All(ChamberKind.Workshop))
                Assert.GreaterOrEqual(place.All(FindKind.ScrapHeap).Length, place.IsWide ? 3 : 1, place.Of);
        }

        [Test]
        public void PipeWorksHaveTheirMouthsOverTheDoors()
        {
            int whole = 0;
            foreach (Place place in All(ChamberKind.PipeWorks))
            {
                Spot[] mouths = place.Made.Plan.Finds.Where(find => find.Kind == FindKind.PipeMouth && place.Inside.Around(1, 0).Contains(find.Spot)).Select(find => find.Spot).ToArray();
                // A way down beside it may have taken a wall away. Then another chamber has them. In the doors there is no wall.
                if (!place.IsWay(-1, 4) && !place.IsWay(place.Inside.Width, 4))
                {
                    whole++;
                    Assert.AreEqual(3, mouths.Length, place.Of);
                }
                Assert.IsTrue(mouths.All(mouth => mouth.Y >= place.Inside.Y + 3), place.Of);
            }
            Assert.Greater(whole, 100);
        }

        [Test]
        public void TheWhitewoodHasFourToSixNichesWithAPotUnderClearIce()
        {
            var counts = new HashSet<int>();
            for (int seed = 1; seed <= Seeds; seed++)
            {
                int niches = 0;
                foreach (Place place in PlacesOf(seed).Where(place => Whitewood.Contains(place.Kind)))
                    foreach (int from in new[] { 3, place.Inside.Width - 6 })
                    {
                        if (place.BlockAt(from + 1, 0) != BlockKind.ClearIce)
                            continue;
                        niches++;
                        for (int column = from - 1; column <= from + 3; column++)
                            for (int row = 0; row >= -3; row--)
                            {
                                bool isHole = column >= from && column < from + 3 && row >= -2;
                                Assert.AreEqual(row == 0 && isHole, place.BlockAt(column, row) == BlockKind.ClearIce, $"{place.Of}: {column}, {row}");
                                Assert.AreEqual(row < 0 && isHole, place.BlockAt(column, row) == BlockKind.None, $"{place.Of}: {column}, {row}");
                                Assert.IsTrue(place.Made.Plan.Reserved.Any(area => area.Width == 5 && area.Height == 4 && area.Contains(place.At(column, row))), $"{place.Of}: {column}, {row}");
                            }
                        Assert.AreEqual(1, place.Made.Plan.Finds.Count(find => find.Kind == FindKind.Pot && find.Spot.Equals(place.At(from + 1, -2))), place.Of);
                    }
                // And one under the frozen fall.
                Assert.That(niches, Is.InRange(3, 5), $"seed {seed}");
                counts.Add(niches);
            }
            Assert.AreEqual(3, counts.Count);
        }

        [Test]
        public void KindsAreSavedAndAKindOfANewerGameIsDamage()
        {
            MadeWorld made = MeadowGroundTests.Make(1);
            var id = new Guid("5f0d5d0e-6a5e-4b59-8f43-8e7f2f1b7c11");
            var disk = new PretendDisk();
            new Saves(disk).Save(new SavedWorld(id, "Old Harbour", made), new DateTime(2026, 12, 25, 18, 0, 0, DateTimeKind.Utc));
            CollectionAssert.AreEqual(made.Plan.Chambers.Select(chamber => chamber.Kind), new Saves(disk).OpenWorld(id).It.Plan.Chambers.Select(chamber => chamber.Kind));

            byte[] file = disk.Files.Single(one => one.Value.Length == disk.Files.Max(other => other.Value.Length)).Value, kinds = made.Plan.Chambers.Select(chamber => (byte)chamber.Kind).ToArray();
            int at = Enumerable.Range(0, file.Length - kinds.Length).Single(i => file.AsSpan(i, kinds.Length).SequenceEqual(kinds));
            string name = disk.Files.Single(one => one.Value == file).Key;
            // Its last four bytes are the check number.
            byte[] With(byte kind)
            {
                byte[] open = file.Take(file.Length - 4).ToArray();
                open[at] = kind;
                return SavedBagTests.Closed(open);
            }
            disk.Files[name] = With(99);
            Assert.AreEqual(SaveRefusal.Damaged, Assert.Throws<SaveRefusedException>(() => new Saves(disk).OpenWorld(id)).Why);
            disk.Files[name] = With((byte)ChamberKind.Street);
            Assert.AreEqual(ChamberKind.Street, new Saves(disk).OpenWorld(id).It.Plan.Chambers[0].Kind);
        }
    }
}
