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
            for (int y = Ground - depth; y < Ground; y++)
                truth[new Spot(x, y)] = default;
            return loose.Add(new Stack(ItemKind.Brick, 7), new Spot(x, Ground - depth));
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
            }
            Fight(5);
            Assert.AreEqual(steams, Nose.Steams);
            Assert.AreEqual(reaches ? 7 : 0, HostsBag(reed).CountOf(ItemKind.Brick));
            Assert.AreEqual(reaches, loose[id].IsNothing);
        }

        [Test]
        public void ColdNoseLeavesTheStackWhereTheWayBackClosed()
        {
            KeeperOfNose();
            int id = DownTheShaft();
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
        }

        [TestCase("full")]
        [TestCase("leave")]
        [TestCase("recall")]
        [TestCase("fall")]
        [TestCase("replace")]
        public void ColdNoseKeepsOneStackThroughSaveAndInterruption(string end)
        {
            Pc reed = Joined(1, character: Armed(ItemKind.ColdNose, ItemKind.ButtonMice)), wick = Joined(2);
            int id = DownTheShaft(x: 164);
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
                    PlayUntil(() => loose.At(id).Y >= Ground - 3);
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
    }
}
