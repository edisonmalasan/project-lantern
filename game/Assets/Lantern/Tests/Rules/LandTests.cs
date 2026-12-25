using System;
using System.Diagnostics;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>
    /// Which land a place is: docs/sandbox/lands.md. The lands of the sheet do not exist yet, so here is a table of the
    /// tests' own in which Blocks of today stand for theirs.
    /// </summary>
    public sealed class LandTests
    {
        private const LandKind Lampcaps = (LandKind)101, Nest = (LandKind)102, Bones = (LandKind)103, Whitewood = (LandKind)104, Dunes = (LandKind)105;
        private const LandKind Meadow = LandKind.LongMeadow, Caverns = LandKind.Caverns, City = LandKind.SunkCity, Sky = LandKind.OpenSky;
        private const BlockKind LampcapSoil = BlockKind.BrassOre, Wax = BlockKind.Glass, Snow = BlockKind.Silt, Ice = BlockKind.ColdIronOre,
            Sand = BlockKind.Rubble, MeadowSoil = BlockKind.HardStone;

        private static readonly LandTable Table = new LandTable(
            new Land(Nest, LandLine.Small, 100, new[] { Wax }),
            new Land(Bones, LandLine.Small, 6, things: new[] { ObjectKind.Chair }),
            new Land(Lampcaps, LandLine.Small, 90, new[] { LampcapSoil }),
            new Land(Whitewood, LandLine.Large, 300, new[] { Snow, Ice }),
            new Land(Dunes, LandLine.Large, 300, new[] { Sand }),
            new Land(Meadow, LandLine.Meadow, 200, new[] { MeadowSoil }),
            new Land(Caverns), new Land(City), new Land(Sky));

        private const int Lowest = 80;
        private static readonly Spot Surface = new Spot(100, Lowest), Below = new Spot(100, 40);
        // The middle of the window of everybody who is higher than this.
        private static readonly Spot UpThere = new Spot(100, Lowest + LandTable.HighestMiddle);

        private World world;
        private WorldObjects objects;
        private int next;

        [SetUp]
        public void AnEmptyWorld()
        {
            world = new World(200, 180) { LowestGround = Lowest };
            objects = new WorldObjects(world);
            next = 0;
        }

        /// <summary>Puts so many into the window round a Spot on or under the ground, row by row from below.</summary>
        private void Put(int count, Block block, Spot around)
        {
            for (; count > 0; count--, next++)
                world[new Spot(around.X - 24 + next % 49, around.Y - 16 + next / 49)] = block;
        }

        private void Put(int count, BlockKind kind, Spot? around = null) => Put(count, new Block(kind), around ?? Surface);

        private LandHere At(Spot spot) => Table.At(world, objects, spot);

        private static void Is(LandKind land, LandHere here, string what = null) => Assert.AreEqual(new LandHere(land), here, what);

        // ---- The numbers of the sheet

        private static string Sheet() => Sheets.Read("docs/sandbox/lands.md");

        [Test]
        public void TheNumbersAreTheSheets()
        {
            string sheet = Sheet();
            StringAssert.Contains($"The window is **{2 * LandTable.Across + 1} wide and {2 * LandTable.Up + 1} high**", sheet);
            StringAssert.Contains($"never higher than {LandTable.HighestMiddle} rows above the lowest dry ground", sheet);
            StringAssert.Contains($"{LandTable.SkyFrom} rows or more above the lowest dry ground: open sky", sheet);
            StringAssert.Contains($"| {LandTable.EvilNeeded} Blocks with [its mark]", sheet);
            StringAssert.Contains("| Long Meadow, below ground | meadow soil | 200 |", sheet);
            StringAssert.Contains("| Whitewood | snow, ice, frozen soil | 300 |", sheet);
            StringAssert.Contains("| Singing Dunes | sand, raw sandstone, packed sand | 300 |", sheet);
        }

        [Test]
        public void TheNumbersOfTheLandsNeverChange()
        {
            Assert.AreEqual(new[] { "None=0", "Caverns=1", "LongMeadow=2", "SunkCity=3", "OpenSky=4", "Whitewood=5", "SingingDunes=6" },
                Enum.GetValues(typeof(LandKind)).Cast<LandKind>().Select(kind => $"{kind}={(int)kind}").ToArray());
        }

        [Test]
        public void EveryLandHasItsLineInTheRealTable()
        {
            foreach (LandKind kind in Enum.GetValues(typeof(LandKind)))
                Assert.AreEqual(kind != LandKind.None, LandTable.Real.Has(kind), kind.ToString());
        }

        // ---- What the World maker asks: is it that land, and with a tenth more than it needs?

        private bool Holds(Spot spot, LandKind kind, int count)
        {
            bool holds = Table.Holds(world, objects, spot, kind, out int counted);
            Assert.AreEqual(count, counted);
            return holds;
        }

        [Test]
        public void ALandHoldsWithATenthMoreThanItNeeds()
        {
            Put(329, Snow);
            Is(Whitewood, At(Surface));
            Assert.IsFalse(Holds(Surface, Whitewood, 329));
            Put(1, Ice);
            Assert.IsTrue(Holds(Surface, Whitewood, 330));
            Assert.IsFalse(Holds(Surface, Dunes, 0));
        }

        [Test]
        public void TheMeadowHoldsOnTheSurfaceWithoutItsSoilAndBelowWithIt()
        {
            Assert.IsTrue(Holds(Surface, Meadow, 0));
            Put(219, MeadowSoil, Below);
            Is(Meadow, At(Below));
            Assert.IsFalse(Holds(Below, Meadow, 219));
            Put(1, MeadowSoil, Below);
            Assert.IsTrue(Holds(Below, Meadow, 220));
        }

        [Test]
        public void ALandDoesNotHoldWhereAnotherWins()
        {
            Put(220, MeadowSoil, Below);
            Put(300, Snow, Below);
            Is(Whitewood, At(Below));
            Assert.IsFalse(Holds(Below, Meadow, 220));
        }

        [TestCase(23, true)]
        [TestCase(24, false)]
        [TestCase(175, false)]
        [TestCase(176, true)]
        public void AtTheEndsOfTheWorldJustEnoughWillDo(int x, bool holds)
        {
            int from = x < 100 ? 0 : 153;
            for (int i = 0; i < 300; i++)
                world[new Spot(from + i % 47, Lowest - 16 + i / 47)] = new Block(Snow);
            Assert.AreEqual(holds, Holds(new Spot(x, Lowest), Whitewood, 300));
        }

        [Test]
        public void OnlyWhatALandHasCountsForOne()
        {
            Assert.IsTrue(Table.CountsForALand(Snow));
            Assert.IsTrue(Table.CountsForALand(MeadowSoil));
            Assert.IsFalse(Table.CountsForALand(BlockKind.Stone));
            Assert.IsFalse(Table.CountsForALand(BlockKind.None));
        }

        // ---- The test cases of the sheet

        [Test]
        public void ThreeHundredSnowMakeAWhitewoodAndOneLessDoesNot()
        {
            Put(299, Snow);
            Is(Meadow, At(Surface));

            Put(1, Ice);
            Is(Whitewood, At(Surface), "both of its Blocks count");
        }

        [Test]
        public void OfTwoLandsTheOneWithTheLargerShareWinsAndOfEqualOnesTheFirst()
        {
            Put(300, Snow);
            Put(300, Sand);
            Is(Whitewood, At(Surface));
            Put(1, Sand);
            Is(Dunes, At(Surface));
        }

        [Test]
        public void TheShareCountsAndNotTheNumber()
        {
            Put(100, LampcapSoil);
            Put(110, Wax);
            Is(Lampcaps, At(Surface), "100 of 90 is more than 110 of 100");
            Put(2, Wax);
            Is(Nest, At(Surface), "112 of 100 is more than 100 of 90");
        }

        [Test]
        public void ASmallLandGoesBeforeALargeOneWithMore()
        {
            Put(400, Snow);
            Put(89, LampcapSoil);
            Is(Whitewood, At(Surface));
            Put(1, LampcapSoil);
            Is(Lampcaps, At(Surface));
        }

        [Test]
        public void AHouseOfStoneAndTimberLeavesTheMeadowAMeadow()
        {
            Put(600, BlockKind.Stone);
            Put(600, BlockKind.Timber);
            Is(Meadow, At(Surface));
        }

        [Test]
        public void UnderTheGroundTheMeadowNeedsItsSoil()
        {
            Put(199, MeadowSoil, Below);
            Is(Caverns, At(Below));
            Put(1, MeadowSoil, Below);
            Is(Meadow, At(Below));
        }

        [Test]
        public void TheSurfaceBeginsAtTheLowestGround()
        {
            Is(Meadow, At(Surface));
            Is(Caverns, At(new Spot(100, Lowest - 1)));
        }

        // ---- What counts

        [Test]
        public void ABlockCountsPlacedSwitchedOffSickOrCutAndAPlatformNever()
        {
            void Counts(bool counts, string what, Block block)
            {
                AnEmptyWorld();
                Put(299, Snow);
                Put(1, block, Surface);
                Is(counts ? Whitewood : Meadow, At(Surface), what);
            }
            Counts(true, "placed", default(Block).Placed(Snow));
            Counts(true, "switched off", new Block(Snow).Switched(true));
            Counts(true, "sick", Marked(Snow, Sickness.Hush));
            Counts(true, "a slope", new Block(Snow, BlockShape.RisesRight));
            Counts(false, "a platform", new Block(Snow, BlockShape.Platform));
            Counts(false, "a back wall", new Block(BlockKind.None, wall: WallKind.Stone));
        }

        [Test]
        public void ThingsCountOnceEachWhereTheyStand()
        {
            for (int i = 0; i < 5; i++)
                objects.Put(new WorldObject(ObjectKind.Chair, new Spot(90 + i, Lowest)));
            Is(Meadow, At(Surface));
            objects.Put(new WorldObject(ObjectKind.Table, new Spot(110, Lowest)));
            Is(Meadow, At(Surface), "a table is no memorial");
            objects.Put(new WorldObject(ObjectKind.Chair, new Spot(124, Lowest)));
            Is(Bones, At(Surface));
        }

        [Test]
        public void AWideThingIsOneThing()
        {
            var tables = new LandTable(new Land(Bones, LandLine.Small, 2, things: new[] { ObjectKind.Table }));
            objects.Put(new WorldObject(ObjectKind.Table, new Spot(100, Lowest)));
            Is(Meadow, tables.At(world, objects, Surface));
            objects.Put(new WorldObject(ObjectKind.Table, new Spot(105, Lowest)));
            Is(Bones, tables.At(world, objects, Surface));
        }

        [TestCase(76, 40, true)]
        [TestCase(75, 40, false)]
        [TestCase(124, 40, true)]
        [TestCase(125, 40, false)]
        [TestCase(100, 24, true)]
        [TestCase(100, 23, false)]
        [TestCase(100, 56, true)]
        [TestCase(100, 57, false)]
        public void TheWindowEndsThere(int x, int y, bool counts)
        {
            next = 49;
            Put(299, Snow, Below);
            world[new Spot(x, y)] = new Block(Snow);
            Is(counts ? Whitewood : Caverns, At(Below));
        }

        [Test]
        public void WhatIsOutsideTheWorldCountsNothing()
        {
            var edge = new LandTable(new Land(Whitewood, LandLine.Large, 1, new[] { BlockKind.Frame }));
            foreach (Spot corner in new[] { new Spot(0, 0), new Spot(199, 0), new Spot(0, 179), new Spot(199, 179) })
            {
                world.LowestGround = Math.Max(corner.Y, 1);
                Is(corner.Y == 0 ? Caverns : Meadow, edge.At(world, objects, corner), corner.ToString());
            }
        }

        // ---- High up

        [Test]
        public void OnATreeTheGroundUnderItCounts()
        {
            Put(300, Snow, UpThere);
            Is(Whitewood, At(new Spot(100, Lowest + 30)));
        }

        [Test]
        public void TheMiddleOfTheWindowIsNeverHigherThanThreeRowsOverTheGround()
        {
            // The lowest row of the window is then 83 - 16.
            for (int y = 67; y < 74; y++)
                for (int x = 76; x <= 124; x++)
                    world[new Spot(x, y)] = new Block(Snow);
            foreach (int high in new[] { 3, 4, 20, 47 })
                Is(Whitewood, At(new Spot(100, Lowest + high)), $"{high} up");

            for (int x = 76; x <= 124; x++)
            {
                world[new Spot(x, 67)] = default;
                world[new Spot(x, 66)] = new Block(Snow);
            }
            foreach (int high in new[] { 3, 47 })
                Is(Meadow, At(new Spot(100, Lowest + high)), $"{high} up, and 49 of the snow are a row lower");
            Is(Whitewood, At(new Spot(100, Lowest + 2)));
        }

        [Test]
        public void FromFortyEightRowsUpOnlyTheHeightCounts()
        {
            Put(400, Snow, UpThere);
            Put(200, Marked(Sand, Sickness.Hurry), UpThere);
            Assert.AreEqual(new LandHere(Whitewood, Sickness.Hurry), At(new Spot(100, Lowest + 47)));
            Is(Sky, At(new Spot(100, Lowest + 48)));
            Is(Sky, At(new Spot(100, 179)));
        }

        // ---- Fixed places

        [Test]
        public void AFixedPlaceIsWhatItIsWhateverIsBuiltThere()
        {
            world.Fix(City, new Area(90, 30, 20, 20));
            Put(500, Marked(Snow, Sickness.Hush), Below);

            Is(City, At(Below));
            foreach (Spot inside in new[] { new Spot(90, 30), new Spot(109, 49) })
                Is(City, At(inside), inside.ToString());
            foreach (Spot beside in new[] { new Spot(89, 40), new Spot(110, 40), new Spot(100, 29), new Spot(100, 50) })
                Assert.AreNotEqual(City, At(beside).Land, beside.ToString());
        }

        [Test]
        public void AFixedPlaceGoesBeforeTheHeight()
        {
            world.Fix(City, new Area(0, 0, 200, 180));
            Is(City, At(new Spot(100, 179)));
        }

        [Test]
        public void OfTwoFixedPlacesTheSmallerOneCountsAndOfEqualOnesTheFirst()
        {
            world.Fix(City, new Area(80, 20, 40, 40));
            world.Fix(Meadow, new Area(95, 35, 10, 10));
            world.Fix(Caverns, new Area(95, 35, 10, 10));
            Is(Meadow, At(Below));
            Is(City, At(new Spot(94, 40)));

            AnEmptyWorld();
            world.Fix(Meadow, new Area(95, 35, 10, 10));
            world.Fix(City, new Area(80, 20, 40, 40));
            Is(Meadow, At(Below), "in whatever order");
        }

        [Test]
        public void TheSmallerOfTwoFixedPlacesHasFewerSpotsHoweverNarrowOrLowTheOtherIs()
        {
            var small = new Area(90, 30, 20, 20);
            foreach (Area larger in new[] { new Area(95, 0, 10, 150), new Area(0, 35, 200, 10) })
            {
                AnEmptyWorld();
                world.Fix(City, larger);
                world.Fix(Meadow, small);
                Is(Meadow, At(Below), larger.ToString());
            }
        }

        // ---- Evils

        /// <summary>A Block with this sickness, as a file would bring it.</summary>
        private static Block Marked(BlockKind kind, Sickness sickness, BlockShape shape = BlockShape.Full) => new Block(kind, shape).Turned(sickness);

        [Test]
        public void OneHundredAndFiftyMarksPutAnEvilOnTopOfTheLand()
        {
            Put(149, Marked(Snow, Sickness.Crumble), Surface);
            Put(251, Snow);
            Is(Whitewood, At(Surface));
            Put(1, Marked(BlockKind.Stone, Sickness.Crumble), Surface);
            Assert.AreEqual(new LandHere(Whitewood, Sickness.Crumble), At(Surface), "whatever Blocks they are");
        }

        [Test]
        public void AMarkedPlatformCountsForNoEvil()
        {
            Put(149, Marked(Snow, Sickness.Crumble), Surface);
            Put(50, Marked(BlockKind.Timber, Sickness.Crumble, BlockShape.Platform), Surface);
            Is(Meadow, At(Surface));
        }

        [Test]
        public void OfTwoEvilsTheLargerOneWinsAndOfEqualOnesHurryThenCrumbleThenHush()
        {
            Put(150, Marked(BlockKind.Stone, Sickness.Hush), Surface);
            Put(150, Marked(BlockKind.Stone, Sickness.Crumble), Surface);
            Assert.AreEqual(Sickness.Crumble, At(Surface).Evil);
            Put(150, Marked(BlockKind.Stone, Sickness.Hurry), Surface);
            Assert.AreEqual(Sickness.Hurry, At(Surface).Evil);
            Put(1, Marked(BlockKind.Stone, Sickness.Hush), Surface);
            Assert.AreEqual(Sickness.Hush, At(Surface).Evil);
        }

        // ---- What picture and music show

        private LandShown Shown() => new LandShown(world, objects, null, Table);

        private void Take(int count, BlockKind kind)
        {
            for (int i = 0; count > 0; i++)
            {
                var spot = new Spot(76 + i % 49, 64 + i / 49);
                if (world[spot].Kind != kind)
                    continue;
                world[spot] = default;
                count--;
            }
        }

        [Test]
        public void ThePictureStaysDownToNineTenthsAndTheRulesDoNot()
        {
            Put(300, Snow);
            LandShown shown = Shown();
            Is(Whitewood, shown.Look(Surface).Value);

            Take(30, Snow);
            Is(Whitewood, shown.Look(Surface).Value, "270 are left");
            Is(Meadow, At(Surface));

            Take(1, Snow);
            Is(Meadow, shown.Look(Surface).Value, "269 are left");
            Put(30, Snow);
            Is(Meadow, shown.Look(Surface).Value, "299 do not bring it back");
        }

        [Test]
        public void ALandOfTheSameLineNeedsATenthMoreShareToTakeOver()
        {
            Put(300, Snow);
            LandShown shown = Shown();
            shown.Look(Surface);

            Put(329, Sand);
            Is(Whitewood, shown.Look(Surface).Value);
            Is(Dunes, At(Surface));
            Put(1, Sand);
            Is(Dunes, shown.Look(Surface).Value);
            Put(30, Snow);
            Is(Dunes, shown.Look(Surface).Value, "and the same on the way back");
        }

        [Test]
        public void ALandBelowItsNumberStillAsksForATenthMore()
        {
            Put(300, Snow);
            LandShown shown = Shown();
            shown.Look(Surface);
            Take(20, Snow);
            Put(307, Sand);
            Is(Whitewood, shown.Look(Surface).Value, "307 against 280");
            Put(1, Sand);
            Is(Dunes, shown.Look(Surface).Value, "308 against 280");
        }

        [Test]
        public void ComingFromTheMeadowTheLargerShareWinsAtOnce()
        {
            LandShown shown = Shown();
            Is(Meadow, shown.Look(Surface).Value);
            Put(310, Snow);
            Put(320, Sand);
            Is(Dunes, shown.Look(Surface).Value);

            AnEmptyWorld();
            shown = Shown();
            shown.Look(Surface);
            Put(300, Snow);
            Put(300, Sand);
            Is(Whitewood, shown.Look(Surface).Value);
        }

        [Test]
        public void ALandOfAnUpperLineTakesOverAtItsFullNumber()
        {
            Put(600, Snow);
            LandShown shown = Shown();
            shown.Look(Surface);
            Put(89, LampcapSoil);
            Is(Whitewood, shown.Look(Surface).Value);
            Put(1, LampcapSoil);
            Is(Lampcaps, shown.Look(Surface).Value);
            Take(9, LampcapSoil);
            Is(Lampcaps, shown.Look(Surface).Value, "81 of 90: the lower line does not take it back");
            Take(1, LampcapSoil);
            Is(Whitewood, shown.Look(Surface).Value);
        }

        [Test]
        public void AnEvilHasTheSameMemory()
        {
            Put(150, Marked(Sand, Sickness.Hush), Surface);
            LandShown shown = Shown();
            Assert.AreEqual(Sickness.Hush, shown.Look(Surface).Value.Evil);

            Put(164, Marked(BlockKind.Stone, Sickness.Hurry), Surface);
            Assert.AreEqual(Sickness.Hush, shown.Look(Surface).Value.Evil);
            Put(1, Marked(BlockKind.Stone, Sickness.Hurry), Surface);
            Assert.AreEqual(Sickness.Hurry, shown.Look(Surface).Value.Evil, "165 are a tenth more than 150");

            Take(30, BlockKind.Stone);
            Take(16, Sand);
            Assert.AreEqual(Sickness.Hurry, shown.Look(Surface).Value.Evil, "135 are left, and no other has 150");
            Take(1, BlockKind.Stone);
            Assert.AreEqual(Sickness.None, shown.Look(Surface).Value.Evil);
        }

        [Test]
        public void AFixedPlaceAndTheSkyAreShownAtOnceAndLeaveNoMemory()
        {
            Put(280, Snow);
            world.Fix(City, new Area(100, 70, 1, 1));
            LandShown shown = Shown();
            Is(City, shown.Look(new Spot(100, 70)).Value);
            Is(Meadow, shown.Look(Surface).Value, "280 were never enough");

            Put(20, Snow);
            Is(Whitewood, shown.Look(Surface).Value);
            Is(Sky, shown.Look(new Spot(100, Lowest + 48)).Value);
            Is(City, shown.Look(new Spot(100, 70)).Value);
        }

        // ---- On a Guest's PC

        private static byte[] Sent(World truth, WorldObjects things, Chunk chunk)
        {
            byte[] blocks = truth.Pack(chunk);
            return BitConverter.GetBytes(blocks.Length).Concat(blocks).Concat(things.Pack(chunk)).ToArray();
        }

        [Test]
        public void AGuestWaitsForEveryChunkOfTheWindowAndKeepsTheLastLandUntilThen()
        {
            Put(300, Snow);
            World mine = World.FromFacts(world.PackFacts());
            var things = new WorldObjects(mine);
            var arrived = new ArrivedChunks(mine, things);
            var shown = new LandShown(mine, things, arrived, Table);
            // 76 to 124 across, 64 to 96 up.
            Chunk[] window = { new Chunk(2, 2), new Chunk(3, 2), new Chunk(2, 3), new Chunk(3, 3) };

            foreach (Chunk chunk in window)
            {
                Assert.IsNull(shown.Look(Surface), $"{chunk} is not here");
                arrived.Receive(chunk, Sent(world, objects, chunk));
            }
            Is(Whitewood, shown.Look(Surface).Value);

            var further = new Spot(110, Lowest);
            Is(Whitewood, shown.Look(further).Value, "The Chunks of columns 128 and more are not here: the last land stays.");
            Assert.AreNotEqual(Whitewood, At(further).Land);
            foreach (int y in new[] { 2, 3 })
                arrived.Receive(new Chunk(4, y), Sent(world, objects, new Chunk(4, y)));
            Is(Meadow, shown.Look(further).Value);
        }

        [Test]
        public void AGuestNeedsNoGroundWhereNothingIsCounted()
        {
            world.Fix(City, new Area(90, 30, 20, 20));
            World mine = World.FromFacts(world.PackFacts());
            var things = new WorldObjects(mine);
            var shown = new LandShown(mine, things, new ArrivedChunks(mine, things), Table);

            Is(City, shown.Look(Below).Value);
            Is(Sky, shown.Look(new Spot(100, Lowest + 48)).Value);
            Is(Sky, shown.Look(Surface).Value, "nothing has arrived, so what was shown stays");
        }

        [Test]
        public void AtTheEdgesOfTheWorldAGuestWaitsForNothingOutside()
        {
            var small = new World(40, 40) { LowestGround = 20 };
            World mine = World.FromFacts(small.PackFacts());
            var things = new WorldObjects(mine);
            var arrived = new ArrivedChunks(mine, things);
            foreach (Chunk chunk in small.Chunks)
                arrived.Receive(chunk, Sent(small, new WorldObjects(small), chunk));
            var shown = new LandShown(mine, things, arrived, Table);
            foreach (Spot corner in new[] { new Spot(0, 0), new Spot(39, 39), new Spot(0, 39), new Spot(39, 0) })
                Assert.IsNotNull(shown.Look(corner), corner.ToString());
        }

        /// <summary>A Guest is sure of 64 Blocks below. Up there the window is as far under them as it ever gets.</summary>
        [Test]
        public void NobodyEverCountsMoreThanSixtyFourRowsBelowThem()
        {
            for (int high = 0; high < 48; high++)
            {
                var lowest = new LandTable(new Land(Whitewood, LandLine.Small, 1, new[] { Snow }));
                AnEmptyWorld();
                for (int x = 76; x <= 124; x++)
                    for (int y = 0; y < Lowest + high - 64; y++)
                        world[new Spot(x, y)] = new Block(Snow);
                Is(Meadow, lowest.At(world, objects, new Spot(100, Lowest + high)), $"{high} up");
            }
        }

        // ---- The table itself

        [Test]
        public void ATableInWhichTwoLandsCountTheSameIsRefused()
        {
            Assert.Throws<ArgumentException>(() => new LandTable(new Land(Whitewood, needed: 1, blocks: new[] { Snow }), new Land(Dunes, needed: 1, blocks: new[] { Snow })));
            Assert.Throws<ArgumentException>(() => new LandTable(new Land(Whitewood), new Land(Whitewood)));
            Assert.Throws<ArgumentNullException>(() => new LandTable(null));
        }

        [Test]
        public void TheRealTableKnowsTheMeadowTheCavernsTheSkyAndTheCity()
        {
            Put(1000, Snow);
            Is(Meadow, LandTable.Real.At(world, objects, Surface));
            Is(Caverns, LandTable.Real.At(world, objects, Below));
            Is(Sky, LandTable.Real.At(world, objects, new Spot(100, Lowest + 48)));
        }

        [Test]
        public void TheRealTableCountsMeadowSoilBelowTheGround()
        {
            Put(199, BlockKind.MeadowSoil, Below);
            Is(Caverns, LandTable.Real.At(world, objects, Below));
            Put(1, BlockKind.MeadowSoil, Below);
            Is(Meadow, LandTable.Real.At(world, objects, Below));
        }

        [TestCase(BlockKind.Snow, LandKind.Whitewood)]
        [TestCase(BlockKind.Ice, LandKind.Whitewood)]
        [TestCase(BlockKind.FrozenSoil, LandKind.Whitewood)]
        [TestCase(BlockKind.Sand, LandKind.SingingDunes)]
        [TestCase(BlockKind.Sandstone, LandKind.SingingDunes)]
        [TestCase(BlockKind.PackedSand, LandKind.SingingDunes)]
        public void InTheRealTableThreeHundredOfItsGroundMakeALand(BlockKind ground, LandKind land)
        {
            Put(299, ground);
            Is(Meadow, LandTable.Real.At(world, objects, Surface));
            Put(1, ground);
            Is(land, LandTable.Real.At(world, objects, Surface));
        }

        [TestCase(BlockKind.CutSandstone)]
        [TestCase(BlockKind.ClearIce)]
        public void WhatIsHandmadeCountsForNoLand(BlockKind made)
        {
            Put(1000, made);
            Is(Meadow, LandTable.Real.At(world, objects, Surface));
        }

        [Test]
        public void WithAsMuchOfBothItIsTheWhitewood()
        {
            Put(400, BlockKind.Sand);
            Put(400, BlockKind.Snow);
            Is(LandKind.Whitewood, LandTable.Real.At(world, objects, Surface));
            Put(1, BlockKind.Sandstone);
            Is(LandKind.SingingDunes, LandTable.Real.At(world, objects, Surface));
        }

        /// <summary>
        /// The Host's worst second: four players apart, each looked at twice, and a try for a Mob for each. Written down
        /// for the report; the limit only finds a mistake of another order.
        /// </summary>
        [Test]
        public void ASecondOfTheHostTakesLittle()
        {
            Put(1500, Snow);
            At(Surface);
            const int Seconds = 100;
            var watch = Stopwatch.StartNew();
            for (int i = 0; i < Seconds * 12; i++)
                At(Surface);
            double each = watch.Elapsed.TotalMilliseconds / Seconds;
            WorldMessagesTests.Measured($"Lands: {each:0.000} ms for each second of the Host, {each / 12:0.0000} ms for one count.");
            Assert.Less(each, 50);
        }
    }
}
