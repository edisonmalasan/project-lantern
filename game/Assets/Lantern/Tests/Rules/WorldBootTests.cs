using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // The Other Boot online: docs/sandbox/ticket-boot.md. What a kick touches is BootTests' matter.
    public sealed partial class WorldMessagesTests
    {
        private const ItemKind Boot = ItemKind.OtherBoot;

        private Pc Kicker(bool isTheHosts, float x = 160.5f, params ItemKind[] also)
        {
            pushes.Clear();
            host.MobPushed += (mob, push) => pushes.Add((mob, push));
            return Attacker(isTheHosts, x, also.Prepend(Boot).ToArray());
        }

        private Blow Kicks(Pc pc, float dirX = 1, float dirY = 0, bool facesLeft = false, params HitTarget[] at)
        {
            var kick = new Blow(pc.Player, ++lastUse, Boot, Boot, pc.Body.X, pc.Body.Y, dirX, dirY, now, facesLeft: facesLeft);
            pc.Guest.Use(kick, pc.Body);
            foreach (HitTarget target in at)
                Hit(pc, kick, target);
            pc.Guest.SendHits(now, pc.Body);
            return kick;
        }

        private Blow Kicks(Pc pc, int mob, float dirX = 1, bool facesLeft = false) => Kicks(pc, dirX, 0, facesLeft, HitTarget.Mob(mob));

        // One step of the Host at exactly this time.
        private void TickAt(double time)
        {
            now = time;
            host.Tick(now);
        }

        [Test]
        public void TheBootHitsAllItTouchesAndPaysOneLight([Values] bool isTheHosts)
        {
            Pc reed = Kicker(isTheHosts), friend = Joined(2, 158.5f);
            int first = Dummy(161.6f), second = Dummy(161.8f);
            Fight(0.5);
            host.GiveLight(reed.Player, -3);
            var answers = AnswersOf(reed);
            var seen = new List<Blow>();
            friend.Guest.WeaponUsed += seen.Add;
            Kicks(reed, 1, 0, false, HitTarget.Mob(first), HitTarget.Mob(second), HitTarget.Mob(first));
            Fight(0.5);
            CollectionAssert.AreEqual(new[] { (HitRefusal.None, 10, 1), (HitRefusal.None, 10, 0), (HitRefusal.AlreadyHit, 0, 0) },
                answers.Select(one => (one.Answer.Refusal, one.Answer.Damage, one.Answer.Light)));
            Assert.AreEqual((60_000 - 10, 60_000 - 10, 1), (Mobs[first].Health, Mobs[second].Health, Life(reed.Player).Light));
            Assert.AreEqual(Boot, seen.Single().Weapon);
            Kicks(reed, first);
            Fight(0.5);
            Assert.AreEqual(2, Life(reed.Player).Light);
        }

        [TestCase(-3, 2.9f)]
        [TestCase(0.2f, -3)]
        [TestCase(4, 4)]
        public void TheBootsSlantingAimGoesTheSameWayOnEveryPc(float dirX, float dirY)
        {
            Pc reed = Kicker(false), friend = Joined(2, 158.5f);
            Fight(0.5);
            var seen = new List<Blow>();
            friend.Guest.WeaponUsed += seen.Add;
            Blow own = Kicks(reed, dirX, dirY);
            Fight(0.5);
            Assert.AreEqual(OtherBoot.Way(own.DirX, own.DirY), (seen.Single().DirX, seen.Single().DirY));
        }

        [Test]
        public void TheHostBelievesNoBootThroughAWallOrAShutDoor([Values] bool isADoor)
        {
            var spot = new Spot(161, Ground);
            Pc reed = Kicker(false);
            int mob = Dummy(162.8f), bigger = Mobs.Add(new MobState(MobKind.Trundler, 162.8f, Ground + 0.6f, true).With(60_000));
            if (isADoor)
                objects.Put(new WorldObject(ObjectKind.Door, spot));
            else
                Wall(161);
            Fight(0.5);
            var answers = AnswersOf(reed);
            Kicks(reed, mob);
            Fight(0.5);
            Assert.AreEqual(HitRefusal.NothingThere, answers.Single().Answer.Refusal);
            Assert.AreEqual(60_000, Mobs[mob].Health);
            if (isADoor)
            {
                Assert.AreEqual(Refusal.None, reed.Guest.UseDoor(spot, true, reed.Body));
                Fight(0.3);
            }
            else
                for (int y = Ground; y < Ground + 10; y++)
                    truth[new Spot(161, y)] = default;
            Kicks(reed, bigger);
            Fight(0.5);
            Assert.AreEqual((HitRefusal.None, 10), (answers.Last().Answer.Refusal, answers.Last().Answer.Damage));
        }

        [TestCase(0, false, 10)]
        [TestCase(11, false, 13)]
        [TestCase(22, false, 15)]
        [TestCase(22, true, 10)]
        public void AThreadGivesItsSpeedToTheBootAndNotAfterLettingGo(float speed, bool letsGo, int damage)
        {
            foreach (bool isTheHosts in new[] { true, false })
            {
                MakeWorld(320);
                ARoomToSwingIn();
                Pc reed = Kicker(isTheHosts);
                int behind = Dummy(159.4f);
                Fight(0.5);
                Assert.AreEqual(Refusal.None, reed.Guest.Hold(OnLampPost, reed.Body));
                Fight(0.3);
                if (letsGo)
                    reed.Guest.LetGo(reed.Body);
                Blow kick = reed.Guest.OnThread(Plain(reed, Boot), speed, 0);
                Assert.AreEqual(letsGo, kick.Thread.IsNothing);
                Assert.AreEqual(!letsGo, OtherBoot.Touches(truth, objects, kick, Mobs[behind].Struck), "all round");
                // Nor does the Host believe a PC that says otherwise.
                reed.Guest.Use(isTheHosts ? Forged(kick, OnLampPost, speed) : kick, reed.Body);
                Hit(reed, kick, HitTarget.Mob(behind));
                Fight(0.5);
                Assert.AreEqual(60_000 - damage, Mobs[behind].Health, $"the Host's own: {isTheHosts}");
            }
        }

        // ---- The push

        [TestCase(161.6f, false, true)]
        [TestCase(159.4f, false, false)]
        [TestCase(160.5f, false, true)]
        [TestCase(160.5f, true, false)]
        public void TheBootPushesASmallMobAQuarterBlockAwayFromTheKicker(float x, bool facesLeft, bool right)
        {
            Pc wick = Kicker(true);
            int mob = Dummy(x);
            Fight(0.1);
            Kicks(wick, mob, x < 160.5f || facesLeft ? -1 : 1, facesLeft);
            MobPush push = pushes.Single().Push;
            Assert.AreEqual((mob, x, right, now), (pushes.Single().Mob, push.FromX, push.Right, push.Since));
            Assert.AreEqual(right ? 0.25f : -0.25f, push.ToX - push.FromX, 1e-4);
        }

        [Test]
        public void AWallShortensTheBootsPushAndOneThatMovesNothingCountsForNothing()
        {
            Wall(163);
            Pc wick = Kicker(true);
            // A Trundler is 1.6 wide.
            int near = Dummy(162.1f), at = Dummy(162.2f);
            Fight(0.1);
            Kicks(wick, 1, 0, false, HitTarget.Mob(near), HitTarget.Mob(at));
            Assert.AreEqual(near, pushes.Single().Mob);
            Assert.AreEqual(0.1f, pushes.Single().Push.ToX - 162.1f, 1e-3);
            // From the other side at once.
            wick.Body = new Body(163.9f, Ground + 0.4f, 0.8f, 0.8f);
            for (int y = Ground; y < Ground + 10; y++)
                truth[new Spot(163, y)] = default;
            host.See(9, wick.Body);
            pushes.Clear();
            Kicks(wick, -1, 0, true, HitTarget.Mob(near), HitTarget.Mob(at));
            Assert.AreEqual((at, false), (pushes.Single().Mob, pushes.Single().Push.Right));
        }

        [Test]
        public void TheBootAndStayThereShareOneClockForAllPlayers([Values] bool bootFirst, [Values] bool byAFriend)
        {
            Pc wick = Kicker(true, 160.5f, ItemKind.StayThere);
            Pc other = byAFriend ? JoinedHere(2, 160.5f, Armed(Boot, ItemKind.StayThere)) : wick;
            int mob = Dummy(162), another = Dummy(162);
            Fight(0.1);
            void Pushes(Pc pc, bool boot, int which)
            {
                if (boot)
                    Kicks(pc, which);
                else
                    Shoot(pc, which);
            }
            double from = now;
            Pushes(wick, bootFirst, mob);
            Assert.AreEqual(1, pushes.Count);
            TickAt(from + 1.999);
            Pushes(other, !bootFirst, mob);
            Assert.AreEqual(1, pushes.Count, "at 1.999 s");
            Pushes(other, !bootFirst, another);
            Assert.AreEqual((2, another), (pushes.Count, pushes.Last().Mob), "each Mob has its own");
            TickAt(from + 2);
            Pushes(wick, !bootFirst, mob);
            Assert.AreEqual((3, mob), (pushes.Count, pushes.Last().Mob), "at 2.000 s");
            Assert.AreEqual(bootFirst ? 2 : 0.25f, pushes.Last().Push.ToX - 162, 1e-4);
        }

        [Test]
        public void AJellyThatPushesNowhereSetsNoClockForTheBoot()
        {
            Wall(163, Ground + 1);
            Pc wick = Kicker(true, 160.5f, ItemKind.StayThere);
            // Its middle is under the wall, so that this does not hold it.
            int mob = Dummy(162.2f);
            Fight(0.1);
            Shoot(wick, mob);
            Assert.AreNotEqual(MobAct.OnWall, Mobs[mob].Act);
            pushes.Clear();
            for (int y = Ground; y < Ground + 10; y++)
                truth[new Spot(163, y)] = default;
            Kicks(wick, mob);
            Assert.AreEqual(1, pushes.Count);
        }

        [TestCase(MobAct.Warns)]
        [TestCase(MobAct.Strikes)]
        [TestCase(MobAct.Slides)]
        [TestCase(MobAct.Spins)]
        [TestCase(MobAct.BuildsUp)]
        public void WhatAMobDoesKeepsTheBootFromPushingItAndSetsNoClock(MobAct act)
        {
            Pc wick = Kicker(true);
            int mob = Dummy(162);
            Fight(0.1);
            Mobs.Set(mob, Mobs[mob].Doing(act, now, 165, Ground));
            int before = Mobs[mob].Health;
            Kicks(wick, mob);
            Assert.Less(Mobs[mob].Health, before);
            Assert.AreEqual((0, act), (pushes.Count, Mobs[mob].Act));
            Mobs.Set(mob, Mobs[mob].Doing(MobAct.Goes, now));
            Kicks(wick, mob);
            Assert.AreEqual(1, pushes.Count, "at once");
        }

        [Test]
        public void TheBootPushesNobodyWhoIsStuckOrInAJarOrOnAWallOrOnABall([Values(0, 1, 2, 3)] int how)
        {
            Pc wick = Kicker(true, 161, ItemKind.UnderGlass, ItemKind.StayThere, ItemKind.PondOnAStick, ItemKind.SnowRoller);
            if (how == 2)
                Wall(164);
            int mob = Dummy(how == 2 ? 163.2f : 162.5f);
            Fight(0.1);
            if (how == 0)
            {
                truth[new Spot(159, Ground)] = new Block(BlockKind.Silt);
                Takes(wick, SwingPond(wick, 1, -1), new Spot(159, Ground));
                Fight(1.1);
                StickTo(wick, HitTarget.Mob(mob));
                Assert.IsTrue(Mobs[mob].IsStuck(now));
            }
            else if (how == 1)
            {
                ThrowsAt(wick, mob);
                Assert.IsTrue(host.IsCaught(mob));
            }
            else if (how == 2)
            {
                Shoot(wick, mob);
                Assert.AreEqual(MobAct.OnWall, Mobs[mob].Act);
            }
            else
            {
                Assert.IsTrue(host.TakeAlong(mob, new Taker(TakerKind.Ball, 9, 1), now + 1));
                Assert.AreEqual(MobAct.Along, Mobs[mob].Act);
            }
            pushes.Clear();
            int before = Mobs[mob].Health;
            Kicks(wick, mob);
            Assert.AreEqual((0, before - 10), (pushes.Count, Mobs[mob].Health));
        }

        [Test]
        public void TheBootMovesNoLargeMobAndNoBossAndABossPaysLight()
        {
            Pc wick = Kicker(true);
            int ram = Ram(162, true);
            HushFights();
            host.SeeBoss(Hush.Number, new Body(162, Ground + 1.5f, 2.4f, 3.2f), null);
            var blows = new List<int>();
            host.BossStruck = (target, player, damage) =>
            {
                blows.Add(damage);
                return damage;
            };
            Fight(0.1);
            host.GiveLight(9, -3);
            Kicks(wick, 1, 0, false, HitTarget.Mob(ram), HitTarget.Boss(Hush.Number));
            Fight(0.1);
            Assert.AreEqual((0, 10, 1), (pushes.Count, blows.Single(), Life(9).Light));
            Fight(0.4);
            Kicks(wick, 1, 0, false, HitTarget.Boss(Hush.Number));
            Fight(0.1);
            Assert.AreEqual((0, 2), (pushes.Count, Life(9).Light));
        }

        [Test]
        public void ABootThatTakesNothingPaysNothingAndTheNextHitOfThatKickDoes()
        {
            Pc wick = Kicker(true);
            HushFights();
            host.SeeBoss(Hush.Number, new Body(162, Ground + 1.5f, 2.4f, 3.2f), null);
            host.BossStruck = (target, player, damage) => 0;
            int mob = Dummy(162);
            Fight(0.1);
            host.GiveLight(9, -3);
            var answers = AnswersOf(wick);
            Kicks(wick, 1, 0, false, HitTarget.Boss(Hush.Number), HitTarget.Mob(mob));
            CollectionAssert.AreEqual(new[] { (HitRefusal.None, 0, 0), (HitRefusal.None, 10, 1) },
                answers.Select(one => (one.Answer.Refusal, one.Answer.Damage, one.Answer.Light)));
            Fight(0.1);
            Assert.AreEqual(1, Life(9).Light);
        }

        [Test]
        public void NoWallHoldsAMobThatOnlyTheBootPushedAndNothingIsStopped()
        {
            Wall(164);
            Pc wick = Kicker(true, 161.5f);
            int hangs = 0;
            host.MobHangs += mob => hangs++;
            int it = Dummy(163);
            Fight(0.1);
            Kicks(wick, it);
            Assert.AreEqual(1, pushes.Count);
            Assert.IsTrue(host.MobStops.MayStop(it, now));
            Fight(0.1, () => Mobs.Set(it, Mobs[it].At(163.2f, Ground + 0.6f, true)));
            Fight(0.6);
            Assert.AreEqual((0, MobAct.Goes), (hangs, Mobs[it].Act));
        }

        [Test]
        public void TheBootPushesANewMobWithAnOldNumberAtOnce()
        {
            Pc wick = Kicker(true);
            int old = Dummy(162);
            Fight(0.1);
            Kicks(wick, old);
            host.MobTakenAway(old);
            typeof(MobsThere).GetField("last", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(Mobs, old - 1);
            Assert.AreEqual(old, Dummy(162));
            Kicks(wick, old);
            Assert.AreEqual(2, pushes.Count);
        }

        [Test]
        public void TheLastBootPushesNobodyAndNoReplacement()
        {
            Pc wick = Kicker(true, 163);
            objects.Put(new WorldObject(ObjectKind.Pot, new Spot(164, Ground)));
            int mob = Dummy(164, 10), end = Mummy(health: 10);
            Fight(0.1);
            Kicks(wick, 1, 0, false, HitTarget.Mob(mob), HitTarget.Mob(end));
            Assert.IsFalse(Mobs.Has(mob));
            Assert.AreEqual(MobAct.WoundPot, Mobs[end].Act);
            Assert.IsEmpty(pushes);
        }

        // ---- What others left

        [Test]
        public void TheBootDrivesInOneSplinter()
        {
            Pc wick = Kicker(true);
            int mob = Dummy(162);
            Fight(0.1);
            for (int i = 0; i < 2; i++)
                host.Weapons.Marks.Plant(HitTarget.Mob(mob), new Splinter(9, ItemKind.Icicle, now, now + 4), Icicle.MostInOne);
            Kicks(wick, mob);
            Assert.AreEqual((60_000 - 26, 1), (Mobs[mob].Health, In(mob).Count));
        }

        [Test]
        public void TheBootSendsABallOnWithoutLightAndNotThroughAWall([Values] bool isBehindAWall)
        {
            Pc wick = Kicker(true, 160.5f, ItemKind.SnowRoller);
            Fight(0.1);
            Swing(wick, ItemKind.SnowRoller);
            Fight(2.1);
            host.GiveLight(9, -3);
            // It lies at 176.5.
            wick.Body = new Body(isBehindAWall ? 173.5f : 175.4f, Ground + 0.4f, 0.8f, 0.8f);
            host.See(9, wick.Body);
            if (isBehindAWall)
                Wall(174);
            Fight(0.1);
            var answers = AnswersOf(wick);
            Kicks(wick, 1, 0, false, HitTarget.Roller(host.Rollers.Single().Number));
            Assert.AreEqual(isBehindAWall ? HitRefusal.NothingThere : HitRefusal.None, answers.Single().Answer.Refusal);
            Assert.AreEqual(isBehindAWall ? 0 : 1, host.Rollers.Single().Run);
            Fight(0.1);
            Assert.AreEqual(0, Life(9).Light);
        }
    }
}
