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
            Assert.IsTrue(host.IsSprung(mob));
            Assert.AreEqual(162f, Mobs[mob].X);
            Assert.AreEqual(Ground + 5.6f, Mobs[mob].Y, 0.002f);
            host.Tick(now = start + 2 * Helper.TimeToApex);
            Assert.IsFalse(host.IsSprung(mob));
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
        public void PondHeadsSpringRespectsTheRoofAndLeavesLargeMobsOnTheFloor()
        {
            Pc reed = WithHead(PondHead.Springy);
            int small = Dummy(162);
            int ram = Mobs.Add(new MobState(MobKind.HillRam, 163, Ground + 1, true).With(60000));
            Set(162, Ground + 3, BlockKind.Stone);
            Blow blow = SwingPond(reed, Springy);
            Hit(reed, blow, HitTarget.Mob(small));
            Hit(reed, blow, HitTarget.Mob(ram));
            host.Tick(now += Helper.TimeToApex);
            Assert.AreEqual(Ground + 2.4f, Mobs[small].Y, 0.002f);
            Assert.AreEqual(Ground + 1, Mobs[ram].Y);
            Assert.AreEqual(60000 - 54, Mobs[ram].Health, "36 to its weak back");
            Fight(1);
            Assert.AreEqual(Ground + 0.6f, Mobs[small].Y, 0.002f);
        }

        [Test]
        public void PondHeadsSpringSharesTheStopAndPushClocks()
        {
            Pc reed = WithHead(PondHead.Springy);
            int mob = Dummy(162), other = Dummy(163);
            int pushesHere = 0;
            host.MobPushed += (_, _) => pushesHere++;
            host.MobStops.Stops(other, now);
            Blow blow = SwingPond(reed, Springy);
            Hit(reed, blow, HitTarget.Mob(other));
            Hit(reed, blow, HitTarget.Mob(mob));
            host.Tick(now += Helper.TimeToApex);
            Assert.AreEqual(Ground + 0.6f, Mobs[other].Y, 0.002f);
            Assert.IsFalse(host.MobStops.MayStop(mob, now));
            Fight(0.8);
            Hit(reed, Swing(reed, ItemKind.StayThere), HitTarget.Mob(mob));
            Assert.AreEqual(0, pushesHere);
            Fight(2);
            Hit(reed, Swing(reed, ItemKind.StayThere), HitTarget.Mob(mob));
            Assert.AreEqual(1, pushesHere);
            Fight(1);
            Hit(reed, SwingPond(reed, Springy), HitTarget.Mob(mob));
            host.Tick(now += Helper.TimeToApex);
            Assert.AreEqual(Ground + 0.6f, Mobs[mob].Y, 0.002f);
        }

        [Test]
        public void PondHeadsRoundCrossesASlowLineAndTheSwingCannotHitTwice()
        {
            Pc reed = Joined(1, character: Armed(ItemKind.PondOnAStick));
            var spot = OnGround(159);
            objects.Put(new WorldObject(ObjectKind.Tree, spot));
            Takes(reed, SwingPond(reed, 1, -1), spot);
            Fight(1.1);
            int near = Dummy(162), far = Dummy(166);
            Blow swing = SwingPond(reed, RoundHead);
            Fight(0.24);
            Pc wick = Connect(2);
            wick.Guest.Join();
            reed.ToHost.StandStillUntil(now + 0.32);
            Hit(reed, swing, HitTarget.Mob(near));
            Fight(0.35);
            Assert.AreEqual(swing.Use, wick.Guest.PondHeads[1].Use);
            Assert.IsTrue(wick.Guest.PondHeads[1].Right);
            Fight(1);
            Assert.IsEmpty(wick.Guest.PondHeads);
            Assert.AreEqual(59964, Mobs[near].Health);
            Assert.AreEqual(59964, Mobs[far].Health);
        }

        [Test]
        public void PondHeadsRoundHasOneClockAndAJoiningGuestSeesWhereItIs()
        {
            Pc reed = WithHead(PondHead.Round);
            int near = Dummy(162);
            Blow blow = SwingPond(reed, RoundHead);
            double start = now + Weapon.PondOnAStick.Hit;
            host.Tick(now = start + 0.25);
            Pc wick = JoinedHere(2, 158, With());
            var head = wick.Guest.PondHeads[1];
            Assert.AreEqual(blow.Use, head.Use);
            Assert.AreEqual(162.5f, head.Body.X, 0.002f);
            Assert.AreEqual(Ground + 0.5f, head.Body.Y, 0.002f);
            Assert.AreEqual(1f, head.Body.Height);
            Assert.AreEqual(59964, Mobs[near].Health);
            Hit(reed, blow, HitTarget.Mob(near)); // The swing report arrives after the roll.
            Assert.AreEqual(59964, Mobs[near].Health);
            host.Tick(now = start + 0.74);
            Assert.AreEqual(166.42f, wick.Guest.PondHeads[1].Body.X, 0.002f);
            host.Tick(now = start + 0.75);
            Assert.IsEmpty(wick.Guest.PondHeads);
        }

        [TestCase("up")]
        [TestCase("down")]
        [TestCase("air")]
        [TestCase("wall")]
        [TestCase("pit")]
        [TestCase("rubble")]
        [TestCase("stop")]
        public void PondHeadsRoundCannotGetThrough(string why)
        {
            Pc reed = WithHead(PondHead.Round);
            if (why == "air")
                Move(reed, 160.5f, Ground + 2);
            if (why == "pit")
                for (int x = 162; x <= 164; x++)
                    Hole(2, x);
            if (why == "wall")
                Set(163, Ground, BlockKind.Stone);
            int mob = Dummy(165);
            float y = why == "up" ? 1 : why == "down" ? -1 : 0;
            var blow = new Blow(1, ++lastUse, ItemKind.PondOnAStick, ItemKind.PondOnAStick,
                reed.Body.X, reed.Body.Y, y == 0 ? 1 : 0, y, now, RoundHead);
            reed.Guest.Use(blow, reed.Body);
            if (why == "stop")
                reed.Guest.BreakOff(blow.Use, reed.Body);
            Fight(0.32);
            if (why == "rubble")
            {
                int column = (int)reed.Guest.PondHeads[1].Body.X;
                Drops(column, Ground + 4, 2);
                host.LooseGroundLandsNow();
            }
            else if (why != "wall" && why != "pit")
                Assert.IsEmpty(reed.Guest.PondHeads);
            Fight(1);
            Assert.AreEqual(60000, Mobs[mob].Health);
            Assert.IsEmpty(reed.Guest.PondHeads);
        }

        [Test]
        public void PondHeadsRoundRollsLeftDownAStepAndPaysForTheFirstHit()
        {
            Pc reed = WithHead(PondHead.Round);
            for (int x = 150; x < 159; x++)
                Set(x, Ground - 1, BlockKind.None);
            int mob = Dummy(155, up: -0.4f);
            int light = 0;
            host.LightWon += (_, amount) => light += amount;
            SwingPond(reed, RoundHead, -1);
            Fight(0.65);
            Assert.AreEqual(Ground - 0.5f, reed.Guest.PondHeads[1].Body.Y, 0.002f);
            Fight(0.4);
            Assert.AreEqual(59964, Mobs[mob].Health);
            Assert.AreEqual(1, light);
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
