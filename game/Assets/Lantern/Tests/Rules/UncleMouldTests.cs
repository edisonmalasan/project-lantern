using System.Linq;
using System.Text.RegularExpressions;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>Which shape a hole gives Great-Uncle Gulp: docs/sandbox/boss-fights.md, sections 2, 4 and 9.</summary>
    public sealed class UncleMouldTests
    {
        private const string Sheet = "docs/sandbox/boss-fights.md";

        // His green: columns 10 to 57. The highest Blocks are in this row.
        private const int Grass = 19;
        private static readonly Area Place = new Area(10, Grass + 1, 48, 18);

        // As far as his wave runs, from the middle of the green.
        private const int Far = 14, From = 34;

        private World world;

        [SetUp]
        public void AGreenWithoutAHole()
        {
            world = new World(70, 40);
            for (int x = 0; x < 70; x++)
                for (int y = 0; y <= Grass; y++)
                    world[new Spot(x, y)] = new Block(BlockKind.Silt);
        }

        // The number-th column of his way, from 0, and the number-th row under the grass's top, from 0.
        private static Spot At(int column, int row, bool right = true) => new Spot(right ? From + column : From - column, Grass - row);

        private void Dig(int column, int wide, int deep, bool right = true, int under = 0)
        {
            for (int x = column; x < column + wide; x++)
                for (int y = under; y < under + deep; y++)
                    world[At(x, y, right)] = default;
        }

        private void Put(Spot at, BlockShape shape = BlockShape.Full) => world[at] = world[at].Placed(BlockKind.Timber, shape);

        private UncleMould Mould(bool right = true, int far = Far) => UncleMould.Of(world, Place, Grass, From, right, far);

        private static Area AreaOf(int column, int wide, int deep, bool right = true) =>
            new Area(right ? From + column : From - column - wide + 1, Grass - deep + 1, wide, deep);

        private void AssertIsOut(UncleShape shape, params Area[] holes)
        {
            UncleMould mould = Mould();
            Assert.AreEqual(shape, mould.Shape);
            CollectionAssert.AreEqual(holes, mould.Holes.Select(hole => hole.Area));
        }

        // ---- The table

        [Test]
        public void TheNumbersOfTheShapesNeverChange() =>
            Assert.AreEqual(new[] { "Hill=0", "Tower=1", "Pancake=2", "Ball=3", "Three=4" },
                System.Enum.GetValues(typeof(UncleShape)).Cast<UncleShape>().Select(shape => $"{shape}={(int)shape}").ToArray());

        [Test]
        public void TheSizesAreTheSheets()
        {
            string text = Sheets.Read(Sheet);
            string[] holes = Sheets.Table(text, "**The shapes.**").Select(row => row[0]).ToArray();
            Assert.AreEqual(new[]
            {
                $"At most {UncleHole.TowerWide} wide, at least {UncleHole.TowerDeep} deep",
                $"At least {UncleHole.PancakeWide} wide, at most {UncleHole.PancakeDeep} deep",
                $"{UncleHole.BallLeast} to {UncleHole.BallMost} wide and as deep",
                $"Three, each at least {UncleHole.Least} × {UncleHole.Least}, within {UncleMould.ThreeWithin}",
                "Anything else"
            }, holes);
            StringAssert.Contains($"Smaller than {UncleHole.Least} × {UncleHole.Least} is no hole, he runs over it.", text);
            StringAssert.Contains("It is neat enough if two thirds of that box are free.", text);
            StringAssert.Contains($"({UncleMould.ThreeWithin} columns from the first edge to the last)", text);
            StringAssert.Contains($"{UncleHole.BallLeast} to {UncleHole.BallMost} wide and {UncleHole.BallLeast} to {UncleHole.BallMost} deep", text);
            Assert.AreEqual(Far.ToString(), Regex.Match(text, @"A wave 1 high and 3 long, up to (\d+) far").Groups[1].Value);
        }

        [TestCase(2, 5, UncleShape.Tower)]
        [TestCase(3, 5, UncleShape.Tower)]
        [TestCase(3, 12, UncleShape.Tower)]
        [TestCase(3, 4, UncleShape.Hill)]
        [TestCase(2, 2, UncleShape.Hill)]
        [TestCase(4, 5, UncleShape.Ball)]
        [TestCase(4, 4, UncleShape.Ball)]
        [TestCase(6, 6, UncleShape.Ball)]
        [TestCase(6, 4, UncleShape.Ball)]
        [TestCase(4, 6, UncleShape.Ball)]
        [TestCase(4, 3, UncleShape.Hill)]
        [TestCase(4, 7, UncleShape.Hill)]
        [TestCase(6, 3, UncleShape.Hill)]
        [TestCase(6, 7, UncleShape.Hill)]
        [TestCase(7, 2, UncleShape.Pancake)]
        [TestCase(7, 3, UncleShape.Pancake)]
        [TestCase(14, 3, UncleShape.Pancake)]
        [TestCase(7, 4, UncleShape.Hill)]
        [TestCase(7, 6, UncleShape.Hill)]
        public void EachLineOfTheTableAtItsEdges(int wide, int deep, UncleShape shape)
        {
            foreach (bool right in new[] { true, false })
            {
                AGreenWithoutAHole();
                Dig(3, wide, deep, right);
                UncleMould mould = Mould(right);
                Assert.AreEqual(shape, mould.Shape);
                Assert.AreEqual(AreaOf(3, wide, deep, right), mould.Holes.Single().Area);
                Assert.AreEqual(shape, mould.Holes[0].Shape);
                Assert.IsFalse(mould.HasNotch);
            }
        }

        [Test]
        public void WithoutAHoleHeStaysAHill() => AssertIsOut(UncleShape.Hill);

        // ---- What is a hole

        [TestCase(1, 2)]
        [TestCase(1, 9)]
        [TestCase(2, 1)]
        [TestCase(9, 1)]
        public void ADentCountsForNothing(int wide, int deep)
        {
            Dig(0, wide, deep);
            AssertIsOut(UncleShape.Hill);
            Dig(10, 3, 5);
            AssertIsOut(UncleShape.Tower, AreaOf(10, 3, 5));
        }

        [Test]
        public void OnlyIfTwoThirdsOfItAreFreeItMakesSomethingOfHim()
        {
            // 3 wide and 6 deep, that is 18 Spots: 6 on the left, 5 beside them and 1 on the right.
            Dig(2, 1, 6);
            Dig(3, 1, 5);
            Dig(4, 1, 1);
            Dig(10, 7, 3);
            AssertIsOut(UncleShape.Tower, AreaOf(2, 3, 6));
            world[At(3, 4)] = new Block(BlockKind.Silt);
            AssertIsOut(UncleShape.Hill, AreaOf(2, 3, 6));
        }

        [Test]
        public void ItsWidestAndItsDeepestPlaceDecideAlsoUnderTheGrass()
        {
            // The mouth is 2 wide, the cellar under it 5.
            Dig(5, 2, 1);
            Dig(3, 5, 3, under: 1);
            Dig(4, 3, 1, under: 4);
            AssertIsOut(UncleShape.Ball, AreaOf(3, 5, 5));
        }

        [Test]
        public void ALongTunnelOutOfItSpoilsIt()
        {
            Dig(2, 3, 5);
            AssertIsOut(UncleShape.Tower, AreaOf(2, 3, 5));
            Dig(5, 5, 1, under: 4);
            Dig(12, 3, 5);
            AssertIsOut(UncleShape.Hill, AreaOf(2, 8, 5));
        }

        [Test]
        public void ACaveWithoutAMouthIsNoHole()
        {
            Dig(3, 5, 5, under: 1);
            AssertIsOut(UncleShape.Hill);
            Dig(3, 1, 1);
            AssertIsOut(UncleShape.Ball, AreaOf(3, 5, 6));
        }

        [Test]
        public void NoHoleGoesBeyondHisGreen([Values] bool right)
        {
            // From his way right through the garden wall's place and out of the green.
            int edge = right ? Place.Right - From : From - Place.X;
            Dig(edge - 3, 8, 5, right);
            UncleMould mould = Mould(right, far: 40);
            Assert.AreEqual(UncleShape.Ball, mould.Shape);
            Assert.AreEqual(AreaOf(edge - 3, 4, 5, right), mould.Holes.Single().Area);
        }

        [Test]
        public void AlsoWhenItsMouthIsOutsideTheGreen()
        {
            int edge = Place.Right - From;
            Dig(edge + 1, 5, 5);
            Assert.IsEmpty(Mould(far: 40).Holes);
        }

        // ---- The hole he leaves

        [Test]
        public void TheHoleHeLeavesDoesNotCountHoweverLargeItIsByNow()
        {
            UncleMould Leaving() => UncleMould.Of(world, Place, Grass, From, true, Far, From + 2);
            Dig(1, 3, 5);
            Assert.AreEqual((UncleShape.Hill, 0), (Leaving().Shape, Leaving().Holes.Count));
            Assert.AreEqual(UncleShape.Tower, Mould().Shape);

            // Dug wider, and a tunnel to the next one: all of it is his hole.
            Dig(4, 3, 5);
            Dig(7, 2, 1, under: 2);
            Dig(9, 2, 5);
            Assert.IsEmpty(Leaving().Holes);

            Dig(12, 2, 5);
            Assert.AreEqual(AreaOf(12, 2, 5), Leaving().Holes.Single().Area);
        }

        // A hole that hangs over an edge of his own, with a Block of ground between them, is another one.
        [Test]
        public void AHoleOverAnOverhangOfTheOneHeLeavesCounts()
        {
            Dig(6, 1, 6);
            Dig(5, 1, 4, under: 2);
            Dig(4, 1, 3, under: 3);
            Dig(3, 2, 2);
            UncleForm tower = UncleForm.Of(UncleMould.Of(world, Place, Grass, From + 10, false, Far), 0);
            Assert.AreEqual((UncleShape.Tower, (From + 4, 3, From + 6)), (tower.Shape, tower.Hole));

            UncleMould next = UncleMould.Of(world, Place, Grass, From, true, Far, tower.Leaves);
            Assert.AreEqual(AreaOf(3, 2, 2), next.Holes.Single().Area);
        }

        // ---- The heap he is while he sets

        [Test]
        public void HeSetsAsAHeapOverHisHole()
        {
            var green = new UncleGreen(new Area(Place.X - 1, Place.Y, Place.Width + 2, Place.Height), Grass);
            (float, float, float, float)[] Heaps(float stoppedAt = 0) =>
                Mould().Heaps(green, stoppedAt).Select(heap => (heap.X, heap.Y, heap.Width, heap.Height)).ToArray();

            CollectionAssert.AreEqual(new[] { (40f, Grass + 2f, 5f, 2f) }, Heaps(40));
            Dig(2, 2, 5);
            CollectionAssert.AreEqual(new[] { (From + 3f, Grass + 2f, 5f, 2f) }, Heaps());
            Dig(4, 3, 5);
            CollectionAssert.AreEqual(new[] { (From + 4.5f, Grass + 2f, 7f, 2f) }, Heaps());
        }

        [Test]
        public void OrAsThreeAndNeverInAWall()
        {
            var green = new UncleGreen(new Area(From, 0, 40, 40), Grass);
            Dig(1, 2, 2);
            Dig(5, 2, 2);
            Dig(9, 2, 2);
            CollectionAssert.AreEqual(new[] { (From + 2.5f, 3f), (From + 6f, 3f), (From + 10f, 3f) },
                Mould().Heaps(green, 0).Select(heap => (heap.X, heap.Width)));
        }

        // ---- A Block in it

        [TestCase(3, 5, UncleShape.Tower)]
        [TestCase(7, 3, UncleShape.Pancake)]
        [TestCase(5, 5, UncleShape.Ball)]
        public void ABlockPutInItIsANotch(int wide, int deep, UncleShape shape)
        {
            Dig(2, wide, deep);
            Put(At(3, 1));
            Assert.AreEqual((shape, true), (Mould().Shape, Mould().HasNotch));
        }

        [Test]
        public void WhatWasNeverDugOutIsNoNotch()
        {
            Dig(2, 3, 5);
            world[At(2, 4)] = new Block(BlockKind.Silt);
            Assert.AreEqual((UncleShape.Tower, false), (Mould().Shape, Mould().HasNotch));
        }

        [Test]
        public void NorIsAPlatformOrABlockThatOnlyLinesIt()
        {
            Dig(2, 3, 5);
            Put(At(3, 0), BlockShape.Platform);
            for (int row = 0; row < 5; row++)
            {
                Put(At(1, row));
                Put(At(5, row));
            }
            for (int column = 1; column <= 5; column++)
            {
                Put(At(column, 5));
                Put(At(column, -1));
            }
            Assert.AreEqual((UncleShape.Tower, false), (Mould().Shape, Mould().HasNotch));
        }

        [TestCase(0)]
        [TestCase(2)]
        [TestCase(4)]
        public void HisWaterRunsThroughARowOfPlatforms(int row)
        {
            Dig(2, 3, 5);
            for (int column = 2; column < 5; column++)
                Put(At(column, row), BlockShape.Platform);
            AssertIsOut(UncleShape.Tower, AreaOf(2, 3, 5));
        }

        [Test]
        public void AHillHasNoNotch()
        {
            Dig(2, 4, 3);
            Put(At(2, 1));
            Assert.AreEqual((UncleShape.Hill, false), (Mould().Shape, Mould().HasNotch));
        }

        [Test]
        public void HisOwnBiteIsABallUntilSomebodySpoilsIt()
        {
            Dig(2, 5, 5);
            AssertIsOut(UncleShape.Ball, AreaOf(2, 5, 5));
            Dig(7, 1, 1);
            AssertIsOut(UncleShape.Ball, AreaOf(2, 6, 5));
            Dig(8, 1, 1);
            AssertIsOut(UncleShape.Hill, AreaOf(2, 7, 5));
        }

        // ---- Which one

        [Test]
        public void TheNearerOneWins([Values] bool right)
        {
            Dig(1, 3, 5, right);
            Dig(6, 7, 3, right);
            Dig(1, 5, 5, !right);
            Assert.AreEqual(UncleShape.Tower, Mould(right).Shape);
            Assert.AreEqual(UncleShape.Ball, Mould(!right).Shape);
            AGreenWithoutAHole();
            Dig(1, 7, 3, right);
            Dig(10, 3, 5, right);
            Assert.AreEqual(UncleShape.Pancake, Mould(right).Shape);
        }

        [Test]
        public void AlsoWhenItMakesNothingOfHim()
        {
            Dig(1, 3, 3);
            Dig(6, 3, 5);
            AssertIsOut(UncleShape.Hill, AreaOf(1, 3, 3));
        }

        [Test]
        public void HeFindsAHoleFromHisFirstColumnToHisLast([Values] bool right)
        {
            Dig(-2, 3, 5, right);
            Assert.AreEqual(AreaOf(-2, 3, 5, right), Mould(right).Holes.Single().Area);
            AGreenWithoutAHole();
            Dig(-3, 3, 5, right);
            Assert.IsEmpty(Mould(right).Holes, "It is behind him.");

            Dig(Far - 1, 3, 5, right);
            Assert.AreEqual(AreaOf(Far - 1, 3, 5, right), Mould(right).Holes.Single().Area);
            Assert.IsEmpty(Mould(right, Far - 1).Holes, "He does not come so far.");
        }

        // ---- Three little uncles

        [Test]
        public void ThreeSmallHolesCloseTogetherMakeThreeOfHim([Values] bool right)
        {
            Dig(1, 2, 2, right);
            Dig(5, 3, 3, right);
            Dig(11, 2, 2, right);
            UncleMould mould = Mould(right);
            Assert.AreEqual(UncleShape.Three, mould.Shape);
            Assert.IsFalse(mould.HasNotch);
            CollectionAssert.AreEqual(new[] { AreaOf(1, 2, 2, right), AreaOf(5, 3, 3, right), AreaOf(11, 2, 2, right) },
                mould.Holes.Select(hole => hole.Area), "The nearest first.");

            Dig(13, 1, 2, right);
            Assert.AreEqual(UncleShape.Hill, Mould(right).Shape, "13 from edge to edge.");
            Assert.AreEqual(1, Mould(right).Holes.Count);
        }

        [Test]
        public void TwoOrADentAreNotEnough()
        {
            Dig(1, 2, 2);
            Dig(5, 2, 2);
            Dig(9, 1, 2);
            AssertIsOut(UncleShape.Hill, AreaOf(1, 2, 2));
            Dig(10, 1, 2);
            AssertIsOut(UncleShape.Three, AreaOf(1, 2, 2), AreaOf(5, 2, 2), AreaOf(9, 2, 2));
        }

        [Test]
        public void ARaggedOneMayBeAmongThem()
        {
            // 2 wide and 4 deep, and 5 of its 8 Spots are free.
            Dig(1, 1, 4);
            Dig(2, 1, 1, under: 3);
            Dig(5, 2, 2);
            Dig(9, 2, 2);
            AssertIsOut(UncleShape.Three, AreaOf(1, 2, 4), AreaOf(5, 2, 2), AreaOf(9, 2, 2));
        }

        [Test]
        public void OnlyTheNextThreeCount()
        {
            Dig(0, 2, 2);
            Dig(3, 2, 2);
            Dig(6, 2, 2);
            Dig(9, 2, 2);
            AssertIsOut(UncleShape.Three, AreaOf(0, 2, 2), AreaOf(3, 2, 2), AreaOf(6, 2, 2));
        }

        [Test]
        public void ButIfTheNearestAloneMakesSomethingOfHimItWins()
        {
            Dig(1, 2, 5);
            Dig(5, 2, 2);
            Dig(9, 2, 2);
            AssertIsOut(UncleShape.Tower, AreaOf(1, 2, 5));
        }

        [Test]
        public void TheOtherTwoMayHaveAnyShape()
        {
            Dig(1, 2, 2);
            Dig(4, 2, 5);
            Dig(7, 4, 4);
            AssertIsOut(UncleShape.Three, AreaOf(1, 2, 2), AreaOf(4, 2, 5), AreaOf(7, 4, 4));
        }
    }
}
