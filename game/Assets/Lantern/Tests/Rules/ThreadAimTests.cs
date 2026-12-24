using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>Which Block the thread takes: docs/sandbox/world.md, "Which Block it takes".</summary>
    public sealed class ThreadAimTests
    {
        private static readonly ThreadTuning Tuning = new ThreadTuning();

        private static World Empty() => new World(30, 20);

        private static void Put(World world, int x, int y, BlockKind kind = BlockKind.Stone,
            BlockShape shape = BlockShape.Full) => world[new Spot(x, y)] = new Block(kind, shape);

        private static World Row(World world, int y, BlockKind kind = BlockKind.Stone, BlockShape shape = BlockShape.Full)
        {
            for (int x = 0; x < world.Width; x++)
                Put(world, x, y, kind, shape);
            return world;
        }

        // With the mouse or right stick.
        private static ThreadChoice Point(World world, float x, float y, float aimX, float aimY, ThreadHold? held = null) =>
            ThreadAim.Choose(world, x, y, aimX, aimY, true, 1, Tuning, held);

        // Without: as Move is held.
        private static ThreadChoice Steer(World world, float x, float y, float steerX, float steerY, int facing = 1) =>
            ThreadAim.Choose(world, x, y, steerX, steerY, false, facing, Tuning, null);

        private static void Takes(ThreadChoice choice, int x, int y, CellSide side)
        {
            Assert.IsNotNull(choice.Hold, $"Nothing taken: {choice.Refusal} at {choice.RefusedAt}.");
            Assert.AreEqual((new Spot(x, y), side), (choice.Hold.Value.Spot, choice.Hold.Value.Side));
            Assert.AreEqual(ThreadRefusal.None, choice.Refusal);
        }

        private static void Refuses(ThreadChoice choice, ThreadRefusal why, int x, int y)
        {
            Assert.IsNull(choice.Hold, $"Taken: {choice.Hold?.Spot} {choice.Hold?.Side}.");
            Assert.AreEqual((why, new Spot(x, y)), (choice.Refusal, choice.RefusedAt));
        }

        private static void TakesNothing(ThreadChoice choice)
        {
            Assert.IsNull(choice.Hold, $"Taken: {choice.Hold?.Spot} {choice.Hold?.Side}.");
            Assert.AreEqual(ThreadRefusal.None, choice.Refusal);
        }

        [Test]
        public void TheNumbersOfTheRefusalsNeverChange()
        {
            CollectionAssert.AreEqual(
                new[] { "None=0", "NothingThere=1", "DoesNotHold=2", "Loose=3", "TooFar=4", "Covered=5", "AlreadyAnswered=6" },
                Enum.GetValues(typeof(ThreadRefusal)).Cast<ThreadRefusal>().Select(why => $"{why}={(int)why}"));
        }

        // What the Tether asset has for hooks, and what the sheet adds for Blocks.
        [Test]
        public void TheNumbersAreThoseOfTheHooksAndOfTheSheet()
        {
            string asset = File("game/Assets/Lantern/Settings/Tether.asset"), sheet = File("docs/sandbox/world.md");
            float Set(string name) => float.Parse(Found(asset, $@"\n  {name}: ([\d.]+)"), CultureInfo.InvariantCulture);
            float Said(string pattern) => float.Parse(Found(sheet, pattern), CultureInfo.InvariantCulture);

            Assert.AreEqual(Set("reach"), Tuning.Reach);
            Assert.AreEqual(Set("aimHelpDegrees"), Tuning.HelpDegrees);
            Assert.AreEqual(Set("looseAimDegrees"), Tuning.LooseDegrees);
            Assert.AreEqual(Set("nearnessWeight"), Tuning.NearnessWeight);
            Assert.AreEqual(Said(@"better by ([\d.]+) of today's score"), Tuning.Stickiness);
            Assert.AreEqual(Said(@"better by more than ([\d.]+), about"), Tuning.HookMargin);
        }

        [Test]
        public void AStoneCeilingIsHeldAtTheMiddleOfItsUnderside()
        {
            ThreadChoice choice = Point(Row(Empty(), 9), 10.5f, 5, 0, 1);

            Takes(choice, 10, 9, CellSide.Bottom);
            Assert.AreEqual((10.5f, 9f), (choice.Hold.Value.X, choice.Hold.Value.Y));
            // Straight at it, four of six Blocks away: the nearness counts half.
            Assert.AreEqual(0.5f * 4 / 6, choice.Score, 0.0001f);
        }

        [TestCase(BlockKind.Rubble)]
        [TestCase(BlockKind.Silt)]
        public void LooseGroundIsRefused(BlockKind kind)
        {
            Refuses(Point(Row(Empty(), 9, kind), 10.5f, 5, 0, 1), ThreadRefusal.Loose, 10, 9);
        }

        [TestCase(BlockKind.Stone)]
        [TestCase(BlockKind.Timber)]
        [TestCase(BlockKind.BrassOre)]
        [TestCase(BlockKind.HardStone)]
        [TestCase(BlockKind.ColdIronOre)]
        public void EveryFirmBlockHolds(BlockKind kind)
        {
            Takes(Point(Row(Empty(), 9, kind), 10.5f, 5, 0, 1), 10, 9, CellSide.Bottom);
        }

        [Test]
        public void AimedAtSiltBesideStoneItTakesTheStone()
        {
            World world = Row(Empty(), 9, BlockKind.Silt);
            Put(world, 12, 9);

            Takes(Point(world, 10.5f, 5, 0, 1), 12, 9, CellSide.Bottom);

            // With the stone 45 degrees off, past the help, it is the silt's reason.
            Put(world, 12, 9, BlockKind.Silt);
            Put(world, 14, 9);
            Refuses(Point(world, 10.5f, 5, 0, 1), ThreadRefusal.Loose, 10, 9);
        }

        [Test]
        public void ItReachesSixBlocks()
        {
            Takes(Point(Row(Empty(), 11), 10.5f, 5, 0, 1), 10, 11, CellSide.Bottom);
            Refuses(Point(Row(Empty(), 12), 10.5f, 5, 0, 1), ThreadRefusal.TooFar, 10, 12);
        }

        // A side 61 to 68 degrees off: within the rough aim's help, not within the mouse's.
        [Test]
        public void TheHelpIsWiderWithoutTheMouse()
        {
            World world = Empty();
            Put(world, 15, 7);

            TakesNothing(Point(world, 10.5f, 5, 0, 1));
            Assert.AreEqual(new Spot(15, 7), Steer(world, 10.5f, 5, 0.001f, 1).Hold?.Spot);
        }

        // 17 degrees off and 2.5 away against 13 degrees off and 4.7 away.
        [Test]
        public void TheNearerIsTakenThoughItIsALittleFurtherOffTheAim()
        {
            World world = Empty();
            Put(world, 9, 7);
            Put(world, 12, 9);

            Takes(Point(world, 10.5f, 5, 0.1f, 1), 9, 7, CellSide.Right);
        }

        [Test]
        public void ItIsSeenThroughAGapOneBlockWideAndNotPastItsEdge()
        {
            World world = Row(Empty(), 8, BlockKind.Silt);
            world[new Spot(10, 8)] = default;
            Put(world, 10, 10);

            Takes(Point(world, 10.5f, 5, 0, 1), 10, 10, CellSide.Bottom);
            // Still through the gap from a little to the side.
            Takes(Point(world, 11.7f, 5, -1.2f, 5), 10, 10, CellSide.Bottom);
            // From further out the silt is in the way, and it is what the aim meets.
            Refuses(Point(world, 12.5f, 5, -2, 5), ThreadRefusal.Loose, 11, 8);
        }

        // The aim reaches the stone past the corner of a silt Block, which hides the middle of both its sides.
        [Test]
        public void WhatIsHiddenIsCovered()
        {
            World world = Empty();
            Put(world, 10, 9);
            Put(world, 9, 8, BlockKind.Silt);

            Refuses(Point(world, 8.45f, 5, 2.45f, 4), ThreadRefusal.Covered, 10, 9);
        }

        [TestCase(BlockShape.CeilingRisesRight, 13f, 8f)]
        [TestCase(BlockShape.CeilingRisesLeft, 10f, 8f)]
        [TestCase(BlockShape.RisesRight, 10f, 11f)]
        [TestCase(BlockShape.RisesLeft, 13f, 11f)]
        public void ASlopeIsHeldOnItsSlantedFace(BlockShape shape, float x, float y)
        {
            World world = Empty();
            Put(world, 11, 9, shape: shape);

            ThreadChoice choice = Point(world, x, y, 11.5f - x, 9.5f - y);

            Takes(choice, 11, 9, CellSide.Slope);
            Assert.AreEqual((11.5f, 9.5f), (choice.Hold.Value.X, choice.Hold.Value.Y));
        }

        // The aim meets nothing: the reason is that of the Block whose side is the fewest degrees off it.
        [Test]
        public void TheReasonIsThatOfTheBlockNearestTheAim()
        {
            World world = Empty();
            Put(world, 12, 9, BlockKind.Silt);
            Put(world, 9, 12);

            Refuses(Point(world, 10.5f, 5, 0, 1), ThreadRefusal.TooFar, 9, 12);
            world[new Spot(9, 12)] = default;
            Refuses(Point(world, 10.5f, 5, 0, 1), ThreadRefusal.Loose, 12, 9);

            // Past the help there is nothing to say no to.
            world[new Spot(12, 9)] = default;
            Put(world, 16, 6, BlockKind.Silt);
            TakesNothing(Point(world, 10.5f, 5, 0, 1));
        }

        [Test]
        public void ABlockSwitchedOffIsNotThere()
        {
            World world = Empty();
            Put(world, 10, 9);
            world[new Spot(10, 9)] = world[new Spot(10, 9)].Switched(true);

            TakesNothing(Point(world, 10.5f, 5, 0, 1));
            TakesNothing(Point(world, 10.5f, 5, 0.2f, 1));
        }

        [Test]
        public void TheEdgeOfTheWorldHoldsNothing()
        {
            TakesNothing(Point(new World(30, 8), 10.5f, 5, 0, 1));
            TakesNothing(Point(Empty(), 1, 5, -1, 0));
            Takes(Point(Row(new World(30, 10), 9), 0.5f, 5, -0.2f, 1), 0, 9, CellSide.Bottom);
        }

        [Test]
        public void ItGoesThroughAPlatformAndHoldsNone()
        {
            World world = Row(Empty(), 7, shape: BlockShape.Platform);

            TakesNothing(Point(world, 10.5f, 5, 0, 1));
            Takes(Point(Row(world, 9), 10.5f, 5, 0, 1), 10, 9, CellSide.Bottom);
            // Downwards too.
            Takes(Point(Row(Row(Empty(), 7, shape: BlockShape.Platform), 4), 10.5f, 8.5f, 0, -1), 10, 4, CellSide.Top);
        }

        [Test]
        public void ItDoesNotFlicker()
        {
            World world = Row(Empty(), 9);
            ThreadHold held = Point(world, 10.9f, 5, 0, 1).Hold.Value;
            Assert.AreEqual(new Spot(10, 9), held.Spot);

            // A hair past the line between the two the other is a little better, and not enough.
            Assert.AreEqual(new Spot(11, 9), Point(world, 11.02f, 5, 0, 1).Hold?.Spot);
            Assert.AreEqual(new Spot(10, 9), Point(world, 11.02f, 5, 0, 1, held).Hold?.Spot);
            // Right under the other it is clearly better.
            Assert.AreEqual(new Spot(11, 9), Point(world, 11.5f, 5, 0, 1, held).Hold?.Spot);
        }

        [Test]
        public void WhatIsHeldIsNotKeptWhenItCanNoLongerBeTaken()
        {
            World world = Row(Empty(), 9);
            ThreadHold held = Point(world, 10.5f, 5, 0, 1).Hold.Value;

            Put(world, 10, 9, BlockKind.Silt);

            Assert.AreNotEqual(new Spot(10, 9), Point(world, 10.5f, 5, 0, 1, held).Hold?.Spot);
        }

        // The Game Designer's three: a runner under a ceiling four up.
        [Test]
        public void RunningWithoutAMouseItTakesTheCeilingAndNeverTheFloor()
        {
            World floor = Row(Empty(), 0);
            TakesNothing(Steer(floor, 10.5f, 1.5f, 1, 0));

            ThreadHold ceiling = Steer(Row(floor, 5), 10.5f, 1.5f, 1, 0).Hold.Value;
            Assert.AreEqual((5, CellSide.Bottom), (ceiling.Spot.Y, ceiling.Side));
            Assert.Greater(ceiling.X, 10.5f);

            Takes(Point(floor, 10.5f, 1.5f, 0, -1), 10, 0, CellSide.Top);
        }

        // Flat, downwards or not at all counts as forwards and up; upwards stays as steered.
        [TestCase(0f, 0f, 1, 1)]
        [TestCase(0f, 0f, -1, -1)]
        [TestCase(0f, -1f, 1, 1)]
        [TestCase(0f, -1f, -1, -1)]
        [TestCase(-0.7f, -0.7f, 1, -1)]
        [TestCase(1f, 0f, -1, 1)]
        public void WithoutAMouseFlatDownOrNothingMeansForwardsAndUp(float steerX, float steerY, int facing, int side)
        {
            ThreadHold hold = Steer(Row(Row(Empty(), 0), 5), 10.5f, 1.5f, steerX, steerY, facing).Hold.Value;

            Assert.AreEqual(5, hold.Spot.Y);
            Assert.AreEqual(side, Math.Sign(hold.X - 10.5f));
        }

        [Test]
        public void WithoutAMouseSteeringUpStaysAsSteered()
        {
            Takes(Steer(Row(Empty(), 6), 10.5f, 1.5f, 0.001f, 1), 10, 6, CellSide.Bottom);
        }

        // Passed over too when the aim runs right into it: whatever it is, and however far.
        [TestCase(BlockKind.Silt)]
        [TestCase(BlockKind.Rubble)]
        public void WithoutAMouseALooseLowStepOrSlopeIsNoReason(BlockKind kind)
        {
            World world = Row(Empty(), 0);
            Put(world, 13, 1, kind);
            TakesNothing(Steer(world, 10.5f, 1.5f, 1, 0.01f));

            World slope = Empty();
            Put(slope, 13, 2, kind, BlockShape.RisesRight);
            TakesNothing(Steer(slope, 10.5f, 1.5f, 3, 1));
            Refuses(Point(slope, 10.5f, 1.5f, 3, 1), ThreadRefusal.Loose, 13, 2);
        }

        [Test]
        public void WithoutAMouseALowStepOutOfReachIsNoReason()
        {
            World world = Row(Empty(), 0);
            Put(world, 18, 1);

            TakesNothing(Steer(world, 10.5f, 1.5f, 1, 0.01f));
            // With the mouse it is the reason, where there is no floor to take instead.
            world = Empty();
            Put(world, 18, 1);
            Refuses(Point(world, 10.5f, 1.5f, 1, 0.01f), ThreadRefusal.TooFar, 18, 1);
        }

        [TestCase(float.NaN, 1)]
        [TestCase(1, float.NaN)]
        [TestCase(float.PositiveInfinity, 0)]
        [TestCase(0, float.NegativeInfinity)]
        public void AnAimThatIsNoNumberTakesNothingAndRefusesNothing(float aimX, float aimY)
        {
            TakesNothing(Point(Empty(), 10.5f, 5, aimX, aimY));
            TakesNothing(Point(Row(Empty(), 9), 10.5f, 5, aimX, aimY));
        }

        [Test]
        public void AskingWhetherAHookWinsNeedsTheNumbers()
        {
            Assert.Throws<ArgumentNullException>(() => ThreadAim.HookWins(1, false, 1, false, null));
        }

        [Test]
        public void TheMouseWithNoDirectionCountsAsNoMouse()
        {
            Takes(Point(Row(Empty(), 5), 10.5f, 1.5f, 0, 0), 13, 5, CellSide.Bottom);
        }

        // Its end must be a Block above the player's middle.
        [Test]
        public void WithoutAMouseALowStepIsNotTaken()
        {
            World world = Row(Empty(), 0);
            Put(world, 13, 1);

            TakesNothing(Steer(world, 10.5f, 1.5f, 1, 0));
            // Nor is it a reason to say no, though the aim runs into it.
            TakesNothing(Steer(world, 10.5f, 1.5f, 1, 0.01f));
            Assert.AreEqual(new Spot(13, 1), Point(world, 10.5f, 1.5f, 3, 0).Hold?.Spot);
        }

        [Test]
        public void WithoutAMouseNoSideThatFacesUpIsTaken()
        {
            World world = Empty();
            Put(world, 13, 2, shape: BlockShape.RisesRight);

            TakesNothing(Steer(world, 10.5f, 1.5f, 1, 0));
            Takes(Point(world, 10.5f, 1.5f, 3, 1), 13, 2, CellSide.Slope);
        }

        // A hook or lamp post wins, unless the Block is better by more than the margin.
        [TestCase(1f, false, 0.8f, false, true)]
        [TestCase(1f, false, 0.7f, false, false)]
        [TestCase(1f, false, 0.8f, true, false)]
        [TestCase(1f, false, 0.85f, true, true)]
        [TestCase(1f, true, 0.7f, false, true)]
        [TestCase(1f, true, 0.6f, false, false)]
        public void AHookWinsOverABlockThatIsNotClearlyBetter(float hook, bool hookChosen, float block, bool blockChosen,
            bool wins)
        {
            Assert.AreEqual(wins, ThreadAim.HookWins(hook, hookChosen, block, blockChosen, Tuning));
        }

        // Dug, exchanged, hammered or switched off: is the cell still one that holds, on the side it is tied to?
        [Test]
        public void TheThreadHoldsOnOnlyWhileTheCellDoes()
        {
            World world = Empty();
            var spot = new Spot(10, 9);
            Put(world, 10, 9);
            bool Holds(CellSide side) => ThreadAim.Holds(world, spot, side).HasValue;

            Assert.IsTrue(Holds(CellSide.Left));
            Assert.IsFalse(Holds(CellSide.Slope));
            Assert.IsFalse(Holds((CellSide)9));
            world[spot] = world[spot].Dug();
            Assert.IsFalse(Holds(CellSide.Left));
            world[spot] = world[spot].Placed(BlockKind.Silt);
            Assert.IsFalse(Holds(CellSide.Left));
            world[spot] = world[spot].Placed(BlockKind.Timber);
            Assert.IsTrue(Holds(CellSide.Left));
            world[spot] = world[spot].Shaped(BlockShape.RisesRight);
            Assert.IsFalse(Holds(CellSide.Left));
            Assert.IsTrue(Holds(CellSide.Right));
            Assert.IsTrue(Holds(CellSide.Slope));
            world[spot] = world[spot].Shaped(BlockShape.Platform);
            Assert.IsFalse(Holds(CellSide.Bottom));
            world[spot] = world[spot].Shaped(BlockShape.Full).Switched(true);
            Assert.IsFalse(Holds(CellSide.Bottom));
            Assert.IsNull(ThreadAim.Holds(world, new Spot(-1, 5), CellSide.Right));
        }

        // Where a side is, on every shape: its middle.
        [TestCase(BlockShape.Full, CellSide.Left, 10f, 9.5f)]
        [TestCase(BlockShape.Full, CellSide.Right, 11f, 9.5f)]
        [TestCase(BlockShape.Full, CellSide.Top, 10.5f, 10f)]
        [TestCase(BlockShape.Full, CellSide.Bottom, 10.5f, 9f)]
        [TestCase(BlockShape.Half, CellSide.Top, 10.5f, 9.5f)]
        [TestCase(BlockShape.Half, CellSide.Left, 10f, 9.25f)]
        [TestCase(BlockShape.RisesLeft, CellSide.Slope, 10.5f, 9.5f)]
        public void TheThreadEndsAtTheMiddleOfTheSide(BlockShape shape, CellSide side, float x, float y)
        {
            World world = Empty();
            Put(world, 10, 9, shape: shape);

            ThreadHold hold = ThreadAim.Holds(world, new Spot(10, 9), side).Value;

            Assert.AreEqual((x, y, side, new Spot(10, 9)), (hold.X, hold.Y, hold.Side, hold.Spot));
        }

        // Every aim from 360 directions, against a slow count of every side there is, in small rough Worlds.
        [Test]
        public void ItTakesWhatASlowCountOfAllSidesWouldTake()
        {
            var random = new Random(41);
            int taken = 0, none = 0;
            for (int round = 0; round < 25; round++)
            {
                World world = Rough(random);
                float x, y;
                do
                {
                    x = 6 + (float)random.NextDouble() * 8;
                    y = 6 + (float)random.NextDouble() * 8;
                }
                while (IsNear(world, x, y));
                // Which sides there are, and how well each is seen, is the same for every aim.
                List<(Spot Spot, CellSide Side, float X, float Y)> sides = Sides(world, x, y);
                var thin = sides.ToDictionary(one => (one.Spot, one.Side), one => SlowlySeen(world, x, y, one, 0.001f));
                // With room to spare also means not seen edge-on: that side's own Block may be in the way.
                var faced = new HashSet<(Spot, CellSide, float, float)>(Sides(world, x, y, 0.02f));
                var wide = sides.ToDictionary(one => (one.Spot, one.Side),
                    one => faced.Contains(one) && SlowlySeen(world, x, y, one, 0.02f));

                for (int degrees = 0; degrees < 360; degrees++)
                {
                    double turn = degrees * Math.PI / 180;
                    float aimX = (float)Math.Cos(turn), aimY = (float)Math.Sin(turn);
                    ThreadChoice choice = Point(world, x, y, aimX, aimY);
                    string what = $"round {round}, {degrees} degrees from {x}, {y}";

                    double Score((Spot Spot, CellSide Side, float X, float Y) one)
                    {
                        double toX = one.X - x, toY = one.Y - y, away = Math.Sqrt(toX * toX + toY * toY);
                        double off = Math.Acos(Math.Max(-1, Math.Min(1, (toX * aimX + toY * aimY) / away))) * 180 / Math.PI;
                        return away <= 6 && off <= 40 ? off / 40 + 0.5 * away / 6 : double.MaxValue;
                    }

                    // The best of the sides that are seen with room to spare.
                    double best = sides.Where(one => wide[(one.Spot, one.Side)]).Select(Score)
                        .DefaultIfEmpty(double.MaxValue).Min();
                    if (choice.Hold is ThreadHold hold)
                    {
                        taken++;
                        Assert.IsTrue(thin.TryGetValue((hold.Spot, hold.Side), out bool seen) && seen, $"{what}: {hold.Spot} {hold.Side} is not to be seen");
                        double score = Score(sides.Single(one => one.Spot == hold.Spot && one.Side == hold.Side));
                        Assert.AreEqual(score, choice.Score, 0.001, what);
                        Assert.LessOrEqual(score, best + 0.001, what);
                    }
                    else
                    {
                        none++;
                        Assert.AreEqual(double.MaxValue, best, $"{what}: there is a side to take");
                    }
                }
            }
            Assert.Greater(taken, 1000);
            Assert.Greater(none, 100);
        }

        // The choice is made in every picture. A generous bound: it catches only what has gone badly wrong.
        [Test]
        public void ItIsQuickEnoughToAskInEveryPicture()
        {
            var random = new Random(42);
            World world = Rough(random);
            ThreadHold? held = null;
            var watch = Stopwatch.StartNew();

            for (int frame = 0; frame < 2000; frame++)
                held = Point(world, 10 + (float)Math.Sin(frame * 0.01) * 3, 10, (float)Math.Cos(frame * 0.02),
                    (float)Math.Sin(frame * 0.02), held).Hold;

            Assert.Less(watch.ElapsedMilliseconds, 6000);
        }

        // Asked in every picture, so nothing may be left behind for the collector: neither when something is taken nor
        // when a reason is looked for.
        [Test]
        public void AskingInEveryPictureMakesNoGarbage()
        {
            World taken = Row(Empty(), 9), refused = Row(Empty(), 9, BlockKind.Silt), nothing = Empty();
            ThreadHold? held = Point(taken, 10.9f, 5, 0, 1).Hold;

            Assert.AreEqual(0, GarbageOf(() =>
            {
                Point(taken, 11.02f, 5, 0, 1, held);
                Point(refused, 10.5f, 5, 0, 1);
                Point(nothing, 10.5f, 5, 0, 1);
                Steer(taken, 10.5f, 5, 1, 0);
            }));
        }

        // The fewest bytes left behind by a hundred calls, of a few goes: the runtime leaves some of its own now and then.
        private static long GarbageOf(Action call)
        {
            long least = long.MaxValue;
            for (int round = 0; round < 5; round++)
            {
                call();
                long before = GC.GetAllocatedBytesForCurrentThread();
                for (int i = 0; i < 100; i++)
                    call();
                least = Math.Min(least, GC.GetAllocatedBytesForCurrentThread() - before);
            }
            return least;
        }

        private static World Rough(Random random)
        {
            var world = new World(20, 20);
            BlockKind[] kinds = { BlockKind.Stone, BlockKind.Stone, BlockKind.Timber, BlockKind.Silt };
            for (int x = 0; x < 20; x++)
                for (int y = 0; y < 20; y++)
                    if (random.Next(100) < 12)
                        world[new Spot(x, y)] = new Block(kinds[random.Next(kinds.Length)], (BlockShape)random.Next(7));
            return world;
        }

        private static bool IsNear(World world, float x, float y)
        {
            for (int i = -1; i <= 1; i++)
                for (int j = -1; j <= 1; j++)
                    if (world[new Spot((int)x + i, (int)y + j)].Kind != BlockKind.None)
                        return true;
            return false;
        }

        // Every side of every Block that holds, that the place is this far in front of: its corners said over again here.
        private static List<(Spot, CellSide, float, float)> Sides(World world, float x, float y, float inFront = 0)
        {
            var sides = new List<(Spot, CellSide, float, float)>();
            for (int cx = 0; cx < world.Width; cx++)
                for (int cy = 0; cy < world.Height; cy++)
                {
                    Block block = world[new Spot(cx, cy)];
                    if (block.Kind == BlockKind.None || block.Kind == BlockKind.Silt || block.Shape == BlockShape.Platform)
                        continue;
                    void Add(CellSide side, float u, float v, float outX, float outY)
                    {
                        if ((x - cx - u) * outX + (y - cy - v) * outY > inFront)
                            sides.Add((new Spot(cx, cy), side, cx + u, cy + v));
                    }
                    BlockShape shape = block.Shape;
                    float top = shape == BlockShape.Half ? 0.5f : 1;
                    if (shape != BlockShape.RisesRight && shape != BlockShape.CeilingRisesLeft)
                        Add(CellSide.Left, 0, top / 2, -1, 0);
                    if (shape != BlockShape.RisesLeft && shape != BlockShape.CeilingRisesRight)
                        Add(CellSide.Right, 1, top / 2, 1, 0);
                    if (shape != BlockShape.CeilingRisesRight && shape != BlockShape.CeilingRisesLeft)
                        Add(CellSide.Bottom, 0.5f, 0, 0, -1);
                    if (shape != BlockShape.RisesRight && shape != BlockShape.RisesLeft)
                        Add(CellSide.Top, 0.5f, top, 0, 1);
                    if (shape == BlockShape.RisesRight)
                        Add(CellSide.Slope, 0.5f, 0.5f, -1, 1);
                    if (shape == BlockShape.RisesLeft)
                        Add(CellSide.Slope, 0.5f, 0.5f, 1, 1);
                    if (shape == BlockShape.CeilingRisesRight)
                        Add(CellSide.Slope, 0.5f, 0.5f, 1, -1);
                    if (shape == BlockShape.CeilingRisesLeft)
                        Add(CellSide.Slope, 0.5f, 0.5f, -1, -1);
                }
            return sides;
        }

        // Nothing but the Block itself comes within this of the straight line to its side. The very end of the line is
        // left out: the middle of a side may be where a half Block beside it ends.
        private static bool SlowlySeen(World world, float x, float y, (Spot Spot, CellSide Side, float X, float Y) side,
            float within)
        {
            double length = Math.Sqrt((side.X - x) * (side.X - x) + (side.Y - y) * (side.Y - y));
            if (length > 6)
                return false;
            // The World without the Block itself and without Platforms.
            var without = new World(world.Width, world.Height);
            for (int cx = 0; cx < world.Width; cx++)
                for (int cy = 0; cy < world.Height; cy++)
                {
                    var spot = new Spot(cx, cy);
                    if (spot != side.Spot && world[spot].Shape != BlockShape.Platform)
                        without[spot] = world[spot];
                }
            // Stepping along, and asking the cast only whether a circle standing still touches something.
            double way = (length - within - 0.001) / length;
            int steps = (int)(length / 0.01) + 1;
            for (int i = 0; i <= steps; i++)
            {
                float atX = (float)(x + (side.X - x) * way * i / steps), atY = (float)(y + (side.Y - y) * way * i / steps);
                if (CellCast.First(without, atX, atY, atX, atY, within, false) != null)
                    return false;
            }
            return true;
        }

        private static string Found(string text, string pattern)
        {
            Match match = Regex.Match(text, pattern);
            Assert.IsTrue(match.Success, $"No {pattern} found.");
            return match.Groups[1].Value;
        }

        // A file of the repository, found upwards from this very file. Without the sources the test is skipped.
        private static string File(string path, [CallerFilePath] string here = "")
        {
            for (var folder = new FileInfo(Path.GetFullPath(here)).Directory; folder != null; folder = folder.Parent)
            {
                string file = Path.Combine(folder.FullName, path);
                if (System.IO.File.Exists(file))
                    return System.IO.File.ReadAllText(file).Replace("\r\n", "\n");
                if (Directory.Exists(Path.Combine(folder.FullName, "game", "Assets")))
                    Assert.Fail($"{file} is missing.");
            }
            Assert.Ignore($"The sources are not here, so there is no {path} to compare with.");
            return null;
        }
    }
}
