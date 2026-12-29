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

        private Blow Kicks(Pc pc, float dirX = 1f, float dirY = 0, bool facesLeft = false, params HitTarget[] at)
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
            if (isADoor)
                objects.Put(new WorldObject(ObjectKind.Door, spot));
            else
                Wall(161);
            Pc reed = Kicker(false);
            int mob = Dummy(162.8f), bigger = Mobs.Add(new MobState(MobKind.Trundler, 162.8f, Ground + 0.6f, true).With(60_000));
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

        [TestCase(162.2f, 0)]
        [TestCase(162.19f, 1)]
        public void EvenAShortJellyPushSetsTheClockForTheBoot(float x, int moved)
        {
            Wall(163, Ground + 1);
            Pc wick = Kicker(true, 160.5f, ItemKind.StayThere);
            // Its middle is under the wall, so that this does not hold it.
            int mob = Dummy(x);
            Fight(0.1);
            Shoot(wick, mob);
            Assert.AreNotEqual(MobAct.OnWall, Mobs[mob].Act);
            Assert.AreEqual(moved, pushes.Count);
            if (moved == 1)
                Assert.AreEqual(0.01f, pushes.Single().Push.ToX - x, 0.0001f);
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

        [TestCase(1, 0)]
        [TestCase(0, 1)]
        public void OnlyTheRealBootHitSendsARestingBallOn(int piece, int flight)
        {
            Pc wick = Kicker(true, 160.5f, ItemKind.SnowRoller);
            Fight(0.1);
            Swing(wick, ItemKind.SnowRoller);
            Fight(2.1);
            MoveKicker(wick, 175.4f);
            Fight(0.1);
            HitTarget ball = HitTarget.Roller(host.Rollers.Single().Number);
            var answers = AnswersOf(wick);
            Blow kick = Kicks(wick);
            wick.Guest.Hit(new WeaponHit(wick.Player, kick.Use, ball, now, piece, flight), now, wick.Body);
            wick.Guest.SendHits(now, wick.Body);
            Assert.AreEqual(HitRefusal.UnknownUse, answers.Single().Answer.Refusal);
            Assert.AreEqual(0, host.Rollers.Single().Run);
            Hit(wick, kick, ball);
            wick.Guest.SendHits(now, wick.Body);
            Assert.AreEqual(HitRefusal.None, answers.Last().Answer.Refusal);
            Assert.AreEqual(1, host.Rollers.Single().Run);
        }

        [Test]
        public void TwoBootsCannotRestartABlockedBallTwiceAtTheSameInstant()
        {
            Pc wick = Kicker(true, 160.5f, ItemKind.SnowRoller), reed = JoinedHere(2, 175.5f, Armed(Boot));
            Fight(0.1);
            Swing(wick, ItemKind.SnowRoller);
            Fight(2.1);
            Wall(178);
            MoveKicker(wick, 175.4f);
            HitTarget ball = HitTarget.Roller(host.Rollers.Single().Number);
            Kicks(wick, 1, 0, false, ball);
            Fight(0.5);
            RollerBall resting = host.Rollers.Single();
            Assert.AreEqual(1, resting.Run);
            Assert.AreEqual(177.25, resting.PlaceAt(now).X, 0.001);

            var first = AnswersOf(wick);
            var second = AnswersOf(reed);
            Kicks(wick, 1, 0, false, ball);
            Assert.AreEqual(HitRefusal.None, first.Single().Answer.Refusal);
            RollerBall stopped = host.Rollers.Single();
            Assert.AreEqual(2, stopped.Run);
            Assert.AreEqual(now, stopped.Lies);
            Blow later = Kicks(reed, 1, 0, false, ball);
            Assert.AreEqual(HitRefusal.NothingThere, second.Single().Answer.Refusal);
            Assert.AreSame(stopped, host.Rollers.Single());

            // A moment later the same kick can still send it on.
            TickAt(now + Tick);
            Hit(reed, later, ball);
            Assert.AreEqual(HitRefusal.None, second.Last().Answer.Refusal);
            Assert.AreEqual(3, host.Rollers.Single().Run);
        }

        // ---- The shadow and the boot that falls

        private const byte AboutBoots = 145;

        // The clock of a World that has been open for so long.
        private void ClockFrom(double start)
        {
            now = start;
            host.Tick(now);
        }

        private static float MiddleOfBoot(BootShadow? shadow) => (shadow.Value.Left + shadow.Value.Right) / 2;

        private int ToldOfBoots(Pc pc) => pc.ToGuest.Sent.Count(message => message[0] == AboutBoots);

        private void MoveKicker(Pc pc, float x)
        {
            pc.Body = new Body(x, pc.Body.Y, 0.8f, 0.8f);
            host.See(pc.Player, pc.Body);
        }

        [Test]
        public void EveryKickOfTheBootCountsAndTheNinthStillMovesItsShadow([Values] bool isTheHosts, [Values(0, 1000)] double start)
        {
            ClockFrom(start);
            Pc reed = Kicker(isTheHosts), friend = Joined(2, 158.5f);
            Fight(0.5);
            int me = reed.Player;
            Blow last = default;
            for (int kick = 1; kick <= 9; kick++)
            {
                if (kick == 9)
                    MoveKicker(reed, 165.5f);
                last = Kicks(reed, kick == 8 ? -1f : 1f);
                BootShadow own = reed.Guest.BootsOf(me, now).Waiting.Value;
                Assert.AreEqual((last.Use, Math.Min(kick, 8)), (own.Use, own.Count), "at once on their own PC");
                Fight(0.34);
                BootShadow waits = host.BootsOf(me).Waiting.Value;
                Assert.AreEqual((last.Use, Math.Min(kick, 8)), (waits.Use, waits.Count));
                Assert.AreEqual(kick == 8 ? 159.1f : kick == 9 ? 166.9f : 161.9f, MiddleOfBoot(waits), 1e-3);
                Assert.AreEqual((Ground + 4f, (float)Ground), (waits.Top, waits.Landing));
                foreach (Pc pc in pcs)
                    Assert.AreEqual(host.BootsOf(me), pc.Guest.BootsOf(me, now), $"player {pc.Player}");
            }
            var fell = new HashSet<(int, int, double)>();
            var seenBy = new HashSet<Pc>();
            void Saw(Pc pc, BootShadow? falls)
            {
                if (falls is BootShadow boot)
                {
                    Assert.AreEqual(166.9f, MiddleOfBoot(boot), 0.001, pc == null ? "Host" : $"player {pc.Player}");
                    seenBy.Add(pc);
                    fell.Add((boot.Use, boot.Count, Math.Round(boot.Leaves, 6)));
                }
            }
            Fight(0.8, () =>
            {
                Saw(null, host.BootsOf(me).Falling);
                foreach (Pc pc in pcs)
                    Saw(pc, pc.Guest.BootsOf(me, now).Falling);
            });
            CollectionAssert.AreEquivalent(pcs.Append((Pc)null), seenBy);
            Assert.AreEqual((last.Use, 8), (fell.Single().Item1, fell.Single().Item2));
            Assert.IsTrue(host.BootsOf(me).AreNone);
            Assert.IsTrue(pcs.All(pc => pc.Guest.BootsOf(me, now - 0.7).AreNone), "and all have heard so");
            Assert.AreEqual(9 + 2, ToldOfBoots(friend), "each kick, the start of the fall and its end");
        }

        [Test]
        public void TheBootWaits600MillisecondsAndTheNextKickStartsAnew([Values(0, 1000)] double start)
        {
            ClockFrom(start);
            Pc wick = Kicker(true), friend = JoinedHere(2, 158.5f, Armed());
            TickAt(start + 1);
            Blow first = Kicks(wick);
            TickAt(start + 1.599);
            Blow second = Kicks(wick);
            Boots all = host.BootsOf(9);
            Assert.AreEqual((second.Use, second.Use, 2, true), (all.LastUse, all.Waiting.Value.Use, all.Waiting.Value.Count, all.Falling == null));
            Assert.AreEqual(now + 0.6, all.Waiting.Value.Leaves, 1e-9);
            double leaves = start + 1.599 + 0.6;
            TickAt(leaves);
            MoveKicker(wick, 170.5f);
            Blow third = Kicks(wick);
            all = host.BootsOf(9);
            Assert.AreEqual((third.Use, 1), (all.Waiting.Value.Use, all.Waiting.Value.Count));
            Assert.AreEqual((second.Use, 2), (all.Falling.Value.Use, all.Falling.Value.Count));
            Assert.AreEqual(161.9f, MiddleOfBoot(all.Falling), 1e-3);
            Assert.AreEqual(171.9f, MiddleOfBoot(all.Waiting), 1e-3);
            Assert.AreEqual(all, wick.Guest.BootsOf(9, now));
            TickAt(leaves + 0.199);
            Assert.AreEqual(all, friend.Guest.BootsOf(9, now), "both at once");
            TickAt(leaves + 0.2);
            Assert.AreEqual(all.Waiting, host.BootsOf(9).Waiting);
            Assert.IsNull(host.BootsOf(9).Falling);
            Assert.AreNotEqual(first.Use, second.Use);
        }

        [Test]
        public void OnlyTheHostsClockCountsForTheBoot()
        {
            Pc wick = Kicker(true), reed = Kicker(false, 163.5f);
            TickAt(now + 1);
            double from = now;
            Kicks(wick);
            TickAt(from + 0.5);
            wick.Guest.Use(new Blow(9, ++lastUse, Boot, Boot, wick.Body.X, wick.Body.Y, 1, 0, from), wick.Body);
            Assert.AreEqual(2, host.BootsOf(9).Waiting.Value.Count);
            Assert.AreEqual(from + 1.1, host.BootsOf(9).Waiting.Value.Leaves, 1e-9);

            // Two that arrive together.
            Fight(1);
            reed.ToHost.StandStillUntil(now + 0.45);
            Kicks(reed);
            Fight(0.34);
            Kicks(reed);
            Assert.IsTrue(host.BootsOf(1).AreNone);
            double arrived = 0;
            Fight(0.3, () => arrived = arrived == 0 && !host.BootsOf(1).AreNone ? now : arrived);
            Assert.AreEqual(2, host.BootsOf(1).Waiting.Value.Count);
            Assert.AreEqual(arrived + 0.6, host.BootsOf(1).Waiting.Value.Leaves, Tick + 1e-6);
        }

        [Test]
        public void ARefusedKickAndAHitDoNothingForTheBootsShadow()
        {
            Pc reed = Kicker(false), friend = Joined(2, 158.5f, Armed());
            int mob = Dummy(162), other = Dummy(162.2f);
            Fight(0.5);
            var refused = RefusedOf(reed);
            // Whatever it says of its strength.
            var first = new Blow(1, ++lastUse, Boot, Boot, reed.Body.X, reed.Body.Y, 1, 0, now, strength: 8);
            reed.Guest.Use(first, reed.Body);
            Hit(reed, first, HitTarget.Mob(mob));
            Hit(reed, first, HitTarget.Mob(other));
            Fight(0.2);
            Assert.AreEqual((1, 60_000 - 10), (host.BootsOf(1).Waiting.Value.Count, Mobs[mob].Health));
            Blow second = Kicks(reed);
            Fight(0.1);
            Boots before = host.BootsOf(1);
            Assert.AreEqual(2, before.Waiting.Value.Count);
            // The same again, and one from somewhere else.
            reed.Guest.Use(second, reed.Body);
            var far = new Blow(1, ++lastUse, Boot, Boot, reed.Body.X + 20, reed.Body.Y, 1, 0, now);
            reed.Guest.Use(far, reed.Body);
            Assert.AreEqual(far.Use, reed.Guest.BootsOf(1, now).Waiting.Value.Use);
            Fight(0.3);
            CollectionAssert.AreEqual(new[] { (second.Use, HitRefusal.UnknownUse), (far.Use, HitRefusal.TooFar) }, refused.Select(one => (one.Item2, one.Item3)));
            Assert.AreEqual(before, host.BootsOf(1));
            foreach (Pc pc in pcs)
                Assert.AreEqual(before, pc.Guest.BootsOf(1, now), $"player {pc.Player}: neither accepted kick is gone");

            // Nobody casts one without the Boot in the bag, or with another weapon.
            friend.Guest.Use(new Blow(2, ++lastUse, Boot, Boot, friend.Body.X, friend.Body.Y, 1, 0, now), friend.Body);
            Fight(0.3);
            Swing(friend);
            Fight(0.3);
            Assert.IsTrue(host.BootsOf(2).AreNone);
            Assert.IsTrue(friend.Guest.BootsOf(2, now).AreNone);
        }

        [Test]
        public void ARefusedKickTakesOnlyItsOwnGuessOfTheBootAway()
        {
            Pc reed = Kicker(false);
            Fight(0.5);
            var refused = RefusedOf(reed);
            var far = new Blow(1, ++lastUse, Boot, Boot, reed.Body.X + 20, reed.Body.Y, 1, 0, now);
            reed.Guest.Use(far, reed.Body);
            Fight(0.04);
            Blow good = Kicks(reed);
            var seen = new List<(int, int)>();
            Fight(0.4, () => seen.Add((reed.Guest.BootsOf(1, now).Waiting.Value.Use, reed.Guest.BootsOf(1, now).Waiting.Value.Count)));
            CollectionAssert.AreEqual(new[] { (good.Use, 2), (good.Use, 1) }, seen.Distinct());
            Assert.AreEqual(far.Use, refused.Single().Item2);
        }

        [Test]
        public void ABootFallsAtItsOwnTimeHoweverLateTheHostLooks()
        {
            Pc wick = Kicker(true), friend = JoinedHere(2, 158.5f, Armed());
            TickAt(1);
            Kicks(wick);
            TickAt(1.1);
            Assert.IsNotNull(friend.Guest.BootsOf(9, now).Waiting);
            TickAt(1.85);
            Assert.IsTrue(host.BootsOf(9).AreNone);
            Assert.IsTrue(friend.Guest.BootsOf(9, 1.2).AreNone, "and that is told");
            Kicks(wick);
            TickAt(1.85 + 0.7);
            BootShadow falls = host.BootsOf(9).Falling.Value;
            Assert.AreEqual(1.85 + 0.6, falls.Leaves, 1e-9);
            Assert.AreEqual(Ground + 2, falls.HeightAt(now), 1e-3);
            // Also where nothing more is heard.
            Boots seen = friend.Guest.BootsOf(9, now);
            Assert.AreEqual(falls, seen.Falling);
            Assert.IsTrue(friend.Guest.BootsOf(9, 1.85 + 0.8).AreNone);
        }

        [Test]
        public void AKickWithoutRoomForTheBootIsGoneAndANewerOneStays()
        {
            Pc reed = Kicker(false), friend = Joined(2, 158.5f);
            Fight(0.5);
            // Only the Host knows of it yet.
            truth[new Spot(160, Ground)] = new Block(BlockKind.Stone);
            Blow first = Kicks(reed);
            Fight(0.04);
            MoveKicker(reed, 163.5f);
            Blow second = Kicks(reed);
            var seen = new List<(int, int)> { (reed.Guest.BootsOf(1, now).Waiting.Value.Use, reed.Guest.BootsOf(1, now).Waiting.Value.Count) };
            Fight(0.4, () => seen.Add((reed.Guest.BootsOf(1, now).Waiting.Value.Use, reed.Guest.BootsOf(1, now).Waiting.Value.Count)));
            CollectionAssert.AreEqual(new[] { (second.Use, 2), (second.Use, 1) }, seen.Distinct());
            // The empty one names the kick that it is about.
            byte[] empty = friend.ToGuest.Sent.First(message => message[0] == AboutBoots);
            Assert.AreEqual((10, 1, first.Use, 0), (empty.Length, BitConverter.ToInt32(empty, 1), BitConverter.ToInt32(empty, 5), empty[9]));
            Fight(1);

            MoveKicker(reed, 160.5f);
            Kicks(reed);
            Assert.IsNotNull(reed.Guest.BootsOf(1, now).Waiting);
            Fight(0.3);
            Assert.IsNull(reed.Guest.BootsOf(1, now).Waiting, "long before its time");
        }

        [Test]
        public void WhoComesInSeesTheBootThatFallsAndTheShadowOfTheNext()
        {
            Pc wick = Kicker(true);
            TickAt(1);
            Kicks(wick);
            TickAt(1.6);
            Kicks(wick);
            Boots all = host.BootsOf(9);
            Assert.IsTrue(all.Waiting != null && all.Falling != null);
            Assert.AreEqual(all, JoinedHere(2, 158.5f, Armed()).Guest.BootsOf(9, now));
            Pc late = Connect(3, 158.5f);
            late.Guest.Join();
            late.ToHost.Deliver(now + 1);
            Assert.AreEqual(1 + 9 + 2 * 29, late.ToGuest.Sent.Single(message => message[0] == AboutBoots).Length);
            late.ToGuest.Deliver(now + 1);
            Assert.AreEqual(all, late.Guest.BootsOf(9, now));
            CollectionAssert.Contains(late.Guest.Kickers, 9);
        }

        [TestCase("falls", true)]
        [TestCase("leaves", true)]
        [TestCase("the friend leaves", false)]
        [TestCase("walks away", false)]
        [TestCase("takes another weapon", false)]
        [TestCase("has it no more", false)]
        public void WhatEndsABootAndWhatDoesNot(string how, bool ends)
        {
            Pc reed = Kicker(false), friend = Joined(2, 158.5f), wick = JoinedHere(3, 157.5f, Armed());
            Fight(0.5);
            Kicks(reed);
            Fight(0.25);
            Assert.IsTrue(pcs.All(pc => pc.Guest.BootsOf(1, now).Waiting != null && host.BootsOf(1).Waiting != null));
            switch (how)
            {
                case "falls":
                    host.Hurt(1, 200, HurtFrom.Boss);
                    break;
                case "leaves":
                    Leave(reed);
                    break;
                case "the friend leaves":
                    Leave(friend);
                    break;
                case "walks away":
                    MoveKicker(reed, 175);
                    break;
                case "takes another weapon":
                    Swing(reed);
                    break;
                case "has it no more":
                    Bag bag = HostsBag(reed);
                    int place = Enumerable.Range(0, Bag.Places).First(one => bag[one].Kind == Boot);
                    Assert.IsTrue(bag.Use(place, bag[place].Thing));
                    break;
            }
            Fight(0.3);
            Assert.AreEqual(ends, host.BootsOf(1).AreNone);
            foreach (Pc pc in pcs)
                Assert.AreEqual(ends, pc.Guest.BootsOf(1, now - 0.1).AreNone, $"player {pc.Player}");
            bool fell = false;
            Fight(0.5, () => fell |= host.BootsOf(1).Falling != null && wick.Guest.BootsOf(1, now).Falling != null);
            Assert.AreEqual(!ends, fell);
            if (how != "leaves")
                return;
            Pc next = Joined(1, 160.5f, Armed(Boot));
            Assert.IsTrue(pcs.All(pc => pc.Guest.BootsOf(1, now).AreNone));
            Kicks(next);
            Fight(0.3);
            Assert.AreEqual(1, friend.Guest.BootsOf(1, now).Waiting.Value.Count);
        }

        [Test]
        public void TheBootsShadowGoesByTheBlocksUntilItFalls()
        {
            Pc wick = Kicker(true), friend = JoinedHere(2, 158.5f, Armed());
            TickAt(1);
            // From 160.9 to 162.9.
            Kicks(wick);
            truth[new Spot(162, Ground)] = new Block(BlockKind.Stone);
            TickAt(1.1);
            Assert.AreEqual(162, host.BootsOf(9).Waiting.Value.Right, 0.003);
            Assert.AreEqual(host.BootsOf(9), friend.Guest.BootsOf(9, now));
            truth[new Spot(162, Ground)] = default;
            objects.Put(new WorldObject(ObjectKind.Door, new Spot(162, Ground)));
            truth[new Spot(161, Ground + 2)] = new Block(BlockKind.Stone);
            // As it leaves, too.
            TickAt(1.6);
            BootShadow falls = host.BootsOf(9).Falling.Value;
            Assert.AreEqual(162, falls.Right, 0.003);
            Assert.AreEqual(Ground + 2, falls.Top, 0.003);
            truth[new Spot(161, Ground + 2)] = default;
            truth[new Spot(161, Ground - 1)] = default;
            TickAt(1.7);
            Assert.AreEqual(falls, host.BootsOf(9).Falling, "it gets no longer on its way");

            truth[new Spot(161, Ground - 1)] = new Block(BlockKind.Stone);
            TickAt(2);
            Blow kick = Kicks(wick);
            TickAt(2.1);
            Assert.IsNotNull(friend.Guest.BootsOf(9, now).Waiting);
            // Over its toe.
            truth[new Spot(161, Ground)] = new Block(BlockKind.Stone);
            TickAt(2.2);
            Assert.AreEqual((true, kick.Use), (host.BootsOf(9).AreNone, kick.Use));
            Assert.AreEqual((true, true), (friend.Guest.BootsOf(9, now).AreNone, wick.Guest.BootsOf(9, now).AreNone));
            truth[new Spot(161, Ground)] = default;
            TickAt(2.3);
            Assert.IsTrue(host.BootsOf(9).AreNone, "it does not come back");
        }

        [Test]
        public void NobodyBelievesABootThatCannotBe()
        {
            Pc wick = Kicker(true), friend = Joined(2, 158.5f);
            Fight(0.1);
            Kicks(wick);
            Fight(0.2);
            byte[] good = friend.ToGuest.Sent.Last(message => message[0] == AboutBoots);
            Assert.AreEqual(1 + 9 + 29, good.Length);
            Boots seen = friend.Guest.BootsOf(9, now);
            void Says(int at, byte[] what, bool isGood = false)
            {
                byte[] message = (byte[])good.Clone();
                // Of somebody else, so that the one that is there would change.
                BitConverter.GetBytes(77).CopyTo(message, 5);
                what.CopyTo(message, at);
                friend.Guest.Hear(message);
                Assert.AreEqual(isGood ? 77 : seen.LastUse, friend.Guest.BootsOf(9, now).LastUse, $"{at}");
            }
            byte[] Number(float number) => BitConverter.GetBytes(number);
            // Behind whose, the last kick and which: the use, how many, left, right, top, landing, when.
            Says(9, new byte[] { 4 });
            Says(9, new byte[] { 3 });
            Says(9, new byte[] { 0 });
            // Narrow enough for no kick at all.
            Says(14, new byte[] { 0 }.Concat(Number(160.9f)).Concat(Number(162)).ToArray());
            Says(14, new byte[] { 9 });
            foreach (int edge in new[] { 15, 19, 23, 27 })
                Says(edge, Number(float.NaN));
            Says(15, Number(163));
            Says(19, Number(160));
            Says(19, Number(163.2f));
            Says(23, Number(Ground - 1));
            Says(23, Number(Ground + 4.2f));
            Says(31, BitConverter.GetBytes(double.PositiveInfinity));
            Says(14, new byte[] { 8 }, isGood: true);
        }

        [Test]
        public void TheBootComesBackFromTheFileWithoutItsWaitingShadow()
        {
            Pc wick = Kicker(true);
            TickAt(1);
            Kicks(wick);
            TickAt(1.1);
            Assert.IsNotNull(host.BootsOf(wick.Player).Waiting);
            var saves = new Saves(new PretendDisk());
            saves.Save(wick.Character, harbour, ThatEvening);
            saves.Close(wick.Character);
            saves.Close(harbour);

            SavedWorld opened = saves.OpenWorld(harbour.Id).It;
            SavedCharacter back = saves.OpenCharacter(wick.Character.Id).It;
            host = new WorldHost(opened);
            pcs.Clear();
            Pc again = JoinedHere(wick.Player, 160.5f, back);
            Assert.AreEqual(1, back.Bag.CountOf(Boot));
            Assert.IsTrue(host.BootsOf(again.Player).AreNone);
            Assert.IsEmpty(again.Guest.Kickers);
            int mob = Dummy(BootToe);
            TickAt(1.85);
            Assert.AreEqual(60_000, Mobs[mob].Health);
            Kicks(again);
            Assert.AreEqual(1, host.BootsOf(again.Player).Waiting.Value.Count);
        }

        [Test]
        public void ARefusedThirdKickLeavesBothPlayersBootsAtTheirOwnSizes()
        {
            Pc reed = Kicker(false), wick = JoinedHere(9, 160.5f, Armed(Boot));
            int mob = Dummy(BootToe);
            Kicks(reed);
            Fight(0.34);
            Kicks(reed);
            Kicks(wick);
            Fight(0.22);
            Boots two = host.BootsOf(reed.Player), one = host.BootsOf(wick.Player);
            Assert.AreEqual((2, 1), (two.Waiting.Value.Count, one.Waiting.Value.Count));
            foreach (BootShadow shadow in new[] { two.Waiting.Value, one.Waiting.Value })
                Assert.AreEqual(OtherBoot.WidthOf(shadow.Count), shadow.Right - shadow.Left, 0.001);

            void BothStillThere()
            {
                Assert.AreEqual(two, host.BootsOf(reed.Player));
                Assert.AreEqual(one, host.BootsOf(wick.Player));
                foreach (Pc pc in pcs)
                {
                    Assert.AreEqual(two, pc.Guest.BootsOf(reed.Player, now));
                    Assert.AreEqual(one, pc.Guest.BootsOf(wick.Player, now));
                }
            }

            BothStillThere();
            var refused = RefusedOf(reed);
            reed.ToGuest.StandStillUntil(now + 0.16);
            var third = new Blow(reed.Player, ++lastUse, Boot, Boot, reed.Body.X + 20, reed.Body.Y, 1, 0, now);
            reed.Guest.Use(third, reed.Body);
            Fight(0.1);
            Assert.IsEmpty(refused);
            Assert.AreEqual(3, reed.Guest.BootsOf(reed.Player, now).Waiting.Value.Count);
            Assert.AreEqual(one, reed.Guest.BootsOf(wick.Player, now));
            Fight(0.15);
            Assert.AreEqual((WeaponAsk.Use, third.Use, HitRefusal.TooFar), refused.Single());
            BothStillThere();
            Fight(0.6);
            Assert.AreEqual(60_000 - 32 - 16, Mobs[mob].Health);
        }

        [Test]
        public void TheBootFinishesWhatAColdNoseHoldsWithoutPushingIt()
        {
            KeeperOfNose();
            Pc wick = JoinedHere(2, 160.5f, Armed(Boot));
            int mob = SnipperForNose();
            PlayUntil(() => Nose.Mood == HelperMood.Holds, 4);
            Assert.AreEqual(9, Mobs[mob].Health);
            int pushed = 0;
            host.MobPushed += (_, _) => pushed++;
            Kicks(wick, mob);
            Assert.IsFalse(Mobs.Has(mob));
            Assert.IsNull(host.TakerOf(mob));
            Fight(0.1);
            Assert.AreNotEqual(HelperMood.Holds, Nose.Mood);
            Assert.AreEqual(0, pushed);
        }

        [Test]
        public void TheBootAndItsSoleLeaveTheFriendGoingHomeAlone()
        {
            LampAt(170);
            Pc wick = Kicker(true), reed = JoinedHere(2, BootToe, Armed(Boot));
            Assert.AreEqual(HealUse.Begin, HomeKey(reed));
            SendHeld(reed);
            Kicks(wick);
            Fight(0.9);
            Assert.AreEqual(100, Life(reed.Player).Health);
            Fight(2.3);
            Assert.AreEqual(HomeResult.Arrived, reed.Guest.HomeAnswer);
            AssertAt(171.5f, reed.Body);
        }

        [Test]
        public void KickingCancelsTheKickersOwnTripHome()
        {
            LampAt(170);
            Pc wick = Kicker(true);
            Assert.AreEqual(HealUse.Begin, HomeKey(wick));
            SendHeld(wick);
            Kicks(wick);
            Fight(3.2);
            Assert.AreEqual(HomeResult.Cancelled, wick.Guest.HomeAnswer);
            AssertAt(160.5f, wick.Body);
        }

        [Test]
        public void CamelSpitStillSlowsAfterTheLongStingAndTheBootBothHit()
        {
            Pc reed = Spitter(2), wick = Kicker(true, 162.6f);
            Pc friend = JoinedHere(3, 160.5f, Armed(ItemKind.LongSting));
            int mob = Dummy(164);
            HitTarget target = HitTarget.Mob(mob);
            Fight(0.1);
            SpitAt(reed, target);
            double until = Mobs[mob].Lasting.SlowedUntil;
            Assert.Greater(until, now);
            int health = Mobs[mob].Health;
            Blow sting = Swing(friend, ItemKind.LongSting);
            Fight(0.08);
            Hit(friend, sting, target);
            Assert.AreEqual(health - 15, Mobs[mob].Health);
            Kicks(wick, mob);
            Assert.AreEqual(health - 25, Mobs[mob].Health);
            Fight(0.85);
            Assert.AreEqual(health - 41, Mobs[mob].Health);
            Assert.AreEqual(until, Mobs[mob].Lasting.SlowedUntil);
        }

        [Test]
        public void TheBootHurtsAMisledMobWithoutChangingItsWarnedStrike()
        {
            Pc wick = Kicker(true);
            int mob = Dummy(162);
            Fight(0.1);
            Assert.IsTrue(host.Mislead(mob, new Body(161, Ground + 1, 1, 1), 2, 8));
            Mobs.Set(mob, Mobs[mob].Doing(MobAct.Warns, now, 166, Ground));
            MobState warned = Mobs[mob];
            Assert.AreEqual((161f, Ground + 1f), (warned.AimX, warned.AimY));

            Kicks(wick, mob);
            MobState hurt = Mobs[mob];
            Assert.AreEqual(warned.Health - 10, hurt.Health);
            Assert.IsEmpty(pushes);
            Assert.AreEqual((MobAct.Warns, warned.Since, warned.AimX, warned.AimY), (hurt.Act, hurt.Since, hurt.AimX, hurt.AimY));

            // The decoy expires before the strike. The direction shown in the warning still stands.
            MobState strike = hurt.Doing(MobAct.Strikes, now + 2.5, 166, Ground);
            Assert.AreEqual((warned.AimX, warned.AimY), (strike.AimX, strike.AimY));
            Assert.IsFalse(strike.FacesRight);
        }

        [Test]
        public void AFullBallKickedByTheBootFollowsTheSandDown()
        {
            for (int x = 191; x <= 193; x++)
                truth[new Spot(x, Ground - 1)] = new Block(BlockKind.Sand);
            Pc wick = Kicker(true, 160.5f, ItemKind.SnowRoller);
            Fight(0.1);
            Swing(wick, ItemKind.SnowRoller);
            Fight(2.1);
            MoveKicker(wick, 175.4f);
            Kicks(wick, 1, 0, false, HitTarget.Roller(host.Rollers.Single().Number));
            RollerBall kicked = host.Rollers.Single();
            Assert.AreEqual(1, kicked.Run);
            Assert.AreEqual(Ground, kicked.PlaceAt(kicked.Lies).Feet);
            for (int x = 191; x <= 193; x++)
                Undercut(x, Ground - 2);
            Fight(2.5);
            RollerBall down = host.Rollers.Single();
            Assert.AreEqual(BlockKind.Sand, truth[new Spot(192, Ground - 2)].Kind);
            Assert.AreEqual((1, 192.5f, Ground - 1f), (down.Run, down.PlaceAt(now).X, down.PlaceAt(now).Feet));
            AssertTheSameRollers(wick);
        }

        [TestCase(2, -1)]
        [TestCase(2, 1)]
        [TestCase(3, 1)]
        public void TheBootBatsAFriendsStoneWithoutPayingOrMarkingForLongSting(int throwUse, int aim)
            => BatWhileUsing(ItemKind.LongSting, throwUse, aim);

        [TestCase(ItemKind.PondOnAStick)]
        [TestCase(ItemKind.StayThere)]
        [TestCase(ItemKind.UnderGlass)]
        [TestCase(ItemKind.PocketCandle)]
        public void TheBootBatsAFriendsStoneWithoutBorrowingTheNextWeaponsEffect(ItemKind weapon)
            => BatWhileUsing(weapon, weapon == ItemKind.PondOnAStick ? 3 : 2, 1);

        private void BatWhileUsing(ItemKind weapon, int throwUse, int aim)
        {
            Pc wick = Kicker(true, 160.5f, weapon);
            Pc reed = JoinedHere(2, 160.5f, Armed(ItemKind.NineSkips));
            int first = Dummy(162), tip = Dummy(166);
            var refused = RefusedOf(wick);
            lastUse = 0;
            int strength = 1;
            if (weapon == ItemKind.PondOnAStick)
            {
                var silt = new Spot(159, Ground);
                truth[silt] = new Block(BlockKind.Silt);
                Takes(wick, SwingPond(wick, 1, -1), silt);
                strength = PondShape.StrengthOf(PondHead.Sticky);
            }
            double at = now + 2;
            TickAt(at);
            // Use numbers are local to each player. Reed's throw can share a number with Wick's next weapon.
            var thrown = new Blow(reed.Player, throwUse, ItemKind.NineSkips, ItemKind.NineSkips, reed.Body.X, reed.Body.Y, 1, 0, now);
            reed.Guest.Use(thrown, reed.Body);
            Blow kick = Kicks(wick);
            wick.Guest.Bat(kick.Use, reed.Player, throwUse, 0,
                new StoneBat(wick.Player, thrown.X, thrown.Y, 1, 0, false, now + SkipStone.Held, 0), wick.Body);
            var answers = AnswersOf(wick);
            void StoneHits(int id) => wick.Guest.Hit(new WeaponHit(reed.Player, throwUse, HitTarget.Mob(id), now, flight: 1), now, wick.Body);
            TickAt(at + 0.16);
            StoneHits(first);
            Assert.AreEqual(1, answers.Single().Answer.Light);
            TickAt(at + 0.26);
            if (weapon == ItemKind.PocketCandle)
                host.GiveLight(wick.Player, 3);
            Blow next = weapon == ItemKind.PocketCandle ? ThrowsLight(wick, weapon) : Swing(wick, weapon, strength, aim);
            Assert.AreEqual(weapon == ItemKind.PondOnAStick ? 3 : 2, next.Use);
            TickAt(at + 0.30);
            StoneHits(tip);
            TickAt(at + 0.4);
            Assert.IsEmpty(refused);
            CollectionAssert.AreEqual(new[] { HitRefusal.None, HitRefusal.None }, Whys(answers));
            Assert.Less(Mobs[tip].Health, 60000);
            Assert.IsFalse(Mobs[tip].IsStuck(now));
            Assert.IsFalse(Mobs[tip].Lasting.Burns(now));
            Assert.IsEmpty(host.Jars);
            Assert.IsEmpty(pushes);
            Assert.IsEmpty(wick.Guest.LineMarks);
            Assert.AreEqual(0, answers.Last().Answer.Light);
        }

        [TestCase(7.99, false)]
        [TestCase(8, true)]
        public void TheBootLeavesTheThirdSpitsAimAndWaitAlone(double gap, bool again)
        {
            Pc reed = Spitter(1), wick = Kicker(true, 162.6f);
            int mob = Dummy(164);
            SpitOnTheClock(reed, mob, 1);
            SpitOnTheClock(reed, mob, 2);
            SpitOnTheClock(reed, mob, 3);
            int health = Mobs[mob].Health;
            Kicks(wick, mob);
            Assert.AreEqual(health - 10, Mobs[mob].Health);
            MobState hit = Mobs[mob];
            Assert.AreEqual(5, hit.Lasting.MisledUntil);
            Assert.IsTrue(hit.Lasting.IsMisled(4.99));
            Assert.IsFalse(hit.Lasting.IsMisled(5));
            MobState warning = hit.Doing(MobAct.Warns, now, 168, Ground);
            Assert.AreEqual((reed.Body.X, reed.Body.Y), (warning.AimX, warning.AimY));
            SpitOnTheClock(reed, mob, 9);
            SpitOnTheClock(reed, mob, 10);
            SpitOnTheClock(reed, mob, 3 + gap);
            Assert.AreEqual(again, Mobs[mob].Lasting.IsMisled(now));
        }

        [Test]
        public void TheBootPassesARealLongStingTipMarkOnDefeat()
        {
            Pc reed = JoinedHere(1, 160.5f, Armed(StingKey)), wick = Kicker(true, 164.6f);
            int marked = Dummy(166, 20), next = Dummy(168);
            StingAt(reed, marked);
            LineMark mark = reed.Guest.LineMarks.Single();
            Assert.AreEqual(HitTarget.Mob(marked), mark.Target);
            Kicks(wick, marked);
            Assert.IsFalse(Mobs.Has(marked));
            LineMark passed = wick.Guest.LineMarks.Single();
            Assert.AreEqual((mark.Owner, HitTarget.Mob(next), true, mark.Until),
                (passed.Owner, passed.Target, passed.Passed, passed.Until));
        }

        [TestCase(true)]
        [TestCase(false)]
        public void PegTakesTheDoorDownBeforeOrAfterTheBootLeaves(bool waiting)
        {
            MoveResidentsIntoTwoRooms();
            Spot door = OnGround(190);
            Pc wick = Kicker(true, 192.5f), friend = JoinedHere(8, 186.5f, With());
            var (x, y) = Peg.FeetAt(now);
            PutPlayerAt(friend, x, y + 1);
            Assert.IsTrue(objects.IsShutDoor(door));
            Kicks(wick, -1f, 0, true);
            BootShadow before = host.BootsOf(wick.Player).Waiting.Value;
            Assert.AreEqual(191, before.Left, 0.003);
            TickAt(before.Leaves + (waiting ? -0.2 : 0.02));
            Assert.AreEqual(Refusal.None, AskQuestSync(friend, QuestWish.Door));
            Assert.IsNull(objects[door]);
            TickAt(before.Leaves + 0.04);
            BootShadow falling = host.BootsOf(wick.Player).Falling.Value;
            Assert.AreEqual(waiting ? 190.1f : 191, falling.Left, 0.003);
            Assert.AreEqual(falling, friend.Guest.BootsOf(wick.Player, now).Falling);
        }
    }
}
