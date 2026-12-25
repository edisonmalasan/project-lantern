using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // Stay There and the small Mobs: docs/sandbox/uncle-weapons.md, section 1. A Trundler is 1.6 wide and 1.2 high.
    public sealed partial class WorldMessagesTests
    {
        private readonly List<(int Mob, MobPush Push)> pushes = new List<(int, MobPush)>();
        private readonly List<(int Mob, double At)> hung = new List<(int, double)>(), fell = new List<(int, double)>();

        // The Host's own player: what they do reaches the Host at once.
        private Pc Shooter(float x = 161, int player = 1)
        {
            if (player == 1)
            {
                pushes.Clear();
                hung.Clear();
                fell.Clear();
                host.MobPushed += (mob, push) => pushes.Add((mob, push));
                host.MobHangs += mob => hung.Add((mob, now));
                host.MobLetGo += mob => fell.Add((mob, now));
            }
            return JoinedHere(player, x, Armed(ItemKind.StayThere));
        }

        private void Shoot(Pc pc, int mob, float dirX = 1, float dirY = 0, ItemKind weapon = ItemKind.StayThere)
        {
            var blow = new Blow(pc.Player, ++lastUse, weapon, weapon, pc.Body.X, pc.Body.Y, dirX, dirY, now, 1);
            pc.Guest.Use(blow, pc.Body);
            Hit(pc, blow, HitTarget.Mob(mob));
            pc.Guest.SendHits(now, pc.Body);
        }

        private void Ticks(int count)
        {
            for (int i = 0; i < count; i++)
                PlayATick();
        }

        private void Wall(int x, int fromY = Ground, int toY = Ground + 9, BlockShape shape = BlockShape.Full)
        {
            for (int y = fromY; y <= toY; y++)
                truth[new Spot(x, y)] = new Block(BlockKind.Stone, shape);
        }

        [Test]
        public void ASmallMobBesideAWallHangsThereFor2SecondsAndEverybodySeesIt()
        {
            Wall(164);
            Pc friend = Joined(2, 158.5f), reed = Shooter();
            int mob = Dummy(163.2f);
            Fight(0.5);
            Mobs.Set(mob, Mobs[mob].Doing(MobAct.Warns, now, 160, Ground));
            double from = now;

            Shoot(reed, mob);

            Assert.AreEqual((mob, from), hung.Single());
            Assert.AreEqual((MobAct.OnWall, from, 60_000 - 12), (Mobs[mob].Act, Mobs[mob].Since, Mobs[mob].Health));
            for (int i = 0; i < 45; i++)
            {
                // Whoever moves it does not know yet.
                Mobs.Set(mob, Mobs[mob].At(160 - i, Ground + 0.6f, false).Doing(MobAct.Strikes, now));
                PlayATick();
                Assert.AreEqual((163.2f, true, MobAct.OnWall, from), (Mobs[mob].X, Mobs[mob].FacesRight, Mobs[mob].Act, Mobs[mob].Since));
            }
            AssertTheSameMobs(reed);
            Shoot(reed, mob, weapon: ItemKind.StrayHand);
            Assert.AreEqual(60_000 - 12 - 10, Mobs[mob].Health, "it takes damage as always");
            Ticks(45);
            AssertTheSameMobs(friend);
            Assert.AreEqual((MobAct.OnWall, 0), (friend.Guest.Mobs[mob].Act, fell.Count));
            Ticks(15);
            Assert.AreEqual(mob, fell.Single().Mob);
            Assert.AreEqual(from + 2, fell.Single().At, 0.03);
            Assert.AreEqual((MobAct.Rests, fell.Single().At, 60_000 - 22), (Mobs[mob].Act, Mobs[mob].Since, Mobs[mob].Health));
            Mobs.Set(mob, Mobs[mob].At(161, Ground + 0.6f, false).Doing(MobAct.Goes, now));
            Fight(0.5);
            Assert.AreEqual((161f, MobAct.Goes), (Mobs[mob].X, Mobs[mob].Act), "it is free again");
            AssertTheSameMobs(friend);
        }

        [TestCase(22, true)]
        [TestCase(25, false)]
        public void AWallThatItReachesWithinHalfASecondOfTheHitHoldsIt(int after, bool holds)
        {
            Wall(170);
            Pc reed = Shooter();
            int mob = Dummy(163);
            Fight(0.5);
            // In its attack it is not pushed, and it runs into the wall by itself.
            Mobs.Set(mob, Mobs[mob].Doing(MobAct.Strikes, now, 170, Ground));
            Shoot(reed, mob);
            Ticks(after);
            Assert.AreEqual((0, 0, MobAct.Strikes), (hung.Count, pushes.Count, Mobs[mob].Act));
            Mobs.Set(mob, Mobs[mob].At(169.2f, Ground + 0.6f, true));
            Ticks(20);
            Assert.AreEqual(holds ? 1 : 0, hung.Count);
            Assert.AreEqual(holds ? MobAct.OnWall : MobAct.Strikes, Mobs[mob].Act);
        }

        // Its middle is in the row of the ground.
        [TestCase(BlockShape.Full, 0, 0, true)]
        [TestCase(BlockShape.Full, 1, 9, false)]
        [TestCase(BlockShape.Half, 0, 0, false)]
        [TestCase(BlockShape.RisesRight, 0, 0, false)]
        [TestCase(BlockShape.Platform, 0, 0, false)]
        public void AWallIsAWholeBlockBesideItsMiddle(BlockShape shape, int from, int to, bool holds)
        {
            Wall(164, Ground + from, Ground + to, shape);
            Pc reed = Shooter();
            int mob = Dummy(163.2f);
            Fight(0.5);
            Shoot(reed, mob);
            Ticks(30);
            Assert.AreEqual(holds ? 1 : 0, hung.Count);
        }

        // The Trundler in the middle of its two Spots is 0.2 from their sides.
        [TestCase(163f, 164, true)]
        [TestCase(162.95f, 164, false)]
        [TestCase(163f, 161, true)]
        [TestCase(163.05f, 161, false)]
        [TestCase(162.8f, 161, true)]
        public void AMobInTheMiddleOfItsSpotsIsAtTheWallBesideThem(float x, int wall, bool holds)
        {
            Wall(wall);
            Pc reed = Shooter(162.5f);
            int mob = Dummy(x);
            Fight(0.5);
            // A push would bring it there.
            Mobs.Set(mob, Mobs[mob].Doing(MobAct.Strikes, now));
            Shoot(reed, mob);
            Ticks(30);
            Assert.AreEqual(holds ? 1 : 0, hung.Count);
        }

        [Test]
        public void AShutDoorIsAWallUntilSomebodyOpensIt()
        {
            objects.Put(new WorldObject(ObjectKind.Door, new Spot(164, Ground)));
            Pc reed = Shooter();
            int mob = Dummy(163.2f);
            Fight(0.5);
            Shoot(reed, mob);
            Assert.AreEqual(1, hung.Count);
            Fight(1);
            Assert.AreEqual(Refusal.None, reed.Guest.UseDoor(new Spot(164, Ground), true, reed.Body));
            Ticks(1);
            Assert.AreEqual((1, MobAct.Rests), (fell.Count, Mobs[mob].Act));
            // The rest of the way: 6 s since the hanging, and an open door holds nobody.
            Fight(6);
            Shoot(reed, mob);
            Fight(1);
            Assert.AreEqual(1, hung.Count);
            Assert.AreEqual(2, pushes.Last().Push.ToX - pushes.Last().Push.FromX, 1e-4);
        }

        [Test]
        public void ItHangsInTheAirAndFloorAndCeilingHoldNobody([Values] bool wall)
        {
            Pc reed = Shooter();
            float middle = Ground + 4.05f;
            Wall(163, Ground + 5, Ground + 5);
            Wall(163, Ground + 2, Ground + 2);
            if (wall)
                Wall(164, Ground + 4, Ground + 4);
            int moth = Mobs.Add(new MobState(MobKind.MothLamp, 163.5f, middle, true).With(500));
            Fight(0.5);
            Shoot(reed, moth, 0.5f, 0.8f);
            Ticks(50);
            Assert.AreEqual(wall ? 1 : 0, hung.Count);
            Assert.AreEqual((163.5f, middle), (Mobs[moth].X, Mobs[moth].Y));
        }

        [Test]
        public void IfItsBlockIsDugItFallsAndNothingStopsItFor3Seconds()
        {
            Wall(164);
            Pc reed = Shooter();
            int mob = Dummy(163.2f);
            Fight(0.5);
            Assert.IsTrue(host.MobStops.MayStop(mob, now));
            Shoot(reed, mob);
            Fight(1);
            Assert.AreEqual(0, fell.Count);
            truth[new Spot(164, Ground)] = truth[new Spot(164, Ground)].Dug();
            Ticks(1);
            Assert.AreEqual((mob, now), fell.Single());
            Assert.IsFalse(host.MobStops.MayStop(mob, now + 2.98));
            Assert.IsTrue(host.MobStops.MayStop(mob, now + 3.01));
            Assert.IsTrue(host.MobStops.MayStop(mob + 1, now), "another one");
        }

        [Test]
        public void WhomAWallHoldsAtOnceIsNotPushedAndCanBeAsSoonAsItHangsNoLonger()
        {
            Wall(164, Ground, Ground);
            Pc reed = Shooter();
            int mob = Dummy(163.2f);
            Fight(0.5);
            Shoot(reed, mob);
            Fight(0.5);
            Shoot(reed, mob);
            Assert.AreEqual((1, 0), (hung.Count, pushes.Count));

            truth[new Spot(164, Ground)] = truth[new Spot(164, Ground)].Dug();
            Fight(0.5);
            Assert.AreEqual(1, fell.Count);
            Shoot(reed, mob);
            Assert.AreEqual((1, 1), (hung.Count, pushes.Count));
            Assert.AreEqual((163.2f, 165.2f), (pushes[0].Push.FromX, (float)Math.Round(pushes[0].Push.ToX, 3)));
        }

        [Test]
        public void WhoHearsThatItHangsMayTakeItAway()
        {
            Wall(164);
            Pc reed = Shooter();
            int mob = Dummy(163.2f);
            host.MobHangs += one => host.MobTakenAway(one);
            Fight(0.5);
            Shoot(reed, mob);
            Assert.AreEqual((1, 0, false), (hung.Count, pushes.Count, Mobs.Has(mob)));
        }

        [Test]
        public void AfterAnotherStopNoWallHoldsItFor3Seconds()
        {
            Wall(164);
            Pc reed = Shooter();
            int mob = Dummy(163.2f);
            Fight(0.5);
            double from = now;
            host.MobStops.Stops(mob, from);
            while (now < from + 4)
            {
                Shoot(reed, mob);
                Fight(0.5);
            }
            Assert.AreEqual(from + 3, hung.Single().At, 0.05);
        }

        [Test]
        public void TwoWhoShootInTurnFor10SecondsHangItTwice()
        {
            Wall(164);
            Pc reed = Shooter(), wick = Shooter(160.5f, 2);
            int mob = Dummy(163.2f);
            Fight(0.5);
            double from = now;
            for (int i = 0; i < 20; i++)
            {
                Shoot(i % 2 == 0 ? reed : wick, mob);
                Fight(0.5);
            }
            Assert.AreEqual(2, hung.Count);
            Assert.AreEqual(from, hung[0].At, 0.01);
            Assert.AreEqual(from + 6, hung[1].At, 0.05);
            Assert.AreEqual(60_000 - 20 * 12, Mobs[mob].Health);
        }

        // From 163, 1.6 wide: its sides are at 162.2 and 163.8.
        [TestCase(1, 0, 0, 165f)]
        [TestCase(-1, 0, 0, 161f)]
        [TestCase(1, 165, Ground, 164.2f)]
        [TestCase(1, 165, Ground + 1, 164.2f)]
        [TestCase(1, 165, Ground + 2, 165f)]
        [TestCase(1, 166, Ground, 165f)]
        [TestCase(-1, 160, Ground, 161.8f)]
        [TestCase(-1, 159, Ground, 161f)]
        public void APushGoes2BlocksToTheSideAsFarAsThereIsRoom(int dirX, int wall, int row, float to)
        {
            if (wall != 0)
                Wall(wall, row, row);
            Pc reed = Shooter(161.5f);
            int mob = Dummy(163);
            Fight(0.5);
            Shoot(reed, mob, dirX);
            (int whom, MobPush push) = pushes.Single();
            Assert.AreEqual((mob, 163f, dirX > 0, now), (whom, push.FromX, push.Right, push.Since));
            Assert.AreEqual(to, push.ToX, 1e-4f);
            Assert.AreEqual(163, push.At(now), 1e-4f);
            Assert.AreEqual((163 + to) / 2, push.At(now + 0.1), 1e-3f);
            Assert.AreEqual(to, push.At(now + 5), 1e-4f);
            Assert.IsFalse(push.IsOver(now + 0.19));
            Assert.IsTrue(push.IsOver(now + 0.21));
        }

        [Test]
        public void AShutDoorStopsAPush()
        {
            objects.Put(new WorldObject(ObjectKind.Door, new Spot(165, Ground)));
            Pc reed = Shooter();
            int mob = Dummy(163);
            Fight(0.5);
            Shoot(reed, mob);
            Assert.AreEqual(164.2f, pushes.Single().Push.ToX, 1e-4f);
        }

        [Test]
        public void ItIsPushedOnceIn2SecondsWhoeverShoots()
        {
            Pc reed = Shooter(), wick = Shooter(160.5f, 2);
            int mob = Dummy(163), other = Dummy(163);
            Fight(0.5);
            Shoot(reed, mob);
            Fight(0.96);
            Shoot(wick, mob);
            Fight(0.96);
            Shoot(reed, mob);
            Assert.AreEqual(1, pushes.Count);
            Shoot(wick, other);
            Assert.AreEqual(2, pushes.Count, "another Mob");
            Fight(0.6);
            Shoot(wick, mob);
            Assert.AreEqual(3, pushes.Count);
        }

        [TestCase(69, 1)]
        [TestCase(71, 0)]
        [TestCase(-71, 0)]
        [TestCase(90, 0)]
        [TestCase(111, 1)]
        public void ASteepShotPushesNobody(double degrees, int times)
        {
            Pc reed = Shooter();
            int mob = Dummy(162);
            Fight(0.5);
            Shoot(reed, mob, (float)Math.Cos(degrees * Math.PI / 180), (float)Math.Sin(degrees * Math.PI / 180));
            Assert.AreEqual((times, 60_000 - 12), (pushes.Count, Mobs[mob].Health));
        }

        [TestCase(MobAct.Warns, 0)]
        [TestCase(MobAct.Strikes, 0)]
        [TestCase(MobAct.Slides, 0)]
        [TestCase(MobAct.Rests, 1)]
        public void AMobInItsAttackIsNotPushedAndGoesOn(MobAct act, int times)
        {
            Pc reed = Shooter();
            int mob = Dummy(163);
            Fight(0.5);
            Mobs.Set(mob, Mobs[mob].Doing(act, now, 165, Ground));
            MobState before = Mobs[mob];
            Shoot(reed, mob);
            Fight(0.7);
            Assert.AreEqual(times, pushes.Count);
            Assert.AreEqual((act, before.Since, before.AimX), (Mobs[mob].Act, Mobs[mob].Since, Mobs[mob].AimX));
        }

        [TestCase(MobKind.HillRam)]
        [TestCase(MobKind.Downpipe)]
        public void ALargeOneAndOneInItsPipeTakeTheDamageAndNothingElse(MobKind kind)
        {
            Mob of = Mob.Of(kind);
            Wall(165);
            Pc reed = Shooter(161.5f);
            int mob = Mobs.Add(new MobState(kind, 165 - of.Width / 2, Ground + of.Height / 2, false).With(500));
            Fight(0.5);
            Shoot(reed, mob);
            Fight(0.7);
            Assert.AreEqual((0, 0, 500 - 12), (pushes.Count, hung.Count, Mobs[mob].Health));
        }

        [Test]
        public void SmallIsAtMost2WideAnd2High()
        {
            foreach (MobKind kind in EveryMob)
                Assert.AreEqual(Mob.Of(kind).Width <= 2 && Mob.Of(kind).Height <= 2, Mob.Of(kind).IsSmall, $"{kind}");
            Assert.IsFalse(Mob.Of(MobKind.HillRam).IsSmall, "2.4 wide");
            Assert.IsTrue(Mob.Of(MobKind.MothLamp).IsSmall);
        }

        // Hit in the open, and then beside a wall where nothing can hold it.
        [TestCase(MobAct.Hidden)]
        [TestCase(MobAct.Thing)]
        [TestCase(MobAct.Goes)]
        public void NoWallHoldsWhatIsInTheGroundOrNoMob(MobAct act)
        {
            for (int x = 164; x < 168; x++)
                for (int y = Ground - 3; y < Ground; y++)
                    truth[new Spot(x, y)] = new Block(BlockKind.Silt);
            Pc reed = Shooter();
            int digger = Mobs.Add(new MobState(MobKind.SiltDiver, 163, Ground + 0.5f, true).With(500));
            Fight(0.5);
            Shoot(reed, digger);
            Mobs.Set(digger, Mobs[digger].At(167.4f, act == MobAct.Goes ? Ground - 1.5f : Ground + 0.5f, true).Doing(act, now));
            if (act != MobAct.Goes)
                Wall(168);
            Ticks(20);
            Assert.AreEqual(0, hung.Count);
            // The same place holds it if it is a Mob in the open.
            Wall(168);
            Mobs.Set(digger, Mobs[digger].At(167.4f, Ground + 0.5f, true).Doing(MobAct.Goes, now));
            Ticks(1);
            Assert.AreEqual(1, hung.Count);
        }

        [Test]
        public void OnlyTheJellyHoldsAndPushes()
        {
            Wall(164);
            Pc reed = Shooter();
            int mob = Dummy(163.2f);
            Fight(0.5);
            Shoot(reed, mob, weapon: ItemKind.StrayHand);
            Fight(0.5);
            Assert.AreEqual((0, 0, 60_000 - 10), (hung.Count, pushes.Count, Mobs[mob].Health));
        }

        [Test]
        public void AThreadPullsItOffTheWall()
        {
            Wall(164);
            Pc reed = Shooter();
            int mob = Dummy(163.2f), other = Dummy(163.2f);
            var said = new List<string>();
            host.MobLetGo += which => said.Add("falls");
            host.Pulled += (end, player) => said.Add("pulled");
            Fight(0.5);
            Shoot(reed, mob);
            Shoot(reed, other);
            Fight(0.5);
            Assert.AreEqual(Refusal.None, reed.Guest.Pull(ThreadEnd.OnMob(mob), reed.Body));
            Assert.AreEqual((mob, now), fell.Single());
            Assert.AreEqual((MobAct.Rests, MobAct.OnWall), (Mobs[mob].Act, Mobs[other].Act));
            CollectionAssert.AreEqual(new[] { "falls", "pulled" }, said, "so that the pull finds it free");
        }

        [Test]
        public void OneThatIsBeatenWhileItHangsIsGone([Values] bool byTheJelly)
        {
            Wall(164);
            Pc reed = Shooter();
            int mob = Dummy(163.2f, byTheJelly ? 12 : 20);
            Fight(0.5);
            Shoot(reed, mob);
            Fight(0.3);
            if (!byTheJelly)
                Shoot(reed, mob, weapon: ItemKind.StrayHand);
            Fight(3);
            Assert.IsFalse(Mobs.Has(mob));
            Assert.AreEqual((byTheJelly ? 0 : 1, 0), (hung.Count, fell.Count));
            Assert.IsTrue(host.MobStops.MayStop(mob, now - 2), "nothing of it is kept");
        }

        [Test]
        public void AThiefKeepsWhatItHoldsWhileItHangsAndHasNothingOnceItGaveBack()
        {
            Wall(164);
            (_, int thief) = Robbed();
            Pc wick = Shooter(161.5f, 2);
            Mobs.Set(thief, Mobs[thief].At(163.5f, Ground + 0.75f, true).With(500));
            Shoot(wick, thief);
            Fight(0.3);
            Assert.AreEqual((MobAct.OnWall, true), (Mobs[thief].Act, Mobs[thief].Carries));
            host.MobGivesUp(thief);
            Fight(0.3);
            Assert.AreEqual((MobAct.OnWall, false), (Mobs[thief].Act, Mobs[thief].Carries));
        }

        [Test]
        public void ItHitsABossAndNothingElseHappens()
        {
            Pc reed = Shooter();
            var struck = new List<int>();
            host.BossStruck = (target, player, damage) => { struck.Add(damage); return damage; };
            host.SetBoss(new BossState(7, new Area(150, Ground, 30, 9), BossPhase.Fighting, now, 1, 500, 0));
            host.SeeBoss(7, new Body(163, Ground + 1, 2, 2), null);
            Fight(0.5);
            var blow = new Blow(1, ++lastUse, ItemKind.StayThere, ItemKind.StayThere, 161, Ground + 0.4f, 1, 0, now, 1);
            reed.Guest.Use(blow, reed.Body);
            Hit(reed, blow, HitTarget.Boss(7));
            Fight(1);
            CollectionAssert.AreEqual(new[] { 12 }, struck);
            Assert.AreEqual((0, 0), (pushes.Count, hung.Count));
        }
    }
}
