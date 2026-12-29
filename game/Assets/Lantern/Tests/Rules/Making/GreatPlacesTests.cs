using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>
    /// The five places that every larger World has once stand as docs/sandbox/ticket-great-places.md draws them, which is read
    /// here from the sheet itself.
    /// </summary>
    public sealed class GreatPlacesTests
    {
        private const int Seeds = 40;

        internal static readonly Dictionary<char, BlockKind> Letters = new Dictionary<char, BlockKind>
        {
            ['I'] = BlockKind.Ice, ['u'] = BlockKind.Sandstone, ['U'] = BlockKind.CutSandstone, ['-'] = BlockKind.Timber,
            ['#'] = BlockKind.Stone, ['w'] = BlockKind.HouseTimber, ['E'] = BlockKind.Frame, ['v'] = BlockKind.BrassOre
        };

        internal static readonly Dictionary<char, FindKind> Things = new Dictionary<char, FindKind>
            { ['p'] = FindKind.Pot, ['c'] = FindKind.Chest, ['H'] = FindKind.ScrapHeap, ['o'] = FindKind.Hook };

        // Its name on the sheet, for how many chambers it stands, and at which column of the drawing the first one begins.
        private static readonly (ChamberKind Kind, string Name, int Parts, int InsideFrom)[] Kinds =
        {
            (ChamberKind.IceHall, "hall", 1, 2), (ChamberKind.Tomb, "tomb", 1, 0), (ChamberKind.MineGallery, "mine", 2, 0),
            (ChamberKind.GreatCave, "cave", 4, 0), (ChamberKind.MotherLode, "lode", 1, 10)
        };

        internal sealed class Drawing
        {
            public string[] Rows;
            public int Low, Width;
            // Where one can stand, besides at its things.
            public (int I, int Row)[] Goals;
            public int High => Low + Rows.Length - 1;

            // The examples show ways that a World has elsewhere, or not at all.
            public char At(ChamberKind kind, int i, int row)
            {
                char letter = Rows[High - row][i];
                bool isLadder = (kind == ChamberKind.MineGallery || kind == ChamberKind.GreatCave) && i >= 19 && i <= 22;
                if (isLadder && row > High - 2)
                    return '#';
                bool isLanding = kind == ChamberKind.GreatCave && (row == 41 && i < 8 || row == 37 && i >= 82);
                return (isLadder || isLanding) && letter == '-' ? '.' : letter;
            }
        }

        private static readonly Dictionary<ChamberKind, Drawing> Drawings = Kinds.ToDictionary(kind => kind.Kind, kind => DrawingOf(kind.Name));

        internal static Drawing DrawingOf(string name)
        {
            Match match = Regex.Match(Sheets.Read("docs/sandbox/ticket-great-places.md"), $"```place name={name} w=(\\d+) low=(-?\\d+) ([^\r\n]*)\r?\n([^`]*)```");
            Assert.IsTrue(match.Success, name);
            string[] rows = match.Groups[4].Value.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            Match goals = Regex.Match(match.Groups[3].Value, "goals=(\\S+)");
            return new Drawing
            {
                // Over the frame of the lode is one row of the rock.
                Rows = name == "lode" ? rows.Skip(1).ToArray() : rows, Width = int.Parse(match.Groups[1].Value), Low = int.Parse(match.Groups[2].Value),
                Goals = goals.Success ? goals.Groups[1].Value.Split(';').Select(goal => goal.Split(',')).Select(goal => (int.Parse(goal[0]), int.Parse(goal[1]))).ToArray()
                    : new (int, int)[0]
            };
        }

        // One of them in one World. Columns from 0 and rows from 1, as on the sheet.
        private sealed class Place
        {
            public World World;
            public WorldPlan Plan;
            // From the lowest, the left one first.
            public Chamber[] Parts;
            public Drawing Drawn;
            public bool IsFlipped;
            public Chamber Chamber => Parts[0];
            public ChamberKind Kind => Chamber.Kind;
            public bool IsHall => Kind == ChamberKind.IceHall;
            public bool IsDeep => Kind > ChamberKind.Tomb;
            public int Left => Chamber.Inside.X - Kinds.Single(kind => kind.Kind == Kind).InsideFrom;
            public int Right => Left + Drawn.Width - 1;
            public int High => Drawn.High;
            public int Low => Drawn.Low;
            public Area Whole => new Area(Left, Chamber.Floor - 1 + Low, Drawn.Width, High - Low + 1);
            public Spot SpotOf(int i, int row) => new Spot(Left + (IsFlipped ? Drawn.Width - 1 - i : i), Chamber.Floor - 1 + row);
            public bool IsWay(Spot spot) => Plan.Ways.Any(way => way.Space.Contains(spot));
            public bool IsWay(int i, int row) => IsWay(SpotOf(i, row));
            public string Of => $"seed {Plan.Seed}: {Kind} at {Chamber.Inside}" + (IsFlipped ? ", flipped" : "");

            public char At(int i, int row) => IsOnALanding(SpotOf(i, row)) ? '-' : Drawn.At(Kind, i, row);

            // 8 wide in the Great Cave, under what the chamber beside its upper half stands on. None at the World's edge.
            private bool IsOnALanding(Spot spot) => Kind == ChamberKind.GreatCave
                && (spot.X < Left + 8 && spot.Y == LeftFloor - 1 || spot.X > Right - 8 && spot.Y == RightFloor - 1);

            private int LeftFloor => leftFloor ??= Chamber.Slot > 0 ? Beside(Chamber.Slot - 1).Floor : 0;
            private int RightFloor => rightFloor ??= Chamber.Slot < 14 ? Beside(Chamber.Slot + 2).Floor : 0;
            private int? leftFloor, rightFloor;

            public Chamber Beside(int slot, int row = 1) => ChamberAt(Plan, slot, row);

            public IEnumerable<(char Letter, Spot Spot)> All => Enumerable.Range(Low, High - Low + 1).SelectMany(row => Enumerable.Range(0, Drawn.Width)
                .Select(i => (At(i, row), SpotOf(i, row))));

            // Whether what is drawn in it is where this way round has it.
            public bool Fits => All.All(cell => (!Things.TryGetValue(cell.Letter, out FindKind kind) || Plan.Finds.Any(find => find.Kind == kind && find.Spot == cell.Spot))
                && (cell.Letter != 'v' || World[cell.Spot].Kind == BlockKind.BrassOre));
        }

        private static readonly int[] Floors = { 48, 84, 120, 156 };

        private static Chamber ChamberAt(WorldPlan plan, int slot, int row) =>
            plan.Chambers.Single(chamber => chamber.Slot == slot && Floors.Count(floor => floor <= chamber.Floor) - 1 == row);

        // All as if none was flipped.
        private static IEnumerable<Place> PlacesIn(World world, WorldPlan plan)
        {
            foreach ((ChamberKind kind, string _, int _, int _) in Kinds)
            {
                Chamber[] parts = plan.Chambers.Where(chamber => chamber.Kind == kind).ToArray();
                if (parts.Length > 0)
                    yield return new Place { World = world, Plan = plan, Parts = parts, Drawn = Drawings[kind] };
            }
        }

        /// <summary>All that the great places take, wall and roof with them. The other tests leave it to these.</summary>
        internal static Area[] WholesOf(World world, WorldPlan plan) => PlacesIn(world, plan).Select(place => place.Whole).ToArray();

        private static List<Place> places;

        // Made once for all the tests.
        private static List<Place> Places
        {
            get
            {
                if (places != null)
                    return places;
                var all = Enumerable.Range(1, Seeds).Select(MeadowGroundTests.Make).SelectMany(made => PlacesIn(made.World, made.Plan)).ToList();
                foreach (Place place in all)
                    place.IsFlipped = !place.Fits;
                return places = all;
            }
        }

        private static IEnumerable<Place> Upper => Places.Where(place => !place.IsDeep);
        private static Place[] OfKind(ChamberKind kind) => Places.Where(place => place.Kind == kind).ToArray();

        [Test]
        public void EachWorldHasOneOfEach()
        {
            for (int seed = 1; seed <= Seeds; seed++)
            {
                WorldPlan plan = MeadowGroundTests.Make(seed).Plan;
                foreach ((ChamberKind kind, string _, int parts, int _) in Kinds)
                    Assert.AreEqual(parts, plan.Chambers.Count(chamber => chamber.Kind == kind), $"seed {seed}: {kind}");
            }
        }

        [Test]
        public void TheHallIsInTheWhitewoodAndTheTombInTheDunes()
        {
            for (int seed = 1; seed <= Seeds; seed++)
            {
                WorldPlan plan = MeadowGroundTests.Make(seed).Plan;
                Place[] both = Upper.Where(place => place.Plan == plan).ToArray();
                Assert.AreEqual(2, both.Length, $"seed {seed}");
                bool isWhitewoodEast = SideLayout.Draw(plan.Seed, plan.Attempt).Single(side => side.IsEast).Land == SideLand.Whitewood;
                foreach (Place place in both)
                {
                    int slot = place.Chamber.Slot;
                    bool isEast = place.IsHall == isWhitewoodEast;
                    Assert.That(slot, isEast ? Is.InRange(12, place.IsHall ? 14 : 15) : Is.InRange(place.IsHall ? 1 : 0, 3), place.Of);
                    Assert.IsFalse(plan.Entrances.Any(entrance => (entrance.X - 16) / 48 == slot), $"{place.Of}: a way down comes there");
                    Assert.GreaterOrEqual(place.Left, 16 + 48 * slot + 3, place.Of);
                    Assert.LessOrEqual(place.Left + 39, 63 + 48 * slot - 3, place.Of);
                    Assert.AreEqual(place.IsHall ? (36, 10) : (40, 3), (place.Chamber.Inside.Width, place.Chamber.Inside.Height), place.Of);
                    Assert.AreEqual(place.IsHall ? 4 : 2, place.Chamber.Ledges.Count, place.Of);
                    Assert.That(place.Chamber.Floor, Is.InRange(156, place.IsHall ? 165 : 161), place.Of);
                }
            }
        }

        [Test]
        public void TheSeedDrawsWhereTheHallAndTheTombAreAndWhichWayRound()
        {
            foreach (var kind in Upper.GroupBy(place => place.IsHall))
            {
                Assert.AreEqual(2, kind.Select(place => place.IsFlipped).Distinct().Count());
                Assert.AreEqual(3, kind.Select(place => (place.Left - 16) % 48).Distinct().Count());
                Assert.GreaterOrEqual(kind.Select(place => place.Chamber.Slot).Distinct().Count(), 5);
                Assert.GreaterOrEqual(kind.Select(place => place.Chamber.Floor).Distinct().Count(), kind.Key ? 8 : 5);
            }
        }

        [Test]
        public void EveryBlockIsAsDrawnButForTheWaysIntoIt()
        {
            foreach (Place place in Places)
            {
                WallKind own = place.IsDeep ? WallKind.Stone : place.IsHall ? WallKind.FrozenSoil : WallKind.Sandstone;
                Way[] ways = place.Plan.Ways.ToArray();
                foreach ((char letter, Spot spot) in place.All)
                {
                    if (ways.Any(way => way.Space.Contains(spot)))
                        continue;
                    Block block = place.World[spot];
                    BlockKind wanted = Letters.TryGetValue(letter, out BlockKind kind) ? kind : BlockKind.None;
                    if (block.Kind != wanted || (block.Shape == BlockShape.Platform) != (letter == '-'))
                        Assert.Fail($"{place.Of}: {block.Kind}, {block.Shape} at {spot}, drawn as {letter}");
                    if (block.Wall != own)
                        Assert.Fail($"{place.Of}: {block.Wall} behind {spot}");
                }
            }
        }

        // Only at the doors, or through the middle of the floor.
        [Test]
        public void NoWayCutsIntoTheHallOrTheTombAnywhereElse()
        {
            int fromUnder = 0;
            foreach (Place place in Upper)
            {
                int middle = place.Chamber.Middle;
                foreach (Way way in place.Plan.Ways)
                    for (int x = Math.Max(way.Space.X, place.Left); x <= Math.Min(way.Space.Right, place.Left + 39); x++)
                        for (int y = Math.Max(way.Space.Y, place.Chamber.Floor - 2); y <= Math.Min(way.Space.Top, place.Chamber.Floor + place.High - 1); y++)
                        {
                            bool isDoor = place.IsHall && y >= place.Chamber.Floor && y < place.Chamber.Floor + 3 && (x < place.Left + 2 || x > place.Left + 37);
                            bool isUnder = way.IsShaft && y < place.Chamber.Floor && x >= middle - 1 && x <= middle + 2;
                            fromUnder += isUnder ? 1 : 0;
                            Assert.IsTrue(isDoor || isUnder, $"{place.Of}: {way.Space}");
                        }
            }
            Assert.Greater(fromUnder, 0);
        }

        [Test]
        public void WhatIsDrawnInItIsThereAndNothingElse()
        {
            foreach (Place place in Places)
            {
                (FindKind, Spot)[] drawn = place.All.Where(cell => Things.ContainsKey(cell.Letter)).Select(cell => (Things[cell.Letter], cell.Spot)).ToArray();
                Assert.AreEqual(place.Kind switch { ChamberKind.MineGallery => 2 + 2 + 2, ChamberKind.GreatCave => 8 + 11, ChamberKind.MotherLode => 0, _ => 1 + 2 }, drawn.Length, place.Of);
                (FindKind, Spot)[] there = place.Plan.Finds.Where(find => place.Whole.Contains(find.Spot)).Select(find => (find.Kind, find.Spot))
                    // A pot may stand in a door, as in every way.
                    .Where(find => drawn.Contains(find) || find.Item1 != FindKind.Pot || !place.IsWay(find.Item2)).ToArray();
                CollectionAssert.AreEquivalent(drawn, there, place.Of);
            }
        }

        [Test]
        public void OneWalksToAllThatIsInItAndHomeWithoutDigging()
        {
            foreach (var ofOneWorld in Places.GroupBy(place => (place.World, place.Plan)))
            {
                WorldPlan plan = ofOneWorld.Key.Plan;
                Walk walk = new Walker(ofOneWorld.Key.World, plan.Finds).From(plan.Start, digs: false);
                foreach (Place place in ofOneWorld)
                {
                    foreach ((char letter, Spot spot) in place.All)
                        if (Things.ContainsKey(letter) && letter != 'o')
                            Assert.IsTrue(walk.ReachesAndReturns(spot), $"{place.Of}: to {letter} at {spot}");
                    foreach ((int i, int row) in place.Drawn.Goals)
                        Assert.IsTrue(walk.ReachesAndReturns(place.SpotOf(i, row)), $"{place.Of}: to {i}, {row}");
                    // Through it from one end to the other.
                    if (place.Kind != ChamberKind.MotherLode)
                        foreach (int x in new[] { place.Left, place.Right })
                            Assert.IsTrue(walk.ReachesAndReturns(new Spot(x, place.Chamber.Floor)), $"{place.Of}: at column {x}");
                }
            }
        }

        // ---- The Great Cave

        private static bool IsLamplighters(Chamber chamber) => chamber.IsSmallRoom && !chamber.IsUpper;

        [Test]
        public void TheGreatCaveIsUnderASideLandAndTakesFourChambers()
        {
            Place[] caves = OfKind(ChamberKind.GreatCave);
            foreach (Place cave in caves)
            {
                int slot = cave.Chamber.Slot;
                CollectionAssert.Contains(new[] { 0, 1, 2, 12, 13, 14 }, slot, cave.Of);
                Assert.AreEqual((16 + 48 * slot + 3, 46, 90, 58), (cave.Whole.X, cave.Whole.Y, cave.Whole.Width, cave.Whole.Height), cave.Of);
                CollectionAssert.AreEqual(new[] { (slot, 0), (slot + 1, 0), (slot, 1), (slot + 1, 1) },
                    cave.Parts.Select(part => (part.Slot, part.Floor < 84 ? 0 : 1)), cave.Of);
                // A way from above comes down at the same columns either way round.
                CollectionAssert.AreEqual(new[] { 20, 68, 20, 68 }, cave.Parts.Select(part => part.Middle - cave.Left), cave.Of);
                Assert.IsFalse(cave.Plan.Chambers.Any(chamber => IsLamplighters(chamber) && (chamber.Slot == slot || chamber.Slot == slot + 1)), cave.Of);
            }
            Assert.AreEqual(6, caves.Select(cave => cave.Chamber.Slot).Distinct().Count());
            Assert.AreEqual(2, caves.Select(cave => cave.IsFlipped).Distinct().Count());
        }

        [Test]
        public void EachWayIntoTheGreatCaveEndsOnSomething()
        {
            int ladders = 0, bySides = 0;
            foreach (Place cave in OfKind(ChamberKind.GreatCave))
            {
                Way[] ways = cave.Plan.Ways.Where(way => way.Space.ColumnsFrom(cave.Whole) < 0 && way.Space.Y <= cave.Whole.Top && way.Space.Top >= cave.Whole.Y).ToArray();
                foreach (Way way in ways)
                {
                    // From above, down to its floor, in the middle of one of its halves.
                    string of = $"{cave.Of}: {way.Space}";
                    Assert.IsTrue(way.IsShaft, of);
                    CollectionAssert.Contains(new[] { 19, 67 }, way.Space.X - cave.Left, of);
                    Assert.AreEqual((48, 114), (way.Space.Y, way.Space.Top), of);
                    ladders++;
                }
                // From the sides, at the floor of the chamber beside it.
                foreach (bool isRight in new[] { false, true })
                    for (int row = 0; row <= 1; row++)
                    {
                        int slot = isRight ? cave.Chamber.Slot + 2 : cave.Chamber.Slot - 1, beside = isRight ? cave.Right + 1 : cave.Left - 1;
                        if (slot < 0 || slot > 15)
                            continue;
                        int floor = row == 0 ? 48 : cave.Beside(slot).Floor;
                        Assert.IsTrue(cave.Plan.Ways.Any(way => !way.IsShaft && way.Space.Y == floor && way.Space.HasColumn(beside)), $"{cave.Of}: {isRight}, {row}");
                        Assert.IsTrue(Walker.IsStanding(cave.World, new Spot(isRight ? cave.Right : cave.Left, floor)), $"{cave.Of}: {isRight}, {row}");
                        bySides += row;
                    }
            }
            Assert.Greater(ladders, 10);
            Assert.Greater(bySides, Seeds);
        }

        // Both stairs begin with a ledge 3 rows over the floor. The islands are for who falls off the hooks: no walker comes there.
        [TestCase(2, 4, true)]
        [TestCase(87, 4, true)]
        [TestCase(40, 41, false)]
        [TestCase(52, 31, false)]
        public void AStoneOnALedgeOfTheGreatCaveFailsC16OnlyOnItsStairs(int column, int row, bool fails)
        {
            // Never one that another test looks at: it is broken.
            MadeWorld made = WorldMaker.Make(1, WorldRecipe.Larger);
            Spot spot = OfKind(ChamberKind.GreatCave)[0].SpotOf(column, row);
            Assert.IsTrue(Walker.IsStanding(made.World, spot));
            made.World[spot] = new Block(BlockKind.Stone);
            Assert.AreEqual(fails, WorldCheck.Failures(made.World, made.Plan, WorldRecipe.Larger).Any(line => line.StartsWith("C16:", StringComparison.Ordinal)));
        }

        // ---- The Old Mine

        // The one shaft from its floor to a chamber of the next row.
        private static Way LiftOf(Place mine) => mine.Plan.Ways.Single(way =>
            way.IsShaft && way.Space.Y == mine.Chamber.Floor && way.Space.Top >= 83 && mine.Whole.HasColumn(way.Space.X));

        [Test]
        public void TheOldMineTakesTwoChambersSideBySide()
        {
            Place[] mines = OfKind(ChamberKind.MineGallery);
            foreach (Place mine in mines)
            {
                int slot = mine.Chamber.Slot;
                Assert.AreEqual(16 + 48 * slot + 3, mine.Left, mine.Of);
                CollectionAssert.AreEqual(new[] { slot, slot + 1 }, mine.Parts.Select(part => part.Slot), mine.Of);
                CollectionAssert.AreEqual(new[] { 20, 68 }, mine.Parts.Select(part => part.Middle - mine.Left), mine.Of);
                Assert.IsTrue(mine.Parts.All(part => part.Inside.Height == 8 && part.Floor == mine.Chamber.Floor), mine.Of);
                Assert.That(mine.Chamber.Floor, Is.InRange(48, 61), mine.Of);
            }
            Assert.Greater(mines.Select(mine => mine.Chamber.Slot).Distinct().Count(), 8);
            Assert.Greater(mines.Select(mine => mine.Chamber.Floor).Distinct().Count(), 8);
            Assert.AreEqual(2, mines.Select(mine => mine.IsFlipped).Distinct().Count());
        }

        [Test]
        public void ItsLiftGoesStraightUpAndThroughNothingThatIsDrawn()
        {
            Place[] mines = OfKind(ChamberKind.MineGallery);
            foreach (Place mine in mines)
            {
                Way lift = LiftOf(mine);
                int slot = (lift.Space.X - 16) / 48;
                Chamber over = mine.Beside(slot);
                Assert.IsFalse(over.IsSmallRoom, mine.Of);
                Assert.AreEqual((over.Middle - 1, over.Floor - 1, 4), (lift.Space.X, lift.Space.Top, lift.Space.Width), mine.Of);
                Assert.IsFalse(mine.All.Any(cell => "wopH".Contains(cell.Letter) && lift.Space.Contains(cell.Spot)), mine.Of);
                Assert.IsFalse(mine.Plan.Ways.Any(way => !way.IsShaft && way.Space.Y == 79 && (way.Space.X - 16) / 48 == slot), $"{mine.Of}: no crossing besides the lift");
            }
            Assert.AreEqual(2, mines.Select(mine => (LiftOf(mine).Space.X - 16) / 48 - mine.Chamber.Slot).Distinct().Count());
            Assert.IsTrue(mines.Any(mine => (LiftOf(mine).Space.X - 16) / 48 > mine.Chamber.Slot && MayHaveItsLiftOnTheLeft(mine)),
                "on the right, though the left half could have it as well");
        }

        // The mine as it stands, whichever way round that is.
        private static bool MayHaveItsLiftOnTheLeft(Place mine)
        {
            Chamber over = mine.Beside(mine.Chamber.Slot);
            return !over.IsSmallRoom && !mine.All.Any(cell => "wopH".Contains(cell.Letter) && cell.Spot.X >= over.Middle - 1 && cell.Spot.X <= over.Middle + 2);
        }

        // Only at its two ends, in the middles of its halves, by the lift, and down to the Mother Lode.
        [Test]
        public void NoOtherWayCutsIntoTheOldMine()
        {
            int crossings = 0;
            foreach (Place mine in OfKind(ChamberKind.MineGallery))
                foreach (Way way in mine.Plan.Ways.Where(way => way.Space.ColumnsFrom(mine.Whole) < 0 && way.Space.Y <= mine.Whole.Top && way.Space.Top >= mine.Whole.Y))
                {
                    bool isMiddle = way.Space.X == mine.Left + 19 || way.Space.X == mine.Left + 67;
                    Assert.IsTrue(way.IsShaft && (isMiddle || way.Space.Equals(LiftOf(mine).Space)), $"{mine.Of}: {way.Space}");
                    crossings += isMiddle && way.Space.Y == mine.Chamber.Floor ? 1 : 0;
                }
            Assert.Greater(crossings, 5);
        }

        // ---- The Mother Lode

        [Test]
        public void TheMotherLodeIsUnderTheMiddleOfAChamberOfTheLowestRow()
        {
            Place[] lodes = OfKind(ChamberKind.MotherLode);
            foreach (Place lode in lodes)
            {
                Chamber over = lode.Beside(lode.Chamber.Slot, 0);
                Assert.IsFalse(over.IsSmallRoom || over.Kind == ChamberKind.GreatCave, lode.Of);
                Assert.AreNotEqual((LiftOf(OfKind(ChamberKind.MineGallery).Single(mine => mine.Plan == lode.Plan)).Space.X - 16) / 48, over.Slot, $"{lode.Of}: under the lift");
                Assert.AreEqual((8, 31), (lode.Whole.Y, lode.Whole.Top), lode.Of);
                // The one door is its shaft.
                Way shaft = lode.Plan.Ways.Single(way => way.Space.Y <= lode.Whole.Top);
                Assert.IsTrue(shaft.IsShaft, lode.Of);
                Assert.AreEqual((over.Middle - 1, 15, over.Floor - 1), (shaft.Space.X, shaft.Space.Y, shaft.Space.Top), lode.Of);
                Assert.AreEqual(lode.IsFlipped ? 24 : 12, shaft.Space.X - lode.Left, lode.Of);
                Assert.AreEqual(24, lode.All.Count(cell => cell.Letter == 'v'), lode.Of);
            }
            Assert.Greater(lodes.Select(lode => lode.Chamber.Slot).Distinct().Count(), 8);
            Assert.IsTrue(lodes.Any(lode => lode.Beside(lode.Chamber.Slot, 0).Kind == ChamberKind.MineGallery), "the mine's other half may have it");
            Assert.AreEqual(2, lodes.Select(lode => lode.IsFlipped).Distinct().Count());
        }

        // Rare: without the rule it is one World in the first 76. MeadowGroundTests keeps a hundred.
        [Test]
        public void TheMotherLodeIsNeverUnderTheLamplightersRoom()
        {
            for (int seed = 1; seed <= 100; seed++)
            {
                WorldPlan plan = MeadowGroundTests.Make(seed).Plan;
                int slot = plan.Chambers.Single(chamber => chamber.Kind == ChamberKind.MotherLode).Slot;
                Assert.IsFalse(ChamberAt(plan, slot, 0).IsSmallRoom, $"seed {seed}");
            }
        }

        [Test]
        public void ItsBrassComesOnTopOfTheWorlds()
        {
            MadeWorld made = MeadowGroundTests.Make(1);
            Area lode = OfKind(ChamberKind.MotherLode)[0].Whole;
            int elsewhere = 0;
            for (int x = 0; x < 800; x++)
                for (int y = 0; y < 240; y++)
                    elsewhere += made.World[new Spot(x, y)].Kind == BlockKind.BrassOre && !lode.Contains(new Spot(x, y)) ? 1 : 0;
            WorldRecipe exact = WorldRecipe.Larger;
            exact.Brass = new Amount(elsewhere, elsewhere);
            CollectionAssert.IsEmpty(WorldCheck.Failures(made.World, made.Plan, exact));
        }

        [Test]
        public void OnlyItsWallIsAFrame()
        {
            // Never one that another test looks at: it is broken.
            MadeWorld made = WorldMaker.Make(1, WorldRecipe.Larger);
            made.World[OfKind(ChamberKind.MotherLode)[0].SpotOf(20, -1)] = new Block(BlockKind.Frame);
            Assert.IsTrue(WorldCheck.Failures(made.World, made.Plan, WorldRecipe.Larger).Any(line => line.StartsWith("C01:", StringComparison.Ordinal)));
        }

        // ---- The check

        private static string[] Failures(MadeWorld made) => WorldCheck.Failures(made.World, made.Plan, WorldRecipe.Larger)
            .Where(line => line.StartsWith("C67:", StringComparison.Ordinal)).ToArray();

        [TestCase(ChamberKind.IceHall)]
        [TestCase(ChamberKind.Tomb)]
        [TestCase(ChamberKind.MineGallery)]
        [TestCase(ChamberKind.GreatCave)]
        [TestCase(ChamberKind.MotherLode)]
        public void AGreatPlaceThatIsNotAsDrawnFailsC67(ChamberKind kind)
        {
            // Never one that another test looks at: it is broken.
            MadeWorld made = WorldMaker.Make(1, WorldRecipe.Larger);
            List<Chamber> chambers = made.Plan.Chambers;
            Place drawn = Places.Single(place => place.Plan.Seed == 1 && place.Kind == kind);
            CollectionAssert.IsEmpty(Failures(made));

            void Try(Action breaks, Action mends, string what)
            {
                breaks();
                Assert.AreEqual(1, Failures(made).Length, what);
                mends();
            }
            void TryBlock(Spot spot, Block instead, string what)
            {
                Block old = made.World[spot];
                Try(() => made.World[spot] = instead, () => made.World[spot] = old, what);
            }

            // The first that no way goes through.
            Spot First(Func<char, bool> is_) => drawn.All.First(cell => is_(cell.Letter) && !drawn.IsWay(cell.Spot)).Spot;
            TryBlock(drawn.All.Last(cell => cell.Letter != '-' && !drawn.IsWay(cell.Spot)).Spot, new Block(BlockKind.Timber), "timber in the roof");
            TryBlock(First(letter => letter == '.'), new Block(BlockKind.Ice), "a Block in its air");
            if (kind != ChamberKind.MotherLode)
            {
                TryBlock(First(letter => letter == '-'), default, "a gap in a ledge");
                TryBlock(First(letter => letter == '-'), new Block(BlockKind.Timber), "timber for a ledge");
                Spot thing = First(Things.ContainsKey);
                Find find = made.Plan.Finds.Single(one => one.Spot == thing);
                Try(() => made.Plan.Finds.Remove(find), () => made.Plan.Finds.Add(find), "something is not there");
            }

            Chamber last = chambers.Last(chamber => chamber.Kind == kind);
            int at = chambers.IndexOf(last);
            Try(() => chambers.RemoveAt(at), () => chambers.Insert(at, last), "one too few");
            Try(() => chambers.Add(last), () => chambers.RemoveAt(chambers.Count - 1), "one too many");
            CollectionAssert.IsEmpty(Failures(made), "all of it is mended");
        }
    }
}
