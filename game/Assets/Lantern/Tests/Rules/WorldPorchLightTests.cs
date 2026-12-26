using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // The Porch Light between the PCs (#78): the lamp that hangs, its moths on their way, and those round a friend. How they
    // fly and whom they take is PorchLightTests' matter.
    public sealed partial class WorldMessagesTests
    {
        private const byte HoldLampRequest = 44, StopShotRequest = 45, PorchLightsMessage = 115, MothsFlyMessage = 116, ShotStoppedMessage = 117;

        private Pc Keeper(bool isTheHosts = false, float x = 160.5f) => Attacker(isTheHosts, x, ItemKind.PorchLight);

        // A tap whose finger stays: the lamp hangs, or is clicked off. Gives when the Host has heard it at the latest.
        private void HoldsLamp(Pc pc)
        {
            Blow tap = Swing(pc, ItemKind.PorchLight);
            Fight(0.45);
            pc.Guest.HoldLamp(tap.Use, pc.Body);
        }

        // Hung so long that it has so many moths, and half of one more, when it is clicked off.
        private void HangsAndClicks(Pc pc, int moths)
        {
            HoldsLamp(pc);
            Fight(moths + 0.5 - 0.46);
            HoldsLamp(pc);
        }

        // The moth takes a while to get there.
        private void HitsWithAMoth(Pc pc, HitTarget target)
        {
            Blow tap = Swing(pc, ItemKind.PorchLight);
            Fight(0.5);
            Hit(pc, tap, target);
        }

        private void AssertTheSameLamps(params Pc[] all)
        {
            foreach (Pc pc in all)
            {
                CollectionAssert.AreEqual(host.Weapons.HungLamps.All, pc.Guest.HungLamps, $"player {pc.Player}: the lamps");
                CollectionAssert.AreEqual(host.Weapons.Swarms.At(now), pc.Guest.Swarms.Where(one => now < one.Until), $"player {pc.Player}: the swarms");
                CollectionAssert.AreEqual(host.Weapons.Rushes.SelectMany(rush => rush.Flying), pc.Guest.Moths, $"player {pc.Player}: the moths");
            }
        }

        // ---- The lamp

        [Test]
        public void EverybodySeesTheLampWhereItsPlayerIsAlsoWhoeverComesLater([Values] bool isTheHosts)
        {
            Pc reed = Keeper(isTheHosts), friend = Joined(2, 163.5f);
            Assert.IsEmpty(friend.Guest.HungLamps);
            HoldsLamp(reed);
            Fight(0.5);
            HungLamp lamp = friend.Guest.HungLamps.Single();
            Assert.AreEqual((reed.Player, 160.5f, Ground + 0.4f), (lamp.Player, lamp.X, lamp.Y));
            Pc late = Joined(3, 165.5f), wick = JoinedHere(4, 167.5f, With());
            AssertTheSameLamps(reed, friend, late, wick);
            Assert.AreEqual(8, new[] { reed, friend, late, wick }.Select(pc => pc.Guest.HungLamps.Single().MothsAt(lamp.Since + 60)).Distinct().Single());
        }

        [Test]
        public void ItHangsWhereTheyAreOnTheirOwnPc()
        {
            Pc reed = Keeper(), friend = Joined(2, 163.5f);
            Blow tap = Swing(reed, ItemKind.PorchLight);
            Fight(0.45);
            // The Host still sees them 2 Blocks further back.
            reed.Guest.HoldLamp(tap.Use, new Body(162.5f, Ground + 1.4f, 0.8f, 0.8f));
            Fight(0.5);
            HungLamp lamp = friend.Guest.HungLamps.Single();
            Assert.AreEqual((162.5f, Ground + 1.4f), (lamp.X, lamp.Y));
        }

        [Test]
        public void ATapAloneHangsNothing()
        {
            Pc reed = Keeper();
            Swing(reed, ItemKind.PorchLight);
            Fight(2);
            Assert.IsEmpty(host.Weapons.HungLamps.All);
        }

        [Test]
        public void ClickedAfterThreeAndAHalfSecondsThreeMothsDoFifteenAndGiveOneLight([Values] bool isTheHosts)
        {
            Pc reed = Keeper(isTheHosts), friend = Joined(2, 158.5f);
            int mob = Dummy(166), won = 0, most = 0;
            host.LightWon += (player, light) => won += player == reed.Player ? light : 100;
            int before = Life(reed.Player).Light;
            HangsAndClicks(reed, 3);
            Fight(3, () => most = Math.Max(most, friend.Guest.Moths.Count));
            Assert.AreEqual((60_000 - 15, 1), (Mobs[mob].Health, won));
            Assert.AreEqual(before + 1, Life(reed.Player).Light);
            Assert.AreEqual(3, most, "seen on their way");
            Assert.AreEqual(60_000 - 15, friend.Guest.Mobs[mob].Health);
            Assert.IsEmpty(friend.Guest.Moths);
            Assert.IsEmpty(friend.Guest.HungLamps);
            AssertTheSameLamps(reed, friend);
            CollectionAssert.AreEqual(new[] { reed.Player }, host.TakingPart.Of(mob, now));
        }

        [Test]
        public void WhenTheirPlayerLeavesAtTheFirstThatArrivesTheOthersDoNothing()
        {
            Pc reed = Keeper(), friend = Joined(2, 158.5f);
            int mob = Dummy(166), struck = 0;
            host.MobStruck += (which, player, damage) =>
            {
                if (++struck == 1)
                    Leave(reed);
            };
            HangsAndClicks(reed, 3);
            for (double end = now + 1; host.Weapons.Rushes.Count == 0 && now < end;)
                PlayATick();
            Assert.AreEqual(1, host.Weapons.Rushes.Count);
            // So long a step that all three are there within it.
            now += 1;
            host.Tick(now);
            Fight(1);
            Assert.AreEqual((1, 60_000 - 5), (struck, Mobs[mob].Health));
            Assert.IsEmpty(host.Weapons.Rushes);
            Assert.AreEqual(60_000 - 5, friend.Guest.Mobs[mob].Health);
            AssertTheSameLamps(friend);
        }

        [Test]
        public void MothsAreToldTenTimesASecondAndNothingOnceTheyAreGone()
        {
            Pc reed = Keeper(), friend = Joined(2, 158.5f);
            Dummy(174);
            Swing(reed, ItemKind.PorchLight);
            HoldsLamp(reed);
            Fight(0.6);
            HitTarget far = HitTarget.Mob(Mobs.Ids.Single());
            reed.Body = new Body(168.5f, Ground + 0.4f, 0.8f, 0.8f);
            host.See(1, reed.Body);
            HitsWithAMoth(reed, far);
            HoldsLamp(reed);
            int told = friend.ToGuest.Sent.Count(message => message[0] == MothsFlyMessage);
            Fight(2);
            // One moth flies 13 Blocks at 14 a second.
            Assert.That(friend.ToGuest.Sent.Count(message => message[0] == MothsFlyMessage) - told, Is.InRange(9, 13));
            told = friend.ToGuest.Sent.Count;
            Fight(2);
            Assert.AreEqual(told, friend.ToGuest.Sent.Count);
        }

        [Test]
        public void TheOneTheyHitLastIsMeantForTenSecondsAndThenTheNearest([Values] bool long_)
        {
            Pc reed = Keeper();
            int near = Dummy(163), far = Dummy(168);
            HoldsLamp(reed);
            Fight(1);
            HitsWithAMoth(reed, HitTarget.Mob(far));
            Fight(long_ ? 10.2 : 8);
            Assert.AreEqual(60_000 - 11, Mobs[far].Health);
            HoldsLamp(reed);
            Fight(2);
            Assert.AreEqual((60_000 - (long_ ? 40 : 0), 60_000 - 11 - (long_ ? 0 : 40)), (Mobs[near].Health, Mobs[far].Health));
        }

        [Test]
        public void TheyFlyToABossAndWhatTheyDoIsHisOwnMatter()
        {
            Pc reed = Keeper();
            HushFights();
            host.SeeBoss(Hush.Number, new Body(166, Ground + 3, 2.4f, 3.2f), null);
            var struck = new List<(HitTarget, int, int)>();
            host.BossStruck = (target, player, damage) =>
            {
                struck.Add((target, player, damage));
                return damage;
            };
            HangsAndClicks(reed, 2);
            Fight(2);
            CollectionAssert.AreEqual(new[] { (HitTarget.Boss(Hush.Number), 1, 5), (HitTarget.Boss(Hush.Number), 1, 5) }, struck);
        }

        [Test]
        public void AGateStopsThem()
        {
            Pc reed = Keeper();
            int mob = Dummy(166);
            host.IsGuarded = (guarded, from) => guarded == mob && from.X < 166;
            var seen = MobHitsOf(reed);
            HangsAndClicks(reed, 2);
            Fight(2);
            Assert.AreEqual(60_000, Mobs[mob].Health);
            CollectionAssert.AreEqual(new[] { (mob, true), (mob, true) }, seen.Select(one => (one.Mob, one.Blocked)));
            Assert.IsEmpty(host.Weapons.Rushes);
        }

        [Test]
        public void MothsInTheBackOfAHillRamHurtItHalfAsMuchAgain([Values] bool fromBehind)
        {
            Pc reed = Keeper();
            int ram = Ram(166, facesRight: fromBehind);
            var struck = new List<int>();
            host.MobStruck += (which, player, damage) => struck.Add(damage);
            HangsAndClicks(reed, 2);
            // The lamp is on one side of it, and its player runs to the other before they arrive.
            reed.Body = new Body(168.5f, Ground + 0.4f, 0.8f, 0.8f);
            host.See(reed.Player, reed.Body);
            Fight(2);
            int takes = Mob.Of(MobKind.HillRam).DamageFrom(5, fromBehind);
            CollectionAssert.AreEqual(new[] { takes, takes }, struck);
            Assert.AreEqual(fromBehind, takes > 5);
        }

        [Test]
        public void TheMothOfATapInTheBackOfAHillRamHurtsItHalfAsMuchAgain([Values] bool fromBehind)
        {
            Pc reed = Keeper();
            int ram = Ram(163, facesRight: fromBehind);
            Fight(1);
            var answers = AnswersOf(reed);
            HitsWithAMoth(reed, HitTarget.Mob(ram));
            Fight(0.5);
            int takes = Mob.Of(MobKind.HillRam).DamageFrom(11, fromBehind);
            Assert.AreEqual((HitRefusal.None, takes), (answers.Single().Answer.Refusal, answers.Single().Answer.Damage));
            Assert.AreEqual(60_000 - takes, Mobs[ram].Health);
        }

        [Test]
        public void WhatTheyBeatIsBeatenAndTheRestGoOn()
        {
            Pc reed = Keeper();
            int small = Dummy(163, 10), other = Dummy(166);
            HangsAndClicks(reed, 5);
            Fight(2);
            Assert.IsFalse(Mobs.Has(small));
            Assert.AreEqual(60_000 - 15, Mobs[other].Health);
        }

        [Test]
        public void WithNobodyThereItComesToThemWithItsMoths()
        {
            Pc reed = Keeper(), friend = Joined(2, 163.5f);
            HoldsLamp(reed);
            Fight(3);
            double since = friend.Guest.HungLamps.Single().Since;
            Move(reed, 170.5f);
            HoldsLamp(reed);
            Fight(0.5);
            Assert.AreEqual(new HungLamp(1, 170.5f, Ground + 0.4f, since), friend.Guest.HungLamps.Single());
            AssertTheSameLamps(reed, friend);
        }

        // ---- When it goes out

        [TestCase("falls")]
        [TestCase("goes too far")]
        [TestCase("no longer has it")]
        [TestCase("leaves")]
        [TestCase("starts again")]
        public void ItGoesOutForEverybodyWhenItsPlayer(string what)
        {
            Pc reed = Keeper(), friend = Joined(2, 163.5f);
            HoldsLamp(reed);
            Fight(1);
            Move(reed, 191.5f);
            Fight(0.5);
            Assert.AreEqual(1, friend.Guest.HungLamps.Count, "31 away it still hangs");
            if (what == "falls")
                host.Hurt(1, 500, HurtFrom.NoArmourHelps);
            else if (what == "goes too far")
                Move(reed, 193.5f);
            else if (what == "no longer has it")
                HostsBag(reed).Put(10, default);
            else if (what == "leaves")
                Leave(reed);
            else
            {
                host.Hurt(1, 500, HurtFrom.NoArmourHelps);
                host.StartAgain(new[] { 1 });
            }
            Fight(0.5);
            Assert.IsEmpty(host.Weapons.HungLamps.All);
            Assert.IsEmpty(friend.Guest.HungLamps);
        }

        [Test]
        public void WhoeverHangsItAndFallsAtOnceHasNoneOnEitherSide()
        {
            Pc reed = Keeper(), friend = Joined(2, 163.5f);
            var refused = new List<(WeaponAsk, HitRefusal)>();
            reed.Guest.WeaponRefused += (ask, number, why) => refused.Add((ask, why));
            HoldsLamp(reed);
            // Before it is there.
            host.Hurt(1, 500, HurtFrom.NoArmourHelps);
            Fight(1);
            AssertTheSameLamps(reed, friend);
            Assert.IsEmpty(friend.Guest.HungLamps);
            CollectionAssert.AreEqual(new[] { (WeaponAsk.HoldLamp, HitRefusal.TooOften) }, refused);
        }

        [Test]
        public void NothingOfItIsInTheSavedWorld()
        {
            Pc reed = Keeper();
            byte[] before = objects.Pack(Chunk.Of(new Spot(160, Ground)));
            HoldsLamp(reed);
            Fight(1);
            CollectionAssert.AreEqual(before, objects.Pack(Chunk.Of(new Spot(160, Ground))));
            Assert.IsTrue(objects.IsFree(new Spot(160, Ground)));
        }

        // ---- A friend as the light

        // Reed's moths circle friend 2, at 165.5.
        private (Pc Reed, Pc Friend, Pc Wick) Circled(int moths)
        {
            Pc reed = Keeper(), friend = Joined(2, 165.5f), wick = JoinedHere(3, 158.5f, With());
            // It would be the next light without the thread.
            Dummy(162);
            HoldsLamp(reed);
            Fight(moths + 0.5 - 0.46 - 0.3);
            Holds(reed, ThreadEnd.OnPlayer(2));
            HoldsLamp(reed);
            Fight(1.3);
            Assert.AreEqual(moths, wick.Guest.Swarms.Single().Moths);
            return (reed, friend, wick);
        }

        [Test]
        public void TheMothsCircleTheFriendTheThreadIsOnForTenSeconds()
        {
            (Pc reed, Pc friend, Pc wick) = Circled(4);
            AssertTheSameLamps(reed, friend, wick);
            MothSwarm swarm = friend.Guest.Swarms.Single();
            Assert.AreEqual((2, 4, 3), (swarm.Friend, swarm.Moths, swarm.Stops));
            Assert.AreEqual((3, 0), (friend.Guest.StopsLeft(now), reed.Guest.StopsLeft(now)));
            // Nobody tells them when it is over.
            Assert.AreEqual((3, 0), (friend.Guest.StopsLeft(swarm.Until - 0.01), friend.Guest.StopsLeft(swarm.Until)));
            Assert.AreEqual(60_000, Mobs[Mobs.Ids.Single()].Health);
            AssertTheSameLamps(Joined(4, 159.5f));
            Play(swarm.Until - now + 0.5);
            Assert.AreEqual(0, friend.Guest.StopsLeft(now));
            Assert.IsEmpty(wick.Guest.Swarms);
            Assert.IsEmpty(friend.Guest.Swarms);
        }

        [Test]
        public void TheyStopThreeMothsOfAMothLampAndTheFourthHits()
        {
            (Pc reed, Pc friend, Pc wick) = Circled(8);
            int moth = Moth(170);
            Play(0.5);
            HurtBy by = Strike(friend, moth);
            var stopped = new List<int>();
            var heard = pcs.ToDictionary(pc => pc, pc => new List<int>());
            host.ShotStopped += (what, shot) => stopped.Add(what.Equals(by) ? shot : -1);
            foreach (Pc pc in pcs)
                pc.Guest.ShotStopped += (what, shot) => heard[pc].Add(what.Equals(by) ? shot : -1);

            // All at the same moment, before the Host has said anything to the first.
            Assert.IsTrue(friend.Guest.StopShot(by, 4, now, friend.Body));
            Assert.AreEqual(2, friend.Guest.StopsLeft(now));
            Assert.IsTrue(friend.Guest.StopShot(by, 0, now, friend.Body));
            Assert.IsTrue(friend.Guest.StopShot(by, 1, now, friend.Body));
            Assert.IsFalse(friend.Guest.StopShot(by, 2, now, friend.Body));
            friend.Guest.BeHit(by, now, friend.Body);
            Fight(0.5, () => Assert.AreEqual(0, friend.Guest.StopsLeft(now)));

            CollectionAssert.AreEqual(new[] { 4, 0, 1 }, stopped);
            CollectionAssert.AreEqual(stopped, heard[reed]);
            CollectionAssert.AreEqual(stopped, heard[wick]);
            Assert.IsEmpty(heard[friend], "they know it");
            Assert.Less(Life(2).Health, 100);
            Assert.IsEmpty(wick.Guest.Swarms, "they fly off");
            AssertTheSameLamps(reed, friend, wick);
        }

        [Test]
        public void WithTwoMothsTwoAreStoppedAndTheThirdIsNot()
        {
            (Pc _, Pc friend, Pc _) = Circled(2);
            int moth = Moth(170);
            Play(0.5);
            HurtBy by = Strike(friend, moth);
            Assert.IsTrue(friend.Guest.StopShot(by, 0, now, friend.Body));
            Fight(0.5);
            Assert.AreEqual((1, 1), (friend.Guest.Swarms.Single().Moths, friend.Guest.StopsLeft(now)));
            Assert.IsTrue(friend.Guest.StopShot(by, 1, now, friend.Body));
            Assert.IsFalse(friend.Guest.StopShot(by, 2, now, friend.Body));
        }

        [Test]
        public void ABeeIsStoppedOnlyRoundWhomItIsAfter()
        {
            (Pc _, Pc friend, Pc _) = Circled(3);
            int gulp = Gulp(168);
            Play(0.5);
            host.LetBeesOut(gulp, 2, 168, Ground + 0.5f);
            host.LetBeesOut(gulp, 1, 168, Ground + 0.5f);
            Play(0.3);
            int his = friend.Guest.Bees.First(bee => bee.Value.Player == 2).Key, reeds = friend.Guest.Bees.First(bee => bee.Value.Player == 1).Key;
            friend.Guest.StopShot(HurtBy.Bee(reeds), 0, now, friend.Body);
            friend.Guest.StopShot(HurtBy.Bee(his), 0, now, friend.Body);
            Play(0.3);
            Assert.AreEqual((5, false, true), (host.Bees.Count, host.Bees.ContainsKey(his), host.Bees.ContainsKey(reeds)));
            Assert.AreEqual(2, friend.Guest.StopsLeft(now), "a no costs none");
            AssertTheSameBees(friend);
        }

        [Test]
        public void NothingElseIsASmallThrownThingAndEachIsStoppedOnce()
        {
            (Pc _, Pc friend, Pc _) = Circled(3);
            int moth = Moth(170), pipe = Mobs.Add(new MobState(MobKind.Downpipe, 171, Ground + 1, true)), trundler = Mobs.Ids.First();
            HushFights();
            host.BossAttacks(Hush.Number, (int)HushMove.Slam, 1, now, Hall.Middle, HushOrders.Slam(165));
            Play(0.5);
            HurtBy resting = HurtBy.Mob(moth, friend.Guest.Mobs[moth]);
            HurtBy water = Strike(friend, pipe), runs = Strike(friend, trundler), flies = Strike(friend, moth);
            HurtBy heavy = HurtBy.Mob(moth, friend.Guest.Mobs[moth], isHeavy: true);
            foreach ((HurtBy by, int shot) in new[] { (resting, 0), (water, 0), (runs, 0), (heavy, 0), (flies, 5), (HurtBy.Host, 0), (HurtBy.Bee(77), 0),
                (HurtBy.Boss(Hush.Number, friend.Guest.Attacks[Hush.Number].Number), 0) })
            {
                Assert.IsTrue(friend.Guest.StopShot(by, shot, now, friend.Body));
                Play(0.3);
                Assert.AreEqual(3, friend.Guest.StopsLeft(now), $"{by.Of} {by.Number} {by.Part} {shot}");
            }
            for (int i = 0; i < 2; i++)
            {
                friend.Guest.StopShot(flies, 4, now, friend.Body);
                Play(0.3);
                Assert.AreEqual(2, friend.Guest.StopsLeft(now), "the second time it is gone already");
            }
        }

        [Test]
        public void WhenTheFriendFallsTheyFlyOff()
        {
            (Pc reed, Pc friend, Pc wick) = Circled(3);
            host.Hurt(2, 500, HurtFrom.NoArmourHelps);
            Play(0.5);
            Assert.IsEmpty(wick.Guest.Swarms);
            AssertTheSameLamps(reed, friend, wick);
        }

        [Test]
        public void AGhostIsNoLight()
        {
            Pc reed = Keeper(), friend = Joined(2, 165.5f);
            int mob = Dummy(162);
            host.Hurt(2, 500, HurtFrom.NoArmourHelps);
            Play(0.5);
            Holds(reed, ThreadEnd.OnPlayer(2));
            HangsAndClicks(reed, 2);
            Fight(2);
            Assert.AreEqual(ThreadEnd.OnPlayer(2), host.ThreadOf(1));
            Assert.AreEqual(60_000 - 10, Mobs[mob].Health);
            Assert.IsEmpty(friend.Guest.Swarms);
        }

        // ---- Whoever cheats, and what is damaged

        [Test]
        public void ForgedAndDamagedRequestsHangNothingAndOneFromElsewhereHangsWhereTheHostSeesThem()
        {
            Pc cheat = Keeper();
            var refused = new List<HitRefusal>();
            cheat.Guest.WeaponRefused += (ask, number, why) => refused.Add(why);
            cheat.Guest.HoldLamp(77, cheat.Body);
            cheat.Guest.HoldLamp(Swing(cheat).Use, cheat.Body);
            Fight(1);
            CollectionAssert.AreEqual(new[] { HitRefusal.UnknownUse, HitRefusal.UnknownUse }, refused);
            Assert.IsEmpty(host.Weapons.HungLamps.All);

            Blow tap = Swing(cheat, ItemKind.PorchLight);
            Fight(0.45);
            cheat.Guest.HoldLamp(tap.Use, new Body(200, Ground + 0.4f, 0.8f, 0.8f));
            byte[] honest = cheat.ToHost.Sent.Last();
            Assert.AreEqual(HoldLampRequest, honest[0]);
            cheat.ToHost.Cut();
            for (int length = 0; length < honest.Length; length++)
                host.Hear(1, honest.Take(length).ToArray());
            host.Hear(1, honest.Append((byte)0).ToArray());
            Assert.IsEmpty(host.Weapons.HungLamps.All);
            host.Hear(1, honest);
            Assert.AreEqual((160.5f, Ground + 0.4f), (host.Weapons.HungLamps.All.Single().X, host.Weapons.HungLamps.All.Single().Y));
            host.Hear(1, honest);
            Fight(0.5);
            Assert.AreEqual(1, cheat.Guest.HungLamps.Count, "the same request counts once");
        }

        [Test]
        public void ALampThatIsAskedForFromNowhereHangsWhereTheHostSeesThem()
        {
            Pc cheat = Keeper();
            Blow tap = Swing(cheat, ItemKind.PorchLight);
            Fight(0.45);
            cheat.Guest.HoldLamp(tap.Use, new Body(float.NaN, float.PositiveInfinity, 0.8f, 0.8f));
            Fight(0.5);
            foreach (HungLamp lamp in cheat.Guest.HungLamps.Concat(host.Weapons.HungLamps.All))
                Assert.AreEqual((160.5f, Ground + 0.4f), (lamp.X, lamp.Y));
        }

        [Test]
        public void DamagedNewsOfThemChangesNothing()
        {
            (Pc reed, Pc friend, Pc _) = Circled(3);
            HoldsLamp(reed);
            int moth = Moth(170);
            Play(0.5);
            friend.Guest.StopShot(Strike(friend, moth), 1, now, friend.Body);
            Play(0.5);
            byte[] lights = reed.ToGuest.Sent.Last(message => message[0] == PorchLightsMessage),
                flying = reed.ToGuest.Sent.Last(message => message[0] == MothsFlyMessage && message.Length > 11),
                stopped = reed.ToGuest.Sent.Last(message => message[0] == ShotStoppedMessage);
            Assert.AreEqual((1, 1), ((int)lights[1], (int)lights[22]), "a lamp and a swarm");
            int events = 0;
            reed.Guest.ShotStopped += (by, shot) => events++;
            foreach (byte[] message in new[] { lights, flying, stopped })
                for (int length = 1; length <= message.Length + 1; length++)
                    if (length != message.Length)
                        reed.Guest.Hear(message.Concat(new byte[1]).Take(length).ToArray());
            byte[] nan = BitConverter.GetBytes(float.NaN), never = BitConverter.GetBytes(double.NaN);
            foreach ((byte[] good, int at, byte[] wrong) in new[]
            {
                (lights, 1, new byte[] { 2 }), (lights, 6, nan), (lights, 10, nan), (lights, 14, never), (lights, 22, new byte[] { 2 }),
                (lights, 27, new byte[] { 9 }), (lights, 28, new byte[] { 0 }), (lights, 28, new byte[] { 3 }), (lights, 28, new byte[] { 4 }), (lights, 29, never),
                (flying, 1, never), (flying, 9, new byte[] { 200 }), (flying, 15, nan), (flying, 19, nan), (stopped, 1, new byte[] { 99 })
            })
            {
                var message = (byte[])good.Clone();
                wrong.CopyTo(message, at);
                reed.Guest.Hear(message);
            }
            Assert.AreEqual(0, events);
            AssertTheSameLamps(reed);
            reed.Guest.Hear(stopped);
            Assert.AreEqual(1, events);
        }

        [Test]
        public void NobodyAsksForItBeforeTheyAreIn()
        {
            Pc reed = Connect(1, character: Armed(ItemKind.PorchLight));
            reed.Guest.HoldLamp(1, reed.Body);
            Assert.IsFalse(reed.Guest.StopShot(HurtBy.Bee(1), 0, now, reed.Body));
            Assert.IsEmpty(reed.ToHost.Sent);
        }

        // ---- All together

        [Test]
        public void EverybodySeesTheSameLampsInTheEndWhateverTheyDo([Range(1, 6)] int seed)
        {
            var random = new Random(seed);
            var here = new List<Pc>();
            for (int player = 1; player <= 3; player++)
                here.Add(Joined(player, 157.5f + player * 2, Armed(ItemKind.PorchLight), seed));
            here.Add(JoinedHere(4, 165.5f, Armed(ItemKind.PorchLight)));
            int swarms = 0, rushes = 0, lamps = 0, stopped = 0;
            host.ShotStopped += (by, shot) => stopped++;
            int moth = Moth(168);
            for (double end = now + 120; now < end;)
            {
                if (!Mobs.Has(moth))
                    moth = Moth(168);
                while (Mobs.Ids.Count() < 3)
                    Dummy(154 + random.Next(16), 40);
                Fight(0.1, () =>
                {
                    Assert.AreEqual(host.Weapons.HungLamps.All.Count, host.Weapons.HungLamps.All.Select(lamp => lamp.Player).Distinct().Count(), "one for each");
                    swarms = Math.Max(swarms, host.Weapons.Swarms.At(now).Count());
                    rushes = Math.Max(rushes, host.Weapons.Rushes.Count);
                    lamps = Math.Max(lamps, host.Weapons.HungLamps.All.Count);
                });
                Pc pc = here[random.Next(4)];
                switch (random.Next(14))
                {
                    case 0: case 1: case 2:
                        HoldsLamp(pc);
                        break;
                    case 3: case 4:
                        pc.Guest.Hold(ThreadEnd.OnPlayer(1 + random.Next(4)), pc.Body);
                        break;
                    case 5:
                        pc.Guest.LetGo(pc.Body);
                        break;
                    case 6:
                        Move(pc, 154.5f + random.Next(16));
                        break;
                    case 7:
                        if (Mobs.Has(moth))
                            Mobs.Set(moth, Mobs[moth].Doing(MobAct.Strikes, now, 160, Ground));
                        // It flies at whoever has moths round them.
                        Fight(0.3);
                        foreach (Pc one in here.Where(one => one.Guest.StopsLeft(now) > 0 && one.Guest.Mobs.ContainsKey(moth)))
                            one.Guest.StopShot(HurtBy.Mob(moth, one.Guest.Mobs[moth]), random.Next(5), now, one.Body);
                        break;
                    case 8:
                        HitsWithAMoth(pc, HitTarget.Mob(Mobs.Ids.ElementAt(random.Next(Mobs.Ids.Count()))));
                        break;
                    case 9:
                        // More than 32 from any lamp here.
                        Move(pc, 203.5f);
                        break;
                    case 10:
                        Stack weapon = HostsBag(pc)[10];
                        HostsBag(pc).Put(10, default);
                        Fight(0.2);
                        HostsBag(pc).Put(10, weapon);
                        break;
                    case 11:
                        // The Host's own player stays.
                        if (pc.Player == 4 || random.Next(3) > 0)
                            break;
                        Leave(pc);
                        here[pc.Player - 1] = Joined(pc.Player, 157.5f + pc.Player * 2, Armed(ItemKind.PorchLight), seed);
                        break;
                    default:
                        if (pc.Guest.Mobs.TryGetValue(moth, out MobState it))
                            pc.Guest.StopShot(HurtBy.Mob(moth, it), random.Next(5), now, pc.Body);
                        break;
                }
                if (random.Next(60) == 0)
                    host.Hurt(pc.Player, 500, HurtFrom.NoArmourHelps);
            }
            Play(4);
            Assert.IsEmpty(host.Weapons.Rushes);
            AssertTheSameLamps(here.ToArray());
            Assert.AreEqual((true, true, true, true), (swarms > 0, rushes > 0, lamps > 1, stopped > 0), "otherwise it was too tame");
            foreach (Pc pc in here.Take(3).ToList())
                Leave(pc);
            Play(1);
            Assert.IsTrue(host.Weapons.HungLamps.All.All(lamp => lamp.Player == 4), "nothing stays behind");
        }
    }
}
