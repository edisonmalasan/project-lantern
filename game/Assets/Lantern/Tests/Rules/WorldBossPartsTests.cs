using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // A boss with several parts (#74), on Great-Uncle Gulp: his three little ones, the bulge, and what lies on his green.
    public sealed partial class WorldMessagesTests
    {
        private const byte PartsMessage = 113;

        private static BossPart Part(int number, int health = 100, float x = 162, byte kind = 1) =>
            new BossPart(kind, (byte)number, health, x, Ground + 1.5f);

        private static HitTarget OnPart(int number) => HitTarget.BossPart(Uncle.Number, (byte)number);

        private static Body LittleAt(float x) => new Body(x, Ground + 1.5f, 3, 3);

        private void SetParts(params BossPart[] parts) => host.SetBossParts(Uncle.Number, parts);

        // Three little ones side by side, all in reach of who stands at 160.5.
        private void ThreeLittleOnes()
        {
            HeFights();
            SetParts(Part(1), Part(2), Part(3));
            for (int number = 1; number <= 3; number++)
                host.SeeBossPart(Uncle.Number, number, LittleAt(161.5f + number / 4f));
        }

        private void AssertTheSameParts(Pc pc) =>
            CollectionAssert.AreEqual(host.PartsOf(Uncle.Number), pc.Guest.PartsOf(Uncle.Number), $"player {pc.Player}");

        // ---- Everybody hears of them

        [Test]
        public void EverybodyHearsOfThePartsAtOnceAlsoWhoComesInLater()
        {
            Pc reed = Joined(1), wick = JoinedHere(2, 163.5f, With());
            CollectionAssert.IsEmpty(host.PartsOf(Uncle.Number));
            HeFights();
            Play(1);
            foreach (BossPart[] next in new[]
            {
                new[] { Part(1), Part(2), Part(3) },
                new[] { Part(1), Part(2, x: 170), Part(3) },
                new[] { Part(1), new BossPart(1, 2, 100, 170, Ground + 4), Part(3) },
                new[] { Part(1), Part(3) },
                new[] { Part(1), Part(3, 0) },
                new[] { Part(1), Part(3, 0, kind: 2) },
                new[] { Part(1), Part(4, 0, kind: 2) },
                new[] { Part(1), Part(4, 0, kind: 2), Part(255, 0, 175, 3) },
                new BossPart[0]
            })
            {
                SetParts(next);
                CollectionAssert.AreEqual(next, host.PartsOf(Uncle.Number));
                AssertTheSameParts(wick);
                PlayOneWay();
                AssertTheSameParts(reed);
            }

            SetParts(Part(5), Part(6, 7));
            AssertTheSameParts(Joined(3));
            AssertTheSameParts(JoinedHere(4, 164.5f, With()));
        }

        [Test]
        public void TheirHealthAloneIsToldTenTimesASecondAndTheLastOfItAlways()
        {
            Pc reed = Joined(1);
            HeFights();
            SetParts(Part(1, 1000), Part(2));
            Play(1);
            int before = Told();
            for (int i = 1; i <= 100; i++)
            {
                SetParts(Part(1, 1000 - i), Part(2));
                PlayATick();
            }
            Assert.That(Told() - before, Is.InRange(16, 21), "in 2 seconds");
            Play(0.5);
            AssertTheSameParts(reed);
            before = Told();
            SetParts(Part(1, 900), Part(2));
            Play(1);
            Assert.AreEqual(before, Told(), "nothing changed");

            // Broken: that is seen at once, also right after another message.
            SetParts(Part(1, 899), Part(2));
            PlayATick();
            SetParts(Part(1, 899), Part(2, 0));
            Assert.AreEqual(before + 2, Told());

            int Told() => reed.ToGuest.Sent.Count(message => message[0] == PartsMessage);
        }

        [Test]
        public void TheyAreGoneForEverybodyWhenHeDoesNotFightAnyLonger([Values(BossPhase.Waiting, BossPhase.Lost, BossPhase.Beaten)] BossPhase phase)
        {
            Pc reed = Joined(1, character: Armed()), wick = JoinedHere(2, 163.5f, With());
            ThreeLittleOnes();
            Fight(1);
            Assert.AreEqual(3, reed.Guest.PartsOf(Uncle.Number).Count);
            byte[] told = reed.ToGuest.Sent.Last(message => message[0] == PartsMessage);
            host.SetBoss(host.BossNow(Uncle.Number).Value.In(phase, now));
            CollectionAssert.IsEmpty(host.PartsOf(Uncle.Number));
            CollectionAssert.IsEmpty(wick.Guest.PartsOf(Uncle.Number));
            PlayOneWay();
            CollectionAssert.IsEmpty(reed.Guest.PartsOf(Uncle.Number));
            reed.Guest.Hear(told);
            CollectionAssert.IsEmpty(reed.Guest.PartsOf(Uncle.Number), "not while he does not fight");
            var answers = AnswersOf(reed);
            Hit(reed, Swing(reed), OnPart(1));
            Fight(0.5);
            Assert.Throws<InvalidOperationException>(() => SetParts(Part(1)));
            Assert.Throws<InvalidOperationException>(() => host.SeeBossPart(Uncle.Number, 1, null));

            // The next fight begins with none, and a part of the same number is another one.
            HeFightsAgain();
            CollectionAssert.IsEmpty(host.PartsOf(Uncle.Number));
            Hit(reed, Swing(reed), OnPart(1));
            Fight(0.5);
            SetParts(Part(1));
            Hit(reed, Swing(reed), OnPart(1));
            Fight(0.5);
            CollectionAssert.AreEqual(Enumerable.Repeat(HitRefusal.NothingThere, 3), Whys(answers));
            AssertTheSameParts(reed);
            AssertTheSameParts(wick);
        }

        // ---- Which one a hit is on

        [Test]
        public void OneSwingHurtsEachLittleOneButABulgeOrTheBodyItIsIn([Values] bool isTheHosts)
        {
            Pc reed = Attacker(isTheHosts, 160.5f);
            ThreeLittleOnes();
            // 4 bulges out of the second one, 5 out of himself.
            SetParts(Part(1), Part(2), Part(3), Part(4, 0, kind: 2), Part(5, 0, kind: 2));
            host.SeeBossPart(Uncle.Number, 4, new Body(162, Ground + 1, 1, 1), 2);
            host.SeeBossPart(Uncle.Number, 5, new Body(162, Ground + 1, 1, 1), 0);
            host.SeeBoss(Uncle.Number, LittleAt(162), null);
            Fight(1);
            var struck = new List<(HitTarget, int, int)>();
            host.BossStruck = (target, player, damage) =>
            {
                struck.Add((target, player, damage));
                return damage + target.Part;
            };
            var answers = AnswersOf(reed);
            HitTarget him = HitTarget.Boss(Uncle.Number);

            Swings(OnPart(1), OnPart(2), OnPart(4), OnPart(3), OnPart(1), him, OnPart(5));
            Expect((OnPart(1), 11), (OnPart(2), 12), (OnPart(4), null), (OnPart(3), 13), (OnPart(1), null), (him, 10), (OnPart(5), null));
            Swings(OnPart(4), OnPart(2), OnPart(5), him);
            Expect((OnPart(4), 14), (OnPart(2), null), (OnPart(5), 15), (him, null));

            void Swings(params HitTarget[] targets)
            {
                Blow swing = Swing(reed);
                foreach (HitTarget target in targets)
                    Hit(reed, swing, target);
                Fight(0.5);
            }

            void Expect(params (HitTarget On, int? Damage)[] expected)
            {
                CollectionAssert.AreEqual(expected.Select(one => (one.On, one.Damage == null ? HitRefusal.AlreadyHit : HitRefusal.None, one.Damage ?? 0)),
                    answers.Select(one => (one.Hit.Target, one.Answer.Refusal, one.Answer.Damage)));
                CollectionAssert.AreEqual(expected.Where(one => one.Damage != null).Select(one => (one.On, reed.Player, 10)), struck);
                answers.Clear();
                struck.Clear();
            }
        }

        [Test]
        public void ALittleOneIsHitWhereItWasAMomentAgoAndNotWhenItIsGone()
        {
            Pc reed = Joined(1, character: Armed());
            host.BossStruck = (target, player, damage) => damage;
            HeFights();
            SetParts(Part(1), Part(2, x: 180));
            host.SeeBossPart(Uncle.Number, 1, LittleAt(162));
            host.SeeBossPart(Uncle.Number, 2, LittleAt(180));
            Fight(1);
            var answers = AnswersOf(reed);
            // Their PC still shows it near. The other one never was.
            host.SeeBossPart(Uncle.Number, 1, LittleAt(180));
            Blow first = Swing(reed);
            Hit(reed, first, OnPart(1));
            Hit(reed, first, OnPart(2));
            Fight(1);
            Hit(reed, Swing(reed), OnPart(1));
            Fight(0.5);
            Expect(HitRefusal.None, HitRefusal.TooFar, HitRefusal.TooFar);

            // It cannot be hit for a while, though it is still there. There is no 9, and no single one.
            host.SeeBossPart(Uncle.Number, 1, LittleAt(162));
            Fight(0.1);
            host.SeeBossPart(Uncle.Number, 1, null);
            Blow second = Swing(reed);
            Hit(reed, second, OnPart(1));
            Hit(reed, second, OnPart(9));
            Hit(reed, second, OnPart(0));
            Fight(0.5);
            Expect(HitRefusal.NothingThere, HitRefusal.NothingThere, HitRefusal.NothingThere);

            // Gone, and another one far away has its number.
            host.SeeBossPart(Uncle.Number, 1, LittleAt(162));
            Fight(0.1);
            SetParts(Part(2, x: 180));
            Hit(reed, Swing(reed), OnPart(1));
            Fight(0.3);
            Expect(HitRefusal.NothingThere);
            SetParts(Part(1), Part(2, x: 180));
            host.SeeBossPart(Uncle.Number, 1, LittleAt(162));
            Fight(0.1);
            SetParts(Part(2, x: 180));
            SetParts(Part(1), Part(2, x: 180));
            host.SeeBossPart(Uncle.Number, 1, LittleAt(180));
            Hit(reed, Swing(reed), OnPart(1));
            Fight(0.3);
            Expect(HitRefusal.TooFar);

            // It hid, and came out elsewhere at the same moment.
            host.SeeBossPart(Uncle.Number, 1, LittleAt(162));
            Fight(0.1);
            host.SeeBossPart(Uncle.Number, 1, null);
            host.SeeBossPart(Uncle.Number, 1, LittleAt(180));
            Hit(reed, Swing(reed), OnPart(1));
            Fight(0.3);
            Expect(HitRefusal.TooFar);

            void Expect(params HitRefusal[] expected)
            {
                CollectionAssert.AreEqual(expected, Whys(answers));
                answers.Clear();
            }
        }

        [Test]
        public void KnocksOpenTheLittleOneTheyAreOnAlsoThroughItsBulge([Values(1, 4)] int last)
        {
            Pc reed = Joined(1, character: Armed(ItemKind.Doorknocker)), wick = JoinedHere(2, 163.5f, Armed(ItemKind.Doorknocker));
            host.BossStruck = (target, player, damage) => damage;
            ThreeLittleOnes();
            SetParts(Part(1), Part(2), Part(3), Part(4, 0, kind: 2));
            host.SeeBossPart(Uncle.Number, 4, new Body(162, Ground + 1, 1, 1), 1);
            Fight(1);
            var opened = new List<HitTarget>();
            wick.Guest.Opened += (target, until) => opened.Add(target);
            var answers = AnswersOf(wick);
            Hit(wick, Swing(wick, ItemKind.Doorknocker), OnPart(1));
            Hit(reed, Swing(reed, ItemKind.Doorknocker), OnPart(4));
            Fight(0.3);
            Hit(wick, Swing(wick, ItemKind.Doorknocker), OnPart(last));
            CollectionAssert.AreEqual(new[] { OnPart(1) }, opened, "never the bulge: it is soon gone");
            Blow swing = Swing(wick, ItemKind.Doorknocker);
            Hit(wick, swing, OnPart(1));
            Hit(wick, swing, OnPart(2));
            Fight(0.3);
            // Gone, and the next one with its number is shut.
            SetParts(Part(2), Part(3));
            SetParts(Part(1), Part(2), Part(3));
            host.SeeBossPart(Uncle.Number, 1, LittleAt(162));
            Hit(wick, Swing(wick, ItemKind.Doorknocker), OnPart(1));
            Fight(0.3);
            CollectionAssert.AreEqual(new[] { 9, 9, 11, 9, 9 }, answers.Select(one => one.Answer.Damage));
        }

        [Test]
        public void HelpersAndFistsGoForALittleOneAndNotForItsBulge([Values(ItemKind.WalkingKettle, ItemKind.GrumpyBox)] ItemKind weapon)
        {
            Pc reed = Attacker(false, 160.5f, weapon);
            var struck = new List<(HitTarget, int)>();
            host.BossStruck = (target, player, damage) =>
            {
                struck.Add((target, damage));
                return damage;
            };
            HeFights();
            SetParts(Part(1), Part(2, 0, kind: 2));
            Mob trundler = Mob.Of(MobKind.Trundler);
            var there = new Body(163, Ground + trundler.Height / 2, trundler.Width, trundler.Height);
            host.SeeBossPart(Uncle.Number, 2, there, 1);
            if (weapon == ItemKind.WalkingKettle)
                CallKettle(reed);
            else
                PutBox(reed, new Spot(162, Ground));
            Fight(3);
            CollectionAssert.IsEmpty(struck, "a bulge alone is nothing to go for");
            host.SeeBossPart(Uncle.Number, 1, there);
            for (double end = now + 6; struck.Count == 0 && now < end;)
                Fight(Tick);
            CollectionAssert.AreEqual(new[] { (OnPart(1), weapon == ItemKind.WalkingKettle ? 9 : GrumpyBox.Damage) }, struck);
        }

        [Test]
        public void ABulgeOutOfHimselfOpensHim()
        {
            Pc wick = JoinedHere(2, 163.5f, Armed(ItemKind.Doorknocker));
            HeFights();
            SetParts(Part(5, 0, kind: 2));
            host.SeeBoss(Uncle.Number, LittleAt(162), null);
            host.SeeBossPart(Uncle.Number, 5, new Body(162, Ground + 1, 1, 1), 0);
            Fight(1);
            var opened = new List<HitTarget>();
            wick.Guest.Opened += (target, until) => opened.Add(target);
            for (int knock = 0; knock < 3; knock++)
            {
                Hit(wick, Swing(wick, ItemKind.Doorknocker), OnPart(5));
                Fight(0.6);
            }
            CollectionAssert.AreEqual(new[] { HitTarget.Boss(Uncle.Number) }, opened);
        }

        [Test]
        public void ABoxDoesNotPlayForWhatTheFistOfAnotherHasJustTakenAway()
        {
            Pc reed = Joined(1, 160.5f, Armed(ItemKind.GrumpyBox)), friend = Joined(2, 168.5f, Armed(ItemKind.GrumpyBox));
            int struck = 0, tunes = 0;
            bool isBeside = false, wasBeside = false;
            host.BossStruck = (target, player, damage) =>
            {
                struck++;
                wasBeside = isBeside;
                SetParts();
                return damage;
            };
            HeFights();
            PutBox(reed, new Spot(162, Ground));
            PutBox(friend, new Spot(166, Ground));
            reed.Guest.TunePlays += (owner, from) => tunes += owner == 2 ? 1 : 0;
            SetParts(Part(1));
            Stands(163.7f);
            GrumpyBox first = objects.Boxes.Of(1);
            for (double end = now + 3; struck == 0 && now < end;)
            {
                // Beside the second box only in the tick in which the first one strikes.
                isBeside = first.TuneFrom + GrumpyBox.Tune <= now + Tick + 1e-6;
                if (isBeside)
                    Stands(164.9f);
                PlayATick();
            }
            Assert.AreEqual((1, true), (struck, wasBeside), "otherwise the second box had nothing to play for");
            Assert.IsTrue(objects.Boxes.Of(2).Wakes(truth, new Body(164.9f, Ground + 0.5f, 1, 1), 0), "it would have played");
            Fight(1);
            Assert.AreEqual(0, tunes);
            Assert.IsNull(objects.Boxes.Of(2).TuneFrom);

            void Stands(float x) => host.SeeBossPart(Uncle.Number, 1, new Body(x, Ground + 0.5f, 1, 1));
        }

        [Test]
        public void OneFistHurtsTwoLittleOnesAlsoIfTheFirstHitChangesWhatTheOtherIs()
        {
            Pc reed = Joined(1, character: Armed(ItemKind.GrumpyBox));
            HeFights();
            PutBox(reed, new Spot(162, Ground));
            var there = new Body(163.7f, Ground + 0.5f, 1, 1);
            var struck = new List<HitTarget>();
            host.BossStruck = (target, player, damage) =>
            {
                struck.Add(target);
                host.SeeBossPart(Uncle.Number, 3 - target.Part, there, target.Part);
                return damage;
            };
            SetParts(Part(1), Part(2));
            host.SeeBossPart(Uncle.Number, 1, there);
            host.SeeBossPart(Uncle.Number, 2, there);
            for (double end = now + 3; struck.Count == 0 && now < end;)
                Fight(Tick);
            CollectionAssert.AreEquivalent(new[] { OnPart(1), OnPart(2) }, struck);
        }

        // ---- A thread on the bulge

        private static readonly ThreadEnd OnBulge = ThreadEnd.OnBossPart(Uncle.Number, 4);

        private void Bulges(float x = 164, bool holdsThread = true) =>
            host.SeeBossPart(Uncle.Number, 4, new Body(x, Ground + 1, 2, 2), 1, holdsThread);

        [Test]
        public void ThreadsHoldTheBulgeAndTheHostCountsThem([Values] bool isTheHosts)
        {
            Pc reed = isTheHosts ? JoinedHere(9, 160.5f, With()) : Joined(1), friend = Joined(2, 163.5f);
            ThreeLittleOnes();
            SetParts(Part(1), Part(2), Part(3), Part(4, 0, kind: 2), Part(5, 0, kind: 2));
            Bulges();
            host.SeeBossPart(Uncle.Number, 5, new Body(164, Ground + 1, 2, 2), 1, true);
            Play(1);
            Assert.AreEqual(Refusal.None, reed.Guest.Hold(OnBulge, reed.Body));
            Play(0.5);
            CollectionAssert.AreEqual(new[] { reed.Player }, host.HoldersOf(OnBulge));
            friend.Guest.Hold(OnBulge, friend.Body);
            for (int step = 0; step < 25; step++)
            {
                Bulges(164 + step / 25f);
                PlayATick();
            }
            CollectionAssert.AreEquivalent(new[] { reed.Player, 2 }, host.HoldersOf(OnBulge), "also while it moves");
            CollectionAssert.IsEmpty(host.HoldersOf(ThreadEnd.OnBossPart(Uncle.Number, 5)));
            foreach (Pc pc in pcs)
                Assert.AreEqual((OnBulge, OnBulge), (pc.Guest.Threads[reed.Player], pc.Guest.Threads[2]), $"player {pc.Player}");
            AssertHolds(Joined(3), reed.Player);

            reed.Guest.LetGo(reed.Body);
            Play(0.3);
            CollectionAssert.AreEqual(new[] { 2 }, host.HoldersOf(OnBulge));
            // A tap does nothing to it, and is no letting go.
            Assert.AreEqual(Refusal.NothingThere, friend.Guest.Pull(OnBulge, friend.Body));
            Assert.AreEqual(OnBulge, friend.Guest.Held);

            void AssertHolds(Pc pc, int player) => Assert.AreEqual(OnBulge, pc.Guest.Threads[player], "who comes in later sees it");
        }

        [Test]
        public void AllLetGoOfTheBulgeWhenItIsGone([Range(1, 4)] int how)
        {
            Pc reed = Joined(1), friend = JoinedHere(2, 163.5f, With());
            ThreeLittleOnes();
            SetParts(Part(1), Part(2), Part(3), Part(4, 0, kind: 2));
            Bulges();
            Play(1);
            var lost = new List<ThreadLoss>();
            foreach (Pc pc in pcs)
            {
                pc.Guest.ThreadLost += lost.Add;
                pc.Guest.Hold(OnBulge, pc.Body);
            }
            Play(0.5);
            Assert.AreEqual(2, host.HoldersOf(OnBulge).Count);
            switch (how)
            {
                case 1:
                    SetParts(Part(1), Part(2), Part(3));
                    break;
                case 2:
                    host.SeeBossPart(Uncle.Number, 4, null);
                    break;
                case 3:
                    Bulges(holdsThread: false);
                    break;
                default:
                    host.SetBoss(host.BossNow(Uncle.Number).Value.In(BossPhase.Beaten, now));
                    break;
            }
            CollectionAssert.IsEmpty(host.HoldersOf(OnBulge));
            Play(0.3);
            CollectionAssert.AreEqual(new[] { ThreadLoss.Ended, ThreadLoss.Ended }, lost);
            foreach (Pc pc in pcs)
                Assert.AreEqual((0, true), (pc.Guest.Threads.Count, pc.Guest.Held.IsNothing));
        }

        [Test]
        public void AThreadHoldsOnlyWhatHoldsOneAndIsInReach()
        {
            Pc reed = Joined(1);
            ThreeLittleOnes();
            SetParts(Part(1), Part(2), Part(3), Part(4, 0, kind: 2));
            float reach = new ThreadTuning().Reach;
            HoldsNot(reed, OnBulge, Refusal.NothingThere);
            HoldsNot(reed, ThreadEnd.OnBossPart(Uncle.Number, 1), Refusal.HoldsNoThread);
            HoldsNot(reed, ThreadEnd.OnBossPart(Uncle.Number, 9), Refusal.NothingThere);
            HoldsNot(reed, ThreadEnd.OnBossPart(7, 4), Refusal.NothingThere);
            Bulges(160.5f + reach + 4.3f);
            HoldsNot(reed, OnBulge, Refusal.TooFar);
            // Their PC may have seen it a little nearer.
            Bulges(160.5f + reach + 3.7f);
            reed.Guest.Hold(OnBulge, reed.Body);
            Play(0.3);
            Assert.AreEqual(OnBulge, host.ThreadOf(1));
        }

        // ---- What cannot be

        [Test]
        public void PartsThatCannotBeAreNeverSaid()
        {
            Refused(() => new BossPart(1, 0, 1, 1, 1));
            Refused(() => new BossPart(1, 1, -1, 1, 1));
            Refused(() => new BossPart(1, 1, 1, float.NaN, 1));
            Refused(() => new BossPart(1, 1, 1, 1, float.PositiveInfinity));
            Pc reed = Joined(1);
            HeFights();
            SetParts(Part(1), Part(2));
            Refused(() => SetParts(Part(1), Part(1, 50)));
            Refused(() => SetParts(Part(1), default));
            Refused(() => SetParts(Enumerable.Range(1, 17).Select(number => Part(number)).ToArray()));
            Refused(() => host.SetBossParts(Uncle.Number, null));
            Assert.Throws<InvalidOperationException>(() => host.SeeBossPart(Uncle.Number, 3, LittleAt(162)));
            Assert.Throws<InvalidOperationException>(() => host.SetBossParts(7, new[] { Part(1) }));
            CollectionAssert.AreEqual(new[] { Part(1), Part(2) }, host.PartsOf(Uncle.Number));
            SetParts(Enumerable.Range(240, 16).Select(number => Part(number)).ToArray());
            Play(0.5);
            Assert.AreEqual(16, reed.Guest.PartsOf(Uncle.Number).Count);
            AssertTheSameParts(reed);

            void Refused(TestDelegate does) => Assert.That(does, Throws.InstanceOf<ArgumentException>());
        }

        [Test]
        public void ADamagedMessageAboutPartsChangesNothing()
        {
            Pc reed = Joined(1);
            HeFights();
            SetParts(Part(1, 70), Part(2, 80));
            Play(0.3);
            byte[] told = reed.ToGuest.Sent.Last(message => message[0] == PartsMessage);
            // Another list is there now, so that each of these would change it.
            SetParts(Part(7));
            Play(0.3);
            for (int length = 1; length < told.Length; length++)
                reed.Guest.Hear(told.Take(length).ToArray());
            reed.Guest.Hear(told.Append((byte)0).ToArray());
            // Boss 1, how many 3, then for each: kind 4, number 5, health 6, x 10, y 14.
            Wrong(5, 0);
            Wrong(9, 128);
            Wrong(10, BitConverter.GetBytes(float.NaN));
            Wrong(14, BitConverter.GetBytes(float.NegativeInfinity));
            Wrong(19, 1);
            reed.Guest.Hear(told.Take(3).Append((byte)17).Concat(Enumerable.Range(1, 17).SelectMany(number =>
                new byte[] { 1, (byte)number }.Concat(new byte[12]))).ToArray());
            // A boss that nobody knows.
            Wrong(1, 9);
            CollectionAssert.IsEmpty(reed.Guest.PartsOf(9));
            AssertTheSameParts(reed);
            reed.Guest.Hear(told);
            CollectionAssert.AreEqual(new[] { Part(1, 70), Part(2, 80) }, reed.Guest.PartsOf(Uncle.Number), "whole it is heard");

            void Wrong(int at, params byte[] bytes)
            {
                byte[] message = told.ToArray();
                bytes.CopyTo(message, at);
                reed.Guest.Hear(message);
            }
        }
    }
}
