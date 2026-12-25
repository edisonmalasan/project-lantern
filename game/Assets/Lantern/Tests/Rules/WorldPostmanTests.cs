using System;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
        [TestCase(5, -1)]
        [TestCase(8, -1)]
        [TestCase(9, 0)]
        [TestCase(11, 0)]
        [TestCase(12, 1)]
        public void ThePostmanKeepsNineToElevenBlocksAway(int away, int direction)
        {
            var here = new Spot(160, Ground);
            var player = new Body(160.5f + away, Ground + 0.9f, 0.8f, 1.8f);
            MobWay way = MobWalking.Keep(truth, Mob.Of((MobKind)7), here, player, new[] { player });
            Assert.AreEqual(direction, Math.Sign(way.Next.X - here.X));
        }

        [TestCase(8, true)]
        [TestCase(9, false)]
        public void AJumpBetweenThePostmansLettersNeedsNineBlocks(int away, bool hit)
        {
            var fan = new MothFan(150, Ground + 5, 162, Ground + 5, (FanShape)Mob.Of((MobKind)7).Attack);
            // Feet just above the middle letter. Let the upper one go all the way past.
            var player = new Body(150 + away, Ground + 6.11f, 0.8f, 1.8f);
            bool touched = false;
            for (int step = 0; step < 220; step++)
            {
                fan.Passes(truth, 0.005);
                touched |= fan.Hurts(1, player);
            }
            Assert.AreEqual(hit, touched);
        }
    }
}
