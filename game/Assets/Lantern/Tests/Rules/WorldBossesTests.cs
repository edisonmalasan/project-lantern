using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // What everybody hears of bosses, on Old Hush (#63). His hall stands on the flat ground, over four Chunks.
    public sealed partial class WorldMessagesTests
    {
        private static readonly Area HushStands = new Area(145, Ground - 2, 32, 17);
        private static readonly HushHall Hall = new HushHall(HushStands);
        private static readonly ItemKind[] Two = { ItemKind.StreetLamp, ItemKind.LowNote };

        private BossState Hanging => new BossState(Hush.Number, HushStands, BossPhase.Waiting, now, 1, Hush.HealthFor(1), Hush.ClapperFor(1));

        private BossState Now => host.BossNow(Hush.Number).Value;

        private void HushFights()
        {
            host.SetBoss(Hanging);
            host.SetBoss(Now.In(BossPhase.Fighting, now));
        }

        private BossAttack Slam(float targetX = 165) =>
            host.BossAttacks(Hush.Number, (int)HushMove.Slam, 1, now, Hall.Middle, HushOrders.Slam(targetX));

        // The longest way there is, one step of the clock, and nothing besides.
        private void PlayOneWay() => Play(PretendLine.OneWay + 0.045 + Tick);

        private static (int, int, int, double, float, string) All(BossAttack attack) =>
            (attack.Number, attack.Move, attack.Target, attack.Begins, attack.FromX, string.Join(" ", attack.Details));

        private void AssertTheSameBosses(Pc pc)
        {
            CollectionAssert.AreEquivalent(new[] { Hush.Number }, pc.Guest.Bosses.Keys);
            Assert.AreEqual(Now, pc.Guest.Bosses[Hush.Number], $"player {pc.Player}");
            Assert.AreEqual(host.SnareOf(Hush.Number), pc.Guest.Snares.TryGetValue(Hush.Number, out BossSnare snare) ? snare : (BossSnare?)null,
                $"player {pc.Player}: who is snared");
            CollectionAssert.AreEqual(host.PartsOf(Hush.Number), pc.Guest.PartsOf(Hush.Number), $"player {pc.Player}: the parts");
        }

        // The ring hint belongs to one player and one visit (#102). The Host answers the hits on the usual line.
        private void HushHit(Pc pc, bool toll, int damage = 1)
        {
            host.BossHurts = by => damage;
            BossAttack attack = toll ? host.BossAttacks(Hush.Number, (int)HushMove.Toll, pc.Player, now, Hall.Middle,
                HushOrders.Toll(new[] { 0f, 90 })) : Slam();
            Play(0.4);
            if (toll)
                Slam(); // By the time the answer comes even Attacks has forgotten the rings.
            int before = Life(pc.Player).Health;
            pc.Guest.BeHit(HurtBy.Boss(Hush.Number, attack.Number), now, pc.Body);
            Play(1.4);
            Assert.AreEqual(before - damage, Life(pc.Player).Health);
        }

        private void HushLoss()
        {
            host.SetBoss(Now.In(BossPhase.Lost, now));
            Play(0.4);
            host.BossLost(Hush.Number, new BossLoss(3, 0.5f, 1, 4, 2, 1));
            Play(0.5);
        }

        [TestCase(1, true)]
        [TestCase(2, false)]
        [TestCase(4, true)]
        public void RingsFirstHelpAtTheNextLonelyLossWithARing(int before, bool here)
        {
            Pc wick = here ? HostsOwn() : Joined(1);
            Pc friend = Joined(2, 163.5f);
            for (int i = 0; i < before; i++)
            {
                HushFights();
                HushHit(wick, i == 0 && before == 2);
                HushLoss();
                Assert.IsFalse(wick.Guest.ShowsRings);
            }
            HushFights();
            HushHit(wick, true);
            HushHit(wick, false);
            Assert.IsFalse(wick.Guest.ShowsRings);
            HushLoss();
            Assert.IsTrue(wick.Guest.ShowsRings);
            Assert.IsFalse(friend.Guest.ShowsRings);

            HushFights();
            Play(0.5);
            Assert.IsFalse(wick.Guest.ShowsRings);
            HushHit(friend, true);
            HushLoss();
            Assert.IsFalse(friend.Guest.ShowsRings, "the losses before were Wick's");
            HushFights();
            HushHit(wick, true);
            HushLoss();
            Assert.IsFalse(wick.Guest.ShowsRings, "once in a visit");
        }

        [Test]
        public void RingsIgnoreRetreatsAndCompanyAndHitsThatTookNothing()
        {
            Pc reed = Joined(1);
            HushFights();
            HushHit(reed, true);
            host.SetBoss(Hanging);
            HushFights();
            HushHit(reed, true);
            host.SetBoss(Now.For(2));
            host.SetBoss(Now.For(1));
            HushLoss();
            Assert.IsFalse(reed.Guest.ShowsRings);

            HushFights();
            HushHit(reed, true);
            HushLoss();
            Assert.IsFalse(reed.Guest.ShowsRings, "only the first alone");
            HushFights();
            HushHit(reed, true, 0);
            HushHit(reed, false);
            HushLoss();
            Assert.IsFalse(reed.Guest.ShowsRings);
            HushFights();
            HushHit(reed, true);
            host.SetBoss(Now.For(2));
            HushLoss();
            Assert.IsFalse(reed.Guest.ShowsRings);
            HushFights();
            HushHit(reed, true);
            HushLoss();
            Assert.IsTrue(reed.Guest.ShowsRings);
        }

        [Test]
        public void RingsBeginAgainWhenTheSamePlayerReturns()
        {
            var who = NewCharacter("Reed");
            for (int visit = 1; visit <= 3; visit++)
            {
                Pc reed = Joined(1, 160.5f, who);
                Assert.IsFalse(reed.Guest.ShowsRings);
                HushFights();
                HushHit(reed, true);
                HushLoss();
                Assert.IsFalse(reed.Guest.ShowsRings);
                if (visit > 1)
                {
                    HushFights();
                    HushHit(reed, true);
                    HushLoss();
                    Assert.IsTrue(reed.Guest.ShowsRings);
                }
                Leave(reed);
                who = SameAgain(reed);
            }
        }

        [Test]
        public void RingsIgnoreTwoLossesToGreatUncleGulp()
        {
            Pc wick = HostsOwn();
            host.BossHurts = by => 1;
            for (int i = 0; i < 2; i++)
            {
                HushFights(); // Somebody else is at the Belfry.
                var uncle = new BossState(Uncle.Number, Green.Place, BossPhase.Fighting, now, 1, Uncle.Health, 0);
                host.SetBoss(uncle);
                BossAttack other = host.BossAttacks(Uncle.Number, (int)HushMove.Toll, wick.Player, now, Hall.Middle);
                wick.Guest.BeHit(HurtBy.Boss(Uncle.Number, other.Number), now, wick.Body);
                Play(1.4);
                Assert.AreEqual(99 - i, Life(wick.Player).Health);
                host.SetBoss(uncle.In(BossPhase.Lost, now));
                host.BossLost(Uncle.Number, new BossLoss(3, 0.5f, 1, 4, 2, 1));
                HushLoss();
                Assert.IsFalse(wick.Guest.ShowsRings);
            }
            HushFights();
            HushHit(wick, true);
            HushLoss();
            Assert.IsFalse(wick.Guest.ShowsRings, "the first loss at the Belfry");
        }

        [Test]
        public void RingsNeedOldHushHimselfAndHisLoss()
        {
            Pc wick = HostsOwn();
            HushFights();
            HushHit(wick, false);
            HushLoss();
            HushFights();
            host.SetBoss(new BossState(Uncle.Number, Green.Place, BossPhase.Fighting, now, 1, Uncle.Health, 0));
            BossAttack other = host.BossAttacks(Uncle.Number, (int)HushMove.Toll, wick.Player, now, Hall.Middle);
            wick.Guest.BeHit(HurtBy.Boss(Uncle.Number, other.Number), now, wick.Body);
            Play(1.4);
            HushHit(wick, false);
            HushLoss();
            Assert.IsFalse(wick.Guest.ShowsRings);
            HushFights();
            HushHit(wick, true);
            host.BossLost(Uncle.Number, new BossLoss(3, 0.5f, 1, 4, 2, 1));
            Assert.IsFalse(wick.Guest.ShowsRings);
            HushLoss();
            Assert.IsTrue(wick.Guest.ShowsRings);
        }

        // ---- How it stands with him

        [Test]
        public void EverybodyHearsAtOnceHowItStandsWithABossAlsoWhoComesInLater()
        {
            Pc reed = Joined(1), wick = JoinedHere(2, 163.5f, With());
            Assert.IsNull(host.BossNow(Hush.Number));
            host.SetBoss(Hanging);
            foreach (BossState next in new[]
            {
                Now.In(BossPhase.Fighting, now + 1), Now.For(2).With(1400, 350), Now.With(1399, 0), Now.In(BossPhase.Lost, now + 2),
                Now.In(BossPhase.Beaten, now + 3), Now.In(BossPhase.Beaten, now + 4), Now.In(BossPhase.Waiting, now + 5),
                new BossState(Hush.Number, new Area(145, Ground - 2, 32, 18), BossPhase.Waiting, now + 5, 1, 1050, 262)
            })
            {
                host.SetBoss(next);
                Assert.AreEqual(next, Now);
                AssertTheSameBosses(wick);
                PlayOneWay();
                AssertTheSameBosses(reed);
            }

            host.SetBoss(Now.In(BossPhase.Fighting, now));
            host.SetBoss(Now.With(1000, 200));
            AssertTheSameBosses(Joined(3));
            AssertTheSameBosses(JoinedHere(4, 164.5f, With()));
        }

        // As one that was beaten before the World was closed, or that has no Boss Part at all.
        [Test]
        public void ANewBossWithoutAPartIsToldAtOnceToo([Values(0, 1, 65535)] int number,
            [Values(BossPhase.Waiting, BossPhase.Beaten)] BossPhase phase)
        {
            Pc reed = Joined(1), wick = JoinedHere(2, 163.5f, With());
            var one = new BossState(number, HushStands, phase, now, 1, phase == BossPhase.Beaten ? 0 : 900, 0);
            host.SetBoss(one);
            Assert.AreEqual(one, wick.Guest.Bosses[number]);
            Play(0.5);
            Assert.AreEqual(one, reed.Guest.Bosses[number]);
            Assert.AreEqual(1, reed.ToGuest.Sent.Count(message => message[0] == 82), "once");
        }

        [Test]
        public void HisHealthAloneIsToldTenTimesASecondAndTheLastOfItAlways()
        {
            Pc reed = Joined(1);
            HushFights();
            Play(1);
            int before = Told();
            for (int i = 1; i <= 100; i++)
            {
                host.SetBoss(Now.With(1000 - i, 200 - i));
                PlayATick();
            }
            Assert.That(Told() - before, Is.InRange(16, 21), "in 2 seconds");
            Play(0.5);
            AssertTheSameBosses(reed);
            before = Told();
            Play(1);
            host.SetBoss(Now);
            Play(1);
            Assert.AreEqual(before, Told(), "nothing changed");

            // Broken: that is seen at once, also right after another message.
            host.SetBoss(Now.With(899, 100));
            PlayATick();
            host.SetBoss(Now.With(890, 0));
            Assert.AreEqual(before + 2, Told());
            host.SetBoss(Now.With(890, 50));
            Assert.AreEqual(before + 3, Told(), "whole again");

            int Told() => reed.ToGuest.Sent.Count(message => message[0] == 82);
        }

        // ---- His attacks

        [Test]
        public void EveryAttackIsHeardOnceWithTheTimeItsWarningBegins()
        {
            Pc reed = Joined(1), wick = JoinedHere(2, 163.5f, With());
            HushFights();
            Play(1);
            var heard = new Dictionary<Pc, List<BossAttack>>();
            foreach (Pc pc in pcs)
            {
                heard[pc] = new List<BossAttack>();
                pc.Guest.BossAttacks += (boss, attack) => heard[pc].Add(attack);
            }
            var orders = new List<BossAttack>();
            foreach ((HushMove move, float[] details) in new[]
            {
                (HushMove.Slam, HushOrders.Slam(150.5f)), (HushMove.Sweep, HushOrders.Sweep(true, false)), (HushMove.Sweep, HushOrders.Sweep(false, true)),
                (HushMove.Toll, HushOrders.Toll(new[] { 0, -90, 45.5f })), (HushMove.Snare, new float[0]), (HushMove.Slam, HushOrders.Slam(170))
            })
            {
                orders.Add(host.BossAttacks(Hush.Number, (int)move, 1 + orders.Count % 2, now + 0.25, 160 + orders.Count, details));
                Assert.AreEqual(((int)move, 1 + (orders.Count - 1) % 2, now + 0.25, 159f + orders.Count),
                    (orders.Last().Move, orders.Last().Target, orders.Last().Begins, orders.Last().FromX));
                CollectionAssert.AreEqual(details, orders.Last().Details);
                PlayOneWay();
                Assert.AreEqual(orders.Count, heard[reed].Count, "after one way");
                Assert.AreEqual(All(orders.Last()), All(reed.Guest.Attacks[Hush.Number]));
            }
            foreach (Pc pc in pcs)
                CollectionAssert.AreEqual(orders.Select(All), heard[pc].Select(All), $"player {pc.Player}");
            Assert.AreEqual(orders.Count, orders.Select(order => order.Number).Distinct().Count());
        }

        [Test]
        public void EveryPcMakesTheSameAttackAlsoOnGroundThatJustChanged()
        {
            Pc reed = Joined(1);
            HushFights();
            Play(1);
            var there = new List<HushAttack>();
            reed.Guest.BossAttacks += (boss, attack) => there.Add(HushOrders.Strike(attack, reed.Guest.World, Hall));
            var random = new Random(1);
            for (int i = 0; i < 30; i++)
            {
                var spot = new Spot(150 + random.Next(20), Ground);
                truth[spot] = truth[spot].Kind == BlockKind.None ? truth[spot].Placed(BlockKind.Timber, BlockShape.Full) : default;
                host.Changed(spot);
                BossAttack order = i % 2 == 0
                    ? Slam(150 + random.Next(20))
                    : host.BossAttacks(Hush.Number, (int)HushMove.Sweep, 1, now, 155, HushOrders.Sweep(i % 4 == 1, i % 8 > 4));
                HushAttack here = HushOrders.Strike(order, truth, Hall);
                // What changes afterwards is too late for both.
                var later = new Spot(150 + random.Next(20), Ground + 1);
                truth[later] = truth[later].Kind == BlockKind.None ? truth[later].Placed(BlockKind.Timber, BlockShape.Full) : default;
                host.Changed(later);
                Play(0.3);

                Assert.AreEqual(i + 1, there.Count);
                Assert.AreEqual((here.Length, here.Warning), (there[i].Length, there[i].Warning));
                CollectionAssert.AreEqual(here.Warned.Select(Ends), there[i].Warned.Select(Ends));
                Assert.AreEqual(here.Rim(0), there[i].Rim(0));
                Assert.AreEqual(here.Rim(1), there[i].Rim(1));
            }

            (float, float, float, float, float, float) Ends(DangerStrip strip) =>
                (strip.Left, strip.Right, strip.BottomLeft, strip.BottomRight, strip.TopLeft, strip.TopRight);
        }

        [Test]
        public void AnOrderMakesTheAttackItNames()
        {
            var slam = (HushSlam)Made(HushMove.Slam, 155, HushOrders.Slam(165.5f));
            Assert.AreEqual((155f, 165.5f), (slam.Rim(0).X, slam.Rim(slam.Lands).X));
            HushAttack right = Made(HushMove.Sweep, 155, HushOrders.Sweep(true, false)), left = Made(HushMove.Sweep, 155, HushOrders.Sweep(false, false)),
                fast = Made(HushMove.Sweep, 155, HushOrders.Sweep(true, true));
            Assert.Less(right.Rim(right.Warning).X, 155);
            Assert.Greater(left.Rim(left.Warning).X, 155);
            Assert.AreEqual(155, right.Rim(0).X);
            Assert.AreEqual(right.Length, left.Length);
            Assert.Less(fast.Length, right.Length);

            HushToll toll = HushOrders.Rings(Order(HushMove.Toll, 155, HushOrders.Toll(new[] { 0f, 90 })), Hall);
            Assert.AreEqual(2, toll.Rings);
            Assert.IsTrue(toll.IsInGap(1, 90));
            Assert.IsFalse(toll.IsInGap(0, 90));

            // From further out than any wall, he starts at the wall.
            Assert.That(Made(HushMove.Slam, 1e30f, HushOrders.Slam(160)).Rim(0).X, Is.InRange(170f, 176f));
            Assert.That(Made(HushMove.Sweep, -1e30f, HushOrders.Sweep(true, true)).Rim(0).X, Is.InRange(146f, 150f));

            // No order of his.
            Assert.IsNull(Made(HushMove.Slam, 155));
            Assert.IsNull(Made(HushMove.Slam, 155, 1, 2));
            Assert.IsNull(Made(HushMove.Sweep, 155, 1));
            Assert.IsNull(Made(HushMove.Toll, 155, 1));
            Assert.IsNull(Made(HushMove.Snare, 155, 1));
            Assert.IsNull(Made((HushMove)200, 155, 1));
            Assert.IsNull(HushOrders.Rings(Order(HushMove.Toll, 155), Hall));
            Assert.IsNull(HushOrders.Rings(Order(HushMove.Slam, 155, 1), Hall));

            BossAttack Order(HushMove move, float fromX, params float[] details) => new BossAttack(1, (int)move, 1, 0, fromX, details);
            HushAttack Made(HushMove move, float fromX, params float[] details) => HushOrders.Strike(Order(move, fromX, details), truth, Hall);
        }

        [Test]
        public void WhoComesInDuringAFightHearsOfAttacksOnlyWhenAllOfTheHallIsThere()
        {
            HushFights();
            Slam();
            Pc late = Connect(1);
            // What the Host says is handed over by hand, for this simple ground would come all at once.
            late.ToGuest.StandStillUntil(1000);
            int heard = 0, missed = 0, parts = 0;
            late.Guest.BossAttacks += (boss, attack) => heard++;
            late.Guest.Join();
            Play(3);
            Assert.IsFalse(late.ToGuest.Sent.Exists(message => message[0] == 83), "that one began before they came");
            Slam();
            byte[] attacks = late.ToGuest.Sent.Last();
            Assert.AreEqual(83, attacks[0]);
            foreach (byte[] message in late.ToGuest.Sent.Where(message => message[0] != 83).ToList())
            {
                late.Guest.Hear(message);
                if (!late.Guest.Bosses.ContainsKey(Hush.Number))
                {
                    Assert.IsFalse(late.Guest.Ground?.Has(new Chunk(5, 4)) ?? false, "him they see before all ground");
                    continue;
                }
                int before = heard, there = ItsChunks().Count(late.Guest.Ground.Has);
                late.Guest.Hear(attacks);
                Assert.AreEqual(there == 4, heard > before, $"{there} of 4 Chunks are there");
                Assert.AreEqual(there == 4, late.Guest.Attacks.ContainsKey(Hush.Number));
                missed += there == 4 ? 0 : 1;
                parts += there > 0 && there < 4 ? 1 : 0;
            }
            Assert.Greater(missed, 0);
            Assert.Greater(heard, 0);
            Assert.GreaterOrEqual(parts, 3, "for a while only a part of it was there");

            // The Host's own player has all ground from the start.
            Pc wick = JoinedHere(2, 163.5f, With());
            Assert.IsEmpty(wick.Guest.Attacks, "that one began before");
            int number = Slam().Number;
            Assert.AreEqual(number, wick.Guest.Attacks[Hush.Number].Number);

            Chunk[] ItsChunks() => new[] { new Chunk(4, 4), new Chunk(5, 4), new Chunk(4, 5), new Chunk(5, 5) };
        }

        [Test]
        public void AnAttackIsBrokenOffOnceWhenTheFightIsOver([Values(BossPhase.Waiting, BossPhase.Lost, BossPhase.Beaten)] BossPhase phase)
        {
            Pc reed = Joined(1), wick = JoinedHere(2, 163.5f, With());
            HushFights();
            var over = new List<(int, int)>();
            foreach (Pc pc in pcs)
                pc.Guest.BossAttackOver += (boss, attack) => over.Add((pc.Player, attack.Number));
            int first = Slam().Number, second = Slam().Number;
            Assert.AreNotEqual(first, second);
            host.SetBoss(Now.With(500, 0));
            Play(0.3);
            Assert.IsEmpty(over, "the next one, or a hit, breaks nothing off");
            Assert.AreEqual(second, reed.Guest.Attacks[Hush.Number].Number);

            host.SetBoss(Now.In(phase, now));
            host.SetBoss(Now.In(phase, now + 1));
            Play(0.3);
            CollectionAssert.AreEquivalent(new[] { (1, second), (2, second) }, over);
            Assert.AreEqual(1, reed.ToGuest.Sent.Count(message => message[0] == 84), "it is said once");
            foreach (Pc pc in pcs)
                Assert.IsEmpty(pc.Guest.Attacks);
            Assert.Throws<InvalidOperationException>(() => Slam());
            Assert.Throws<InvalidOperationException>(() => host.Snare(Hush.Number, 1));
            Assert.Throws<InvalidOperationException>(() => host.BossAttacks(7, 0, 1, now, 0));
        }

        [Test]
        public void AWaveIsShovedAwayOnce()
        {
            Pc reed = Joined(1), wick = JoinedHere(2, 163.5f, With());
            HushFights();
            var gone = new List<(int, int)>();
            foreach (Pc pc in pcs)
                pc.Guest.BossPartGone += (boss, part) => gone.Add((pc.Player, part));
            Assert.IsFalse(host.BossPartGone(Hush.Number, 0, 0), "nothing was there yet");
            Assert.IsFalse(host.BossPartGone(7, 0, 0));
            int first = Slam().Number;
            Assert.IsTrue(host.BossPartGone(Hush.Number, first, 1));
            Assert.IsFalse(host.BossPartGone(Hush.Number, first, 1));
            Assert.IsTrue(host.BossPartGone(Hush.Number, first, 0));
            Play(0.3);
            CollectionAssert.AreEquivalent(new[] { (1, 1), (1, 0), (2, 1), (2, 0) }, gone);

            gone.Clear();
            int second = Slam().Number;
            Assert.IsFalse(host.BossPartGone(Hush.Number, first, 1), "that one is over");
            Assert.IsTrue(host.BossPartGone(Hush.Number, second, 1), "the next one has its own waves");
            Play(0.3);
            CollectionAssert.AreEquivalent(new[] { (1, 1), (2, 1) }, gone);
            Assert.Throws<ArgumentOutOfRangeException>(() => host.BossPartGone(Hush.Number, second, 256));
            Assert.Throws<ArgumentOutOfRangeException>(() => host.BossPartGone(Hush.Number, second, -1));

            // What is said of another attack than the one that runs is nothing.
            gone.Clear();
            byte[] message = reed.ToGuest.Sent.Last(one => one[0] == 85).ToArray();
            BitConverter.GetBytes(first).CopyTo(message, 3);
            reed.Guest.Hear(message);
            Assert.IsEmpty(gone);
        }

        // ---- The Snare

        private List<(int To, int Player, SnareEnd How, int? By)> HearsOfSnares()
        {
            var over = new List<(int, int, SnareEnd, int?)>();
            foreach (Pc pc in pcs)
                pc.Guest.SnareOver += (boss, player, how, by) => over.Add((pc.Player, player, how, by));
            host.SnareOver += (boss, player, how, by) => over.Add((0, player, how, by));
            return over;
        }

        [Test]
        public void AFriendsTapFreesWhoIsSnared()
        {
            Pc reed = Joined(1), wick = Joined(2, 163.5f), bram = JoinedHere(3, 161.5f, With());
            HushFights();
            List<(int, int, SnareEnd, int?)> over = HearsOfSnares();
            var snared = new List<(int, int, double)>();
            foreach (Pc pc in pcs)
                pc.Guest.Snared += (boss, snare) => snared.Add((pc.Player, snare.Player, snare.Since));
            double since = now;
            Assert.IsFalse(host.Snare(Hush.Number, 9), "nobody has that number");
            Assert.IsTrue(host.Snare(Hush.Number, 1));
            Assert.IsFalse(host.Snare(Hush.Number, 2), "one at a time");
            Assert.AreEqual(1, host.SnareOf(Hush.Number).Value.Player);
            Play(0.3);
            CollectionAssert.AreEquivalent(new[] { (1, 1, since), (2, 1, since), (3, 1, since) }, snared);
            foreach (Pc pc in pcs)
                AssertTheSameBosses(pc);
            AssertTheSameBosses(Joined(4, 164.5f));

            // A pull at somebody else, one's own jump and a held thread free nobody.
            bram.Guest.Pull(ThreadEnd.OnPlayer(2), bram.Body);
            wick.Guest.Hold(ThreadEnd.OnPlayer(1), wick.Body);
            Play(0.3);
            bram.Guest.Hold(ThreadEnd.OnPlayer(2), bram.Body);
            Assert.IsTrue(host.ThreadOf(3).IsNothing, "who is not snared stays free for a while after a pull");
            reed.Guest.ShakeOff(reed.Body);
            Play(1.5);
            Assert.IsEmpty(over);
            Assert.IsNotNull(host.SnareOf(Hush.Number));

            wick.Guest.Pull(ThreadEnd.OnPlayer(1), wick.Body);
            Play(0.3);
            CollectionAssert.AreEquivalent(Enumerable.Range(0, 4).Select(to => (to, 1, SnareEnd.Freed, (int?)2)), over);
            foreach (Pc pc in pcs)
                AssertTheSameBosses(pc);
            Play(1.5);
            over.Clear();
            wick.Guest.Pull(ThreadEnd.OnPlayer(1), wick.Body);
            Play(0.3);
            Assert.IsEmpty(over, "nobody is snared any longer");
        }

        [Test]
        public void NothingKeepsAFriendFromTheRescue([Values(false, true)] bool isOfTheHost)
        {
            Pc wick = Joined(2, 163.5f), reed = isOfTheHost ? JoinedHere(1, 160.5f, With()) : Joined(1);
            HushFights();
            var order = new List<string>();
            reed.Guest.Pulled += (end, by) => order.Add("pulled, snared " + reed.Guest.Snares.Count);
            wick.Guest.Pull(ThreadEnd.OnPlayer(1), wick.Body);
            Play(0.3);
            wick.Guest.Hold(ThreadEnd.OnPlayer(1), wick.Body);
            Play(0.2);
            Assert.IsTrue(host.ThreadOf(2).IsNothing, "so soon nobody takes hold of them again");
            host.Snare(Hush.Number, 1);
            reed.Guest.ShakeOff(reed.Body);
            Play(0.1);
            // As a tap is: they take hold, and let go at once.
            wick.Guest.Hold(ThreadEnd.OnPlayer(1), wick.Body);
            Play(0.16);
            Assert.AreEqual(ThreadEnd.OnPlayer(1), host.ThreadOf(2));
            Assert.IsNotNull(host.SnareOf(Hush.Number), "holding alone does not free them");
            wick.Guest.Pull(ThreadEnd.OnPlayer(1), wick.Body);
            Play(0.3);
            Assert.IsNull(host.SnareOf(Hush.Number));
            CollectionAssert.AreEqual(new[] { "pulled, snared 0", "pulled, snared 0" }, order);
        }

        [Test]
        public void WhoeverIsInsideGreatUncleGulpJumpsOutByThemselves([Values(false, true)] bool isOfTheHost)
        {
            Pc wick = Joined(2, 163.5f), reed = isOfTheHost ? JoinedHere(1, 160.5f, With()) : Joined(1);
            host.SetBoss(new BossState(Uncle.Number, Green.Place, BossPhase.Fighting, now, 2, Uncle.Health, 0));
            List<(int, int, SnareEnd, int?)> over = HearsOfSnares();
            Assert.IsFalse(reed.Guest.JumpsOut(reed.Body), "They are in nobody.");
            host.Snare(Uncle.Number, 1);
            Play(0.3);
            Assert.IsFalse(wick.Guest.JumpsOut(wick.Body), "Their friend is in him.");
            // Nor does it free the friend if a game says so all the same.
            wick.Guest.Pull(ThreadEnd.OnPlayer(2), wick.Body);
            Play(0.3);
            Assert.AreEqual(1, host.SnareOf(Uncle.Number).Value.Player);
            // Somebody holds them, and they dash or are moved at once in there.
            wick.Guest.Hold(ThreadEnd.OnPlayer(1), wick.Body);
            Play(0.3);
            reed.Guest.ShakeOff(reed.Body);
            Play(0.3);
            Assert.IsNotNull(host.SnareOf(Uncle.Number));

            Assert.IsTrue(reed.Guest.JumpsOut(reed.Body));
            Assert.IsEmpty(reed.Guest.Snares, "At once.");
            Assert.IsFalse(reed.Guest.JumpsOut(reed.Body));
            Play(0.3);
            Assert.IsNull(host.SnareOf(Uncle.Number));
            CollectionAssert.AreEquivalent(new[] { (0, 1, SnareEnd.Freed, (int?)1), (2, 1, SnareEnd.Freed, (int?)1) }, over);
            Assert.IsEmpty(wick.Guest.Snares);
        }

        [Test]
        public void WhoJumpsOutHoldsNoThreadEither()
        {
            Pc wick = Joined(2, 163.5f), reed = Joined(1);
            host.SetBoss(new BossState(Uncle.Number, Green.Place, BossPhase.Fighting, now, 2, Uncle.Health, 0));
            host.Snare(Uncle.Number, 1);
            Play(0.3);
            reed.Guest.Hold(ThreadEnd.OnPlayer(2), reed.Body);
            Play(0.3);
            Assert.AreEqual(ThreadEnd.OnPlayer(2), host.ThreadOf(1));
            Assert.IsTrue(reed.Guest.JumpsOut(reed.Body));
            Assert.IsTrue(reed.Guest.Held.IsNothing);
            Play(0.3);
            Assert.IsTrue(host.ThreadOf(1).IsNothing);
        }

        [Test]
        public void WhoJumpsOutAsHeSpitsHearsOfItNoMore()
        {
            Pc wick = Joined(2, 163.5f), reed = Joined(1);
            host.SetBoss(new BossState(Uncle.Number, Green.Place, BossPhase.Fighting, now, 2, Uncle.Health, 0));
            host.Snare(Uncle.Number, 1);
            Play(0.3);
            List<(int, int, SnareEnd, int?)> over = HearsOfSnares();
            Assert.IsTrue(reed.Guest.JumpsOut(reed.Body));
            host.EndSnare(Uncle.Number, SnareEnd.TimeUp);
            Play(0.5);
            CollectionAssert.AreEquivalent(new[] { (0, 1, SnareEnd.TimeUp, (int?)null), (2, 1, SnareEnd.TimeUp, (int?)null) }, over);
        }

        [Test]
        public void NobodyJumpsOutOfOldHushsSnare()
        {
            Pc reed = Joined(1);
            HushFights();
            host.Snare(Hush.Number, 1);
            Play(0.3);
            Assert.IsFalse(reed.Guest.JumpsOut(reed.Body));
            Assert.AreEqual(1, reed.Guest.Snares.Count);
            // Nor by a game that says so all the same.
            reed.Guest.Pull(ThreadEnd.OnPlayer(1), reed.Body);
            Play(0.3);
            Assert.IsNotNull(host.SnareOf(Hush.Number));
        }

        [Test]
        public void ASnareEndsWhenTheHostSaysSoWhenTheFightIsOverAndWhenTheyLeave()
        {
            Pc reed = Joined(1), wick = Joined(2, 163.5f);
            HushFights();
            List<(int, int, SnareEnd, int?)> over = HearsOfSnares();
            host.EndSnare(Hush.Number, SnareEnd.TimeUp);
            host.EndSnare(7, SnareEnd.TimeUp);
            Play(0.3);
            Assert.IsEmpty(over);

            host.Snare(Hush.Number, 1);
            host.EndSnare(Hush.Number, SnareEnd.TimeUp);
            host.EndSnare(Hush.Number, SnareEnd.TimeUp);
            Ended(1, SnareEnd.TimeUp, null, 0, 1, 2);
            host.Snare(Hush.Number, 2);
            host.EndSnare(Hush.Number, SnareEnd.Freed, 1);
            Ended(2, SnareEnd.Freed, 1, 0, 1, 2);
            host.Snare(Hush.Number, 1);
            host.SetBoss(Now.In(BossPhase.Lost, now));
            Ended(1, SnareEnd.Over, null, 0, 1, 2);

            HushFights();
            host.Snare(Hush.Number, 1);
            Leave(wick);
            Play(0.3);
            Assert.IsEmpty(over, "another left");
            wick = Joined(2, 163.5f);
            Leave(reed);
            Play(0.3);
            CollectionAssert.AreEqual(new[] { (0, 1, SnareEnd.Over, (int?)null) }, over);
            AssertTheSameBosses(wick);

            void Ended(int player, SnareEnd how, int? by, params int[] to)
            {
                Play(0.3);
                CollectionAssert.AreEquivalent(to.Select(one => (one, player, how, by)), over);
                foreach (Pc pc in pcs)
                    AssertTheSameBosses(pc);
                over.Clear();
            }
        }

        // ---- After the fight

        [Test]
        public void EverybodyHearsOnceHowCloseALostFightWas()
        {
            Joined(1);
            JoinedHere(2, 163.5f, With());
            var heard = new List<(int, int, BossLoss)>();
            foreach (Pc pc in pcs)
                pc.Guest.BossLost += (boss, loss) => heard.Add((pc.Player, boss, loss));
            Assert.Throws<InvalidOperationException>(() => host.BossLost(Hush.Number, default));
            HushFights();
            var close = new BossLoss(3, 0.0625f, 1, 4, 2, 1);
            host.BossLost(Hush.Number, close);
            Play(0.3);
            CollectionAssert.AreEquivalent(new[] { (1, Hush.Number, close), (2, Hush.Number, close) }, heard);
        }

        private void Offer(Pc pc)
        {
            SavedCharacter there = host.WhoIs(pc.Player);
            there.Gifts.Offer(Two, there.Has);
            host.CharacterChanged(pc.Player);
            Play(0.3);
            CollectionAssert.AreEqual(there.Gifts.Cards, pc.Character.Gifts.Cards);
        }

        [Test]
        public void ACardIsChosenOnceAndItsWeaponIsInTheBag()
        {
            Pc reed = Joined(1), wick = JoinedHere(2, 163.5f, With());
            foreach (Pc pc in new[] { reed, wick })
            {
                Assert.AreEqual(Refusal.NothingThere, pc.Guest.ChooseCard(ItemKind.LowNote, pc.Body), "no card yet");
                Offer(pc);
                Assert.AreEqual(Refusal.NothingThere, pc.Guest.ChooseCard(ItemKind.Brick, pc.Body), "on no card");
                Assert.AreEqual(Refusal.None, pc.Guest.ChooseCard(ItemKind.LowNote, pc.Body));
                // They press again, on the other one, before the answer is there.
                pc.Guest.ChooseCard(ItemKind.StreetLamp, pc.Body);
                Play(0.3);
                Assert.AreEqual((1, 0), (pc.Character.Bag.CountOf(ItemKind.LowNote), pc.Character.Bag.CountOf(ItemKind.StreetLamp)));
                Assert.IsEmpty(pc.Character.Gifts.Cards);
                CollectionAssert.AreEqual(new[] { ItemKind.LowNote }, pc.Character.Gifts.Given);
                CollectionAssert.AreEqual(host.WhoIs(pc.Player).Gifts.Pack(), pc.Character.Gifts.Pack());
                AssertTheSameCharacter(pc);
            }
        }

        [Test]
        public void ACardWithAFullBagIsOwed()
        {
            var full = new Bag();
            for (int place = 1; place < Bag.Places; place++)
                full.Put(place, new Stack(ItemKind.StrayHand, 1));
            Pc reed = Joined(1, character: new SavedCharacter(Guid.NewGuid(), "Reed", full));
            Offer(reed);
            reed.Guest.ChooseCard(ItemKind.StreetLamp, reed.Body);
            Play(0.3);
            CollectionAssert.AreEqual(new[] { new Stack(ItemKind.StreetLamp, 1) }, reed.Character.Owed.Things);
            Assert.AreEqual(0, reed.Character.Bag.CountOf(ItemKind.StreetLamp));
            AssertTheSameCharacter(reed);
        }

        // ---- What a win gives

        private static readonly BossPrize Prize = new BossPrize(Uncle.Number, new Stack(ItemKind.Jelly, 20),
            new[] { ItemKind.StreetLamp, ItemKind.LowNote, ItemKind.GrumpyBox, ItemKind.NineSkips }, ItemKind.BouncingBoots);

        private static readonly Rolls Any = new Rolls(new Random(4).Next);

        private void Win(params int[] players)
        {
            host.GivePrize(Prize, players, Any);
            Play(0.3);
            foreach (Pc pc in pcs)
            {
                AssertTheSameCharacter(pc);
                CollectionAssert.AreEqual(host.WhoIs(pc.Player).Gifts.Pack(), pc.Character.Gifts.Pack());
            }
        }

        private static (int Jelly, int Boots, int Weapons, int Cards) Got(Pc pc) => (pc.Character.Bag.CountOf(ItemKind.Jelly), pc.Character.Bag.CountOf(ItemKind.BouncingBoots),
            Prize.Weapons.Sum(weapon => pc.Character.Bag.CountOf(weapon)), pc.Character.Gifts.Cards.Count);

        [Test]
        public void EachWhoTookPartGetsWhatAWinGives()
        {
            Pc reed = Joined(1, character: With()), wick = JoinedHere(2, 163.5f, With()), late = JoinedHere(3, 165.5f, With());
            Win(1, 2, 2, 9);
            Assert.AreEqual(((20, 1, 0, 2), (20, 1, 0, 2), (0, 0, 0, 0)), (Got(reed), Got(wick), Got(late)), "The third came too late.");

            // Wick chooses, and Reed has not when he falls again.
            wick.Guest.ChooseCard(wick.Character.Gifts.Cards[1], wick.Body);
            Play(0.3);
            ItemKind first = reed.Character.Gifts.Cards[0];
            Win(1, 2, 3);
            Assert.AreEqual(((40, 1, 1, 2), (40, 1, 1, 2), (20, 1, 0, 2)), (Got(reed), Got(wick), Got(late)), "The boots come once.");
            Assert.AreEqual(1, reed.Character.Bag.CountOf(first));

            for (int win = 3; win <= 5; win++)
                Win(1);
            Assert.AreEqual((40 + 20 + 20 + 28, 1, 4, 0), Got(reed), "Whoever has all four gets 8 more of his jelly.");
        }

        [Test]
        public void GreatUncleGulpGivesWhatTheSheetSays()
        {
            string text = Sheets.Read("docs/sandbox/boss-fights.md");
            BossPrize his = Uncle.Prize;
            StringAssert.Contains($"**Always:** {his.Material.Count} jelly for each player.", text);
            StringAssert.Contains($"*{Item.Of(his.First).Name}*, an Accessory", text);
            Assert.AreEqual((ItemKind.Jelly, 4), (his.Material.Kind, his.Weapons.Count));
            foreach (ItemKind weapon in his.Weapons)
            {
                Item item = Item.Of(weapon);
                StringAssert.Contains($"\n| **{item.Name}** ", text);
                Assert.AreEqual((ItemGroup.Weapon, 2), (item.Group, item.Stage));
            }
            Assert.IsTrue(his.Weapons.Append(his.First).All(kind => Item.Of(kind).Rarity == Rarity.Ticking));
            CollectionAssert.AreEqual(Enumerable.Range(77, 5), his.Weapons.Prepend(his.First).Select(kind => (int)kind));
        }

        [Test]
        public void AWinWithAFullBagIsOwed()
        {
            var full = new Bag();
            for (int place = 1; place < Bag.Places; place++)
                full.Put(place, new Stack(ItemKind.StrayHand, 1));
            Pc reed = Joined(1, character: new SavedCharacter(Guid.NewGuid(), "Reed", full));
            Win(1);
            Assert.AreEqual((0, 0, 0, 2), Got(reed));
            CollectionAssert.AreEquivalent(new[] { new Stack(ItemKind.BouncingBoots, 1), new Stack(ItemKind.Jelly, 20) }, reed.Character.Owed.Things);
            Assert.Throws<ArgumentException>(() => new BossPrize(Uncle.Number, default, Two));
        }

        // ---- What cannot be

        [Test]
        public void ChoosingACardIsReadWholeOrNotAtAllAndCountsOnce()
        {
            Pc reed = Joined(1);
            Pc outside = Connect(2);
            outside.Character.Gifts.Offer(Two, kind => false);
            Assert.AreEqual(Refusal.NothingThere, outside.Guest.ChooseCard(ItemKind.LowNote, outside.Body), "not in yet");
            Assert.IsEmpty(outside.ToHost.Sent);
            Offer(reed);
            reed.Guest.ChooseCard(ItemKind.LowNote, reed.Body);
            byte[] request = reed.ToHost.Sent.Last();
            reed.ToHost.Cut();
            Assert.AreEqual(23, request[0]);
            int answers = reed.ToGuest.Sent.Count;
            for (int length = 0; length < request.Length; length++)
                host.Hear(1, request.Take(length).ToArray());
            host.Hear(1, request.Append((byte)0).ToArray());
            foreach (ItemKind none in new[] { ItemKind.None, (ItemKind)9999 })
                host.Hear(1, Naming(none, 0));
            Assert.AreEqual(answers, reed.ToGuest.Sent.Count);

            // A game that was changed asks for what lies on no card.
            host.Hear(1, Naming(ItemKind.NineSkips, 0));
            Assert.AreEqual((byte)Refusal.NothingThere, reed.ToGuest.Sent.Last().Last());
            Assert.IsFalse(host.WhoIs(1).Has(ItemKind.NineSkips));
            Assert.AreEqual(2, host.WhoIs(1).Gifts.Cards.Count);
            byte[] good = Naming(ItemKind.LowNote, 1);
            host.Hear(1, good);
            host.Hear(1, good);
            host.Hear(1, Naming(ItemKind.LowNote, 2));
            host.Hear(1, Naming(ItemKind.StreetLamp, 3));
            Play(0.3);
            Assert.AreEqual((1, 0), (HostsBag(reed).CountOf(ItemKind.LowNote), HostsBag(reed).CountOf(ItemKind.StreetLamp)));
            AssertTheSameCharacter(reed);

            byte[] Naming(ItemKind card, int more)
            {
                byte[] other = request.ToArray();
                BitConverter.GetBytes(BitConverter.ToInt32(other, 3) + more).CopyTo(other, 3);
                BitConverter.GetBytes((ushort)card).CopyTo(other, other.Length - 2);
                return other;
            }
        }

        [Test]
        public void ADamagedMessageAboutABossChangesNothing()
        {
            Pc reed = Joined(1);
            HushFights();
            host.Snare(Hush.Number, 1);
            int first = Slam().Number;
            host.BossPartGone(Hush.Number, first, 1);
            host.BossLost(Hush.Number, new BossLoss(3, 0.5f, 1, 4, 2, 1));
            host.EndSnare(Hush.Number, SnareEnd.Freed, 1);
            host.SetBoss(Now.In(BossPhase.Lost, now));
            host.SetBoss(Now.In(BossPhase.Fighting, now));
            host.Snare(Hush.Number, 1);
            Slam();
            Play(0.3);
            List<byte[]> about = reed.ToGuest.Sent.Where(message => message[0] >= 82 && message[0] <= 88).ToList();
            Assert.AreEqual(7, about.Select(message => message[0]).Distinct().Count());
            int heard = 0;
            reed.Guest.BossAttacks += (boss, attack) => heard++;
            reed.Guest.BossAttackOver += (boss, attack) => heard++;
            reed.Guest.BossPartGone += (boss, part) => heard++;
            reed.Guest.Snared += (boss, snare) => heard++;
            reed.Guest.SnareOver += (boss, player, how, by) => heard++;
            reed.Guest.BossLost += (boss, loss) => heard++;
            string attack = Running();
            foreach (byte[] message in about)
            {
                for (int length = 1; length < message.Length; length++)
                    reed.Guest.Hear(message.Take(length).ToArray());
                reed.Guest.Hear(message.Append((byte)0).ToArray());
            }

            // Boss 1, place 3 to 10, phase 11, since 12, players 20, health 21, part 25.
            Wrong(82, 7, 0, 0);
            Wrong(82, 9, 0, 0);
            Wrong(82, 3, 255, 255);
            Wrong(82, 5, 255, 255);
            Wrong(82, 11, 4);
            Wrong(82, 12, BitConverter.GetBytes(double.NaN));
            Wrong(82, 20, 0);
            Wrong(82, 24, 128);
            Wrong(82, 28, 128);
            // Boss 1, number 3, move 7, target 8, begins 12, from 20, how many 24, details.
            Wrong(83, 12, BitConverter.GetBytes(double.PositiveInfinity));
            Wrong(83, 20, BitConverter.GetBytes(float.NaN));
            Wrong(83, 25, BitConverter.GetBytes(float.NegativeInfinity));
            byte[] tooMany = Last(83).Take(24).Append((byte)17).Concat(new byte[17 * 4]).ToArray();
            reed.Guest.Hear(tooMany);
            // Boss 1, player 3, since 7.
            Wrong(86, 7, BitConverter.GetBytes(double.NaN));
            // Boss 1, player 3, how 7, freed 8, by 9.
            Wrong(87, 7, 0);
            Wrong(87, 7, 4);
            Wrong(87, 8, 2);
            // Boss 1, hits 3, share 7, deed 11, count 12.
            Wrong(88, 6, 128);
            Wrong(88, 7, BitConverter.GetBytes(1.5f));
            Wrong(88, 7, BitConverter.GetBytes(-0.5f));
            Wrong(88, 7, BitConverter.GetBytes(float.NaN));
            Wrong(88, 15, 128);
            // An attack that is over already, and a boss nobody knows.
            reed.Guest.Hear(Last(84));
            byte[] unknown = Last(83).ToArray();
            unknown[1] = 9;
            reed.Guest.Hear(unknown);
            Assert.AreEqual(0, heard);
            Assert.AreEqual(attack, Running());
            AssertTheSameBosses(reed);

            // With nothing wrong it is heard, and 16 details are not too many.
            tooMany = Last(83).Take(24).Append((byte)16).Concat(new byte[16 * 4]).ToArray();
            reed.Guest.Hear(tooMany);
            Assert.AreEqual(1, heard);
            reed.Guest.Hear(Last(87));
            reed.Guest.Hear(Last(87));
            Assert.AreEqual(2, heard, "whoever is not snared is not freed");

            byte[] Last(byte kind) => about.Last(message => message[0] == kind);
            string Running() => All(reed.Guest.Attacks[Hush.Number]).ToString();
            void Wrong(byte kind, int at, params byte[] bytes)
            {
                byte[] message = Last(kind).ToArray();
                bytes.CopyTo(message, at);
                reed.Guest.Hear(message);
            }
        }

        [Test]
        public void ABossThatCannotBeIsNeverSaid()
        {
            Refused(() => new BossState(-1, HushStands, BossPhase.Waiting, 0, 1, 1, 1));
            Refused(() => new BossState(65536, HushStands, BossPhase.Waiting, 0, 1, 1, 1));
            Refused(() => new BossState(1, HushStands, BossPhase.Waiting, 0, 256, 1, 1));
            Refused(() => new BossState(1, new Area(-1, 0, 5, 5), BossPhase.Waiting, 0, 1, 1, 1));
            Refused(() => new BossState(1, new Area(0, -1, 5, 5), BossPhase.Waiting, 0, 1, 1, 1));
            Refused(() => new BossState(1, new Area(5, 5, 0, 5), BossPhase.Waiting, 0, 1, 1, 1));
            Refused(() => new BossState(1, new Area(5, 5, 5, 0), BossPhase.Waiting, 0, 1, 1, 1));
            Refused(() => new BossState(1, new Area(5, 65535, 5, 2), BossPhase.Waiting, 0, 1, 1, 1));
            Refused(() => new BossState(1, new Area(0, 0, 65536, 1), BossPhase.Waiting, 0, 1, 1, 1));
            Refused(() => new BossState(1, new Area(0, 0, 1, 65536), BossPhase.Waiting, 0, 1, 1, 1));
            Refused(() => new BossAttack(1, -1, 1, 0, 0, new float[0]));
            Refused(() => new BossAttack(1, 256, 1, 0, 0, new float[0]));
            Refused(() => new BossLoss(1, 0.5f, 256, 0, 0, 0));
            Refused(() => new BossLoss(1, 0.5f, -1, 0, 0, 0));
            Assert.AreEqual(65535, new BossState(65535, new Area(65530, 65530, 6, 6), BossPhase.Beaten, 0, 255, 0, 0).Boss);
            Assert.AreEqual(1, new BossLoss(0, 1, 255, 0, 0, 0).HealthShareLeft);
            Assert.AreEqual(0, new BossLoss(0, 0, 0, 0, 0, 0).HealthShareLeft);
            Assert.AreEqual(255, new BossAttack(1, 255, 1, 0, 0, new float[16]).Move);

            // Whatever is refused gets no number, and ends nothing.
            HushFights();
            BossAttack good = Slam();
            Refused(() => host.BossAttacks(Hush.Number, 0, 1, now, float.NaN));
            Assert.IsTrue(host.BossPartGone(Hush.Number, good.Number, 0));
            Assert.AreEqual(good.Number + 1, Slam().Number);

            void Refused(TestDelegate does) => Assert.That(does, Throws.InstanceOf<ArgumentException>());
        }

        // ---- All together

        [Test]
        public void EverybodyKnowsTheSameOfABossInTheEndHoweverTheFightGoes([Range(1, 8)] int seed)
        {
            var random = new Random(seed);
            for (int player = 1; player <= 3; player++)
                Connect(player, 158.5f + player, With(), seed).Guest.Join();
            JoinedHere(4, 162.5f, With());
            host.SetBoss(Hanging);
            int freed = 0, attacks = 0;
            host.SnareOver += (boss, player, how, by) => freed += how == SnareEnd.Freed ? 1 : 0;
            BossAttack? last = null;
            for (int tick = 0; tick < 1500; tick++)
            {
                PlayATick();
                foreach (Pc pc in pcs)
                {
                    host.See(pc.Player, pc.Body);
                    if (random.Next(40) == 0)
                        pc.Guest.Pull(ThreadEnd.OnPlayer(1 + random.Next(4)), pc.Body);
                }
                bool fights = Now.Phase == BossPhase.Fighting;
                switch (random.Next(30))
                {
                    case 0: case 1: case 2: host.SetBoss(Now.With(random.Next(1, 1400), random.Next(3) * 100)); break;
                    case 3 when fights:
                        last = Slam(150 + random.Next(20));
                        attacks++;
                        break;
                    case 4 when last is BossAttack attack: host.BossPartGone(Hush.Number, attack.Number, random.Next(2)); break;
                    case 5 when fights: host.Snare(Hush.Number, 1 + random.Next(4)); break;
                    case 6 when random.Next(8) == 0: host.EndSnare(Hush.Number, SnareEnd.TimeUp); break;
                    case 8 when fights:
                        host.SetBossParts(Hush.Number, Enumerable.Range(1, random.Next(4)).Select(number => Part(number, random.Next(3), 160 + random.Next(2))).ToArray());
                        break;
                    case 7 when random.Next(5) == 0 || !fights: host.SetBoss(Now.In((BossPhase)random.Next(4), now).For(1 + random.Next(4))); break;
                }
                if (random.Next(200) == 0)
                {
                    Pc pc = pcs[random.Next(3)];
                    Leave(pc);
                    // In the middle of the list, as they came.
                    Connect(pc.Player, pc.Body.X, With(), seed + tick).Guest.Join();
                    pcs.Insert(0, pcs.Last());
                    pcs.RemoveAt(pcs.Count - 1);
                }
            }
            Play(5);
            foreach (Pc pc in pcs)
                AssertTheSameBosses(pc);
            Assert.Greater(attacks, 0);
            Assert.Greater(freed, 0);
            host.SetBoss(Now.In(BossPhase.Fighting, now));
            last = Slam();
            Play(0.3);
            foreach (Pc pc in pcs)
                Assert.AreEqual(All(last.Value), All(pc.Guest.Attacks[Hush.Number]), $"player {pc.Player}");
        }
    }
}
