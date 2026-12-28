using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
        private int SnipperForNose(int health = 22, float x = 168.5f) =>
            Mobs.Add(new MobState(MobKind.WickSnipper, x, Ground + 0.8f, true).With(health));

        [TestCase(23, false)]
        [TestCase(22, true)]
        public void ColdNoseTakesOnlyWhatSurvivesBelowAQuarter(int health, bool taken)
        {
            KeeperOfNose();
            int mob = SnipperForNose(health);
            PlayUntil(() => Mobs[mob].Health != health);
            Assert.AreEqual(health - 13, Mobs[mob].Health);
            Assert.AreEqual(taken, host.TakerOf(mob).HasValue);
            if (taken)
            {
                Assert.AreEqual(new Taker(TakerKind.Nose, 9, 0), host.TakerOf(mob).Value);
                Assert.AreEqual(MobAct.Along, Mobs[mob].Act);
            }
        }

        [Test]
        public void ColdNoseBringsTheMobToTheMovingOwnerAndHoldsItInPlace()
        {
            Pc reed = KeeperOfNose();
            int mob = SnipperForNose();
            PlayUntil(() => host.TakerOf(mob).HasValue, 2);
            float x = Mobs[mob].X;
            host.Tick(now += 0.1);
            Assert.AreEqual(x - 0.9, Mobs[mob].X, 0.001);
            Move(reed, 158.5f);
            PlayUntil(() => Nose.Mood == HelperMood.Holds, 2);
            double reached = now;
            float there = Mobs[mob].X;
            Assert.LessOrEqual(Math.Abs(there - reed.Body.X), 1);
            Move(reed, 166.5f);
            host.Tick(now = reached + 1.99);
            Assert.AreEqual(there, Mobs[mob].X);
            Assert.AreEqual(9, Mobs[mob].Health);
            Assert.AreEqual(MobAct.Along, Mobs[mob].Act);
            host.Tick(now = reached + 2);
            Assert.IsNull(host.TakerOf(mob));
            Assert.IsFalse(host.MobStops.MayStop(mob, now + 2.99));
            Assert.IsTrue(host.MobStops.MayStop(mob, now + 3));
        }

        [Test]
        public void ColdNoseBothFriendsSeeTheCarryAndTheHoldUntilItsOwnerLeaves()
        {
            Pc reed = Joined(1, character: Armed(ItemKind.ColdNose));
            Pc wick = Joined(2, 162.5f);
            int id = SnipperForNose();
            Swing(reed, ItemKind.ColdNose);
            PlayUntil(() => host.TakerOf(id).HasValue, 2);
            Fight(0.3);
            foreach (Pc pc in new[] { reed, wick })
            {
                Assert.AreEqual(MobAct.Along, pc.Guest.Mobs[id].Act);
                Assert.AreEqual((HelperMood.Hauls, id), (pc.Guest.Helpers[1].Mood, pc.Guest.Helpers[1].TakenMob));
            }
            PlayUntil(() => wick.Guest.Helpers[1].Mood == HelperMood.Holds, 2);
            Assert.AreEqual(9, wick.Guest.Mobs[id].Health);
            Leave(reed);
            Fight(0.4);
            Assert.IsNull(host.TakerOf(id));
            Assert.AreNotEqual(MobAct.Along, wick.Guest.Mobs[id].Act);
            Assert.IsFalse(wick.Guest.Helpers.ContainsKey(1));
        }

        [TestCase("recall")]
        [TestCase("fall")]
        [TestCase("replace")]
        [TestCase("blocked")]
        [TestCase("timeout")]
        public void ColdNoseReleasesTheMobEarlyAndNeverDragsItThroughCover(string why)
        {
            Pc reed = KeeperOfNose();
            int mob = SnipperForNose();
            PlayUntil(() => host.TakerOf(mob).HasValue, 2);
            double began = now;
            Fight(0.32);
            switch (why)
            {
                case "recall":
                    Assert.AreEqual(Refusal.None, reed.Guest.Pull(ThreadEnd.OnHelper(9), reed.Body));
                    break;
                case "fall": host.Hurt(9, 200, HurtFrom.Boss); break;
                case "replace": Swing(reed, ItemKind.ButtonMice); break;
                case "blocked": Wall(163, Ground + 1, Ground + 1); break;
                case "timeout":
                    Move(reed, 135);
                    host.Tick(now = began + 1.99);
                    Assert.IsNotNull(host.TakerOf(mob));
                    host.Tick(now = began + 2);
                    break;
            }
            PlayUntil(() => !host.TakerOf(mob).HasValue, 0.5);
            if (why == "blocked")
                Assert.GreaterOrEqual(Mobs[mob].X, 164.5f);
            Assert.IsFalse(host.MobStops.MayStop(mob, now));
        }

        private int DownTheShaft(int depth = 20, int x = 166)
        {
            Hole(depth, x);
            return loose.Add(new Stack(ItemKind.Brick, 7), new Spot(x, Ground - depth));
        }

        private void Hole(int depth, int x)
        {
            for (int y = Ground - depth; y < Ground; y++)
                truth[new Spot(x, y)] = default;
        }

        [Test]
        public void ColdNoseFetchesOneStackBeforeHidingOnBothScreens()
        {
            Pc reed = Joined(1, character: Armed(ItemKind.ColdNose)), wick = Joined(2);
            int id = loose.Add(new Stack(ItemKind.Brick, 7), OnGround(171));
            int far = loose.Add(new Stack(ItemKind.Brick, 1), OnGround(173));
            int privateOne = loose.AddFor(2, new Stack(ItemKind.Brick, 3), OnGround(166));
            Swing(reed, ItemKind.ColdNose);
            PlayUntil(() => loose.IsCarried(id), 2);
            Fight(0.32);
            foreach (Pc pc in new[] { reed, wick })
            {
                Assert.AreEqual(ItemKind.Brick, pc.Guest.Helpers[1].Carries);
                Assert.IsFalse(pc.Guest.Loose.ContainsKey(id));
            }
            Fight(3);
            Assert.AreEqual(7, HostsBag(reed).CountOf(ItemKind.Brick));
            Assert.AreEqual(7, reed.Character.Bag.CountOf(ItemKind.Brick));
            Assert.AreEqual(1, loose[far].Count);
            Assert.AreEqual(3, loose[privateOne].Count);
            Assert.AreEqual(HelperMood.Hides, wick.Guest.Helpers[1].Mood);
            AssertTheSameThings();
            AssertTheSameMice();
        }

        [TestCase(20, 172, true)]
        [TestCase(21, 166, false)]
        [TestCase(20, 173, false)]
        public void ColdNoseClimbsOnlyWithinTwelveAcrossAndTwentyDown(int depth, int x, bool reaches)
        {
            Pc reed = KeeperOfNose();
            int id = DownTheShaft(depth, x);
            byte steams = Nose.Steams;
            if (reaches)
            {
                PlayUntil(() => Nose.Y < Ground - 4, 3);
                float from = Nose.Y;
                host.Tick(now += 0.1);
                Assert.AreEqual(from - 0.9, Nose.Y, 0.001);
                Assert.AreEqual(x + 0.5f, Nose.X);
                PlayUntil(() => loose.IsCarried(id), 3);
                Assert.AreEqual(new Spot(x, Ground - depth), loose.At(id));
                from = Nose.Y;
                host.Tick(now += 0.1);
                Assert.AreEqual(from + 0.9, Nose.Y, 0.001);
                Assert.AreEqual(HelperMood.Climbs, Nose.Mood);
                Assert.AreEqual(new Spot(x, (int)Nose.Y), loose.At(id));
                Fight(5);
            }
            else
            {
                // Allow a whole round trip. An empty bag alone can mean the Nose is still on its way back.
                Fight(10, () =>
                {
                    Assert.AreNotEqual(HelperMood.Climbs, Nose.Mood);
                    Assert.IsFalse(loose.IsCarried(id));
                });
            }
            Assert.AreEqual(steams, Nose.Steams);
            Assert.AreEqual(reaches ? 7 : 0, HostsBag(reed).CountOf(ItemKind.Brick));
            Assert.AreEqual(reaches, loose[id].IsNothing);
        }

        [TestCase(20)]
        [TestCase(10)]
        public void ColdNoseLeavesTheStackWhereTheWayBackClosed(int depth)
        {
            KeeperOfNose();
            int id = DownTheShaft(depth);
            PlayUntil(() => loose.IsCarried(id), 4);
            Fight(0.4);
            Spot was = loose.At(id);
            Wall(166, Ground - 4, Ground - 4);
            Fight(Tick);
            Assert.IsFalse(loose.IsCarried(id));
            Assert.AreEqual(was, loose.At(id));
            Assert.IsTrue(loose.IsThereFor(id, 9));
            Assert.IsFalse(loose.IsThereFor(id, 2));
            Assert.AreNotEqual(HelperMood.Climbs, Nose.Mood);
            Fight(2);
            Assert.GreaterOrEqual(Nose.Y, Ground);
            Assert.AreEqual(was, loose.At(id));
            Assert.IsFalse(loose.IsCarried(id));
        }

        private static int Mirrored(int x, bool left) => left ? 320 - x : x;

        // The Mice show what the ordinary way does there.
        [Test]
        public void ColdNoseFetchesOutOfAWideDipAsTheMiceDo([Values(1, 3)] int depth, [Values] bool atTheFarWall, [Values] bool left,
            [Values] bool mice)
        {
            Pc reed = KeeperOfNose();
            Fight(0.4);
            if (mice)
                Swing(reed, ItemKind.ButtonMice);
            for (int x = 163; x <= (atTheFarWall ? 169 : 173); x++)
                Hole(depth, Mirrored(x, left));
            Fight(0.1);
            byte steams = Nose.Steams;
            int id = loose.Add(new Stack(ItemKind.Brick, 7), new Spot(Mirrored(atTheFarWall ? 169 : 168, left), Ground - depth));
            PlayUntil(() => loose.IsCarried(id), 2);
            Assert.AreEqual(HelperMood.Walks, Nose.Mood);
            PlayUntil(() => HostsBag(reed).CountOf(ItemKind.Brick) == 7, 4);
            Assert.IsTrue(loose[id].IsNothing);
            if (!mice)
                Assert.AreEqual(steams, Nose.Steams);
        }

        // Too deep for the ordinary way.
        [Test]
        public void ColdNoseClimbsFromTheLipOnItsOwnersSide([Values] bool left, [Values] bool openBeyond)
        {
            Pc reed = KeeperOfNose();
            if (openBeyond)
                Hole(15, Mirrored(167, left));
            int id = DownTheShaft(15, Mirrored(166, left));
            byte steams = Nose.Steams;
            PlayUntil(() => loose.IsCarried(id), 4);
            Assert.AreEqual(HelperMood.Climbs, Nose.Mood);
            PlayUntil(() => HostsBag(reed).CountOf(ItemKind.Brick) == 7, 4);
            Assert.AreEqual(steams, Nose.Steams);
        }

        private void SendNose(Pc reed, int x)
        {
            reed.Guest.Order(Swing(reed, ItemKind.ColdNose).Use, OnGround(x), reed.Body);
            Assert.AreEqual((Spot?)OnGround(x), Nose.SentTo);
        }

        [TestCase("walks")]
        [TestCase("climbs")]
        [TestCase("somebody else takes it")]
        public void ColdNoseObeysAnOrderAtOnceWhileItsMouthIsEmpty(string how)
        {
            Pc reed = KeeperOfNose();
            int id = DownTheShaft();
            byte steams = Nose.Steams;
            bool climbs = how != "walks";
            PlayUntil(() => climbs ? Nose.Y < Ground - 5 : Nose.X > 162, 3);
            Assert.AreEqual(climbs ? HelperMood.Climbs : HelperMood.Walks, Nose.Mood);
            SendNose(reed, 154);
            if (how == "somebody else takes it")
                Assert.AreEqual(7, loose.PickUp(id, Bag.ToStartWith(), 2, now));
            (float x, float y) = (Nose.X, Nose.Y);
            host.Tick(now += 0.1);
            if (climbs)
                Assert.AreEqual(y + 0.9, Nose.Y, 0.001);
            else
                Assert.Less(Nose.X, x);
            PlayUntil(() => Math.Abs(Nose.X - 154.5f) < 0.1f, 2.5);
            Assert.AreEqual(steams, Nose.Steams);
            Assert.AreEqual(ItemKind.None, Nose.Carries);
            Assert.AreEqual(0, HostsBag(reed).CountOf(ItemKind.Brick));
            if (how != "somebody else takes it")
                Assert.AreEqual(new Spot(166, Ground - 20), loose.At(id));
        }

        [Test]
        public void ColdNoseBringsItsStackHomeBeforeItObeysAnOrder()
        {
            Pc reed = KeeperOfNose();
            int id = DownTheShaft();
            byte steams = Nose.Steams;
            PlayUntil(() => loose.IsCarried(id), 5);
            Fight(0.3);
            SendNose(reed, 154);
            PlayUntil(() => HostsBag(reed).CountOf(ItemKind.Brick) == 7, 4);
            Assert.Greater(Nose.X, reed.Body.X);
            Assert.AreEqual((Spot?)OnGround(154), Nose.SentTo);
            PlayUntil(() => Math.Abs(Nose.X - 154.5f) < 0.1f, 2);
            Assert.AreEqual(steams, Nose.Steams);
        }

        // Each forged list differs by one thing from one that is believed.
        [TestCase(ItemKind.ColdNose, HelperMood.Hauls, 0, HelperMood.Hauls, 1)]
        [TestCase(ItemKind.WalkingKettle, HelperMood.Climbs, 0, HelperMood.Walks, 0)]
        public void ColdNoseAloneClimbsAndNoneHaulsNothing(ItemKind weapon, HelperMood bad, int badMob, HelperMood good, int goodMob)
        {
            KeeperOfNose();
            host.Tick(now = 2);
            Pc late = Joined(2);
            byte[] list = late.ToGuest.Sent.Last(message => message[0] == HelpersMessage);
            Assert.AreEqual(39, list.Length);
            HelperState[] before = late.Guest.HelpersOut.ToArray();
            double at = late.Guest.HelpersAt;

            late.Guest.Hear(Forged(bad, badMob));
            Assert.AreEqual(at, late.Guest.HelpersAt);
            CollectionAssert.AreEqual(before, late.Guest.HelpersOut);

            late.Guest.Hear(Forged(good, goodMob));
            Assert.AreNotEqual(at, late.Guest.HelpersAt);
            HelperState seen = late.Guest.HelpersOut.Single();
            Assert.AreEqual((weapon, good, goodMob), (seen.Weapon, seen.Mood, seen.TakenMob));

            byte[] Forged(HelperMood mood, int mob)
            {
                byte[] forged = mood == HelperMood.Hauls ? list.Concat(BitConverter.GetBytes(mob)).ToArray() : (byte[])list.Clone();
                forged[1] ^= 1;
                BitConverter.GetBytes((ushort)weapon).CopyTo(forged, 14);
                forged[25] = (byte)mood;
                return forged;
            }
        }

        [TestCase("full")]
        [TestCase("leave")]
        [TestCase("recall")]
        [TestCase("fall")]
        [TestCase("replace")]
        public void ColdNoseKeepsOneStackThroughSaveAndInterruption(string end)
        {
            int id = DownTheShaft(x: 164);
            Pc reed = Joined(1, character: Armed(ItemKind.ColdNose, ItemKind.ButtonMice)), wick = Joined(2);
            Swing(reed, ItemKind.ColdNose);
            PlayUntil(() => loose.IsCarried(id), 5);
            Fight(0.3);
            Fill(reed);
            foreach (Pc pc in new[] { reed, wick })
            {
                HelperState seen = pc.Guest.Helpers[1];
                Assert.AreEqual((HelperMood.Climbs, ItemKind.Brick), (seen.Mood, seen.Carries));
            }
            LooseItems opened = SavedAndOpened().Loose;
            int saved = opened.Ids.Single();
            Assert.AreEqual((new Stack(ItemKind.Brick, 7), loose.At(id)), (opened[saved], opened.At(saved)));
            Assert.IsFalse(opened.IsCarried(saved));
            Assert.IsTrue(loose.IsCarried(id));
            switch (end)
            {
                case "leave": Leave(reed); break;
                case "fall": host.Hurt(1, 200, HurtFrom.Boss); break;
                case "replace": Swing(reed, ItemKind.ButtonMice); break;
                case "recall":
                    // Look down the shaft and tap when it is in reach on this PC.
                    Move(reed, 164.5f);
                    PlayUntil(() => reed.Guest.Helpers[1].Y >= Ground - 5);
                    Assert.AreEqual(HelperMood.Climbs, reed.Guest.Helpers[1].Mood);
                    Assert.AreEqual(Refusal.None, reed.Guest.Pull(ThreadEnd.OnHelper(1), reed.Body));
                    break;
            }
            Fight(end == "full" ? 4 : 0.6);
            Assert.IsFalse(loose.IsCarried(id));
            Assert.AreEqual(7, loose[id].Count);
            Assert.AreEqual(end == "leave", loose.IsThereFor(id, 2));
            Assert.IsTrue(loose.IsThereFor(id, 1));
            if (end == "full")
                Assert.AreEqual(OnGround(160), loose.At(id));
            else
                Assert.Less(loose.At(id).Y, Ground);
            AssertTheSameThings();
        }

        [Test]
        public void ColdNoseShowsALateFriendTheHoldAndAThreadPullEndsIt()
        {
            Pc reed = KeeperOfNose();
            int mob = SnipperForNose();
            PlayUntil(() => Nose.Mood == HelperMood.Holds, 3);
            double held = Nose.Since;
            Pc late = Connect(2);
            late.Guest.Join();
            PlayUntil(() => late.Guest.Helpers.ContainsKey(9) && late.Guest.Mobs.ContainsKey(mob), 1.5);
            HelperState seen = late.Guest.Helpers[9];
            Assert.AreEqual((HelperMood.Holds, held, mob), (seen.Mood, seen.Since, seen.TakenMob));
            Assert.AreEqual(MobAct.Along, late.Guest.Mobs[mob].Act);
            Assert.AreEqual(Refusal.None, reed.Guest.Pull(ThreadEnd.OnMob(mob), reed.Body));
            Fight(0.2);
            Assert.IsNull(host.TakerOf(mob));
            Assert.AreEqual(0, late.Guest.Helpers[9].TakenMob);
        }

        [Test]
        public void ColdNoseLetsGoBeforeItsOwnBodyEntersANewWall()
        {
            KeeperOfNose();
            int mob = SnipperForNose();
            PlayUntil(() => host.TakerOf(mob).HasValue, 2);
            Wall(165);
            PlayUntil(() => !host.TakerOf(mob).HasValue, 0.4);
            Assert.GreaterOrEqual(Nose.X, 166.4f);
            Assert.Greater(Mobs[mob].X, Nose.X);
        }

        [Test]
        public void ColdNoseCanLoseTheRaceOnTheWayDown()
        {
            Pc reed = KeeperOfNose();
            int id = DownTheShaft();
            PlayUntil(() => Nose.Y < Ground - 10, 3);
            var other = Bag.ToStartWith();
            Assert.AreEqual(7, loose.PickUp(id, other, 2, now));
            Fight(4);
            Assert.AreEqual(7, other.CountOf(ItemKind.Brick));
            Assert.AreEqual(0, HostsBag(reed).CountOf(ItemKind.Brick));
            Assert.AreEqual(ItemKind.None, Nose.Carries);
            Assert.AreNotEqual(HelperMood.Climbs, Nose.Mood);
            Assert.GreaterOrEqual(Nose.Y, Ground);
        }

        [Test]
        public void ColdNoseLeavesAFullBagAloneUntilThereIsRoom([Values] bool hidden)
        {
            Pc reed = KeeperOfNose();
            Fill(reed);
            int id = loose.Add(new Stack(ItemKind.Brick, 7), OnGround(169));
            float from = Nose.X;
            Fight(hidden ? 3 : 1, () =>
            {
                Assert.AreEqual(from, Nose.X);
                Assert.IsFalse(loose.IsCarried(id));
            });
            Assert.AreEqual(hidden ? HelperMood.Hides : HelperMood.Walks, Nose.Mood);
            HostsBag(reed).Put(20, default);
            if (hidden)
            {
                // Room in the bag is not a wake-up. Walking one Block is.
                Fight(0.2);
                Assert.AreEqual((HelperMood.Hides, from), (Nose.Mood, Nose.X));
                Assert.IsFalse(loose.IsCarried(id));
                Move(reed, 161.5f);
            }
            PlayUntil(() => loose.IsCarried(id), 2);
            PlayUntil(() => HostsBag(reed).CountOf(ItemKind.Brick) == 7, 2);
        }

        [Test]
        public void ColdNoseDoesNotGetAnEarlySecondBiteWhenItsPreyIsFreed()
        {
            KeeperOfNose();
            int mob = SnipperForNose();
            PlayUntil(() => host.TakerOf(mob).HasValue, 2);
            host.LetGoOfTaken(mob);
            Fight(0.5);
            Assert.IsTrue(Mobs.Has(mob));
            Assert.AreEqual(9, Mobs[mob].Health);
        }

        [Test]
        public void ColdNoseDoesNotTakeALowHealthMobOnTheRecallSweep()
        {
            Pc reed = KeeperOfNose();
            int mob = SnipperForNose(x: Nose.X);
            Assert.AreEqual(Refusal.None, reed.Guest.Pull(ThreadEnd.OnHelper(9), reed.Body));
            Fight(Tick);
            Assert.AreEqual(9, Mobs[mob].Health);
            Assert.IsNull(host.TakerOf(mob));
        }
    }
}
