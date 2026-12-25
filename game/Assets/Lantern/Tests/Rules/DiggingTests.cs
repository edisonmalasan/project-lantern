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
        [TestCase(BlockKind.HouseTimber, true, true)]
        [TestCase(BlockKind.Brick, true, true)]
        [TestCase(BlockKind.Glass, true, true)]
        public void TheFirstPickAndTheThreadKnowWhatABlockIsMadeOf(BlockKind kind, bool firstPickDigs, bool threadHolds)
        {
            Assert.AreEqual(firstPickDigs, Digging.SecondsFor(new Block(kind), 1) != null);
            Assert.AreEqual(threadHolds, new Block(kind).HoldsThread);
        }

        // docs/sandbox/gear-and-growing.md, section 2: a tunnel 2 high grows by this many Blocks a second, for power 1 to 10.
        private static readonly double[] LooseSpeeds = { 3, 3.5, 4, 4.5, 5, 5.5, 6, 6.5, 7, 8 };
        private static readonly double[] FirmSpeeds = { 1.5, 1.75, 2, 2.5, 3, 3.5, 4, 4.5, 5, 6 };

        [Test]
        public void EveryPowerHasItsSpeed([Range(1, 10)] int power)
        {
            double loose = LooseSpeeds[power - 1], firm = FirmSpeeds[power - 1];

            Assert.AreEqual(loose, Speed(new Block(BlockKind.Silt), power), 0.001);
            Assert.AreEqual(firm, Speed(new Block(BlockKind.Stone), power), 0.001);
        }

        // Hard stone has hardness 3. Only the pick that just opens it is slowed (docs/decisions.md, 41).
        [TestCase(2, 0.0)]
        [TestCase(3, 1.333)]
        [TestCase(4, 2.5)]
        [TestCase(7, 4.0)]
        [TestCase(10, 6.0)]
        public void HardGroundSlowsAPickOnlyUntilThereIsAStrongerOne(int power, double expected)
        {
            Assert.AreEqual(expected, Speed(new Block(BlockKind.HardStone), power), 0.001);
        }

        [Test]
        public void APowerAboveTenDigsLikeTen()
        {
            Assert.AreEqual(8, Speed(new Block(BlockKind.Silt), 11), 0.001);
            Assert.AreEqual(6, Speed(new Block(BlockKind.Stone), int.MaxValue), 0.001);
        }

        [TestCase(BlockKind.Silt, 7, 0, 6.0)]
        [TestCase(BlockKind.Silt, 7, 25, 7.5)]
        [TestCase(BlockKind.Silt, 7, 75, 8.5, TestName = "DiggingNeverOvertakesRunning")]
        [TestCase(BlockKind.HardStone, 3, 75, 2.333)]
        [TestCase(BlockKind.HardStone, 4, 75, 4.375)]
        [TestCase(BlockKind.HardStone, 3, 1000, 8.5, TestName = "TheLimitIsForTheSpeedAtTheEnd")]
        public void WhatMakesDiggingFasterAddsUp(BlockKind kind, int power, int faster, double expected)
        {
            Assert.AreEqual(expected, Speed(new Block(kind), power, faster), 0.001);
        }

        // The sum is a whole number that anybody may add up wrongly.
        [TestCase(-50, 2.0)]
        [TestCase(-100, 2.0)]
        [TestCase(int.MinValue, 2.0)]
        [TestCase(int.MaxValue, 8.5)]
        public void ASumBelowNothingCountsAsNothingAndAHugeOneOnlyReachesTheLimit(int faster, double expected)
        {
            Assert.AreEqual(expected, Speed(new Block(BlockKind.Stone), 3, faster), 0.001);
        }

        [TestCase(BlockKind.None, null)]
        [TestCase(BlockKind.Frame, null)]
        [TestCase(BlockKind.Stone, 1)]
        [TestCase(BlockKind.Rubble, 1)]
        [TestCase(BlockKind.Silt, 1)]
        [TestCase(BlockKind.Timber, 1)]
        [TestCase(BlockKind.BrassOre, 1)]
        [TestCase(BlockKind.HardStone, 3)]
        [TestCase(BlockKind.ColdIronOre, 3)]
        [TestCase(BlockKind.HouseTimber, 1)]
        [TestCase(BlockKind.Brick, 1)]
        [TestCase(BlockKind.Glass, 1)]
        public void EveryKindHasItsHardness(BlockKind kind, int? hardness) => Assert.AreEqual(hardness, Digging.HardnessOf(kind));

        [Test]
        public void WhatAPlayerPlacedIsDugLikeFirmGroundByAnyPick([Range(1, 10)] int power)
        {
            Assert.AreEqual(FirmSpeeds[power - 1], Speed(default(Block).Placed(BlockKind.Stone), power), 0.001);
        }

        [TestCase(1, 1.0)]
        [TestCase(2, 1.167)]
        [TestCase(3, 1.333)]
        [TestCase(4, 2.5)]
        public void PlacedHardStoneOpensToAnyPickAndSlowsTheWeakOnes(int power, double expected)
        {
            Assert.AreEqual(expected, Speed(default(Block).Placed(BlockKind.HardStone), power), 0.001);
        }

        [Test]
        public void WithoutAPickNothingIsDug([Values] BlockKind kind, [Values(0, -1, int.MinValue)] int power)
        {
            Assert.IsNull(Digging.SecondsFor(new Block(kind), power));
            Assert.IsNull(Digging.SecondsFor(default(Block).Placed(kind), power));
        }

        [Test]
        public void AFrameNeverOpens() => Assert.IsNull(Digging.SecondsFor(default(Block).Placed(BlockKind.Frame), 10));

        [Test]
        public void ABlockWithoutAPlaceInTheTableIsAnError()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => Digging.GroundOf((BlockKind)60000));
            Assert.Throws<ArgumentOutOfRangeException>(() => Digging.HardnessOf((BlockKind)60000));
        }

        [Test]
        public void ABlockThatIsSwitchedOffHoldsNoThread()
        {
            Assert.IsFalse(new Block(BlockKind.Stone).Switched(true).HoldsThread);
        }

        [Test]
        public void APlatformHoldsNoThreadButCanBeDug()
        {
            var platform = new Block(BlockKind.Timber, BlockShape.Platform);

            Assert.IsFalse(platform.HoldsThread);
            Assert.IsNotNull(Digging.SecondsFor(platform, 1));
        }

        [Test]
        public void OnlyLooseGroundIsLoose()
        {
            BlockKind[] loose = Enum.GetValues(typeof(BlockKind)).Cast<BlockKind>()
                .Where(kind => Digging.GroundOf(kind) == Ground.Loose).ToArray();

            Assert.AreEqual(new[] { BlockKind.Rubble, BlockKind.Silt, BlockKind.Snow, BlockKind.Sand, BlockKind.PackedSand }, loose);
        }

        [Test]
        public void EveryKindOfBlockHasAPlaceInTheTable()
        {
            foreach (BlockKind kind in Enum.GetValues(typeof(BlockKind)))
            {
                Assert.DoesNotThrow(() => Digging.GroundOf(kind), kind.ToString());
                Assert.DoesNotThrow(() => Digging.HardnessOf(kind), kind.ToString());
            }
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

            Assert.AreEqual(Refusal.PickTooWeak, Digging.MayDig(world, new Spot(12, 10), 2, Player));
            Assert.AreEqual(Refusal.None, Digging.MayDig(world, new Spot(12, 10), 3, Player));
        }

        [Test]
        public void SomebodyWalledInByAFriendGetsOutWithTheFirstPick()
        {
            // Natural hard stone all around, but for the one Block the friend put in the doorway.
            World world = Solid(BlockKind.HardStone);
            world[new Spot(10, 10)] = default;
            world[new Spot(11, 10)] = default(Block).Placed(BlockKind.HardStone);

            Assert.AreEqual(Refusal.None, Digging.MayDig(world, new Spot(11, 10), 1, Player));
            Assert.AreEqual(Refusal.PickTooWeak, Digging.MayDig(world, new Spot(9, 10), 1, Player));
            Assert.AreEqual(Refusal.PickTooWeak, Digging.MayDig(world, new Spot(11, 10), 0, Player), "without a pick");
            Assert.AreEqual(Refusal.Protected, Digging.MayDig(world, new Spot(11, 10), 1, Player, spot => true));
        }

        [Test]
        public void AProtectedSpotIsCalledProtectedAlsoWhenItIsAir()
        {
            Assert.AreEqual(Refusal.Protected, Digging.MayDig(new World(20, 20), new Spot(12, 10), 1, Player, spot => true));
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
            world[new Spot(12, 11)] = new Block(BlockKind.ClearIce);
            Assert.AreEqual(Refusal.Protected, Digging.MayDig(world, new Spot(12, 11), 100, Player));
            Assert.AreEqual(Refusal.Protected, Digging.MayDig(world, new Spot(-1, 10), 100, new Body(1f, 10.5f, 0.8f, 0.8f)));
            Assert.AreEqual(Refusal.Protected, Digging.MayDig(world, new Spot(11, 10), 100, Player, spot => spot == new Spot(11, 10)));
            Assert.AreEqual(Refusal.None, Digging.MayDig(world, new Spot(11, 11), 100, Player, spot => spot == new Spot(11, 10)));
        }

        private static double Speed(Block block, int power, int faster = 0) => 1 / (double?)Digging.SecondsFor(block, power, faster) ?? 0;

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
