using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
        private Pc Spitter(int player, float x = 160, bool guest = false)
        {
            SavedCharacter armed = Armed(ItemKind.CamelSpit);
            Pc pc = guest ? Joined(player, x, armed) : JoinedHere(player, x, armed);
            pc.Body = new Body(x, Ground + 1.2f, 0.8f, 0.8f);
            host.See(player, pc.Body);
            return pc;
        }

        // From x 160 the shot reaches a Trundler at x 164 in 0.2 s.
        private Blow SpitAt(Pc pc, HitTarget target, double after = 0.2)
        {
            Blow blow = Swing(pc, ItemKind.CamelSpit);
            Fight(after);
            pc.Guest.Hit(new WeaponHit(pc.Player, blow.Use, target, blow.Time + after), now, pc.Body);
            return blow;
        }

        [Test]
        public void CamelSpitHurtsOnlyTheFirstBodyAndPaysOnce()
        {
            Pc reed = Spitter(9);
            int first = Dummy(164), behind = Dummy(165);
            var answers = AnswersOf(reed);
            Blow blow = SpitAt(reed, HitTarget.Mob(first));
            Assert.AreEqual(60000 - 11, Mobs[first].Health);
            Fight(0.08);
            Hit(reed, blow, HitTarget.Mob(behind));
            Assert.AreEqual(60000, Mobs[behind].Health);
            Assert.AreEqual(1, answers.Sum(one => one.Answer.Light));
        }

        [Test]
        public void CamelSpitRefreshesTheSlowAndALateGuestSeesTheSameEnd()
        {
            Pc reed = Spitter(9);
            Pc friend = Joined(2);
            int mob = Dummy(164);
            Fight(0.1);
            SpitAt(reed, HitTarget.Mob(mob));
            double first = now;
            Fight(0.45);
            Assert.AreEqual(first + 2, friend.Guest.Mobs[mob].Lasting.SlowedUntil, 0.00001);
            SpitAt(reed, HitTarget.Mob(mob));
            double until = now + 2;
            Pc late = JoinedHere(4, 163, With());
            Fight(0.4);
            foreach (Pc pc in new[] { reed, friend, late })
            {
                MobState it = pc.Guest.Mobs[mob];
                Assert.AreEqual(until, it.Lasting.SlowedUntil, 0.00001);
                Assert.AreEqual(it.Line.Speed * 2 / 3, it.TravelSpeed(first + 2), 0.00001);
                Assert.AreEqual(it.Line.Speed, it.TravelSpeed(until));
            }
            Assert.AreEqual(Refusal.None, reed.Guest.Hold(ThreadEnd.OnMob(mob), reed.Body));
            Assert.AreEqual(Mobs[mob].Line.Speed / 3, host.TravelSpeed(mob), 0.00001);
            Assert.IsTrue(host.MobStops.MayStop(mob, now));
        }

        [Test]
        public void CamelSpitCannotNameASecondBodyOrShootThroughADoor()
        {
            Pc reed = Spitter(9);
            int behind = Dummy(165), first = Dummy(164);
            SpitAt(reed, HitTarget.Mob(behind), 0.27);
            Assert.AreEqual(60000, Mobs[behind].Health);
            Fight(0.3);
            objects.Put(new WorldObject(ObjectKind.Door, new Spot(162, Ground)));
            SpitAt(reed, HitTarget.Mob(first));
            Assert.AreEqual(60000, Mobs[first].Health);
            Assert.IsFalse(Mobs[first].Lasting.IsSlowed(now));
        }

        [Test]
        public void CamelSpitIsASparkAndTheIdlePictureChoosesOncePerUse()
        {
            Weapon spit = Weapon.Find(ItemKind.CamelSpit);
            Assert.AreEqual(WeaponClass.Spark, spit.Class);
            Assert.AreEqual((0.04, 0.36), (spit.Start, spit.Rest));
            Pc reed = Spitter(9);
            var shot = new Shot(Swing(reed, ItemKind.CamelSpit));
            Assert.AreEqual((15f, 0f, 10f), (shot.Path.SpeedX, shot.Path.SpeedY, shot.Path.Falls));
            Assert.AreEqual(0.2f, shot.Power.Round);
            Assert.AreEqual(0.6, shot.Power.Life, 0.00001);
            var idle = new CamelSpit(0);
            SeenPlayer Friend(int id, float x, bool fallen = false) =>
                new SeenPlayer(id, new Body(x, reed.Body.Y, 1, 1), 1, 9, false, true, fallen);
            var all = new[] { Friend(9, 160), Friend(3, 160.1f, true), Friend(2, 165), Friend(4, 159) };
            Assert.IsNull(idle.IdleAt(19.99, 9, reed.Body, all));
            Assert.AreEqual(4, idle.IdleAt(20, 9, reed.Body, all).Value.Id);
            Assert.IsNull(idle.IdleAt(42, 9, reed.Body, all));
            idle.Used(43);
            Assert.IsNull(idle.IdleAt(62.99, 9, reed.Body, all));
            Assert.IsNotNull(idle.IdleAt(63, 9, reed.Body, all));
        }

        [Test]
        public void CamelSpitSlowsTravelWithoutRetimingHopsOrPushes([Values] bool held)
        {
            int id = Mobs.Add(new MobState(MobKind.FrostGulp, 165f, Ground + 0.5f, true));
            host.Slow(id, 2);
            MobState it = Mobs[id];
            var hops = new Hopping(it.Line, new Spot(164, Ground));
            var to = new Spot(166, Ground);
            double seconds = new Hop(truth, it.Line, hops.At, to).Seconds;
            Assert.IsTrue(hops.Start(truth, to, it, now, held));
            Assert.AreEqual(seconds, hops.Now.Seconds, 0.00001);
            Body landing = hops.Now.At(seconds);
            Assert.AreEqual(it.X + (held ? 2.0 : 4.0) / 3, landing.X, 0.001);
            MobState shown = it.Doing(MobAct.Hops, now, landing.X, landing.Y);
            Assert.AreEqual(landing.X, Hop.Of(truth, shown).At(seconds).X, 0.001);
            Assert.AreEqual(HopStep.Landed, hops.Passes(truth, seconds, held));
            Assert.AreEqual(landing.X, hops.Body.X);
            int start = hops.At.X;
            hops.Push(truth, true, 3);
            Assert.AreEqual(start + 3, hops.At.X);
            var attack = MobAttack.Of(it.Line);
            Assert.IsTrue(attack.Start());
            Assert.IsTrue(attack.Passes(Mob.Of(it.Kind).Warning));
        }

        [Test]
        public void CamelSpitHurtsABossButLeavesNoEffects()
        {
            Pc reed = Spitter(9);
            HushFights();
            host.SeeBoss(Hush.Number, new Body(164, Ground + 1.6f, 2.4f, 3.2f), null);
            int hurt = 0;
            host.BossStruck = (target, player, damage) => { hurt += damage; return damage; };
            HitTarget boss = HitTarget.Boss(Hush.Number);
            for (int i = 0; i < 3; i++)
            {
                SpitAt(reed, boss);
                Fight(0.21);
            }
            Assert.AreEqual(33, hurt);
            Assert.AreEqual(0, host.Weapons.Marks.CountOf(boss, 9, ItemKind.CamelSpit));
        }

        [TestCase(MobKind.Trundler)]
        [TestCase(MobKind.MothLamp)]
        [TestCase(MobKind.SummerBeetle)]
        public void CamelSpitScalesOnlyVoluntarySpeedForEachWayOfMoving(MobKind kind)
        {
            int mob = Mobs.Add(new MobState(kind, 164, Ground + 1, true));
            float speed = Mob.Of(kind).Speed;
            host.Slow(mob, 2);
            host.Slow(mob, 1);
            MobState it = Mobs[mob];
            Assert.AreEqual(speed * 2 / 3, it.TravelSpeed(1.99), 0.00001);
            Assert.AreEqual(speed / 3, it.TravelSpeed(1.99, true), 0.00001);
            Assert.AreEqual(speed / 2, it.TravelSpeed(2, true));
            Assert.AreEqual(speed, it.TravelSpeed(2));
        }

        [Test]
        public void CamelSpitStopsAtCoverAndSweepsTheArcBetweenPictures()
        {
            Pc reed = Spitter(9);
            Blow blow = Swing(reed, ItemKind.CamelSpit);
            var tiny = new Body(161.35f, Ground + 1.16f, 0.01f, 0.01f);
            var contacts = new[] { (HitTarget.Mob(4), tiny), (HitTarget.Mob(2), tiny) };
            WeaponHit hit = CamelSpit.First(truth, objects, blow, contacts, now + 0.6).Value;
            Assert.AreEqual(2, hit.Target.Number);
            Assert.AreEqual(1.145 / 15, hit.Time - now, 0.0001);
            Wall(161);
            Assert.IsNull(CamelSpit.First(truth, objects, blow, contacts, now + 0.6));
            var shot = new Shot(blow);
            shot.FlyTo(truth, 0.6);
            Assert.AreEqual(160.8f, shot.X, 0.001);
        }

        private void SpitOnTheClock(Pc pc, int mob, double impact, Body? moved = null)
        {
            host.Tick(now = impact - 0.2);
            Blow shot = Swing(pc, ItemKind.CamelSpit);
            if (moved.HasValue)
                host.See(pc.Player, pc.Body = moved.Value);
            host.Tick(now = impact);
            Hit(pc, shot, HitTarget.Mob(mob));
        }

        [Test]
        public void CamelSpitCountsByPlayerAndByBodyAndSpendsTheThird()
        {
            Pc reed = Spitter(9), wick = Spitter(2);
            int mob = Dummy(164);
            int Count(int id, int player) => host.Weapons.Marks.CountOf(HitTarget.Mob(id), player, ItemKind.CamelSpit);
            SpitOnTheClock(reed, mob, 1);
            SpitOnTheClock(wick, mob, 1.5);
            SpitOnTheClock(reed, mob, 2);
            Assert.AreEqual((2, 1), (Count(mob, 9), Count(mob, 2)));
            int nearer = Dummy(163);
            SpitOnTheClock(reed, nearer, 2.5);
            Assert.AreEqual((2, 1), (Count(mob, 9), Count(nearer, 9)));
            SpitOnTheClock(reed, nearer, 3);
            SpitOnTheClock(reed, nearer, 3.5);
            Assert.AreEqual((2, 0), (Count(mob, 9), Count(nearer, 9)));
            Assert.AreEqual(60000 - 33, Mobs[nearer].Health);
        }

        [TestCase(7.99, false)]
        [TestCase(8, true)]
        public void CamelSpitFriendsShareTheWaitButAlwaysSpendTheirThird(double gap, bool again)
        {
            Pc reed = Spitter(9), wick = Spitter(2, 160.25f);
            int mob = Dummy(164);
            HitTarget target = HitTarget.Mob(mob);
            SpitOnTheClock(reed, mob, 1);
            SpitOnTheClock(wick, mob, 1.5);
            SpitOnTheClock(reed, mob, 2);
            SpitOnTheClock(wick, mob, 2.5);
            Assert.IsFalse(Mobs[mob].Lasting.IsMisled(now));
            var impact = new Body(159.5f, Ground + 1.4f, 0.8f, 0.8f);
            SpitOnTheClock(reed, mob, 3, impact);
            Pc late = JoinedHere(4, 163, With());
            Fight(0.25);
            Assert.AreEqual(2, late.Guest.Marks.CountOf(target, 2, ItemKind.CamelSpit));
            foreach (MobState it in new[] { Mobs[mob], late.Guest.Mobs[mob] })
            {
                Assert.AreEqual(5, it.Lasting.MisledUntil);
                Assert.IsTrue(it.Lasting.IsMisled(4.99));
                Assert.IsFalse(it.Lasting.IsMisled(5));
                Assert.IsTrue(it.Lasting.IsSlowed(4.99));
                MobState warns = it.Doing(MobAct.Warns, now, 168, Ground);
                Assert.AreEqual((impact.X, impact.Y), (warns.AimX, warns.AimY));
            }
            SpitOnTheClock(wick, mob, 3 + gap);
            Assert.AreEqual(60000 - 66, Mobs[mob].Health);
            Assert.AreEqual(0, host.Weapons.Marks.CountOf(target, 2, ItemKind.CamelSpit));
            Assert.AreEqual(again, Mobs[mob].Lasting.IsMisled(now));
            MobState next = Mobs[mob].Doing(MobAct.Warns, now, 168, Ground);
            Assert.AreEqual(again ? wick.Body.X : 168, next.AimX);
            Assert.IsTrue(host.MobStops.MayStop(mob, now));
        }

        [TestCase("leave")]
        [TestCase("fall")]
        [TestCase("ghost")]
        public void CamelSpitRemembersThePointWhenItsMakerIsGone(string how)
        {
            Pc reed = Spitter(9);
            if (how == "ghost")
                JoinedHere(2, 162, With());
            int mob = Dummy(164);
            for (int i = 1; i <= 3; i++)
                SpitOnTheClock(reed, mob, i);
            if (how == "leave")
            {
                host.Disconnect(9);
                pcs.Remove(reed);
            }
            else
            {
                host.Hurt(9, 200, HurtFrom.Boss);
                Assert.AreEqual(how == "ghost" ? LifeState.Ghost : LifeState.Waits, Life(9).State);
            }
            Fight(0.3);
            MobState warning = Mobs[mob].Doing(MobAct.Warns, now, 168, Ground);
            Assert.AreEqual((160f, Ground + 1.2f), (warning.AimX, warning.AimY));
            Assert.IsFalse(warning.FacesRight);
            Assert.AreEqual(168, Mobs[mob].Doing(MobAct.Warns, 5, 168, Ground).AimX);
        }

        [Test]
        public void MisledKeepsAWarnedAttackEvenAcrossTheTwoEnds()
        {
            int id = Dummy(164);
            Mobs.Set(id, Mobs[id].Doing(MobAct.Warns, now, 166, Ground + 1));
            host.Mislead(id, new Body(161, Ground + 1, 1, 1), 2, 8);
            MobState old = Mobs[id];
            Assert.AreEqual(166, old.AimX);
            Assert.AreEqual(166, old.Doing(MobAct.Strikes, now + 0.6, 166, Ground + 1).AimX);
            MobState warns = old.Doing(MobAct.Goes, now + 1).Doing(MobAct.Warns, now + 1.9, 166, Ground);
            MobState rush = warns.Doing(MobAct.Strikes, now + 2.5, 166, Ground);
            Assert.AreEqual(161, rush.AimX);
            Assert.IsFalse(rush.FacesRight);
            var rolling = new Rush(rush.Line, rush.Room, rush.FacesRight);
            rolling.Passes(truth, 0.1);
            Assert.Less(rolling.Body.X, rush.X);
            Assert.AreEqual(now + 2.5, rush.Since);
        }

        [Test]
        public void MisledLocksTheHoppersLeanAndTheLandingToOneSide()
        {
            int id = Mobs.Add(new MobState(MobKind.FrostGulp, 165, Ground + 0.5f, true));
            host.Tick(now = 7);
            var gulp = new FrostGulp();
            var intended = new Body(167, Ground + 1, 1, 2);
            host.Mislead(id, new Body(162, Ground + 1, 1, 2), 2, 8);
            MobState warns = gulp.Warns(Mobs[id], intended, now + 1.9);
            Assert.AreEqual(-1, Lantern.Rules.FrostGulp.LeansTo(warns));
            Assert.AreEqual(162, gulp.Leaps(truth, warns, intended, now + 2.6).Value.AimX);
        }

        [Test]
        public void MisledClipsAnOwletsSwoopAndTurnsThePostmansLetters([Values(1.0, 1.99)] double after)
        {
            int owl = Mobs.Add(new MobState(MobKind.DandelionOwlet, 165, Ground + 6, true));
            int post = Mobs.Add(new MobState(MobKind.LostPostman, 165, Ground + 1, true));
            foreach (int id in new[] { owl, post })
            {
                host.Mislead(id, new Body(140, Ground + 1, 1, 1), 2, 8);
                MobState warns = Mobs[id].Doing(MobAct.Warns, now + after, 170, Ground);
                MobState hit = warns.Doing(MobAct.Strikes, warns.Since + warns.Line.Warning, 170, Ground);
                if (id == owl)
                {
                    Assert.AreEqual(165 - ((SwoopShape)hit.Line.Attack).Far, hit.AimX);
                    var swoop = Swoop.Of(hit);
                    swoop.Passes(truth, 0.1);
                    Assert.Less(swoop.Body.X, hit.X);
                }
                else
                {
                    MothFan fan = LostPostman.Letters(hit);
                    fan.Passes(truth, 0.1);
                    Assert.Less(fan.At(1).X, hit.X);
                }
            }
        }

        private Blow CastSpit(Pc pc, bool big = true, Body? end = null, float up = 0)
        {
            var blow = new Blow(pc.Player, ++lastUse, ItemKind.CamelSpit, ItemKind.CamelSpit,
                pc.Body.X, pc.Body.Y, 1, up, now, isBig: big);
            if (end is Body there)
            {
                blow = pc.Guest.AlongThread(blow, there.X, there.Y);
                Assert.IsTrue(ThreadSpark.Runs(blow));
            }
            pc.Guest.Use(blow, pc.Body);
            return blow;
        }

        [Test]
        public void CamelSpitBigChecksTimeCoverAndCentresOnceAndNeverSlows()
        {
            Pc reed = Spitter(9);
            int near = Dummy(163), edge = Dummy(165, up: 1.2f), far = Dummy(165.01f, up: 1.2f);
            int high = Dummy(164, up: 4), hidden = Dummy(164, up: 3.3f), late = Dummy(162);
            Wall(162, Ground + 2, Ground + 2);
            BigSpark spark = Weapon.CamelSpit.Big;
            Assert.AreEqual((0.30, 0.10, 0.60), (spark.Start, spark.Hit, spark.Rest));
            Blow cast = CastSpit(reed);
            reed.Guest.Use(cast, reed.Body);
            foreach (int id in new[] { near, near, edge, far, high, hidden })
                Hit(reed, cast, HitTarget.Mob(id));
            Fight(0.2);
            Hit(reed, cast, HitTarget.Mob(late));
            Assert.AreEqual(0, Life(9).Light);
            foreach (int id in new[] { near, edge })
            {
                Assert.AreEqual(60000 - 55, Mobs[id].Health);
                Assert.IsFalse(Mobs[id].Lasting.IsSlowed(now));
                Assert.AreEqual(0, host.Weapons.Marks.CountOf(HitTarget.Mob(id), 9, ItemKind.CamelSpit));
            }
            foreach (int id in new[] { far, high, hidden, late })
                Assert.AreEqual(60000, Mobs[id].Health);
        }

        [Test]
        public void CamelSpitIceHasAMakerAndLastsFourSecondsOnEveryPc()
        {
            Pc reed = Spitter(9);
            CastSpit(reed);
            Pc late = JoinedHere(4, 163, With());
            Fight(0.3);
            IceStrip strip = late.Guest.Ice.Single();
            Assert.AreEqual((163.5f, 166.5f, Ground, 9, 4d), (strip.Left, strip.Right, strip.Row, strip.Maker, strip.Duration));
            Assert.AreEqual(host.Ice.Single(), strip);
            host.Tick(now = 3.99);
            Assert.IsTrue(host.Ice.Any());
            host.Tick(now = 4);
            Assert.IsEmpty(host.Ice);
            Assert.IsEmpty(late.Guest.Ice);
        }

        [Test]
        public void CamelSpitIceStopsAtTheWallAndTheFirstGapAndNeedsSupport()
        {
            Pc reed = Spitter(9);
            Wall(164);
            truth[new Spot(162, Ground - 1)] = default;
            CastSpit(reed);
            IceStrip strip = host.Ice.Single();
            Assert.AreEqual(163, strip.Left, 0.001);
            Assert.AreEqual(164, strip.Right, 0.001);
            Fight(1);
            host.GiveLight(9, 3);
            CastSpit(reed, up: 2);
            Assert.AreEqual(1, host.Ice.Count());
            host.Disconnect(9);
            Assert.IsEmpty(host.Ice);
        }

        [Test]
        public void CamelSpitCutInFlightCostsTheDiscountedPriceOnlyOnce([Values] bool big)
        {
            Pc reed = Spitter(9);
            int id = Dummy(164);
            Fight(0.2);
            Assert.AreEqual(Refusal.None, reed.Guest.Hold(ThreadEnd.OnMob(id), reed.Body));
            host.SparkDiscount = player => player == 9 ? 7 : 0;
            host.GiveLight(9, -1);
            Blow cast = CastSpit(reed, big, Mobs[id].Room);
            reed.Guest.Use(cast, reed.Body);
            Assert.AreEqual(big ? 0 : 2, Life(9).Light);
            Fight(0.06);
            reed.Guest.LetGo(reed.Body);
            Fight(0.14);
            Hit(reed, cast, HitTarget.Mob(id));
            Assert.AreEqual(60000, Mobs[id].Health);
            Assert.IsEmpty(host.Ice);
            Assert.AreEqual(big ? 0 : 2, Life(9).Light);
        }

        [Test]
        public void CamelSpitThreadReachesTheHeldEnemyAtTwentyTwoAndOnlyThen()
        {
            Pc reed = Spitter(9);
            int id = Dummy(164), nearer = Dummy(162);
            Fight(0.2);
            Assert.AreEqual(Refusal.None, reed.Guest.Hold(ThreadEnd.OnMob(id), reed.Body));
            Blow cast = CastSpit(reed, false, Mobs[id].Room);
            Fight(0.1);
            Hit(reed, cast, HitTarget.Mob(id));
            Assert.AreEqual(60000, Mobs[id].Health);
            Fight(0.1);
            Hit(reed, cast, HitTarget.Mob(nearer));
            Hit(reed, cast, HitTarget.Mob(id));
            Assert.AreEqual(60000 - 11, Mobs[id].Health);
            Assert.AreEqual(60000, Mobs[nearer].Health);
            Assert.IsTrue(Mobs[id].Lasting.IsSlowed(now));
        }

        [Test]
        public void CamelSpitFromAFriendContinuesOrCastsTheConeAtTheirEnd([Values] bool big)
        {
            Pc reed = Spitter(9), wick = Spitter(2, 164);
            int id = Dummy(168);
            Fight(0.2);
            Assert.AreEqual(Refusal.None, reed.Guest.Hold(ThreadEnd.OnPlayer(2), reed.Body));
            Blow cast = CastSpit(reed, big, wick.Body);
            Assert.IsEmpty(host.Ice);
            Fight(0.2);
            reed.Guest.LetGo(reed.Body);
            if (!big)
                Fight(0.2);
            Hit(reed, cast, HitTarget.Mob(id));
            Assert.AreEqual(60000 - (big ? 55 : 11), Mobs[id].Health);
            if (big)
                Assert.AreEqual(167.5f, host.Ice.Single().Left, 0.001);
        }

        [Test]
        public void CamelSpitConeChecksTheThirtyDegreeEdgeWithNoWall()
        {
            Pc reed = Spitter(9);
            host.See(9, reed.Body = new Body(160, Ground + 3, 1, 1));
            Blow cast = CastSpit(reed);
            bool In(float x, float y) => CamelSpit.InCone(truth, objects, cast,
                new Body(reed.Body.X + x, reed.Body.Y + y, 2, 2));
            Assert.IsTrue(In(3, 1.73f));
            Assert.IsFalse(In(3, 1.74f));
            Assert.IsTrue(In(3, -1.73f));
            Assert.IsFalse(In(3, -1.74f));
            Assert.IsFalse(In(-1, 0));
        }

        [Test]
        public void CamelSpitDiscountAndReplayTakeOnlyTwoOfThreeLight()
        {
            Pc reed = Spitter(9);
            host.SparkDiscount = player => 1;
            Blow cast = CastSpit(reed);
            Assert.AreEqual(1, Life(9).Light);
            reed.Guest.Use(cast, reed.Body);
            Assert.AreEqual(1, Life(9).Light);
            Assert.AreEqual(1, host.Ice.Count());
        }

        [Test]
        public void CamelSpitUsesTheHostsPositionAtImpactEvenWhenTheHitArrivesLate()
        {
            Pc reed = Spitter(9);
            int id = Dummy(164);
            SpitOnTheClock(reed, id, 1);
            SpitOnTheClock(reed, id, 2);
            host.Tick(now = 2.8);
            Blow shot = Swing(reed, ItemKind.CamelSpit);
            host.Tick(now = 2.95);
            host.See(9, new Body(159.75f, Ground + 1, 1, 1));
            host.Tick(now = 3.1);
            host.See(9, reed.Body);
            reed.Guest.Hit(new WeaponHit(9, shot.Use, HitTarget.Mob(id), 3), now, reed.Body);
            MobState warns = Mobs[id].Doing(MobAct.Warns, now, 168, Ground);
            Assert.AreEqual((159.75f, Ground + 1f), (warns.AimX, warns.AimY));
        }

        [Test]
        public void CamelSpitFollowsAMovingEndAndLocksTheNewPointAtArrival()
        {
            Pc reed = Spitter(9), wick = Spitter(2, 164);
            int id = Dummy(170);
            Fight(0.2);
            Assert.AreEqual(Refusal.None, reed.Guest.Hold(ThreadEnd.OnPlayer(2), reed.Body));
            Blow cast = CastSpit(reed, true, wick.Body);
            Fight(0.08);
            host.See(2, wick.Body = new Body(166, reed.Body.Y, 0.8f, 0.8f));
            Fight(0.12);
            Assert.IsEmpty(host.Ice);
            Fight(0.1);
            Assert.AreEqual(169.5f, host.Ice.Single().Left, 0.001);
            host.See(2, wick.Body = new Body(164, reed.Body.Y, 0.8f, 0.8f));
            Hit(reed, cast, HitTarget.Mob(id));
            Assert.AreEqual(60000 - 55, Mobs[id].Health);
        }
    }
}
