using System;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class GoingHomeTests
    {
        private readonly Body here = Places.Standing(10, 1);
        private static LifeNow Full => new LifeNow(LifeState.Stands, 100, 100, 3, 0, null);
        private static LifeNow Hurt => new LifeNow(LifeState.Stands, 80, 100, 3, 0, null);

        [Test]
        public void APressChoosesOnlyOnceEvenAfterHealingOrBreakingAThread()
        {
            var key = new HealPress();
            foreach (HealUse use in new[] { HealUse.Give, HealUse.Heal, HealUse.Spark })
            {
                Assert.AreEqual(use, key.Read(true, 0, here, Hurt, 2, 2, use == HealUse.Give, use == HealUse.Spark));
                Assert.AreEqual(HealUse.None, key.Read(true, 1, here, Full, 9, 3));
                Assert.AreEqual(HealUse.None, key.Read(true, 4, here, Full, 9, 3));
                Assert.IsFalse(key.Filling);
                key.Read(false, 5, here, Full, 9, 3);
            }
            Assert.AreEqual(HealUse.Begin, key.Read(true, 6, here, Hurt, 2, 3));
            Assert.IsTrue(key.LowLight);
            key.Refused();
            Assert.AreEqual(HealUse.None, key.Read(true, 10, here, Hurt, 0, 3));
            Assert.IsFalse(key.Filling);
        }

        [Test]
        public void HomeNeedsOneContinuousPressAndReportsHeldOnlyOnce()
        {
            var key = new HealPress();
            HealUse Read(double now, bool held = true) => key.Read(held, now, here, Full, 3, 3);
            Assert.AreEqual(HealUse.Begin, Read(0));
            Assert.IsTrue(key.Filling);
            Assert.IsFalse(key.LowLight);
            Assert.AreEqual(0.5, key.Progress(1.5));
            Assert.AreEqual(HealUse.Cancel, Read(2.99, false));
            Assert.AreEqual(HealUse.Begin, Read(3));
            Assert.AreEqual(HealUse.None, Read(3.01));
            Assert.AreEqual(HealUse.None, Read(5.99));
            Assert.AreEqual(HealUse.Held, Read(6));
            Assert.AreEqual(HealUse.None, Read(7));
            Assert.AreEqual(HealUse.None, Read(8, false));
        }

        [Test]
        public void AHomeInterruptionSpendsThePressEvenWhenItEndsThisStep()
        {
            foreach (HomeStop stop in Enum.GetValues(typeof(HomeStop)))
            {
                if (stop == HomeStop.None)
                    continue;
                var key = new HealPress();
                Assert.AreEqual(HealUse.Begin, key.Read(true, 1, here, Hurt, 0, 3));
                Assert.AreEqual(HealUse.Cancel, key.Read(true, 4, here, Hurt, 0, 3, stop: stop), stop.ToString());
                Assert.AreEqual(HealUse.None, key.Read(true, 8, here, Hurt, 0, 3));
                Assert.IsFalse(key.Filling);
            }
        }

        [Test]
        public void HomeMeasuresFromTheStartEvenIfTheLastStepIsTiny()
        {
            var key = new HealPress();
            HealUse Read(double now, float dx) => key.Read(true, now, new Body(here.X + dx, here.Y, 1, 1), Full, 9, 3);
            Assert.AreEqual(HealUse.Begin, Read(0, 0));
            Assert.AreEqual(HealUse.None, Read(1, 0.25f));
            Assert.AreEqual(HealUse.Cancel, Read(3, 0.26f));
            Assert.AreEqual(HealUse.None, Read(4, 0));
        }

        [Test]
        public void TheGhostKeepsItsOneSecondPressAndWaitingKeepsJump()
        {
            var key = new HealPress();
            HealUse Read(double now, LifeState state) =>
                key.Read(true, now, here, new LifeNow(state, 0, 100, 0, 0, null), 0, 3);
            Assert.AreEqual(HealUse.None, Read(0, LifeState.Ghost));
            Assert.AreEqual(HealUse.None, Read(0.99, LifeState.Ghost));
            Assert.AreEqual(HealUse.ToLamp, Read(1, LifeState.Ghost));
            Assert.AreEqual(HealUse.None, Read(2, LifeState.Ghost));
            key.Read(false, 3, here, Full, 0, 3);
            Assert.AreEqual(HealUse.None, Read(4, LifeState.Waits));
            Assert.AreEqual(HealUse.None, Read(9, LifeState.Stands));
        }

        [Test]
        public void HomeRequiresBothClocksAndTheLiveHoldNumber()
        {
            var lamp = new WorldObject(ObjectKind.Lamp, new Spot(1, 1));
            var hold = new HomeHold(9, 3, here, HomeResult.Bed, lamp);
            hold.Held(8);
            Assert.IsFalse(hold.Ready(6));
            hold.Held(9);
            Assert.IsFalse(hold.Ready(5.99));
            Assert.IsTrue(hold.Ready(6));
            Assert.IsFalse(hold.Expired(12.99));
            Assert.IsTrue(hold.Expired(13));
            bool Same(HomeResult route, ObjectKind kind, Spot spot) => hold.SameWay(route, new WorldObject(kind, spot));
            Assert.IsTrue(Same(HomeResult.Bed, ObjectKind.Lamp, lamp.Spot));
            Assert.IsFalse(Same(HomeResult.Bed, ObjectKind.Bed, lamp.Spot));
            Assert.IsFalse(Same(HomeResult.Lamp, ObjectKind.Lamp, lamp.Spot));
            Assert.IsFalse(Same(HomeResult.MissedBed, ObjectKind.Lamp, lamp.Spot));
            Assert.IsFalse(Same(HomeResult.Bed, ObjectKind.Lamp, new Spot(2, 1)));
        }

        [Test]
        public void HomeChecksTheHostsLivePriceAndBothEndsOfTheThread()
        {
            var life = new Vitals(100);
            Assert.AreEqual(HomeResult.None, HomeHold.CanBegin(life, 3, false, false));
            life.Hurt(20, 0);
            life.Throw(1);
            Assert.AreEqual(HomeResult.Heal, HomeHold.CanBegin(life, 2, false, false));
            Assert.AreEqual(HomeResult.None, HomeHold.CanBegin(life, 3, false, false));
            Assert.AreEqual(HomeResult.Thread, HomeHold.CanBegin(life, 3, true, false));
            Assert.AreEqual(HomeResult.Retry, HomeHold.CanBegin(life, 3, false, true));
            life.Throw(2);
            Assert.AreEqual(HomeResult.None, HomeHold.CanBegin(life, 2, false, false));
        }

        [Test]
        public void HomeLeavesNoGhostAloneAtEitherEdge()
        {
            Body At(float x) => new Body(x, 1, 1, 1);
            bool Left(float start, float end, params Body[] others) =>
                HomeHold.Strands(At(0), At(start), At(end), others);
            Assert.IsFalse(Left(1, 60));
            Assert.IsTrue(Left(60, 60.01f));
            Assert.IsFalse(Left(60.01f, 90));
            Assert.IsFalse(Left(1, 90, At(-60)));
            Assert.IsTrue(Left(1, 90, At(-60.01f)));
        }
    }
}
