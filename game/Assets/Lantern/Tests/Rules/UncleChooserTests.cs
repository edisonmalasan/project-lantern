using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>In which order he does what, and to whom: docs/sandbox/boss-fights.md, sections 2, 4 and 7.</summary>
    public sealed class UncleChooserTests
    {
        private static readonly BossPlayer Ann = At(1, 20), Ben = At(2, 40), Cat = At(3, 45);

        private static readonly UncleGreen Green = new UncleGreen(new Area(10, 20, 48, 18), 19);

        private UncleChooser chooser;
        private Dictionary<int, float> bodies;

        [SetUp]
        public void HeWakesAtAHundred()
        {
            chooser = new UncleChooser(Green, new Random(7).Next);
            chooser.Begin(100);
            bodies = new Dictionary<int, float> { [0] = 34 };
        }

        private static BossPlayer At(int id, float x, bool isDown = false) => new BossPlayer(id, HushPlace.Standing(x, 20), isDown);

        private void Becomes(UncleShape shape, double now, bool isBelowHalf, int hole = 4) =>
            chooser.Becomes(new UncleForm(shape, false, 0, shape == UncleShape.Tower || shape == UncleShape.Pancake ? (30, hole, 30) : default), now, isBelowHalf);

        private UncleTurn? Next(double now, bool isBelowHalf, params BossPlayer[] players) => chooser.Next(now, isBelowHalf, bodies, players);

        // His turns one after the other, each a second long.
        private List<(double At, UncleTurn Turn)> Play(double from, double to, bool isBelowHalf, params BossPlayer[] players)
        {
            var turns = new List<(double, UncleTurn)>();
            for (double now = from; now < to; now = Math.Round(now + 0.1, 1))
                if (Next(now, isBelowHalf, players) is UncleTurn turn)
                {
                    turns.Add((now, turn));
                    if (turn.Move != UncleMove.LittleFlop)
                        chooser.Over(now + 1, isBelowHalf);
                }
            return turns;
        }

        [Test]
        public void TheTimesAreTheSheets()
        {
            string text = Sheets.Read("docs/sandbox/boss-fights.md");
            StringAssert.Contains(FormattableString.Invariant(
                $"first attack {Boss.FirstAttack} s after the boss wakes, {Boss.Rest} s of rest after each, {Boss.RestBelowHalf} s below half health"), text);
            StringAssert.Contains($"He keeps every shape for {Uncle.KeepsShape} s, the hill too.", text);
            StringAssert.Contains($"{Uncle.AfterBite} s after the bite the warning of the *Pour* begins", text);
            StringAssert.Contains($"If nobody who stands is within {Uncle.Near} columns of his body and {Uncle.NearHigh} rows above or below it for {Uncle.GoesToBed} s", text);
            StringAssert.Contains("with three or four players to two at once", text);
            StringAssert.Contains(FormattableString.Invariant($"one every {Uncle.LittleWarning + Uncle.LittleOpen:0.0} s."), text);
            Assert.AreEqual(3, Uncle.TwoRowsFrom);
        }

        [Test]
        public void TheNumbersOfHisMovesNeverChange() => Assert.AreEqual(
            new[] { "Flop=0", "Pips=1", "Pour=2", "Topple=3", "Clap=4", "Roll=5", "LittleFlop=6", "Bite=7", "Slurp=8", "ClimbsOut=9", "Hop=10" },
            Enum.GetValues(typeof(UncleMove)).Cast<UncleMove>().Select(move => $"{move}={(int)move}").ToArray());

        [Test]
        public void HeBeginsAndRestsAsEveryBoss()
        {
            Assert.IsNull(Next(101.4, false, Ann));
            Assert.IsNotNull(Next(101.5, false, Ann));
            Assert.IsNull(Next(110, false, Ann), "His attack is not over.");
            chooser.Over(110, false);
            Assert.IsNull(Next(110.9, false, Ann));
            Assert.IsNotNull(Next(111, false, Ann));
            chooser.Over(112, true);
            Assert.IsNull(Next(112.7, true, Ann));
            Assert.IsNotNull(Next(112.81, true, Ann));
        }

        [Test]
        public void AsAHillHeFlopsAndSpitsAndNeverThreeTimesTheSame()
        {
            var moves = new List<UncleMove>();
            for (int i = 0; i < 30; i++)
            {
                HeWakesAtAHundred();
                chooser = new UncleChooser(Green, new Random(i).Next);
                chooser.Begin(100);
                List<UncleMove> now = Play(100, 120, false, Ann).Select(one => one.Turn.Move).ToList();
                Assert.IsFalse(Enumerable.Range(2, now.Count - 2).Any(at => now[at] == now[at - 1] && now[at] == now[at - 2]));
                moves.AddRange(now);
            }
            CollectionAssert.AreEquivalent(new[] { UncleMove.Flop, UncleMove.Pips }, moves.Distinct());
        }

        [Test]
        public void HeFlopsAtTheNearestAndANewShapeForgetsWhatHeDid()
        {
            chooser = new UncleChooser(Green, n => 0);
            chooser.Begin(100);
            List<UncleTurn> turns = Play(100, 106, false, Ann, Ben).Select(one => one.Turn).ToList();
            CollectionAssert.AreEqual(new[] { UncleMove.Flop, UncleMove.Flop, UncleMove.Pips }, turns.Select(turn => turn.Move));
            Assert.IsTrue(turns.Take(2).All(turn => turn.Targets.Single() == 2));

            Assert.AreEqual(2, Play(106, 110, false, Ann, Ben).Count(one => one.Turn.Move == UncleMove.Flop));
            Becomes(UncleShape.Hill, 111, false);
            Assert.AreEqual(UncleMove.Flop, Next(112, false, Ann, Ben).Value.Move);
        }

        [TestCase(UncleShape.Tower, UncleMove.Topple)]
        [TestCase(UncleShape.Pancake, UncleMove.Clap)]
        [TestCase(UncleShape.Ball, UncleMove.Roll)]
        public void InAShapeHeDoesOnlyItsOwnAttack(UncleShape shape, UncleMove move)
        {
            Becomes(shape, 200, false);
            Assert.AreEqual(shape, chooser.Shape);
            List<(double At, UncleTurn Turn)> turns = Play(200, 220, false, Ann, Ben);
            Assert.AreEqual(201, turns[0].At);
            Assert.AreEqual(10, turns.Count);
            Assert.IsTrue(turns.All(one => one.Turn.Move == move && one.Turn.Targets.Single() == 2), "Always the nearest.");
        }

        [Test]
        public void AfterTwentySecondsHePoursHimselfOutAndTheFirstTimeIntoHisBed()
        {
            List<(double At, UncleTurn Turn)> turns = Play(100, 124, false, Ann, Ben);
            (double at, UncleTurn pour) = turns.First(one => one.Turn.Move == UncleMove.Pour);
            Assert.That(at, Is.InRange(120, 122));
            Assert.IsTrue(turns.Where(one => one.At < 120).All(one => one.Turn.Move != UncleMove.Pour));
            Assert.IsEmpty(pour.Targets);

            Becomes(UncleShape.Pancake, 130, false);
            (_, pour) = Play(130, 152, false, Ann, Ben).Last();
            Assert.AreEqual(UncleMove.Pour, pour.Move);
            CollectionAssert.AreEqual(new[] { 2 }, pour.Targets, "To the nearest from now on.");
        }

        [Test]
        public void FromHalfHisHealthHeSlurpsAndBitesThreeSecondsBefore()
        {
            List<UncleMove> first = Play(100, 122, true, Ann).Select(one => one.Turn.Move).ToList();
            Assert.AreEqual(UncleMove.Pour, first.Last());
            CollectionAssert.DoesNotContain(first, UncleMove.Bite, "The first Pour shows the rule.");
            CollectionAssert.DoesNotContain(first, UncleMove.Slurp);
            for (int round = 0; round < 2; round++)
            {
                double since = 200 + 100 * round;
                Becomes(UncleShape.Tower, since, true);
                List<(double At, UncleTurn Turn)> turns = Play(since, since + 30, true, Ann, Ben).Where(one => one.At >= since + 20).ToList();
                CollectionAssert.AreEqual(new[] { UncleMove.Slurp, UncleMove.Bite, UncleMove.Pour }, turns.Take(3).Select(one => one.Turn.Move));
                Assert.IsTrue(turns.All(one => one.Turn.Targets.Single() == 2), "All of it goes to the nearest.");
                Assert.AreEqual(1.8, turns[1].At - turns[0].At, 0.11, "A second of slurping and a rest.");
                Assert.AreEqual(4, turns[2].At - turns[1].At, 0.11, "A second of biting and three to spoil it.");
                Assert.AreEqual(UncleShape.Hill, chooser.Shape, "For that he is a hill again.");
            }
        }

        // The moves of one round below half his health, from the end of his 20 seconds to his Pour.
        private string Round(double since, params BossPlayer[] players)
        {
            Becomes(UncleShape.Tower, since, true);
            List<UncleMove> moves = Play(since, since + 30, true, players).Where(one => one.At >= since + 20).Select(one => one.Turn.Move).ToList();
            return string.Join(" ", moves.Take(moves.IndexOf(UncleMove.Pour) + 1));
        }

        [Test]
        public void ForWhoeverIsAloneHeSlurpsHalfAsOften()
        {
            const string With = "Slurp Bite Pour", Without = "Bite Pour";
            Play(100, 122, true, Ann);
            BossPlayer benIsDown = At(2, 40, isDown: true);
            CollectionAssert.AreEqual(new[] { With, Without, With, Without }, new[]
            {
                Round(200, Ann), Round(300, Ann, benIsDown), Round(400, Ann, benIsDown), Round(500, Ann)
            });
            // With a friend every time, and what he did then counts for whoever is alone after it.
            CollectionAssert.AreEqual(new[] { With, With, Without, With }, new[]
            {
                Round(600, Ann, Ben), Round(700, Ann, Ben), Round(800, Ann), Round(900, Ann)
            });
            // He wakes anew.
            chooser.Begin(1000);
            Play(1000, 1022, true, Ann);
            Assert.AreEqual(With, Round(1100, Ann));
        }

        [Test]
        public void ForHisSlurpAndHisBiteHeIsAsWideAsAHillAgain()
        {
            Play(100, 122, true, Ann);
            chooser.Becomes(new UncleForm(UncleShape.Tower, false, 1, (30, 4, 30)), 200, true);
            BossPlayer far = At(1, 79.5f), farther = At(1, 80.5f);
            Assert.IsNull(Next(220, true, far), "45.5 from the middle of a tower that is 4 wide.");
            Assert.AreEqual(UncleMove.Slurp, Next(220, true, Ann).Value.Move);
            chooser.Over(221, true);
            Assert.IsNull(Next(224, true, farther));
            Assert.AreEqual(UncleMove.Bite, Next(224, true, far).Value.Move, "And 12 as this hill.");
        }

        [Test]
        public void HeEndsAnAttackFirst()
        {
            Becomes(UncleShape.Tower, 200, false);
            Assert.IsNotNull(Next(219, false, Ann));
            Assert.IsNull(Next(222, false, Ann));
            chooser.Over(223, false);
            Assert.AreEqual(UncleMove.Pour, Next(224, false, Ann).Value.Move);
        }

        [Test]
        public void ANewWakingForgetsTheLast()
        {
            Play(100, 124, false, Ann);
            Becomes(UncleShape.Tower, 130, false);
            chooser.Begin(300);
            Assert.AreEqual(UncleShape.Hill, chooser.Shape);
            Assert.IsNull(Next(301.4, false, Ann));
            Assert.IsEmpty(Play(301, 324, false, Ann).First(one => one.Turn.Move == UncleMove.Pour).Turn.Targets);
        }

        [Test]
        public void ANewWakingBeginsWithTheFirstPlayerAgain()
        {
            for (int waking = 0; waking < 2; waking++)
            {
                chooser = waking == 0 ? new UncleChooser(Green, n => n - 1) : chooser;
                chooser.Begin(100);
                UncleTurn turn = Next(102, false, Ann, Ben).Value;
                Assert.AreEqual((UncleMove.Pips, 1), (turn.Move, turn.Targets.Single()));
            }
        }

        // ---- Whom he means

        [Test]
        public void PipsGoToEverybodyInTurnAndToTwoAtOnceIfThereAreThree()
        {
            List<int[]> Pips(params BossPlayer[] players)
            {
                HeWakesAtAHundred();
                var targets = new List<int[]>();
                for (int i = 0; i < 40; i++)
                {
                    Becomes(UncleShape.Hill, 200, false);
                    if (Next(201, false, players) is UncleTurn { Move: UncleMove.Pips } turn)
                        targets.Add(turn.Targets.ToArray());
                }
                return targets.Take(4).ToList();
            }
            CollectionAssert.AreEqual(new[] { new[] { 1 }, new[] { 2 }, new[] { 1 }, new[] { 2 } }, Pips(Ben, Ann));
            CollectionAssert.AreEqual(new[] { new[] { 1, 2 }, new[] { 3, 1 }, new[] { 2, 3 }, new[] { 1, 2 } }, Pips(Cat, Ann, Ben));
        }

        [Test]
        public void HeMeansNobodyWhoIsDownOrFarAway()
        {
            Becomes(UncleShape.Tower, 200, false);
            Assert.IsNull(Next(201, false, At(1, 34, isDown: true)));
            Assert.IsNull(Next(201, false, At(1, 76.5f), At(2, -8.5f)), "40 from the edges of a tower.");
            Assert.AreEqual(3, Next(201, false, At(1, 34, isDown: true), At(2, 76.5f), At(3, 75.5f)).Value.Targets.Single());
        }

        [TestCase(-20.5f, false)]
        [TestCase(-19.5f, true)]
        [TestCase(32.5f, true)]
        [TestCase(33.5f, false)]
        public void HeMeansNobodyFarAboveOrBelowHim(float overTheGrass, bool isNear)
        {
            Becomes(UncleShape.Tower, 200, false);
            Assert.AreEqual(isNear, Next(201, false, new BossPlayer(1, new Body(34, 20 + overTheGrass, 0.8f, 0.8f))) != null);
        }

        [Test]
        public void OnlyTheHillHopsAndOnlyInHisRests()
        {
            Assert.AreEqual(0, chooser.HopsFor(100), "He has just stood up.");
            Next(101.5, false, Ann);
            Assert.AreEqual(0, chooser.HopsFor(102), "He attacks.");
            chooser.Over(103, false);
            Assert.AreEqual((1f, 0.25f, 0f), (chooser.HopsFor(103), chooser.HopsFor(103.75), chooser.HopsFor(105)));
            Assert.IsNotNull(Next(104, false, Ann));
            Assert.AreEqual(0, chooser.HopsFor(104));
            chooser.Over(105, true);
            Assert.AreEqual(0.8f, chooser.HopsFor(105), 1e-5f);

            // A tower that spits is rooted too.
            Becomes(UncleShape.Tower, 200, false);
            Assert.AreEqual(0, chooser.HopsFor(200));
            Assert.AreEqual(UncleMove.Pips, Next(201, false, At(1, 60)).Value.Move);
            chooser.Over(202, false);
            Assert.AreEqual(0, chooser.HopsFor(202));
        }

        [Test]
        public void BesideTheHoleThatHeHasBittenHeStays()
        {
            Next(101.5, false, Ann);
            chooser.Over(121, true);
            Assert.AreEqual(UncleMove.Pour, Next(122, true, Ann).Value.Move);
            Becomes(UncleShape.Hill, 126, true);
            Assert.AreEqual(0, chooser.HopsFor(126), "He has just climbed out.");
            Assert.AreEqual(UncleMove.Slurp, Next(146, true, Ann).Value.Move);
            chooser.Over(148, true);
            Assert.AreEqual(0.8f, chooser.HopsFor(148), 1e-5f, "A rest like any other.");
            Assert.AreEqual(UncleMove.Bite, Next(149, true, Ann).Value.Move);
            chooser.Over(151, true);
            Assert.AreEqual(0, chooser.HopsFor(151));
        }

        [TestCase(UncleShape.Tower, 4, UncleMove.Topple, 17)]
        [TestCase(UncleShape.Pancake, 7, UncleMove.Clap, 18)]
        [TestCase(UncleShape.Pancake, 20, UncleMove.Clap, 20)]
        public void WhereHeReachesNobodyHeSpits(UncleShape shape, int hole, UncleMove move, float reach)
        {
            UncleTurn Turn(params BossPlayer[] players)
            {
                Becomes(shape, 200, false, hole);
                return Next(201, false, players).Value;
            }
            Assert.AreEqual(move, Turn(At(1, 34 + reach)).Move);
            Assert.AreEqual(move, Turn(At(1, 34 - reach), At(2, 70)).Move);
            Assert.AreEqual(UncleMove.Pips, Turn(At(1, 34.1f + reach)).Move);
            Assert.AreEqual(UncleMove.Pips, Turn(At(1, 34, isDown: true), At(2, 33.9f - reach)).Move);
        }

        [Test]
        public void WhoeverStandsInTheCornerBesideHimGetsPips()
        {
            Becomes(UncleShape.Tower, 200, false);
            var moves = new List<UncleMove>();
            for (double now = 201; now < 211; now += 2)
            {
                moves.Add(Next(now, false, Ann, Ben).Value.Move);
                chooser.Over(now + 0.5, false, hasTurned: moves.Count == 2);
            }
            CollectionAssert.AreEqual(new[] { UncleMove.Topple, UncleMove.Topple, UncleMove.Pips, UncleMove.Topple, UncleMove.Topple }, moves);

            Next(211, false, Ann, Ben);
            chooser.Over(212, false, hasTurned: true);
            Becomes(UncleShape.Pancake, 220, false);
            Assert.AreEqual(UncleMove.Clap, Next(221, false, Ann, Ben).Value.Move);
        }

        // ---- Three little ones

        private void ThreeOfThem()
        {
            bodies = new Dictionary<int, float> { [0] = 20, [1] = 26, [2] = 32 };
            Becomes(UncleShape.Three, 200, false);
        }

        [Test]
        public void LittleOnesTakeTurnsTheNearestFirst()
        {
            ThreeOfThem();
            List<(double At, UncleTurn Turn)> turns = Play(200, 210, false, At(1, 25), At(2, 38));
            CollectionAssert.AreEqual(new[] { 1, 0, 2, 1, 0, 2 }, turns.Select(one => one.Turn.Body));
            CollectionAssert.AreEqual(new[] { 1, 1, 2, 1, 1, 2 }, turns.Select(one => one.Turn.Targets.Single()));
            Assert.IsTrue(turns.All(one => one.Turn.Move == UncleMove.LittleFlop));
            Assert.AreEqual(1.6, turns[1].At - turns[0].At, 0.11);

            // The next time he comes in three nobody has had a turn yet.
            Play(210, 212, false, At(1, 25));
            Becomes(UncleShape.Three, 230, false);
            Assert.AreEqual(1, Next(231, false, At(1, 25)).Value.Body);
        }

        [Test]
        public void WhoIsLeftGoesOnAndTheLastOneWaitsLonger()
        {
            ThreeOfThem();
            Play(200, 202, false, At(1, 25));
            bodies.Remove(0);
            CollectionAssert.AreEqual(new[] { 2, 1, 2 }, Play(202, 207, false, At(1, 25)).Select(one => one.Turn.Body));
            bodies.Remove(1);
            List<(double At, UncleTurn Turn)> alone = Play(207, 215, false, At(1, 25));
            Assert.IsTrue(alone.All(one => one.Turn.Body == 2));
            Assert.AreEqual(1.9, alone[2].At - alone[1].At, 0.11);
        }

        [Test]
        public void TheyRunTogetherOnlyWhenTheLastFlopIsOver()
        {
            Play(100, 124, false, Ann);
            ThreeOfThem();
            List<(double At, UncleTurn Turn)> turns = Play(200, 225, false, At(1, 25));
            int pour = turns.FindIndex(one => one.Turn.Move == UncleMove.Pour);
            Assert.GreaterOrEqual(turns[pour].At, 220);
            Assert.AreEqual(1.9, turns[pour].At - turns[pour - 1].At, 0.11);
        }
    }
}
