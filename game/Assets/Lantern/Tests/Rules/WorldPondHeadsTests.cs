using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
        private Pc WithHead(PondHead head, int player = 1)
        {
            Pc reed = JoinedHere(player, 160.5f, Armed(ItemKind.PondOnAStick, ItemKind.StayThere));
            var spot = OnGround(159);
            objects.Put(new WorldObject(head == PondHead.Springy ? ObjectKind.OldBed : ObjectKind.Tree, spot));
            Takes(reed, SwingPond(reed, 1, -1), spot);
            Fight(1.1);
            return reed;
        }

        private const int Springy = (int)PondHead.Springy + 1, RoundHead = (int)PondHead.Round + 1;

        [Test]
        public void PondHeadsSpringGoesStraightUpFiveAndLandsWithoutAnotherHit()
        {
            Pc reed = WithHead(PondHead.Springy);
            int mob = Dummy(162);
            Hit(reed, SwingPond(reed, Springy), HitTarget.Mob(mob));
            double start = now;
            Assert.AreEqual(59964, Mobs[mob].Health);
            host.Tick(now = start + Helper.TimeToApex);
            Assert.IsTrue(host.IsSprung(mob));
            Assert.AreEqual(162f, Mobs[mob].X);
            Assert.AreEqual(Ground + 5.6f, Mobs[mob].Y, 0.002f);
            host.Tick(now = start + 2 * Helper.TimeToApex);
            Assert.IsFalse(host.IsSprung(mob));
            Assert.AreEqual(Ground + 0.6f, Mobs[mob].Y, 0.002f);
            Assert.AreEqual(59964, Mobs[mob].Health);
            host.Tick(now = start + 2.99);
            Hit(reed, SwingPond(reed, Springy), HitTarget.Mob(mob));
            host.Tick(now = start + 3);
            Assert.AreEqual(Ground + 0.6f, Mobs[mob].Y, 0.002f);
            Hit(reed, SwingPond(reed, Springy), HitTarget.Mob(mob));
            host.Tick(now += Helper.TimeToApex);
            Assert.AreEqual(Ground + 5.6f, Mobs[mob].Y, 0.002f);
            Assert.AreEqual(60000 - 3 * 36, Mobs[mob].Health);
        }

        [Test]
        public void PondHeadsSpringRespectsTheRoofAndLeavesLargeMobsOnTheFloor()
        {
            Pc reed = WithHead(PondHead.Springy);
            int small = Dummy(162);
            int ram = Mobs.Add(new MobState(MobKind.HillRam, 163, Ground + 1, true).With(60000));
            Set(162, Ground + 3, BlockKind.Stone);
            Blow blow = SwingPond(reed, Springy);
            Hit(reed, blow, HitTarget.Mob(small));
            Hit(reed, blow, HitTarget.Mob(ram));
            host.Tick(now += Helper.TimeToApex);
            Assert.AreEqual(Ground + 2.4f, Mobs[small].Y, 0.002f);
            Assert.AreEqual(Ground + 1, Mobs[ram].Y);
            Assert.AreEqual(60000 - 54, Mobs[ram].Health, "36 to its weak back");
            Fight(1);
            Assert.AreEqual(Ground + 0.6f, Mobs[small].Y, 0.002f);
        }

        [Test]
        public void PondHeadsSpringSharesTheStopAndPushClocks()
        {
            Pc reed = WithHead(PondHead.Springy);
            int mob = Dummy(162), other = Dummy(163);
            int pushesHere = 0;
            host.MobPushed += (_, _) => pushesHere++;
            host.MobStops.Stops(other, now);
            Blow blow = SwingPond(reed, Springy);
            Hit(reed, blow, HitTarget.Mob(other));
            Hit(reed, blow, HitTarget.Mob(mob));
            host.Tick(now += Helper.TimeToApex);
            Assert.AreEqual(Ground + 0.6f, Mobs[other].Y, 0.002f);
            Assert.IsFalse(host.MobStops.MayStop(mob, now));
            Fight(0.8);
            Hit(reed, Swing(reed, ItemKind.StayThere), HitTarget.Mob(mob));
            Assert.AreEqual(0, pushesHere);
            Fight(2);
            Hit(reed, Swing(reed, ItemKind.StayThere), HitTarget.Mob(mob));
            Assert.AreEqual(1, pushesHere);
            Fight(1);
            Hit(reed, SwingPond(reed, Springy), HitTarget.Mob(mob));
            host.Tick(now += Helper.TimeToApex);
            Assert.AreEqual(Ground + 0.6f, Mobs[mob].Y, 0.002f);
        }

        [Test]
        public void PondHeadsRoundCrossesASlowLineAndTheSwingCannotHitTwice()
        {
            Pc reed = Joined(1, character: Armed(ItemKind.PondOnAStick));
            var spot = OnGround(159);
            objects.Put(new WorldObject(ObjectKind.Tree, spot));
            Takes(reed, SwingPond(reed, 1, -1), spot);
            Fight(1.1);
            int near = Dummy(162), far = Dummy(166);
            Blow swing = SwingPond(reed, RoundHead);
            Fight(0.24);
            Pc wick = Connect(2);
            wick.Guest.Join();
            reed.ToHost.StandStillUntil(now + 0.32);
            Hit(reed, swing, HitTarget.Mob(near));
            Fight(0.35);
            Assert.AreEqual(swing.Use, wick.Guest.PondHeads[1].Use);
            Assert.IsTrue(wick.Guest.PondHeads[1].Right);
            Fight(1);
            Assert.IsEmpty(wick.Guest.PondHeads);
            Assert.AreEqual(59964, Mobs[near].Health);
            Assert.AreEqual(59964, Mobs[far].Health);
        }

        [Test]
        public void PondHeadsRoundHasOneClockAndAJoiningGuestSeesWhereItIs()
        {
            Pc reed = WithHead(PondHead.Round);
            int near = Dummy(162);
            Blow blow = SwingPond(reed, RoundHead);
            double start = now + Weapon.PondOnAStick.Hit;
            host.Tick(now = start + 0.25);
            Pc wick = JoinedHere(2, 158, With());
            var head = wick.Guest.PondHeads[1];
            Assert.AreEqual(blow.Use, head.Use);
            Assert.AreEqual(162.5f, head.Body.X, 0.002f);
            Assert.AreEqual(Ground + 0.5f, head.Body.Y, 0.002f);
            Assert.AreEqual(1f, head.Body.Height);
            Assert.AreEqual(59964, Mobs[near].Health);
            Hit(reed, blow, HitTarget.Mob(near)); // The swing report arrives after the roll.
            Assert.AreEqual(59964, Mobs[near].Health);
            host.Tick(now = start + 0.74);
            Assert.AreEqual(166.42f, wick.Guest.PondHeads[1].Body.X, 0.002f);
            host.Tick(now = start + 0.75);
            Assert.IsEmpty(wick.Guest.PondHeads);
        }

        [TestCase("up")]
        [TestCase("down")]
        [TestCase("air")]
        [TestCase("wall")]
        [TestCase("pit")]
        [TestCase("rubble")]
        [TestCase("stop")]
        public void PondHeadsRoundCannotGetThrough(string why)
        {
            Pc reed = WithHead(PondHead.Round);
            if (why == "air")
                Move(reed, 160.5f, Ground + 2);
            if (why == "pit")
                for (int x = 162; x <= 164; x++)
                    Hole(2, x);
            if (why == "wall")
                Set(163, Ground, BlockKind.Stone);
            int mob = Dummy(165);
            float y = why == "up" ? 1 : why == "down" ? -1 : 0;
            var blow = new Blow(1, ++lastUse, ItemKind.PondOnAStick, ItemKind.PondOnAStick,
                reed.Body.X, reed.Body.Y, y == 0 ? 1 : 0, y, now, RoundHead);
            reed.Guest.Use(blow, reed.Body);
            if (why == "stop")
                reed.Guest.BreakOff(blow.Use, reed.Body);
            Fight(0.32);
            if (why == "rubble")
            {
                int column = (int)reed.Guest.PondHeads[1].Body.X;
                Drops(column, Ground + 4, 2);
                host.LooseGroundLandsNow();
            }
            else if (why != "wall" && why != "pit")
                Assert.IsEmpty(reed.Guest.PondHeads);
            Fight(1);
            Assert.AreEqual(60000, Mobs[mob].Health);
            Assert.IsEmpty(reed.Guest.PondHeads);
        }

        [Test]
        public void PondHeadsRoundRollsLeftDownAStepAndPaysForTheFirstHit()
        {
            Pc reed = WithHead(PondHead.Round);
            for (int x = 150; x < 159; x++)
                Set(x, Ground - 1, BlockKind.None);
            int mob = Dummy(155, up: -0.4f);
            int light = 0;
            host.LightWon += (_, amount) => light += amount;
            SwingPond(reed, RoundHead, -1);
            Fight(0.65);
            Assert.AreEqual(Ground - 0.5f, reed.Guest.PondHeads[1].Body.Y, 0.002f);
            Fight(0.4);
            Assert.AreEqual(59964, Mobs[mob].Health);
            Assert.AreEqual(1, light);
        }

        [Test]
        public void PondHeadsRoundHitsEachMobOnceIncludingTheSwing()
        {
            Pc reed = WithHead(PondHead.Round);
            int near = Dummy(162), far = Dummy(166), past = Dummy(168);
            int won = 0;
            host.LightWon += (_, light) => won += light;
            Blow swing = SwingPond(reed, RoundHead);
            Hit(reed, swing, HitTarget.Mob(near));
            Fight(1);
            Assert.AreEqual(59964, Mobs[near].Health);
            Assert.AreEqual(59964, Mobs[far].Health);
            Assert.AreEqual(60000, Mobs[past].Health);
            Assert.AreEqual(1, won);
        }

        // ---- The spring, and what else happens to a Mob

        [Test]
        public void PondHeadsSpringEndsWhenTheMummyWindsItselfUp()
        {
            Pc reed = WithHead(PondHead.Springy);
            int mob = Mummy(162);
            objects.Put(new WorldObject(ObjectKind.Pot, OnGround(165)));
            Hit(reed, SwingPond(reed, Springy), HitTarget.Mob(mob));
            host.Tick(now += 0.04);
            Assert.AreEqual((4, true), (Mobs[mob].Health, host.IsSprung(mob)));
            Assert.Greater(Mobs[mob].Y, Ground + 1.5f);
            Hit(reed, SwingPond(reed, Springy), HitTarget.Mob(mob));
            Assert.AreEqual((MobAct.WoundPot, false), (Mobs[mob].Act, host.IsSprung(mob)));
            Fight(1);
            Assert.AreEqual((MobAct.WoundPot, 165.5f, Ground + 0.75f), (Mobs[mob].Act, Mobs[mob].X, Mobs[mob].Y));
        }

        [Test]
        public void PondHeadsSpringEndsWithAThreadsPull()
        {
            Pc reed = WithHead(PondHead.Springy);
            int mob = Dummy(162);
            var said = new List<string>();
            host.MobLetGo += which => said.Add("let go");
            host.Pulled += (end, by) => said.Add("pulled");
            Hit(reed, SwingPond(reed, Springy), HitTarget.Mob(mob));
            host.Tick(now += 0.2);
            Assert.IsTrue(host.IsSprung(mob));
            Assert.AreEqual(Refusal.None, reed.Guest.Pull(ThreadEnd.OnMob(mob), reed.Body));
            CollectionAssert.AreEqual(new[] { "let go", "pulled" }, said, "so that the pull finds it free");
            Assert.IsFalse(host.IsSprung(mob));
            // The game moves it from now on, and the Host leaves it there.
            Mobs.Set(mob, Mobs[mob].At(161, Ground + 3, false));
            host.Tick(now += 0.1);
            Assert.AreEqual((161f, Ground + 3f), (Mobs[mob].X, Mobs[mob].Y));
            Fight(1);
            Assert.AreEqual(2, said.Count);
        }

        [Test]
        public void PondHeadsSpringIsNotPushedByAJarThatRunsIntoIt()
        {
            Pc reed = WithHead(PondHead.Springy);
            Pc wick = Glazier(161, 2);
            int jar = Dummy(163), friend = Dummy(159);
            int pushesHere = 0;
            host.MobPushed += (_, _) => pushesHere++;
            // Low, so that the jar meets it in the air.
            for (int x = 158; x <= 160; x++)
                Set(x, Ground + 2, BlockKind.Stone);
            Fight(0.5);
            ThrowsAt(wick, jar);
            StandsAt(wick, 156, Ground + 0.4f);
            Assert.AreEqual(Refusal.None, wick.Guest.Hold(ThreadEnd.OnMob(jar), wick.Body));
            for (double end = now + 3; Mobs[jar].X > 160.9f && now < end;)
                PlayATick();
            Assert.AreEqual(0, Lost(friend));
            Hit(reed, SwingPond(reed, Springy, -1), HitTarget.Mob(friend));
            Fight(0.25);
            Assert.AreEqual((36 + UnderGlass.BumpDamage, true), (Lost(friend), host.IsSprung(friend)));
            Assert.AreEqual((0, 159f), (pushesHere, Mobs[friend].X));
        }

        [TestCase(MobAct.Warns)]
        [TestCase(MobAct.Strikes)]
        public void PondHeadsSpringLeavesAnAttackWhereItIs(MobAct act)
        {
            Pc reed = WithHead(PondHead.Springy);
            int mob = Dummy(162);
            Mobs.Set(mob, Mobs[mob].Doing(act, now, 160, Ground));
            Hit(reed, SwingPond(reed, Springy), HitTarget.Mob(mob));
            Assert.AreEqual((36, act, false), (Lost(mob), Mobs[mob].Act, host.IsSprung(mob)));
            host.Tick(now += Helper.TimeToApex);
            Assert.AreEqual(Ground + 0.6f, Mobs[mob].Y);
        }

        [Test]
        public void PondHeadsSpringBringsAFloatingMobBackToItsHeight([Values] bool underARoof)
        {
            Pc reed = WithHead(PondHead.Springy);
            int mob = Moth(162);
            Mobs.Set(mob, Mobs[mob].With(60000));
            if (underARoof)
                Set(162, Ground + 4, BlockKind.Stone);
            int free = 0;
            host.MobLetGo += _ => free++;
            Hit(reed, SwingPond(reed, Springy), HitTarget.Mob(mob));
            host.Tick(now += Helper.TimeToApex);
            Assert.AreEqual(Ground + (underARoof ? 3.05f : 6.5f), Mobs[mob].Y, 0.002f);
            host.Tick(now += Helper.TimeToApex + 0.02);
            Assert.AreEqual((Ground + 1.5f, false, 1), (Mobs[mob].Y, host.IsSprung(mob), free));
            Fight(1);
            Assert.AreEqual(Ground + 1.5f, Mobs[mob].Y);
        }

        // ---- The rolling head

        [Test]
        public void PondHeadsRoundClanksOnceAtAShutGateAndGoesPastWithoutHarm()
        {
            Pc reed = WithHead(PondHead.Round);
            host.IsCross = _ => false;
            int gulp = GateGulp(163, facesRight: false), behind = Dummy(165);
            Fight(0.3);
            int health = Mobs[gulp].Health;
            var seen = MobHitsOf(reed);
            SwingPond(reed, RoundHead);
            Fight(1);
            Assert.AreEqual(health, Mobs[gulp].Health);
            CollectionAssert.AreEqual(new[] { (gulp, true), (behind, false) }, seen.Select(one => (one.Mob, one.Blocked)));
            // Another roll knocks again.
            SwingPond(reed, RoundHead);
            Fight(1);
            Assert.AreEqual(2, seen.Count(one => one.Blocked));
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void PondHeadsRoundRollsAwayFromAWallAtYourBack(int dir)
        {
            Pc reed = WithHead(PondHead.Round);
            int wall = dir > 0 ? 159 : 161;
            Set(wall, Ground, BlockKind.Stone);
            Set(wall, Ground + 1, BlockKind.Stone);
            StandsAt(reed, dir > 0 ? 160.4f : 160.6f, Ground + 0.4f);
            int mob = Dummy(160.5f + dir * 5), past = Dummy(160.5f + dir * 8);
            SwingPond(reed, RoundHead, dir);
            host.Tick(now += Weapon.PondOnAStick.Hit + 0.25);
            Assert.AreEqual(160.5f + dir * 2, reed.Guest.PondHeads[1].Body.X, 0.01f);
            Fight(1);
            Assert.AreEqual((36, 0), (Lost(mob), Lost(past)));
        }

        [Test]
        public void PondHeadsRoundRollsDownFromASlope()
        {
            Pc reed = WithHead(PondHead.Round);
            truth[new Spot(160, Ground)] = new Block(BlockKind.Stone, BlockShape.RisesRight);
            Set(161, Ground, BlockKind.Stone);
            // The right foot is on the slope, 0.9 up.
            StandsAt(reed, 160.5f, Ground + 1.3f);
            int mob = Dummy(156);
            SwingPond(reed, RoundHead, -1);
            Fight(0.5);
            Assert.AreEqual(Ground + 0.5f, reed.Guest.PondHeads[1].Body.Y, 0.01f);
            Fight(1);
            Assert.AreEqual(36, Lost(mob));
        }

        [TestCase(160.4f, 1)]
        [TestCase(160.6f, 1)]
        [TestCase(160.4f, -1)]
        [TestCase(160.6f, -1)]
        public void PondHeadsRoundNeverStartsInOrBeyondAWall(float x, int dir)
        {
            Pc reed = WithHead(PondHead.Round);
            // A shaft that the head just fits into.
            Walls(159, 161, Ground, Ground + 2);
            StandsAt(reed, x, Ground + 0.4f);
            int left = Dummy(157.8f), right = Dummy(163.2f);
            SwingPond(reed, RoundHead, dir);
            Fight(1, () =>
            {
                if (reed.Guest.PondHeads.TryGetValue(1, out var head))
                    Assert.AreEqual(160.5f, head.Body.X, 0.01f);
            });
            Assert.AreEqual((0, 0), (Lost(left), Lost(right)));
        }

        [Test]
        public void PondHeadsRoundStaysOnBesideALedgeThatThePlayerDoesNotStandOn()
        {
            Pc reed = WithHead(PondHead.Round);
            for (int x = 161; x < 170; x++)
                Set(x, Ground, BlockKind.Stone);
            // In the air. The head is wider and would lie on the edge.
            StandsAt(reed, 160.55f, Ground + 1.4f);
            int mob = Dummy(165, up: 1.6f);
            SwingPond(reed, RoundHead);
            Fight(0.3);
            Assert.IsEmpty(reed.Guest.PondHeads);
            Fight(1);
            Assert.AreEqual(0, Lost(mob));
        }

        [Test]
        public void PondHeadsRoundCannotClimbBackUpAfterAStepDown()
        {
            Pc reed = WithHead(PondHead.Round);
            for (int x = 161; x < 164; x++)
                Hole(1, x);
            truth[new Spot(164, Ground - 1)] = new Block(BlockKind.Stone, BlockShape.RisesRight);
            SwingPond(reed, RoundHead);
            double start = now + Weapon.PondOnAStick.Hit;
            host.Tick(now = start + 0.3);
            Assert.AreEqual(Ground - 0.5f, reed.Guest.PondHeads[1].Body.Y, 0.002f);
            host.Tick(now = start + 0.55);
            Assert.IsEmpty(reed.Guest.PondHeads);
        }

        [TestCase("rise", 0.3)]
        [TestCase("rise", 0.002)]
        [TestCase("wall", 0.3)]
        [TestCase("pit", 0.3)]
        [TestCase("rubble", 0.05)]
        public void PondHeadsRoundIsBackAtOnceWhereItsWayEnds(string why, double tick)
        {
            Pc reed = WithHead(PondHead.Round);
            if (why == "rise")
            {
                truth[new Spot(163, Ground)] = new Block(BlockKind.Stone, BlockShape.RisesRight);
                for (int x = 164; x < 168; x++)
                    Set(x, Ground, BlockKind.Stone);
            }
            if (why == "wall")
                Set(163, Ground, BlockKind.Stone);
            if (why == "pit")
                for (int x = 162; x < 165; x++)
                    Hole(3, x);
            SwingPond(reed, RoundHead);
            double start = now + Weapon.PondOnAStick.Hit;
            host.Tick(now = start + 0.1);
            Assert.AreEqual(161.3f, reed.Guest.PondHeads[1].Body.X, 0.01f);
            if (why == "rubble")
                Set(160, Ground, BlockKind.Rubble); // Into its back: the way on is free.
            // The same interval in one step or many. At 2 ms each rise is only 0.016 of a Block.
            double end = start + (why == "rubble" ? 0.15 : 0.4);
            while (now < end)
                host.Tick(now = Math.Min(now + tick, end));
            Assert.IsEmpty(reed.Guest.PondHeads);
        }
    }
}
