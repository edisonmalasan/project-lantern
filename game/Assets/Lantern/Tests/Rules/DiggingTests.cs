using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class DiggingTests
    {
        // docs/sandbox/first-world-maker.md, the table of cells: what the first pick digs and what the thread holds.
        [TestCase(BlockKind.None, false, false)]
        [TestCase(BlockKind.Frame, false, true)]
        [TestCase(BlockKind.Stone, true, true)]
        [TestCase(BlockKind.Rubble, true, false)]
        [TestCase(BlockKind.Silt, true, false)]
        [TestCase(BlockKind.Timber, true, true)]
        [TestCase(BlockKind.BrassOre, true, true)]
        [TestCase(BlockKind.HardStone, false, true)]
        [TestCase(BlockKind.ColdIronOre, false, true)]
        public void TheFirstPickAndTheThreadKnowWhatABlockIsMadeOf(BlockKind kind, bool firstPickDigs, bool threadHolds)
        {
            Assert.AreEqual(firstPickDigs, Digging.SecondsFor(kind, pick: 1) != null);
            Assert.AreEqual(threadHolds, new Block(kind).HoldsThread);
        }

        // docs/sandbox/weapons-and-rarity.md, section 5: a tunnel 2 high grows by this many Blocks a second.
        [TestCase(BlockKind.Silt, new[] { 3.0, 4, 5, 6 })]
        [TestCase(BlockKind.Stone, new[] { 1.5, 2, 3, 4 })]
        public void ABetterPickDigsFaster(BlockKind kind, double[] tunnel)
        {
            double[] measured = new[] { 1, 3, 5, 7 }.Select(pick => 1 / (double)Digging.SecondsFor(kind, pick)).ToArray();

            Assert.That(measured, Is.EqualTo(tunnel).Within(0.001));
        }

        [Test]
        public void HardGroundOpensToThePickOfStageThree()
        {
            Assert.IsNull(Digging.SecondsFor(BlockKind.HardStone, 2));
            Assert.IsNotNull(Digging.SecondsFor(BlockKind.HardStone, 3));
        }

        [Test]
        public void APickBetweenTwoStagesDigsLikeTheLowerOneAndNoPickDigsNothing()
        {
            Assert.AreEqual(Digging.SecondsFor(BlockKind.Stone, 3), Digging.SecondsFor(BlockKind.Stone, 4));
            Assert.AreEqual(Digging.SecondsFor(BlockKind.Stone, 7), Digging.SecondsFor(BlockKind.Stone, 200));
            Assert.IsNull(Digging.SecondsFor(BlockKind.Silt, 0));
            Assert.IsNull(Digging.SecondsFor(BlockKind.Silt, -1));
        }

        [Test]
        public void WithoutAPickNothingIsDug([Values] BlockKind kind) => Assert.IsNull(Digging.SecondsFor(kind, 0));

        [Test]
        public void ABlockWithoutAPlaceInTheTableIsAnError() =>
            Assert.Throws<ArgumentOutOfRangeException>(() => Digging.GroundOf((BlockKind)60000));

        [Test]
        public void ABlockThatIsSwitchedOffHoldsNoThread()
        {
            Assert.IsFalse(new Block(BlockKind.Stone).Switched(true).HoldsThread);
        }

        [Test]
        public void OnlyLooseGroundIsLoose()
        {
            BlockKind[] loose = Enum.GetValues(typeof(BlockKind)).Cast<BlockKind>()
                .Where(kind => Digging.GroundOf(kind) == Ground.Loose).ToArray();

            Assert.AreEqual(new[] { BlockKind.Rubble, BlockKind.Silt }, loose);
        }

        [Test]
        public void EveryKindOfBlockHasAPlaceInTheTable()
        {
            foreach (BlockKind kind in Enum.GetValues(typeof(BlockKind)))
                Assert.DoesNotThrow(() => Digging.GroundOf(kind), kind.ToString());
        }

        // In the middle of the Spot (10, 10).
        private static readonly Body Player = new Body(10.5f, 10.5f, 0.8f, 0.8f);

        [Test]
        public void ABlockInReachMayBeDug([Values] BlockShape shape)
        {
            World world = Solid(BlockKind.Stone, shape);

            Assert.AreEqual(Refusal.None, Digging.MayDig(world, new Spot(12, 10), 1, Player));
        }

        // Reach is 5, from the middle of the player to the middle of the Spot.
        [TestCase(15, 10, Refusal.None)]
        [TestCase(16, 10, Refusal.TooFar)]
        [TestCase(5, 10, Refusal.None)]
        [TestCase(4, 10, Refusal.TooFar)]
        [TestCase(10, 5, Refusal.None)]
        [TestCase(10, 4, Refusal.TooFar)]
        [TestCase(14, 13, Refusal.None)]
        [TestCase(14, 14, Refusal.TooFar)]
        public void ReachIsFiveBlocksEveryWay(int x, int y, Refusal expected)
        {
            Assert.AreEqual(expected, Digging.MayDig(Solid(BlockKind.Stone), new Spot(x, y), 1, Player));
        }

        [Test]
        public void AHairMoreThanFiveBlocksIsTooFar()
        {
            var further = new Body(Player.X - 0.05f, Player.Y, Player.Width, Player.Height);

            Assert.AreEqual(Refusal.TooFar, Digging.MayDig(Solid(BlockKind.Stone), new Spot(15, 10), 1, further));
        }

        [Test]
        public void APlaceThatIsNoNumberIsOutOfReach()
        {
            Assert.AreEqual(Refusal.TooFar, Digging.MayDig(Solid(BlockKind.Stone), new Spot(12, 10), 1, new Body(float.NaN, 10.5f, 0.8f, 0.8f)));
        }

        [Test]
        public void AWeakPickIsRefusedAndABetterOneIsNot()
        {
            World world = Solid(BlockKind.HardStone);

            Assert.AreEqual(Refusal.PickTooWeak, Digging.MayDig(world, new Spot(12, 10), 1, Player));
            Assert.AreEqual(Refusal.None, Digging.MayDig(world, new Spot(12, 10), 3, Player));
        }

        [Test]
        public void AirCannotBeDug()
        {
            Assert.AreEqual(Refusal.NothingThere, Digging.MayDig(new World(20, 20), new Spot(12, 10), 1, Player));
        }

        [Test]
        public void ABlockThatIsSwitchedOffIsStillThereToDig()
        {
            var world = new World(20, 20);
            world[new Spot(12, 10)] = new Block(BlockKind.Stone).Switched(true);

            Assert.AreEqual(Refusal.None, Digging.MayDig(world, new Spot(12, 10), 1, Player));
        }

        [Test]
        public void TheEdgeOfTheWorldAFrameAndAProtectedSpotStayForEveryPick()
        {
            World world = Solid(BlockKind.Stone);
            world[new Spot(12, 10)] = new Block(BlockKind.Frame);

            Assert.AreEqual(Refusal.Protected, Digging.MayDig(world, new Spot(12, 10), 100, Player));
            Assert.AreEqual(Refusal.Protected, Digging.MayDig(world, new Spot(-1, 10), 100, new Body(1f, 10.5f, 0.8f, 0.8f)));
            Assert.AreEqual(Refusal.Protected, Digging.MayDig(world, new Spot(11, 10), 100, Player, spot => spot == new Spot(11, 10)));
            Assert.AreEqual(Refusal.None, Digging.MayDig(world, new Spot(11, 11), 100, Player, spot => spot == new Spot(11, 10)));
        }

        private static World Solid(BlockKind kind, BlockShape shape = BlockShape.Full)
        {
            var world = new World(20, 20);
            for (int y = 0; y < 20; y++)
                for (int x = 0; x < 20; x++)
                    world[new Spot(x, y)] = new Block(kind, shape);
            return world;
        }
    }
}
