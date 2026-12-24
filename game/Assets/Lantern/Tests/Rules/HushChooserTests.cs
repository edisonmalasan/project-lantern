using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class HushChooserTests
    {
        private static readonly BossPlayer Ann = In(1), Ben = In(2), Cat = In(3);
        private static readonly BossPlayer AnnAtTheDoor = new BossPlayer(1, HushPlace.Standing(15, 11));

        private Random random;
        private HushChooser chooser;

        [SetUp]
        public void SetUp()
        {
            random = new Random(7);
            chooser = new HushChooser(HushPlace.Hall, random.Next);
            chooser.Begin(100);
        }

        [Test]
        public void AloneHeUsesSlamSweepAndTollAndNeverTheSnare()
        {
            CollectionAssert.AreEquivalent(new[] { HushMove.Slam, HushMove.Sweep, HushMove.Toll }, Moves(500, 200, false, Ann).Distinct());
        }

        [Test]
        public void WithoutTheClapperHeHasNoToll() =>
            CollectionAssert.AreEquivalent(new[] { HushMove.Slam, HushMove.Sweep }, Moves(500, 200, true, Ann).Distinct());

        [Test]
        public void NeverTheSameThreeTimesInARowAndSometimesTwice([Values] bool isClapperBroken)
        {
            List<HushMove> moves = Moves(1000, 200, isClapperBroken, Ann);

            Assert.IsFalse(Enumerable.Range(2, moves.Count - 2).Any(i => moves[i] == moves[i - 1] && moves[i] == moves[i - 2]));
            Assert.IsTrue(Enumerable.Range(1, moves.Count - 1).Any(i => moves[i] == moves[i - 1]));
        }

        [Test]
        public void WhileSomebodyStandsInADoorwayItIsAlwaysTheToll([Values] bool isClapperBroken)
        {
            CollectionAssert.AreEqual(Enumerable.Repeat(HushMove.Toll, 20), Moves(20, 200, isClapperBroken, Ben, AnnAtTheDoor));
        }

        [Test]
        public void AGhostInADoorwayChangesNothing()
        {
            var ghost = new BossPlayer(1, AnnAtTheDoor.Body, isDown: true);

            CollectionAssert.Contains(Moves(50, 200, true, Ben, ghost), HushMove.Slam);
            CollectionAssert.DoesNotContain(Moves(50, 200, true, Ben, ghost), HushMove.Toll);
        }

        // It is remembered like any other.
        [Test]
        public void AfterTwoTollsForTheDoorwayTheNextIsAnother()
        {
            for (int i = 0; i < 100; i++)
            {
                Moves(2, 200, false, AnnAtTheDoor);
                Assert.AreNotEqual(HushMove.Toll, Moves(1, 200, false, Ann).Single());
            }
        }

        [Test]
        public void TheSnareComesAfterTenSecondsAndThenEveryTwentyAtMost()
        {
            CollectionAssert.DoesNotContain(Moves(200, 109.9, false, Ann, Ben), HushMove.Snare);
            Assert.AreEqual(1, Moves(200, 110, false, Ann, Ben).Count(move => move == HushMove.Snare));
            Assert.AreEqual(0, Moves(200, 129.9, false, Ann, Ben).Count(move => move == HushMove.Snare));
            Assert.AreEqual(1, Moves(200, 130, true, Ann, Ben).Count(move => move == HushMove.Snare));
        }

        [Test]
        public void NoSnareWhileAFriendIsDown()
        {
            var down = new BossPlayer(3, Cat.Body, isDown: true);

            CollectionAssert.DoesNotContain(Moves(200, 200, false, Ann, down), HushMove.Snare);
            CollectionAssert.DoesNotContain(Moves(200, 200, false, Ann, Ben, down), HushMove.Snare);
        }

        [Test]
        public void HeAimsAtEverybodyInTurnAndNotAtWhoIsDown()
        {
            CollectionAssert.AreEqual(new[] { 1, 2, 3, 1, 2 }, Targets(5, Cat, Ann, Ben));
            CollectionAssert.AreEqual(new[] { 3, 1, 3 }, Targets(3, Ann, new BossPlayer(2, Ben.Body, isDown: true), Cat));
        }

        [Test]
        public void WhoSteppedOutOfHisPlaceIsNoTargetAndNoHelp()
        {
            BossPlayer benOutside = Outside(2);

            CollectionAssert.AreEqual(new[] { 1, 3, 1 }, Targets(3, Ann, benOutside, Cat));
            CollectionAssert.DoesNotContain(Moves(200, 200, false, Ann, benOutside), HushMove.Snare);
            CollectionAssert.Contains(Moves(200, 200, false, Ann, benOutside, Cat), HushMove.Snare);
            Assert.IsNull(chooser.Next(200, false, new[] { Outside(1), benOutside }));
        }

        [Test]
        public void WithNobodyStandingThereIsNoAttack()
        {
            Assert.IsNull(chooser.Next(200, false, new[] { new BossPlayer(1, Ann.Body, isDown: true) }));
            Assert.IsNull(chooser.Next(200, false, new BossPlayer[0]));
        }

        [Test]
        public void ANewFightForgetsTheLast()
        {
            Moves(2, 200, false, AnnAtTheDoor);
            Targets(1, Ann, Ben);
            Moves(200, 200, false, Ann, Ben);

            bool tolled = false;
            for (int i = 0; i < 50; i++)
            {
                Moves(2, 200, false, AnnAtTheDoor);
                chooser.Begin(300);
                (HushMove move, int target) = chooser.Next(300, false, new[] { Ann, Ben }).Value;
                Assert.AreEqual(1, target);
                Assert.AreNotEqual(HushMove.Snare, move);
                tolled |= move == HushMove.Toll;
            }
            Assert.IsTrue(tolled, "Two Tolls of the last fight do not count.");
        }

        private static BossPlayer In(int id) => new BossPlayer(id, HushPlace.Standing(25 + id, 11));

        private static BossPlayer Outside(int id) => new BossPlayer(id, HushPlace.Standing(10, 11));

        private List<HushMove> Moves(int count, double now, bool isClapperBroken, params BossPlayer[] players) =>
            Enumerable.Range(0, count).Select(_ => chooser.Next(now, isClapperBroken, players).Value.Move).ToList();

        private List<int> Targets(int count, params BossPlayer[] players) =>
            Enumerable.Range(0, count).Select(_ => chooser.Next(100, false, players).Value.Target).ToList();
    }
}
