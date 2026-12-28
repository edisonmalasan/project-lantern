using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>
    /// Walking by the World's numbers (decision 77, docs/sandbox/unity-side.md, U2). The Runner below steps as
    /// LanternMovement.FixedUpdate does, with the numbers of Movement.asset, and asks GridMover where LanternMovement
    /// asks Unity's box cast. Its formulas are a copy, without pushes, control and swing speed. The distances it expects
    /// are those of the PlayMode MovementTests.
    /// </summary>
    public sealed class GridMoverTests
    {
        private const float Dt = 0.02f, Half = 0.4f;
        // The first Spot row above the floor of the flat World, and where the middle of somebody standing on it is.
        private const int Floor = 10;
        private const float Rest = Floor + Half;

        private World world;
        private WorldObjects objects;
        private GridMover mover;

        [SetUp]
        public void AFlatWorld() => Make(200, 60);

        private void Make(int width, int height)
        {
            world = new World(width, height);
            objects = new WorldObjects(world);
            mover = new GridMover(world, objects);
            Fill(0, 0, width - 1, Floor - 1);
        }

        private void Fill(int left, int bottom, int right, int top, BlockShape shape = BlockShape.Full,
            BlockKind kind = BlockKind.Stone)
        {
            for (int y = bottom; y <= top; y++)
                for (int x = left; x <= right; x++)
                    world[new Spot(x, y)] = new Block(kind, shape);
        }

        private static Body At(float x, float y = Rest) => new Body(x, y, 2 * Half, 2 * Half);

        private static void AssertAt(float x, float y, Body body, string what = null)
        {
            Assert.AreEqual(x, body.X, 0.005f, what);
            Assert.AreEqual(y, body.Y, 0.005f, what);
        }

        // ---- Wider on the same feet

        [TestCase(20.5f, 20.5f)]
        [TestCase(20.4f, 20.5f)] // The wall at the left ends at 20.
        [TestCase(20.45f, 20.5f)]
        [TestCase(25.6f, 25.5f)] // The one at the right begins at 26.
        [TestCase(23f, 23f)]
        public void WidenedMovesAsLittleAsAWallAsksFor(float x, float becomes)
        {
            Fill(19, Floor, 19, Floor + 3);
            Fill(26, Floor, 26, Floor + 3);
            Body? wide = mover.Widened(new Body(x, Floor + 0.5f, 0.8f, 1), 1);
            Assert.AreEqual((1f, 1f, Floor + 0.5f), (wide.Value.Width, wide.Value.Height, wide.Value.Y));
            Assert.AreEqual(becomes, wide.Value.X, 0.011f);
            Assert.IsTrue(mover.IsFree(wide.Value));
        }

        [Test]
        public void WidenedNeedsRoomBesideTheBoxAndNeverLooksBeyondAWall()
        {
            Fill(19, Floor, 19, Floor + 3);
            Fill(21, Floor, 21, Floor + 3);
            var body = new Body(20.5f, Floor + 0.5f, 0.8f, 1);
            Assert.AreEqual(20.5f, mover.Widened(body, 1)?.X);
            Assert.IsNull(mover.Widened(body, 1.2f));
            Assert.AreEqual(body, mover.Widened(body, 0.8f));
        }

        [TestCase(BlockShape.RisesRight, 20.4f)]
        [TestCase(BlockShape.RisesLeft, 20.6f)]
        public void WidenedOnASlopeMovesTowardsItsLowSide(BlockShape shape, float becomes)
        {
            Fill(20, Floor, 20, Floor, shape);
            Body? wide = mover.Widened(new Body(20.5f, Floor + 1.4f, 0.8f, 1), 1);
            Assert.AreEqual(becomes, wide.Value.X, 0.011f);
            Assert.IsTrue(mover.StandsOn(wide.Value, Body.Touch, false));
        }

        // ---- As today's movement, on flat ground

        [Test]
        public void RunningCoversWhatItDoesToday()
        {
            var runner = new Runner(mover, At(20));
            for (int i = 0; i < 50; i++)
            {
                runner.Step(move: 1);
                Assert.AreEqual(Rest, runner.Body.Y, 0.002f, $"step {i}");
                Assert.IsTrue(runner.Grounded, $"step {i}");
            }
            Assert.AreEqual(runner.N("runSpeed"), runner.Body.X - 20, 0.7f, "one second of running");
            Assert.AreEqual(runner.N("runSpeed"), runner.Vx);
            for (int i = 0; i < 15; i++)
                runner.Step();
            Assert.AreEqual(0f, runner.Vx, "stops");
        }

        [Test]
        public void AJumpReachesTheHeightAndTheApexTimeOfTheNumbers()
        {
            (float full, int toApex) = Jump(holdSteps: 40);
            (float tap, _) = Jump(holdSteps: 1);
            var runner = new Runner(mover, At(20));

            Assert.AreEqual(runner.N("jumpHeight"), full, 0.1f, "held jump height");
            Assert.AreEqual(runner.N("timeToApex") / Dt, toApex, 1.5f, "steps to the top");
            Assert.That(tap, Is.InRange(0.15f * full, 0.5f * full), "tapped jump height");
        }

        private (float height, int toApex) Jump(int holdSteps)
        {
            var runner = new Runner(mover, At(20));
            runner.Step();
            float highest = runner.Body.Y;
            int top = 0;
            for (int i = 0; i < 100; i++)
            {
                runner.Step(jumpPressed: i == 0, jumpHeld: i < holdSteps);
                if (runner.Body.Y > highest)
                    (highest, top) = (runner.Body.Y, i + 1);
            }
            AssertAt(20, Rest, runner.Body, "down again, flush on the floor");
            return (highest - Rest, top);
        }

        [Test]
        public void ADashGoesAsFarAsTodayAndStaysLevel()
        {
            var runner = new Runner(mover, At(20, 30));
            int steps = (int)Math.Round(runner.N("dashTime") / Dt);
            runner.Step(move: 1, dashPressed: true);
            for (int i = 1; i < steps; i++)
                runner.Step(move: 1);

            Assert.AreEqual(runner.N("dashSpeed") * runner.N("dashTime"), runner.Body.X - 20, 0.3f, "dash distance");
            Assert.AreEqual(30, runner.Body.Y, 0.001f, "no falling during a dash");
        }

        [Test]
        public void TheFastestFallLandsOnTheFloorAndNotInIt()
        {
            var runner = new Runner(mover, At(20, 58));
            for (int i = 0; i < 200; i++)
                runner.Step();
            Assert.AreEqual(-runner.N("maxFallSpeed"), runner.FastestFall, 0.001f);
            AssertAt(20, Rest, runner.Body);
            Assert.IsTrue(runner.Grounded);
        }

        [Test]
        public void AWallStopsRunningAndDashingFlush()
        {
            Fill(30, Floor, 30, Floor + 8);
            var runner = new Runner(mover, At(22));
            for (int i = 0; i < 80; i++)
                runner.Step(move: 1);
            runner.Step(move: 1, dashPressed: true);
            for (int i = 0; i < 10; i++)
                runner.Step(move: 1);
            AssertAt(30 - Half, Rest, runner.Body);
        }

        [Test]
        public void TheJointsOfFlatGroundNeverStopAnybody()
        {
            var runner = new Runner(mover, At(2));
            float before = 2;
            for (int i = 0; i < 1500; i++)
            {
                runner.Step(move: 1, dashPressed: i % 60 == 59);
                Assert.Greater(runner.Body.X, before, $"step {i}");
                Assert.AreEqual(Rest, runner.Body.Y, 0.002f, $"step {i}");
                before = runner.Body.X;
                if (before > 190)
                    break;
            }
            Assert.Greater(before, 190);
        }

        [Test]
        public void NothingIsPassedThroughHoweverFastItMoves()
        {
            Fill(30, Floor, 30, Floor + 8);
            Fill(40, 30, 60, 30);

            Body body = mover.Across(At(22), 50, true, false, out bool blocked);
            Assert.IsTrue(blocked);
            AssertAt(30 - Half, Rest, body, "a wall of one Block");

            body = mover.UpOrDown(At(50, 50), -45, false, out blocked);
            Assert.IsTrue(blocked);
            AssertAt(50, 31 + Half, body, "a floor of one Block");

            body = mover.UpOrDown(At(50, 20), 45, false, out blocked);
            AssertAt(50, 30 - Half, body, "a ceiling of one Block");
        }

        // ---- Steps and slopes

        [Test]
        public void ASquareStepStopsAWalkerAsAWallDoes()
        {
            Fill(30, Floor, 40, Floor);
            var runner = new Runner(mover, At(22));
            for (int i = 0; i < 80; i++)
                runner.Step(move: 1);
            AssertAt(30 - Half, Rest, runner.Body);
        }

        // A hill of three Blocks with a cut slope at each step, and its mirror image: side is the way up.
        private void Hill(int side)
        {
            for (int step = 0; step < 3; step++)
            {
                int foot = side > 0 ? 30 + step : 70 - step;
                world[new Spot(foot, Floor + step)] =
                    new Block(BlockKind.Stone, side > 0 ? BlockShape.RisesRight : BlockShape.RisesLeft);
                Fill(Math.Min(foot + side, foot + side * 8), Floor + step, Math.Max(foot + side, foot + side * 8), Floor + step);
            }
        }

        [Test]
        public void AFloorSlopeIsWalkedUpAndDownWithTheFeetOnIt([Values(1, -1)] int side, [Values] bool dashes)
        {
            Hill(side);
            float start = side > 0 ? 24 : 77;
            var runner = new Runner(mover, At(start));
            for (int i = 0; i < 70; i++)
            {
                runner.Step(move: side, dashPressed: dashes && i == 30);
                Assert.IsTrue(runner.Grounded, $"up, step {i} at {runner.Body.X}, {runner.Body.Y}");
                Assert.IsTrue(mover.IsFree(runner.Body), $"up, step {i}");
                if ((runner.Body.X - (side > 0 ? 35 : 66)) * side > 0)
                    break;
            }
            Assert.AreEqual(Floor + 3 + Half, runner.Body.Y, 0.005f, "on top");

            for (int i = 0; i < 100; i++)
            {
                runner.Step(move: -side, dashPressed: dashes && i == 20);
                Assert.IsTrue(runner.Grounded || runner.Dashing, $"down, step {i} at {runner.Body.X}, {runner.Body.Y}");
                Assert.IsTrue(mover.IsFree(runner.Body), $"down, step {i}");
                if ((runner.Body.X - start) * side < 0)
                    break;
            }
            Assert.AreEqual(Rest, runner.Body.Y, 0.005f, "and at the bottom");
        }

        [Test]
        public void OnASlopeTheBoxRestsOnItsHigherCorner()
        {
            world[new Spot(30, Floor)] = new Block(BlockKind.Stone, BlockShape.RisesRight);
            Body body = mover.UpOrDown(At(30.2f, 20), -15, false, out _);
            AssertAt(30.2f, Floor + 0.6f + Half, body);
        }

        [Test]
        public void ACeilingSlopeStopsAHeadWhereItMeetsIt()
        {
            // Solid above the line from (30, 10) to (31, 11). The head of somebody standing is at 10.8.
            world[new Spot(30, Floor)] = new Block(BlockKind.Stone, BlockShape.CeilingRisesRight);

            Body fromTheHighSide = mover.Across(At(33), -5, true, false, out bool blocked);
            Assert.IsTrue(blocked);
            AssertAt(30.8f + Half, Rest, fromTheHighSide);

            Body fromTheLowSide = mover.Across(At(27), 5, true, false, out blocked);
            Assert.IsTrue(blocked);
            AssertAt(30 - Half, Rest, fromTheLowSide);

            // Jumping into one from below: the side of the head over the lower part stops first.
            world[new Spot(50, Floor + 3)] = new Block(BlockKind.Stone, BlockShape.CeilingRisesLeft);
            Body jumped = mover.UpOrDown(At(50.3f), 5, false, out blocked);
            Assert.IsTrue(blocked);
            AssertAt(50.3f, Floor + 3 + 0.3f - Half, jumped);
        }

        [Test]
        public void AHalfBlockStopsAWalkerAndCarriesWhoJumpsOntoIt()
        {
            Fill(30, Floor, 40, Floor, BlockShape.Half);
            Body walked = mover.Across(At(27), 5, true, false, out bool blocked);
            Assert.IsTrue(blocked);
            AssertAt(30 - Half, Rest, walked);

            Body landed = mover.UpOrDown(At(35, 15), -10, false, out _);
            AssertAt(35, Floor + 0.5f + Half, landed);
        }

        [Test]
        public void NothingButASlopeLiftsAnybody()
        {
            Fill(30, Floor, 30, Floor);
            // In the air, the feet a tenth of a Block under the top of the ledge.
            Body body = mover.Across(At(29, Floor + 0.9f + Half), 1, false, false, out bool blocked);
            Assert.IsTrue(blocked);
            AssertAt(30 - Half, Floor + 0.9f + Half, body);
        }

        // ---- Platforms

        [Test]
        public void APlatformIsJumpedThroughFromBelowAndStoodOn()
        {
            Fill(10, Floor + 2, 40, Floor + 2, BlockShape.Platform);
            var runner = new Runner(mover, At(20));
            runner.Step();
            for (int i = 0; i < 80; i++)
                runner.Step(jumpPressed: i == 0, jumpHeld: true);
            AssertAt(20, Floor + 3 + Half, runner.Body);
            Assert.IsTrue(runner.Grounded);

            // Off its end they fall to the floor.
            for (int i = 0; i < 200 && runner.Body.X < 43; i++)
                runner.Step(move: 1);
            for (int i = 0; i < 40; i++)
                runner.Step();
            Assert.AreEqual(Rest, runner.Body.Y, 0.005f);
        }

        [Test]
        public void APlatformIsDroppedThroughOnlyWhenAsked()
        {
            Fill(10, Floor + 2, 40, Floor + 2, BlockShape.Platform);
            var runner = new Runner(mover, At(20, Floor + 3 + Half));
            for (int i = 0; i < 20; i++)
                runner.Step(move: i < 10 ? 1 : 0);
            Assert.AreEqual(Floor + 3 + Half, runner.Body.Y, 0.005f, "stays");

            for (int i = 0; i < 8; i++)
                runner.Step(drop: true);
            for (int i = 0; i < 40; i++)
                runner.Step();
            Assert.AreEqual(Rest, runner.Body.Y, 0.005f, "on the floor under it");
        }

        // ---- What changes under somebody

        [Test]
        public void ABlockPlacedWhereSomebodyStandsPushesThemToTheNearestFreePlace()
        {
            Body body = At(20.5f);
            Assert.AreEqual(body.X, mover.PushedOut(body).X, "free already");

            world[new Spot(20, Floor)] = new Block(BlockKind.Stone);
            Assert.IsFalse(mover.IsFree(body));
            Body pushed = mover.PushedOut(body);
            Assert.IsTrue(mover.IsFree(pushed));
            Assert.LessOrEqual(Math.Abs(pushed.X - body.X) + Math.Abs(pushed.Y - body.Y), 1.05f);

            // A Block that only reaches their side pushes them sideways and not up.
            world[new Spot(20, Floor)] = default;
            world[new Spot(21, Floor)] = new Block(BlockKind.Stone);
            pushed = mover.PushedOut(At(20.7f));
            AssertAt(20.6f, Rest, pushed);

            // In the open, with every way as short as the others, up comes first.
            world[new Spot(50, 30)] = new Block(BlockKind.Stone);
            AssertAt(50.5f, 31 + Half, mover.PushedOut(At(50.5f, 30.5f)));
        }

        [Test]
        public void WhoIsInTheAirDoesNotSnapToTheGround()
        {
            Body body = mover.Across(At(20, Rest + 0.15f), 1, false, false, out _);
            AssertAt(21, Rest + 0.15f, body);
        }

        [Test]
        public void ABlockDugFromUnderSomebodyLetsThemFall()
        {
            var runner = new Runner(mover, At(20.5f));
            runner.Step();
            Fill(20, Floor - 4, 20, Floor - 1, kind: BlockKind.None);
            Fill(19, Floor - 4, 21, Floor - 1, kind: BlockKind.None);
            for (int i = 0; i < 40; i++)
                runner.Step();
            AssertAt(20.5f, Rest - 4, runner.Body);
        }

        [Test]
        public void AShutDoorIsSolidAndTheWorldHasEdges()
        {
            objects.Put(new WorldObject(ObjectKind.Door, new Spot(30, Floor)));
            Body body = mover.Across(At(25), 8, true, false, out bool blocked);
            Assert.IsTrue(blocked);
            AssertAt(30 - Half, Rest, body);

            body = mover.Across(At(5), -20, true, false, out blocked);
            Assert.IsTrue(blocked);
            AssertAt(Half, Rest, body);
        }

        [Test]
        public void ABoxAcrossAChunkEdgeWaitsUntilTheBlockInsideItArrives()
        {
            var mine = new World(200, 60);
            var myObjects = new WorldObjects(mine);
            var arrived = new ArrivedChunks(mine, myObjects);
            var sender = new ChunkSender(world, objects);
            var guests = new GridMover(mine, myObjects, arrived);
            world[new Spot(32, Floor)] = new Block(BlockKind.Stone);
            arrived.Receive(new Chunk(0, 0), sender.Next(At(20), 100, out _));

            // Half a body to the left is free, but the right half is still in unknown ground.
            Body across = At(32);
            Assert.IsFalse(guests.IsFree(across));
            Assert.IsTrue(guests.IsFree(At(32 - Half)));
            AssertAt(32, Rest, guests.PushedOut(across), "held while the next Chunk is missing");

            arrived.Receive(new Chunk(1, 0), sender.Next(across, 101, out _));
            AssertAt(32 - Half, Rest, guests.PushedOut(across), "pushed left by the Block that arrived");
        }

        [Test]
        public void GroundThatHasNotArrivedIsSolidAndNobodyIsPushedOutOfIt()
        {
            var mine = new World(200, 60);
            var myObjects = new WorldObjects(mine);
            var arrived = new ArrivedChunks(mine, myObjects);
            var sender = new ChunkSender(world, objects);
            var guests = new GridMover(mine, myObjects, arrived);
            // The Chunk they stand in, columns 0 to 31, rows 0 to 31.
            arrived.Receive(new Chunk(0, 0), sender.Next(At(20), 100, out Chunk chunk));
            Assert.AreEqual(new Chunk(0, 0), chunk);

            Body body = guests.Across(At(20), 20, true, false, out bool blocked);
            Assert.IsTrue(blocked);
            AssertAt(32 - Half, Rest, body);

            Body there = At(40);
            Assert.AreEqual((there.X, there.Y), (guests.PushedOut(there).X, guests.PushedOut(there).Y), "held, not pushed");

            // Who only touches it, on their right or over their head, is not in it: a Block put on them pushes them out.
            mine[new Spot(31, Floor)] = new Block(BlockKind.Stone);
            Assert.IsFalse(guests.IsFree(body));
            Assert.IsTrue(guests.IsFree(guests.PushedOut(body)), "flush with it on the right");

            Body under = guests.UpOrDown(At(20), 30, false, out blocked);
            Assert.IsTrue(blocked);
            AssertAt(20, 32 - Half, under);
            mine[new Spot(20, 31)] = new Block(BlockKind.Stone);
            Assert.IsFalse(guests.IsFree(under));
            Assert.IsTrue(guests.IsFree(guests.PushedOut(under)), "flush with it overhead");
        }

        // ---- Ten minutes of anything

        private static readonly WorldRecipe Recipe = WorldRecipe.First;

        [Test]
        public void TenMinutesOfRandomMovesInTheFixedWorld()
        {
            SavedWorld feel = FeelWorld.New(Guid.NewGuid(), "Feel");
            (world, objects) = (feel.World, feel.Objects);
            mover = new GridMover(world, objects);
            Body start = Waking.Place(world, objects, new Spot[0], 2 * Half, 2 * Half);

            TenMinutes("the fixed World", new Random(1), start);
        }

        [Test]
        public void TenMinutesOfRandomMovesInAMadeWorld([Values(1, 2)] int seed)
        {
            MadeWorld made = WorldMaker.Make((ulong)seed, Recipe);
            world = made.World;
            objects = new WorldObjects(world);
            mover = new GridMover(world, objects);
            var random = new Random(seed);
            Spot start = made.Plan.Start;
            // Some natural floor steps cut, and Platforms about, which made Worlds have none of yet.
            for (int y = 1; y < world.Height - 1; y++)
                for (int x = 2; x < world.Width - 2; x++)
                {
                    var spot = new Spot(x, y);
                    if (world[spot].Kind == BlockKind.None && random.Next(60) == 0)
                        world[spot] = new Block(BlockKind.Timber, BlockShape.Platform);
                    else if (world[spot].Shape == BlockShape.Full && Slopes.IsNatural(world[spot].Kind))
                        world[spot] = world[spot].Shaped(Slopes.ShapeAt(world, spot, cutFloors: true));
                }

            TenMinutes($"made World {seed}", random, mover.PushedOut(At(start.X + 0.5f, start.Y + Half)));
        }

        // Ten minutes of running, jumping, dashing and dropping as they come. Every half minute somewhere else, so that
        // a hole that nobody jumps out of does not keep the rest of the World from being tried.
        private void TenMinutes(string where, Random random, Body start)
        {
            var runner = new Runner(mover, start);
            Assert.IsTrue(mover.IsFree(start), "the start");
            var been = new HashSet<(int, int)>();
            float move = 0;
            bool held = false, drop = false;
            float worstSplit = 0;
            long mostSpots = 0, all = 0;
            const int Steps = 30000;
            for (int i = 0; i < Steps; i++)
            {
                if (i % 1500 == 1499)
                {
                    Body there;
                    do
                        there = At(random.Next(1, world.Width - 1) + 0.5f, random.Next(1, world.Height - 1) + Half);
                    while (!mover.IsFree(there));
                    runner = new Runner(mover, there);
                }
                if (random.Next(25) == 0)
                    move = random.Next(3) - 1;
                bool jump = random.Next(30) == 0;
                if (jump)
                    held = random.Next(4) > 0;
                drop = random.Next(40) == 0 || drop && random.Next(5) > 0;

                long before = mover.SpotsLooked;
                runner.Step(move, jump, held, random.Next(50) == 0, drop);
                long spots = mover.SpotsLooked - before;
                all += spots;
                mostSpots = Math.Max(mostSpots, spots);

                Assert.IsTrue(mover.IsFree(runner.Body), $"step {i}: in a Block at {runner.Body.X}, {runner.Body.Y}");
                been.Add(((int)runner.Body.X, (int)runner.Body.Y));

                // One long move ends where eight short ones do, so that none goes through what a short one would meet.
                Body from = runner.Body;
                float far = (float)(random.NextDouble() * 4 - 2);
                bool sideways = random.Next(2) == 0;
                Body once = sideways ? mover.Across(from, far, false, false, out _) : mover.UpOrDown(from, far, false, out _);
                Body bit = from;
                for (int n = 0; n < 8; n++)
                    bit = sideways ? mover.Across(bit, far / 8, false, false, out _) : mover.UpOrDown(bit, far / 8, false, out _);
                float apart = Math.Abs(once.X - bit.X) + Math.Abs(once.Y - bit.Y);
                worstSplit = Math.Max(worstSplit, apart);
                Assert.Less(apart, 0.02f, $"step {i}: {(sideways ? "across" : "up")} {far} from {from.X}, {from.Y}");

                // Somebody who is stopped had something right in front of them, where and when they were stopped.
                if (runner.StoppedAcross != 0)
                {
                    Body at = runner.StoppedAt;
                    Body pushedOn = mover.Across(at, runner.StoppedAcross * 0.05f, false, false, out bool there);
                    Assert.IsTrue(there && Math.Abs(pushedOn.X - at.X) < 0.01f, $"step {i}: stopped by nothing at {at.X}, {at.Y}");
                }
            }

            WorldMessagesTests.Measured($"U2, {where}: {Steps} random steps, {(double)all / Steps:0} Spots looked at in a step on "
                + $"the whole, {mostSpots} at the most; was in {been.Count} Spots; long and short moves {worstSplit:0.000} apart at the most");
            Assert.Greater(been.Count, 300, "it got about");
            Assert.Less((double)all / Steps, 120, "Spots in a step");
        }

        [Test]
        public void ASecondOfRunningLooksAtFewSpots()
        {
            var runner = new Runner(mover, At(20));
            long before = mover.SpotsLooked;
            for (int i = 0; i < 50; i++)
                runner.Step(move: 1);
            double each = (mover.SpotsLooked - before) / 50.0;
            WorldMessagesTests.Measured($"U2: running on flat ground looks at {each:0} Spots in a step");
            Assert.Less(each, 100);
        }

        // ---- LanternMovement's step, without Unity

        internal sealed class Runner
        {
            private const long Never = long.MinValue / 2;
            private readonly GridMover mover;
            private readonly Dictionary<string, float> numbers = Numbers();
            private long step, jumpPressedAt = Never, groundedAt = Never, dashPressedAt = Never, dashStartedAt = Never;
            private int dashStepsLeft;
            private bool risingFromJump, airDashUsed;
            private float facing = 1, dashFromHeight = float.NegativeInfinity, keptDrag;
            private Action control;

            public Body Body;
            public float Vx, Vy, FastestFall;
            public bool Grounded;
            /// <summary>-1 or 1 when the last step was stopped going that way, else 0.</summary>
            public int StoppedAcross;
            public Body StoppedAt;

            public Runner(GridMover mover, Body body)
            {
                this.mover = mover;
                Body = body;
            }

            public bool Dashing => dashStepsLeft > 0;
            public float Facing => facing;

            // As LanternMovement's TakeControl with RefreshAirDash, ReleaseControl, Face and KeepMomentum.
            public void TakeControl(Action drive)
            {
                control = drive;
                dashStepsLeft = 0;
                risingFromJump = airDashUsed = false;
            }

            public void ReleaseControl() => control = null;

            public void Face(float direction)
            {
                if (direction != 0f)
                    facing = Math.Sign(direction);
            }

            public void KeepMomentum(float airDrag, float speedCap, float upSpeed = 0f)
            {
                if (upSpeed > 0f)
                {
                    Vy = Math.Max(Vy, 0f) + upSpeed;
                    risingFromJump = false;
                }
                float speed = (float)Math.Sqrt(Vx * Vx + Vy * Vy);
                if (speed > speedCap)
                    (Vx, Vy) = (Vx * speedCap / speed, Vy * speedCap / speed);
                keptDrag = airDrag;
                Face(Vx);
            }
            public float N(string name) => numbers[name];
            private int Steps(string name) => (int)Math.Round(N(name) / Dt);
            private bool JumpIsDue => step - jumpPressedAt <= Steps("jumpBufferTime") && step - groundedAt <= Steps("coyoteTime");

            public void Step(float move = 0, bool jumpPressed = false, bool jumpHeld = false, bool dashPressed = false, bool drop = false)
            {
                step++;
                if (jumpPressed)
                    jumpPressedAt = step;
                if (dashPressed)
                    dashPressedAt = step;

                Grounded = Vy <= 0f && mover.StandsOn(Body, 0.05f, drop);
                if (Grounded)
                {
                    groundedAt = step;
                    airDashUsed = false;
                    risingFromJump = false;
                }

                float direction = Math.Abs(move) > N("stickThreshold") ? Math.Sign(move) : 0f;
                if (direction != 0f && !Dashing)
                    facing = direction;
                if (control == null && step - dashPressedAt <= Steps("dashBufferTime"))
                {
                    if (JumpIsDue || Vy > 0f && Body.Y < dashFromHeight)
                        dashPressedAt++;
                    else
                        TryDash();
                }
                if (control == null)
                    TryJump(jumpHeld);

                float vertical;
                if (control != null)
                {
                    keptDrag = 0f;
                    dashPressedAt = Never;
                    dashFromHeight = float.NegativeInfinity;
                    control();
                    vertical = Vy * Dt;
                }
                else if (Dashing)
                {
                    (Vx, Vy, vertical) = (facing * N("dashSpeed"), 0f, 0f);
                }
                else
                {
                    Run(direction);
                    vertical = Fall();
                }

                Body = mover.Across(Body, Vx * Dt, Grounded, drop, out bool blocked);
                StoppedAcross = blocked ? Math.Sign(Vx) : 0;
                StoppedAt = Body;
                if (blocked)
                    Vx = 0f;
                Body = mover.UpOrDown(Body, vertical, drop, out blocked);
                if (blocked)
                {
                    Vy = 0f;
                    risingFromJump = false;
                }

                if (Dashing && --dashStepsLeft == 0)
                    Vx = facing * Math.Min(N("runSpeed"), N("dashSpeed"));
            }

            private void TryDash()
            {
                if (Dashing || step - dashStartedAt < Steps("dashCooldown") || !Grounded && airDashUsed)
                    return;
                dashPressedAt = Never;
                dashStartedAt = step;
                dashStepsLeft = Math.Max(1, Steps("dashTime"));
                keptDrag = 0f;
                airDashUsed = !Grounded;
                risingFromJump = false;
            }

            private void TryJump(bool jumpHeld)
            {
                float rise = 2f * N("jumpHeight") / (N("timeToApex") * N("timeToApex"));
                if (JumpIsDue)
                {
                    Vy = rise * N("timeToApex");
                    jumpPressedAt = groundedAt = Never;
                    dashStepsLeft = 0;
                    Grounded = false;
                    risingFromJump = true;
                    dashFromHeight = Body.Y + N("dashLiftHeight");
                }
                if (risingFromJump && !jumpHeld && Vy > 0f)
                {
                    Vy *= N("jumpReleaseMultiplier");
                    risingFromJump = false;
                }
            }

            // Speed carried out of a swing goes slowly, until the ground or a push the other way.
            private bool SlowKeptSpeed(float direction)
            {
                if (keptDrag <= 0f)
                    return false;
                if (Grounded || Vx == 0f)
                {
                    keptDrag = 0f;
                    return false;
                }
                if (direction * Vx < 0f || direction != 0f && Math.Abs(Vx) <= N("runSpeed"))
                    return false;
                float wanted = direction * N("runSpeed");
                Vx = Math.Abs(wanted - Vx) <= keptDrag * Dt ? wanted : Vx + Math.Sign(wanted - Vx) * keptDrag * Dt;
                return true;
            }

            private void Run(float direction)
            {
                if (SlowKeptSpeed(direction))
                    return;
                bool turningOrStopping = direction == 0f || direction * Vx < 0f;
                float speedingUp = Grounded ? N("groundAcceleration") : N("airAcceleration");
                float slowing = Grounded ? N("groundDeceleration") : N("airDeceleration");
                float rate = direction == 0f ? slowing : turningOrStopping ? Math.Max(speedingUp, slowing) : speedingUp;
                float wanted = direction * N("runSpeed");
                Vx = Math.Abs(wanted - Vx) <= rate * Dt ? wanted : Vx + Math.Sign(wanted - Vx) * rate * Dt;
            }

            private float Fall()
            {
                float before = Vy;
                float gravity = 2f * N("jumpHeight") / (N("timeToApex") * N("timeToApex"))
                    * (before > 0f ? 1f : N("fallGravityMultiplier"));
                Vy = Math.Max(before - gravity * Dt, -N("maxFallSpeed"));
                FastestFall = Math.Min(FastestFall, Vy);
                return (before + Vy) * 0.5f * Dt;
            }

            // The numbers of the Movement asset, so that tuning them reaches these tests.
            private static Dictionary<string, float> Numbers([CallerFilePath] string here = "")
            {
                for (var folder = new FileInfo(Path.GetFullPath(here)).Directory; folder != null; folder = folder.Parent)
                {
                    string file = Path.Combine(folder.FullName, "game", "Assets", "Lantern", "Settings", "Movement.asset");
                    if (!File.Exists(file))
                        continue;
                    var numbers = new Dictionary<string, float>();
                    foreach (string line in File.ReadAllLines(file))
                    {
                        string[] two = line.Split(':');
                        if (two.Length == 2 && float.TryParse(two[1], NumberStyles.Float, CultureInfo.InvariantCulture, out float number))
                            numbers[two[0].Trim()] = number;
                    }
                    return numbers;
                }
                Assert.Ignore("The sources are not here, so there is no Movement.asset to read.");
                return null;
            }
        }
    }
}
