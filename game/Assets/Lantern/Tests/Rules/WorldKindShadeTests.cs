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
    }
}
