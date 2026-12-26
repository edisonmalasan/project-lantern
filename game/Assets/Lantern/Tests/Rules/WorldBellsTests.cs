using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // The Sleepy Bells between the PCs (#80): the Host steps them, everybody sees them, and whoever swings by rings them.
    // Where they hang and how they fall is SleepyBellsTests' matter.
    public sealed partial class WorldMessagesTests
    {
        private const byte BellsMessage = 118, RingRequest = 46;
        // Under the ceiling of ARoomToSwingIn, and a body beside it that touches it.
        private const float BesideThem = Ceiling - 0.5f;

        private Pc Ringer(bool isTheHosts = false, float x = 160.5f)
        {
            ARoomToSwingIn();
            return Attacker(isTheHosts, x, ItemKind.SleepyBells);
        }

        private SleepyBells CallBells(Pc pc)
        {
            Swing(pc, ItemKind.SleepyBells);
            Fight(0.5);
            SleepyBells bells = host.Weapons.Bells.Of(pc.Player);
            Assert.IsNotNull(bells, "they are out");
            return bells;
        }

        // It has all bells where the Host has them.
        private void AssertTheSameBells(params Pc[] all)
        {
            foreach (Pc pc in all)
            {
                CollectionAssert.AreEquivalent(host.Weapons.Bells.All.Select(one => one.Owner), pc.Guest.Bells.Keys, $"player {pc.Player}: whose");
                foreach (SleepyBells there in host.Weapons.Bells.All)
                    CollectionAssert.AreEqual(there.Bells, pc.Guest.Bells[there.Owner], $"player {pc.Player}: those of {there.Owner}");
            }
        }

        private static int BellsTold(Pc pc) => pc.ToGuest.Sent.Count(message => message[0] == BellsMessage);

        private static int RingsAsked(Pc pc) => pc.ToHost.Sent.Count(message => message[0] == RingRequest);

        private static BellMood[] MoodsOf(SleepyBells bells) => bells.Bells.Select(bell => bell.Mood).ToArray();

        // On a thread, with the middle of their body there.
        private void Swings(Pc pc, float x)
        {
            pc.Body = new Body(x, BesideThem, 0.8f, 0.8f);
            host.See(pc.Player, pc.Body);
            Fight(0.1);
            var end = ThreadEnd.OnBlock(new Spot((int)x + 2, Ceiling), CellSide.Bottom);
            Assert.AreEqual(Refusal.None, pc.Guest.Hold(end, pc.Body));
            Fight(0.3);
            Assert.AreEqual(end, host.ThreadOf(pc.Player));
        }

        // ---- Everybody sees them

        [Test]
        public void TheBellsComeOutAndEveryPcSeesThemWhereTheHostHasThem([Values] bool isTheHosts)
        {
            Pc reed = Ringer(isTheHosts), friend = Joined(2, 163.5f);
            Fight(1);
            CollectionAssert.IsEmpty(friend.Guest.Bells, "none before the first swing");
            CallBells(reed);
            Fight(0.5);
            AssertTheSameBells(reed, friend);
            CollectionAssert.AreEqual(new[] { (160.5f, 153.7f), (158.5f, 153.7f), (162.5f, 153.7f) },
                friend.Guest.Bells[reed.Player].Select(bell => (bell.X, (float)Math.Round(bell.Y, 2))).ToArray());

            Move(reed, 170.5f);
            Fight(2);
            Assert.AreEqual(170.5f, friend.Guest.Bells[reed.Player][0].X);
            AssertTheSameBells(reed, friend);
        }

        [Test]
        public void TheyAreToldTenTimesASecondWhileTheyGlideAndNotAtAllWhileTheyHang()
        {
            Pc reed = Ringer(), friend = Joined(2, 163.5f);
            CallBells(reed);
            Fight(1);
            int told = BellsTold(friend);
            Fight(2);
            Assert.AreEqual(told, BellsTold(friend), "they hang");
            // 12 Blocks at 12 a second.
            Move(reed, 172.5f);
            Fight(2);
            Assert.That(BellsTold(friend) - told, Is.InRange(9, 14));
        }

        [Test]
        public void TheHostsOwnPlayerSeesEveryStepOfAGlide()
        {
            Pc wick = Ringer(isTheHosts: true);
            CallBells(wick);
            Move(wick, 172.5f);
            var columns = new HashSet<float>();
            Fight(0.8, () =>
            {
                AssertTheSameBells(wick);
                columns.Add(wick.Guest.Bells[wick.Player][0].X);
            });
            Assert.Greater(columns.Count, 30, "and not ten a second");
        }

        [Test]
        public void WhatABellDoesIsToldAtOnceAndNotWithTheNextOfTheTen([Values(10f, 10.7f, 11.3f)] float far)
        {
            Pc reed = Ringer(), friend = Joined(2, 163.5f);
            SleepyBells bells = CallBells(reed);
            Move(reed, 160.5f + far);
            Dummy(160.5f + far);
            var seen = new HashSet<BellMood>();
            for (double end = now + 4; now < end;)
            {
                BellMood[] before = MoodsOf(bells);
                int told = BellsTold(friend);
                PlayATick();
                if (!before.SequenceEqual(MoodsOf(bells)))
                    Assert.AreEqual(told + 1, BellsTold(friend), string.Join(" ", MoodsOf(bells)));
                seen.UnionWith(MoodsOf(bells));
            }
            Assert.AreEqual(5, seen.Count, "all that a bell does");
        }

        [Test]
        public void TheListOfBellsCarriesTheHostsClock()
        {
            Pc reed = Ringer(), friend = Joined(2, 163.5f);
            CallBells(reed);
            Move(reed, 172.5f);
            Fight(0.8);
            Assert.That(friend.Guest.BellsAt, Is.InRange(now - 0.3, now - 0.07));
        }

        [Test]
        public void WhoeverJoinsLaterSeesTheBellsThatHang([Values] bool isTheHosts)
        {
            Pc reed = Ringer();
            CallBells(reed);
            Fight(1);
            AssertTheSameBells(isTheHosts ? JoinedHere(3, 158.5f, With()) : Joined(2, 163.5f));
        }

        [Test]
        public void ABellHurtsWhatIsBelowForEverybodyAndGivesNoLight([Values] bool floats)
        {
            Pc reed = floats ? Attacker(false, 160.5f, ItemKind.SleepyBells) : Ringer(), friend = Joined(2, 163.5f);
            int light = 0;
            host.LightWon += (player, much) => light += much;
            CallBells(reed);
            int dummy = Dummy(160.5f);
            Fight(5.2);
            Assert.AreEqual(3 * (floats ? SleepyBells.FloatingDamage : SleepyBells.Damage), 60_000 - Mobs[dummy].Health);
            Fight(0.5);
            Assert.AreEqual(Mobs[dummy].Health, friend.Guest.Mobs[dummy].Health);
            Assert.AreEqual(0, light);
        }

        [Test]
        public void AGateStopsABellThatComesFromItsSide([Values] bool isAbove)
        {
            Pc reed = Ringer();
            CallBells(reed);
            int dummy = Dummy(160.5f);
            var from = new List<Body>();
            host.IsGuarded = (mob, body) =>
            {
                from.Add(body);
                return isAbove == body.Y > Mobs[mob].Y;
            };
            var seen = MobHitsOf(reed);
            Fight(1);
            Assert.AreEqual((dummy, isAbove), (seen.Single().Mob, seen.Single().Blocked));
            // What fell on it came from above, however far into it the bell has got.
            if (!isAbove)
                Assert.AreEqual(MobSide.Above, seen.Single().Side);
            Assert.AreEqual((160.5f, true), (from.Single().X, from[0].Y > Ground + 0.6f), "it looks from where the bell is");
            Assert.AreEqual(isAbove ? 0 : SleepyBells.Damage, 60_000 - Mobs[dummy].Health);
        }

        [Test]
        public void AKillOfABellGivesCoinsOnlyWhenAllWhoAreNearHaveStoodStill([Values] bool isStill)
        {
            Pc reed = Ringer();
            CallBells(reed);
            var got = GotBy(reed);
            StandForTwoMinutes(reed, isStill);
            Fight(1);
            Dummy(reed.Body.X, health: 5);
            Fight(2);
            Assert.AreEqual(1, got.Count);
            Assert.AreEqual(isStill, got[0].Things == 0, $"{got[0].Things} things");
        }

        [Test]
        public void TheyGoForEverybodyWithTheBagTheBoxTheKettleARestartAndTheirPlayer([Range(1, 5)] int end)
        {
            ARoomToSwingIn();
            Pc reed = Joined(1, character: Armed(ItemKind.SleepyBells, ItemKind.GrumpyBox, ItemKind.WalkingKettle)), friend = Joined(2, 163.5f);
            CallBells(reed);
            Assert.IsTrue(friend.Guest.Bells.ContainsKey(1));
            switch (end)
            {
                case 1:
                    host.WhoIs(1).Bag.Put(10, default);
                    break;
                case 2:
                    PutBox(reed, new Spot(162, Ground));
                    break;
                case 3:
                    CallKettle(reed);
                    break;
                case 4:
                    host.Hurt(1, 100, HurtFrom.Boss);
                    host.StartAgain(new[] { 1 });
                    break;
                default:
                    Leave(reed);
                    break;
            }
            Fight(0.5);
            Assert.IsNull(host.Weapons.Bells.Of(1));
            CollectionAssert.IsEmpty(friend.Guest.Bells);
        }

        [Test]
        public void TheBellsOfAGhostWaitWhereTheyAreAndDropOnNobody()
        {
            Pc reed = Ringer(), friend = Joined(2, 175.5f);
            CallBells(reed);
            host.Hurt(reed.Player, 100, HurtFrom.Boss);
            Assert.AreEqual(LifeState.Ghost, Life(reed.Player).State);
            int dummy = Dummy(160.5f);
            Move(reed, 168.5f);
            Fight(2);
            Assert.AreEqual(60_000, Mobs[dummy].Health);
            Assert.AreEqual((BellMood.Hangs, 160.5f), (friend.Guest.Bells[reed.Player][0].Mood, friend.Guest.Bells[reed.Player][0].X));
        }

        // ---- Ringing them

        [Test]
        public void WhoeverSwingsByRingsThemForEverybody([Values] bool isTheHosts, [Values] bool own)
        {
            Pc reed = Ringer(own && isTheHosts), friend = isTheHosts && !own ? JoinedHere(3, 170.5f, With()) : Joined(2, 170.5f);
            SleepyBells bells = CallBells(reed);
            // 3.5 beside the right one: only a rung bell gets there.
            int dummy = Dummy(166);
            Fight(1);
            Assert.AreEqual(60_000, Mobs[dummy].Health);
            Pc ringer = own ? reed : friend, other = own ? friend : reed;
            Swings(ringer, own ? 161.2f : 162.9f);
            var fell = new HashSet<double>();
            Assert.IsTrue(ringer.Guest.RingBells(ringer.Body, now));
            Fight(1, () =>
            {
                if (other.Guest.Bells[reed.Player].All(bell => bell.Mood == BellMood.Falls))
                    fell.Add(other.Guest.Bells[reed.Player][0].Since);
            });
            Assert.AreEqual(1, fell.Count, "all three, at once");
            Assert.AreEqual(60_000 - SleepyBells.Damage, Mobs[dummy].Health);
            Fight(2);
            Assert.IsTrue(bells.Bells.All(bell => bell.Mood == BellMood.Hangs), "back up");
            AssertTheSameBells(reed, friend);
        }

        [Test]
        public void ABellFromBehindAHillRamHurtsItHalfAsMuchAgain([Values] bool fromBehind)
        {
            Pc reed = Ringer();
            CallBells(reed);
            // Only the right bell sees it, from 162.5, and lands on its middle.
            int ram = Ram(163.5f, facesRight: fromBehind);
            var struck = new List<int>();
            host.MobStruck += (which, player, damage) => struck.Add(damage);
            Fight(4);
            int takes = Mob.Of(MobKind.HillRam).DamageFrom(SleepyBells.Damage, fromBehind);
            Assert.GreaterOrEqual(struck.Count, 2);
            CollectionAssert.AreEqual(Enumerable.Repeat(takes, struck.Count).ToArray(), struck);
            Assert.AreEqual(60_000 - takes * struck.Count, Mobs[ram].Health);
        }

        [Test]
        public void NobodyRingsThemWithoutAThreadOrFromTooFarOrWhileTheyAreDown()
        {
            Pc reed = Ringer(), friend = Joined(2, 170.5f);
            CallBells(reed);
            var beside = new Body(162.9f, BesideThem, 0.8f, 0.8f);
            Assert.IsFalse(friend.Guest.RingBells(beside, now), "on foot");
            Swings(friend, 163.6f);
            // The right bell is at 162.5: 0.7 from that body, and 0.5 from this one.
            Assert.IsFalse(friend.Guest.RingBells(friend.Body, now), "too far");
            var near = new Body(163.4f, BesideThem, 0.8f, 0.8f);
            Assert.IsTrue(friend.Guest.RingBells(near, now));
            Fight(0.7);
            Assert.IsTrue(friend.Guest.Bells[reed.Player].All(bell => bell.Mood == BellMood.Returns));
            Assert.IsFalse(friend.Guest.RingBells(near, now), "they are down");
            // Also not beside one, where it lies.
            SleepyBell down = friend.Guest.Bells[reed.Player][2];
            Assert.Less(down.Y, BesideThem - 1);
            Assert.IsFalse(friend.Guest.RingBells(new Body(down.X, down.Y, 0.8f, 0.8f), now), "one that is down");
            Assert.AreEqual(1, RingsAsked(friend));
        }

        [Test]
        public void TheHostRingsForNobodyWhoseThreadIsGoneOrWhoIsElsewhere([Range(1, 3)] int why)
        {
            Pc reed = Ringer(), friend = Joined(2, 170.5f);
            SleepyBells bells = CallBells(reed);
            Swings(friend, 162.9f);
            if (why == 1)
                host.EndThreads(friend.Player);
            Body says = friend.Body;
            if (why == 2)
                // They were seen far off for longer than a request may be behind.
                for (int i = 0; i < 100; i++)
                {
                    host.See(friend.Player, new Body(172.5f, BesideThem, 0.8f, 0.8f));
                    PlayATick();
                }
            Assert.IsTrue(friend.Guest.RingBells(says, now));
            if (why == 3)
                host.Weapons.Helpers.Clear();
            var moods = new HashSet<BellMood>();
            Fight(0.5, () => moods.UnionWith(MoodsOf(bells)));
            CollectionAssert.AreEqual(new[] { BellMood.Hangs }, moods.ToArray());
            Assert.AreEqual(Refusal.NothingThere, LastAnswer(friend));
        }

        [Test]
        public void TwoWhoSwingByWithinASecondAreOneRingingAndWhoeverStaysAsksTwiceASecondAtMost()
        {
            Pc reed = Ringer(), friend = Joined(2, 170.5f), third = Joined(3, 172.5f);
            SleepyBells bells = CallBells(reed);
            Swings(friend, 162.9f);
            Swings(third, 158.1f);
            var rung = new HashSet<double>();
            int asked = 0;
            Fight(5.5, () =>
            {
                foreach (Pc pc in new[] { friend, third })
                    if (pc.Guest.RingBells(pc.Body, now))
                        asked++;
                if (bells.Bells.All(bell => bell.Mood == BellMood.Falls))
                    rung.Add(bells.Bells[0].Since);
            });
            Assert.AreEqual(2, rung.Count);
            Assert.AreEqual(3, rung.Max() - rung.Min(), 0.7);
            Assert.AreEqual(asked, RingsAsked(friend) + RingsAsked(third));
            // Up there for about 1.5 s of each 3 at most.
            Assert.That(asked, Is.InRange(4, 16));
        }

        [Test]
        public void WhoeverSwingsByTwoPlayersBellsRingsBoth()
        {
            Pc reed = Ringer(), glim = Joined(2, 161.5f, Armed(ItemKind.SleepyBells)), friend = Joined(3, 170.5f);
            SleepyBells reeds = CallBells(reed), glims = CallBells(glim);
            Swings(friend, 162.9f);
            friend.Guest.RingBells(friend.Body, now);
            var fell = new HashSet<int>();
            Fight(0.5, () =>
            {
                foreach (SleepyBells bells in new[] { reeds, glims })
                    if (MoodsOf(bells).All(mood => mood == BellMood.Falls))
                        fell.Add(bells.Owner);
            });
            CollectionAssert.AreEquivalent(new[] { 1, 2 }, fell);
        }

        [Test]
        public void WhoeverRingsAFriendsBellsHasHelpedAndSharesInWhatTheyBeat([Values] bool rings, [Values] bool isRefused)
        {
            Pc reed = Ringer(), friend = Joined(2, 170.5f);
            CallBells(reed);
            var owners = GotBy(reed);
            var friends = GotBy(friend);
            Swings(friend, 162.9f);
            if (isRefused)
                // Their own PC does not know yet, and asks.
                host.EndThreads(friend.Player);
            if (rings)
                Assert.IsTrue(friend.Guest.RingBells(friend.Body, now));
            Dummy(160.5f, health: SleepyBells.Damage);
            Fight(1.5);
            Assert.AreEqual((1, rings && !isRefused ? 1 : 0), (owners.Count, friends.Count));
        }

        // ---- What cannot be

        [Test]
        public void TheBellsAndTheRingingAreReadWholeOrNotAtAll()
        {
            Pc reed = Ringer(), friend = Joined(2, 170.5f);
            SleepyBells bells = CallBells(reed);
            Swings(friend, 162.9f);
            friend.Guest.RingBells(friend.Body, now);
            friend.ToHost.Cut();
            byte[] ring = friend.ToHost.Sent.Single(message => message[0] == RingRequest);
            for (int length = 1; length < ring.Length; length++)
                host.Hear(2, ring.Take(length).ToArray());
            host.Hear(2, ring.Append((byte)0).ToArray());
            CollectionAssert.AreEqual(Enumerable.Repeat(BellMood.Hangs, 3), MoodsOf(bells));
            host.Hear(2, ring);
            CollectionAssert.AreEqual(Enumerable.Repeat(BellMood.Falls, 3), MoodsOf(bells));
            Fight(3);

            byte[] list = friend.ToGuest.Sent.Last(message => message[0] == BellsMessage);
            // Kind, clock, how many; then for each the owner and three times place, mood, since and whether it floats.
            Assert.AreEqual(1 + 8 + 1 + 4 + 3 * 18, list.Length);
            double at = friend.Guest.BellsAt;
            SleepyBell[] before = friend.Guest.Bells[1].ToArray();
            var changed = (byte[])list.Clone();
            changed[1] ^= 1;
            for (int length = 1; length < changed.Length; length++)
                friend.Guest.Hear(changed.Take(length).ToArray());
            friend.Guest.Hear(changed.Append((byte)0).ToArray());
            Bad(1, BitConverter.GetBytes(double.NaN));
            Bad(9, 2);
            Bad(14, BitConverter.GetBytes(float.NaN));
            Bad(18, BitConverter.GetBytes(float.PositiveInfinity));
            Bad(22, 5);
            Bad(23, BitConverter.GetBytes(double.NaN));
            Bad(31, 2);
            Assert.AreEqual(at, friend.Guest.BellsAt);
            CollectionAssert.AreEqual(before, friend.Guest.Bells[1]);

            void Bad(int from, params byte[] what)
            {
                var message = (byte[])changed.Clone();
                Array.Copy(what, 0, message, from, what.Length);
                friend.Guest.Hear(message);
            }
        }

        // ---- All together

        [Test]
        public void EverybodySeesTheSameBellsInTheEndWhateverTheyDo([Range(1, 4)] int seed)
        {
            ARoomToSwingIn();
            var random = new Random(seed);
            var here = new List<Pc>();
            SavedCharacter Character() => Armed(ItemKind.SleepyBells, ItemKind.WalkingKettle);
            for (int player = 1; player <= 3; player++)
                here.Add(Joined(player, 157.5f + player * 2, Character(), seed));
            here.Add(JoinedHere(4, 165.5f, Character()));
            int rung = 0, most = 0, hurt = 0;
            host.MobStruck += (mob, player, damage) => hurt++;
            for (double end = now + 60; now < end;)
            {
                while (Mobs.Ids.Count() < 3)
                    Dummy(150 + random.Next(24), 20);
                Fight(0.1, () =>
                {
                    foreach (Pc one in here)
                        if (one.Guest.RingBells(one.Body, now))
                            rung++;
                    most = Math.Max(most, host.Weapons.Bells.All.Count);
                });
                Pc pc = here[random.Next(4)];
                switch (random.Next(10))
                {
                    case 0: case 1:
                        Swing(pc, ItemKind.SleepyBells);
                        break;
                    case 2:
                        Swing(pc, ItemKind.WalkingKettle);
                        break;
                    case 3: case 4:
                        Move(pc, 150.5f + random.Next(24));
                        break;
                    case 5: case 6:
                        pc.Body = new Body(150.5f + random.Next(24), BesideThem, 0.8f, 0.8f);
                        host.See(pc.Player, pc.Body);
                        Fight(0.1);
                        pc.Guest.Hold(ThreadEnd.OnBlock(new Spot((int)pc.Body.X + 1, Ceiling), CellSide.Bottom), pc.Body);
                        break;
                    case 7:
                        // A hole in the ceiling, or it is mended.
                        var spot = new Spot(150 + random.Next(24), Ceiling);
                        truth[spot] = random.Next(2) == 0 ? default : new Block(BlockKind.Stone);
                        break;
                    case 8:
                        // The Host's own player stays.
                        if (pc.Player == 4 || random.Next(3) > 0)
                            break;
                        Leave(pc);
                        here[pc.Player - 1] = Joined(pc.Player, 157.5f + pc.Player * 2, Character(), seed);
                        break;
                    default:
                        if (random.Next(4) == 0)
                            host.Hurt(pc.Player, 500, HurtFrom.NoArmourHelps);
                        break;
                }
                foreach (SleepyBells bells in host.Weapons.Bells.All)
                    Assert.IsNull(host.Weapons.Helpers.Of(bells.Owner), "one helper key");
            }
            foreach (int mob in Mobs.Ids.ToArray())
                host.MobTakenAway(mob);
            Play(4);
            AssertTheSameBells(here.ToArray());
            Assert.AreEqual((true, true, true), (rung > 0, most > 1, hurt > 5), "otherwise it was too tame");
            foreach (Pc pc in here.Take(3).ToList())
                Leave(pc);
            Play(1);
            Assert.IsTrue(host.Weapons.Bells.All.All(bells => bells.Owner == 4), "nothing stays behind");
        }
    }
}
