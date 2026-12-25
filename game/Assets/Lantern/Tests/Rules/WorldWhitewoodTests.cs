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
