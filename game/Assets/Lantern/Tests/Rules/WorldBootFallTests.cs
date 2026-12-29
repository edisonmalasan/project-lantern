using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // What the big boot of The Other Boot hits on its way down (2S-3): docs/sandbox/ticket-boot.md, section 3.
    public sealed partial class WorldMessagesTests
    {
        // The toe of a kick to the right from 160.5. With one kick the sole reaches from 160.9 to 162.9.
        private const float BootToe = 161.9f;

        // The last of so many kicks was at the time that it gives. None of them hits anybody.
        private double KicksTheAir(Pc pc, int times = 1)
        {
            for (int kick = 1; kick <= times; kick++)
            {
                if (kick > 1)
                    TickAt(now + 0.34);
                Kicks(pc);
            }
            return now;
        }

        // From just before it leaves the ceiling to just after it is down.
        private void BootComesDown(double kicked, bool inOneTick = false, Action everyTick = null)
        {
            TickAt(kicked + 0.59);
            for (int step = 0; step < (inOneTick ? 0 : 13); step++)
            {
                TickAt(kicked + 0.6 + 0.0165 * step);
                everyTick?.Invoke();
            }
            TickAt(kicked + 0.85);
            everyTick?.Invoke();
        }

        // Whom boots hit on bosses, in this order.
        private List<(HitTarget On, int Player, int Damage)> BootOnBosses()
        {
            var struck = new List<(HitTarget, int, int)>();
            host.BossStruck = (target, player, damage) =>
            {
                struck.Add((target, player, damage));
                return damage;
            };
            return struck;
        }

        private static Body Thin(float x, float up, float wide = 0.4f) => new Body(x, Ground + up, wide, 0.02f);

        // So many thin things on Great-Uncle Gulp's green, each a body of its own.
        private List<(HitTarget On, int Player, int Damage)> ThinUnderTheBoot(params Body[] things)
        {
            HeFights();
            SetParts(things.Select((_, i) => Part(i + 1)).ToArray());
            for (int i = 0; i < things.Length; i++)
                host.SeeBossPart(Uncle.Number, i + 1, things[i]);
            return BootOnBosses();
        }

        [Test]
        public void TheFallingBootHitsAThinTargetOnceHoweverTheTicksFall([Values(1, 8)] int kicks, [Values] bool inOneTick)
        {
            Pc wick = Kicker(true);
            // The others are beside the sole of one kick.
            var struck = ThinUnderTheBoot(Thin(BootToe, 2), Thin(BootToe + 2.2f, 1), Thin(BootToe - 2.2f, 1));
            double kicked = KicksTheAir(wick, kicks);
            var when = new List<double>();
            BootComesDown(kicked, inOneTick, () =>
            {
                if (struck.Count > when.Count)
                    when.Add(now - kicked);
            });
            var expected = new List<(HitTarget, int, int)> { (OnPart(1), 9, 16 * kicks) };
            if (kicks == 8)
                expected.AddRange(new[] { (OnPart(2), 9, 128), (OnPart(3), 9, 128) });
            CollectionAssert.AreEqual(expected, struck);
            if (!inOneTick)
                Assert.AreEqual(0.7, when[0], 0.02, "halfway down, and not before");
            TickAt(now + 1);
            Assert.AreEqual(expected.Count, struck.Count, "nothing stays there");
        }

        [Test]
        public void WhoGetsOutBeforeTheBootArrivesIsNotHitAndWhoComesUnderItIs()
        {
            Pc wick = Kicker(true);
            int leaves = Dummy(BootToe), comes = Dummy(170), late = Dummy(175);
            double kicked = KicksTheAir(wick);
            TickAt(kicked + 0.65);
            Assert.AreEqual(60_000, Mobs[leaves].Health, "nor for standing in the shadow");
            Mobs.Set(leaves, Mobs[leaves].At(180, Ground + 0.6f, true));
            Mobs.Set(comes, Mobs[comes].At(BootToe, Ground + 0.6f, true));
            TickAt(kicked + 0.79);
            Mobs.Set(comes, Mobs[comes].At(180, Ground + 0.6f, true));
            TickAt(kicked + 0.81);
            Mobs.Set(late, Mobs[late].At(BootToe, Ground + 0.6f, true));
            TickAt(kicked + 0.9);
            Assert.AreEqual((60_000, 60_000 - 16, 60_000), (Mobs[leaves].Health, Mobs[comes].Health, Mobs[late].Health));
        }

        [Test]
        public void OverAGapTheBootEndsFourBlocksUnderTheToe([Values] bool inOneTick)
        {
            for (int x = 155; x < 170; x++)
                for (int y = Ground - 8; y < Ground; y++)
                    truth[new Spot(x, y)] = default;
            Pc wick = Kicker(true);
            // The toe is 0.4 over the ground that was there.
            var struck = ThinUnderTheBoot(Thin(BootToe, -3.5f), Thin(BootToe, -3.7f));
            BootComesDown(KicksTheAir(wick), inOneTick);
            Assert.AreEqual(OnPart(1), struck.Single().On);
        }

        [Test]
        public void TheBootHitsNobodyBehindAShutDoor([Values] bool isShut)
        {
            Pc wick = Kicker(true);
            if (isShut)
                objects.Put(new WorldObject(ObjectKind.Door, new Spot(162, Ground)));
            var struck = ThinUnderTheBoot(Thin(162.5f, 1));
            BootComesDown(KicksTheAir(wick));
            Assert.AreEqual(isShut ? 0 : 1, struck.Count);
        }

        [Test]
        public void ALowCeilingShortensTheBootsWayAndNothingElse()
        {
            truth[new Spot(161, Ground + 2)] = new Block(BlockKind.Stone);
            Pc wick = Kicker(true);
            var struck = ThinUnderTheBoot(Thin(162.5f, 2.5f), Thin(162.5f, 1));
            double kicked = KicksTheAir(wick);
            TickAt(kicked + 0.69);
            Assert.IsEmpty(struck, "it is slower");
            TickAt(kicked + 0.71);
            Assert.AreEqual((OnPart(2), 9, 16), struck.Single());
        }

        [Test]
        public void WhatIsBuiltUnderAFallingBootStopsItThere([Values] bool isADoor)
        {
            // It goes through this, and still ends on what comes under it.
            truth[new Spot(161, Ground + 2)] = new Block(BlockKind.Stone, BlockShape.Platform);
            Pc wick = Kicker(true), friend = JoinedHere(2, 158.5f, Armed());
            var struck = ThinUnderTheBoot(Thin(161.3f, 2.3f), Thin(161.3f, 0.5f));
            double kicked = KicksTheAir(wick);
            TickAt(kicked + 0.62);
            // It is 3.6 high. This reaches up to 2 or 3.
            if (isADoor)
                objects.Put(new WorldObject(ObjectKind.Door, new Spot(162, Ground)));
            else
                truth[new Spot(162, Ground + 1)] = new Block(BlockKind.Stone);
            TickAt(kicked + 0.64);
            Assert.IsNotNull(host.BootsOf(9).Falling);
            TickAt(kicked + 0.71);
            Assert.IsTrue(host.BootsOf(9).AreNone);
            Assert.IsTrue(friend.Guest.BootsOf(9, now).AreNone, "all hear of it");
            TickAt(kicked + 0.9);
            CollectionAssert.AreEqual(new[] { (OnPart(1), 9, 16) }, struck);
        }

        [Test]
        public void WhatIsDugAwayUnderAFallingBootMakesItsWayNoLonger()
        {
            Pc wick = Kicker(true);
            var struck = ThinUnderTheBoot(Thin(BootToe, -0.5f), Thin(BootToe, 0.1f));
            double kicked = KicksTheAir(wick);
            TickAt(kicked + 0.62);
            for (int x = 160; x < 164; x++)
                truth[new Spot(x, Ground - 1)] = default;
            for (double after = 0.64; after < 1; after += 0.02)
                TickAt(kicked + after);
            Assert.AreEqual(OnPart(2), struck.Single().On);
        }

        [Test]
        public void ASlopeOrAPlatformThatWasThereDoesNotStopTheBoot()
        {
            truth[new Spot(162, Ground)] = new Block(BlockKind.Stone, BlockShape.RisesRight);
            truth[new Spot(161, Ground + 2)] = new Block(BlockKind.Stone, BlockShape.Platform);
            Pc wick = Kicker(true);
            var struck = ThinUnderTheBoot(Thin(161.3f, 0.5f));
            double kicked = KicksTheAir(wick);
            BootComesDown(kicked);
            Assert.AreEqual(1, struck.Count);
        }

        // ---- Bodies and parts

        [Test]
        public void TheBootHitsABodyOrItsWeakPartWhicheverItMeetsFirst([Values] bool inOneTick)
        {
            Pc wick = Kicker(true);
            HeFights();
            // 4 and 6 are out of the second one, 5 out of himself. 7 is out of the third.
            SetParts(Part(1), Part(2), Part(3), Part(4, 0, kind: 2), Part(5, 0, kind: 2), Part(6, 0, kind: 2), Part(7, 0, kind: 2));
            for (int number = 1; number <= 3; number++)
                host.SeeBossPart(Uncle.Number, number, LittleAt(162));
            // As high as the body is.
            host.SeeBossPart(Uncle.Number, 6, new Body(162, Ground + 2.5f, 1, 1), 2);
            host.SeeBossPart(Uncle.Number, 4, new Body(162, Ground + 2.5f, 1, 1), 2);
            // Lower than he is, and higher than the third.
            host.SeeBossPart(Uncle.Number, 5, new Body(162, Ground + 2, 1, 1), 0);
            host.SeeBossPart(Uncle.Number, 7, new Body(162, Ground + 3, 1, 1), 3);
            host.SeeBoss(Uncle.Number, LittleAt(162), null);
            var struck = BootOnBosses();
            BootComesDown(KicksTheAir(wick), inOneTick);
            CollectionAssert.AreEquivalent(new[] { OnPart(1), OnPart(4), OnPart(7), HitTarget.Boss(Uncle.Number) }, struck.Select(one => one.On));
            Assert.AreEqual(OnPart(7), struck[0].On);
            Assert.IsTrue(struck.All(one => one.Damage == 16 && one.Player == 9));
        }

        [Test]
        public void ABulgeThatBurstsUnderTheBootSaysWhoseItWas([Values] bool inOneTick)
        {
            Pc wick = Kicker(true);
            HeFights();
            SetParts(Part(2), Part(4, 0, kind: 2));
            host.SeeBossPart(Uncle.Number, 2, LittleAt(162));
            host.SeeBossPart(Uncle.Number, 4, new Body(162, Ground + 2.5f, 1, 1), 2);
            var struck = new List<HitTarget>();
            host.BossStruck = (target, player, damage) =>
            {
                struck.Add(target);
                SetParts(Part(2));
                return damage;
            };
            BootComesDown(KicksTheAir(wick), inOneTick);
            CollectionAssert.AreEqual(new[] { OnPart(4) }, struck);
        }

        [Test]
        public void TheBootHitsTheOldBossPartOrTheBoss([Values] bool isOpen)
        {
            Pc wick = Kicker(true);
            HushFights();
            var body = new Body(162, Ground + 1.5f, 2.4f, 3);
            host.SeeBoss(Hush.Number, body, isOpen ? new Body(162, Ground + 2.5f, 1, 1) : (Body?)null);
            var struck = BootOnBosses();
            BootComesDown(KicksTheAir(wick));
            Assert.AreEqual(isOpen ? HitTarget.BossPart(Hush.Number) : HitTarget.Boss(Hush.Number), struck.Single().On);
        }

        [Test]
        public void TheHalvesOfACamelGetNothingMoreFromTheSameBoot([Values] bool inOneTick)
        {
            Pc wick = Kicker(true);
            int camel = CamelAt(BootToe);
            Mobs.Set(camel, Mobs[camel].With(50).Doing(MobAct.Tight, now));
            BootComesDown(KicksTheAir(wick), inOneTick);
            Assert.IsFalse(Mobs.Has(camel));
            Assert.AreEqual((2, 50 - 16), (Mobs.Ids.Count(), Mobs.Ids.Sum(half => Mobs[half].Health)));
        }

        [Test]
        public void TheBootOnTheButtonsOfACamelEndsItsPull()
        {
            Pc wick = Kicker(true);
            int camel = CamelAt(BootToe);
            Mobs.Set(camel, Mobs[camel].With(60_000).Doing(MobAct.Tight, now));
            BootComesDown(KicksTheAir(wick));
            Assert.AreEqual((60_000 - 16, MobAct.Rests), (Mobs[camel].Health, Mobs[camel].Act));
        }

        [Test]
        public void TheBootHitsAKindShadeOnceOnWhatItMeetsFirst([Values] bool inOneTick)
        {
            Pc wick = Kicker(true);
            int bird = Bird(BootToe);
            // Its head is down: it counts double, and its legs are higher.
            Mobs.Set(bird, Mobs[bird].With(60_000).Doing(MobAct.Rests, now));
            var struck = new List<int>();
            host.MobStruck += (mob, player, damage) => struck.Add(damage);
            BootComesDown(KicksTheAir(wick), inOneTick);
            CollectionAssert.AreEqual(new[] { 16 }, struck);
        }

        // ---- How much

        [Test]
        public void OpenAndWeakSpotsCountForTheBoot()
        {
            Pc wick = Kicker(true);
            int open = Dummy(162.2f), shut = Dummy(162.2f);
            int breaths = Mobs.Add(new MobState(MobKind.NineBreaths, 162, Ground + 0.5f, true).With(60_000).Doing(MobAct.Rests, now));
            // The middle of the sole is behind the one and before the other.
            int back = Ram(162.5f, true), front = Ram(162.5f, false);
            double kicked = KicksTheAir(wick, 2);
            TickAt(kicked + 0.59);
            Assert.IsTrue(host.Weapons.Doors.TryOpen(open, false, now));
            TickAt(kicked + 0.85);
            CollectionAssert.AreEqual(new[] { 40, 32, 64, 48, 32 }, new[] { open, shut, breaths, back, front }.Select(mob => 60_000 - Mobs[mob].Health));
        }

        [Test]
        public void TheFallingBootPaysAndPushesNothingAndSpendsNoSplinter()
        {
            Pc wick = Kicker(true);
            int mob = Dummy(BootToe);
            host.GiveLight(9, -3);
            double kicked = KicksTheAir(wick);
            TickAt(kicked + 0.59);
            for (int i = 0; i < 2; i++)
                host.Weapons.Marks.Plant(HitTarget.Mob(mob), new Splinter(9, ItemKind.Icicle, now, now + 4), Icicle.MostInOne);
            int light = Life(9).Light;
            TickAt(kicked + 0.85);
            Assert.AreEqual((60_000 - 16, 2, light, 0), (Mobs[mob].Health, In(mob).Count, Life(9).Light, pushes.Count));
            Assert.IsTrue(host.BootsOf(9).AreNone, "nor does it cast another");
            CollectionAssert.AreEqual(new[] { 9 }, host.TakingPart.Of(mob, now));
            // The clock of pushes is still free.
            Kicks(wick, mob);
            Assert.AreEqual(1, pushes.Count);
        }

        [Test]
        public void WhatIsHiddenOrSleepsOrAFriendIsNotHitByTheBoot()
        {
            Pc wick = Kicker(true), friend = JoinedHere(2, BootToe, Armed());
            int hidden = Dummy(BootToe);
            Mobs.Set(hidden, Mobs[hidden].Doing(MobAct.Hidden, now));
            host.SetBoss(Hanging);
            host.SeeBoss(Hush.Number, new Body(162, Ground + 1.5f, 2.4f, 3), new Body(162, Ground + 2.5f, 1, 1));
            var struck = BootOnBosses();
            int health = Life(2).Health;
            BootComesDown(KicksTheAir(wick));
            Assert.AreEqual((60_000, 0, health), (Mobs[hidden].Health, struck.Count, Life(2).Health));
            Assert.AreEqual(BossPhase.Waiting, Now.Phase);
        }

        [Test]
        public void AGateIsAskedOnceAndFromAboveTheBoot()
        {
            Pc wick = Kicker(true);
            // It guards the side where the middle of the sole is.
            int gulp = GateGulp(161.5f);
            BootComesDown(KicksTheAir(wick));
            Assert.AreEqual(GateGulpHealth - 16, Mobs[gulp].Health);

            int guarded = Dummy(BootToe);
            var asked = new List<Body>();
            host.IsGuarded = (mob, from) =>
            {
                if (mob == guarded)
                    asked.Add(from);
                return mob == guarded;
            };
            BootComesDown(KicksTheAir(wick));
            Assert.AreEqual(60_000, Mobs[guarded].Health);
            Assert.AreEqual(BootToe, asked.Single().X, 1e-3);
            Assert.AreEqual(Ground + 4, asked.Single().Y, 1e-3);
        }

        [Test]
        public void TheBootEndsTheWalkOfAFourHump()
        {
            Pc wick = Kicker(true);
            int hump = Mobs.Add(new MobState(MobKind.FourHump, BootToe, Ground + 1.75f, true));
            BootComesDown(KicksTheAir(wick));
            Assert.IsFalse(Mobs.Has(hump));
        }

        // ---- Whose

        [Test]
        public void ABlowThatEndsItsPlayerEndsTheBootToo()
        {
            Pc wick = Kicker(true);
            int high = Dummy(BootToe, up: 1.6f), low = Dummy(BootToe);
            host.MobStruck += (mob, player, damage) => host.Hurt(9, 200, HurtFrom.Boss);
            BootComesDown(KicksTheAir(wick), inOneTick: true);
            Assert.AreEqual((60_000 - 16, 60_000), (Mobs[high].Health, Mobs[low].Health));
        }

        [Test]
        public void ABlowThatTakesTheNextOneAwayLetsTheBootGoOn()
        {
            Pc wick = Kicker(true);
            int high = Dummy(BootToe, up: 1.6f), gone = Dummy(BootToe, up: 1), low = Dummy(BootToe);
            host.MobStruck += (mob, player, damage) =>
            {
                if (mob == high)
                    host.MobTakenAway(gone);
            };
            BootComesDown(KicksTheAir(wick), inOneTick: true);
            Assert.AreEqual((60_000 - 16, false, 60_000 - 16), (Mobs[high].Health, Mobs.Has(gone), Mobs[low].Health));
        }

        [Test]
        public void MothsFlyToWhomTheBootHitLast()
        {
            Pc reed = Attacker(false, 160.5f, ItemKind.PorchLight, Boot);
            // The right side of the sole just reaches the far one.
            int near = Dummy(158.5f), far = Dummy(163.6f);
            HoldsLamp(reed);
            Fight(1);
            Kicks(reed);
            Fight(1.2);
            Assert.AreEqual(60_000 - 16, Mobs[far].Health);
            HoldsLamp(reed);
            Fight(2);
            Assert.AreEqual(60_000, Mobs[near].Health);
            Assert.Less(Mobs[far].Health, 60_000 - 16);
        }

        [Test]
        public void OnlyTheBootOfWhoStillPlaysLands()
        {
            Pc reed = Kicker(false), wick = Joined(9, 160.5f, Armed(Boot)), third = JoinedHere(3, 160.5f, Armed(Boot));
            int mob = Dummy(BootToe);
            Fight(0.5);
            var by = new List<(int, int)>();
            host.MobStruck += (_, player, damage) => by.Add((player, damage));
            foreach (Pc pc in new[] { reed, wick, third })
                Kicks(pc);
            Fight(0.34);
            Kicks(third);
            host.Hurt(1, 200, HurtFrom.Boss);
            Leave(wick);
            Fight(1.2);
            CollectionAssert.AreEqual(new[] { (3, 32) }, by);
            // Nobody hears of an old boot with the number of whoever left.
            Pc next = Joined(9, 160.5f, Armed(Boot));
            Fight(1);
            Assert.AreEqual((1, true), (by.Count, next.Guest.BootsOf(9, now).AreNone));
        }

        [Test]
        public void TheBootsOfAllLandOnOneBossEachWithItsOwnSize()
        {
            Pc reed = Kicker(false);
            Pc wick = JoinedHere(9, 160.5f, Armed(Boot)), second = Joined(2, 160.5f, Armed(Boot)), third = Joined(3, 160.5f, Armed(Boot));
            HushFights();
            host.SeeBoss(Hush.Number, new Body(162, Ground + 1.5f, 2.4f, 3), null);
            Fight(0.5);
            var struck = BootOnBosses();
            var kickers = new[] { reed, second, third, wick };
            for (int round = 0; round < 4; round++)
            {
                for (int i = round; i < 4; i++)
                    Kicks(kickers[i]);
                Fight(0.34);
            }
            Fight(1.2);
            CollectionAssert.AreEquivalent(new[] { (1, 16), (2, 32), (3, 48), (9, 64) }, struck.Select(one => (one.Player, one.Damage)));
        }

        [Test]
        public void AGuestsBootLandsWhereTheyKickedAndTheySayNothingOfIt()
        {
            Pc reed = Kicker(false), friend = Joined(2, 158.5f);
            int mob = Dummy(BootToe);
            Fight(0.5);
            Blow kick = Kicks(reed);
            Fight(0.1);
            Swing(reed, dirX: -1);
            MoveKicker(reed, 175);
            Fight(0.3);
            // They claim a hit of it themselves, too soon.
            var answers = AnswersOf(reed);
            Hit(reed, kick, HitTarget.Mob(mob), piece: 1);
            Fight(0.2);
            Assert.AreNotEqual(HitRefusal.None, answers.Single().Answer.Refusal);
            Assert.AreEqual(60_000, Mobs[mob].Health);
            Fight(1);
            Assert.AreEqual(60_000 - 16, Mobs[mob].Health);
            Assert.AreEqual(60_000 - 16, friend.Guest.Mobs[mob].Health);
        }

        // ---- Played again

        [Test]
        public void TheBootPlayedAgainStrikesAtOnceAndLeavesNothing([Values] bool isEmpty)
        {
            var left = new List<int>();
            for (int time = 0; time < 2; time++)
            {
                MakeWorld(320);
                Pc wick = Kicker(true), friend = Joined(2, 158.5f);
                // At the edge of the full width.
                int mob = isEmpty ? 0 : Dummy(BootToe + 3.2f);
                Fight(0.5);
                host.GiveLight(9, -3);
                int told = ToldOfBoots(friend), light = Life(9).Light, count = Mobs.Ids.Count();
                Body stands = wick.Body;
                host.DropsBoot(9, BootToe, Ground + 0.4f, 40);
                left.Add(isEmpty ? 0 : Mobs[mob].Health);
                Assert.AreEqual(isEmpty ? 0 : 60_000 - 40, left.Last());
                Fight(1);
                Assert.AreEqual((true, told, light, count, 0), (host.BootsOf(9).AreNone, ToldOfBoots(friend), Life(9).Light, Mobs.Ids.Count(), pushes.Count));
                Assert.AreEqual((left.Last(), stands), (isEmpty ? 0 : Mobs[mob].Health, wick.Body));
                // No room, no blow.
                host.DropsBoot(9, BootToe + 2, Ground - 0.5f, 40);
                Assert.AreEqual(left.Last(), isEmpty ? 0 : Mobs[mob].Health);
            }
            Assert.AreEqual(left[0], left[1]);
        }

        [Test]
        public void TheBootStrikesFromTheCentreOfTheClippedSoleAtRelease()
        {
            Pc wick = Kicker(true);
            int target = Dummy(161.5f);
            var origins = new List<Body>();
            host.IsGuarded = (mob, from) =>
            {
                if (mob == target)
                    origins.Add(from);
                return false;
            };
            TickAt(1);
            Kicks(wick);
            // Cut the right edge back from 162.9 to 162 and lower the ceiling.
            truth[new Spot(162, Ground)] = new Block(BlockKind.Stone);
            truth[new Spot(161, Ground + 3)] = new Block(BlockKind.Stone);
            TickAt(1.6);
            BootShadow sole = host.BootsOf(9).Falling.Value;
            Assert.AreEqual(161.45f, MiddleOfBoot(sole), 0.003);
            Assert.AreEqual(Ground + 3, sole.Top, 0.003);
            truth[new Spot(162, Ground)] = default;
            truth[new Spot(161, Ground + 3)] = default;
            MoveKicker(wick, 168);
            Kicks(wick);
            TickAt(1.85);
            Assert.AreEqual(161.45f, origins.Single().X, 0.003);
            Assert.AreEqual(Ground + 3, origins.Single().Y, 0.003);
        }
    }
}
