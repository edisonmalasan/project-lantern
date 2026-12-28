using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // #100, slice 6 and #99, slice 2. The Host knows where everybody stands, never what they read.
    public sealed partial class WorldMessagesTests
    {
        private void ReaderAt(Pc who, float x, float y = Ground + 1)
        {
            who.Body = new Body(x, y, 0.8f, 0.8f);
            host.See(who.Player, who.Body);
        }

        private Pc Reader(int player = 1, float x = CrumbAt)
        {
            Pc pc = JoinedHere(player, x, With());
            ReaderAt(pc, x);
            return pc;
        }

        private void FirstStep(ResidentKind kind, double since, int x = LampX)
        {
            ResidentState it = harbour.Residents.All[kind];
            Assert.AreEqual((ResidentAct.ToRoom, OnGround(x), (Spot?)OnGround(x + 1), since),
                (it.Act, it.Feet, it.Next, it.Since));
        }

        private void StillReading(ResidentKind kind, int x = LampX)
        {
            ResidentState it = harbour.Residents.All[kind];
            Assert.AreEqual((ResidentAct.Waiting, OnGround(x), (Spot?)null), (it.Act, it.Feet, it.Next));
        }

        [Test]
        public void ResidentWaitOnlyForStandingPlayersWithinThreeOfTheMiddle(
            [Values(BakerKind, Carpenter)] ResidentKind kind, [Values(3f, 3.1f)] float distance,
            [Values] bool vertical, [Values] bool ghost)
        {
            House(170);
            AtTheLamp(LampX, Waiting(kind, LampX));
            Pc a = Reader();
            ReaderAt(a, CrumbAt + (vertical ? 0 : distance), Ground + 1 + (vertical ? distance : 0));
            if (ghost)
            {
                Reader(2, 125); // A friend remains standing, so the first player becomes a Ghost.
                host.Hurt(1, 100, HurtFrom.NoArmourHelps);
                Assert.AreEqual(LifeState.Ghost, Life(1).State);
            }
            host.Tick(100);
            if (ghost || distance > 3)
            {
                FirstStep(kind, 100);
                return;
            }
            StillReading(kind);
            Assert.AreEqual(kind, Card(170).WaitingResident);
            int searches = host.Searches;
            host.Tick(109.9);
            StillReading(kind);
            Assert.AreEqual(searches, host.Searches);
            host.Tick(110);
            FirstStep(kind, 110);
        }

        [Test]
        public void ResidentWaitEndsWhenTheLastReaderLeaves([Values(BakerKind, Carpenter)] ResidentKind kind)
        {
            House(170);
            AtTheLamp(LampX, Waiting(kind, LampX));
            Pc a = Reader();
            host.Tick(100);
            StillReading(kind);
            ReaderAt(a, CrumbAt + 3.1f);
            host.Tick(104);
            FirstStep(kind, 104);
            ReaderAt(a, CrumbAt + 1);
            host.Tick(104.25);
            FirstStep(kind, 104.25, LampX + 1);
        }

        [Test]
        public void ResidentWaitDoesNotBeginAgainForAnotherReaderOrADistantDig()
        {
            AtTheLamp();
            Pc a = Reader();
            host.Tick(50);
            House(170, isDoorAtBothEnds: true);
            host.Tick(100);
            StillReading(BakerKind);
            Assert.AreEqual(BakerKind, Card(181).WaitingResident);
            Reader(2, CrumbAt - 2);
            host.Tick(105);
            ReaderAt(a, 140);
            Becomes(OnGround(255, -1), default);
            host.Tick(106);
            host.Tick(109.9);
            StillReading(BakerKind);
            host.Tick(110);
            FirstStep(BakerKind, 110);
        }

        [Test]
        public void ResidentWaitBeginsWithANewRoom([Values] bool sameTick)
        {
            House(170, isDoorAtBothEnds: true); // The second room is beyond this one.
            AtTheLamp();
            Reader();
            host.Tick(100);
            StillReading(BakerKind);
            Becomes(OnGround(174, 1), default);
            if (!sameTick)
            {
                host.Tick(105);
                Assert.AreEqual(ResidentKind.None, Card(170).WaitingResident);
            }
            House(190);
            host.Tick(107);
            Assert.AreEqual(BakerKind, Card(190).WaitingResident);
            host.Tick(116.9);
            StillReading(BakerKind);
            host.Tick(117);
            FirstStep(BakerKind, 117);
            Assert.AreEqual(OnGround(190), Walker.Door);
        }

        [Test]
        public void ResidentWaitChecksEvenAnUnreportedLostWallBeforeStepping()
        {
            House(170);
            AtTheLamp();
            Reader();
            host.Tick(100);
            Assert.AreEqual(BakerKind, Card(170).WaitingResident);
            truth[OnGround(174, 1)] = default;
            host.Tick(110);
            StillReading(BakerKind);
            Assert.AreEqual(ResidentKind.None, Card(170).WaitingResident);
        }

        [Test]
        public void ResidentWaitDoesNotFollowAFallOrAReopenedWorld([Values] bool falls)
        {
            House(170);
            AtTheLamp();
            Reader();
            host.Tick(100);
            host.Tick(105);
            StillReading(BakerKind);
            if (falls)
            {
                Assert.IsTrue(host.ResidentFalls(BakerKind));
                Assert.AreEqual(ResidentAct.Fallen, Walker.Act);
                Assert.AreEqual(ResidentKind.None, Card(170).WaitingResident);
                harbour.Clock.Passes(WorldClock.DayLasts);
                host.Tick(106);
            }
            else
            {
                Reopen();
                Reader(2);
            }
            host.Tick(107);
            host.Tick(116.9);
            StillReading(BakerKind);
            host.Tick(117);
            FirstStep(BakerKind, 117);
        }

        [Test]
        public void ResidentWaitUpdatesAnAlreadyOpenCardAndReleasesItOnAFall()
        {
            House(170);
            AtTheLamp();
            Reader();
            Pc other = Reader(2, 171.5f);
            Assert.AreEqual(Refusal.None, other.Guest.WatchDoor(OnGround(170), other.Body));
            Assert.AreEqual(ResidentKind.None, other.Guest.DoorSays.WaitingResident);
            host.Tick(100);
            Assert.AreEqual(BakerKind, other.Guest.DoorSays.WaitingResident);
            Assert.IsTrue(host.ResidentFalls(BakerKind));
            host.Tick(105);
            Assert.AreEqual(ResidentKind.None, other.Guest.DoorSays.WaitingResident);
        }

        [Test]
        public void ResidentWaitIsClearedWhenABossSendsTheResidentHome()
        {
            House(170);
            AtTheLamp();
            Reader();
            host.Tick(100);
            host.Tick(105);
            BossState fight = NearBaker(LampX);
            host.SetBoss(fight);
            Assert.AreEqual(ResidentKind.None, Card(170).WaitingResident);
            host.SetBoss(fight.In(BossPhase.Lost, 106));
            host.Tick(107);
            host.Tick(116.9);
            StillReading(BakerKind);
            host.Tick(117);
            FirstStep(BakerKind, 117);
        }

        [Test]
        public void ResidentWaitNeverStopsADrop()
        {
            House(170);
            AtTheLamp();
            Reader();
            host.Tick(100);
            StillReading(BakerKind);
            DigAPitUnderTheWay();
            Becomes(OnGround(LampX, -1), default);
            Becomes(OnGround(LampX, -2), default);
            Becomes(OnGround(LampX - 1, -1), default);
            Becomes(OnGround(LampX - 1, -2), default);
            host.Tick(105);
            Assert.AreEqual(OnGround(LampX, -1), Walker.Next);
        }

        [Test]
        public void ResidentWaitStartsOnlyAtTheLampEvenWhenTwoStepsFitInOneTick()
        {
            House(170);
            AtTheLamp(LampX, new ResidentState(BakerKind, ResidentAct.ToLamp, OnGround(161)));
            Reader();
            host.Tick(100);
            Assert.AreEqual(OnGround(162), Walker.Next);
            host.Tick(101);
            StillReading(BakerKind);
            Assert.AreEqual(BakerKind, Card(170).WaitingResident);
            host.Tick(110.9);
            StillReading(BakerKind);
            host.Tick(111);
            FirstStep(BakerKind, 111);
        }

        [Test]
        public void ResidentWaitStartsAfterTheLastShopCloses([Values] bool both, [Values] bool readsFirst)
        {
            House(170);
            AtTheLamp();
            Pc a = Reader(), b = Reader(2);
            if (readsFirst)
            {
                host.Tick(100);
                StillReading(BakerKind);
                host.Tick(105);
            }
            a.Guest.OpenShop(BakerKind, a.Body);
            Assert.IsTrue(a.Guest.Counter.IsOpen);
            if (both)
            {
                b.Guest.OpenShop(BakerKind, b.Body);
                Assert.IsTrue(b.Guest.Counter.IsOpen);
            }
            host.Tick(readsFirst ? 106 : 100);
            host.Tick(119);
            StillReading(BakerKind);
            double closed = readsFirst && !both ? 120 : 130;
            if (both)
            {
                a.Guest.CloseShop(a.Body);
                host.Tick(120);
                host.Tick(129.9);
                StillReading(BakerKind);
            }
            Pc last = both ? b : a;
            last.Guest.CloseShop(last.Body);
            host.Tick(closed);
            StillReading(BakerKind);
            host.Tick(closed + 9.9);
            StillReading(BakerKind);
            host.Tick(closed + 10);
            FirstStep(BakerKind, closed + 10);
        }

        [Test]
        public void ResidentWaitEvenAShortShopBetweenTicksStartsANewTenSeconds()
        {
            House(170);
            AtTheLamp();
            Pc a = Reader();
            host.Tick(100);
            host.Tick(105);
            a.Guest.OpenShop(BakerKind, a.Body);
            Assert.IsTrue(a.Guest.Counter.IsOpen);
            a.Guest.CloseShop(a.Body);
            host.Tick(106);
            host.Tick(115.9);
            StillReading(BakerKind);
            host.Tick(116);
            FirstStep(BakerKind, 116);
        }

        [Test]
        public void ResidentWaitForAGuestNeedsNoExtraMessages()
        {
            int[] Traffic(bool near)
            {
                MakeWorld(320);
                AtTheLamp();
                Pc guest = Joined(2, near ? CrumbAt : CrumbAt - 5);
                int from = guest.ToHost.Sent.Count, to = guest.ToGuest.Sent.Count;
                House(170);
                PlayATick();
                double start = now;
                if (near)
                {
                    StillReading(BakerKind);
                    Play(9.8);
                    StillReading(BakerKind);
                    Assert.IsNull(guest.Guest.Residents[BakerKind].Next);
                }
                else
                    FirstStep(BakerKind, start);
                Play(4);
                Assert.AreEqual(ResidentAct.Housed, guest.Guest.Residents[BakerKind].Act);
                Assert.AreEqual(from, guest.ToHost.Sent.Count);
                return guest.ToGuest.Sent.Skip(to).Select(b => (int)b[0]).ToArray();
            }
            CollectionAssert.AreEqual(Traffic(false), Traffic(true));
        }
    }
}
