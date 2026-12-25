using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // The Walking Kettle between the PCs (#56): the Host steps it, everybody sees it, and what is asked of it reaches the
    // Host. How it walks, fights and boils is HelperTests' and HelperHostTests' matter.
    public sealed partial class WorldMessagesTests
    {
        private const byte HelpersMessage = 112, OrderRequest = 40, KickRequest = 41;

        private Pc Owner(bool isTheHosts = false) => Attacker(isTheHosts, 160.5f, ItemKind.WalkingKettle);

        // The first baton swing calls it, and it comes out at the Host's next step.
        private Helper CallKettle(Pc pc)
        {
            Swing(pc, ItemKind.WalkingKettle);
            Fight(0.5);
            Helper kettle = host.Weapons.Helpers.Of(pc.Player);
            Assert.IsTrue(kettle != null && kettle.IsOut, "the Kettle is out");
            return kettle;
        }

        // Five butts that hit, on a Mob that is then taken away: it whistles.
        private Helper Boil(Pc pc)
        {
            Helper kettle = CallKettle(pc);
            int dummy = Dummy(162.2f);
            for (double end = now + 10; kettle.Mood != HelperMood.Whistles && now < end;)
                PlayATick();
            Assert.AreEqual(HelperMood.Whistles, kettle.Mood, "it boils");
            host.MobTakenAway(dummy);
            Fight(2);
            return kettle;
        }

        private void Move(Pc pc, float x, bool facesLeft = false)
        {
            pc.Body = new Body(x, Ground + 0.4f, 0.8f, 0.8f);
            host.See(pc.Player, pc.Body, facesLeft);
        }

        // It has the Kettle of that player where the Host has it.
        private void AssertTheSameKettle(Pc pc, Pc owner)
        {
            Helper there = host.Weapons.Helpers.Of(owner.Player);
            Assert.IsTrue(pc.Guest.Helpers.TryGetValue(owner.Player, out HelperState here), $"player {pc.Player} sees it");
            Assert.AreEqual((owner.Player, ItemKind.WalkingKettle, there.X, there.Y, there.FacesLeft, there.Mood, there.Steams),
                (here.Owner, here.Weapon, here.X, here.Y, here.FacesLeft, here.Mood, here.Steams), $"player {pc.Player}");
        }

        private static int Told(Pc pc) => pc.ToGuest.Sent.Count(message => message[0] == HelpersMessage);

        // ---- Everybody sees it

        [Test]
        public void TheKettleComesOutAndEveryPcSeesItWhereTheHostHasIt([Values] bool isTheHosts)
        {
            Pc reed = Owner(isTheHosts), friend = Joined(2, 163.5f);
            Fight(1);
            CollectionAssert.IsEmpty(friend.Guest.Helpers, "no Kettle before the first swing");
            Helper kettle = CallKettle(reed);
            Fight(1);
            foreach (Pc pc in pcs)
                AssertTheSameKettle(pc, reed);
            Assert.AreEqual(1, kettle.Steams, "it came out as steam");

            Move(reed, 168.5f);
            Fight(2);
            Assert.AreEqual(167, kettle.X, 0.2, "it trots to behind its player");
            foreach (Pc pc in pcs)
                AssertTheSameKettle(pc, reed);
        }

        [Test]
        public void ItTrotsBehindTheBackOfItsPlayer()
        {
            Pc reed = Owner();
            Helper kettle = CallKettle(reed);
            Move(reed, 166.5f, facesLeft: true);
            Fight(2);
            Assert.AreEqual(168, kettle.X, 0.2);
        }

        [Test]
        public void ItIsToldTenTimesASecondWhileItMovesAndNotAtAllWhileItStands()
        {
            Pc reed = Owner(), friend = Joined(2, 163.5f);
            CallKettle(reed);
            Fight(2);
            int told = Told(friend);
            Fight(2);
            Assert.AreEqual(told, Told(friend), "it stands");
            // A trot of more than a second.
            Move(reed, 172.5f);
            Fight(1);
            Assert.That(Told(friend) - told, Is.InRange(9, 12));
        }

        [Test]
        public void WhatItDoesIsToldAtOnceAndNotWithTheNextOfTheTen()
        {
            Pc reed = Owner(), friend = Joined(2, 163.5f);
            Helper kettle = CallKettle(reed);
            Fight(1);
            Move(reed, 172.5f);
            // While it walks, right after the friend was told where it is.
            int told = Told(friend);
            for (double end = now + 1; Told(friend) == told && now < end;)
                PlayATick();
            told = Told(friend);
            int steams = kettle.Steams;
            Move(reed, 195.5f);
            PlayATick();
            Assert.AreEqual((steams + 1, told + 1), ((int)kettle.Steams, Told(friend)));
        }

        [Test]
        public void TheListCarriesTheHostsClock()
        {
            Pc reed = Owner(), friend = Joined(2, 163.5f);
            CallKettle(reed);
            Fight(1);
            Move(reed, 172.5f);
            Fight(1);
            Assert.That(friend.Guest.HelpersAt, Is.InRange(now - 0.3, now - 0.07));
        }

        [Test]
        public void EveryPcSeesEachButtAndTheMobLosesThatMuch()
        {
            Pc reed = Owner(), friend = Joined(2, 163.5f);
            CallKettle(reed);
            int dummy = Dummy(162.2f), light = 0;
            host.LightWon += (player, much) => light += much;
            var butts = new HashSet<double>();
            Fight(3.5, () =>
            {
                if (friend.Guest.Helpers.TryGetValue(reed.Player, out HelperState seen) && seen.Mood == HelperMood.Butts)
                    butts.Add(seen.Since);
            });
            Assert.That(butts.Count, Is.InRange(3, 4), "one after the other is told apart");
            host.Weapons.Helpers.Clear();
            Fight(0.5);
            int lost = 60_000 - Mobs[dummy].Health;
            Assert.That(lost, Is.InRange(27, 36));
            Assert.AreEqual(0, lost % 9);
            Assert.AreEqual(0, light, "a Helper's hits give no Light");
            Assert.AreEqual(Mobs[dummy].Health, friend.Guest.Mobs[dummy].Health);
        }

        [Test]
        public void AGateStopsTheKettleToo()
        {
            Pc reed = Owner();
            CallKettle(reed);
            int dummy = Dummy(162.2f);
            host.IsGuarded = (mob, from) => mob == dummy && from.X < 162.2f;
            Fight(3);
            Assert.AreEqual(60_000, Mobs[dummy].Health);
        }

        [Test]
        public void AButtInTheBackOfAHillRamHurtsItHalfAsMuchAgain([Values] bool fromBehind)
        {
            Pc reed = Owner();
            CallKettle(reed);
            var struck = new List<int>();
            host.MobStruck += (which, player, damage) => struck.Add(damage);
            Ram(162.2f, facesRight: fromBehind);
            Fight(3);
            Assert.That(struck.Count, Is.InRange(2, 4));
            CollectionAssert.AreEqual(new[] { fromBehind ? 14 : 9 }, struck.Distinct());
        }

        [TestCase(MobAct.Thing)]
        [TestCase(MobAct.Hidden)]
        public void TheKettleGoesForNoThingOfTheLandscapeAndForNothingHidden(MobAct act)
        {
            Pc reed = Owner();
            Helper kettle = CallKettle(reed);
            int mob = Dummy(162.2f);
            Mobs.Set(mob, Mobs[mob].Doing(act, now));
            bool butted = false;
            Fight(2, () => butted |= kettle.Mood == HelperMood.Butts);
            Assert.AreEqual((false, 60_000), (butted, Mobs[mob].Health));
            Mobs.Set(mob, Mobs[mob].Doing(MobAct.Goes, now));
            Fight(2);
            Assert.Less(Mobs[mob].Health, 60_000);
        }

        [Test]
        public void WhoeverJoinsLaterSeesTheKettleThatStands([Values] bool isTheHosts)
        {
            Pc reed = Owner();
            CallKettle(reed);
            Fight(2);
            Pc late = isTheHosts ? JoinedHere(3, 158.5f, With()) : Joined(2, 163.5f);
            AssertTheSameKettle(late, reed);
        }

        [Test]
        public void ItGoesForEverybodyWithTheBagTheBoxARestartAndItsPlayer([Range(1, 4)] int end)
        {
            Pc reed = Joined(1, character: Armed(ItemKind.WalkingKettle, ItemKind.GrumpyBox)), friend = Joined(2, 163.5f);
            CallKettle(reed);
            Assert.IsTrue(friend.Guest.Helpers.ContainsKey(1));
            switch (end)
            {
                case 1:
                    host.WhoIs(1).Bag.Put(10, default);
                    break;
                case 2:
                    PutBox(reed, new Spot(162, Ground));
                    break;
                case 3:
                    host.Weapons.Helpers.Clear();
                    break;
                default:
                    Leave(reed);
                    break;
            }
            Fight(0.5);
            Assert.IsNull(host.Weapons.Helpers.Of(1));
            CollectionAssert.IsEmpty(friend.Guest.Helpers);
            if (end != 4)
                CollectionAssert.IsEmpty(reed.Guest.Helpers);
        }

        [Test]
        public void ItsPlayerLeavesJustBeforeItsButtWouldHit()
        {
            Pc reed = Owner(), friend = Joined(2, 163.5f);
            Helper kettle = CallKettle(reed);
            int dummy = Dummy(162.2f);
            bool IsAboutToHit() =>
                kettle.Mood == HelperMood.Butts && now >= kettle.Since + HelperKind.WalkingKettle.Start - 1.5 * Tick;
            for (double end = now + 5; !IsAboutToHit() && now < end;)
                PlayATick();
            Assert.IsTrue(IsAboutToHit());
            Assert.AreEqual(60_000, Mobs[dummy].Health, "it has not hit yet");
            Leave(reed);
            Fight(0.5);
            Assert.AreEqual(60_000, Mobs[dummy].Health);
            CollectionAssert.IsEmpty(friend.Guest.Helpers);
        }

        // ---- Its player falls

        [Test]
        public void AGhostsKettleSitsUntilItsPlayerIsUpAgain([Values] bool isTheHosts)
        {
            Pc reed = Owner(isTheHosts), friend = Joined(2, 163.5f);
            Helper kettle = CallKettle(reed);
            var refused = RefusedOf(reed);
            Blow blow = Swing(reed, ItemKind.WalkingKettle);
            reed.Guest.Order(blow.Use, new Spot(163, Ground), reed.Body);
            Fight(2);
            Assert.AreEqual(163.5f, kettle.X, 0.2, "it stands where it was sent");
            CollectionAssert.IsEmpty(refused);

            host.Hurt(reed.Player, 100, HurtFrom.Boss);
            Assert.AreEqual(LifeState.Ghost, Life(reed.Player).State);
            // A Ghost sends it nowhere, and kicks nobody's.
            reed.Guest.Order(blow.Use, new Spot(162, Ground), reed.Body);
            reed.Guest.Kick(blow.Use, reed.Player, reed.Body);
            // Farther than it would let its player go.
            Move(reed, 185.5f);
            int dummy = Dummy(164.5f);
            Fight(2);
            CollectionAssert.AreEqual(new[] { (WeaponAsk.Order, blow.Use, HitRefusal.TooOften), (WeaponAsk.Kick, blow.Use, HitRefusal.TooOften) }, refused);
            Assert.AreEqual((HelperMood.Sits, (Spot?)null, (byte)1), (kettle.Mood, kettle.SentTo, kettle.Steams));
            Assert.AreEqual(163.5f, kettle.X, 0.2);
            Assert.AreEqual(60_000, Mobs[dummy].Health, "it does not fight");
            foreach (Pc pc in pcs)
                AssertTheSameKettle(pc, reed);
            host.MobTakenAway(dummy);

            WalkTo(friend, 184.4f);
            Fight(4);
            Assert.AreEqual(LifeState.Stands, Life(reed.Player).State);
            Assert.AreEqual((HelperMood.Walks, (byte)2), (kettle.Mood, kettle.Steams), "it came as steam");
            Assert.AreEqual(reed.Body.X, kettle.X, 2.6);
            foreach (Pc pc in pcs)
                AssertTheSameKettle(pc, reed);
        }

        [Test]
        public void AFriendKicksAGhostsKettleAndItSitsWhereItLands([Values] bool isTheHosts)
        {
            Pc reed = Owner(), friend = isTheHosts ? JoinedHere(3, 163.5f, Armed()) : Joined(2, 163.5f, Armed());
            Helper kettle = Boil(reed);
            host.Hurt(reed.Player, 100, HurtFrom.Boss);
            Fight(0.5);
            Assert.AreEqual((LifeState.Ghost, HelperMood.Whistles), (Life(reed.Player).State, kettle.Mood), "the whistle runs on");
            int dummy = Dummy(kettle.X + 5, health: 27);
            float from = kettle.X;
            friend.Guest.Kick(Swing(friend).Use, reed.Player, friend.Body);
            Fight(1.5);
            Assert.IsFalse(Mobs.Has(dummy), "the flight beats it");
            Assert.Greater(kettle.X, from + 5);
            Assert.AreEqual(HelperMood.Sits, kettle.Mood);
            foreach (Pc pc in pcs)
                AssertTheSameKettle(pc, reed);
        }

        [Test]
        public void ItGoesWithALostFightAndTheNextSwingCallsItWithNothingCounted([Values] bool isTheHosts)
        {
            LampAt(150);
            Pc reed = Owner(isTheHosts), friend = Joined(2, 163.5f);
            Helper kettle = Boil(reed);
            foreach (Pc pc in pcs)
                host.Hurt(pc.Player, 100, HurtFrom.Boss);
            Fight(0.5);
            Assert.AreSame(kettle, host.Weapons.Helpers.Of(reed.Player), "it waits for them");
            host.StartAgain(new[] { reed.Player, 2 }, new Spot(150, Ground));
            Fight(0.5);
            Assert.IsNull(host.Weapons.Helpers.Of(reed.Player));
            foreach (Pc pc in pcs)
                CollectionAssert.IsEmpty(pc.Guest.Helpers);
            Fight(3);
            Assert.AreEqual(LifeState.Stands, Life(reed.Player).State);
            CollectionAssert.IsEmpty(friend.Guest.Helpers, "not before they swing");
            Helper next = CallKettle(reed);
            Assert.AreNotSame(kettle, next);
            Assert.AreNotEqual(HelperMood.Whistles, next.Mood);
            Assert.AreEqual(151.5f, next.X, 2.6);
            foreach (Pc pc in pcs)
                AssertTheSameKettle(pc, reed);
        }

        // ---- The order

        [Test]
        public void AnOrderSendsItThereForEverybodyAndANoIsSaidBack([Values] bool isTheHosts)
        {
            Pc reed = Owner(isTheHosts), friend = Joined(2, 163.5f);
            Helper kettle = CallKettle(reed);
            var refused = RefusedOf(reed);
            Blow blow = Swing(reed, ItemKind.WalkingKettle);
            var spot = new Spot(167, Ground);
            reed.Guest.Order(blow.Use, spot, reed.Body);
            Fight(0.5);
            Assert.AreEqual((Spot?)spot, friend.Guest.Helpers[reed.Player].SentTo);
            Fight(2);
            Assert.AreEqual(167.5f, kettle.X, 0.2);
            AssertTheSameKettle(friend, reed);
            CollectionAssert.IsEmpty(refused);

            Blow far = Swing(reed, ItemKind.WalkingKettle);
            reed.Guest.Order(far.Use, new Spot(190, Ground), reed.Body);
            Fight(0.5);
            CollectionAssert.AreEqual(new[] { (WeaponAsk.Order, far.Use, HitRefusal.TooFar) }, refused);
        }

        [Test]
        public void TooManyOrdersAndKicksAreRefusedByName()
        {
            Pc reed = Owner();
            var refused = RefusedOf(reed);
            for (int i = 0; i < 40; i++)
                reed.Guest.Order(999, new Spot(162, Ground), reed.Body);
            for (int i = 0; i < 40; i++)
                reed.Guest.Kick(998, reed.Player, reed.Body);
            Fight(0.5);
            Assert.AreEqual(80, refused.Count, "each is answered");
            // They count against what is saved up for weapons, not against the presses.
            Assert.That(refused.Count(one => one.Item3 == HitRefusal.TooOften), Is.InRange(30, 35));
            Assert.IsTrue(refused.Contains((WeaponAsk.Order, 999, HitRefusal.UnknownUse)));
            Assert.IsTrue(refused.Contains((WeaponAsk.Kick, 998, HitRefusal.TooOften)));
        }

        // ---- The kick

        [Test]
        public void AKickFromWhereAFriendSawItCountsOnce([Values] bool isTheHosts)
        {
            Pc reed = Owner(), friend = isTheHosts ? JoinedHere(3, 163.5f, Armed()) : Joined(2, 163.5f, Armed());
            Boil(reed);
            var refused = RefusedOf(friend);
            Assert.AreEqual(HelperMood.Whistles, friend.Guest.Helpers[reed.Player].Mood);
            Blow blow = Swing(friend);
            friend.Guest.Kick(blow.Use, reed.Player, friend.Body);
            friend.Guest.Kick(blow.Use, reed.Player, friend.Body);
            Fight(0.5);
            Assert.AreEqual(HelperMood.Flies, friend.Guest.Helpers[reed.Player].Mood);
            CollectionAssert.AreEqual(new[] { (WeaponAsk.Kick, blow.Use, HitRefusal.TooLate) }, refused);
            // In flight a friend sees it behind; once it stands again they see it there.
            Fight(3);
            AssertTheSameKettle(friend, reed);
        }

        [Test]
        public void WhoeverKicksAFriendsKettleHasHelpedAndSharesInWhatItBeats([Values] bool isTheHosts)
        {
            Pc reed = Owner(), friend = isTheHosts ? JoinedHere(3, 163.5f, Armed()) : Joined(2, 163.5f, Armed());
            Helper kettle = Boil(reed);
            var owners = GotBy(reed);
            var friends = GotBy(friend);
            // Only the flight hits it.
            int dummy = Dummy(kettle.X + 5, health: 27);
            Blow blow = Swing(friend);
            friend.Guest.Kick(blow.Use, reed.Player, friend.Body);
            Fight(1.5);
            Assert.IsFalse(Mobs.Has(dummy), "the flight beats it");
            Assert.AreEqual((1, 1), (owners.Count, friends.Count));
        }

        [Test]
        public void AKickAtWhereItWasAMomentAgoCounts()
        {
            Pc reed = Owner(), friend = Joined(2, 164.5f, Armed());
            Helper kettle = Boil(reed);
            var refused = RefusedOf(friend);
            float seen = kettle.X;
            // Its player runs off, and it runs after them.
            Move(reed, seen - 10, facesLeft: true);
            Fight(0.35);
            Assert.Less(kettle.X, seen - 2.5f, "it has run out of reach");
            Blow blow = Swing(friend, dirX: -1);
            friend.Guest.Kick(blow.Use, reed.Player, friend.Body);
            Fight(0.2);
            CollectionAssert.IsEmpty(refused);
            Assert.AreEqual(HelperMood.Flies, kettle.Mood);
        }

        [Test]
        public void AKickAtWhereItWasBeforeItTurnedToSteamDoesNot()
        {
            Pc reed = Owner(), friend = Joined(2, 164.5f, Armed());
            Helper kettle = Boil(reed);
            var refused = RefusedOf(friend);
            int steams = kettle.Steams;
            Move(reed, 140.5f);
            Fight(0.1);
            Assert.AreEqual(steams + 1, kettle.Steams, "too far: it turned to steam");
            Blow blow = Swing(friend, dirX: -1);
            friend.Guest.Kick(blow.Use, reed.Player, friend.Body);
            Fight(0.3);
            CollectionAssert.AreEqual(new[] { (WeaponAsk.Kick, blow.Use, HitRefusal.TooFar) }, refused);
        }

        [Test]
        public void AKickThatComesJustAfterTheWhistleHasEndedIsTooLate()
        {
            Pc reed = Owner(), friend = Joined(2, 163.5f, Armed());
            Helper kettle = Boil(reed);
            var refused = RefusedOf(friend);
            for (double end = now + 12; kettle.Mood == HelperMood.Whistles && now < end;)
                PlayATick();
            // Their PC does not know it yet.
            Assert.AreEqual(HelperMood.Whistles, friend.Guest.Helpers[reed.Player].Mood);
            Blow late = Swing(friend, dirX: -1);
            friend.Guest.Kick(late.Use, reed.Player, friend.Body);
            Fight(2);
            Blow longAfter = Swing(friend, dirX: -1);
            friend.Guest.Kick(longAfter.Use, reed.Player, friend.Body);
            Fight(0.5);
            CollectionAssert.AreEqual(new[]
            {
                (WeaponAsk.Kick, late.Use, HitRefusal.TooLate), (WeaponAsk.Kick, longAfter.Use, HitRefusal.NothingThere)
            }, refused);
        }

        [Test]
        public void AFlightLooksAgainBeforeEachHitWhetherTheMobIsStillThere()
        {
            Pc reed = Owner();
            Helper kettle = Boil(reed);
            int one = Dummy(kettle.X + 2), two = Dummy(kettle.X + 2);
            host.MobStruck += (mob, player, damage) =>
            {
                if (mob == one && Mobs.Has(two))
                    host.MobTakenAway(two);
            };
            Blow blow = Swing(reed);
            reed.Guest.Kick(blow.Use, reed.Player, reed.Body);
            Fight(0.4);
            Assert.AreEqual(60_000 - 27, Mobs[one].Health);
            Assert.IsFalse(Mobs.Has(two));
        }

        // ---- Drops of what it beats

        private static List<(int Coins, int Things)> GotBy(Pc pc)
        {
            var got = new List<(int, int)>();
            pc.Guest.Got += (mob, coins, things) => got.Add((coins, things.Count));
            return got;
        }

        // They stand where they are for two minutes. Then, if they are not to have stood still, they walk on.
        private void StandForTwoMinutes(Pc pc, bool isStill)
        {
            Assert.IsFalse(host.HasStoodStill(pc.Player));
            Play(121);
            Assert.IsTrue(host.HasStoodStill(pc.Player));
            if (!isStill)
            {
                Move(pc, pc.Body.X + 3);
                Play(0.5);
                Assert.IsFalse(host.HasStoodStill(pc.Player));
            }
        }

        [Test]
        public void AKillOfTheKettleGivesCoinsOnlyWhenAllWhoAreNearHaveStoodStill([Values] bool isStill)
        {
            Pc reed = Owner();
            CallKettle(reed);
            var got = GotBy(reed);
            StandForTwoMinutes(reed, isStill);
            Dummy(162.2f, health: 5);
            Fight(3);
            Assert.AreEqual(1, got.Count);
            Assert.AreEqual(Mob.Of(MobKind.Trundler).Coins, got[0].Coins);
            Assert.AreEqual(isStill, got[0].Things == 0, $"{got[0].Things} things");
        }

        [Test]
        public void AKillByHandGivesAllAlsoToWhoeverHasStoodStill()
        {
            Pc reed = Joined(1, character: Armed());
            var got = GotBy(reed);
            StandForTwoMinutes(reed, isStill: true);
            int dummy = Dummy(162, health: 5);
            Fight(0.3);
            Hit(reed, Swing(reed), HitTarget.Mob(dummy));
            Fight(1);
            Assert.AreEqual(1, got.Count);
            Assert.Greater(got[0].Things, 0);
        }

        [Test]
        public void AFistOfTheBoxIsAHelpersHitAlsoForWhatAGulpHadSwallowed([Values] bool isStill)
        {
            Pc reed = Joined(1, character: Armed(ItemKind.GrumpyBox));
            PutBox(reed, new Spot(162, Ground));
            var got = GotBy(reed);
            StandForTwoMinutes(reed, isStill);
            Mobs.Add(new MobState(MobKind.Gulp, 164, Ground + 0.6f, true, Swallowed.LostThing).With(1));
            Fight(4);
            Assert.AreEqual(1, got.Count);
            Assert.AreEqual(isStill, got[0].Things == 0, $"{got[0].Things} things");
            if (isStill)
                Assert.AreEqual(Mob.Of(MobKind.Gulp).Coins, got[0].Coins);
        }

        // ---- What cannot be

        [Test]
        public void TheKettleAndWhatIsAskedOfItAreReadWholeOrNotAtAll()
        {
            Pc reed = Owner(), friend = Joined(2, 163.5f);
            Helper kettle = CallKettle(reed);
            Fight(1);
            var refused = RefusedOf(reed);
            Blow blow = Swing(reed, ItemKind.WalkingKettle);
            Fight(0.5);
            var spot = new Spot(167, Ground);
            reed.Guest.Order(blow.Use, spot, reed.Body);
            reed.Guest.Kick(blow.Use, reed.Player, reed.Body);
            reed.ToHost.Cut();
            byte[] order = reed.ToHost.Sent.Single(message => message[0] == OrderRequest),
                kick = reed.ToHost.Sent.Single(message => message[0] == KickRequest);
            int answers = reed.ToGuest.Sent.Count(message => message[0] != HelpersMessage);
            foreach (byte[] request in new[] { order, kick })
            {
                for (int length = 1; length < request.Length; length++)
                    host.Hear(1, request.Take(length).ToArray());
                host.Hear(1, request.Append((byte)0).ToArray());
            }
            Fight(0.5);
            Assert.AreEqual(answers, reed.ToGuest.Sent.Count(message => message[0] != HelpersMessage));
            Assert.IsNull(kettle.SentTo, "nothing of it was done");
            foreach (byte[] request in new[] { order, kick })
            {
                host.Hear(1, request);
                host.Hear(1, request);
            }
            Fight(0.5);
            Assert.AreEqual((Spot?)spot, kettle.SentTo);
            CollectionAssert.AreEqual(new[] { (WeaponAsk.Kick, blow.Use, HitRefusal.NothingThere) }, refused, "each once");

            Fight(2);
            byte[] list = friend.ToGuest.Sent.Last(message => message[0] == HelpersMessage);
            HelperState before = friend.Guest.Helpers[1];
            double at = friend.Guest.HelpersAt;
            // Behind kind and clock: how many, then owner, weapon, place, facing, mood, since, steams, order.
            var changed = (byte[])list.Clone();
            changed[1] ^= 1;
            for (int length = 1; length < changed.Length; length++)
                friend.Guest.Hear(changed.Take(length).ToArray());
            friend.Guest.Hear(changed.Append((byte)0).ToArray());
            Bad(1, BitConverter.GetBytes(double.NaN));
            Bad(9, 2);
            Bad(14, 255, 255);
            Bad(16, BitConverter.GetBytes(float.NaN));
            Bad(20, BitConverter.GetBytes(float.PositiveInfinity));
            Bad(24, 2);
            Bad(25, 5);
            Bad(26, BitConverter.GetBytes(double.NaN));
            Bad(35, 2);
            Assert.AreEqual(at, friend.Guest.HelpersAt);
            Assert.AreEqual(before, friend.Guest.Helpers[1]);

            void Bad(int from, params byte[] what)
            {
                var message = (byte[])changed.Clone();
                Array.Copy(what, 0, message, from, what.Length);
                friend.Guest.Hear(message);
            }
        }
    }
}
