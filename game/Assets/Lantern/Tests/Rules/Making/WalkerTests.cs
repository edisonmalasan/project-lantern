using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>Each limit from both sides: the last that works, and the first that does not. X marks the goal.</summary>
    public sealed class WalkerTests
    {
        // The rows as drawn; the goal is where the X is.
        private static bool Reaches(bool digs, params string[] rows)
        {
            Spot goal = GoalOf(rows);
            return new DrawnWorld(rows).Walk(digs).Reaches(goal);
        }

        // The bottom of a drawing counts as ground. With this below it, who falls into a gap does not get out again.
        private static string[] OverAPit(params string[] rows) => rows.Concat(Enumerable.Repeat(new string('.', rows[0].Length), 6)).ToArray();

        private static Spot GoalOf(string[] rows)
        {
            int row = System.Array.FindIndex(rows, line => line.Contains('X'));
            return new Spot(rows[row].IndexOf('X'), rows.Length - 1 - row);
        }

        [Test]
        public void ItJumpsThreeUpButNotFour()
        {
            Assert.IsTrue(Reaches(false,
                ".........",
                ".........",
                "....X....",
                "....#....",
                "....#....",
                "S...#....",
                "#...#...."));
            Assert.IsFalse(Reaches(false,
                ".........",
                "....X....",
                "....#....",
                "....#....",
                "....#....",
                "S...#....",
                "#...#...."));
        }

        [Test]
        public void AJumpNeedsRoomOverTheHead()
        {
            Assert.IsFalse(Reaches(false,
                "S##......",
                "#.#.X....",
                "..#.#....",
                "........."));
            Assert.IsFalse(Reaches(false,
                "###.....",
                "...X....",
                "S..#....",
                "#..#...."), "The ceiling is too low to go up here.");
        }

        [TestCase(5, true)]
        [TestCase(6, false)]
        public void AJumpUpGoesFiveAcross(int across, bool expected)
        {
            Assert.AreEqual(expected, Reaches(false, OverAPit(
                "...............",
                "...............",
                Row(across, 'X'),
                "S" + Row(across, '#').Substring(1),
                "#..............")));
        }

        [TestCase(9, true)]
        [TestCase(10, false)]
        public void ADashJumpGoesNineAcrossOnTheLevel(int across, bool expected)
        {
            Assert.AreEqual(expected, Reaches(false, OverAPit(
                "...............",
                "...............",
                "S" + Row(across, 'X').Substring(1),
                "#" + Row(across, '#').Substring(1))));
        }

        // With a hook between, a gap of ten is no trouble.
        [Test]
        public void AHookCarriesFurtherThanADash()
        {
            string[] rows =
            {
                "...............",
                "...............",
                ".....o.........",
                "...............",
                "...............",
                "S.........X....",
                "#.........#....",
            };
            Assert.IsTrue(Reaches(false, OverAPit(rows)));
            rows[2] = "...............";
            Assert.IsFalse(Reaches(false, OverAPit(rows)));
        }

        [TestCase(10, true)]
        [TestCase(11, false)]
        public void AThreadCarriesFivePastTheHookToEitherSide(int across, bool expected)
        {
            string[] rows = OverAPit(
                "...............",
                "...............",
                ".....o.........",
                "...............",
                "...............",
                "S" + Row(across, 'X').Substring(1),
                "#" + Row(across, '#').Substring(1));
            Assert.AreEqual(expected, Reaches(false, rows), "to the right");
            Assert.AreEqual(expected, Reaches(false, rows.Select(row => string.Concat(row.Reverse())).ToArray()), "to the left");
        }

        [Test]
        public void AThreadDoesNotGoThroughStone()
        {
            Assert.IsFalse(Reaches(false, OverAPit(
                "...s...........",
                "...s...........",
                "...s.o.........",
                "...s...........",
                "...............",
                "S.........X....",
                "#.........#....")));
        }

        [Test]
        public void AGapOneHighIsTooLow()
        {
            Assert.IsFalse(Reaches(false,
                "EEEEEEE",
                "E..E..E",
                "ES...XE",
                "EEEEEEE"));
        }

        [Test]
        public void DiggingAlongNeedsRoomForTheHead()
        {
            Assert.IsFalse(Reaches(true,
                "EEEEE",
                "E.h.E",
                "ES#XE",
                "EEEEE"));
        }

        [Test]
        public void DiggingUpNeedsRoomOverTheOwnHead()
        {
            Assert.IsFalse(Reaches(true,
                "EEEE",
                "E=.E",
                "E.XE",
                "EShE",
                "EEEE"));
            Assert.IsTrue(Reaches(true,
                "EEEE",
                "E#.E",
                "E.XE",
                "EShE",
                "EEEE"));
        }

        [Test]
        public void WhoDigsThroughAWallFallsBehindIt()
        {
            Assert.IsFalse(Reaches(true,
                "EEEEEEE",
                "E..#..E",
                "ES.#X.E",
                "E###..E",
                "E###..E",
                "EEEEEEE"));
        }

        [TestCase("#", true)]
        [TestCase("t", true)]
        [TestCase("h", true)]
        [TestCase("s", false)]
        [TestCase("r", false)]
        [TestCase("-", false)]
        public void AThreadHoldsOnlyOnFirmGround(string anchor, bool expected)
        {
            Assert.AreEqual(expected, Reaches(false, OverAPit(
                "...............",
                "....." + anchor + ".........",
                "...............",
                "...............",
                "S.........X....",
                "#.........#....")));
        }

        [TestCase(5, 3, true)]
        [TestCase(5, 4, false)]
        public void AThreadIsSixLong(int across, int up, bool expected)
        {
            var rows = Enumerable.Repeat("................", 9).ToArray();
            rows[7] = "S.........X.....";
            rows[8] = "#.........#.....";
            rows[7 - up] = Row(across, 'o') + ".";
            Assert.AreEqual(expected, Reaches(false, OverAPit(rows)));
        }

        [Test]
        public void ItFallsAnyDepthAndDoesNotComeBack()
        {
            string[] rows =
            {
                "...........",
                "S..........",
                "#..........",
                "#..........",
                "#..........",
                "#..........",
                "#..........",
                "#..X.......",
                "###########",
            };
            Walk walk = new DrawnWorld(rows).Walk();
            Assert.IsTrue(walk.Reaches(GoalOf(rows)));
            Assert.IsFalse(walk.ReachesAndReturns(GoalOf(rows)));
            Assert.IsNotNull(walk.Trap);
            Assert.IsTrue(walk.ReachesAndReturns(new Spot(0, 7)), "the start itself");
        }

        [Test]
        public void ItJumpsUpThroughAPlatformAndComesDownAgain()
        {
            string[] rows =
            {
                "......",
                "......",
                "..X...",
                ".---..",
                "......",
                "S.....",
                "######",
            };
            Assert.IsTrue(new DrawnWorld(rows).Walk().ReachesAndReturns(GoalOf(rows)));
        }

        [TestCase("#", true)]
        [TestCase("s", true)]
        [TestCase("t", true)]
        [TestCase("h", false)]
        [TestCase("i", false)]
        [TestCase("=", false)]
        public void ItDigsThroughWhatTheFirstPickOpens(string wall, bool expected)
        {
            string[] rows =
            {
                "EEEEEEE",
                "E.." + wall + "..E",
                "ES." + wall + "X.E",
                "EEEEEEE",
            };
            Assert.AreEqual(expected, Reaches(true, rows));
            Assert.IsFalse(Reaches(false, rows), "without digging");
        }

        [Test]
        public void ItDigsDownAndClimbsOutAgain()
        {
            string[] rows =
            {
                "E.......E",
                "E.......E",
                "ES......E",
                "E#######E",
                "E#######E",
                "E#######E",
                "E#######E",
                "E#######E",
                "E#..X...E",
                "EEEEEEEEE",
            };
            Walk walk = new DrawnWorld(rows).Walk(digs: true);
            Assert.IsTrue(walk.ReachesAndReturns(GoalOf(rows)));
            Assert.IsNull(walk.Trap);
        }

        [Test]
        public void APitInHardStoneIsATrap()
        {
            string[] rows =
            {
                "E.......E",
                "E.......E",
                "ES......E",
                "E#######E",
                "Ehhh#hhhE",
                "Ehhh#hhhE",
                "Ehhh#hhhE",
                "Ehhh#hhhE",
                "EEEEEEEEE",
            };
            Assert.IsNotNull(new DrawnWorld(rows).Walk(digs: true).Trap);
        }

        [Test]
        public void ABlockThatIsSwitchedOffIsNeitherInTheWayNorAFloor()
        {
            var drawn = new DrawnWorld(
                "E.......E",
                "E.......E",
                "ES.....XE",
                "E##.....E",
                "EEEEEEEEE");
            var goal = new Spot(7, 2);
            for (int y = 2; y < 5; y++)
                drawn.World[new Spot(4, y)] = new Block(BlockKind.Stone).Switched(true);
            drawn.World[new Spot(7, 1)] = new Block(BlockKind.Stone).Switched(true);
            Assert.IsFalse(Walker.IsStanding(drawn.World, goal));
            Assert.IsFalse(drawn.Walk().Reaches(goal), "a floor that is off");

            drawn.World[new Spot(7, 1)] = new Block(BlockKind.Stone);
            Assert.IsTrue(Walker.IsStanding(drawn.World, goal));
            Assert.IsTrue(drawn.Walk().Reaches(goal), "a wall that is off");
        }

        private static string Row(int at, char letter) => new string('.', at) + letter + new string('.', 14 - at);
    }
}
