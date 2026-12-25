using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
        private int Mummy(float x = 163.5f, int health = 40, bool right = true) =>
            Mobs.Add(new MobState(MobKind.LooseEnd, x, Ground + 0.95f, right).With(health));

        [Test]
        public void TappingTheClothStopsTheWarningAndSpinsInsteadOfPulling()
        {
            Pc reed = Joined(1, 160.5f), wick = Joined(2, 161);
            int mob = Mummy();
            Mobs.Set(mob, Mobs[mob].Doing(MobAct.Warns, now));
            int pulls = 0;
            host.Pulled += (end, by) => pulls++;
            Play(0.3);
            ThreadEnd tip = ThreadEnd.OnLooseEnd(mob);
            Assert.AreEqual(Refusal.None, reed.Guest.Pull(tip, reed.Body));
            Play(0.4);
            Assert.AreEqual(Refusal.None, LastAnswer(reed));
            double began = Mobs[mob].Since;
            Assert.AreEqual((MobAct.Spins, 30, 0), (Mobs[mob].Act, Mobs[mob].Health, pulls));
            Assert.AreEqual((MobAct.Spins, began), (wick.Guest.Mobs[mob].Act, wick.Guest.Mobs[mob].Since));
            wick.Guest.Pull(ThreadEnd.OnMob(mob), wick.Body);
            Play(0.3);
            Assert.AreEqual(Refusal.NotYet, LastAnswer(wick));
            while (now < began + 1.46)
                PlayATick();
            Assert.AreEqual(MobAct.Spins, Mobs[mob].Act);
            Ticks(3);
            Assert.AreEqual(MobAct.Goes, Mobs[mob].Act);
            wick.Guest.Pull(tip, wick.Body);
            Play(0.3);
            Assert.AreEqual(Refusal.NotYet, LastAnswer(wick));
            Assert.AreEqual(30, Mobs[mob].Health);
            while (now < began + 3)
                PlayATick();
            wick.Guest.Pull(tip, wick.Body);
            Play(0.3);
            Assert.AreEqual((MobAct.Spins, 20, 0), (Mobs[mob].Act, Mobs[mob].Health, pulls));
        }

        [Test]
        public void TheEndMustExistBeInReachAndBeFree()
        {
            Pc reed = Joined(1, 160.5f);
            int mob = Mummy();
            void Tap(int id, Refusal why)
            {
                Assert.AreEqual(Refusal.None, reed.Guest.Pull(ThreadEnd.OnLooseEnd(id), reed.Body));
                Play(0.3);
                Assert.AreEqual(why, LastAnswer(reed));
            }
            Tap(Trundler(163), Refusal.NothingThere);
            Tap(88888, Refusal.NothingThere);
            Tap(Mummy(173), Refusal.TooFar);
            Mobs.Set(mob, Mobs[mob].Doing(MobAct.Strikes, now));
            Tap(mob, Refusal.NotYet);
            Mobs.Set(mob, Mobs[mob].Doing(MobAct.Goes, now));
            Wall(162);
            Tap(mob, Refusal.NothingThere);
            Assert.AreEqual(40, Mobs[mob].Health);
            truth[new Spot(162, Ground)] = default;
            Tap(mob, Refusal.None);
            Assert.AreEqual(30, Mobs[mob].Health);
        }

        [Test]
        public void ALastTapCountsForThePlayerWhoMadeIt()
        {
            Pc reed = Joined(1, 160.5f);
            int mob = Mummy(health: 10);
            Play(0.4);
            reed.Guest.Pull(ThreadEnd.OnLooseEnd(mob), reed.Body);
            Play(0.5);
            Assert.IsFalse(Mobs.Has(mob));
            Assert.Greater(reed.Character.Bag.CountOf(ItemKind.Bandage), 0);
        }
    }
}
