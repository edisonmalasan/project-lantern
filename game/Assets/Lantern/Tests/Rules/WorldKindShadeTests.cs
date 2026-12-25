using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
        private void ShadeSteps(AttackTurns turns, int ticks)
        {
            for (int i = 0; i < ticks; i++)
            {
                PlayATick();
                host.StepShades(turns);
            }
        }

        private int Bird(float x = 142) => Mobs.Add(new MobState(MobKind.KindShade, x, Ground + 2, true));

        [Test]
        public void KindShadeOnlyFliesToSomeoneBelowHalfInTheOpen()
        {
            var character = NewCharacter("Reed");
            character.Finds.TakeFlame(harbour.Id, new Spot(1, 1));
            Pc reed = Joined(1, 160, character);
            var turns = new AttackTurns();
            int bird = Bird();
            host.Hurt(1, 60, HurtFrom.NoArmourHelps);
            ShadeSteps(turns, 55);
            Assert.AreEqual((60, 120, MobAct.Goes), (Life(1).Health, Life(1).Most, Mobs[bird].Act));
            truth[new Spot(160, Ground + 10)] = new Block(BlockKind.Stone);
            host.Hurt(1, 1, HurtFrom.NoArmourHelps);
            ShadeSteps(turns, 5);
            Assert.AreEqual((59, MobAct.Goes), (Life(1).Health, Mobs[bird].Act));
            truth[new Spot(160, Ground + 10)] = default;
            ShadeSteps(turns, 51);
            Assert.AreEqual((18, 149f, 158f), ((int)Mobs[bird].Act, Mobs[bird].X, Mobs[bird].AimX));
            Assert.AreEqual(18, (int)reed.Guest.Mobs[bird].Act);
            ShadeSteps(turns, 70);
            Assert.AreEqual((MobAct.Goes, 158f, Ground + 2f), (Mobs[bird].Act, Mobs[bird].X, Mobs[bird].Y));
        }

        [Test]
        public void KindShadePaysBothEdgesSixTimesAndWarnsInTheMiddle()
        {
            Pc one = Joined(1, 160), two = Joined(2, 155);
            host.Hurt(1, 70, HurtFrom.NoArmourHelps);
            host.Hurt(2, 40, HurtFrom.NoArmourHelps);
            var turns = new AttackTurns();
            int bird = Bird(158);
            host.StepShades(turns);
            host.See(1, new Body(161, one.Body.Y, 0.8f, 0.8f));
            ShadeSteps(turns, 49);
            Assert.AreEqual((30, 60), (Life(1).Health, Life(2).Health));
            ShadeSteps(turns, 101);
            Assert.AreEqual((36, 66, MobAct.Warns, true), (Life(1).Health, Life(2).Health, Mobs[bird].Act, turns.Has(bird)));
            ShadeSteps(turns, 46);
            Assert.AreEqual((MobAct.Rests, false), (Mobs[bird].Act, turns.Has(bird)));
            ShadeSteps(turns, 181);
            Assert.AreEqual((42, 72), (Life(1).Health, Life(2).Health));
            Assert.AreEqual((42, 72), (two.Guest.Lives[1].Health, one.Guest.Lives[2].Health));
        }

        [Test]
        public void KindShadeWaitsForATurnThenStrikesOnlyWhoStayedInTheMiddle()
        {
            Pc one = Joined(1, 160), two = Joined(2, 158);
            host.Hurt(1, 70, HurtFrom.NoArmourHelps);
            var turns = new AttackTurns();
            int bird = Bird(158);
            host.StepShades(turns);
            for (int i = 0; i < AttackTurns.AtOnce; i++)
                turns.TryTake(100 + i, 2);
            ShadeSteps(turns, 160);
            Assert.AreEqual(MobAct.Goes, Mobs[bird].Act);
            turns.Give(100);
            ShadeSteps(turns, 1);
            Assert.AreEqual(MobAct.Warns, Mobs[bird].Act);
            host.See(1, two.Body);
            ShadeSteps(turns, 44);
            Assert.AreEqual(100, Life(2).Health);
            host.See(1, one.Body);
            ShadeSteps(turns, 1);
            Assert.AreEqual((36, 48, false), (Life(1).Health, Life(2).Health, turns.Has(bird)));
            ShadeSteps(turns, 99);
            Assert.AreEqual((MobAct.Rests, 52), (Mobs[bird].Act, Life(2).Health));
            ShadeSteps(turns, 1);
            Assert.AreEqual(MobAct.Goes, Mobs[bird].Act);
        }
    }
}
