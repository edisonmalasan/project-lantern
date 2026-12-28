using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // Burning between the PCs (#82): who burns, by whose fire, and what everybody sees of it.
    public sealed partial class WorldMessagesTests
    {
        // Everything that fire takes from Mobs.
        private List<(int Mob, int? By, int Damage)> Burnt()
        {
            var burnt = new List<(int, int?, int)>();
            host.MobBurnt += (mob, by, damage) => burnt.Add((mob, by, damage));
            return burnt;
        }

        private void SetsAlight(Pc pc, HitTarget target)
        {
            host.GiveLight(pc.Player, 3);
            Hit(pc, ThrowsLight(pc, ItemKind.PocketCandle), target);
        }

        private static bool SeesItBurn(Pc pc, int mob, double at) => pc.Guest.Mobs[mob].Lasting.Burns(at);

        [Test]
        public void ABigFlameSetsAMobOnFireForEverybody([Values] bool isTheHosts)
        {
            Pc reed = Attacker(isTheHosts, 160.5f, ItemKind.PocketCandle), friend = Joined(2, 158.5f);
            int mob = Dummy(163), other = Dummy(156);
            var burnt = Burnt();
            int struck = 0;
            host.MobStruck += (which, player, damage) => struck++;
            host.LightWon += (player, light) => Assert.Fail("fire gives none");
            Fight(0.3);
            SetsAlight(reed, HitTarget.Mob(mob));
            Fight(0.4);
            foreach (Pc pc in new[] { reed, friend })
            {
                Assert.IsTrue(SeesItBurn(pc, mob, now));
                Assert.AreEqual((reed.Player, false), (pc.Guest.Mobs[mob].Lasting.BurnsBy, SeesItBurn(pc, other, now)));
            }
            Pc late = Joined(3, 159.5f);
            Assert.AreEqual(Mobs[mob].Lasting, late.Guest.Mobs[mob].Lasting);
            Fight(5);
            CollectionAssert.AreEqual(Enumerable.Repeat((mob, (int?)reed.Player, 1), 6), burnt);
            Assert.AreEqual((60_000 - 46, 60_000, 1), (Mobs[mob].Health, Mobs[other].Health, struck));
            Assert.IsFalse(SeesItBurn(friend, mob, now));
            foreach (Pc pc in new[] { reed, friend, late })
                AssertTheSameMobs(pc);
        }

        [Test]
        public void WhoeverMovesTheMobDoesNotPutItOut()
        {
            Pc reed = Joined(1, 160.5f, Armed(ItemKind.PocketCandle));
            int mob = Dummy(163);
            MobState before = Mobs[mob];
            SetsAlight(reed, HitTarget.Mob(mob));
            Fight(0.3);
            Mobs.Set(mob, before.At(163.5f, before.Y, false).Doing(MobAct.Warns, now, 160, Ground));
            Fight(0.3);
            Assert.IsTrue(Mobs[mob].Lasting.Burns(now));
            Assert.IsTrue(SeesItBurn(reed, mob, now));
            AssertTheSameMobs(reed);
        }

        [Test]
        public void TwoWhoLightTheSameMobDoNotMakeItBurnTwice()
        {
            Pc reed = Joined(1, 160.5f, Armed(ItemKind.PocketCandle)), friend = Joined(2, 165.5f, Armed(ItemKind.PocketCandle));
            int mob = Dummy(163);
            var burnt = Burnt();
            SetsAlight(reed, HitTarget.Mob(mob));
            SetsAlight(friend, HitTarget.Mob(mob));
            Fight(6);
            Assert.AreEqual(6, burnt.Sum(one => one.Damage));
            Assert.AreEqual(60_000 - 86, Mobs[mob].Health);
            Assert.AreEqual(1, burnt.Select(one => one.By).Distinct().Count(), "whose fire it is");
            Assert.AreEqual(burnt[0].By, Mobs[mob].Lasting.BurnsBy);
        }

        [Test]
        public void WhatDiesOfItWasBeatenByWhoseFireItIs([Values] bool hasFallen)
        {
            Pc reed = Joined(1, 160.5f, Armed(ItemKind.PocketCandle)), friend = Joined(2, 158.5f);
            int mob = Dummy(163, 43);
            var got = new List<int>();
            reed.Guest.Got += (which, coins, things) => got.Add(1);
            friend.Guest.Got += (which, coins, things) => got.Add(2);
            var ends = new List<MobEnd>();
            friend.Guest.MobGone += (which, last, how) => ends.Add(how);
            SetsAlight(reed, HitTarget.Mob(mob));
            Fight(0.5);
            if (hasFallen)
                host.Hurt(1, 100, HurtFrom.Boss);
            Assert.IsTrue(Mobs.Has(mob));
            Fight(2);
            Assert.IsFalse(Mobs.Has(mob));
            CollectionAssert.AreEqual(new[] { 1 }, got);
            CollectionAssert.AreEqual(new[] { MobEnd.Beaten }, ends);
        }

        [Test]
        public void ItBurnsOnWhenItsPlayerHasLeftAndWhoeverGetsTheirNumberHasNothingToDoWithIt()
        {
            Pc reed = Joined(1, 160.5f, Armed(ItemKind.PocketCandle)), friend = Joined(2, 158.5f);
            int mob = Dummy(163, 46);
            var burnt = Burnt();
            SetsAlight(reed, HitTarget.Mob(mob));
            Fight(0.3);
            Leave(reed);
            int got = 0;
            Pc next = Connect(1, 160.5f, NewCharacter("Wick"));
            next.Guest.Got += (which, coins, things) => got++;
            next.Guest.Join();
            Fight(5);
            Assert.IsFalse(Mobs.Has(mob));
            Assert.AreEqual(6, burnt.Sum(one => one.Damage));
            Assert.IsTrue(burnt.All(one => one.By == null));
            Assert.AreEqual(0, got);
        }

        [Test]
        public void WaterPutsItOut()
        {
            Pc reed = Joined(1, 160.5f, Armed(ItemKind.PocketCandle));
            int mob = Dummy(163);
            SetsAlight(reed, HitTarget.Mob(mob));
            Fight(1.6);
            int health = Mobs[mob].Health;
            Assert.Less(health, 60_000 - 40);
            host.PutOut(HitTarget.Mob(mob));
            Fight(4);
            Assert.AreEqual(health, Mobs[mob].Health);
            Assert.IsFalse(SeesItBurn(reed, mob, 0.001));
            Assert.DoesNotThrow(() => host.PutOut(HitTarget.Mob(999)));
        }

        [Test]
        public void AMobThatBecomesAThingOfTheLandscapeBurnsNoLonger()
        {
            Pc reed = Joined(1, 160.5f, Armed(ItemKind.PocketCandle));
            int mob = Dummy(163);
            SetsAlight(reed, HitTarget.Mob(mob));
            Fight(0.3);
            Mobs.Set(mob, Mobs[mob].Doing(MobAct.Thing, now));
            Fight(5);
            Assert.AreEqual((60_000 - 40, false), (Mobs[mob].Health, Mobs[mob].Lasting.Burns(0.001)));
        }

        [Test]
        public void NobodySetsAnythingOnFireByAHitThatIsNone()
        {
            Pc reed = Joined(1, 160.5f, Armed(ItemKind.PocketCandle));
            int near = Dummy(162.5f), far = Dummy(190), guarded = Dummy(158);
            host.IsGuarded = (mob, from) => mob == guarded;
            Blow small = Swing(reed, ItemKind.PocketCandle);
            Fight(0.2);
            Hit(reed, small, HitTarget.Mob(near));
            Fight(0.5);
            SetsAlight(reed, HitTarget.Mob(far));
            SetsAlight(reed, HitTarget.Mob(guarded));
            Fight(6);
            Assert.AreEqual((60_000 - 8, 60_000, 60_000), (Mobs[near].Health, Mobs[far].Health, Mobs[guarded].Health));
        }

        // ---- Bosses

        // Old Hush fights, and what his own code would hear.
        private List<(HitTarget Target, int? By, int Damage)> HushBurns()
        {
            HushFights();
            host.SeeBoss(Hush.Number, new Body(162, Ground + 1.5f, 2.4f, 3.2f), new Body(162, Ground + 1, 0.8f, 0.8f));
            var burnt = new List<(HitTarget, int?, int)>();
            host.BossBurnt += (target, by, damage) => burnt.Add((target, by, damage));
            return burnt;
        }

        [Test]
        public void ABossBurnsForHalfTheTimeWhicheverOfHimWasHit([Values] bool onHisPart)
        {
            Pc reed = Joined(1, 160.5f, Armed(ItemKind.PocketCandle)), friend = Joined(2, 158.5f);
            var burnt = HushBurns();
            int struck = 0;
            host.BossStruck = (target, player, damage) =>
            {
                struck++;
                return damage;
            };
            HitTarget him = HitTarget.Boss(Hush.Number);
            SetsAlight(reed, onHisPart ? HitTarget.BossPart(Hush.Number) : him);
            Fight(0.4);
            Pc late = JoinedHere(3, 157.5f, With());
            foreach (Pc pc in new[] { reed, friend, late })
            {
                BossFire fire = pc.Guest.BossFires.Single();
                Assert.AreEqual((him, 1, true), (fire.Target, fire.Lasting.BurnsBy, fire.Lasting.Burns(now)));
            }
            Fight(4);
            CollectionAssert.AreEqual(Enumerable.Repeat((him, (int?)1, 1), 3), burnt);
            Assert.AreEqual(1, struck);
            Assert.IsEmpty(friend.Guest.BossFires);
        }

        [Test]
        public void TheOneInABulgeBurnsThoughTheBlowBurstsTheBulge()
        {
            Pc reed = Joined(1, 160.5f, Armed(ItemKind.PocketCandle));
            ThreeLittleOnes();
            SetParts(Part(1), Part(2), Part(3), Part(4, 0, kind: 2));
            host.SeeBossPart(Uncle.Number, 4, new Body(162, Ground + 1, 1, 1), 1);
            host.BossStruck = (target, player, damage) =>
            {
                SetParts(Part(1), Part(2), Part(3));
                return damage;
            };
            var burnt = new List<(HitTarget, int)>();
            host.BossBurnt += (target, by, damage) => burnt.Add((target, damage));
            SetsAlight(reed, OnPart(4));
            Fight(3);
            CollectionAssert.AreEqual(Enumerable.Repeat((OnPart(1), 1), 3), burnt);
        }

        [Test]
        public void ItIsOutWhenHisFightIsOver()
        {
            Pc reed = Joined(1, 160.5f, Armed(ItemKind.PocketCandle));
            var burnt = HushBurns();
            SetsAlight(reed, HitTarget.Boss(Hush.Number));
            Fight(0.3);
            Assert.AreEqual(1, reed.Guest.BossFires.Count);
            // Beaten, and he hangs and fights again before the next step.
            host.SetBoss(Now.In(BossPhase.Lost, now));
            HushFights();
            Fight(3);
            Assert.IsEmpty(burnt);
            Assert.IsEmpty(reed.Guest.BossFires);
        }

        [Test]
        public void ABossThatTheBlowBeatsDoesNotBurn()
        {
            Pc reed = Joined(1, 160.5f, Armed(ItemKind.PocketCandle));
            var burnt = HushBurns();
            host.BossStruck = (target, player, damage) =>
            {
                host.SetBoss(Now.In(BossPhase.Beaten, now));
                return damage;
            };
            SetsAlight(reed, HitTarget.Boss(Hush.Number));
            Fight(3);
            Assert.IsEmpty(burnt);
            Assert.IsEmpty(reed.Guest.BossFires);
        }

        [Test]
        public void ABodyOfHisBurnsByItselfAndNotWhenItIsGone()
        {
            Pc reed = Joined(1, 160.5f, Armed(ItemKind.PocketCandle));
            ThreeLittleOnes();
            var burnt = new List<(HitTarget, int)>();
            host.BossBurnt += (target, by, damage) => burnt.Add((target, damage));
            SetsAlight(reed, OnPart(1));
            Fight(0.3);
            CollectionAssert.AreEqual(new[] { OnPart(1) }, reed.Guest.BossFires.Select(fire => fire.Target));
            Fight(3);
            CollectionAssert.AreEqual(Enumerable.Repeat((OnPart(1), 1), 3), burnt);

            SetsAlight(reed, OnPart(2));
            Fight(0.3);
            // It is gone, and another gets its number before the next step.
            SetParts(Part(1), Part(3));
            SetParts(Part(1), Part(2), Part(3));
            Fight(3);
            Assert.AreEqual(3, burnt.Count);
            Assert.IsEmpty(reed.Guest.BossFires);
        }

        [Test]
        public void WhatIsNoListOfBurningBossesIsNotHeard()
        {
            Pc reed = Joined(1, 160.5f, Armed(ItemKind.PocketCandle));
            HushBurns();
            SetsAlight(reed, HitTarget.Boss(Hush.Number));
            Fight(0.3);
            BossFire fire = reed.Guest.BossFires.Single();
            byte[] told = reed.ToGuest.Sent.Last(message => message[0] == 122);
            for (int length = 1; length < told.Length; length++)
                reed.Guest.Hear(told.Take(length).ToArray());
            reed.Guest.Hear(told.Append((byte)0).ToArray());
            // A Mob has a part after its number, and a boss has none. All else is as it should be.
            byte[] aMob = told.Take(7).Append((byte)0).Concat(told.Skip(7)).ToArray();
            aMob[2] = (byte)HitOn.Mob;
            reed.Guest.Hear(aMob);
            Assert.AreEqual((fire.Target, fire.Lasting), (reed.Guest.BossFires.Single().Target, reed.Guest.BossFires.Single().Lasting));
            Assert.AreEqual(1, reed.ToGuest.Sent.Count(message => message[0] == 122 && message[1] == 1), "once, and not at every step");
        }

        // ---- The stuck flame that leaps

        private static readonly Spot Post = new Spot(163, Ground);

        // On the left side of a Block at 163, by this player.
        private void HasStuck(Pc pc, CellSide side = CellSide.Left)
        {
            truth[Post] = new Block(BlockKind.Stone);
            host.Changed(Post);
            Assert.IsTrue(host.Weapons.Flames.Stick(truth, pc.Player, Post, side, now));
            Fight(0.3);
        }

        private Blow HitsTheFlame(Pc pc, CellSide side = CellSide.Left)
        {
            Blow blow = Swing(pc);
            pc.Guest.HitFlame(blow.Use, Post, side, pc.Body);
            return blow;
        }

        // Until one is on its way.
        private void LetsOneLeap(Pc pc)
        {
            int before = host.Weapons.Flames.All.Count;
            HitsTheFlame(pc);
            for (double end = now + 1; host.Weapons.Flames.All.Count == before && now < end;)
                Fight(Tick);
            Assert.AreEqual(before - 1, host.Weapons.Flames.All.Count);
        }

        [Test]
        public void AFlameThatAFriendHitsLeapsAndIsStillWhoseItWas([Values] bool isTheHosts)
        {
            Pc reed = Attacker(isTheHosts, 157.5f, ItemKind.PocketCandle), friend = Joined(2, 161.5f);
            int mob = Dummy(159, 60);
            HasStuck(reed);
            var leaps = new List<(int, LeapingFlame)>();
            var got = new List<int>();
            foreach (Pc pc in new[] { reed, friend })
            {
                pc.Guest.FlameLeaps += flame =>
                {
                    leaps.Add((pc.Player, flame));
                    Assert.IsEmpty(pc.Guest.Flames.All, "nobody sees it twice");
                };
                pc.Guest.Got += (which, coins, things) => got.Add(pc.Player);
            }
            var struck = new List<(int, int, int)>();
            host.MobStruck += (which, player, damage) => struck.Add((which, player, damage));
            var burnt = Burnt();
            host.LightWon += (player, light) => Assert.Fail("it gives none");
            HitsTheFlame(friend);
            Fight(0.3);
            CollectionAssert.AreEquivalent(new[] { reed.Player, 2 }, leaps.Select(one => one.Item1));
            foreach ((int _, LeapingFlame flame) in leaps)
                Assert.AreEqual((162.75f, HitTarget.Mob(mob), reed.Player), (flame.X, flame.Target, flame.Player));
            Assert.IsEmpty(host.Weapons.Flames.All);
            Assert.IsEmpty(friend.Guest.Flames.All);
            Fight(5);
            CollectionAssert.AreEqual(new[] { (mob, reed.Player, 8) }, struck);
            CollectionAssert.AreEqual(Enumerable.Repeat((mob, (int?)reed.Player, 1), 6), burnt);
            Assert.AreEqual(60 - 14, Mobs[mob].Health);
            // Both share in what it drops.
            Mobs.Set(mob, Mobs[mob].With(1));
            HasStuck(reed);
            HitsTheFlame(friend);
            Fight(2);
            CollectionAssert.AreEquivalent(new[] { reed.Player, 2 }, got);
        }

        [Test]
        public void WithNobodyNearItFlickersAndStays()
        {
            Pc reed = Joined(1, 161.5f, Armed(ItemKind.PocketCandle));
            HasStuck(reed);
            int leaps = 0;
            reed.Guest.FlameLeaps += flame => leaps++;
            var refused = RefusedOf(reed);
            Blow blow = HitsTheFlame(reed);
            Fight(0.3);
            Assert.AreEqual((0, 1), (leaps, reed.Guest.Flames.All.Count));
            Assert.IsEmpty(refused);
            // Somebody comes now, and that swing is done with it.
            int mob = Dummy(158);
            reed.Guest.HitFlame(blow.Use, Post, CellSide.Left, reed.Body);
            Fight(0.3);
            CollectionAssert.AreEqual(new[] { (WeaponAsk.HitFlame, blow.Use, HitRefusal.AlreadyHit) }, refused);
            Assert.AreEqual(0, leaps);
            HitsTheFlame(reed);
            Fight(1);
            Assert.AreEqual((1, 60_000 - 8, 0), (leaps, Mobs[mob].Health, reed.Guest.Flames.All.Count));
        }

        [Test]
        public void TheOneOnAnotherSideStays()
        {
            Pc reed = Joined(1, 161.5f, Armed(ItemKind.PocketCandle));
            Dummy(158);
            HasStuck(reed);
            HasStuck(reed, CellSide.Top);
            HitsTheFlame(reed);
            Fight(1);
            Assert.AreEqual(CellSide.Top, host.Weapons.Flames.All.Single().Side);
            AssertTheSameStands(reed);
        }

        [Test]
        public void AShotEndsAtAFlameOnlyIfThatLeaps([Values] bool leaps)
        {
            Pc reed = Joined(1, 161.5f, Armed(ItemKind.PocketCandle));
            HasStuck(reed);
            int mob = leaps ? Dummy(158) : 0;
            var refused = AnswersOf(reed);
            Blow shot = Swing(reed, ItemKind.PocketCandle);
            Fight(0.1);
            reed.Guest.HitFlame(shot.Use, Post, CellSide.Left, reed.Body);
            Fight(0.1);
            int near = Dummy(162.3f);
            Hit(reed, shot, HitTarget.Mob(near));
            Fight(0.2);
            CollectionAssert.AreEqual(new[] { leaps ? HitRefusal.AlreadyHit : HitRefusal.None }, Whys(refused));
            Assert.AreEqual(leaps ? 0 : 1, host.Weapons.Flames.All.Count);
        }

        [Test]
        public void ItLeapsAtNobodyBehindABlockAndAGateStopsIt()
        {
            Pc reed = Joined(1, 161.5f, Armed(ItemKind.PocketCandle));
            int behind = Dummy(166);
            HasStuck(reed);
            HitsTheFlame(reed);
            Fight(1);
            Assert.AreEqual((60_000, 1), (Mobs[behind].Health, host.Weapons.Flames.All.Count));
            int mob = Dummy(158);
            host.IsGuarded = (which, from) => which == mob && from.X > 158;
            var seen = MobHitsOf(reed);
            HitsTheFlame(reed);
            Fight(5);
            Assert.AreEqual((60_000, 0), (Mobs[mob].Health, host.Weapons.Flames.All.Count));
            Assert.AreEqual((mob, true), seen.Select(one => (one.Mob, one.Blocked)).Single());
        }

        [Test]
        public void TheFlameOfSomebodyWhoHasLeftIsNotTheNextOnesWithTheirNumber([Values] bool isOnItsWay)
        {
            Pc reed = Joined(1, 157.5f, Armed(ItemKind.PocketCandle)), friend = Joined(2, 161.5f);
            int mob = Dummy(156);
            HasStuck(reed);
            var struck = new List<int>();
            host.MobStruck += (which, player, damage) => struck.Add(player);
            if (isOnItsWay)
                LetsOneLeap(friend);
            Leave(reed);
            JoinedHere(1, 158.5f, With());
            Assert.IsEmpty(struck, "it was still on its way");
            if (!isOnItsWay)
                LetsOneLeap(friend);
            Fight(0.8);
            // One that flies already goes with its player. The other is the hitter's.
            CollectionAssert.AreEqual(isOnItsWay ? new int[0] : new[] { 2 }, struck);
            Assert.AreEqual(isOnItsWay ? 60_000 : 60_000 - 8, Mobs[mob].Health);
        }

        [Test]
        public void WhatFliesGoesOnWhenSomebodyElseLeaves()
        {
            Pc reed = Joined(1, 161.5f, Armed(ItemKind.PocketCandle)), friend = Joined(2, 159.5f);
            int mob = Dummy(156);
            HasStuck(reed);
            LetsOneLeap(reed);
            Leave(friend);
            Assert.AreEqual(60_000, Mobs[mob].Health, "it was still on its way");
            Fight(0.8);
            Assert.AreEqual(60_000 - 8, Mobs[mob].Health);
        }

        [Test]
        public void ItsHitCountsFromWhereItWasStuck([Values] bool fromBehind)
        {
            Pc reed = Joined(1, 161.5f, Armed(ItemKind.PocketCandle));
            Mob kind = Mob.Of(MobKind.HillRam);
            int ram = Ram(156.5f, !fromBehind);
            HasStuck(reed);
            LetsOneLeap(reed);
            Fight(0.15);
            Assert.AreEqual(60_000, Mobs[ram].Health);
            // It is past the flame now, which comes at it from the other side than where it was stuck.
            Mobs.Set(ram, Mobs[ram].At(161.5f, Ground + kind.Height / 2, !fromBehind));
            Fight(0.3);
            Assert.AreEqual(60_000 - kind.DamageFrom(8, fromBehind), Mobs[ram].Health);
        }

        [Test]
        public void WhoeverIsOpenIsHitHarderByItAndBurnsTheSame()
        {
            Pc reed = Joined(1, 161.5f, Armed(ItemKind.PocketCandle));
            int mob = Dummy(158);
            HasStuck(reed);
            Assert.IsTrue(host.Weapons.Doors.TryOpen(mob, false, now));
            var burnt = Burnt();
            HitsTheFlame(reed);
            Fight(6);
            Assert.AreEqual((60_000 - 10 - 6, 6), (Mobs[mob].Health, burnt.Sum(one => one.Damage)));
        }

        [Test]
        public void ItLeapsAtABossAndHeBurns()
        {
            Pc reed = Joined(1, 164.5f, Armed(ItemKind.PocketCandle));
            var burnt = HushBurns();
            host.SeeBoss(Hush.Number, new Body(158, Ground + 1.5f, 2.4f, 3f), null);
            var struck = new List<(HitTarget, int, int)>();
            host.BossStruck = (target, player, damage) =>
            {
                struck.Add((target, player, damage));
                return damage;
            };
            HasStuck(reed);
            HitsTheFlame(reed);
            Fight(4);
            CollectionAssert.AreEqual(new[] { (HitTarget.Boss(Hush.Number), 1, 8) }, struck);
            Assert.AreEqual(3, burnt.Sum(one => one.Damage));
        }

        [Test]
        public void AGhostHitsNoFlame()
        {
            Pc reed = Joined(1, 161.5f, Armed(ItemKind.PocketCandle)), friend = Joined(2, 159.5f);
            Dummy(157);
            HasStuck(reed);
            var refused = RefusedOf(reed);
            Blow blow = Swing(reed);
            Fight(0.2);
            host.Hurt(1, 100, HurtFrom.Boss);
            reed.Guest.HitFlame(blow.Use, Post, CellSide.Left, reed.Body);
            Fight(0.3);
            CollectionAssert.AreEqual(new[] { (WeaponAsk.HitFlame, blow.Use, HitRefusal.TooOften) }, refused);
            Assert.AreEqual(1, friend.Guest.Flames.All.Count);
        }

        // ---- All together

        [Test]
        public void EverybodyAgreesOnWhatBurnsWhateverTheyLight([Range(1, 4)] int seed)
        {
            var random = new Random(seed);
            var here = new List<Pc>();
            for (int player = 1; player <= 3; player++)
                here.Add(Joined(player, 157.5f + player * 2, Armed(ItemKind.PocketCandle), seed));
            here.Add(JoinedHere(4, 165.5f, Armed(ItemKind.PocketCandle)));
            var health = new Dictionary<int, int>();
            var lost = new Dictionary<int, int>();
            int burns = 0, leaps = 0, beaten = 0;
            void Loses(int mob, int damage) => lost[mob] = lost.TryGetValue(mob, out int before) ? before + damage : damage;
            host.MobStruck += (mob, player, damage) => Loses(mob, damage);
            host.MobBurnt += (mob, player, damage) =>
            {
                Loses(mob, damage);
                burns += damage;
            };
            here[0].Guest.FlameLeaps += flame => leaps++;
            here[0].Guest.MobGone += (mob, last, how) => beaten++;
            truth[Post] = new Block(BlockKind.Stone);
            host.Changed(Post);
            for (double end = now + 60; now < end;)
            {
                while (Mobs.Ids.Count() < 3)
                {
                    int mob = Dummy(154 + random.Next(16), 150);
                    health[mob] = 150;
                }
                Pc one = here[random.Next(4)];
                switch (random.Next(5))
                {
                    case 0:
                        SetsAlight(one, HitTarget.Mob(Mobs.Ids.ElementAt(random.Next(Mobs.Ids.Count()))));
                        break;
                    case 1:
                        host.Weapons.Flames.Stick(truth, one.Player, Post, (CellSide)random.Next(2), now);
                        break;
                    case 2: case 3:
                        HitsTheFlame(one, (CellSide)random.Next(2));
                        break;
                    default:
                        if (random.Next(6) == 0)
                            host.PutOut(HitTarget.Mob(Mobs.Ids.First()));
                        break;
                }
                Fight(0.2);
                foreach (int mob in Mobs.Ids)
                    Assert.AreEqual(health[mob] - (lost.TryGetValue(mob, out int took) ? took : 0), Mobs[mob].Health);
            }
            Fight(6);
            foreach (Pc pc in here)
            {
                AssertTheSameMobs(pc);
                AssertTheSameStands(pc);
                Assert.IsFalse(Mobs.Ids.Any(mob => Mobs[mob].Lasting.Burns(now)));
            }
            Assert.AreEqual((true, true, true), (burns > 20, leaps > 3, beaten > 0), $"too tame: {burns} burnt, {leaps} leapt, {beaten} beaten");
        }
    }
}
