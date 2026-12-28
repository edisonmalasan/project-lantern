using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
        private Pc WithHead(PondHead head, int player = 1)
        {
            Pc reed = JoinedHere(player, 160.5f, Armed(ItemKind.PondOnAStick, ItemKind.StayThere));
            var spot = OnGround(159);
            objects.Put(new WorldObject(head == PondHead.Springy ? ObjectKind.OldBed : ObjectKind.Tree, spot));
            Takes(reed, SwingPond(reed, 1, -1), spot);
            Fight(1.1);
            return reed;
        }

        private const int Springy = (int)PondHead.Springy + 1, RoundHead = (int)PondHead.Round + 1;

        [Test]
        public void PondHeadsSpringGoesStraightUpFiveAndLandsWithoutAnotherHit()
        {
            Pc reed = WithHead(PondHead.Springy);
            int mob = Dummy(162);
            Hit(reed, SwingPond(reed, Springy), HitTarget.Mob(mob));
            double start = now;
            Assert.AreEqual(59964, Mobs[mob].Health);
            host.Tick(now = start + Helper.TimeToApex);
            Assert.AreEqual(162f, Mobs[mob].X);
            Assert.AreEqual(Ground + 5.6f, Mobs[mob].Y, 0.002f);
            host.Tick(now = start + 1);
            Assert.AreEqual(Ground + 0.6f, Mobs[mob].Y, 0.002f);
            Assert.AreEqual(59964, Mobs[mob].Health);
            host.Tick(now = start + 2.99);
            Hit(reed, SwingPond(reed, Springy), HitTarget.Mob(mob));
            host.Tick(now = start + 3);
            Assert.AreEqual(Ground + 0.6f, Mobs[mob].Y, 0.002f);
            Hit(reed, SwingPond(reed, Springy), HitTarget.Mob(mob));
            host.Tick(now += Helper.TimeToApex);
            Assert.AreEqual(Ground + 5.6f, Mobs[mob].Y, 0.002f);
            Assert.AreEqual(60000 - 3 * 36, Mobs[mob].Health);
        }

        [Test]
        public void PondHeadsRoundHitsEachMobOnceIncludingTheSwing()
        {
            Pc reed = WithHead(PondHead.Round);
            int near = Dummy(162), far = Dummy(166), past = Dummy(168);
            int won = 0;
            host.LightWon += (_, light) => won += light;
            Blow swing = SwingPond(reed, RoundHead);
            Hit(reed, swing, HitTarget.Mob(near));
            Fight(1);
            Assert.AreEqual(59964, Mobs[near].Health);
            Assert.AreEqual(59964, Mobs[far].Health);
            Assert.AreEqual(60000, Mobs[past].Health);
            Assert.AreEqual(1, won);
        }
    }
}
