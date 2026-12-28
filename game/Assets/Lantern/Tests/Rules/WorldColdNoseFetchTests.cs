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
    }
}
