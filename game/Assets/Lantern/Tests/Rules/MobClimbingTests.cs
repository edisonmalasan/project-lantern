using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;
using static Lantern.Tests.Rules.Drawing;

namespace Lantern.Tests.Rules
{
    /// <summary>Climbing along floor, wall and ceiling, for any Mob (#85).</summary>
    public sealed class MobClimbingTests
    {
        private static readonly Mob Beetle = Mob.Of(MobKind.SummerBeetle);

        // A block of stone 3 wide and 2 high in the air, its lower left Spot at (4, 5).
        private static World Island() => Draw(
            "............",
            "............",
            "............",
            "....###.....",
            "....###.....",
            "............",
            "............",
            "............",
            "............",
            "............");

        private static List<Spot> Walks(World world, Mob mob, Climb from, int steps)
        {
            var path = new List<Spot>();
            for (int i = 0; i < steps; i++)
                path.Add((from = MobClimbing.Next(world, mob, from)).At);
            return path;
        }

        private static Spot[] Spots(params (int X, int Y)[] all) => all.Select(one => new Spot(one.X, one.Y)).ToArray();

        [Test]
        public void ItGoesRoundOuterCornersEitherWay()
        {
            Spot[] round = Spots((6, 7), (7, 7), (7, 6), (7, 5), (7, 4), (6, 4), (5, 4), (4, 4), (3, 4), (3, 5), (3, 6), (3, 7), (4, 7), (5, 7));
            var start = new Climb(new Spot(5, 7));
            CollectionAssert.AreEqual(round, Walks(Island(), Beetle, start, round.Length));
            Spot[] back = round.Reverse().Skip(1).Append(start.At).ToArray();
            CollectionAssert.AreEqual(back, Walks(Island(), Beetle, new Climb(start.At, ClimbsOn.Floor, false), round.Length));
        }

        [Test]
        public void ItGoesRoundInnerCorners()
        {
            World world = Draw(
                "#####",
                "#...#",
                "#...#",
                "#...#",
                "#####");
            Spot[] round = Spots((3, 1), (3, 2), (3, 3), (2, 3), (1, 3), (1, 2), (1, 1), (2, 1));
            CollectionAssert.AreEqual(round, Walks(world, Beetle, new Climb(new Spot(2, 1)), round.Length));
        }

        [Test]
        public void AWideAndATallOneGoRoundToo()
        {
            foreach (MobKind kind in new[] { MobKind.Gulp, MobKind.ButtonThief, MobKind.SevenCoats })
            {
                Mob mob = Mob.Of(kind);
                // Right of it, over it, left of it and under it, and the four corners.
                int round = 2 * (3 + mob.Columns - 1) + 2 * (2 + mob.Rows - 1) + 4;
                List<Spot> path = Walks(Island(), mob, new Climb(new Spot(4, 7)), round);
                Assert.AreEqual(round, path.Distinct().Count(), kind.ToString());
                Assert.AreEqual(new Spot(4, 7), path.Last(), kind.ToString());
            }
        }

        [Test]
        public void ItNeverLetsGoToCrossAShaft()
        {
            World world = Draw(
                "#..#",
                "#..#",
                "#..#",
                "#..#",
                "#..#",
                "####");
            CollectionAssert.AreEqual(Spots((1, 3), (1, 4)), Walks(world, Beetle, new Climb(new Spot(1, 2), ClimbsOn.LeftWall, false), 2));
            CollectionAssert.AreEqual(Spots((2, 3), (2, 4)), Walks(world, Beetle, new Climb(new Spot(2, 2), ClimbsOn.RightWall), 2));
        }

        [Test]
        public void ItSitsAgainstWhatItHoldsOnTo()
        {
            var at = new Spot(5, 7);
            Body On(ClimbsOn on, MobKind kind = MobKind.SummerBeetle) => MobClimbing.BodyAt(Mob.Of(kind), new Climb(at, on));
            Assert.AreEqual((5.5f, 7f), (On(ClimbsOn.Floor).X, On(ClimbsOn.Floor).Y - Beetle.Height / 2));
            Assert.AreEqual(8f, On(ClimbsOn.Ceiling).Y + Beetle.Height / 2, 0.001f);
            Assert.AreEqual(7.5f, On(ClimbsOn.LeftWall).Y, 0.001f);
            // 1.2 wide in two columns.
            Body left = On(ClimbsOn.LeftWall, MobKind.Gulp), right = On(ClimbsOn.RightWall, MobKind.Gulp);
            Assert.AreEqual((5f, 7f), (left.X - left.Width / 2, right.X + right.Width / 2));
        }

        [Test]
        public void FrameHoldsNobodyAndThereItsWayEnds()
        {
            World world = Hall(6, 6);
            var left = new Climb(new Spot(0, 1), ClimbsOn.Floor, false);
            Assert.AreEqual(left, MobClimbing.Next(world, Beetle, left));
            Assert.IsFalse(MobClimbing.CanHold(world, Beetle, new Spot(0, 3)));
            // The floor goes on, but is Frame.
            world[new Spot(4, 0)] = new Block(BlockKind.Frame);
            var right = new Climb(new Spot(3, 1));
            Assert.AreEqual(right, MobClimbing.Next(world, Beetle, right));
        }

        [Test]
        public void ItDoesNotClimbPastFrameToTheStoneOverIt()
        {
            World world = Hall(6, 6);
            world[new Spot(3, 1)] = new Block(BlockKind.Frame);
            world[new Spot(3, 2)] = world[new Spot(3, 3)] = new Block(BlockKind.Stone);
            var before = new Climb(new Spot(2, 1));
            Assert.AreEqual(before, MobClimbing.Next(world, Beetle, before));
        }

        [Test]
        public void WhereItMayAppear()
        {
            World world = Island();
            Assert.IsTrue(MobClimbing.CanHold(world, Beetle, new Spot(5, 7)));
            Assert.IsTrue(MobClimbing.CanHold(world, Beetle, new Spot(5, 4)), "under it");
            Assert.IsTrue(MobClimbing.CanHold(world, Beetle, new Spot(7, 5)));
            Assert.IsTrue(MobClimbing.CanHold(world, Beetle, new Spot(3, 5)));
            Assert.IsFalse(MobClimbing.CanHold(world, Beetle, new Spot(7, 7)), "only a corner");
            Assert.IsFalse(MobClimbing.CanHold(world, Beetle, new Spot(5, 5)), "in it");
            Assert.IsFalse(MobClimbing.CanHold(world, Beetle, new Spot(9, 2)), "in the air");

            var wide = new World(300, 60);
            wide[new Spot(120, 30)] = new Block(BlockKind.Stone);
            bool Comes(Spot at) => MobSpawning.MayAppear(wide, Beetle, at, new[] { new PlayerThere(new Body(100, 30, 0.8f, 0.8f), default) },
                new Body[0], new Spot[0]);
            Assert.IsTrue(Comes(new Spot(120, 29)));
            Assert.IsFalse(Comes(new Spot(120, 28)));
        }

        [Test]
        public void ItLosesItsHoldAndFallsToTheNextGround()
        {
            World world = Hall(12, 12);
            world[new Spot(5, 8)] = new Block(BlockKind.Stone);
            world[new Spot(5, 3)] = new Block(BlockKind.Stone);
            var under = new Climb(new Spot(5, 7), ClimbsOn.Ceiling);
            Assert.AreEqual(ClimbsOn.Ceiling, MobClimbing.Grip(world, Beetle, under));
            world[new Spot(5, 8)] = default;
            Assert.IsNull(MobClimbing.Grip(world, Beetle, under));
            Assert.AreEqual(under, MobClimbing.Next(world, Beetle, under));
            Assert.AreEqual(new Climb(new Spot(5, 4)), MobClimbing.Falls(world, Beetle, under));
        }

        // The rest of its floor, wall or ceiling is still there on both sides of the hole.
        [Test]
        public void WithTheBlockItSitsOnItLosesItsHold([Values] ClimbsOn on, [Values] bool forwards)
        {
            var hole = on switch
            {
                ClimbsOn.Floor => new Spot(5, 4),
                ClimbsOn.RightWall => new Spot(6, 5),
                ClimbsOn.Ceiling => new Spot(5, 6),
                _ => new Spot(4, 5)
            };
            bool isWall = on == ClimbsOn.RightWall || on == ClimbsOn.LeftWall;
            var world = new World(12, 12);
            for (int i = -2; i <= 2; i++)
                world[new Spot(hole.X + (isWall ? 0 : i), hole.Y + (isWall ? i : 0))] = new Block(BlockKind.Stone);
            var it = new Climb(new Spot(5, 5), on, forwards);
            Assert.AreEqual(on, MobClimbing.Grip(world, Beetle, it));
            world[hole] = default;
            Assert.IsNull(MobClimbing.Grip(world, Beetle, it));
        }

        [Test]
        public void RoundAnOuterCornerItHangsOnThatAlone()
        {
            World world = Island();
            Climb corner = MobClimbing.Next(world, Beetle, new Climb(new Spot(6, 7)));
            Assert.AreEqual(new Climb(new Spot(7, 7), ClimbsOn.LeftWall, true, onCorner: true), corner);
            Assert.AreEqual(ClimbsOn.LeftWall, MobClimbing.Grip(world, Beetle, corner));
            Assert.IsNull(MobClimbing.Grip(world, Beetle, new Climb(corner.At, ClimbsOn.LeftWall)), "it did not come round it");
            world[new Spot(6, 6)] = default;
            Assert.IsNull(MobClimbing.Grip(world, Beetle, corner));
        }

        [Test]
        public void ItHoldsOnToWhatIsLeft()
        {
            World world = Draw(
                "....",
                ".#..",
                "####");
            var corner = new Climb(new Spot(2, 1));
            world[new Spot(2, 0)] = default;
            Assert.AreEqual(ClimbsOn.LeftWall, MobClimbing.Grip(world, Beetle, new Climb(corner.At, ClimbsOn.Ceiling)));
        }

        [TestCase(0f, false)]
        [TestCase(11f, true)]
        public void AwayIsTheWayThatEndsFurtherOff(float x, bool turns)
        {
            var from = new Climb(new Spot(5, 1));
            Assert.AreEqual(!turns, MobClimbing.Away(Hall(12, 12), Beetle, from, x, 1.4f).Forwards);
        }

        [Test]
        public void NearerIsOneStepEitherWayOrNone()
        {
            World world = Hall(12, 12);
            var from = new Climb(new Spot(5, 1));
            Assert.AreEqual(6, MobClimbing.Nearer(world, Beetle, from, 9, 1.4f).At.X);
            Assert.AreEqual(4, MobClimbing.Nearer(world, Beetle, from, 2, 1.4f).At.X);
            Assert.AreEqual(from, MobClimbing.Nearer(world, Beetle, from, 5.5f, 6));
        }

        // Whatever the ground is like: it always has room and holds on to something, goes one Spot at a time, and the way
        // back is the way it came.
        [Test]
        public void InAnyWorldItHoldsOnAndCanGoBack([Values(MobKind.SummerBeetle, MobKind.Gulp, MobKind.SevenCoats)] MobKind kind)
        {
            Mob mob = Mob.Of(kind);
            int steps = 0;
            for (int seed = 0; seed < 300; seed++)
            {
                var random = new Random(seed);
                var world = new World(20, 16);
                int full = random.Next(5, 45);
                for (int x = 0; x < 20; x++)
                    for (int y = 0; y < 16; y++)
                        if (random.Next(100) < full)
                            world[new Spot(x, y)] = new Block(BlockKind.Stone);
                var starts = Enumerable.Range(0, 320).Select(i => new Spot(i % 20, i / 20)).Where(at => MobClimbing.CanHold(world, mob, at)).ToArray();
                if (starts.Length == 0)
                    continue;
                var it = new Climb(starts[random.Next(starts.Length)], ClimbsOn.Floor, random.Next(2) == 0);
                it = new Climb(it.At, MobClimbing.Grip(world, mob, it).Value, it.Forwards);
                for (int i = 0; i < 60; i++)
                {
                    Climb next = MobClimbing.Next(world, mob, it);
                    if (next.At == it.At)
                        break;
                    steps++;
                    string where = $"seed {seed}: {it} to {next}";
                    Assert.AreEqual(1, Math.Abs(next.At.X - it.At.X) + Math.Abs(next.At.Y - it.At.Y), where);
                    Assert.IsTrue(MobFloating.HasRoom(world, mob, next.At), where);
                    Assert.IsNotNull(MobClimbing.Grip(world, mob, next), where);
                    Assert.AreEqual(it.At, MobClimbing.Next(world, mob, MobClimbing.Turned(world, mob, next)).At, where);
                    it = next;
                }
            }
            Assert.Greater(steps, 1000);
        }
    }
}
