using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class MobAttackTests
    {
        [Test]
        public void ItWarnsStrikesHurtsRestsAndIsReadyAgain()
        {
            var attack = new MobAttack(warning: 0.8, danger: 0.3, rest: 1.5);
            Assert.AreEqual(AttackPhase.Ready, attack.Phase);
            Assert.IsFalse(attack.Passes(5), "Nothing begins by itself.");

            Assert.IsTrue(attack.Start());
            Assert.IsFalse(attack.Start(), "It has begun already.");
            Assert.IsFalse(attack.Passes(0.7));
            Assert.AreEqual(AttackPhase.Warning, attack.Phase);
            Assert.IsTrue(attack.Passes(0.2), "Now it strikes.");
            Assert.AreEqual(AttackPhase.Danger, attack.Phase);
            Assert.IsFalse(attack.Passes(0.3));
            Assert.AreEqual(AttackPhase.Rest, attack.Phase);
            Assert.IsFalse(attack.Passes(1.3));
            Assert.AreEqual(AttackPhase.Rest, attack.Phase);
            Assert.IsFalse(attack.Passes(0.2));
            Assert.AreEqual(AttackPhase.Ready, attack.Phase);
        }

        [Test]
        public void OneLongStepStrikesOnceAndAStoppedAttackNever()
        {
            var attack = new MobAttack(0.6, 0, 2);
            attack.Start();
            Assert.IsTrue(attack.Passes(60));
            Assert.AreEqual(AttackPhase.Ready, attack.Phase);

            attack.Start();
            attack.Stop();
            Assert.AreEqual(AttackPhase.Ready, attack.Phase);
            Assert.IsFalse(attack.Passes(1));
        }

        [TestCase(MobKind.SiltDiver, 0.8, 0.3, 1.5)]
        [TestCase(MobKind.MothLamp, 0.6, 0, 2.0)]
        public void TheTimesAreThoseOfTheMob(MobKind kind, double warning, double danger, double rest)
        {
            var attack = MobAttack.Of(Mob.Of(kind));
            attack.Start();
            Assert.IsFalse(attack.Passes(warning - 0.05));
            Assert.IsTrue(attack.Passes(0.1));
            Assert.AreEqual(danger > 0 ? AttackPhase.Danger : AttackPhase.Rest, attack.Phase);
            attack.Passes(danger + rest - 0.1);
            Assert.AreEqual(AttackPhase.Rest, attack.Phase);
            attack.Passes(0.1);
            Assert.AreEqual(AttackPhase.Ready, attack.Phase);
        }
    }
}
