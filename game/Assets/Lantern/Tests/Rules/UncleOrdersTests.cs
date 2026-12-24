using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // Great-Uncle Gulp's attacks between the PCs (#74). His green lies on the flat ground.
    public sealed partial class WorldMessagesTests
    {
        private static readonly UncleGreen Green = new UncleGreen(new Area(140, Ground, 48, 18), Ground - 1);

        private static float[] Order(UncleShape shape, bool right = true, bool hasNotch = false, int thingsOut = 0, params float[] targets) =>
            UncleOrders.Details(right, new UncleForm(shape, hasNotch, thingsOut, HoleOf(shape)), 0, targets);

        private static (int, int, int) HoleOf(UncleShape shape) =>
            shape == UncleShape.Tower ? (162, 3, 163) : shape == UncleShape.Pancake ? (158, 12, 160) : default;

        private BossStrike MadeOf(UncleMove move, float fromX, params float[] details) =>
            UncleOrders.Strike(new BossAttack(1, (int)move, 1, 0, fromX, details), truth, Green);

        private static string Told(BossStrike strike) => FormattableString.Invariant($"{strike.GetType().Name} {strike.Warning} {strike.Length} ")
            + string.Join(" ", strike.Warned.Select(strip => FormattableString.Invariant(
                $"{strip.Left},{strip.Right},{strip.BottomLeft},{strip.BottomRight},{strip.TopLeft},{strip.TopRight}")));

        [Test]
        public void NoTwoBossesHaveTheSameNumber() => Assert.AreEqual((1, 2), (Hush.Number, Uncle.Number));

        [Test]
        public void HisBoxIsThatOfHisShape()
        {
            (int, int) Box(UncleShape shape, int thingsOut = 0) => new UncleForm(shape, false, thingsOut, HoleOf(shape)).Box;
            CollectionAssert.AreEqual(Uncle.Hill, Enumerable.Range(0, 4).Select(thingsOut => Box(UncleShape.Hill, thingsOut)));
            Assert.AreEqual(((4, 13), (16, 3), (5, 5), (3, 3)),
                (Box(UncleShape.Tower, 1), Box(UncleShape.Pancake, 2), Box(UncleShape.Ball, 3), Box(UncleShape.Three)));
            Assert.Throws<ArgumentOutOfRangeException>(() => new UncleForm(UncleShape.Hill, false, 4));
            Assert.Throws<ArgumentOutOfRangeException>(() => new UncleForm(UncleShape.Hill, false, -1));
            Assert.Throws<ArgumentOutOfRangeException>(() => new UncleForm((UncleShape)5, false, 0));
            Assert.AreEqual((19, 3), new UncleForm(UncleShape.Pancake, false, 0, (150, 19, 150)).Box);
        }

        [Test]
        public void TowerAndPancakeStandOverTheirHole()
        {
            float Middle(UncleShape shape, int left, int wide) => new UncleForm(shape, false, 0, (left, wide, left)).Middle(Green, 170);
            Assert.AreEqual((163.5f, 164f, 160f), (Middle(UncleShape.Tower, 162, 3), Middle(UncleShape.Pancake, 160, 8), Middle(UncleShape.Pancake, 150, 20)));
            // As near to a wall as it lets them.
            Assert.AreEqual((143f, 185f, 149f), (Middle(UncleShape.Tower, 141, 2), Middle(UncleShape.Tower, 185, 2), Middle(UncleShape.Pancake, 141, 7)));
            Assert.AreEqual((170f, 180f), (new UncleForm(UncleShape.Ball, false, 0).Middle(Green, 170), new UncleForm(UncleShape.Hill, false, 0).Middle(Green, 200)));

            Assert.Throws<ArgumentOutOfRangeException>(() => new UncleForm(UncleShape.Tower, false, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => new UncleForm(UncleShape.Pancake, false, 0, (-1, 7, 0)));
            Assert.Throws<ArgumentOutOfRangeException>(() => new UncleForm(UncleShape.Ball, false, 0, (150, 5, 150)));
            Assert.Throws<ArgumentOutOfRangeException>(() => new UncleForm(UncleShape.Tower, false, 0, (150, 3, 149)));
            Assert.Throws<ArgumentOutOfRangeException>(() => new UncleForm(UncleShape.Tower, false, 0, (150, 3, 153)));
            Assert.AreEqual((152, (int?)null), (new UncleForm(UncleShape.Tower, false, 0, (150, 3, 152)).Leaves, new UncleForm(UncleShape.Hill, false, 0).Leaves));
        }

        [Test]
        public void HeComesOutOfHisHoleInItsForm()
        {
            UncleForm Form() => UncleForm.Of(UnclePour.Shape(truth, Green, 14, 160, true), 2);
            void Dig(int from, int to, int deep)
            {
                for (int x = from; x <= to; x++)
                    for (int y = 1; y <= deep; y++)
                        truth[new Spot(x, Ground - y)] = default;
            }
            Assert.AreEqual((UncleShape.Hill, 2, (0, 0, 0)), (Form().Shape, Form().ThingsOut, Form().Hole));
            Dig(170, 172, 5);
            Assert.AreEqual((UncleShape.Tower, false, (170, 3, 170)), (Form().Shape, Form().HasNotch, Form().Hole));
            truth[new Spot(171, Ground - 2)] = default(Block).Placed(BlockKind.Timber, BlockShape.Full);
            Assert.IsTrue(Form().HasNotch);
            Dig(173, 174, 5);
            Assert.AreEqual((UncleShape.Ball, (0, 0, 0)), (Form().Shape, Form().Hole));
        }

        [Test]
        public void NobodyPutsABlockIntoHisHoleWhileHeStandsInIt()
        {
            Pc reed = Joined(1, character: With(new Stack(ItemKind.Brick, 5)));
            host.SetBoss(new BossState(Uncle.Number, Green.Place, BossPhase.Fighting, now, 1, Uncle.Health, 0));
            void AssertPlaces(Refusal refusal, int x)
            {
                var spot = new Spot(x, Ground);
                Assert.AreEqual(Refusal.None, reed.Guest.Place(10, spot, BlockShape.Full, reed.Body, Nobody));
                Play(1);
                Assert.AreEqual(refusal == Refusal.None ? BlockKind.Brick : BlockKind.None, truth[spot].Kind, $"column {x}");
                AssertTheSame(reed);
            }

            host.BossFills(Uncle.Number, new Area(163, Ground, 2, 1));
            AssertPlaces(Refusal.SomebodyThere, 163);
            AssertPlaces(Refusal.SomebodyThere, 164);
            AssertPlaces(Refusal.None, 162);
            host.SetBoss(host.BossNow(Uncle.Number).Value.In(BossPhase.Beaten, now));
            AssertPlaces(Refusal.None, 163);
        }

        [Test]
        public void EveryPcMakesTheSameAttackOfHis()
        {
            Pc reed = Joined(1);
            host.SetBoss(new BossState(Uncle.Number, Green.Place, BossPhase.Fighting, now, 1, Uncle.Health, 0));
            Play(1);
            var there = new List<string>();
            reed.Guest.BossAttacks += (boss, attack) => there.Add(Told(UncleOrders.Strike(attack, reed.Guest.World, Green)));
            var moves = new[]
            {
                (UncleMove.Flop, UncleShape.Hill), (UncleMove.Pips, UncleShape.Hill), (UncleMove.Pour, UncleShape.Tower), (UncleMove.Topple, UncleShape.Tower),
                (UncleMove.Clap, UncleShape.Pancake), (UncleMove.Roll, UncleShape.Ball), (UncleMove.LittleFlop, UncleShape.Three), (UncleMove.Bite, UncleShape.Hill)
            };
            var random = new Random(1);
            for (int i = 0; i < 32; i++)
            {
                (UncleMove move, UncleShape shape) = moves[i % moves.Length];
                var spot = new Spot(145 + random.Next(38), Ground - 1 + random.Next(2));
                truth[spot] = truth[spot].Kind == BlockKind.None ? truth[spot].Placed(BlockKind.Timber, BlockShape.Full) : default;
                host.Changed(spot);
                float[] targets = move == UncleMove.Pips ? new[] { 150.5f + random.Next(30), 150.5f }.Take(1 + i / 8 % 2).ToArray() : new float[0];
                BossAttack order = host.BossAttacks(Uncle.Number, (int)move, 1, now, 150 + random.Next(25), Order(shape, i % 3 == 0, i % 2 == 0, i % 4, targets));
                string here = Told(UncleOrders.Strike(order, truth, Green));
                Play(0.3);
                Assert.AreEqual(i + 1, there.Count);
                Assert.AreEqual(here, there[i]);
            }
        }

        [Test]
        public void AnOrderOfHisMakesTheAttackItNames([Values] bool right)
        {
            void AssertMade(BossStrike wanted, UncleMove move, float[] details) => Assert.AreEqual(Told(wanted), Told(MadeOf(move, 164, details)), move.ToString());

            AssertMade(new UncleFlop(truth, Green, 12, 8, 164, right), UncleMove.Flop, Order(UncleShape.Hill, right, thingsOut: 1));
            AssertMade(new UnclePips(truth, Green, 10, 7, 164, new[] { 150f }), UncleMove.Pips, Order(UncleShape.Hill, right, false, 2, 150));
            AssertMade(new UnclePips(truth, Green, 14, 9, 164, new[] { 150f, 180 }), UncleMove.Pips, Order(UncleShape.Hill, right, false, 0, 150, 180));
            AssertMade(new UnclePour(truth, Green, 16, 164, right, 160), UncleMove.Pour, Order(UncleShape.Pancake, right));
            AssertMade(new UnclePour(truth, Green, 14, 164, right), UncleMove.Pour, Order(UncleShape.Hill, right));
            AssertMade(UncleFall.Clap(truth, Green, 16, 164, right), UncleMove.Clap, Order(UncleShape.Pancake, right));
            AssertMade(UncleFlop.Little(truth, Green, 164, right), UncleMove.LittleFlop, Order(UncleShape.Three, right));
            AssertMade(new UncleBite(Green, 8, 164, right), UncleMove.Bite, Order(UncleShape.Hill, right, thingsOut: 3));
            foreach (bool hasNotch in new[] { false, true })
            {
                AssertMade(UncleFall.Topple(truth, Green, 163.5f, right, hasNotch), UncleMove.Topple, Order(UncleShape.Tower, right, hasNotch));
                AssertMade(new UncleRoll(truth, Green, 164, right, hasNotch), UncleMove.Roll, Order(UncleShape.Ball, right, hasNotch));
            }

            AssertMade(new UnclePips(truth, Green, 4, 13, 163.5f, new[] { 180f }), UncleMove.Pips, Order(UncleShape.Tower, right, false, 0, 180));
            AssertMade(new UnclePips(truth, Green, 16, 3, 164, new[] { 150f, 180 }), UncleMove.Pips, Order(UncleShape.Pancake, right, false, 0, 150, 180));

            var boat = new[] { new UncleProp(UncleThing.Boat, 148, Ground) };
            float[] atOne = Order(UncleShape.Hill, right, false, 0, 150);
            Assert.AreEqual(Told(new UnclePips(truth, Green, 14, 9, 164, new[] { 150f }, boat)),
                Told(UncleOrders.Strike(new BossAttack(1, (int)UncleMove.Pips, 1, 0, 164, atOne), truth, Green, boat)));
            Assert.AreNotEqual(Told(new UnclePips(truth, Green, 14, 9, 164, new[] { 150f }, boat)), Told(MadeOf(UncleMove.Pips, 164, atOne)));

            // Nobody is further out than the walls.
            Assert.AreEqual(Told(new UncleFlop(truth, Green, 14, 9, 180, right)), Told(MadeOf(UncleMove.Flop, 1e30f, Order(UncleShape.Hill, right))));
            Assert.AreEqual(Told(new UnclePips(truth, Green, 14, 9, 164, new[] { 186.5f })),
                Told(MadeOf(UncleMove.Pips, 164, Order(UncleShape.Hill, right, false, 0, 1e30f))));
        }

        [Test]
        public void AnOrderSaysHowHeLooksAndWhichOfThem()
        {
            var attack = new BossAttack(1, (int)UncleMove.LittleFlop, 1, 0, 164, UncleOrders.Details(true, new UncleForm(UncleShape.Three, true, 2), 1));
            UncleForm form = UncleOrders.Form(attack).Value;
            Assert.AreEqual((UncleShape.Three, true, 2, 1), (form.Shape, form.HasNotch, form.ThingsOut, UncleOrders.Body(attack)));
        }

        [Test]
        public void AnOrderSaysInWhichHoleHeStandsAndThatOneDoesNotHoldHim()
        {
            for (int x = 162; x <= 164; x++)
                for (int y = 1; y <= 5; y++)
                    truth[new Spot(x, Ground - y)] = default;
            float[] details = Order(UncleShape.Tower);
            Assert.AreEqual((162, 3, 163), UncleOrders.Form(new BossAttack(1, (int)UncleMove.Pour, 1, 0, 163.5f, details)).Value.Hole);
            var pour = (UnclePour)MadeOf(UncleMove.Pour, 163.5f, details);
            Assert.IsEmpty(pour.Mould.Holes);
            Assert.AreEqual(1, new UnclePour(truth, Green, 4, 163.5f, true).Mould.Holes.Count);
        }

        [Test]
        public void WhatIsNoOrderOfHisMakesNothing()
        {
            Assert.IsNotNull(MadeOf(UncleMove.Flop, 164, 1, 0, 0, 3, 2, 0, 0, 0));
            Assert.IsNull(MadeOf(UncleMove.Flop, 164));
            Assert.IsNull(MadeOf(UncleMove.Flop, 164, 1, 0, 0, 0, 0, 0, 0));
            Assert.IsNull(MadeOf(UncleMove.Flop, 164, 1, 5, 0, 0, 0, 0, 0, 0));
            Assert.IsNull(MadeOf(UncleMove.Pour, 164, 1, 5, 0, 0, 0, 0, 0, 0));
            Assert.IsNull(MadeOf(UncleMove.Flop, 164, 1, -1, 0, 0, 0, 0, 0, 0));
            Assert.IsNull(MadeOf(UncleMove.Flop, 164, 1, 0.5f, 0, 0, 0, 0, 0, 0));
            Assert.IsNull(MadeOf(UncleMove.Flop, 164, 1, 0, 0, 4, 0, 0, 0, 0));
            Assert.IsNull(MadeOf(UncleMove.Flop, 164, 1, 0, 0, 0, 3, 0, 0, 0));
            Assert.IsNotNull(MadeOf(UncleMove.Pour, 164, 1, 1, 0, 0, 0, 150, 3, 152));
            Assert.IsNull(MadeOf(UncleMove.Pour, 164, 1, 1, 0, 0, 0, 150, 3, 153), "Its mouth is beside it.");
            Assert.IsNull(MadeOf(UncleMove.Pour, 164, 1, 1, 0, 0, 0, 150, 3, 149));
            Assert.IsNull(MadeOf(UncleMove.Pour, 164, 1, 1, 0, 0, 0, 150, 3, 150.5f));
            Assert.IsNull(MadeOf(UncleMove.Pour, 164, 1, 1, 0, 0, 0, 150, 0, 150), "A tower without a hole.");
            Assert.IsNull(MadeOf(UncleMove.Pour, 164, 1, 0, 0, 0, 0, 150, 3, 150), "A hill in one.");
            Assert.IsNull(MadeOf(UncleMove.Pour, 164, 1, 1, 0, 0, 0, -1, 3, 0));
            Assert.IsNull(MadeOf(UncleMove.Pour, 164, 1, 1, 0, 0, 0, 150, 70000, 150));
            Assert.IsNull(MadeOf(UncleMove.Flop, 164, Order(UncleShape.Ball)), "A ball does not flop.");
            Assert.IsNull(MadeOf(UncleMove.Pips, 164, Order(UncleShape.Ball, targets: 150)));
            Assert.IsNull(MadeOf(UncleMove.Topple, 164, Order(UncleShape.Hill)));
            Assert.IsNull(MadeOf(UncleMove.Clap, 164, Order(UncleShape.Hill)));
            Assert.IsNull(MadeOf(UncleMove.Roll, 164, Order(UncleShape.Hill)));
            Assert.IsNull(MadeOf(UncleMove.LittleFlop, 164, Order(UncleShape.Hill)));
            Assert.IsNull(MadeOf(UncleMove.Bite, 164, Order(UncleShape.Ball)));
            Assert.IsNull(MadeOf(UncleMove.Pips, 164, Order(UncleShape.Hill)), "At nobody.");
            Assert.IsNull(MadeOf(UncleMove.Pips, 164, Order(UncleShape.Hill, targets: new[] { 150f, 160, 170 })));
            Assert.IsNull(MadeOf(UncleMove.Flop, 164, Order(UncleShape.Hill, targets: 150)));
            Assert.IsNull(MadeOf(UncleMove.Slurp, 164, Order(UncleShape.Hill)));
        }
    }
}
