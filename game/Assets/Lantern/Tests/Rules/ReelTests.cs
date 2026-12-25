using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>The Reel by itself: docs/sandbox/world.md, "The Reel (step 2)" (2N, #86).</summary>
    public sealed class ReelTests
    {
        private const double Tick = 0.02;

        // A Block of Stone at (10, 5), alone in the air.
        private static readonly Spot At = new Spot(10, 5);

        private static World Block(BlockShape shape = BlockShape.Full, BlockKind kind = BlockKind.Stone)
        {
            var world = new World(30, 20);
            world[At] = new Block(kind, shape);
            return world;
        }

        private static Body Player(float x, float y) => new Body(x, y, 0.8f, 0.8f);

        private static ReelFlight Flight(World world, CellSide side, Body from) =>
            Reel.To(world, ThreadEnd.OnBlock(At, side), 0, 0, from, 100).Value;

        private static ReelFlight ToHook(float x, float y) => Reel.To(new World(30, 20), ThreadEnd.OnObject(new Spot(3, 3)), x, y, Player(1, 1), 100).Value;

        private static void IsAbout(float x, float y, (float X, float Y) found)
        {
            Assert.AreEqual(x, found.X, 0.001f);
            Assert.AreEqual(y, found.Y, 0.001f);
        }

        // ---- The sheet

        private static double[] Says(string pattern)
        {
            string sheet = Sheets.Read("docs/sandbox/world.md");
            string own = sheet.Substring(sheet.IndexOf("### The Reel (step 2)", StringComparison.Ordinal));
            own = own.Substring(0, own.IndexOf("\n## ", StringComparison.Ordinal)).Replace("*", "");
            Match said = Regex.Match(own, pattern);
            Assert.IsTrue(said.Success, $"The sheet no longer says: {pattern}");
            return said.Groups.Cast<Group>().Skip(1).Select(group => double.Parse(group.Value, CultureInfo.InvariantCulture)).ToArray();
        }

        [Test]
        public void ItsNumbersAreTheSheets()
        {
            CollectionAssert.AreEqual(Says("let go within ([0-9.]+) s"), new[] { Reel.Tap });
            CollectionAssert.AreEqual(Says("Reach ([0-9]+), as the thread\\. Speed ([0-9]+)"), new double[] { new ThreadTuning().Reach, Reel.Speed });
            CollectionAssert.AreEqual(Says("After ([0-9.]+) s it ends"), new[] { Reel.Longest });
            CollectionAssert.AreEqual(Says("upward speed to ([0-9]+) a second"), new double[] { Reel.HopUp });
            CollectionAssert.AreEqual(Says("sideways at most ([0-9]+)"), new double[] { Reel.HopAcross });
            CollectionAssert.AreEqual(Says("over the edge, ([0-9]+) a second"), new double[] { Reel.OverTheEdge });
            CollectionAssert.AreEqual(Says("until the thread is ([0-9.]+) long"), new double[] { Reel.ThreadLeft });
        }

        // ---- Tap or hold

        [Test]
        public void WhoLetsGoInTimeHasTapped()
        {
            Assert.IsTrue(Reel.IsTap(0));
            Assert.IsTrue(Reel.IsTap(9 * Tick));
            Assert.IsFalse(Reel.IsTap(10 * Tick));
        }

        [Test]
        public void AFriendAMobAndABossAreTappedAsWithoutIt()
        {
            foreach (ThreadEnd end in new[] { default, ThreadEnd.OnPlayer(2), ThreadEnd.OnMob(3), ThreadEnd.OnBossPart(1, 1) })
                Assert.IsNull(Reel.To(Block(), end, 5, 5, Player(4, 4), 100), end.ToString());
        }

        [Test]
        public void ABlockThatIsGoneOrHoldsNoThreadIsFlownToByNobody()
        {
            Assert.IsNull(Reel.To(new World(30, 20), ThreadEnd.OnBlock(At, CellSide.Left), 0, 0, Player(6, 5), 100));
            Assert.IsNull(Reel.To(Block(BlockShape.Platform), ThreadEnd.OnBlock(At, CellSide.Top), 0, 0, Player(10, 8), 100));
        }

        // ---- Where it goes

        [Test]
        public void ToAHookALampPostOrAStreetLampTheMiddleGoesThereAndHops([Values] bool isAStreetLamp)
        {
            ThreadEnd end = isAStreetLamp ? ThreadEnd.OnLamp(2) : ThreadEnd.OnObject(new Spot(7, 9));
            ReelFlight flight = Reel.To(new World(30, 20), end, 7.5f, 9.5f, Player(4, 5), 100).Value;
            Assert.AreEqual((end, 7.5f, 9.5f, ReelEnding.Hops, 100d), (flight.End, flight.X, flight.Y, flight.Ending, flight.Since));
        }

        [Test]
        public void ToTheSideOfABlockTheyFlyUntilTheyTouchItAndHop()
        {
            ReelFlight left = Flight(Block(), CellSide.Left, Player(6, 4)), right = Flight(Block(), CellSide.Right, Player(14, 4));
            IsAbout(9.6f, 5.5f, (left.X, left.Y));
            IsAbout(11.4f, 5.5f, (right.X, right.Y));
            Assert.AreEqual((ReelEnding.Hops, ReelEnding.Hops), (left.Ending, right.Ending));
        }

        [Test]
        public void UnderACeilingTheyDropWithSomeThreadLeft()
        {
            ReelFlight below = Flight(Block(), CellSide.Bottom, Player(10.5f, 1)), aslant = Flight(Block(), CellSide.Bottom, Player(7.5f, 1));
            IsAbout(10.5f, 3.5f, (below.X, below.Y));
            // 3, 4 and 5 long, of which 1.5 are left.
            IsAbout(9.6f, 3.8f, (aslant.X, aslant.Y));
            Assert.AreEqual((ReelEnding.Drops, ReelEnding.Drops), (below.Ending, aslant.Ending));
        }

        [Test]
        public void WhoeverIsNearerToTheCeilingStaysThere()
        {
            Body near = Player(10.5f, 4);
            ReelFlight flight = Flight(Block(), CellSide.Bottom, near);
            IsAbout(10.5f, 4, (flight.X, flight.Y));
            Assert.IsTrue(flight.IsThere(near));
            Assert.AreEqual((0f, 0f), flight.Moves(near, Tick));
        }

        [Test]
        public void OnTheFloorTheyLand([Values(BlockShape.Full, BlockShape.Half)] BlockShape shape)
        {
            ReelFlight flight = Flight(Block(shape), CellSide.Top, Player(7, 8));
            IsAbout(10.5f, (shape == BlockShape.Half ? 5.5f : 6f) + 0.4f, (flight.X, flight.Y));
            Assert.AreEqual(ReelEnding.Lands, flight.Ending);
        }

        [TestCase(BlockShape.RisesLeft, ReelEnding.Lands)]
        [TestCase(BlockShape.RisesRight, ReelEnding.Lands)]
        [TestCase(BlockShape.CeilingRisesLeft, ReelEnding.Drops)]
        [TestCase(BlockShape.CeilingRisesRight, ReelEnding.Drops)]
        public void ASlopeIsFloorOrCeiling(BlockShape shape, ReelEnding ending)
        {
            Assert.AreEqual(ending, Flight(Block(shape), CellSide.Slope, Player(10.5f, ending == ReelEnding.Lands ? 9 : 2)).Ending);
        }

        // ---- The way

        [Test]
        public void SixBlocksTakeAThirdOfASecondAndItStopsRightThere()
        {
            ReelFlight flight = ToHook(7, 5);
            Body player = Player(1, 5);
            int steps = 0;
            for (; !flight.IsThere(player); steps++)
            {
                Assert.Less(steps, 100);
                (float x, float y) = flight.Moves(player, Tick);
                Assert.LessOrEqual(Math.Sqrt(x * x + y * y), 18.001);
                player = Player(player.X + x * (float)Tick, player.Y + y * (float)Tick);
            }
            Assert.AreEqual(17, steps);
            Assert.AreEqual(7, player.X, 0.001f);
        }

        [Test]
        public void ItGoesStraightThereFromWhereverTheySlidTo()
        {
            ReelFlight flight = ToHook(4, 9);
            IsAbout(10.8f, 14.4f, flight.Moves(Player(1, 5), Tick));
            IsAbout(0, 18, flight.Moves(Player(4, 5), Tick));
        }

        [Test]
        public void AfterHalfASecondItIsOver()
        {
            ReelFlight flight = ToHook(4, 9);
            Assert.IsFalse(flight.IsTimeUp(100.48));
            Assert.IsTrue(flight.IsTimeUp(100.5));
        }

        // ---- The hop

        [Test]
        public void TheHopIsThirteenUpAndAtMostEightAcross()
        {
            ReelFlight flight = ToHook(4, 9);
            Assert.AreEqual((8f, 13f), flight.Hop(ReelOver.Arrived, 18));
            Assert.AreEqual((-8f, 13f), flight.Hop(ReelOver.Arrived, -10.8f));
            Assert.AreEqual((5f, 13f), flight.Hop(ReelOver.Arrived, 5));
        }

        [Test]
        public void OnlyArrivingAndJumpingHop()
        {
            ReelFlight flight = ToHook(4, 9);
            Assert.IsNotNull(flight.Hop(ReelOver.Jumped, 0));
            foreach (ReelOver why in new[] { ReelOver.Dashed, ReelOver.TimeUp, ReelOver.BrokenOff })
                Assert.IsNull(flight.Hop(why, 0), why.ToString());
        }

        [Test]
        public void UnderACeilingAndOnTheFloorOnlyAJumpHops([Values(CellSide.Bottom, CellSide.Top)] CellSide side)
        {
            ReelFlight flight = Flight(Block(), side, Player(10.5f, side == CellSide.Top ? 9 : 1));
            Assert.IsNull(flight.Hop(ReelOver.Arrived, 0));
            Assert.AreEqual((0f, 13f), flight.Hop(ReelOver.Jumped, 0));
        }

        // ---- Over the edge

        // Hops at the side of the Block and falls as LanternMovement does: up 3.5 in 0.36 s, and down faster. Where it stands then, or null.
        private static float? Comes(BlockShape shape, CellSide side, float steers)
        {
            World world = Block(shape);
            ReelFlight flight = Flight(world, side, Player(side == CellSide.Left ? 6 : 15, 4));
            float x = flight.X, y = flight.Y, up = flight.Hop(ReelOver.Arrived, 0).Value.Y, top = shape == BlockShape.Half ? 5.5f : 6f;
            for (int i = 0; i < 100; i++)
            {
                float across = flight.Carries(Player(x, y), steers) ?? 0;
                up -= 54f * (up > 0 ? 1 : 1.7f) * (float)Tick;
                x += across * (float)Tick;
                bool wasAbove = y - 0.4f >= top;
                y += up * (float)Tick;
                if (wasAbove && y - 0.4f < top && x + 0.4f > 10.02f && x - 0.4f < 10.98f)
                    return x;
            }
            return null;
        }

        [Test]
        public void WhoFliesToTheTopBlockOfAWallLandsOnItWithoutSteering(
            [Values(CellSide.Left, CellSide.Right)] CellSide side, [Values(BlockShape.Full, BlockShape.Half)] BlockShape shape)
        {
            float? stands = Comes(shape, side, 0);
            Assert.IsNotNull(stands);
            Assert.AreEqual(10.5f, stands.Value, 0.6f);
            Assert.IsNotNull(Comes(shape, side, side == CellSide.Left ? 1 : -1), "steering there");
            Assert.IsNull(Comes(shape, side, side == CellSide.Left ? -1 : 1), "steering away");
        }

        [Test]
        public void ItCarriesOnlyWithTheFeetAboveTheBlockAndNoFurtherThanItsMiddle()
        {
            ReelFlight flight = Flight(Block(), CellSide.Left, Player(6, 4));
            Assert.IsNull(flight.Carries(Player(9.6f, 6.39f), 0));
            Assert.AreEqual(3f, flight.Carries(Player(9.6f, 6.41f), 0));
            Assert.AreEqual(3f, flight.Carries(Player(10.4f, 6.5f), 0));
            Assert.IsNull(flight.Carries(Player(10.51f, 6.5f), 0));
            ReelFlight right = Flight(Block(), CellSide.Right, Player(15, 4));
            Assert.AreEqual(-3f, right.Carries(Player(11.4f, 6.5f), 0));
            Assert.IsNull(right.Carries(Player(10.49f, 6.5f), 0));
            // A half Block is only half as high.
            ReelFlight half = Flight(Block(BlockShape.Half), CellSide.Left, Player(6, 4));
            Assert.IsNull(half.Carries(Player(9.6f, 5.89f), 0));
            Assert.AreEqual(3f, half.Carries(Player(9.6f, 5.91f), 0));
        }

        [Test]
        public void AHookCarriesNobody()
        {
            Assert.IsNull(ToHook(4, 9).Carries(Player(4, 12), 0));
        }

        // ---- No hovering

        private static readonly ThreadEnd Hook = ThreadEnd.OnObject(new Spot(3, 3)), Post = ThreadEnd.OnObject(new Spot(8, 3)),
            Lamp = ThreadEnd.OnLamp(1), Wall = ThreadEnd.OnBlock(new Spot(5, 5), CellSide.Left), Roof = ThreadEnd.OnBlock(new Spot(6, 9), CellSide.Bottom);

        [Test]
        public void OneFlightToABlockUntilTheyLandOrTakeAHook([Range(1, 5)] int how)
        {
            var turns = new ReelTurns();
            Assert.IsTrue(turns.MayFly(Wall));
            turns.Flies(Wall);
            Assert.AreEqual((false, false, true), (turns.MayFly(Wall), turns.MayFly(Roof), turns.MayFly(Hook)));
            switch (how)
            {
                case 1: turns.Lands(); break;
                case 2: turns.Flies(Hook); break;
                case 3: turns.Swings(Hook); break;
                case 4: turns.Swings(Lamp); break;
                default:
                    turns.Swings(Roof);
                    turns.Swings(ThreadEnd.OnPlayer(2));
                    Assert.IsFalse(turns.MayFly(Roof), "neither a Block nor a friend is a hook");
                    return;
            }
            Assert.IsTrue(turns.MayFly(Roof));
        }

        [Test]
        public void TheSameHookNotTwiceInARow([Values] bool isAStreetLamp)
        {
            ThreadEnd same = isAStreetLamp ? Lamp : Hook;
            foreach (Action<ReelTurns> other in new Action<ReelTurns>[] { it => it.Lands(), it => it.Flies(Post), it => it.Flies(Wall), it => it.Swings(Post) })
            {
                var turns = new ReelTurns();
                turns.Flies(same);
                Assert.AreEqual((false, true, true), (turns.MayFly(same), turns.MayFly(Post), turns.MayFly(Wall)));
                turns.Swings(same);
                Assert.IsFalse(turns.MayFly(same), "swinging from it is nothing else");
                other(turns);
                Assert.IsTrue(turns.MayFly(same));
            }
        }
    }
}
