using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // The jar of Under Glass and its rings: docs/sandbox/weapons-by-step.md, "Under Glass, exactly" (#80).
    public sealed partial class WorldMessagesTests
    {
        private const byte JarsMessage = 134;
        // Behind its number, its kind, its place and its side.
        private const int ActOfAMob = 15;
        private readonly List<(int Mob, double At)> caught = new List<(int, double)>();

        // The Host's own player: what they do reaches the Host at once.
        private Pc Glazier(float x = 161, int player = 1)
        {
            if (player == 1)
            {
                caught.Clear();
                fell.Clear();
                pushes.Clear();
                host.MobCaught += mob => caught.Add((mob, now));
                host.MobLetGo += mob => fell.Add((mob, now));
                host.MobPushed += (mob, push) => pushes.Add((mob, push));
            }
            return JoinedHere(player, x, Armed(ItemKind.UnderGlass, ItemKind.StayThere, ItemKind.WalkingKettle));
        }

        private void ThrowsAt(Pc pc, int mob) => Shoot(pc, mob, weapon: ItemKind.UnderGlass);

        private void Strikes(Pc pc, int mob) => Shoot(pc, mob, weapon: ItemKind.StrayHand);

        private void ThrowsAt(Pc pc, HitTarget target)
        {
            Hit(pc, Swing(pc, ItemKind.UnderGlass), target);
            pc.Guest.SendHits(now, pc.Body);
        }

        private int Lost(int mob) => 60_000 - Mobs[mob].Health;

        [TestCase(false)]
        [TestCase(true)]
        public void TheGlassThatStartsAFlagOrTheBuildingCatchesNeither(bool blocked)
        {
            Floor(130, 190);
            Pc reed = Glazier();
            int mob = blocked ? SandGulpWithNoWay() : SandGulpAt();
            Fight(0.5);
            ThrowsAt(reed, mob);
            Assert.AreEqual(blocked ? MobAct.BuildsUp : MobAct.Flag, Mobs[mob].Act);
            if (blocked)
            {
                ThrowsAt(reed, mob);
                Assert.AreEqual(21 + 42, Lost(mob));
            }
            Assert.IsEmpty(host.Jars);
        }

        [Test]
        public void ItCannotRunApartInsideAJar()
        {
            Pc reed = Glazier();
            int mob = SandGulpAt();
            Fight(0.5);
            ThrowsAt(reed, mob);
            Floor(130, 190);
            Strikes(reed, mob);
            Assert.AreEqual(MobAct.InJar, Mobs[mob].Act);
            Fight(0.3);
            Assert.AreEqual((163f, MobAct.InJar), (Mobs[mob].X, reed.Guest.Mobs[mob].Act));
        }

        [TestCase(true)]
        [TestCase(false)]
        public void NeitherTheGlassNorAnOldJarGoesOnTheWoundPot(bool firstBlow)
        {
            Pc reed = Glazier();
            int mob = Mummy(health: firstBlow ? 20 : 30);
            objects.Put(new WorldObject(ObjectKind.Pot, new Spot(165, Ground)));
            Fight(0.5);
            ThrowsAt(reed, mob);
            if (!firstBlow)
            {
                Assert.IsTrue(host.IsCaught(mob));
                Strikes(reed, mob);
            }
            Assert.IsEmpty(host.Jars);
            Fight(0.3);
            Assert.AreEqual((MobAct.WoundPot, 10), (reed.Guest.Mobs[mob].Act, Mobs[mob].Health));
        }

        [TestCase(true)]
        [TestCase(false)]
        public void ASpinAndAJarCannotTakeTheSameLooseEnd(bool spinFirst)
        {
            Pc friend = Joined(2, 160.5f), reed = Glazier();
            int mob = Mummy();
            Fight(0.5);
            if (!spinFirst)
                ThrowsAt(reed, mob);
            friend.Guest.Pull(ThreadEnd.OnLooseEnd(mob), friend.Body);
            Fight(0.3);
            Assert.AreEqual(spinFirst ? Refusal.None : Refusal.NotYet, LastAnswer(friend));
            if (spinFirst)
                ThrowsAt(reed, mob);
            Fight(0.3);
            Assert.AreEqual((spinFirst ? MobAct.Spins : MobAct.InJar, !spinFirst), (Mobs[mob].Act, host.IsCaught(mob)));
        }

        [TestCase(MobKind.FrostGulp, MobAct.Slides)]
        [TestCase(MobKind.UmbrellaBat, MobAct.Rests)]
        [TestCase(MobKind.UmbrellaBat, MobAct.Flies)]
        public void GlassStopsASlideButLeavesAHookOrAnOpenBatAsItWas(MobKind kind, MobAct act)
        {
            Pc reed = Glazier();
            int mob = Mobs.Add(new MobState(kind, 163, Ground + 0.6f, true).Doing(act, now).With(60_000));
            Fight(0.5);
            MobState before = Mobs[mob];
            ThrowsAt(reed, mob);
            Fight(0.3);
            Assert.AreEqual(HitTarget.Mob(mob), reed.Guest.Jars.Single().On);
            bool slide = act == MobAct.Slides;
            Assert.AreEqual(slide, host.IsCaught(mob));
            MobState after = reed.Guest.Mobs[mob];
            Assert.AreEqual(slide ? MobAct.InJar : act, after.Act);
            Assert.AreEqual((before.Line.Width, before.HoldsThread), (after.Line.Width, after.HoldsThread));
        }

        [Test]
        public void ASmallMobIsCaughtFor6SecondsAndEverybodySeesIt()
        {
            Pc friend = Joined(2, 158.5f), reed = Glazier();
            int mob = Dummy(163), light = 0;
            host.LightWon += (player, much) => light += much;
            Fight(0.5);
            Mobs.Set(mob, Mobs[mob].Doing(MobAct.Warns, now, 160, Ground));
            double from = now;
            ThrowsAt(reed, mob);

            Assert.AreEqual((mob, from), caught.Single());
            Assert.AreEqual((MobAct.InJar, from, 21, 1), (Mobs[mob].Act, Mobs[mob].Since, Lost(mob), light));
            Assert.IsTrue(host.IsCaught(mob));
            Assert.IsFalse(host.MobStops.MayStop(mob, from + 8.9), "nothing else stops it meanwhile");
            for (int i = 0; i < 100; i++)
            {
                // Whoever moves it does not know yet.
                Mobs.Set(mob, Mobs[mob].At(160 - i, Ground + 0.6f, false).Doing(MobAct.Strikes, now));
                PlayATick();
                Assert.AreEqual((163f, true, MobAct.InJar, from), (Mobs[mob].X, Mobs[mob].FacesRight, Mobs[mob].Act, Mobs[mob].Since));
                Assert.AreEqual(Ground + 0.6f, Mobs[mob].Y, 1e-3f);
            }
            Ticks(20);
            AssertTheSameMobs(friend);
            Pc late = Joined(3, 157.5f);
            // That took 5 s and more, so of the 6 s nothing is left.
            Assert.IsEmpty(late.Guest.Jars);
            Assert.AreEqual(mob, fell.Single().Mob);
            Assert.AreEqual(from + 6, fell.Single().At, 0.03);
            Assert.AreEqual((MobAct.Rests, fell.Single().At, false), (Mobs[mob].Act, Mobs[mob].Since, host.IsCaught(mob)));
            Mobs.Set(mob, Mobs[mob].At(161, Ground + 0.6f, false).Doing(MobAct.Goes, now));
            Fight(0.5);
            Assert.AreEqual((161f, MobAct.Goes), (Mobs[mob].X, Mobs[mob].Act), "it is free again");
            AssertTheSameMobs(friend);
        }

        [Test]
        public void EverybodyHearsOfAJarAndWhoComesInToo()
        {
            Pc friend = Joined(2, 158.5f), reed = Glazier();
            int mob = Dummy(163);
            Fight(0.5);
            double from = now;
            ThrowsAt(reed, mob);
            Strikes(reed, mob);
            Strikes(reed, mob);
            Fight(0.3);
            Pc late = JoinedHere(3, 157.5f, With());
            foreach (Pc pc in new[] { friend, reed, late })
            {
                JarState jar = pc.Guest.Jars.Single();
                Assert.AreEqual((HitTarget.Mob(mob), 1, 3), (jar.On, jar.Player, jar.HitsLeft), $"player {pc.Player}");
                Assert.AreEqual(from + 6, jar.Until, 1e-6);
            }
            Assert.AreEqual(1, friend.ToGuest.Sent.Count(message => message[0] == JarsMessage && message[1] == 1), "once, and not at every step");
            Fight(6);
            foreach (Pc pc in pcs)
                Assert.IsEmpty(pc.Guest.Jars);
        }

        // Three over its place, at 20 a second.
        [TestCase("nothing", 0f)]
        [TestCase("half", 0.5f)]
        [TestCase("platform", 1f)]
        public void OneInTheAirSinksToTheGround(string under, float floor)
        {
            Pc reed = Glazier();
            if (under != "nothing")
                truth[new Spot(163, Ground)] = new Block(BlockKind.Stone, under == "half" ? BlockShape.Half : BlockShape.Platform);
            float half = Mob.Of(MobKind.MothLamp).Height / 2;
            int moth = Mobs.Add(new MobState(MobKind.MothLamp, 163.5f, Ground + floor + half + 3, true).With(500));
            Fight(0.5);
            Shoot(reed, moth, 0.6f, 0.8f, ItemKind.UnderGlass);
            Assert.AreEqual(1, caught.Count);
            Ticks(5);
            Assert.AreEqual(Ground + floor + half + 1, Mobs[moth].Y, 0.01f);
            Ticks(10);
            Assert.AreEqual(Ground + floor + half, Mobs[moth].Y, 1e-3f);
            // Somebody digs the ground away.
            if (under == "nothing")
                return;
            truth[new Spot(163, Ground)] = default;
            Ticks(10);
            Assert.AreEqual(Ground + half, Mobs[moth].Y, 1e-3f);
        }

        [Test]
        public void APlatformAboveItsFeetDoesNotLiftTheJar()
        {
            Pc reed = Glazier();
            int mob = Dummy(163);
            Fight(0.5);
            ThrowsAt(reed, mob);
            truth[new Spot(163, Ground)] = new Block(BlockKind.Stone, BlockShape.Platform);
            PlayATick();
            Assert.IsTrue(host.IsCaught(mob));
            Assert.AreEqual(Ground + 0.6f, Mobs[mob].Y, 1e-3f);
        }

        // Trundlers are 1.6 wide, so their sides are 1.6 nearer than their middles.
        [Test]
        public void AHitRingsForAllOthersWithin3InClearView()
        {
            Pc reed = Glazier();
            int mob = Dummy(163), near = Dummy(167.5f), far = Dummy(167.7f), over = Dummy(163, up: 4.7f), beyond = Dummy(163, up: 4.9f);
            int light = 0;
            host.LightWon += (player, much) => light += much;
            Fight(0.5);
            ThrowsAt(reed, mob);
            CollectionAssert.AreEqual(new[] { 21, 0, 0, 0, 0 }, new[] { mob, near, far, over, beyond }.Select(Lost), "landing is no ring");
            Strikes(reed, mob);
            CollectionAssert.AreEqual(new[] { 31, 4, 0, 4, 0 }, new[] { mob, near, far, over, beyond }.Select(Lost));
            Assert.AreEqual(2, light, "none for a ring");
            Wall(165);
            Strikes(reed, mob);
            CollectionAssert.AreEqual(new[] { 41, 4, 0, 8, 0 }, new[] { mob, near, far, over, beyond }.Select(Lost));
        }

        [Test]
        public void AfterTheFifthRingItIsFreeAndNoJarCatchesItFor6Seconds()
        {
            Pc reed = Glazier(), wick = Glazier(160.5f, 2);
            int mob = Dummy(163), other = Dummy(165);
            Fight(0.5);
            ThrowsAt(reed, mob);
            for (int hit = 1; hit <= 5; hit++)
            {
                Assert.AreEqual((0, 6 - hit), (fell.Count, host.Jars.Single().HitsLeft));
                Strikes(hit % 2 == 0 ? reed : wick, mob);
                if (hit == 5)
                    Assert.IsFalse(host.IsCaught(mob), "free on the fifth hit, before the next tick");
                Ticks(18);
            }
            double free = fell.Single().At;
            Assert.IsEmpty(host.Jars);
            Assert.AreEqual((MobAct.Rests, 21 + 50, 20), (Mobs[mob].Act, Lost(mob), Lost(other)));
            Strikes(reed, mob);
            Assert.AreEqual(20, Lost(other), "it rings no more");
            Assert.IsFalse(host.MobStops.MayStop(mob, free + 2.9), "and nothing else stops it for 3 s");
            while (now < free + 7)
            {
                ThrowsAt(wick, mob);
                Fight(1);
            }
            Assert.AreEqual(2, caught.Count);
            Assert.That(caught[1].At, Is.InRange(free + 6, free + 7.05));
        }

        [Test]
        public void AnotherHitDuringTheFifthRingCannotRingASixthTime()
        {
            Pc reed = Glazier(), wick = Glazier(161, 2);
            int mob = Dummy(163), other = Dummy(165);
            Fight(0.5);
            ThrowsAt(reed, mob);
            for (int hit = 0; hit < 4; hit++)
            {
                Fight(0.5);
                Strikes(reed, mob);
            }
            Fight(0.5);
            bool struck = false;
            host.MobStruck += (hit, player, damage) =>
            {
                if (hit == mob && !struck)
                {
                    struck = true;
                    Strikes(wick, mob);
                }
            };
            Strikes(reed, mob);
            Assert.AreEqual((81, 20, 1), (Lost(mob), Lost(other), fell.Count));
            Assert.IsEmpty(host.Jars);
        }

        [Test]
        public void TwoWhoThrowInTurnFor30SecondsNeverHoldItTwiceWithin6Seconds()
        {
            Pc reed = Glazier(), wick = Glazier(160.5f, 2);
            int mob = Dummy(163), thrown = 0;
            Fight(0.5);
            for (double end = now + 30; now < end;)
            {
                ThrowsAt(thrown++ % 2 == 0 ? reed : wick, mob);
                Fight(0.5);
            }
            Assert.That(caught.Count, Is.InRange(3, 4));
            Assert.AreEqual(21 * thrown, Lost(mob));
            for (int i = 1; i < caught.Count; i++)
                Assert.That(caught[i].At - fell[i - 1].At, Is.GreaterThan(6 - 1e-6));
        }

        [Test]
        public void WhileAJarSitsWhatItsPlayerThrowsIsAPlainGlass()
        {
            Pc reed = Glazier(), wick = Glazier(160.5f, 2);
            int mob = Dummy(163), second = Dummy(164);
            Fight(0.5);
            ThrowsAt(reed, mob);
            Fight(1);
            ThrowsAt(reed, second);
            Assert.AreEqual((1, 21), (caught.Count, Lost(second)));
            ThrowsAt(wick, second);
            Assert.AreEqual((2, 42), (caught.Count, Lost(second)));
            // A ring from the one hurts the other, and rings no more than that.
            Strikes(reed, mob);
            Assert.AreEqual((31, 46), (Lost(mob), Lost(second)));
            CollectionAssert.AreEquivalent(new[] { (HitTarget.Mob(mob), 4), (HitTarget.Mob(second), 5) }, host.Jars.Select(jar => (jar.On, jar.HitsLeft)));
        }

        [TestCase(2, false)]
        [TestCase(3.1, true)]
        public void WhatStoppedItLessThan3SecondsAgoKeepsTheJarAway(double ago, bool catches)
        {
            Pc reed = Glazier();
            int mob = Dummy(163);
            Fight(0.5);
            host.MobStops.Stops(mob, now);
            Fight(ago);
            ThrowsAt(reed, mob);
            Assert.AreEqual((catches ? 1 : 0, catches, 21), (caught.Count, host.Jars.Count == 1, Lost(mob)));
        }

        [Test]
        public void ASecondPlayersGlassRingsTheHatWithoutAddingAnother()
        {
            Pc reed = Glazier(), wick = Glazier(161, 2);
            int ram = Ram(164, facesRight: false);
            Fight(0.5);
            ThrowsAt(reed, ram);
            JarState hat = host.Jars.Single();
            Fight(0.5);
            ThrowsAt(wick, ram);
            JarState left = host.Jars.Single();
            Assert.AreEqual((HitTarget.Mob(ram), 1, 4, hat.Until), (left.On, left.Player, left.HitsLeft, left.Until));
        }

        [TestCase(MobKind.HillRam)]
        [TestCase(MobKind.Downpipe)]
        public void OnALargeOneAndOneInItsPipeItSitsLikeAHatAndTheWearerTakesTheRingToo(MobKind kind)
        {
            Mob of = Mob.Of(kind);
            Pc reed = Glazier();
            int mob = Mobs.Add(new MobState(kind, 163 + of.Width / 2, Ground + of.Height / 2, false).With(60_000));
            Fight(0.5);
            Mobs.Set(mob, Mobs[mob].Doing(MobAct.Warns, now, 160, Ground));
            MobState before = Mobs[mob];
            ThrowsAt(reed, mob);
            int first = Lost(mob);
            Strikes(reed, mob);
            int one = Mobs[mob].DamageFrom(10, 161, Ground + 0.4f), ring = Mobs[mob].DamageFrom(4, null);
            Assert.AreEqual(first + one + ring, Lost(mob));
            Fight(1);
            Assert.AreEqual((0, before.Act, before.Since), (caught.Count, Mobs[mob].Act, Mobs[mob].Since));
            Assert.IsFalse(host.IsCaught(mob));
            Assert.AreEqual(4, reed.Guest.Jars.Single().HitsLeft);
            Fight(5.1);
            Assert.AreEqual((0, 0), (host.Jars.Count, fell.Count));
        }

        [Test]
        public void ABossThrownAtFor6SecondsTakes20More()
        {
            Pc reed = Glazier();
            HushFights();
            host.SeeBoss(Hush.Number, new Body(163, Ground + 1.6f, 2.4f, 3.2f), new Body(163, Ground + 1, 0.8f, 0.8f));
            var struck = new List<int>();
            host.BossStruck = (target, player, damage) => { struck.Add(damage); return damage; };
            Fight(0.5);
            double from = now;
            for (int i = 0; now < from + 6; i++)
            {
                ThrowsAt(reed, i % 2 == 0 ? HitTarget.Boss(Hush.Number) : HitTarget.BossPart(Hush.Number));
                Fight(1);
            }
            Assert.That(struck.Count(damage => damage == 21), Is.InRange(6, 7));
            Assert.AreEqual(20, struck.Where(damage => damage != 21).Sum());
            Assert.AreEqual(5, struck.Count(damage => damage == 4));
        }

        [Test]
        public void EachBodyOfABossHasItsOwnHatAndABulgeWearsThatOfItsBody()
        {
            Pc reed = Glazier(), wick = Glazier(160.5f, 2);
            ThreeLittleOnes();
            SetParts(Part(1), Part(2), Part(3), Part(4, 0, kind: 2));
            host.SeeBossPart(Uncle.Number, 4, new Body(162, Ground + 1, 1, 1), 1);
            var struck = new List<(HitTarget, int)>();
            host.BossStruck = (target, player, damage) => { struck.Add((target, damage)); return damage; };
            Fight(0.5);
            ThrowsAt(reed, OnPart(4));
            ThrowsAt(wick, OnPart(2));
            CollectionAssert.AreEqual(new[] { OnPart(1), OnPart(2) }, host.Jars.Select(jar => jar.On));
            struck.Clear();
            Hit(reed, Swing(reed), OnPart(4));
            reed.Guest.SendHits(now, reed.Body);
            CollectionAssert.AreEquivalent(new[] { (OnPart(4), 10), (OnPart(1), 4), (OnPart(2), 4), (OnPart(3), 4) }, struck);
            CollectionAssert.AreEqual(new[] { 4, 5 }, host.Jars.Select(jar => jar.HitsLeft));
            // Another that gets its number wears nothing.
            SetParts(Part(2), Part(3));
            SetParts(Part(1), Part(2), Part(3));
            CollectionAssert.AreEqual(new[] { OnPart(2) }, host.Jars.Select(jar => jar.On));
            host.SetBoss(host.BossNow(Uncle.Number).Value.In(BossPhase.Lost, now));
            Assert.IsEmpty(host.Jars);
        }

        [Test]
        public void ABossWhoSleepsOrIsBeatenByTheGlassWearsNone([Values] bool beaten)
        {
            Pc reed = Glazier();
            if (beaten)
                HushFights();
            else
                host.SetBoss(new BossState(Hush.Number, HushStands, BossPhase.Waiting, now, 1, 500, 0));
            host.SeeBoss(Hush.Number, new Body(163, Ground + 1.6f, 2.4f, 3.2f), null);
            int struck = 0;
            host.BossStruck = (target, player, damage) =>
            {
                struck++;
                if (beaten)
                    host.SetBoss(Now.In(BossPhase.Beaten, now));
                return damage;
            };
            Fight(0.5);
            ThrowsAt(reed, HitTarget.Boss(Hush.Number));
            Assert.AreEqual((1, 0), (struck, host.Jars.Count));
        }

        [TestCase("leaves", true)]
        [TestCase("starts again", true)]
        [TestCase("falls", false)]
        public void ItEndsWhenItsPlayerLeavesOrStartsAgainButNotWhenTheyFall(string what, bool ends)
        {
            Pc friend = Joined(2, 158.5f), wick = Glazier(), reed = Joined(3, 161, Armed(ItemKind.UnderGlass));
            int mob = Dummy(163), other = Dummy(164);
            Fight(0.5);
            ThrowsAt(reed, HitTarget.Mob(mob));
            Fight(0.5);
            Assert.AreEqual((1, 3), (caught.Count, friend.Guest.Jars.Single().Player));
            ThrowsAt(wick, other);
            Assert.IsTrue(host.IsCaught(other));
            if (what == "leaves")
                Leave(reed);
            else
                host.Hurt(3, 10_000, HurtFrom.Mob);
            if (what == "starts again")
                host.StartAgain(new[] { 3 });
            Fight(0.5);
            Assert.AreEqual((ends ? 1 : 0, ends ? 1 : 2), (fell.Count, friend.Guest.Jars.Count));
            Assert.AreEqual(ends ? MobAct.Rests : MobAct.InJar, friend.Guest.Mobs[mob].Act);
            Assert.AreEqual(MobAct.InJar, friend.Guest.Mobs[other].Act);
            Assert.AreEqual(HitTarget.Mob(other), friend.Guest.Jars.Single(jar => jar.Player == wick.Player).On);
        }

        [Test]
        public void WhoIsBeatenInAJarStillRingsAndNothingOfItIsKept([Values] bool byTheGlass)
        {
            Pc reed = Glazier();
            int mob = Dummy(163, byTheGlass ? 21 : 31), other = Dummy(165);
            Fight(0.5);
            ThrowsAt(reed, mob);
            if (!byTheGlass)
            {
                Fight(0.3);
                Strikes(reed, mob);
            }
            Assert.AreEqual((false, 0, byTheGlass ? 0 : 1, byTheGlass ? 0 : 4), (Mobs.Has(mob), host.Jars.Count, caught.Count, Lost(other)));
            Fight(7);
            Assert.AreEqual(0, fell.Count);
            // Its player may throw the next one at once.
            ThrowsAt(reed, other);
            Assert.AreEqual(other, caught.Last().Mob);
        }

        [Test]
        public void ARingBeatsWhoHasNoMoreHealthAndGoesOnToTheNext()
        {
            Pc reed = Glazier();
            int mob = Dummy(163), weak = Dummy(165, 3), other = Dummy(165.2f);
            Fight(0.5);
            ThrowsAt(reed, mob);
            Strikes(reed, mob);
            Assert.AreEqual((false, 4), (Mobs.Has(weak), Lost(other)));
        }

        [Test]
        public void ARingSkipsWhoDisappearsDuringAnEarlierHit()
        {
            Pc reed = Glazier();
            int mob = Dummy(163), first = Dummy(164), gone = Dummy(165), last = Dummy(166);
            Fight(0.5);
            ThrowsAt(reed, mob);
            host.MobStruck += (hit, player, damage) =>
            {
                if (hit == first)
                    host.MobTakenAway(gone);
            };
            Strikes(reed, mob);
            Assert.AreEqual((4, false, 4), (Lost(first), Mobs.Has(gone), Lost(last)));
        }

        [Test]
        public void WhoHearsThatItIsCaughtMayTakeItAway()
        {
            Pc reed = Glazier();
            int mob = Dummy(163);
            host.MobCaught += one => host.MobTakenAway(one);
            Fight(0.5);
            ThrowsAt(reed, mob);
            Fight(0.5);
            Assert.AreEqual((1, 0, false), (caught.Count, host.Jars.Count, Mobs.Has(mob)));
        }

        [Test]
        public void AGateStopsARingAndAnOpenOneTakesMore()
        {
            Pc reed = Glazier();
            int mob = Dummy(163), gate = Dummy(165), open = Dummy(165);
            Fight(0.5);
            ThrowsAt(reed, mob);
            host.IsGuarded = (one, from) => one == gate && from.X < 165;
            Assert.IsTrue(host.Weapons.Doors.TryOpen(open, false, now));
            var seen = MobHitsOf(reed);
            Strikes(reed, mob);
            Assert.AreEqual((0, 5), (Lost(gate), Lost(open)));
            CollectionAssert.AreEquivalent(new[] { (mob, false), (gate, true), (open, false) }, seen.Select(one => (one.Mob, one.Blocked)));
        }

        [Test]
        public void ARingComesFromTheJarForABareBack([Values] bool fromBehind)
        {
            Pc reed = Glazier();
            int mob = Dummy(163), ram = Ram(166.5f, facesRight: fromBehind);
            Fight(0.5);
            ThrowsAt(reed, mob);
            int before = Mobs[ram].Health;
            Strikes(reed, mob);
            Assert.AreEqual(Mob.Of(MobKind.HillRam).DamageFrom(4, fromBehind), before - Mobs[ram].Health);
        }

        [Test]
        public void AHelpersHitRingsToo()
        {
            Pc reed = Glazier(160.5f);
            CallKettle(reed);
            int mob = Dummy(162.2f), over = Dummy(162.2f, up: 4);
            ThrowsAt(reed, mob);
            Assert.AreEqual(1, caught.Count);
            for (double end = now + 4; host.Jars.Single().HitsLeft == 5 && now < end;)
                PlayATick();
            Assert.AreEqual((4, 4), (host.Jars.Single().HitsLeft, Lost(over)));
        }

        [Test]
        public void NeitherAThreadNorJellyMovesWhoIsCaught()
        {
            Pc friend = Joined(2, 161);
            Pc reed = Glazier();
            int mob = Dummy(163);
            Fight(0.5);
            ThrowsAt(reed, mob);
            Fight(0.5);
            Shoot(reed, mob);
            Assert.AreEqual(0, pushes.Count);
            int pulls = 0;
            host.Pulled += (end, by) => pulls++;
            Assert.AreEqual(Refusal.None, friend.Guest.Pull(ThreadEnd.OnMob(mob), friend.Body));
            Fight(0.3);
            Assert.AreEqual(Refusal.NotYet, LastAnswer(friend));
            Assert.AreEqual(0, pulls);
            Assert.AreEqual((0, MobAct.InJar), (fell.Count, Mobs[mob].Act));
            Fight(6);
            Shoot(reed, mob);
            Assert.AreEqual(1, pushes.Count, "free, it is pushed as always");
        }

        // ---- Dragging it

        // Caught at 163, and dragged from there by the Host's own player.
        private int CaughtAndHeldFrom(Pc pc, float x, float up = 0.4f)
        {
            int mob = Dummy(163);
            Fight(0.5);
            ThrowsAt(pc, mob);
            StandsAt(pc, x, Ground + up);
            Assert.AreEqual(Refusal.None, pc.Guest.Hold(ThreadEnd.OnMob(mob), pc.Body));
            Assert.AreEqual(ThreadEnd.OnMob(mob), host.ThreadOf(pc.Player));
            return mob;
        }

        [TestCase(156, 158)]
        [TestCase(170, 168)]
        public void AThreadDragsTheJar6ASecondUntilItIs2Away(float from, float to)
        {
            Pc friend = Joined(2, 158.5f), reed = Glazier();
            int mob = CaughtAndHeldFrom(reed, from);
            double since = Mobs[mob].Since;
            Ticks(25);
            Assert.AreEqual(163 + Math.Sign(from - 163) * 3, Mobs[mob].X, 0.01f);
            Ticks(40);
            Assert.AreEqual((MobAct.InJar, since, 21, 5), (Mobs[mob].Act, Mobs[mob].Since, Lost(mob), host.Jars.Single().HitsLeft));
            Assert.AreEqual(to, Mobs[mob].X, 0.01f);
            Assert.AreEqual(Ground + 0.6f, Mobs[mob].Y, 1e-3f);
            Ticks(20);
            AssertTheSameMobs(friend);
            Fight(6);
            Assert.AreEqual((1, MobAct.Rests), (fell.Count, Mobs[mob].Act));
            Assert.AreEqual(to, Mobs[mob].X, 0.01f, "it is free where it was dragged to");
        }

        [Test]
        public void ItGoesUpAStepOf1([Values] bool half)
        {
            Pc reed = Glazier();
            for (int x = 150; x <= 160; x++)
                truth[new Spot(x, Ground)] = new Block(BlockKind.Stone, half ? BlockShape.Half : BlockShape.Full);
            int mob = CaughtAndHeldFrom(reed, 156, 5);
            Ticks(60);
            Assert.AreEqual(158, Mobs[mob].X, 0.01f);
            Assert.AreEqual(Ground + 0.6f + (half ? 0.5f : 1), Mobs[mob].Y, 1e-3f);
        }

        // From high over the wall its holder sees it all the time.
        [TestCase("two high")]
        [TestCase("under a ceiling")]
        [TestCase("door")]
        public void NothingHigherAndNothingWithoutRoomIsAStep(string what)
        {
            Pc reed = Glazier();
            if (what == "door")
                objects.Put(new WorldObject(ObjectKind.Door, new Spot(160, Ground)));
            else
                Wall(160, Ground, what == "two high" ? Ground + 1 : Ground);
            if (what == "under a ceiling")
                Wall(159, Ground + 2, Ground + 2);
            int mob = CaughtAndHeldFrom(reed, 159.5f, 9);
            if (what == "under a ceiling")
                Wall(160, Ground + 2, Ground + 2);
            Ticks(20);
            Assert.That(Mobs[mob].X, Is.InRange(161.77f, 161.93f));
            Assert.AreEqual(Ground + 0.6f, Mobs[mob].Y, 1e-3f);
        }

        [Test]
        public void ItFallsIntoAGapAndTheThreadLetsGoOfWhatItsHolderDoesNotSee()
        {
            Pc reed = Glazier();
            for (int x = 158; x <= 161; x++)
                Wall(x, Ground - 3, Ground - 1);
            int mob = CaughtAndHeldFrom(reed, 156);
            for (int x = 158; x <= 161; x++)
                for (int y = Ground - 3; y < Ground; y++)
                    truth[new Spot(x, y)] = default;
            Ticks(60);
            Assert.AreEqual(Ground - 3 + 0.6f, Mobs[mob].Y, 1e-3f);
            Assert.That(Mobs[mob].X, Is.InRange(161f, 161.25f));
            Assert.IsTrue(host.ThreadOf(1).IsNothing);
            Assert.IsTrue(host.IsCaught(mob));
        }

        [TestCase(173.5f, false)]
        [TestCase(172.5f, true)]
        public void AThreadLongerThan10LetsGo(float x, bool holds)
        {
            Pc reed = Glazier();
            int mob = CaughtAndHeldFrom(reed, 172);
            // They run on.
            StandsAt(reed, x, Ground + 0.4f);
            Ticks(1);
            Assert.AreEqual(!holds, host.ThreadOf(1).IsNothing);
            Assert.AreEqual(holds, Mobs[mob].X > 163.05f);
        }

        [Test]
        public void OfTwoThreadsTheFirstCounts()
        {
            Pc reed = Glazier(), wick = Glazier(160.5f, 2);
            int mob = CaughtAndHeldFrom(wick, 170);
            Ticks(2);
            StandsAt(reed, 156, Ground + 0.4f);
            Assert.AreEqual(Refusal.None, reed.Guest.Hold(ThreadEnd.OnMob(mob), reed.Body));
            Ticks(20);
            float there = Mobs[mob].X;
            Assert.Greater(there, 165);
            wick.Guest.LetGo(wick.Body);
            Ticks(10);
            Assert.Less(Mobs[mob].X, there - 1);
        }

        [Test]
        public void AHatCannotBeDragged()
        {
            Pc reed = Glazier();
            int ram = Ram(164.2f, facesRight: false);
            Fight(0.5);
            ThrowsAt(reed, ram);
            StandsAt(reed, 158, Ground + 0.4f);
            Assert.AreEqual(Refusal.None, reed.Guest.Hold(ThreadEnd.OnMob(ram), reed.Body));
            Ticks(20);
            Assert.AreEqual((1, 164.2f), (host.Jars.Count, Mobs[ram].X));
        }

        [Test]
        public void ItRunsIntoItsFriendsAndThatIsNoRing()
        {
            Pc reed = Glazier(), wick = Glazier(161, 2);
            int friend = Dummy(160), warns = Dummy(159.5f), gate = Dummy(160), other = Dummy(163, up: 3);
            host.IsGuarded = (mob, from) => mob == gate;
            // The jar is Reed's, and Wick drags it.
            int jar = Dummy(163);
            Fight(0.5);
            ThrowsAt(reed, jar);
            Mobs.Set(warns, Mobs[warns].Doing(MobAct.Warns, now));
            StandsAt(wick, 156, Ground + 0.4f);
            var struck = new List<(int, int, int)>();
            host.MobStruck += (mob, player, damage) => struck.Add((mob, player, damage));
            var seen = MobHitsOf(reed);
            Assert.AreEqual(Refusal.None, wick.Guest.Hold(ThreadEnd.OnMob(jar), wick.Body));
            Ticks(60);
            CollectionAssert.AreEquivalent(new[] { (friend, false), (warns, false), (gate, true) }, seen.Select(one => (one.Mob, one.Blocked)));
            Assert.AreEqual(158, Mobs[jar].X, 0.01f);
            CollectionAssert.AreEqual(new[] { (friend, 2, 10), (warns, 2, 10) }, struck);
            (int whom, MobPush push) = pushes.Single();
            Assert.AreEqual((friend, 160f, false), (whom, push.FromX, push.Right));
            Assert.AreEqual(158, push.ToX, 1e-3f);
            Assert.AreEqual((5, 21, 0), (host.Jars.Single().HitsLeft, Lost(jar), Lost(other)));
        }

        [Test]
        public void TheSameFriendIsHitOnceASecondAndAnotherJarDoesNotRing([Values] bool inAJar)
        {
            Pc reed = Glazier(), wick = Glazier(161, 2);
            int friend = Dummy(163);
            Fight(0.5);
            if (inAJar)
                ThrowsAt(wick, friend);
            int before = Lost(friend), jar = CaughtAndHeldFrom(reed, 154);
            for (int i = 0; i < 65; i++)
            {
                // It is always in the way.
                if (!inAJar)
                    Mobs.Set(friend, Mobs[friend].At(Mobs[jar].X, Mobs[jar].Y, true));
                PlayATick();
            }
            Assert.AreEqual(156, Mobs[jar].X, 0.01f);
            Assert.AreEqual((inAJar ? 10 : 20, inAJar ? 0 : 2), (Lost(friend) - before, pushes.Count));
            Assert.IsTrue(host.Jars.All(one => one.HitsLeft == 5));
        }

        [Test]
        public void WhatIsNoListOfJarsIsNotHeard()
        {
            Pc reed = Joined(1, 161, Armed(ItemKind.UnderGlass));
            int mob = Dummy(163);
            Fight(0.5);
            ThrowsAt(reed, HitTarget.Mob(mob));
            Fight(0.5);
            JarState jar = reed.Guest.Jars.Single();
            byte[] told = reed.ToGuest.Sent.Last(message => message[0] == JarsMessage);
            // The number of the list, how many, what it is on, its number, its player.
            var sixHits = (byte[])told.Clone();
            sixHits[12] = 6;
            reed.Guest.Hear(sixHits);
            // Nobody and these three have no part, the byte after the number of a Mob. All else is as it should be.
            foreach (HitOn none in new[] { (HitOn)0, HitOn.Snare, HitOn.Roller, HitOn.LostThing })
            {
                byte[] wrong = told.Take(7).Concat(told.Skip(8)).ToArray();
                wrong[2] = (byte)none;
                reed.Guest.Hear(wrong);
                Assert.AreEqual(jar, reed.Guest.Jars.Single(), $"{none}");
            }
            for (int length = 1; length < told.Length; length++)
                reed.Guest.Hear(told.Take(length).ToArray());
            reed.Guest.Hear(told.Append((byte)0).ToArray());
            Assert.AreEqual(jar, reed.Guest.Jars.Single());
            // No Mob does what has no name.
            byte[] act = reed.ToGuest.Sent.Last(message => message[0] == 75 && message[ActOfAMob] == (byte)MobAct.InJar);
            foreach (byte none in new byte[] { (byte)MobAct.Bows + 1, 255 })
            {
                var wrong = (byte[])act.Clone();
                wrong[ActOfAMob] = none;
                reed.Guest.Hear(wrong);
                Assert.AreEqual(MobAct.InJar, reed.Guest.Mobs[mob].Act, $"{none}");
            }
        }

        [Test]
        public void ARingReachesTheLegsOfAKindShadeWhoseHeadIsTooHigh()
        {
            Pc reed = Glazier();
            int mob = Dummy(163), bird = Bird(167.2f);
            Mobs.Set(bird, Mobs[bird].With(60_000));
            Fight(0.5);
            ThrowsAt(reed, mob);
            var struck = new List<int>();
            host.MobStruck += (which, player, damage) => struck.Add(which);
            Strikes(reed, mob);
            // Hit while it waits, it flies away at once.
            CollectionAssert.AreEquivalent(new[] { mob, bird }, struck);
        }

        [Test]
        public void ADraggedJarRunsIntoTheLegsOfAKindShade()
        {
            Pc reed = Glazier();
            int bird = Bird(166);
            Mobs.Set(bird, Mobs[bird].With(60_000));
            int mob = CaughtAndHeldFrom(reed, 170);
            var struck = new List<int>();
            host.MobStruck += (which, player, damage) => struck.Add(which);
            Ticks(25);
            Assert.AreEqual(166, Mobs[mob].X, 0.01f);
            CollectionAssert.AreEqual(new[] { bird }, struck);
        }
    }
}
