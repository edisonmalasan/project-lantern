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
    }
}
