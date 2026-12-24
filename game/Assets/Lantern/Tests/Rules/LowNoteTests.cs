using System;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>The Low Note: docs/sandbox/first-weapons.md, section 8.</summary>
    public sealed class LowNoteTests
    {
        private World world;

        // Flat ground: its top is at height 1. Who stands on it has their middle at 1.4.
        [SetUp]
        public void FlatGround()
        {
            world = new World(60, 40);
            Fill(0, 0, 60, 1);
        }

        private void Put(int x, int y, BlockShape shape = BlockShape.Full) => world[new Spot(x, y)] = new Block(BlockKind.Stone, shape);

        private void Fill(int x, int y, int wide, int high)
        {
            for (int i = x; i < x + wide; i++)
                for (int j = y; j < y + high; j++)
                    Put(i, j);
        }

        private void Clear(int x, int y, int wide = 1, int high = 1)
        {
            for (int i = x; i < x + wide; i++)
                for (int j = y; j < y + high; j++)
                    world[new Spot(i, j)] = default;
        }

        private static Blow Note(float x, float y, float dirX = 1f, float dirY = 0f) =>
            new Blow(1, 1, ItemKind.LowNote, ItemKind.LowNote, x, y, dirX, dirY, 100);

        private NoteLine Strike(float x, float y, float dirX = 1f, float dirY = 0f) => LowNote.Strike(world, Note(x, y, dirX, dirY));

        private static void EndsAt(NoteLine note, float x, float y)
        {
            Assert.AreEqual(x, note.Path.Last().X, 0.01f);
            Assert.AreEqual(y, note.Path.Last().Y, 0.01f);
        }

        // A Mob that stands with its feet at this height, its left side here.
        private static Body Dummy(float left, float feet = 1f) => new Body(left + 0.4f, feet + 0.4f, 0.8f, 0.8f);

        [Test]
        public void TheNumbersAreTheSheets()
        {
            string sheet = Sheets.Read("docs/sandbox/first-weapons.md");
            string own = sheet.Substring(sheet.IndexOf("## 8. Low Note", StringComparison.Ordinal));
            own = own.Substring(0, own.IndexOf("## 9.", StringComparison.Ordinal));
            double[] Says(string pattern) => Regex.Match(own, pattern).Groups.Cast<Group>().Skip(1)
                .Select(group => double.Parse(group.Value, CultureInfo.InvariantCulture)).ToArray();
            Weapon weapon = Weapon.LowNote;

            Assert.AreSame(weapon, Weapon.Find(ItemKind.LowNote));
            Assert.AreEqual((HandStyle.Once, 1), (weapon.Style, weapon.Strengths));
            CollectionAssert.AreEqual(Says("Start ([0-9.]+) \\(you strike the fork\\), then the note runs out in ([0-9.]+) s"),
                new[] { weapon.Start, weapon.Hit });
            CollectionAssert.AreEqual(Says("a line ([0-9]+) Blocks long and ([0-9]+) wide, in four directions. Rest ([0-9.]+)"),
                new double[] { weapon.Of(1).Reach, LowNote.Wide, weapon.Rest });
            CollectionAssert.AreEqual(Says("([0-9]+) if the line enters a solid Block within ([0-9.]+) Blocks"),
                new double[] { weapon.Of(1).Damage, LowNote.Finds });
            CollectionAssert.AreEqual(Says("Only through air: ([0-9]+), and ([0-9]+) Blocks far"),
                new double[] { LowNote.InAir, LowNote.Air });
            CollectionAssert.AreEqual(Says("([0-9.]+) Blocks from the face of the first solid Block"), new double[] { LowNote.Through });
            CollectionAssert.AreEqual(Says("up to ([0-9]+) Blocks away, the hollow answers"), new double[] { LowNote.Listens });
            CollectionAssert.AreEqual(Says("no further than ([0-9]+) Blocks from you"), new double[] { LowNote.Hears });
        }

        [Test]
        public void HoldingTheButtonStrikesOnce()
        {
            var hand = new Hand(Weapon.LowNote);
            var heard = hand.Press(100).Concat(hand.Advance(103)).ToArray();

            Assert.AreEqual(1, heard.Count(one => one.Kind == HandEventKind.Blow));
            hand.Release(103);
            Assert.AreEqual(1, hand.Press(103).Concat(hand.Advance(104)).Count(one => one.Kind == HandEventKind.Blow));
        }

        // You stand so far from a wall of this thickness, five high; behind it stands a dummy.
        [Test]
        public void ADummyBehind1And3And5BlocksIsHitAndBehind6Not(
            [Values(1, 3, 5, 6)] int thick, [Values(0f, 0.7f, 1.45f)] float away)
        {
            Fill(20, 1, thick, 5);

            NoteLine note = Strike(20 - away - 0.4f, 1.4f);

            Assert.AreEqual(26, note.Damage);
            Assert.IsFalse(note.InFloor, "It goes into the wall.");
            Assert.AreEqual(thick <= 5, note.Strikes(Dummy(20 + thick)));
        }

        [Test]
        public void ThroughAirItIsHalfAsStrongAnd3BlocksFar()
        {
            // In the air, the front at 10.4.
            NoteLine note = Strike(10f, 8f);

            Assert.AreEqual(13, note.Damage);
            Assert.IsTrue(note.Strikes(Dummy(13.3f, 7.6f)));
            Assert.IsFalse(note.Strikes(Dummy(13.5f, 7.6f)));
            Assert.IsFalse(note.Strikes(Dummy(8.7f, 7.6f)), "Not behind you.");
            // 1 wide: half a Block to each side of the middle.
            Assert.IsTrue(note.Strikes(Dummy(12f, 8.45f)));
            Assert.IsFalse(note.Strikes(Dummy(12f, 8.55f)));
            EndsAt(note, 13.4f, 8f);
        }

        [Test]
        public void ABlockFurtherThan1AndAHalfGivesNoStrengthButDoesNotStopIt()
        {
            Fill(12, 6, 1, 5);

            NoteLine note = Strike(10f, 8f);

            Assert.AreEqual(13, note.Damage);
            Assert.IsTrue(note.Strikes(Dummy(13f, 7.6f)));
        }

        [Test]
        public void OnlyWhatTheMiddleLineMeetsIsABlock()
        {
            // The top of this row is 0.3 under the middle line: inside the note's width, but not on its line.
            Fill(11, 6, 5, 1);

            Assert.AreEqual(13, Strike(10f, 7.3f).Damage);
            Assert.AreEqual(26, Strike(10f, 6.9f).Damage);
        }

        [TestCase(1f)]
        [TestCase(-1f)]
        public void OnYourFeetItRunsInTheFloor5Blocks(float way)
        {
            NoteLine note = Strike(30f, 1.4f, way);
            Body At(float away, float feet = 1f) => new Body(30f + way * (0.4f + away + 0.4f), feet + 0.4f, 0.8f, 0.8f);

            Assert.IsTrue(note.InFloor);
            Assert.AreEqual(26, note.Damage);
            Assert.IsTrue(note.Strikes(At(0f)));
            Assert.IsTrue(note.Strikes(At(4.9f)));
            Assert.IsFalse(note.Strikes(At(5.1f)));
            Assert.IsTrue(note.Strikes(At(2f, 1.9f)), "Feet less than 1 above the floor.");
            Assert.IsFalse(note.Strikes(At(2f, 2.1f)));
            EndsAt(note, 30f + way * 5.4f, 1f);
        }

        [TestCase(BlockShape.Full)]
        [TestCase(BlockShape.Half)]
        public void TheFloorRunGoesUpAStepAndDownAgain(BlockShape step)
        {
            Put(13, 1, step);
            float top = step == BlockShape.Full ? 2f : 1.5f;

            NoteLine note = Strike(11f, 1.4f);

            Assert.IsTrue(note.InFloor);
            Assert.IsTrue(note.Strikes(new Body(13.5f, top + 0.1f, 0.2f, 0.2f)));
            Assert.IsTrue(note.Strikes(Dummy(15f)), "Down again, and on.");
        }

        [Test]
        public void TheFloorRunFollowsASlope()
        {
            Put(13, 1, BlockShape.RisesRight);
            Put(14, 1);
            Put(14, 2, BlockShape.RisesRight);
            Fill(15, 1, 10, 2);

            NoteLine note = Strike(11.5f, 1.4f);

            Assert.IsTrue(note.Strikes(Dummy(15.5f, 3f)), "Two up, over two slopes.");
            Assert.IsFalse(note.Strikes(Dummy(15.5f, 1f)));
        }

        // A small Mob low on the first half of a slope: the line runs on the slope itself, not above it.
        [TestCase(BlockShape.RisesRight, 11.5f, 1f, 13.2f)]
        [TestCase(BlockShape.RisesLeft, 15.5f, -1f, 13.8f)]
        public void TheFloorRunStrikesWhatStandsLowOnASlope(BlockShape slope, float from, float way, float x)
        {
            Put(13, 1, slope);

            NoteLine note = Strike(from, 1.4f, way);

            Assert.IsTrue(note.InFloor);
            Assert.IsTrue(note.Strikes(new Body(x, 1.3f, 0.2f, 0.2f)));
        }

        [TestCase(true)]
        [TestCase(false)]
        public void AGapOrAHigherStepEndsTheFloorRun(bool gap)
        {
            if (gap)
                Clear(13, 0);
            else
                Fill(13, 1, 1, 2);

            // The front at 10.4: the end of the floor is 2.6 ahead.
            NoteLine note = Strike(10f, 1.4f);

            Assert.IsTrue(note.InFloor);
            Assert.IsTrue(note.Strikes(Dummy(11f)));
            Assert.IsFalse(note.Strikes(Dummy(14.2f)));
            Assert.AreEqual(13f, note.Path.Last().X, 0.01f);
        }

        [Test]
        public void AHigherStepWithin1AndAHalfTakesTheNoteIntoTheWall()
        {
            Fill(12, 1, 1, 2);

            NoteLine note = Strike(10.2f, 1.4f);

            Assert.IsFalse(note.InFloor);
            Assert.AreEqual(26, note.Damage);
            Assert.IsTrue(note.Strikes(Dummy(16f)), "Behind the wall.");
            Assert.IsFalse(note.Strikes(Dummy(11.5f, 3f)), "Not on top of it.");
        }

        [Test]
        public void AStepOfABlockAndAHalfIsAWallToo()
        {
            Put(11, 1);
            Put(11, 2, BlockShape.Half);

            Assert.IsFalse(Strike(10f, 1.4f).InFloor);
        }

        [Test]
        public void ALowPassageIsNoWall()
        {
            // The ceiling is 1 above the floor.
            Fill(12, 2, 8, 3);

            NoteLine note = Strike(10f, 1.4f);

            Assert.IsTrue(note.InFloor);
            Assert.IsTrue(note.Strikes(Dummy(14f)));
        }

        [Test]
        public void APlatformIsNoGround()
        {
            for (int x = 0; x < 30; x++)
                Put(x, 5, BlockShape.Platform);

            NoteLine note = Strike(10f, 6.4f);

            Assert.IsFalse(note.InFloor);
            Assert.AreEqual(13, note.Damage);
        }

        [Test]
        public void DownItStartsAtYourFeetAndGoesThroughTheGround()
        {
            Fill(0, 1, 30, 10);

            // Standing on height 11.
            NoteLine note = Strike(10f, 11.4f, 0f, -1f);

            Assert.AreEqual(26, note.Damage);
            Assert.IsTrue(note.Strikes(Dummy(9.6f, 5f)), "Behind 5 Blocks.");
            Assert.IsFalse(note.Strikes(Dummy(9.6f, 4f)), "Behind 6.");
            EndsAt(note, 10f, 5.5f);
        }

        [Test]
        public void AimedALittleUpItStillGoesForward() => Assert.IsTrue(Strike(10f, 1.4f, 1f, 0.3f).InFloor);

        [Test]
        public void UpItStartsAtYourHead()
        {
            Fill(0, 3, 30, 1);

            // The head at 1.8, the ceiling's face at 3.
            NoteLine note = Strike(10f, 1.4f, 0.3f, 1f);

            Assert.AreEqual(26, note.Damage);
            EndsAt(note, 10f, 8.5f);
            Assert.IsTrue(note.Strikes(Dummy(9.6f, 4f)));
        }

        [Test]
        public void ABossTakesHalfOnlyWhereNothingOfItCanBeSeen()
        {
            var boss = new Body(15f, 2.5f, 3f, 3f);
            NoteLine open = Strike(10f, 1.4f);
            Assert.AreEqual(26, open.DamageOn(world, boss, true));

            // A wall 1 high: the boss looks over it.
            Fill(12, 1, 1, 1);
            Assert.AreEqual(26, Strike(10f, 1.4f).DamageOn(world, boss, true));

            Fill(12, 1, 1, 8);
            NoteLine walled = Strike(11.6f, 1.4f);
            Assert.AreEqual(13, walled.DamageOn(world, boss, true));
            Assert.AreEqual(26, walled.DamageOn(world, boss, false), "Only a boss.");
        }

        // A closed room behind a wall, 4 wide and 3 high.
        private void Cave(int x)
        {
            Fill(x - 2, 1, 8, 7);
            Clear(x, 3, 4, 3);
        }

        [Test]
        public void AHollowBehindTheWallAnswersWithItsOutline()
        {
            Cave(14);

            var heard = LowNote.Listen(world, Note(11f, 4f));

            Assert.AreEqual(12, heard.Count);
            CollectionAssert.AllItemsAreUnique(heard);
            Assert.IsTrue(heard.All(spot => spot.X >= 14 && spot.X < 18 && spot.Y >= 3 && spot.Y < 6));
            // A friend's PC, from the same Blocks and the same blow.
            CollectionAssert.AreEquivalent(heard, LowNote.Listen(world, Note(11f, 4f)));
        }

        [Test]
        public void NothingAnswersWhereThereIsNoHollow()
        {
            Cave(14);

            CollectionAssert.IsEmpty(LowNote.Listen(world, Note(11f, 4f, -1f)));
            CollectionAssert.IsEmpty(LowNote.Listen(world, Note(11f, 4f, 0f, 1f)), "Open air is no hollow.");
        }

        [Test]
        public void AirThatIsJoinedToYoursIsPassedOver()
        {
            Cave(16);
            // A pillar in front of the cave: the air behind it is yours too.
            Fill(12, 3, 1, 2);

            var heard = LowNote.Listen(world, Note(11f, 3.4f));

            Assert.AreEqual(12, heard.Count);
            Assert.IsTrue(heard.All(spot => spot.X >= 16));
        }

        [Test]
        public void StandingOnAHalfBlockYourAirIsStillYours()
        {
            Put(11, 1, BlockShape.Half);

            // The middle, at 1.9, is in the Spot of the half Block.
            CollectionAssert.IsEmpty(LowNote.Listen(world, Note(11.5f, 1.9f)));
        }

        [TestCase(20, true)]
        [TestCase(22, false)]
        public void ItListens10BlocksAlongItsLine(int cave, bool answers)
        {
            Cave(cave);

            // The front at 11.4: the line ends at 21.4.
            Assert.AreEqual(answers, LowNote.Listen(world, Note(11f, 4f)).Count > 0);
        }

        [Test]
        public void ItNeverReadsFurtherThan20Blocks()
        {
            Fill(0, 1, 60, 39);
            // A tunnel out of the room behind the wall, far further than anybody hears.
            Clear(14, 20, 46, 1);
            Clear(10, 20, 3, 1);

            var heard = LowNote.Listen(world, Note(11f, 20.4f));

            Assert.Greater(heard.Count, 0);
            Assert.IsTrue(heard.All(spot => Math.Pow(spot.X + 0.5 - 11, 2) + Math.Pow(spot.Y + 0.5 - 20.4, 2) <= 400));
        }

        [Test]
        public void AStrikeAndItsListeningTakeLessThan1Ms()
        {
            Cave(14);
            LowNote.Listen(world, Note(11f, 4f));
            var watch = Stopwatch.StartNew();

            for (int i = 0; i < 100; i++)
            {
                NoteLine note = Strike(11f, 4f);
                note.Strikes(Dummy(13f));
                LowNote.Listen(world, Note(11f, 4f));
            }

            Assert.Less(watch.Elapsed.TotalMilliseconds / 100, 1.0);
        }
    }
}
