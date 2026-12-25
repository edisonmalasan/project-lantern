using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
        private void Dunes(int left = 0, int right = 319)
        {
            truth.LowestGround = Ground - 4;
            for (int x = left; x <= right; x++)
                for (int y = Ground - 16; y < Ground; y++)
                    truth[new Spot(x, y)] = new Block(BlockKind.Sand);
        }

        private int Caravan(int centre = 160, WorldClock time = null) =>
            host.TryFourHump(new Spot(centre - 2, Ground),
                new[] { new PlayerThere(new Body(centre - 20, Ground + 1, 1, 2), MobPlace.LitSurface) },
                Array.Empty<Spot>(), time ?? harbour.Clock);

        [Test]
        public void FourHumpWalksAHundredInFiftyWithoutAnAttackTurn()
        {
            Dunes(120, 262);
            var turns = new AttackTurns();
            for (int i = 1; i <= 3; i++)
                Assert.IsTrue(turns.TryTake(20 + i, 1));
            int id = Caravan();
            Assert.Greater(id, 0);
            Assert.AreEqual((160.5f, 260.5f, Ground + 1.75f), (Mobs[id].X, Mobs[id].AimX, Mobs[id].Y));
            harbour.Clock.Passes(WorldClock.BrightLasts);
            host.Tick(49.99);
            Assert.AreEqual(260.48, Mobs[id].X, 0.001);
            host.Tick(50);
            Assert.IsFalse(Mobs.Has(id));
            Assert.IsFalse(turns.TryTake(24, 1));
        }
    }
}
