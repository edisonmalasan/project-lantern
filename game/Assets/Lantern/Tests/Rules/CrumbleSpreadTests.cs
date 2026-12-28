using System;
using System.Collections.Generic;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class CrumbleSpreadTests
    {
        private static readonly Block Stone = new Block(BlockKind.Stone);
        private static readonly Block Sick = Stone.Turned(Sickness.Crumble);
        private static readonly Spot Source = new Spot(31, 4), Target = new Spot(32, 4);
        private World world;
        private CrumbleSpread spread;

        [SetUp]
        public void TwoStonesAcrossAChunkEdge()
        {
            world = new World(70, 24);
            world[Source] = Sick;
            world[Target] = Stone;
            // Seed 33 wins the very first one-in-forty roll. No player or loaded Chunk is needed.
            spread = new CrumbleSpread(33);
        }

        private IReadOnlyList<Spot> Play(double seconds = 30) =>
            spread.Advance(world, seconds, spot => false, Array.Empty<Warm>());

        [Test]
        public void AtThirtySecondsOfPlayTheFarStoneTurns()
        {
            Assert.IsEmpty(Play(29.99));
            Assert.AreEqual(Stone, world[Target]);
            Assert.AreEqual(0, spread.Ticks);
            Assert.AreEqual(29.99, spread.Remainder);
            CollectionAssert.AreEqual(new[] { Target }, Play(0.01));
            Assert.AreEqual(Sick, world[Target]);
            Assert.AreEqual(1, spread.Ticks);
            Assert.AreEqual(0, spread.Remainder);
        }

        [Test]
        public void ReopeningUsesTheSavedTickAndOnlyTheRemainingPlayTime()
        {
            spread = new CrumbleSpread(143);
            Assert.IsEmpty(Play(52.5));
            Assert.AreEqual(1, spread.Ticks);
            Assert.AreEqual(22.5, spread.Remainder);
            spread = new CrumbleSpread(143, spread.Ticks, spread.Remainder);
            Assert.IsEmpty(Play(0));
            Assert.IsEmpty(Play(7.49));
            CollectionAssert.AreEqual(new[] { Target }, Play(0.01));
            Assert.AreEqual(2, spread.Ticks);
            Assert.AreEqual(0, spread.Remainder, 1e-12);
        }

        [TestCase(6UL)] // The next draw above the winning one.
        [TestCase(3UL)] // The last of the forty.
        public void AFailedRollDoesNotTurnEvenTheOnlyChoice(ulong seed)
        {
            spread = new CrumbleSpread(seed);
            Assert.IsEmpty(Play());
            Assert.AreEqual(Stone, world[Target]);
        }

        [Test]
        public void ANeighbourCanSpreadOnTheNextTickOfALongStep()
        {
            // Seed 2424 wins on the left stone in tick one and the middle stone in tick two.
            var last = new Spot(35, 4);
            world[last] = Stone;
            spread = new CrumbleSpread(2424);
            CollectionAssert.AreEqual(new[] { Target, last }, Play(61.25));
            Assert.AreEqual(Sick, world[last]);
            Assert.AreEqual(2, spread.Ticks);
            Assert.AreEqual(1.25, spread.Remainder);
        }

        [Test]
        public void ANewMarkHasNoRollUntilNextTime()
        {
            // Seed 3438 wins the first two rolls, with a choice draw between them.
            spread = new CrumbleSpread(3438);
            var last = new Spot(35, 4);
            world[last] = Stone;
            CollectionAssert.AreEqual(new[] { Target }, Play());
            Assert.AreEqual(Stone, world[last]);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void TwoWinningStonesShareAChoiceAndCanClaimASecondOne(bool two)
        {
            spread = new CrumbleSpread(3438);
            var right = new Spot(34, 4);
            var spare = new Spot(33, 4);
            world[right] = Sick;
            if (two)
                world[spare] = Stone;

            bool InBase(Spot at)
            {
                Assert.AreEqual(Stone, world[Target], "the whole tick sees the old ground");
                return false;
            }

            var changed = spread.Advance(world, 30, InBase, Array.Empty<Warm>());
            CollectionAssert.AreEqual(two ? new[] { Target, spare } : new[] { Target }, changed);
            Assert.AreEqual(Sick, world[Target]);
            Assert.AreEqual(two ? Sick : default(Block), world[spare]);
        }

        [Test]
        public void EachSourceRollsInRowThenColumnOrder()
        {
            // Only the second roll wins. Put down the higher row and the rightmost stone first.
            spread = new CrumbleSpread(107);
            world = new World(70, 10);
            foreach (var at in new[] { new Spot(5, 7), new Spot(60, 1), new Spot(50, 1), new Spot(35, 1), new Spot(20, 1) })
            {
                world[at] = Sick;
                world[new Spot(at.X + 1, at.Y)] = Stone;
            }
            CollectionAssert.AreEqual(new[] { new Spot(36, 1) }, Play());
        }

        [TestCase(2719, 28, 1)]
        [TestCase(33, 33, 1)]
        [TestCase(2979, 34, 7)]
        public void AWinningRollChoosesOneOfAllFortyEight(int seed, int x, int y)
        {
            // The first, sixth and last draws in the square, even at opposite diagonal corners.
            spread = new CrumbleSpread((ulong)seed);
            for (int row = 1; row <= 7; row++)
                for (int column = 28; column <= 34; column++)
                    world[new Spot(column, row)] = Stone;
            world[Source] = Sick;
            CollectionAssert.AreEqual(new[] { new Spot(x, y) }, Play());
            Assert.AreEqual(Sick, world[new Spot(x, y)]);
        }

        private static bool CanTurn(BlockKind kind) => kind switch
        {
            BlockKind.Stone or BlockKind.Rubble or BlockKind.Silt or BlockKind.BrassOre or
            BlockKind.HardStone or BlockKind.ColdIronOre or BlockKind.MeadowSoil or BlockKind.Snow or
            BlockKind.FrozenSoil or BlockKind.Ice or BlockKind.Sand or BlockKind.Sandstone or
            BlockKind.PackedSand => true,
            BlockKind.None or BlockKind.Frame or BlockKind.Timber or BlockKind.HouseTimber or
            BlockKind.Brick or BlockKind.Glass or BlockKind.CutSandstone or BlockKind.ClearIce => false,
            _ => throw new ArgumentException("Decide whether the Crumble can turn " + kind)
        };

        [Test]
        public void AWinningRollAgainstEveryGround([Values] BlockKind kind, [Values] bool placed)
        {
            Block before = placed ? default(Block).Placed(kind) : new Block(kind);
            world[Target] = before;
            bool turns = CanTurn(kind) && !placed;
            Assert.AreEqual(turns ? 1 : 0, Play().Count);
            Assert.AreEqual(turns ? before.Turned(Sickness.Crumble) : before, world[Target]);
        }

        [Test]
        public void TheWallBehindTheSlopeKeepsItsPaint()
        {
            Block slope = new Block(BlockKind.Silt, BlockShape.RisesLeft, WallKind.BuiltBrick).WallPainted(5);
            world[Target] = slope;
            CollectionAssert.AreEqual(new[] { Target }, Play());
            Assert.AreEqual(slope.Turned(Sickness.Crumble), world[Target]);
        }

        [TestCase(Sickness.Hush)]
        [TestCase(Sickness.Hurry)]
        [TestCase(Sickness.Crumble)]
        public void SickGroundIsNeverAChoice(Sickness sickness)
        {
            Block was = Stone.Turned(sickness);
            world[Target] = was;
            Assert.IsEmpty(Play());
            Assert.AreEqual(was, world[Target]);
        }

        [TestCase(Sickness.None)]
        [TestCase(Sickness.Hush)]
        [TestCase(Sickness.Hurry)]
        public void OnlyTheCrumbleSpreads(Sickness sickness)
        {
            world[Source] = Stone.Turned(sickness);
            Assert.IsEmpty(Play());
            Assert.AreEqual(Stone, world[Target]);
        }

        [Test]
        public void MarksOnOtherThingsDoNotSpread()
        {
            foreach (Block block in new[] { Stone.Placed(BlockKind.Stone), new Block(BlockKind.Timber),
                         Stone.Shaped(BlockShape.Platform), Stone.Switched(true) })
            {
                spread = new CrumbleSpread(33);
                world[Source] = block.Turned(Sickness.Crumble);
                Assert.IsEmpty(Play(), block.ToString());
            }
        }

        [Test]
        public void OnlySolidGroundInFrontOfTheWallCanTurn()
        {
            foreach (Block block in new[] { Stone.Shaped(BlockShape.Platform), Stone.Switched(true), Stone.Walled(WallKind.Stone).Dug() })
            {
                spread = new CrumbleSpread(33);
                world[Target] = block;
                Assert.IsEmpty(Play(), block.ToString());
                Assert.AreEqual(block, world[Target]);
            }
        }

        [Test]
        public void ABaseAloneProtectsBareStone()
        {
            Assert.IsEmpty(spread.Advance(world, 30, at => at == Target, Array.Empty<Warm>()));
            Assert.AreEqual(Stone, world[Target]);
            Assert.AreEqual(Sick, world[Source]);
        }

        [TestCase(12, 0, false)]
        [TestCase(-12, 0, false)]
        [TestCase(0, 12, false)]
        [TestCase(-13, 0, true)]
        [TestCase(8, 8, false)]
        [TestCase(9, 9, true)]
        public void TheLitCircleProtectsTheTargetByCentreDistance(int x, int y, bool turns)
        {
            var lamps = new[] { Warm.Lamp(1.5f, 1.5f), Warm.Lamp(Target.X + 0.5f + x, Target.Y + 0.5f + y) };
            Assert.AreEqual(turns ? 1 : 0, spread.Advance(world, 30, at => false, lamps).Count);
            Assert.AreEqual(turns ? Sick : Stone, world[Target]);
            Assert.AreEqual(Sick, world[Source]);
        }

        [TestCase(2, false, true)]
        [TestCase(2, true, true)]
        [TestCase(3, false, false)]
        [TestCase(3, true, false)]
        public void AcrossAWholeTrenchOrWallOfPlacedStone(int width, bool wall, bool turns)
        {
            world = new World(410, 7);
            var bank = new Spot(399, 3);
            var far = new Spot(400 + width, 3);
            world[bank] = Sick;
            world[far] = Stone;
            if (wall)
                for (int x = 400; x < far.X; x++)
                    for (int y = 0; y < world.Height; y++)
                        world[new Spot(x, y)] = Stone.Placed(BlockKind.Stone);
            Assert.AreEqual(turns ? 1 : 0, Play().Count);
            Assert.AreEqual(turns ? Sick : Stone, world[far]);
            Assert.AreEqual(Sick, world[bank]);
        }

        [Test]
        public void TheHundredAndFiftiethMarkOnSnowCountsAsSoonAsItTurns()
        {
            var objects = new WorldObjects(world);
            world[Target] = new Block(BlockKind.Snow);
            for (int i = 0; i < 148; i++)
                world[new Spot(10 + i % 40, 5 + i / 40)] = Sick;

            Assert.AreEqual(Sickness.None, LandTable.Real.At(world, objects, Source).Evil);
            CollectionAssert.AreEqual(new[] { Target }, Play());
            Assert.AreEqual(Sickness.Crumble, LandTable.Real.At(world, objects, Source).Evil);
        }

        [Test]
        public void AWinWithNoChoicesDoesNotTakeANeighbourDraw()
        {
            // Two winning rolls in a row when the first source stands alone at the World's edge.
            world[new Spot(0, 0)] = Sick;
            spread = new CrumbleSpread(1521);
            CollectionAssert.AreEqual(new[] { Target }, Play());
        }

        [Test]
        public void DoNotDrawFromTheProtectedChoices()
        {
            // Of three otherwise identical stones, the first is in a Base and the last under a lamp.
            var first = new Spot(30, 4);
            var last = new Spot(33, 4);
            world[first] = world[last] = Stone;
            var lamps = new[] { Warm.Lamp(45.5f, 4.5f) };
            CollectionAssert.AreEqual(new[] { Target }, spread.Advance(world, 30, at => at == first, lamps));
            Assert.AreEqual(Stone, world[first]);
            Assert.AreEqual(Stone, world[last]);
        }

        [Test]
        public void NoGroundDoesNotStopTheClock()
        {
            world[Source] = Stone;
            spread = new CrumbleSpread(143);
            Assert.IsEmpty(Play());
            world[Source] = Sick;
            CollectionAssert.AreEqual(new[] { Target }, Play());
        }

        [TestCase(-0.01)]
        [TestCase(double.NaN)]
        [TestCase(double.PositiveInfinity)]
        public void BadPlayTimeDoesNotMoveTheClock(double bad)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => Play(bad));
            Assert.AreEqual(0, spread.Ticks);
            Assert.AreEqual(0, spread.Remainder);
        }

        [TestCase(-1, 0)]
        [TestCase(1, -0.1)]
        [TestCase(1, 30)]
        [TestCase(1, double.NaN)]
        public void AClockAlwaysOpensBetweenTicks(int ticks, double remainder)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new CrumbleSpread(33, ticks, remainder));
        }

        [TestCase(50)]
        [TestCase(60)]
        public void ManyShortHostStepsDoNotDelayTheBoundary(int stepsPerSecond)
        {
            for (int i = 1; i < 30 * stepsPerSecond; i++)
                Play(1.0 / stepsPerSecond);
            Assert.AreEqual(0, spread.Ticks);
            Assert.AreEqual(Stone, world[Target]);
            CollectionAssert.AreEqual(new[] { Target }, Play(1.0 / stepsPerSecond));
            Assert.AreEqual(1, spread.Ticks);
            Assert.AreEqual(0, spread.Remainder, 1e-9);
            Assert.GreaterOrEqual(spread.Remainder, 0);
        }

        [Test]
        public void AnIdleCallCannotFinishEvenTheLastFractionOfATick()
        {
            spread = new CrumbleSpread(33, 0, 30 - 1e-12);
            Assert.IsEmpty(Play(0));
            Assert.AreEqual(0, spread.Ticks);
        }

        [Test]
        public void TakingAwayTheLightExposesTheSameGroundOnTheNextTick()
        {
            spread = new CrumbleSpread(41); // Both ticks win.
            var lamps = new List<Warm> { Warm.Lamp(44.5f, 4.5f) };
            Assert.IsEmpty(spread.Advance(world, 30, at => false, lamps));
            lamps.Clear();
            CollectionAssert.AreEqual(new[] { Target }, spread.Advance(world, 30, at => false, lamps));
            Assert.AreEqual(Sick, world[Target]);
        }

        [Test]
        public void TheLastCornerCanReachBackWithoutWrapping()
        {
            world = new World(7, 7);
            var near = new Spot(3, 3);
            world[new Spot(6, 6)] = Sick;
            world[near] = world[new Spot(0, 0)] = Stone;
            CollectionAssert.AreEqual(new[] { near }, Play());
        }
    }
}
