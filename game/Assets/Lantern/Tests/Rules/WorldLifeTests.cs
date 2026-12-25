using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // How the players are, and what everybody hears of it (#47, #63). What a hit or a heal does is VitalsTests' matter.
    public sealed partial class WorldMessagesTests
    {
        private static readonly int TrundlerHit = Mob.Of(MobKind.Trundler).Hit;

        private LifeNow Life(int player) => host.LifeOf(player).Value;

        private void AssertTheSameLives(Pc pc)
        {
            CollectionAssert.AreEquivalent(pcs.Where(one => one.Guest.IsIn).Select(one => one.Player), pc.Guest.Lives.Keys, $"player {pc.Player}");
            foreach (KeyValuePair<int, LifeNow> one in pc.Guest.Lives)
                Assert.AreEqual(Life(one.Key), one.Value, $"player {pc.Player} of player {one.Key}");
        }

        // It strikes from now on, and this PC has heard so.
        private HurtBy Strike(Pc pc, int mob)
        {
            Mobs.Set(mob, Mobs[mob].Doing(MobAct.Strikes, now, 160, Ground));
            Play(0.3);
            Assert.AreEqual(MobAct.Strikes, pc.Guest.Mobs[mob].Act);
            return HurtBy.Mob(mob, pc.Guest.Mobs[mob]);
        }

        private static List<(HurtOf, int)> HurtsOf(Pc pc)
        {
            var hurts = new List<(HurtOf, int)>();
            pc.Guest.WasHurt += (by, damage) => hurts.Add((by.Of, damage));
            return hurts;
        }

        [Test]
        public void EverybodyHearsHowEverybodyIsAlsoWhoeverComesInLater([Values] bool isTheHosts)
        {
            Pc reed = isTheHosts ? JoinedHere(1, 160.5f, With()) : Joined(1);
            Assert.AreEqual((LifeState.Stands, 100, 100, 3), (Life(1).State, Life(1).Health, Life(1).Most, Life(1).Light));
            host.GiveLight(1, 4);
            Pc friend = Joined(2, 163.5f);
            AssertTheSameLives(reed);
            AssertTheSameLives(friend);
            Assert.AreEqual(7, friend.Guest.Lives[1].Light);
            Assert.AreEqual(2, host.GiveLight(1, 6), "nine at most");
            Play(0.3);
            AssertTheSameLives(friend);
            Assert.AreEqual(0, host.GiveLight(9, 1));
            Assert.IsNull(host.LifeOf(9));
            Assert.IsNull(host.LifeOf(Connect(3).Player), "not in yet");
        }

        [Test]
        public void EverybodyHearsWhoAteAndItHelpsNobodyWhoHasFallen([Values] bool isTheHosts)
        {
            Pc reed = isTheHosts ? JoinedHere(1, 160.5f, With()) : Joined(1), friend = Joined(2, 163.5f);
            host.Hurt(1, 15, HurtFrom.NoArmourHelps);
            Assert.AreEqual(Uncle.AppleHeals, host.GiveHealth(1, Uncle.AppleHeals));
            if (isTheHosts)
                Assert.AreEqual(95, reed.Guest.Lives[1].Health, "at once");
            Play(0.3);
            Assert.AreEqual(95, friend.Guest.Lives[1].Health);
            AssertTheSameLives(reed);
            Assert.AreEqual(5, host.GiveHealth(1, Uncle.AppleHeals));
            Play(0.3);
            Assert.AreEqual((100, 100), (friend.Guest.Lives[1].Health, friend.Guest.Lives[2].Health));
            Play(1);
            host.Hurt(1, 100, HurtFrom.NoArmourHelps);
            Assert.AreEqual(0, host.GiveHealth(1, 10));
            Play(0.3);
            Assert.AreEqual((LifeState.Ghost, 0), (friend.Guest.Lives[1].State, friend.Guest.Lives[1].Health));
            Assert.AreEqual(0, host.GiveHealth(9, 10), "nobody has that number");
            Assert.AreEqual(0, host.GiveHealth(Connect(3).Player, 10), "not in yet");
        }

        [Test]
        public void AStrikeTakesHealthOnceAndEverybodySeesIt([Values] bool isTheHosts)
        {
            Pc reed = isTheHosts ? JoinedHere(1, 160.5f, With()) : Joined(1), friend = Joined(2, 163.5f);
            int mob = Dummy(162);
            Play(1);
            var hurts = HurtsOf(reed);
            HurtBy strike = Strike(reed, mob);
            reed.Guest.BeHit(strike, now, reed.Body);
            Play(1.2);
            reed.Guest.BeHit(strike, now, reed.Body);
            Play(0.5);
            Assert.AreEqual(100 - TrundlerHit, Life(1).Health);
            CollectionAssert.AreEqual(new[] { (HurtOf.Mob, TrundlerHit), (HurtOf.Mob, 0) }, hurts);
            AssertTheSameLives(friend);
            AssertTheSameLives(reed);
            friend.Guest.BeHit(strike, now, friend.Body);
            Play(0.5);
            Assert.AreEqual(100 - TrundlerHit, Life(2).Health, "it may hurt a friend as well");
            reed.Guest.BeHit(Strike(reed, mob), now, reed.Body);
            Play(0.5);
            Assert.AreEqual(100 - 2 * TrundlerHit, Life(1).Health, "the next strike");
        }

        [Test]
        public void NewsOfAHitMayComeALittleAfterTheStrikeButNotLong()
        {
            Pc reed = Joined(1), friend = Joined(2, 163.5f);
            int mob = Dummy(162);
            Play(1);
            HurtBy strike = Strike(reed, mob);
            host.MobTakenAway(mob);
            Play(2.4);
            reed.Guest.BeHit(strike, now, reed.Body);
            Play(1);
            Assert.AreEqual(100 - TrundlerHit, Life(1).Health, "it was beaten meanwhile");
            friend.Guest.BeHit(strike, now, friend.Body);
            Play(0.5);
            Assert.AreEqual(100, Life(2).Health);
        }

        [Test]
        public void AHopHurtsToo()
        {
            Pc reed = Joined(1);
            int mob = Dummy(162);
            Play(1);
            Mobs.Set(mob, Mobs[mob].Doing(MobAct.Hops, now, 160, Ground));
            Play(0.3);
            reed.Guest.BeHit(HurtBy.Mob(mob, reed.Guest.Mobs[mob]), now, reed.Body);
            Play(0.3);
            Assert.AreEqual(100 - TrundlerHit, Life(1).Health);
        }

        [Test]
        public void AHeavyHitTakesMore()
        {
            Mob diver = Mob.Of(MobKind.SiltDiver);
            Assert.Greater(diver.HeavyHit, diver.Hit);
            Pc reed = Joined(1);
            int mob = Mobs.Add(new MobState(diver.Kind, 162, Ground + 0.6f, true));
            Play(1);
            Strike(reed, mob);
            reed.Guest.BeHit(HurtBy.Mob(mob, reed.Guest.Mobs[mob], isHeavy: true), now, reed.Body);
            Play(0.3);
            Assert.AreEqual(100 - diver.HeavyHit, Life(1).Health);
        }

        [Test]
        public void WhatComesTooFastNeitherHurtsNorHeals([Values] bool heals)
        {
            Pc reed = Joined(1);
            int mob = Dummy(162);
            Play(1);
            host.Hurt(1, 20, HurtFrom.Boss);
            Play(1.5);
            HurtBy strike = Strike(reed, mob);
            // Far more than anybody is hit.
            for (int i = 0; i < 400; i++)
                reed.Guest.BeHit(HurtBy.Host, now, reed.Body);
            if (heals)
                reed.Guest.Heal(reed.Body);
            else
                reed.Guest.BeHit(strike, now, reed.Body);
            Play(0.3);
            Assert.AreEqual((80, false), (Life(1).Health, Life(1).HealsAt.HasValue));
        }

        [Test]
        public void AStrikeWhileNothingHurtsThemIsToldAsNoHurt()
        {
            Pc reed = Joined(1);
            int mob = Dummy(162);
            Play(1);
            var hurts = HurtsOf(reed);
            reed.Guest.BeHit(Strike(reed, mob), now, reed.Body);
            reed.Guest.BeHit(Strike(reed, mob), now, reed.Body);
            Play(0.3);
            CollectionAssert.AreEqual(new[] { (HurtOf.Mob, TrundlerHit), (HurtOf.Mob, 0) }, hurts);
            Assert.AreEqual(100 - TrundlerHit, Life(1).Health);
        }

        [Test]
        public void AHitFromBeforeTheyWokeBelongsToTheOldPlace()
        {
            Pc reed = Joined(1);
            int mob = Dummy(162);
            Play(1);
            // It strikes on and on.
            HurtBy strike = Strike(reed, mob);
            double before = now;
            host.Hurt(1, 100, HurtFrom.Boss);
            Play(6);
            Assert.AreEqual((LifeState.Stands, 100), (Life(1).State, Life(1).Health));
            reed.Guest.BeHit(strike, before, reed.Body);
            Play(0.5);
            Assert.AreEqual(100, Life(1).Health);
            reed.Guest.BeHit(Strike(reed, mob), now, reed.Body);
            Play(0.5);
            Assert.AreEqual(100 - TrundlerHit, Life(1).Health);
        }

        [Test]
        public void AGhostThatIsHitDoesNotFallAgain()
        {
            Pc reed = Joined(1), friend = Joined(2, 163.5f);
            int mob = Dummy(168);
            var fell = new List<int>();
            host.Fell += fell.Add;
            Play(1);
            host.Hurt(1, 100, HurtFrom.Boss);
            Play(0.7);
            friend.Guest.Hold(ThreadEnd.OnPlayer(1), friend.Body);
            Play(0.3);
            reed.Guest.BeHit(Strike(reed, mob), now, reed.Body);
            Play(0.3);
            CollectionAssert.AreEqual(new[] { 1 }, fell);
            Assert.AreEqual(ThreadEnd.OnPlayer(1), host.ThreadOf(2), "the friend holds on");
        }

        [Test]
        public void ASpareFlameGivesMoreHealthAtOnce()
        {
            Joined(1);
            Pc friend = Joined(2, 163.5f);
            host.Hurt(1, 30, HurtFrom.Boss);
            Assert.IsTrue(host.WhoIs(1).Finds.TakeFlame(harbour.Id, new Spot(5, 5)));
            Play(0.3);
            Assert.AreEqual((90, 120), (Life(1).Health, Life(1).Most));
            AssertTheSameLives(friend);
        }

        [Test]
        public void ABeeStingsOnlyWhomItIsAfter()
        {
            Pc reed = Joined(1), friend = Joined(2, 163.5f);
            int gulp = Gulp(165);
            Play(1);
            host.LetBeesOut(gulp, 1, 165, Ground + 0.5f);
            Play(1.2);
            int[] bees = host.Bees.Keys.ToArray();
            friend.Guest.BeHit(HurtBy.Bee(bees[0]), now, friend.Body);
            Play(0.3);
            Assert.AreEqual((100, 3), (Life(2).Health, host.Bees.Count), "it is not after the friend");
            reed.Guest.BeHit(HurtBy.Bee(bees[0]), now, reed.Body);
            Play(0.3);
            Assert.AreEqual((100 - Bee.Hurt, 2), (Life(1).Health, host.Bees.Count));
            reed.Guest.BeHit(HurtBy.Bee(bees[1]), now, reed.Body);
            Play(0.3);
            Assert.AreEqual((100 - Bee.Hurt, 1), (Life(1).Health, host.Bees.Count), "nothing hurts them yet, and it is over all the same");
            // Far more than anybody is hit.
            for (int i = 0; i < 400; i++)
                reed.Guest.BeHit(HurtBy.Host, now, reed.Body);
            reed.Guest.BeHit(HurtBy.Bee(bees[2]), now, reed.Body);
            Play(0.3);
            Assert.AreEqual(1, host.Bees.Count, "too fast");
            Play(2);
            host.Hurt(1, 100, HurtFrom.Boss);
            reed.Guest.BeHit(HurtBy.Bee(bees[2]), now, reed.Body);
            Play(0.3);
            Assert.AreEqual((LifeState.Ghost, 1), (Life(1).State, host.Bees.Count), "nobody stings a Ghost");
        }

        [Test]
        public void AMobHasOneHitAndOneHeavyHitAndNoOther()
        {
            Pc reed = Joined(1);
            int mob = Dummy(162);
            Play(1);
            reed.Guest.BeHit(Strike(reed, mob), now, reed.Body);
            byte[] good = reed.ToHost.Sent.Last(), bad = (byte[])good.Clone();
            reed.ToHost.Cut();
            // Behind the 15 bytes of every request: of what, the number, which.
            const int part = 15 + 1 + 4 + 8;
            Assert.AreEqual(0, good[part]);
            bad[part] = 2;
            BitConverter.GetBytes(BitConverter.ToInt32(good, 3) + 1).CopyTo(good, 3);
            host.Hear(1, bad);
            Assert.AreEqual(100, Life(1).Health);
            host.Hear(1, good);
            Assert.AreEqual(100 - TrundlerHit, Life(1).Health);
        }

        [Test]
        public void WhatNeverStruckHurtsNobody()
        {
            Pc reed = Joined(1);
            int mob = Dummy(162);
            HushFights();
            host.BossHurts = by => 30;
            Play(1);
            var hurts = HurtsOf(reed);
            foreach (HurtBy by in new[]
            {
                HurtBy.Mob(mob, Mobs[mob]), HurtBy.Mob(mob + 1, Mobs[mob]), HurtBy.Boss(Hush.Number, 0), HurtBy.Boss(Hush.Number, 1),
                HurtBy.Bee(1), HurtBy.Host
            })
                reed.Guest.BeHit(by, now, reed.Body);
            Play(0.5);
            Assert.AreEqual(6, hurts.Count);
            Assert.IsTrue(hurts.All(one => one.Item2 == 0));
            Assert.AreEqual(100, Life(1).Health);
        }

        [Test]
        public void ABossSaysWhatEachPartOfHisAttackTakes()
        {
            Pc reed = Joined(1);
            HushFights();
            host.BossHurts = by => by.Part == 2 ? 25 : 15;
            BossAttack slam = Slam();
            Play(0.3);
            reed.Guest.BeHit(HurtBy.Boss(Hush.Number, slam.Number, 2), now, reed.Body);
            Play(1.2);
            Assert.AreEqual(75, Life(1).Health);
            Slam();
            reed.Guest.BeHit(HurtBy.Boss(Hush.Number, slam.Number, 1), now, reed.Body);
            reed.Guest.BeHit(HurtBy.Boss(Hush.Number, slam.Number, 2), now, reed.Body);
            Play(0.5);
            Assert.AreEqual(60, Life(1).Health, "a wave of the attack before, and not the same part twice");
        }

        [Test]
        public void AnAttackHurtsAlsoIfTheNextFollowsInTheSameMoment()
        {
            Pc reed = JoinedHere(1, 160.5f, With());
            HushFights();
            host.BossHurts = by => 15;
            Play(1);
            BossAttack first = Slam();
            Slam();
            reed.Guest.BeHit(HurtBy.Boss(Hush.Number, first.Number), now, reed.Body);
            Assert.AreEqual(85, Life(1).Health);
        }

        [Test]
        public void WhoeverFallsIsNoLongerSnared()
        {
            Joined(1);
            Pc friend = Joined(2, 163.5f);
            HushFights();
            Assert.IsTrue(host.Snare(Hush.Number, 1));
            Play(0.3);
            Assert.IsTrue(friend.Guest.Snares.ContainsKey(Hush.Number));
            var over = new List<(int, SnareEnd)>();
            friend.Guest.SnareOver += (boss, player, how, by) => over.Add((player, how));
            host.Hurt(1, 100, HurtFrom.Boss);
            Assert.IsNull(host.SnareOf(Hush.Number));
            Play(0.3);
            CollectionAssert.AreEqual(new[] { (1, SnareEnd.Over) }, over);
        }

        [Test]
        public void AHealTakesLightAndGivesHealthForEverybody([Values] bool isTheHosts)
        {
            Pc reed = isTheHosts ? JoinedHere(1, 160.5f, With()) : Joined(1), friend = Joined(2, 163.5f);
            Assert.IsTrue(host.Hurt(1, 50, HurtFrom.Boss));
            Play(0.3);
            reed.Guest.Heal(reed.Body);
            Play(0.4);
            Assert.IsNotNull(friend.Guest.Lives[1].HealsAt, "they see it");
            Assert.AreEqual(50, Life(1).Health);
            Play(1);
            AssertTheSameLives(friend);
            AssertTheSameLives(reed);
            Assert.AreEqual((70, 0), (Life(1).Health, Life(1).Light));
            Assert.IsNull(friend.Guest.Lives[1].HealsAt);
            host.GiveLight(1, 3);
            reed.Guest.Heal(reed.Body);
            Play(0.3);
            reed.Guest.StopHeal(reed.Body);
            Play(1);
            Assert.AreEqual((70, 3), (Life(1).Health, Life(1).Light), "let go");
            AssertTheSameLives(friend);
        }

        [Test]
        public void AHealThatWasAskedForBeforeTheyHeardOfAHurtDoesNotBegin()
        {
            Pc reed = Joined(1);
            host.Hurt(1, 20, HurtFrom.Boss);
            Play(1.5);
            var hurts = HurtsOf(reed);
            host.Hurt(1, 20, HurtFrom.Boss);
            reed.Guest.Heal(reed.Body);
            int told = reed.ToGuest.Sent.Count(message => message[0] == 104);
            Play(1.5);
            Assert.AreEqual((60, 3), (Life(1).Health, Life(1).Light));
            Assert.AreEqual(told + 1, reed.ToGuest.Sent.Count(message => message[0] == 104), "they hear that it is none");
            CollectionAssert.AreEqual(new[] { (HurtOf.Host, 20) }, hurts);
            reed.Guest.Heal(reed.Body);
            Play(1.5);
            Assert.AreEqual((80, 0), (Life(1).Health, Life(1).Light));
        }

        [Test]
        public void AHitInTheSameMomentAsAHealEndsItOnlyIfItCameFirst([Values] bool hitFirst)
        {
            Pc reed = Joined(1);
            int mob = Dummy(162);
            host.Hurt(1, 50, HurtFrom.Boss);
            Play(1.5);
            HurtBy strike = Strike(reed, mob);
            reed.Guest.Heal(reed.Body);
            Play(hitFirst ? 0.6 : 0.95);
            reed.Guest.BeHit(strike, now, reed.Body);
            Play(1.5);
            Assert.AreEqual((50 - TrundlerHit + (hitFirst ? 0 : 20), hitFirst ? 3 : 0), (Life(1).Health, Life(1).Light));
        }

        [Test]
        public void LeavingHealsNobodyAndTheOthersHearThatTheyWent()
        {
            SavedCharacter who = With();
            Pc reed = Joined(1, character: who), friend = Joined(2, 163.5f);
            host.Hurt(1, 70, HurtFrom.Boss);
            host.GiveLight(1, 2);
            Play(0.3);
            reed.Guest.Heal(reed.Body);
            Play(0.3);
            Leave(reed);
            Play(0.3);
            CollectionAssert.AreEqual(new[] { 2 }, friend.Guest.Lives.Keys);
            Play(3);
            // Their PC opened the file again.
            reed = Joined(4, character: new SavedCharacter(who.Id, "Reed", Bag.ToStartWith()));
            Assert.AreEqual((30, 5), (Life(4).Health, Life(4).Light));
            Assert.IsNull(Life(4).HealsAt);
            AssertTheSameLives(friend);
            AssertTheSameLives(reed);
        }

        [Test]
        public void WhoeverHasNoHealthLeftIsAGhostOnlyWithAFriendNear([Values] bool isNear, [Values] bool byAMob)
        {
            Pc reed = Joined(1), friend = Joined(2, isNear ? 163.5f : 225.5f);
            int mob = Dummy(162);
            Assert.AreEqual(Refusal.None, isNear ? friend.Guest.Hold(ThreadEnd.OnPlayer(1), friend.Body) : Refusal.None);
            var fell = new List<int>();
            host.Fell += fell.Add;
            host.Hurt(1, 99, HurtFrom.Boss);
            Play(1.5);
            Assert.AreEqual(isNear ? 1 : 0, host.HoldersOf(ThreadEnd.OnPlayer(1)).Count);
            if (byAMob)
                reed.Guest.BeHit(Strike(reed, mob), now, reed.Body);
            else
                Assert.IsTrue(host.Hurt(1, 1, HurtFrom.Boss));
            Play(0.3);
            Assert.AreEqual((isNear ? LifeState.Ghost : LifeState.Waits, 0), (Life(1).State, Life(1).Health));
            CollectionAssert.AreEqual(new[] { 1 }, fell);
            Assert.IsEmpty(host.HoldersOf(ThreadEnd.OnPlayer(1)));
            Assert.AreEqual(Life(1), friend.Guest.Lives[1]);
            Assert.IsFalse(host.Hurt(1, 5, HurtFrom.Boss));
            Assert.AreEqual(0, host.GiveLight(1, 1), "a fallen one finds none");
            if (!isNear)
                return;
            host.Hurt(2, 100, HurtFrom.Boss);
            Assert.AreEqual(LifeState.Waits, Life(2).State, "a Ghost is no standing friend");
        }

        [Test]
        public void InTheSameBossFightAFriendIsNeverTooFar([Values] bool isInIt)
        {
            Joined(1, 40.5f);
            Joined(2, 160.5f);
            host.SetBoss(new BossState(Hush.Number, new Area(isInIt ? 30 : 60, Ground, 200, 20), BossPhase.Waiting, now, 2, 100, 10));
            host.SetBoss(Now.In(BossPhase.Fighting, now));
            host.Hurt(1, 100, HurtFrom.Boss);
            Assert.AreEqual(isInIt ? LifeState.Ghost : LifeState.Waits, Life(1).State);
        }

        [Test]
        public void WithoutAFightTheSamePlaceIsNoReason()
        {
            Joined(1, 40.5f);
            Joined(2, 160.5f);
            host.SetBoss(new BossState(Hush.Number, new Area(30, Ground, 200, 20), BossPhase.Waiting, now, 2, 100, 10));
            host.Hurt(1, 100, HurtFrom.Boss);
            Assert.AreEqual(LifeState.Waits, Life(1).State);
        }

        [Test]
        public void AHitGivesTheAttackerLight()
        {
            Pc reed = Joined(1, character: Armed());
            int mob = Dummy(162);
            Fight(1);
            Hit(reed, Swing(reed), HitTarget.Mob(mob));
            Fight(0.5);
            Assert.AreEqual(4, Life(1).Light);
            AssertTheSameLives(reed);
        }

        [Test]
        public void ADamagedMessageAboutLivesChangesNothing()
        {
            Pc reed = Joined(1), friend = Joined(2, 163.5f);
            host.Hurt(1, 20, HurtFrom.Boss);
            Play(0.5);
            byte[] life = reed.ToGuest.Sent.Last(message => message[0] == 104), hurt = reed.ToGuest.Sent.Last(message => message[0] == 106);
            Leave(friend);
            friend = Joined(2, 163.5f);
            Leave(friend);
            Play(0.5);
            byte[] gone = reed.ToGuest.Sent.Last(message => message[0] == 105);
            reed.Guest.WasHurt += (by, damage) => Assert.Fail("it is damaged");
            foreach (byte[] message in new[] { life, hurt, gone })
                for (int length = 1; length <= message.Length + 1; length++)
                    if (length != message.Length)
                        reed.Guest.Hear(message.Concat(new byte[1]).Take(length).ToArray());
            // The player's state, more health than full, too much Light, no time, no yes or no; what hurts, and less than nothing.
            foreach ((byte[] of, int at, byte[] wrong) in new[]
            {
                (life, 5, new byte[] { 0 }), (life, 5, new byte[] { 4 }), (life, 6, new byte[] { 101, 0 }), (life, 8, new byte[] { 0, 0 }),
                (life, 10, new byte[] { 10 }), (life, 11, BitConverter.GetBytes(double.NaN)), (life, 19, new byte[] { 2 }),
                (life, 20, new byte[] { 2 }), (life, 21, new byte[] { 2 }), (life, 22, new byte[] { 2 }), (hurt, 1, new byte[] { 0 }), (hurt, 1, new byte[] { 6 }),
                (hurt, 6, BitConverter.GetBytes(double.NaN)), (hurt, 15, BitConverter.GetBytes(-1))
            })
            {
                var message = (byte[])of.Clone();
                Array.Copy(wrong, 0, message, at, wrong.Length);
                reed.Guest.Hear(message);
            }
            AssertTheSameLives(reed);
        }

        [Test]
        public void WhoeverIsNotInSaysNothingOfTheirLife()
        {
            Pc reed = Connect(1);
            reed.Guest.BeHit(HurtBy.Bee(1), now, reed.Body);
            reed.Guest.Heal(reed.Body);
            reed.Guest.StopHeal(reed.Body);
            Assert.IsEmpty(reed.ToHost.Sent);
        }

        [Test]
        public void EverybodyAgreesHowTheyAreHoweverTheyAreHitAndHeal([Range(1, 4)] int seed)
        {
            var random = new Random(seed);
            var here = new List<Pc>();
            for (int player = 1; player <= 3; player++)
                here.Add(Joined(player, 157.5f + player * 2, seed: seed));
            here.Add(JoinedHere(4, 165.5f, With()));
            int mob = Dummy(162), heals = 0, hits = 0;
            Play(1);
            foreach (Pc pc in here)
                pc.Guest.WasHurt += (by, damage) => hits += damage > 0 ? 1 : 0;
            for (double end = now + 30; now < end;)
            {
                PlayATick();
                if (random.Next(20) == 0)
                    Mobs.Set(mob, Mobs[mob].Doing(random.Next(2) == 0 ? MobAct.Strikes : MobAct.Rests, now, 160, Ground));
                foreach (Pc pc in here)
                    switch (random.Next(40))
                    {
                        case 0: pc.Guest.BeHit(HurtBy.Mob(mob, pc.Guest.Mobs[mob]), now, pc.Body); break;
                        case 1: case 2: pc.Guest.Heal(pc.Body); break;
                        case 3 when random.Next(3) == 0: pc.Guest.StopHeal(pc.Body); break;
                        case 4 when random.Next(8) == 0: host.Hurt(pc.Player, random.Next(5), HurtFrom.Boss); break;
                        case 5: heals += host.GiveLight(pc.Player, 1); break;
                        case 6 when random.Next(8) == 0: host.GiveHealth(pc.Player, 1); break;
                    }
            }
            Play(2);
            Assert.Greater(hits, 5, "otherwise it was too tame");
            Assert.Greater(heals, 9, "otherwise it was too tame: all Light is used up by heals");
            foreach (Pc pc in here)
                AssertTheSameLives(pc);
        }

        // ---- Armour (#76)

        private static readonly (int Place, ItemKind Kind)[] Lamplighter =
            { (20, ItemKind.LamplighterCage), (21, ItemKind.LamplighterCoat), (22, ItemKind.LamplighterBoots) };

        private static SavedCharacter Dressed(int stage = 2)
        {
            SavedCharacter who = With();
            foreach ((int place, ItemKind kind) in Lamplighter)
            {
                var piece = new Thing(kind, stage);
                who.Bag.Put(place, new Stack(piece, 1));
                Assert.IsTrue(who.Bag.Wear(place, piece));
            }
            return who;
        }

        [Test]
        public void ArmourTakesItsPartOffTheHitOfAMobAndTheyHearHowMuch([Values] bool isTheHosts)
        {
            Pc reed = isTheHosts ? JoinedHere(1, 160.5f, Dressed()) : Joined(1, character: Dressed()), friend = Joined(2, 163.5f);
            List<(HurtOf, int)> hurts = HurtsOf(reed);
            int mob = Dummy(162);
            Play(1);
            HurtBy strike = Strike(reed, mob);
            reed.Guest.BeHit(strike, now, reed.Body);
            friend.Guest.BeHit(strike, now, friend.Body);
            Play(0.5);
            int left = Armour.Leaves(TrundlerHit, 10, 100, false);
            Assert.Less(left, TrundlerHit);
            Assert.AreEqual((100 - left, 100 - TrundlerHit), (Life(1).Health, Life(2).Health));
            CollectionAssert.AreEqual(new[] { (HurtOf.Mob, left) }, hurts);
        }

        [Test]
        public void ABossAndAMobHaveTheirOwnLeastAndSomeThingsPassThroughArmour()
        {
            SavedCharacter who = Dressed(8);
            Assert.AreEqual(100, who.Bag.ArmourPoints);
            Pc reed = Joined(1, character: who);
            List<(HurtOf, int)> hurts = HurtsOf(reed);
            foreach ((int damage, HurtFrom from) in new[] { (50, HurtFrom.NoArmourHelps), (8, HurtFrom.Mob), (12, HurtFrom.Boss) })
            {
                Assert.IsTrue(host.Hurt(1, damage, from));
                Play(1.5);
            }
            // The least is a part of full health, not of what they have left.
            CollectionAssert.AreEqual(new[] { (HurtOf.Host, 50), (HurtOf.Host, 5), (HurtOf.Host, 10) }, hurts);
            Assert.IsFalse(host.Hurt(1, 0, HurtFrom.Boss), "nothing stays nothing");
            Assert.AreEqual(35, Life(1).Health);
        }

        [Test]
        public void TheHostKnowsWhetherItWasABoss()
        {
            SavedCharacter who = Dressed(8);
            Assert.IsTrue(who.Finds.TakeFlame(Guid.NewGuid(), new Spot(1, 1)));
            Pc reed = Joined(1, character: who);
            List<(HurtOf, int)> hurts = HurtsOf(reed);
            Assert.AreEqual(120, Life(1).Most);
            int mob = Dummy(162);
            Play(1);
            reed.Guest.BeHit(Strike(reed, mob), now, reed.Body);
            Play(1.5);
            HushFights();
            host.BossHurts = by => 15;
            BossAttack slam = Slam();
            Play(0.3);
            reed.Guest.BeHit(HurtBy.Boss(Hush.Number, slam.Number), now, reed.Body);
            Play(0.5);
            Assert.AreEqual(20, TrundlerHit);
            CollectionAssert.AreEqual(new[] { (HurtOf.Mob, 10), (HurtOf.Boss, 12) }, hurts, "half of it, and a tenth of 120");
        }

        [Test]
        public void AnAttackThatNeverWasDoesNotHurtWhoeverWearsArmour()
        {
            Pc reed = Joined(1, character: Dressed());
            reed.Guest.BeHit(HurtBy.Boss(3, 1), now, reed.Body);
            Play(0.5);
            Assert.AreEqual(100, Life(1).Health);
        }

        [TestCase(true, 5f, ExpectedResult = 1, Description = "2 of 3 Light")]
        [TestCase(true, 12f, ExpectedResult = 0, Description = "too far")]
        [TestCase(false, 5f, ExpectedResult = 0, Description = "no set")]
        public int WithTheSetAHealNearALampCostsTwo(bool isDressed, float away)
        {
            objects.Put(new WorldObject(ItemKind.Lamp, new Spot((int)(160.5f + away), Ground)));
            Pc reed = Joined(1, character: isDressed ? Dressed() : With()), friend = Joined(2, 163.5f);
            host.Hurt(1, 50, HurtFrom.NoArmourHelps);
            Play(1.5);
            int health = Life(1).Health, costs = reed.Guest.HealCosts(reed.Body);
            reed.Guest.Heal(reed.Body);
            Play(1.5);
            Assert.AreEqual(health + 20, Life(1).Health);
            AssertTheSameLives(friend);
            Assert.AreEqual(3 - Life(1).Light, costs, "their own PC knew it");
            return Life(1).Light;
        }
    }
}
