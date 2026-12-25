using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // What everybody hears of the creatures of the Whitewood (#85).
    public sealed partial class WorldMessagesTests
    {
        // On its feet, with so much health left.
        private int Coats(float x, int health, MobAct act)
        {
            int id = Mobs.Add(new MobState(MobKind.SevenCoats, x, Ground + 0.95f, false).With(health));
            Mobs.Set(id, Mobs[id].Doing(act, now, 150, Ground));
            return id;
        }

        [TestCase(80, 0.95f, MobAct.Strikes, MobAct.Strikes)]
        [TestCase(50, 0.7f, MobAct.Strikes, MobAct.Strikes)]
        [TestCase(20, 0.35f, MobAct.Goes, MobAct.Strikes)]
        [TestCase(20, 0.35f, MobAct.Goes, MobAct.Rests)]
        [TestCase(50, 0.7f, MobAct.Rests, MobAct.Rests)]
        public void ABlowMakesItLowerAndTheLastCoatEndsWhatItWasAt(int health, float up, MobAct after, MobAct before)
        {
            Pc reed = Joined(1, character: Armed()), wick = JoinedHere(2, 158.5f, With());
            int coats = Coats(162.5f, health, before);
            Fight(1);
            double struck = now;
            Hit(reed, Swing(reed), HitTarget.Mob(coats));
            Fight(0.5);

            Assert.AreEqual((health - 10, after), (Mobs[coats].Health, Mobs[coats].Act));
            Assert.AreEqual(Ground + up, Mobs[coats].Y, 0.001f);
            if (after != before)
                Assert.That(Mobs[coats].Since, Is.InRange(struck, now), "It stands up at once.");
            foreach (Pc pc in new[] { reed, wick })
                AssertTheSameMobs(pc);
        }

        // A big flame takes 40, and then the fire 1 after 1 s, one after 1.5 s and one after 2 s.
        [TestCase(MobAct.Strikes)]
        [TestCase(MobAct.Rests)]
        public void FireThatTakesTheLastCoatEndsWhatItWasAtToo(MobAct act)
        {
            Pc reed = Joined(1, character: Armed(ItemKind.PocketCandle));
            int coats = Coats(162.5f, 52, MobAct.Goes);
            Fight(0.3);
            SetsAlight(reed, HitTarget.Mob(coats));
            Fight(0.3);
            Assert.AreEqual(12, Mobs[coats].Health);
            Mobs.Set(coats, Mobs[coats].Doing(act, now, 150, Ground));
            HurtBy by = HurtBy.Mob(coats, Mobs[coats]);
            Fight(1.4);

            Assert.AreEqual((10, MobAct.Goes), (Mobs[coats].Health, Mobs[coats].Act));
            Assert.AreEqual(Ground + 0.35f, Mobs[coats].Y, 0.001f);
            AssertTheSameMobs(reed);
            reed.Guest.BeHit(by, now, reed.Body);
            Fight(0.3);
            Assert.AreEqual(act == MobAct.Strikes ? 100 - 26 : 100, Life(1).Health, "What the lance did before still counts as the lance's.");
        }

        // The shot takes 12: before it is a drift that nothing moves, and after it the general, 0.7 wide.
        [Test]
        public void AJellyHoldsTheGeneralOnAWall()
        {
            Wall(164);
            Pc reed = Shooter();
            int coats = Coats(163.5f, 20, MobAct.Goes);
            Fight(0.5);
            Shoot(reed, coats);
            Assert.AreEqual((8, MobAct.OnWall), (Mobs[coats].Health, Mobs[coats].Act));
            Assert.AreEqual(coats, hung.Single().Mob);
        }

        [Test]
        public void AJellyPushesTheGeneralAsFarAsItHasRoom()
        {
            Wall(165);
            Pc reed = Shooter();
            int coats = Coats(163.5f, 20, MobAct.Goes);
            Fight(0.5);
            Shoot(reed, coats);
            Assert.AreEqual((8, MobAct.Goes), (Mobs[coats].Health, Mobs[coats].Act));
            Assert.AreEqual(coats, pushes.Single().Mob);
            Assert.AreEqual(165 - 0.35f, pushes.Single().Push.ToX, 0.03f);
        }

        // 5 off: the side of the drift is near enough, and the rider in its middle is not.
        [TestCase(MobAct.Goes, HitRefusal.None)]
        [TestCase(MobAct.Rests, HitRefusal.TooFar)]
        public void TheHeapCannotBeHitWhileItLiesThere(MobAct act, HitRefusal expected)
        {
            Pc reed = Joined(1, character: Armed());
            int coats = Coats(165.5f, 80, act);
            Fight(1);
            var answers = AnswersOf(reed);
            Hit(reed, Swing(reed), HitTarget.Mob(coats));
            Fight(0.5);
            CollectionAssert.AreEqual(new[] { expected }, Whys(answers));
        }

        [TestCase(80, 26)]
        [TestCase(10, 13)]
        public void TheGeneralHitsLessHardThanTheLance(int health, int damage)
        {
            Pc reed = Joined(1);
            int coats = Coats(162.5f, health, MobAct.Goes);
            Play(1);
            HurtBy by = Strike(reed, coats);
            reed.Guest.BeHit(by, now, reed.Body);
            Play(0.3);
            Assert.AreEqual(100 - damage, Life(1).Health);
        }
    }
}
