using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
        private HealUse HomeKey(Pc pc, bool down = true, HomeStop stop = HomeStop.None) =>
            pc.Guest.ReadHeal(down, now, pc.Body, stop: stop);

        private void SendHeld(Pc pc)
        {
            Assert.AreEqual(HealUse.Held, pc.Guest.ReadHeal(true, now + 3, pc.Body));
            pc.Guest.ReadHeal(false, now + 3, pc.Body);
        }

        [Test]
        public void GoingHomeNeedsBothClocksAndOneFreshPress([Values] bool local)
        {
            LampAt(170);
            Pc a = local ? JoinedHere(1, 160.5f, With()) : Joined(1), b = Joined(2);
            var own = MovesOn(a);
            var friend = MovesOn(b);
            Assert.AreEqual(HealUse.Begin, HomeKey(a));
            Assert.IsTrue(a.Guest.HomeRing);
            Assert.AreEqual(local ? HomeResult.Lamp : HomeResult.None, a.Guest.HomeAnswer);
            double start = now;
            Play(0.5);
            Assert.AreEqual(HomeResult.Lamp, a.Guest.HomeAnswer);
            Assert.AreEqual(HomeSign.Lamp, b.Guest.HomeSigns[1]);
            Assert.IsEmpty(a.Guest.HomeSigns);
            Assert.AreEqual(HealUse.Cancel, a.Guest.ReadHeal(false, start + 2.99, a.Body));
            Play(3);
            Assert.IsEmpty(own);
            Assert.IsEmpty(b.Guest.HomeSigns);
            HomeKey(a);
            SendHeld(a);
            Play(2.9);
            Assert.IsEmpty(own);
            Play(0.6);
            CollectionAssert.AreEqual(new[] { (1, MovedWhy.Home) }, own);
            CollectionAssert.AreEqual(own, friend);
            AssertAt(171.5f, a.Body);
            Assert.AreEqual(HomeResult.Arrived, a.Guest.HomeAnswer);
            Assert.IsFalse(a.Guest.HomeRing);
            Assert.IsEmpty(b.Guest.HomeSigns);
            AssertStands(1, 100, 3);
            Assert.IsTrue(host.Hurt(1, 1, HurtFrom.NoArmourHelps));
            Pc late = Connect(3);
            var replay = MovesOn(late);
            late.Guest.Join();
            Play(1);
            Assert.IsEmpty(replay);
            Assert.IsEmpty(late.Guest.HomeSigns);
        }

        [Test]
        public void GoingHomeDoesNotFollowGivingHealingOrASpark()
        {
            LampAt(170);
            Pc a = Joined(1), b = Joined(2, 162.5f);
            var moves = MovesOn(a);
            host.GiveLight(1, 9);
            host.GiveLight(2, 9);
            Play(0.5);
            foreach (int space in new[] { 0, 3 })
            {
                host.GiveLight(2, -space);
                a.Guest.Hold(ThreadEnd.OnPlayer(2), a.Body);
                Play(0.4);
                Assert.AreEqual(HealUse.Give, HomeKey(a));
                Play(1.2);
                Assert.AreEqual(9, Life(2).Light);
                a.Guest.LetGo(a.Body);
                Play(0.4);
                Assert.AreEqual(HealUse.None, HomeKey(a));
                Play(3.4);
                Assert.AreEqual(HealUse.None, HomeKey(a));
                HomeKey(a, false);
            }
            Assert.AreEqual(6, Life(1).Light);
            host.Hurt(1, 10, HurtFrom.Boss);
            Play(0.5);
            Assert.AreEqual(HealUse.Heal, HomeKey(a));
            Play(1.2);
            Assert.AreEqual(100, Life(1).Health);
            Assert.AreEqual(HealUse.None, HomeKey(a));
            HomeKey(a, false);
            Assert.AreEqual(HealUse.Spark, a.Guest.ReadHeal(true, now, a.Body, spark: true));
            Play(4);
            Assert.AreEqual(HealUse.None, HomeKey(a));
            Assert.IsEmpty(moves);
            Assert.IsFalse(a.ToHost.Sent.Any(bytes => bytes[0] == 205));
        }

        [Test]
        public void GoingHomeRechecksLiveHealingAndBothThreadDirections([Values] bool incoming)
        {
            LampAt(170);
            Pc a = Joined(1), b = Joined(2, 162.5f);
            host.Hurt(1, 15, HurtFrom.Boss);
            host.GiveLight(1, -3);
            Play(5.2);
            host.GiveLight(1, 3);
            Assert.AreEqual(HealUse.Begin, HomeKey(a));
            Assert.IsTrue(a.Guest.HomeLowLight);
            Play(0.5);
            Assert.AreEqual(HomeResult.Heal, a.Guest.HomeAnswer);
            AssertStands(1, 85, 3);
            HomeKey(a, false);
            host.GiveLight(1, -3);
            Play(0.5);
            HomeKey(a);
            Play(0.5);
            Assert.AreEqual(HomeResult.Lamp, a.Guest.HomeAnswer);
            Pc holder = incoming ? b : a, held = incoming ? a : b;
            holder.Guest.Hold(ThreadEnd.OnPlayer(held.Player), holder.Body);
            holder.Guest.LetGo(holder.Body);
            Play(0.5);
            Assert.AreEqual(HomeResult.Thread, a.Guest.HomeAnswer);
            Assert.IsFalse(a.Guest.HomeRing);
            HomeKey(a, false);
            holder.Guest.Hold(ThreadEnd.OnPlayer(held.Player), holder.Body);
            Play(0.5);
            HomeKey(a);
            Play(0.4);
            Assert.AreEqual(incoming ? HomeResult.Thread : HomeResult.None, a.Guest.HomeAnswer);
            holder.Guest.LetGo(holder.Body);
            HomeKey(a, false);
            Play(0.5);
            HomeKey(a);
            SendHeld(a);
            Play(3.5);
            AssertAt(171.5f, a.Body);
            AssertStands(1, 85, 0);
        }

        [Test]
        public void GoingHomeRechecksEachGhostAfterTheFirstHelperGoes()
        {
            LampAt(30);
            // Too far from both helpers to be brought back while they hold.
            Pc b = Joined(2, 161.5f), a = Joined(1), c = Joined(3, 165.5f), d = Joined(4, 210.5f);
            host.Hurt(c.Player, 100, HurtFrom.Boss);
            host.Hurt(d.Player, 100, HurtFrom.Boss);
            Play(0.5);
            foreach (Pc pc in new[] { b, a })
            {
                HomeKey(pc);
                SendHeld(pc);
                foreach (byte[] message in pc.ToHost.Sent.Where(m => m[0] == 205))
                    host.Hear(pc.Player, message);
                pc.ToHost.Cut();
            }
            Play(3.5);
            AssertAt(31.5f, a.Body);
            AssertAt(161.5f, b.Body);
            Assert.AreEqual(HomeResult.Ghost, b.Guest.HomeAnswer);
            Assert.AreEqual(LifeState.Ghost, Life(3).State);
            Assert.AreEqual(LifeState.Ghost, Life(4).State);
        }

        [Test]
        public void GoingHomeFindsTwoSpacesOrKeepsOnePlayerHere([Values] bool onlyOne)
        {
            LampAt(170);
            if (onlyOne)
            {
                LampAt(30);
                Joined(3, 169.5f);
                Joined(4, 170.5f);
            }
            Pc a = Joined(1), b = Joined(2);
            foreach (Pc pc in new[] { a, b })
            {
                harbour.Lamps.Touch(pc.Character.Id, truth, objects[new Spot(170, Ground)]);
                HomeKey(pc);
                SendHeld(pc);
                foreach (byte[] message in pc.ToHost.Sent.Where(m => m[0] == 205))
                    host.Hear(pc.Player, message);
                pc.ToHost.Cut();
            }
            Play(3.5);
            AssertAt(171.5f, a.Body);
            AssertAt(onlyOne ? 160.5f : 169.5f, b.Body);
            Assert.AreEqual(onlyOne ? HomeResult.Changed : HomeResult.Arrived, b.Guest.HomeAnswer);
        }

        [Test]
        public void GoingHomeDoesNotChangeLampsUnderThePlayer()
        {
            LampAt(50);
            var spot = new Spot(170, Ground);
            objects.Put(new WorldObject((Thing)ItemKind.Lamp, spot));
            Pc a = JoinedHere(1, 160.5f, With());
            harbour.Lamps.Touch(a.Character.Id, truth, objects[spot]);
            HomeKey(a);
            SendHeld(a);
            Play(2.96);
            var below = new Spot(170, Ground - 1);
            truth[below] = default;
            objects.LetGo(below, loose);
            Play(0.2);
            Assert.AreEqual(HomeResult.Changed, a.Guest.HomeAnswer);
            AssertAt(160.5f, a.Body);
            HomeKey(a);
            SendHeld(a);
            Play(3.2);
            AssertAt(51.5f, a.Body);
        }

        [Test]
        public void GoingHomeWaitsForGroundAndSignsFollowTheWatchers()
        {
            MakeWorld(1200);
            LampAt(980);
            Pc a = Joined(1), b = Joined(2, 700);
            bool? waiting = null;
            a.Guest.Moved += (player, body, why) => waiting = a.Guest.WaitingForGround;
            HomeKey(a);
            Play(0.4);
            Assert.IsEmpty(b.Guest.HomeSigns);
            WalkTo(b, 161.5f);
            Play(0.5);
            Assert.AreEqual(HomeSign.Lamp, b.Guest.HomeSigns[1]);
            Pc c = Connect(3);
            c.Guest.Join();
            Play(0.6);
            Assert.AreEqual(HomeSign.Lamp, c.Guest.HomeSigns[1]);
            WalkTo(b, 700);
            Play(0.5);
            Assert.IsEmpty(b.Guest.HomeSigns);
            SendHeld(a);
            Play(4);
            Assert.IsTrue(waiting == true, "the move itself cannot stand on unknown ground");
            Assert.IsFalse(a.Guest.WaitingForGround);
            AssertAt(981.5f, a.Body);
            Assert.IsEmpty(c.Guest.HomeSigns);
        }

        [Test]
        public void GoingHomeCancelsOnASingleOutOfBoundsSightAndOnTimeout()
        {
            LampAt(170);
            Pc a = JoinedHere(1, 160.5f, With());
            HomeKey(a);
            host.See(1, new Body(160.75f, a.Body.Y, 0.8f, 0.8f));
            Play(0.2);
            Assert.AreEqual(HomeResult.Lamp, a.Guest.HomeAnswer);
            host.See(1, new Body(160.76f, a.Body.Y, 0.8f, 0.8f));
            host.See(1, a.Body);
            Play(0.2);
            Assert.AreEqual(HomeResult.Cancelled, a.Guest.HomeAnswer);
            HomeKey(a, false);
            HomeKey(a);
            Play(9.96);
            Assert.AreEqual(HomeResult.Lamp, a.Guest.HomeAnswer);
            Play(0.1);
            Assert.AreEqual(HomeResult.Retry, a.Guest.HomeAnswer);
            Assert.AreEqual(HealUse.None, HomeKey(a));
            AssertAt(160.5f, a.Body);
        }

        [Test]
        public void GoingHomeIgnoresBadMessagesStaleRepliesAndOldHeld()
        {
            LampAt(170);
            Pc a = Joined(1);
            var moves = MovesOn(a);
            HomeKey(a);
            byte[] begin = a.ToHost.Sent.Last();
            Assert.AreEqual((205, 16, 1), ((int)begin[0], begin.Length, (int)begin[15]));
            a.ToHost.Cut();
            host.Hear(1, begin.Append((byte)0).ToArray());
            host.Hear(1, begin.Take(15).Append((byte)99).ToArray());
            host.Hear(1, begin.Take(15).Append((byte)3).ToArray());
            Assert.AreEqual(0, Told(a, 155));
            host.Hear(1, begin);
            Play(0.4);
            byte[] preview = a.ToGuest.Sent.Last(m => m[0] == 155);
            Assert.AreEqual(HomeResult.Lamp, a.Guest.HomeAnswer);
            HomeKey(a, false);
            byte[] cancel = a.ToHost.Sent.Last();
            Assert.AreEqual(2, cancel[15]);
            Play(0.4);
            HomeKey(a);
            byte[] fresh = a.ToHost.Sent.Last();
            a.ToHost.Cut();
            a.Guest.Hear(preview);
            Assert.AreEqual(HomeResult.None, a.Guest.HomeAnswer);
            host.Hear(1, fresh);
            Play(0.4);
            byte[] current = a.ToGuest.Sent.Last(m => m[0] == 155);
            foreach (int index in new[] { 1, 2, 4, 8 })
            {
                var bad = (byte[])current.Clone();
                bad[8] = (byte)HomeResult.Retry;
                bad[index] = 255;
                a.Guest.Hear(bad);
            }
            a.Guest.Hear(current.Take(8).Append((byte)HomeResult.Hit).ToArray());
            a.Guest.Hear(current.Take(8).Append((byte)HomeResult.Retry).Append((byte)0).ToArray());
            Assert.AreEqual(HomeResult.Lamp, a.Guest.HomeAnswer);
            Arrives(a, begin);
            Assert.AreEqual((byte)HomeResult.Retry, a.ToGuest.Sent.Last(m => m[0] == 155)[8]);
            Arrives(a, cancel, m => m[15] = 3);
            Play(3.5);
            Assert.IsEmpty(moves);
            Assert.IsTrue(a.Guest.HomeRing);
            SendHeld(a);
            byte[] held = a.ToHost.Sent.First(m => m[0] == 205 && m[15] == 3);
            Arrives(a, held);
            Arrives(a, held);
            Play(0.4);
            Assert.AreEqual(1, moves.Count);
            a.Guest.Hear(current);
            Assert.AreEqual(HomeResult.Arrived, a.Guest.HomeAnswer);
            Leave(a);
            a = Joined(1, character: AsTheyWere(a));
            moves = MovesOn(a);
            HomeKey(a);
            Play(0.3);
            Arrives(a, held);
            Play(3.5);
            Assert.IsEmpty(moves);
        }

        [Test]
        public void GoingHomeNeedsABeginInTimeAndAnArrivalThatWasHeard()
        {
            LampAt(170);
            Pc a = Joined(1);
            var moves = MovesOn(a);
            HomeKey(a);
            byte[] begin = a.ToHost.Sent.Last();
            a.ToHost.Cut();
            int hold = BitConverter.ToInt32(begin, 3);
            void Begins() => Arrives(a, begin, message => hold = BitConverter.ToInt32(message, 3));
            void Holds() => Arrives(a, begin.Take(15).Append((byte)3).Concat(BitConverter.GetBytes(hold)).ToArray());
            HomeResult Last() => (HomeResult)a.ToGuest.Sent.Last(message => message[0] == 155)[8];

            // Held twice for a Begin that was lost.
            Holds();
            Holds();
            Play(4);
            Assert.IsEmpty(moves);
            Assert.AreEqual(0, Told(a, 155));

            Begins();
            Play(10.1);
            Assert.AreEqual(HomeResult.Retry, Last());
            Holds();
            Play(1);
            Assert.IsEmpty(moves);

            Begins();
            Holds();
            for (int i = 0; i < 200 && moves.Count == 0; i++)
                PlayATick();
            Assert.AreEqual(1, moves.Count);
            // The answer to this move is lost, so the Host still waits for it.
            a.ToHost.Cut();
            Begins();
            Assert.AreEqual(HomeResult.Retry, Last());
            Holds();
            Play(4);
            Assert.AreEqual(1, moves.Count);
        }

        [Test]
        public void GoingHomeRateLimitsOnlyBeginsAndReportsTheRefusalPrivately()
        {
            LampAt(170);
            Pc a = Joined(1), b = Joined(2);
            var moves = MovesOn(a);
            HomeKey(a);
            byte[] begin = a.ToHost.Sent.Last();
            a.ToHost.Cut();
            int answer = Told(a, TellsAnswer), before = Told(b, 155);
            host.Hear(1, begin);
            for (int i = 0; i < 100; i++)
                Arrives(a, begin);
            byte[] last = a.ToGuest.Sent.Last(m => m[0] == 155);
            Assert.AreEqual((byte)HomeResult.Retry, last[8]);
            Assert.AreEqual(answer, Told(a, TellsAnswer));
            Assert.AreEqual(before, Told(b, 155));
            SendHeld(a);
            byte[] held = a.ToHost.Sent.Last();
            Assert.AreEqual(3, held[15]);
            Arrives(a, held);
            Arrives(a, begin);
            Play(3.5);
            Assert.AreEqual(1, moves.Count);
            Assert.AreEqual(HomeResult.Arrived, a.Guest.HomeAnswer);
        }

        [Test]
        public void GoingHomeSoonUsesUpTheirPressesEvenIfEachIsCancelled()
        {
            LampAt(170);
            Pc a = Joined(1);
            HomeKey(a);
            byte[] begin = a.ToHost.Sent.Last();
            a.ToHost.Cut();
            HomeResult Begins(out int hold)
            {
                int number = 0;
                Arrives(a, begin, message => number = BitConverter.ToInt32(message, 3));
                hold = number;
                return (HomeResult)a.ToGuest.Sent.Last(message => message[0] == 155)[8];
            }

            Assert.AreEqual(HomeResult.Lamp, Begins(out int trip));
            for (int i = 0; i < 30; i++)
            {
                Arrives(a, begin.Take(15).Append((byte)2).Concat(BitConverter.GetBytes(trip)).ToArray());
                Begins(out trip);
            }
            Assert.AreEqual(HomeResult.Retry, Begins(out trip));
            Play(1);
            Assert.AreEqual(HomeResult.Lamp, Begins(out trip));
        }

        [Test]
        public void GoingHomeSkipsALiveMobAndNeverWritesALampTouch()
        {
            LampAt(170);
            Pc a = JoinedHere(1, 160.5f, With());
            host.MobsThere.Add(new MobState(MobKind.Trundler, 171.5f, a.Body.Y, true));
            HomeKey(a);
            SendHeld(a);
            Play(3.2);
            AssertAt(169.5f, a.Body);
            Assert.IsEmpty(harbour.Lamps.Of(a.Character.Id));
        }

        [Test]
        public void GoingHomeStopsWhenPulledAndTheSignGoesWithTheTraveller()
        {
            LampAt(170);
            Pc a = Joined(1), b = Joined(2, 162.5f);
            HomeKey(a);
            Play(0.5);
            b.Guest.Pull(ThreadEnd.OnPlayer(1), b.Body);
            Play(0.5);
            Assert.AreEqual(HomeResult.Thread, a.Guest.HomeAnswer);
            Assert.IsEmpty(b.Guest.HomeSigns);
            a.Guest.ShakeOff(a.Body);
            HomeKey(a, false);
            Play(1.5);
            HomeKey(a);
            Play(0.5);
            Assert.AreEqual(HomeSign.Lamp, b.Guest.HomeSigns[1]);
            Leave(a);
            Play(0.5);
            Assert.IsEmpty(b.Guest.HomeSigns);
        }

        [Test]
        public void GoingHomeUsesTheLightLeftAfterASpark()
        {
            LampAt(170);
            Pc a = Attacker(false, 160.5f, ItemKind.PocketCandle);
            host.Hurt(1, 20, HurtFrom.NoArmourHelps);
            Play(5.2);
            ThrowsLight(a, ItemKind.PocketCandle);
            Assert.AreEqual(0, a.Guest.LightLeft);
            Assert.AreEqual(HealUse.Begin, HomeKey(a));
            Assert.IsTrue(a.Guest.HomeLowLight);
        }

        [Test]
        public void GoingHomeYieldsToADiscountedHealEvenWhileHeld()
        {
            objects.Put(new WorldObject(ItemKind.Lamp, new Spot(165, Ground)));
            Pc a = Joined(1, character: Dressed()), b = Joined(2, 162.5f);
            host.Hurt(1, 40, HurtFrom.NoArmourHelps);
            host.GiveLight(1, -1);
            b.Guest.Hold(ThreadEnd.OnPlayer(1), b.Body);
            Play(0.5);
            Assert.AreEqual(HealUse.Heal, HomeKey(a));
            Play(1.5);
            AssertStands(1, 80, 0);
        }
    }
}
