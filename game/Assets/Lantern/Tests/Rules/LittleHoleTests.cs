using System;
using System.Linq;
using System.Text.RegularExpressions;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>What Little Uncle makes of a hole: docs/sandbox/uncle-weapons.md, section 4.</summary>
    public sealed class LittleHoleTests
    {
        // The highest Blocks of the ground are in this row, and every hole begins in this column.
        private const int Grass = 25, Left = 20;

        private static World Meadow()
        {
            var world = new World(60, 60);
            for (int y = 0; y <= Grass; y++)
                for (int x = 0; x < 60; x++)
                    world[new Spot(x, y)] = new Block(BlockKind.Stone);
            return world;
        }

        private static void Dig(World world, int x, int y, int wide, int high)
        {
            for (int i = 0; i < wide; i++)
                for (int j = 0; j < high; j++)
                    world[new Spot(x + i, y + j)] = default;
        }

        private static World Hole(int wide, int deep)
        {
            World world = Meadow();
            Dig(world, Left, Grass - deep + 1, wide, deep);
            return world;
        }

        private static LittleHole Poured(World world, int x, int y) => LittleHole.Measure(world, new Spot(x, y));

        private static (LittleShape, int, int) Found(LittleHole hole) => (hole.Shape, hole.Wide, hole.Deep);

        private static string Section()
        {
            string sheet = Sheets.Read("docs/sandbox/uncle-weapons.md");
            int from = sheet.IndexOf("## 4. Little Uncle", StringComparison.Ordinal);
            return sheet.Substring(from, sheet.IndexOf("## What I doubt", StringComparison.Ordinal) - from);
        }

        [Test]
        public void ItsNumbersAreTheSheets()
        {
            string own = Section();
            int Says(string pattern)
            {
                Match said = Regex.Match(own, pattern);
                Assert.IsTrue(said.Success, pattern);
                return int.Parse(said.Groups[1].Value);
            }

            Assert.AreEqual((Says("at most ([0-9]+) wide, and everything below"), Says("while the next one holds, ([0-9]+) at most")),
                (LittleHole.MostWide, LittleHole.MostDeep));
            Assert.AreEqual((float)Says("where you point, at most ([0-9]+) Blocks away"), LittleHole.Within);
            Assert.IsTrue(own.Contains($"| **Guard** | {LittleHole.GuardWide} wide, {LittleHole.GuardHigh} high,"));
            Assert.IsTrue(own.Contains("| **Ball** | 1.5 large."));
            Assert.AreEqual(1.5f, LittleHole.BallSize);
            Assert.AreEqual("Hill=0 Guard=1 Bridge=2 Ball=3",
                string.Join(" ", Enum.GetValues(typeof(LittleShape)).Cast<LittleShape>().Select(shape => $"{shape}={(int)shape}")));
        }

        // The table of the sheet at its edges, from every Spot of the floor.
        [TestCase(1, 1, LittleShape.Hill)]
        [TestCase(1, 2, LittleShape.Hill)]
        [TestCase(1, 3, LittleShape.Guard)]
        [TestCase(1, 12, LittleShape.Guard)]
        [TestCase(2, 1, LittleShape.Hill)]
        [TestCase(2, 2, LittleShape.Ball)]
        [TestCase(2, 3, LittleShape.Guard)]
        [TestCase(3, 1, LittleShape.Bridge)]
        [TestCase(3, 2, LittleShape.Bridge)]
        [TestCase(3, 3, LittleShape.Ball)]
        [TestCase(3, 4, LittleShape.Bridge)]
        [TestCase(4, 4, LittleShape.Bridge)]
        [TestCase(6, 1, LittleShape.Bridge)]
        [TestCase(6, 12, LittleShape.Bridge)]
        public void EachLineOfTheTable(int wide, int deep, LittleShape shape)
        {
            World world = Hole(wide, deep);

            for (int x = Left; x < Left + wide; x++)
            {
                LittleHole hole = Poured(world, x, Grass - deep + 1);
                Assert.AreEqual((shape, wide, deep), Found(hole), $"from column {x}");
                Assert.AreEqual((new Spot(Left, Grass), wide), (hole.Mouth, hole.MouthWide));
            }
        }

        [TestCase(7, 1)]
        [TestCase(7, 3)]
        [TestCase(12, 3)]
        public void AWideOneHoldsNothingOfHim(int wide, int deep)
        {
            World world = Hole(wide, deep);
            for (int x = Left; x < Left + wide; x++)
                Assert.AreEqual((LittleShape.Hill, 0, 0), Found(Poured(world, x, Grass - deep + 1)));
        }

        [Test]
        public void OnFlatGroundHeIsAHill() => Assert.AreEqual((LittleShape.Hill, 0, 0), Found(Poured(Meadow(), 30, Grass + 1)));

        [Test]
        public void HeRisesOnlyToTheLowerEdge([Values] bool leftIsLower)
        {
            World world = Hole(2, 5);
            Dig(world, leftIsLower ? 0 : Left + 2, Grass - 1, leftIsLower ? Left : 60 - Left - 2, 2);

            LittleHole hole = Poured(world, Left, Grass - 4);

            Assert.AreEqual((LittleShape.Guard, 2, 3), Found(hole));
            Assert.AreEqual(new Spot(Left, Grass - 2), hole.Mouth);
        }

        [Test]
        public void InADeepShaftHeLies12AboveItsFloor()
        {
            LittleHole hole = Poured(Hole(4, 20), Left + 1, Grass - 19);

            Assert.AreEqual((LittleShape.Bridge, 4, 12), Found(hole));
            Assert.AreEqual(new Spot(Left, Grass - 8), hole.Mouth);
        }

        [Test]
        public void TheWidestRowCountsAndAStepCarriesHim()
        {
            // One wide and two deep, and above that a row of four.
            World world = Hole(4, 1);
            Dig(world, Left + 2, Grass - 2, 1, 2);
            Assert.AreEqual((LittleShape.Bridge, 4, 3), Found(Poured(world, Left + 2, Grass - 2)));
        }

        [Test]
        public void ARowWithNothingUnderPartOfItDoesNotHoldHim()
        {
            // He is poured on a step in the hole; what is beside it is deeper.
            World world = Hole(3, 3);
            world[new Spot(Left, Grass - 2)] = new Block(BlockKind.Stone);
            Assert.AreEqual((LittleShape.Hill, 0, 0), Found(Poured(world, Left, Grass - 1)));

            // A row that runs out over another hole in the side.
            world = Hole(1, 4);
            Dig(world, Left + 1, Grass - 1, 1, 1);
            Dig(world, Left + 2, Grass - 2, 1, 2);
            LittleHole hole = Poured(world, Left, Grass - 3);
            Assert.AreEqual((1, 2, new Spot(Left, Grass - 2)), (hole.Wide, hole.Deep, hole.Mouth));
        }

        [Test]
        public void UnderARoofHeRisesNoFurtherAndNearestToWhereHeWasPoured()
        {
            World world = Hole(3, 3);
            world[new Spot(Left + 1, Grass)] = new Block(BlockKind.Stone);
            LittleHole hole = Poured(world, Left + 2, Grass - 2);
            Assert.AreEqual((3, 3, new Spot(Left + 2, Grass), 1), (hole.Wide, hole.Deep, hole.Mouth, hole.MouthWide));
            Assert.AreEqual(new Spot(Left, Grass), Poured(world, Left, Grass - 2).Mouth);

            // A cave 1 wide and 4 high.
            world = Meadow();
            Dig(world, Left, 10, 1, 4);
            hole = Poured(world, Left, 10);
            Assert.AreEqual((4, new Spot(Left, 13)), (hole.Deep, hole.Mouth));
        }

        [TestCase(BlockShape.Full, false)]
        [TestCase(BlockShape.Platform, true)]
        public void WithoutRoomAboveTheMouthHeIsAHill(BlockShape shape, bool hasRoom)
        {
            World world = Hole(2, 3);
            // His head is in the third row above the grass, over both columns.
            world[new Spot(Left + 1, Grass + 4)] = new Block(BlockKind.Stone);
            Assert.AreEqual(LittleShape.Guard, Poured(world, Left, Grass - 2).Shape);
            world[new Spot(Left + 1, Grass + 3)] = new Block(BlockKind.Timber, shape);
            LittleHole hole = Poured(world, Left, Grass - 2);
            Assert.AreEqual((hasRoom ? LittleShape.Guard : LittleShape.Hill, 2, 3), Found(hole));

            world = Hole(3, 3);
            world[new Spot(Left + 2, Grass + 2)] = new Block(BlockKind.Timber, shape);
            Assert.AreEqual(hasRoom ? LittleShape.Ball : LittleShape.Hill, Poured(world, Left, Grass - 2).Shape);
            world = Hole(3, 2);
            world[new Spot(Left + 2, Grass + 1)] = new Block(BlockKind.Timber, shape);
            Assert.AreEqual(LittleShape.Bridge, Poured(world, Left, Grass - 1).Shape, "it needs no room");
        }

        [Test]
        public void TheGuardStandsInTheMiddleOfTheMouth()
        {
            Assert.AreEqual((Left + 0.5f, Grass + 2.5f), Place(1));
            Assert.AreEqual((Left + 1f, Grass + 2.5f), Place(2));

            (float, float) Place(int wide)
            {
                Body body = Poured(Hole(wide, 3), Left, Grass - 2).Above(LittleHole.GuardWide, LittleHole.GuardHigh);
                return (body.X, body.Y);
            }
        }

        [Test]
        public void APlatformIsNoFloorAndNoWall()
        {
            World world = Hole(2, 4);
            world[new Spot(Left, Grass - 1)] = world[new Spot(Left + 1, Grass)] = new Block(BlockKind.Timber, BlockShape.Platform);
            Assert.AreEqual((LittleShape.Guard, 2, 4), Found(Poured(world, Left, Grass - 3)));
        }

        [Test]
        public void TheEndOfTheWorldHoldsHim()
        {
            var world = new World(2, 8);
            world[new Spot(0, 0)] = world[new Spot(1, 0)] = new Block(BlockKind.Stone);
            Assert.AreEqual((2, 7), (Poured(world, 1, 1).Wide, Poured(world, 1, 1).Deep));
        }

        [Test]
        public void TwoMeasuresOfTheSameHoleAreEqual()
        {
            World world = Hole(2, 3);
            LittleHole hole = Poured(world, Left, Grass - 2);
            Assert.AreEqual(hole, Poured(world, Left, Grass - 2));
            world[new Spot(Left, Grass + 2)] = new Block(BlockKind.Stone);
            Assert.AreNotEqual(hole, Poured(world, Left, Grass - 2), "his shape has no room any more");
            world[new Spot(Left, Grass + 2)] = default;
            Dig(world, Left + 2, Grass, 1, 1);
            Assert.AreNotEqual(hole, Poured(world, Left, Grass - 2));
        }

        // ---- Where he is poured

        private static readonly Body Player = new Body(20.5f, Grass + 1.5f, 0.8f, 0.8f);

        [TestCase(24.5f, Grass + 1.5f, 24, Grass + 1)]
        [TestCase(24.5f, Grass + 5.5f, 24, Grass + 1)]
        [TestCase(24.5f, Grass + 0.5f, 24, Grass + 1)]
        [TestCase(24.5f, Grass - 0.5f, 24, Grass + 1)]
        [TestCase(24.5f, Grass - 1.5f, 24, Grass + 1)]
        [TestCase(28.4f, Grass + 1.5f, 28, Grass + 1)]
        public void HeComesToTheGroundThatIsPointedAt(float x, float y, int column, int row) =>
            Assert.AreEqual(new Spot(column, row), LittleHole.Where(Meadow(), Player, x, y));

        [TestCase(24.5f, Grass - 2.5f)]
        [TestCase(29.5f, Grass + 1.5f)]
        [TestCase(-1f, Grass + 1.5f)]
        [TestCase(24.5f, 61f)]
        public void ThereIsNoSuchPlace(float x, float y) => Assert.IsNull(LittleHole.Where(Meadow(), Player, x, y));

        [Test]
        public void AnyGroundCarriesHimButNoPlatform()
        {
            World world = Hole(1, 3);
            world[new Spot(Left, Grass)] = new Block(BlockKind.Timber, BlockShape.Platform);
            world[new Spot(Left, Grass - 3)] = new Block(BlockKind.Silt);
            Assert.AreEqual(new Spot(Left, Grass - 2), LittleHole.Where(world, Player, Left + 0.5f, Grass + 1.5f));
            world[new Spot(Left, Grass - 3)] = new Block(BlockKind.Stone, BlockShape.Half);
            Assert.AreEqual(new Spot(Left, Grass - 2), LittleHole.Where(world, Player, Left + 0.5f, Grass + 1.5f));
        }

        [Test]
        public void TheHostAsksTheSameAndAllowsForWhoRanOn()
        {
            World world = Meadow();
            Assert.IsTrue(LittleHole.CanPour(world, Player, new Spot(28, Grass + 1)));
            Assert.IsFalse(LittleHole.CanPour(world, Player, new Spot(29, Grass + 1)));
            Assert.IsTrue(LittleHole.CanPour(world, Player, new Spot(29, Grass + 1), slack: 1.1f));
            Assert.IsFalse(LittleHole.CanPour(world, Player, new Spot(24, Grass + 2)), "in the air");
            Assert.IsFalse(LittleHole.CanPour(world, Player, new Spot(24, Grass)), "in a Block");
            Dig(world, 24, 0, 1, Grass + 1);
            Assert.IsFalse(LittleHole.CanPour(world, new Body(24.5f, 1, 0.8f, 0.8f), new Spot(24, 0)), "on the end of the World");
        }
    }
}
