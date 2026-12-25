using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // The Big Spark between the PCs (#79): whose Light it takes, and when. What the hand does is BigSparkTests' matter.
    public sealed partial class WorldMessagesTests
    {
        // As it leaves the hand.
        private Blow ThrowsLight(Pc pc, ItemKind weapon, float dirX = 1, float dirY = 0)
        {
            var blow = new Blow(pc.Player, ++lastUse, weapon, weapon, pc.Body.X, pc.Body.Y, dirX, dirY, now, isBig: true);
            pc.Guest.Use(blow, pc.Body);
            return blow;
        }

        private static List<Blow> BigOnesSeenBy(Pc pc)
        {
            var seen = new List<Blow>();
            pc.Guest.WeaponUsed += blow =>
            {
                if (blow.IsBig)
                    seen.Add(blow);
            };
            return seen;
        }

        [Test]
        public void ABigFlameTakesTheirLightAtOnceAndHitsEachOnce([Values] bool isTheHosts)
        {
            Pc reed = Attacker(isTheHosts, 160.5f, ItemKind.PocketCandle), friend = Joined(2, 158.5f);
            int near = Dummy(163), far = Dummy(165);
            var answers = AnswersOf(reed);
            var seen = BigOnesSeenBy(friend);
            host.LightWon += (player, light) => Assert.Fail("its hits give none");
            Assert.AreEqual(3, reed.Guest.LightLeft);
            Blow blow = ThrowsLight(reed, ItemKind.PocketCandle);
            Assert.AreEqual(0, reed.Guest.LightLeft, "at once");
            Fight(0.4, () => Assert.AreEqual(0, reed.Guest.LightLeft));
            foreach (int mob in new[] { near, far, near })
                Hit(reed, blow, HitTarget.Mob(mob));
            Fight(0.5);
            CollectionAssert.AreEqual(new[] { HitRefusal.None, HitRefusal.None, HitRefusal.AlreadyHit }, Whys(answers));
            Assert.AreEqual((60_000 - 40, 60_000 - 40), (Mobs[near].Health, Mobs[far].Health));
            Assert.AreEqual((0, 0), (Life(reed.Player).Light, friend.Guest.Lives[reed.Player].Light));
            Assert.AreEqual(blow.Use, seen.Single().Use);
            AssertTheSameLives(reed);
            AssertTheSameLives(friend);
        }

        [Test]
        public void WithTooLittleLightNothingIsTakenAndNobodySeesIt([Values] bool isTheHosts)
        {
            Pc reed = Attacker(isTheHosts, 160.5f, ItemKind.PocketCandle), friend = Joined(2, 158.5f);
            host.GiveLight(reed.Player, -1);
            Fight(0.3);
            var seen = BigOnesSeenBy(friend);
            var refused = RefusedOf(reed);
            Blow blow = ThrowsLight(reed, ItemKind.PocketCandle);
            Fight(0.5);
            CollectionAssert.AreEqual(new[] { (WeaponAsk.Use, blow.Use, HitRefusal.NoLight) }, refused);
            Assert.AreEqual((2, 2), (Life(reed.Player).Light, reed.Guest.LightLeft), "it comes back");
            Assert.IsEmpty(seen);
        }

        [Test]
        public void OneUseTakesItsLightOnceHoweverOftenItIsTold([Values] bool isTheHosts)
        {
            Pc reed = Attacker(isTheHosts, 160.5f, ItemKind.PocketCandle), friend = Joined(2, 158.5f);
            host.GiveLight(reed.Player, 6);
            Fight(0.3);
            var seen = BigOnesSeenBy(friend);
            Blow blow = ThrowsLight(reed, ItemKind.PocketCandle);
            reed.Guest.Use(blow, reed.Body);
            Fight(0.5);
            if (!isTheHosts)
                foreach (byte[] message in reed.ToHost.Sent.Where(one => one[0] == 24).ToArray())
                    host.Hear(reed.Player, message);
            Fight(0.5);
            Assert.AreEqual((6, 6, 1), (Life(reed.Player).Light, reed.Guest.LightLeft, seen.Count));
        }

        [Test]
        public void WhatTheHostSaidBeforeItHeardOfItDoesNotGiveTheLightBack()
        {
            Pc reed = Attacker(false, 160.5f, ItemKind.PocketCandle);
            host.GiveLight(reed.Player, 3);
            Fight(0.3);
            // On its way when they throw the first.
            host.GiveLight(reed.Player, 1);
            ThrowsLight(reed, ItemKind.PocketCandle);
            Assert.AreEqual(3, reed.Guest.LightLeft);
            var left = new List<int>();
            Fight(0.1, () => left.Add(reed.Guest.LightLeft));
            ThrowsLight(reed, ItemKind.PocketCandle);
            Fight(0.5, () => left.Add(reed.Guest.LightLeft));
            CollectionAssert.AreEqual(new[] { 3, 4, 1 }, left.Where((light, i) => i == 0 || left[i - 1] != light));
            Assert.AreEqual(1, Life(reed.Player).Light);
        }

        [Test]
        public void WhoseUsesAreCountedFromTheStartAgainKeepsTheirLightRight([Values] bool leaves)
        {
            Pc reed = Attacker(false, 160.5f, ItemKind.PocketCandle);
            lastUse = 20;
            ThrowsLight(reed, ItemKind.PocketCandle);
            Fight(0.5);
            Assert.AreEqual((0, 21), (Life(1).Light, reed.Guest.Lives[1].LastCast));
            if (leaves)
            {
                Leave(reed);
                reed = Attacker(false, 160.5f, ItemKind.PocketCandle);
            }
            else
            {
                HushFights();
                host.Hurt(1, 100, HurtFrom.Boss);
                host.StartAgain(new[] { 1 });
                Play(4);
                Assert.AreEqual(LifeState.Stands, Life(1).State);
            }
            host.GiveLight(1, 6 - Life(1).Light);
            Fight(0.5);
            Assert.AreEqual((6, LifeNow.NoCast), (reed.Guest.LightLeft, reed.Guest.Lives[1].LastCast));
            // On its way when they throw their first.
            host.GiveLight(1, 1);
            lastUse = 0;
            ThrowsLight(reed, ItemKind.PocketCandle);
            var left = new List<int> { reed.Guest.LightLeft };
            Fight(0.5, () => left.Add(reed.Guest.LightLeft));
            CollectionAssert.AreEqual(new[] { 3, 4 }, left.Distinct());
            Assert.AreEqual((4, 4), (Life(1).Light, left.Last()));
        }

        [Test]
        public void ABigFlameHitsABossAndHisPartAsOne([Values] bool partFirst)
        {
            Pc reed = Joined(1, 160.5f, Armed(ItemKind.PocketCandle));
            HushFights();
            host.SeeBoss(Hush.Number, new Body(162, Ground + 1.5f, 2.4f, 3.2f), new Body(162, Ground + 1, 0.8f, 0.8f));
            host.BossStruck = (target, player, damage) => damage;
            Fight(0.5);
            HitTarget him = HitTarget.Boss(Hush.Number), part = HitTarget.BossPart(Hush.Number);
            var answers = AnswersOf(reed);
            Blow blow = ThrowsLight(reed, ItemKind.PocketCandle);
            Fight(0.2);
            Hit(reed, blow, partFirst ? part : him);
            Hit(reed, blow, partFirst ? him : part);
            Fight(0.5);
            CollectionAssert.AreEqual(new[] { (HitRefusal.None, 40), (HitRefusal.AlreadyHit, 0) },
                answers.Select(one => (one.Answer.Refusal, one.Answer.Damage)));
        }

        [Test]
        public void AHealAndLightOnItsWayToAFriendEndAndTakeNothing([Values] bool passes, [Values] bool isTheHosts)
        {
            Pc reed = Attacker(isTheHosts, 160.5f, ItemKind.PocketCandle), friend = Joined(2, 163.5f);
            host.GiveLight(reed.Player, 6);
            host.Hurt(reed.Player, 50, HurtFrom.NoArmourHelps);
            reed.Guest.Hold(ThreadEnd.OnPlayer(2), reed.Body);
            Play(0.3);
            if (passes)
                reed.Guest.PassLight(reed.Body);
            else
                reed.Guest.Heal(reed.Body);
            Play(0.3);
            Assert.IsTrue(passes ? Life(reed.Player).PassesAt.HasValue : Life(reed.Player).HealsAt.HasValue);
            ThrowsLight(reed, ItemKind.PocketCandle);
            Play(2);
            LifeNow life = Life(reed.Player);
            Assert.AreEqual((50, 6, (double?)null, (double?)null), (life.Health, life.Light, life.PassesAt, life.HealsAt));
            Assert.AreEqual(3, Life(2).Light);
            AssertTheSameLives(friend);
        }

        [Test]
        public void AGhostAndAWeaponThatIsNoSparkThrowNone([Values] bool isGhost)
        {
            Pc reed = Joined(1, 160.5f, Armed(ItemKind.PocketCandle)), friend = Joined(2, 163.5f);
            var refused = RefusedOf(reed);
            var seen = BigOnesSeenBy(friend);
            if (isGhost)
            {
                host.Hurt(1, 100, HurtFrom.Boss);
                Assert.AreEqual(LifeState.Ghost, Life(1).State);
            }
            ThrowsLight(reed, isGhost ? ItemKind.PocketCandle : ItemKind.StrayHand);
            Fight(0.4);
            Assert.AreEqual(isGhost ? HitRefusal.TooOften : HitRefusal.UnknownUse, refused.Single().Item3);
            Assert.AreEqual((3, 3), (Life(1).Light, reed.Guest.LightLeft));
            Assert.IsEmpty(seen);
        }

        [Test]
        public void WhoeverIsHeldFastThrowsNoneButInsideGreatUncleGulpTheyDo([Values] bool isInside)
        {
            Pc reed = Joined(1, 160.5f, Armed(ItemKind.PocketCandle));
            if (isInside)
                host.SetBoss(new BossState(Uncle.Number, Green.Place, BossPhase.Fighting, now, 1, Uncle.Health, 0));
            else
                HushFights();
            Assert.IsTrue(host.Snare(isInside ? Uncle.Number : Hush.Number, 1));
            Fight(0.3);
            var refused = RefusedOf(reed);
            ThrowsLight(reed, ItemKind.PocketCandle);
            Fight(0.4);
            CollectionAssert.AreEqual(isInside ? new HitRefusal[0] : new[] { HitRefusal.HeldFast }, refused.Select(one => one.Item3));
            int left = isInside ? 0 : 3;
            Assert.AreEqual((left, left), (Life(1).Light, reed.Guest.LightLeft));
        }

        [Test]
        public void ABigNoteHitsToBothSides()
        {
            Pc reed = Joined(1, 160.5f, Armed(ItemKind.LowNote));
            int right = Dummy(163), left = Dummy(158);
            Fight(0.3);
            var answers = AnswersOf(reed);
            Blow blow = ThrowsLight(reed, ItemKind.LowNote);
            Hit(reed, blow, HitTarget.Mob(right));
            Hit(reed, blow, HitTarget.Mob(left), 1);
            Hit(reed, blow, HitTarget.Mob(left), 2);
            Fight(0.5);
            CollectionAssert.AreEqual(new[] { (HitRefusal.None, 60, 0), (HitRefusal.None, 60, 0), (HitRefusal.AlreadyHit, 0, 0) },
                answers.Select(one => (one.Answer.Refusal, one.Answer.Damage, one.Answer.Light)));
        }

        [Test]
        public void ItIsFromBehindWhereItWasThrownAndNotWhereItsPlayerIsNow(
            [Values(ItemKind.PocketCandle, ItemKind.LowNote, ItemKind.PorchLight)] ItemKind weapon, [Values] bool fromBehind)
        {
            Pc reed = Joined(1, 160.5f, Armed(weapon));
            int ram = Ram(162.5f, facesRight: fromBehind);
            Fight(1);
            Blow blow = ThrowsLight(reed, weapon);
            // Round to its other side, before it hits.
            reed.Body = new Body(164.5f, Ground + 0.4f, 0.8f, 0.8f);
            host.See(1, reed.Body);
            Fight(0.2);
            if (weapon != ItemKind.PorchLight)
                Hit(reed, blow, HitTarget.Mob(ram));
            // Whom the candle set on fire has not lost anything by that yet.
            Fight(weapon == ItemKind.PocketCandle ? 0.5 : 2);
            int Takes(int damage) => Mob.Of(MobKind.HillRam).DamageFrom(damage, fromBehind);
            int takes = weapon == ItemKind.PocketCandle ? Takes(40) : weapon == ItemKind.LowNote ? Takes(60) : 8 * Takes(7);
            Assert.AreEqual(60_000 - takes, Mobs[ram].Health);
        }

        // ---- The eight moths

        [Test]
        public void EightMothsFlyFromTheHandAndTheLampKeepsItsOwn([Values] bool isTheHosts)
        {
            Pc reed = Keeper(isTheHosts), friend = Joined(2, 158.5f);
            HoldsLamp(reed);
            Fight(3.5);
            HungLamp lamp = host.Weapons.HungLamps.All.Single();
            int mob = Dummy(166), most = 0;
            host.LightWon += (player, light) => Assert.Fail("they give none");
            ThrowsLight(reed, ItemKind.PorchLight, dirX: -1);
            Fight(2, () => most = Math.Max(most, friend.Guest.Moths.Count));
            Assert.AreEqual(60_000 - 8 * 7, Mobs[mob].Health);
            Assert.That(most, Is.InRange(3, 8));
            Assert.AreEqual((lamp.Since, 0), (friend.Guest.HungLamps.Single().Since, Life(reed.Player).Light));
            AssertTheSameLamps(reed, friend);
        }

        [Test]
        public void WithAFriendOnTheThreadTheyCircleThem()
        {
            Pc reed = Keeper(), friend = Joined(2, 163.5f);
            int mob = Dummy(162);
            reed.Guest.Hold(ThreadEnd.OnPlayer(2), reed.Body);
            Fight(0.3);
            ThrowsLight(reed, ItemKind.PorchLight);
            Fight(2);
            MothSwarm swarm = friend.Guest.Swarms.Single();
            Assert.AreEqual((2, 8, 3, 60_000), (swarm.Friend, swarm.Moths, swarm.Stops, Mobs[mob].Health));
        }

        [Test]
        public void WithNobodyThereTheyFlyWhereItWasAimed()
        {
            Pc reed = Keeper(), friend = Joined(2, 170.5f);
            ThrowsLight(reed, ItemKind.PorchLight);
            while (host.Weapons.Rushes.Count == 0)
                PlayATick();
            // It comes a moment later, with one more that is as near on the other side.
            int before = Dummy(165), behind = Dummy(156);
            Fight(2);
            Assert.AreEqual((60_000 - 8 * 7, 60_000), (Mobs[before].Health, Mobs[behind].Health));
        }

        // ---- All together

        [Test]
        public void EverybodyAgreesOnTheLightWhateverTheyThrow([Range(1, 6)] int seed)
        {
            var random = new Random(seed);
            ItemKind[] sparks = { ItemKind.PocketCandle, ItemKind.LowNote, ItemKind.PorchLight };
            var here = new List<Pc>();
            for (int player = 1; player <= 3; player++)
                here.Add(Joined(player, 157.5f + player * 2, Armed(sparks), seed));
            here.Add(JoinedHere(4, 165.5f, Armed(sparks)));
            // What each should have, told by somebody else's screen and by what the Host says it gave.
            var light = here.ToDictionary(pc => pc.Player, pc => 3);
            var health = here.ToDictionary(pc => pc.Player, pc => 100);
            int thrown = 0, healed = 0, passed = 0, refused = 0;
            void Sees(Pc pc, Func<int, bool> whose) => pc.Guest.WeaponUsed += blow =>
            {
                if (!blow.IsBig || !whose(blow.Player))
                    return;
                light[blow.Player] -= 3;
                thrown++;
            };
            Sees(here[3], player => player != 4);
            Sees(here[0], player => player == 4);
            host.LightWon += (player, many) => light[player] += many;
            host.LightPassed += (from, to, many) =>
            {
                light[from] -= many;
                light[to] += many;
                passed++;
            };
            var struck = new HashSet<(int, HitTarget)>();
            foreach (Pc pc in here)
            {
                pc.Guest.WeaponRefused += (what, number, why) => refused += why == HitRefusal.NoLight ? 1 : 0;
                pc.Guest.HitAnswered += (hit, answer) =>
                {
                    if (answer.Refusal == HitRefusal.None)
                        Assert.IsTrue(struck.Add((hit.Use, hit.Target)), "no blow hits twice");
                };
            }
            var lately = new Dictionary<int, Blow>();
            for (double end = now + 90; now < end;)
            {
                while (Mobs.Ids.Count() < 3)
                    Dummy(154 + random.Next(16), 200);
                Fight(0.1, () =>
                {
                    foreach (Pc pc in here)
                    {
                        // Health only grows by a heal here.
                        if (Life(pc.Player).Health > health[pc.Player])
                        {
                            light[pc.Player] -= 3;
                            healed++;
                        }
                        health[pc.Player] = Life(pc.Player).Health;
                        Assert.That(pc.Guest.LightLeft, Is.InRange(0, Vitals.MostLight));
                    }
                });
                Pc one = here[random.Next(4)];
                switch (random.Next(12))
                {
                    case 0: case 1: case 2: case 3:
                        // Also without the Light, as only a broken PC would.
                        if (one.Guest.LightLeft >= 3 || random.Next(4) == 0)
                            lately[one.Player] = ThrowsLight(one, sparks[random.Next(3)], random.Next(2) * 2 - 1);
                        break;
                    case 4: case 5: case 6:
                        if (lately.TryGetValue(one.Player, out Blow blow))
                            Hit(one, blow, HitTarget.Mob(Mobs.Ids.ElementAt(random.Next(Mobs.Ids.Count()))), random.Next(4));
                        break;
                    case 7:
                        one.Guest.Heal(one.Body);
                        break;
                    case 8:
                        one.Guest.Hold(ThreadEnd.OnPlayer(1 + random.Next(4)), one.Body);
                        one.Guest.PassLight(one.Body);
                        break;
                    case 9:
                        if (Life(one.Player).Health > 20 && host.Hurt(one.Player, 10, HurtFrom.NoArmourHelps))
                            health[one.Player] = Life(one.Player).Health;
                        break;
                    default:
                        light[one.Player] += host.GiveLight(one.Player, 1 + random.Next(3));
                        break;
                }
            }
            Fight(4, () =>
            {
                foreach (Pc pc in here)
                {
                    if (Life(pc.Player).Health > health[pc.Player])
                        light[pc.Player] -= 3;
                    health[pc.Player] = Life(pc.Player).Health;
                }
            });
            foreach (Pc pc in here)
            {
                Assert.AreEqual((light[pc.Player], light[pc.Player]), (Life(pc.Player).Light, pc.Guest.LightLeft), $"player {pc.Player}");
                AssertTheSameLives(pc);
                AssertTheSameMobs(pc);
            }
            Assert.IsEmpty(host.Weapons.Rushes);
            Assert.AreEqual((true, true, true, true, true), (thrown > 20, healed > 0, passed > 0, refused > 0, struck.Count > 5),
                $"too tame: {thrown} thrown, {healed} healed, {passed} passed, {refused} refused, {struck.Count} hits");
        }
    }
}
