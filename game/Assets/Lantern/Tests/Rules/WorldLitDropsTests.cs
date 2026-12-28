using System.Collections.Generic;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
        private (Pc, WorldHand) HangsWithDrops()
        {
            ARoomToSwingIn();
            (Pc reed, WorldHand hand) = Handed((1, new Stack(ItemKind.TenDrops, 1)), (2, new Stack(ItemKind.StrayHand, 1)));
            Use(hand, reed, new HandInput { Choose = 1 }, Tick);
            Holds(reed, OnHook);
            return (reed, hand);
        }

        private Blow Toss(Pc pc, int many, bool big = false)
        {
            var blow = new Blow(pc.Player, ++lastUse, ItemKind.TenDrops, ItemKind.TenDrops,
                pc.Body.X, pc.Body.Y, 1, 0, now, isBig: big, aims: new HitTarget[many]);
            pc.Guest.Use(blow, pc.Body);
            return blow;
        }

        [Test]
        public void LitDropsCountOnlyCompleteIntervalsWhileActuallyHanging()
        {
            ARoomToSwingIn();
            Pc reed = JoinedHere(1, 160.5f, Armed(ItemKind.TenDrops));
            reed.Guest.ReadyDrops(true, reed.Body);
            host.Tick(now = 1);
            Assert.AreEqual(0, reed.Guest.LitDrops);
            reed.Guest.Hold(OnHook, reed.Body);
            host.Tick(now = 1.299);
            Assert.AreEqual(0, reed.Guest.LitDrops);
            host.Tick(now = 1.30);
            Assert.AreEqual(1, reed.Guest.LitDrops);
            host.Tick(now = 1.59);
            reed.Guest.LetGo(reed.Body);
            host.Tick(now = 3);
            Assert.AreEqual(1, reed.Guest.LitDrops);
            reed.Guest.Hold(OnCeiling, reed.Body);
            host.Tick(now = 3.02);
            Assert.AreEqual(1, reed.Guest.LitDrops);
            host.Tick(now = 3.6);
            Assert.AreEqual(3, reed.Guest.LitDrops);

            var refused = new List<int>();
            reed.Guest.WeaponRefused += (_, use, _) => refused.Add(use);
            Toss(reed, 16); // Malformed, ignored before it can reach the weapon.
            Assert.AreEqual(3, reed.Guest.LitDrops);
            // One more than there are: the throw counts, without that one.
            Blow valid = Toss(reed, 14);
            CollectionAssert.IsEmpty(refused);
            Assert.AreEqual(0, reed.Guest.LitDrops);
            int mob = Dummy(163);
            Hit(reed, valid, HitTarget.Mob(mob), 13);
            Assert.AreEqual(60000, Mobs[mob].Health);
            Hit(reed, valid, HitTarget.Mob(mob), 12);
            Assert.AreEqual(59995, Mobs[mob].Health);
            host.Tick(now = 3.9);
            Assert.AreEqual(1, reed.Guest.LitDrops);
        }

        [Test]
        public void LitDropsShareTheFanAndTheSixHitLimit()
        {
            var seen = new[] { (HitTarget.Mob(1), new Body(4, 3, 1, 1)), (HitTarget.Mob(2), new Body(6, 3, 1, 1)) };
            var empty = new World(30, 30);
            HitTarget[] aims = TenDrops.Aim(empty, 3, 3, 1, 0, seen, 5);
            Assert.AreEqual(15, aims.Length);
            for (int i = 0; i < 15; i++)
                Assert.AreEqual(i < 12 ? HitTarget.Mob(i % 2 + 1) : default, aims[i]);
            var drops = new DropThrow(new Blow(1, 1, ItemKind.TenDrops, ItemKind.TenDrops, 3, 3, 1, 0, 0, aims: aims));
            Assert.AreEqual(12, drops.FlyTo(empty, 1, seen).Count);
        }

        [TestCase("swap")]
        [TestCase("hit")]
        [TestCase("fall")]
        public void LitDropsGoOutEvenIfThereIsNoOtherThrow(string why)
        {
            (Pc reed, WorldHand hand) = HangsWithDrops();
            Pc wick = Joined(2);
            Assert.AreEqual(5, reed.Guest.LitDrops);
            reed.Guest.LetGo(reed.Body);
            Fight(0.5);
            if (why == "swap")
            {
                Use(hand, reed, new HandInput { Choose = 2 }, Tick);
                Use(hand, reed, new HandInput { Choose = 1 }, Tick);
            }
            else
                Assert.IsTrue(host.Hurt(1, why == "hit" ? 1 : 200, HurtFrom.Boss));
            Fight(0.5);
            Assert.AreEqual(0, reed.Guest.LitDrops);
            Blow? seen = null;
            wick.Guest.WeaponUsed += blow => seen = blow;
            Toss(reed, 11);
            Fight(0.5);
            // Who has fallen throws nothing at all.
            Assert.AreEqual(why == "fall" ? (int?)null : 10, seen?.Aims.Count);
        }

        [Test]
        public void BigDropsSpendLightOnlyOnceAndAllFifteenCanHit()
        {
            (Pc reed, _) = HangsWithDrops();
            Pc wick = Joined(2);
            int[] mobs = { Dummy(162), Dummy(163), Dummy(164) };
            var seen = BigOnesSeenBy(wick);
            host.LightWon += (_, _) => Assert.Fail("a Big Spark gave Light");
            Assert.AreEqual(3, reed.Guest.LightLeft);
            Assert.AreEqual(5, reed.Guest.LitDrops);
            Blow thrown = Toss(reed, 15, big: true);
            Assert.AreEqual(0, reed.Guest.LightLeft);
            Fight(0.45);
            Assert.AreEqual(1, seen.Count);
            Assert.AreEqual(15, new DropThrow(seen[0]).Drops.Count);
            Assert.IsFalse(ThreadSpark.Runs(seen[0]));
            for (int piece = 0; piece < 15; piece++)
                Hit(reed, thrown, HitTarget.Mob(mobs[piece % 3]), piece);
            Hit(reed, thrown, HitTarget.Mob(mobs[0]), 15);
            Fight(0.5);
            foreach (int mob in mobs)
                Assert.AreEqual(60000 - 5 * 11, Mobs[mob].Health);
            Assert.AreEqual(0, Life(1).Light);
            Fight(1);
            Toss(reed, 15, big: true);
            Fight(0.5);
            Assert.AreEqual(1, seen.Count);
            Assert.AreEqual(5, reed.Guest.LitDrops, "an unpaid throw spends none");
        }

        [Test]
        public void LitDropsStayAfterReleaseAndGoOnceWithTheThrowOnASlowLine()
        {
            (Pc reed, _) = HangsWithDrops();
            Pc wick = Joined(2);
            Fight(5);
            reed.Guest.LetGo(reed.Body);
            Fight(1);
            Blow? seen = null;
            wick.Guest.WeaponUsed += blow => seen = blow;
            int mob = Dummy(164);
            Blow thrown = Toss(reed, 15);
            Fight(0.4);
            Assert.AreEqual(15, seen?.Aims.Count);
            Assert.AreEqual(15, new DropThrow(seen.Value).Drops.Count);
            Assert.IsFalse(ThreadSpark.Runs(seen.Value));
            Hit(reed, thrown, HitTarget.Mob(mob), 14);
            Fight(0.5);
            Assert.AreEqual(59995, Mobs[mob].Health);
            seen = null;
            Fight(2);
            Toss(reed, 11);
            Fight(0.5);
            Assert.AreEqual(10, seen?.Aims.Count);
        }

        [Test]
        public void LitDropsThatAKnockPutOutMeanwhileAreMissingFromTheThrow()
        {
            (Pc reed, _) = HangsWithDrops();
            Pc wick = Joined(2);
            reed.Guest.LetGo(reed.Body);
            Fight(0.5);
            Assert.AreEqual(5, reed.Guest.LitDrops);
            Blow? seen = null;
            wick.Guest.WeaponUsed += blow => seen = blow;
            var refused = new List<int>();
            reed.Guest.WeaponRefused += (_, use, _) => refused.Add(use);
            int mob = Dummy(163);
            Blow thrown = Toss(reed, 15);
            Assert.IsTrue(host.Hurt(1, 1, HurtFrom.Boss));
            Hit(reed, thrown, HitTarget.Mob(mob), 9);
            Hit(reed, thrown, HitTarget.Mob(mob), 10);
            Fight(0.6);
            CollectionAssert.IsEmpty(refused);
            Assert.AreEqual(10, seen?.Aims.Count);
            Assert.AreEqual(59995, Mobs[mob].Health);
        }

        [Test]
        public void LitDropsGoOutOnTheirOwnPcAtTheHit()
        {
            (Pc reed, _) = HangsWithDrops();
            Pc wick = Joined(2);
            reed.Guest.LetGo(reed.Body);
            Fight(0.5);
            HurtBy strike = Strike(reed, Dummy(162));
            Assert.AreEqual(5, reed.Guest.LitDrops);
            reed.Guest.BeHit(strike, now, reed.Body);
            Assert.AreEqual(0, reed.Guest.LitDrops, "before the Host has heard of it");
            Fight(0.5);
            Assert.Less(Life(1).Health, Life(1).Most);
            Assert.AreEqual(0, reed.Guest.LitDrops);
            Blow? seen = null;
            wick.Guest.WeaponUsed += blow => seen = blow;
            Toss(reed, 15);
            Fight(0.5);
            Assert.AreEqual(10, seen?.Aims.Count, "nor has the Host any left");
        }

        [Test]
        public void LitDropsOnTheirWayDoNotComeBackAfterTheHit()
        {
            ARoomToSwingIn();
            Pc reed = Joined(1, character: Armed(ItemKind.TenDrops));
            reed.Guest.ReadyDrops(true, reed.Body);
            HurtBy strike = Strike(reed, Dummy(162));
            Holds(reed, OnHook);
            for (double end = now + 3; reed.Guest.LitDrops < 2 && now < end;)
                PlayATick();
            Assert.AreEqual(2, reed.Guest.LitDrops);
            // The third is lit there and on its way here.
            Play(0.26);
            Assert.AreEqual(2, reed.Guest.LitDrops);
            reed.Guest.BeHit(strike, now, reed.Body);
            for (double end = now + 0.12; now < end;)
            {
                PlayATick();
                Assert.AreEqual(0, reed.Guest.LitDrops);
            }
        }

        [Test]
        public void LitDropsComeBackIfTheHostKnowsOfNoHit()
        {
            (Pc reed, _) = HangsWithDrops();
            Fight(3);
            reed.Guest.LetGo(reed.Body);
            Fight(0.5);
            Assert.AreEqual(5, reed.Guest.LitDrops);
            reed.Guest.BeHit(HurtBy.Cactus(new Spot(164, Ground)), now, reed.Body);
            Assert.AreEqual(0, reed.Guest.LitDrops);
            Fight(0.5);
            Assert.AreEqual(Life(1).Most, Life(1).Health);
            Assert.AreEqual(5, reed.Guest.LitDrops);
        }

        [Test]
        public void LitDropsBeginAFreshIntervalWithEveryThrow()
        {
            ARoomToSwingIn();
            Pc reed = JoinedHere(1, 160.5f, Armed(ItemKind.TenDrops));
            reed.Guest.ReadyDrops(true, reed.Body);
            host.Tick(now = 1);
            reed.Guest.Hold(OnHook, reed.Body);
            host.Tick(now = 1.30);
            Assert.AreEqual(1, reed.Guest.LitDrops);
            host.Tick(now = 1.45);
            Toss(reed, 11);
            Assert.AreEqual(0, reed.Guest.LitDrops);
            host.Tick(now = 1.62);
            Assert.AreEqual(0, reed.Guest.LitDrops, "0.3 s after the last one");
            host.Tick(now = 1.74);
            Assert.AreEqual(0, reed.Guest.LitDrops);
            host.Tick(now = 1.76);
            Assert.AreEqual(1, reed.Guest.LitDrops);
        }
    }
}
