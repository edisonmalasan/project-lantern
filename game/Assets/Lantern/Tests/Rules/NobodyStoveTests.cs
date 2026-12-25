using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // Nobody Home's order of attacks and his Slam (#93): docs/sandbox/ticket-nobody-home.md, section 2.
    public class NobodyStoveTests
    {
        private const int Floor = 12;

        private static readonly NobodyMove[] All = { NobodyMove.Slam, NobodyMove.Gust, NobodyMove.Cough, NobodyMove.Fetch };

        private static List<(NobodyMove Move, bool BelowHalf)> Choices(int seed, int howMany, params NobodyMove[] built)
        {
            var random = new Random(seed);
            var chooser = new NobodyChooser(random.Next, built);
            chooser.Begin();
            var chosen = new List<(NobodyMove, bool)>();
            bool belowHalf = false;
            for (int i = 0; i < howMany; i++)
            {
                if (random.Next(20) == 0)
                    belowHalf = !belowHalf;
                chosen.Add((chooser.Next(belowHalf, new[] { 1 }).Value.Move, belowHalf));
            }
            return chosen;
        }

        [Test]
        public void TheNumbersOfTheMovesStay()
        {
            CollectionAssert.AreEqual(new[] { 0, 1, 2, 3 }, All.Select(move => (int)move));
        }

        [Test]
        public void TheNumbersOfHimAndHisPartsStay()
        {
            Assert.AreEqual(3, NobodyHome.Number);
            Assert.AreEqual((1, 2), ((int)NobodyPart.Door, (int)NobodyPart.Set));
        }

        [Test]
        public void AThousandChoicesKeepEveryRuleOfTheOrder([Values(1, 2, 3)] int seed)
        {
            var chosen = Choices(seed, 1000, All);
            var moves = chosen.Select(one => one.Move).ToList();
            CollectionAssert.AreEquivalent(All, moves.Distinct());
            int sinceFetch = 0;
            for (int i = 0; i < chosen.Count; i++)
            {
                (NobodyMove move, bool belowHalf) = chosen[i];
                bool isGustDue = i >= 3 && !moves.Skip(i - 3).Take(3).Contains(NobodyMove.Gust);
                bool isFetchDue = belowHalf && sinceFetch >= 2;
                if (isGustDue)
                    Assert.AreEqual(NobodyMove.Gust, move, $"{i}: after three without a Gust comes one, also before a Fetch");
                else if (isFetchDue)
                    Assert.AreEqual(NobodyMove.Fetch, move, $"{i}: below half, after two without Fetch");
                if (!belowHalf)
                    Assert.AreNotEqual(NobodyMove.Fetch, move, $"{i}: Fetch only below half");
                if (i > 0 && move == NobodyMove.Slam)
                    Assert.AreNotEqual(NobodyMove.Slam, moves[i - 1], $"{i}: a Slam after a Slam");
                if (i > 1)
                    Assert.IsFalse(move == moves[i - 1] && move == moves[i - 2], $"{i}: three times");
                sinceFetch = !belowHalf || move == NobodyMove.Fetch ? 0 : sinceFetch + 1;
            }
        }

        [Test]
        public void WithOnlyTheSlamBuiltItIsAlwaysTheSlam()
        {
            Assert.IsTrue(Choices(1, 50, NobodyMove.Slam).All(one => one.Move == NobodyMove.Slam));
        }

        [Test]
        public void WhatIsNotBuiltIsNeverChosen()
        {
            var moves = Choices(4, 500, NobodyMove.Slam, NobodyMove.Cough).Select(one => one.Move).Distinct();
            CollectionAssert.AreEquivalent(new[] { NobodyMove.Slam, NobodyMove.Cough }, moves);
        }

        [Test]
        public void EverybodyWhoStandsIsMeantInTurnAndNobodyIfNobodyDoes()
        {
            var chooser = new NobodyChooser(new Random(1).Next, All);
            chooser.Begin();
            Assert.IsNull(chooser.Next(false, new int[0]));
            var meant = Enumerable.Range(0, 4).Select(_ => chooser.Next(false, new[] { 7, 2 }).Value.Target);
            CollectionAssert.AreEqual(new[] { 2, 7, 2, 7 }, meant);
        }

        // ---- The Slam

        private static readonly NobodyHouse House = new NobodyHouse(new Area(40, Floor - 2, 20, 12));

        private static BossStrike Slam(float setLeft) => NobodyOrders.Strike(
            new BossAttack(1, (int)NobodyMove.Slam, 1, 0, 45.5f, NobodyOrders.Slam(setLeft)), House);

        private static Body At(float column, float up = 0) => new Body(40 + column, Floor + up + 0.4f, 0.8f, 0.8f);

        private static bool Hurts(BossStrike strike, Body body) =>
            Enumerable.Range(0, 300).Any(i => Strikes.Meets(strike.Hurting(i / 200f), body));

        [Test]
        public void WhatTheSlamHurtsWasWarnedAndWhatItWarnsHurts([Values(0f, 7f, 16f)] float setLeft)
        {
            Strikes.WhatHurtsWasWarnedAndWhatIsWarnedHurts(Slam(setLeft));
        }

        [Test]
        public void TheSlamWarnsForASecondAndHurtsFor015Seconds()
        {
            BossStrike slam = Slam(0);
            Assert.AreEqual((1f, 1.15f), (slam.Warning, slam.Length));
            Assert.IsEmpty(slam.Hurting(0.99f));
            Assert.IsNotEmpty(slam.Hurting(1.14f));
            Assert.IsEmpty(slam.Hurting(1.16f));
        }

        [Test]
        public void TheSlamHurtsWhoStandsOnTheFloorFromColumn2To17()
        {
            foreach (float column in new[] { 2.4f, 9f, 17.6f })
                Assert.IsTrue(Hurts(Slam(0), At(column)), $"{column}");
            Assert.IsFalse(Hurts(Slam(0), At(1)), "in the doorway");
            Assert.IsFalse(Hurts(Slam(0), At(19)));
        }

        [Test]
        public void TheSlamSparesWhoIsInTheAir()
        {
            Assert.IsTrue(Hurts(Slam(0), At(9, 0.34f)), "half a Block less the margin");
            Assert.IsFalse(Hurts(Slam(0), At(9, 0.36f)));
        }

        [Test]
        public void TheSlamAlsoHurtsOnTheSetWhereverItStands([Values(0f, 7f, 16f)] float setLeft)
        {
            float on = Math.Max(2.4f, Math.Min(17.6f, setLeft + 2));
            Assert.IsTrue(Hurts(Slam(setLeft), At(on, 2)));
            Assert.IsFalse(Hurts(Slam(setLeft), At(on, 2.36f)));
            Assert.IsFalse(Hurts(Slam(setLeft), At(setLeft < 8 ? 15 : 4, 2)), "that high only over the set");
        }

        [Test]
        public void TheSlamBreaksWhatPlayersPlacedOnTheFloorAndNothingElse()
        {
            var world = new World(100, 40);
            var platform = new Spot(48, Floor);
            var higher = new Spot(50, Floor + 1);
            var natural = new Spot(52, Floor);
            world[platform] = new Block(BlockKind.None).Placed(BlockKind.Timber);
            world[higher] = new Block(BlockKind.None).Placed(BlockKind.Timber);
            world[natural] = new Block(BlockKind.Stone);
            CollectionAssert.AreEqual(new[] { platform }, Slam(0).Shattered(world, 0, 1.15f));
        }

        [Test]
        public void AnOrderThatIsNoneOfHisMakesNothing()
        {
            Assert.IsNull(NobodyOrders.Strike(new BossAttack(1, 9, 1, 0, 0, new float[1]), House));
            Assert.IsNull(NobodyOrders.Strike(new BossAttack(1, (int)NobodyMove.Slam, 1, 0, 0, new float[0]), House));
        }
    }
}
