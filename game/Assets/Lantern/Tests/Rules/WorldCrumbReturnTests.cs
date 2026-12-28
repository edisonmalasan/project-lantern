using System.Linq;
using System.Reflection;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
        private const ResidentKind BakerKind = ResidentKind.Crumb;

        private static BossState NearBaker(int x, int up = 0) =>
            new BossState(17, new Area(x, Ground + up, 1, 2), BossPhase.Fighting, 1, 1, 100, 0);

        [Test]
        public void CrumbReturnOnlyTheGroundCanHurtTheBaker()
        {
            StoppedBaker();
            Assert.IsFalse(host.ResidentFalls(BakerKind));
            MakeWorld(320);
            AtTheLamp();
            Pc wick = JoinedHere(1, LampX, With());
            int falls = 0, closed = 0, saves = 0;
            wick.Guest.BakerFell += () => falls++;
            host.ResidentUnavailable += who => { Assert.AreEqual(BakerKind, who); closed++; };
            host.ResidentChanged += () => saves++;
            foreach (ResidentAttack attack in System.Enum.GetValues(typeof(ResidentAttack)))
                Assert.IsFalse(host.HitResident(BakerKind, attack), attack.ToString());
            Assert.AreEqual((ResidentAct.Waiting, 0, 0, 0), (Walker.Act, falls, closed, saves));

            host.ResidentBusy = _ => true;
            foreach (int x in new[] { LampX - 1, LampX, LampX + 1 })
                Becomes(OnGround(x, 1), new Block(BlockKind.Stone));
            host.Tick(1);
            Assert.IsFalse(host.ResidentFalls(BakerKind));
            Assert.AreEqual((ResidentAct.Fallen, 1, 1, 1), (Walker.Act, falls, closed, saves));
            Pc late = Connect(2);
            late.Guest.BakerFell += () => falls++;
            late.Guest.Join();
            Play(2);
            Assert.AreEqual((ResidentAct.Fallen, 1), (late.Guest.Residents[BakerKind].Act, falls));
        }

        [Test]
        public void CrumbReturnJustBeforeBright([Values] bool openAfterBright)
        {
            House(170);
            AtTheLamp();
            harbour.Clock.Passes(3 * WorldClock.DayLasts - 0.1);
            host.Tick(1);
            Assert.AreEqual(ResidentAct.ToRoom, Walker.Act);
            Assert.IsTrue(host.ResidentFalls(BakerKind));
            Assert.AreEqual((ResidentAct.Fallen, 2L, (Spot?)null, (Spot?)null), (Walker.Act, Walker.FellOn, Walker.Door, Walker.Next));
            Assert.AreEqual(ResidentKind.None, Card(170).WaitingResident);
            TakeAway(170);
            Reopen();
            host.Tick(50);
            Assert.AreEqual(ResidentAct.Fallen, Walker.Act);
            harbour.Clock.Passes(0.2);
            if (openAfterBright)
            {
                Reopen();
                Assert.AreEqual(ResidentAct.Waiting, Walker.Act, "before the first join");
            }
            int saves = 0;
            host.ResidentChanged += () => saves++;
            host.Tick(51);
            harbour.Clock.Passes(WorldClock.DayLasts);
            host.Tick(52);
            Assert.AreEqual((ResidentAct.Waiting, Baker, 1), (Walker.Act, Walker.Feet, saves));
            Assert.AreEqual(1, harbour.Residents.All.Count);
            Assert.IsFalse(objects.All.Any(it => it.Kind == ObjectKind.Crumb));
        }

        [Test]
        public void CrumbReturnKeepsTheDateAndFindsTheNearestClearFloor()
        {
            House(170, isDoorAtBothEnds: true);
            AtTheLamp();
            host.Tick(1);
            host.Tick(5);
            Assert.AreEqual(OnGround(171), harbour.Rooms.HomeOf(BakerKind));
            Assert.IsTrue(host.ResidentFalls(BakerKind));
            Becomes(OnGround(171), new Block(BlockKind.Stone));
            Becomes(OnGround(171, 1), new Block(BlockKind.Stone));
            Becomes(OnGround(172, 1), new Block(BlockKind.Stone));
            harbour.Clock.Passes(WorldClock.DayLasts);
            host.Tick(6);
            Assert.AreEqual((ResidentAct.Housed, OnGround(173)), (Walker.Act, Walker.Feet));
            Assert.AreEqual(1, Card(181).MovedInBright);
            Reopen();
            Assert.AreEqual((ResidentAct.Housed, OnGround(173)), (Walker.Act, Walker.Feet));
        }

        [Test]
        public void CrumbReturnTiesGoToTheLowerRowThenLowerColumn([Values] bool sameRow)
        {
            House(170);
            AtTheLamp();
            host.Tick(1);
            host.Tick(5);
            host.ResidentFalls(BakerKind);
            // The old anchor stays at 171. A standing place one step right ties with one below or to the left.
            if (sameRow)
            {
                TakeAway(170);
                for (int y = 0; y < 2; y++)
                    Becomes(OnGround(169, y), new Block(BlockKind.Stone));
                Becomes(OnGround(171, 1), new Block(BlockKind.Stone));
            }
            else
                Becomes(OnGround(171, -1), default);
            harbour.Clock.Passes(WorldClock.DayLasts);
            host.Tick(6);
            Assert.AreEqual(OnGround(171), harbour.Rooms.HomeOf(BakerKind));
            Assert.AreEqual(sameRow ? OnGround(170) : OnGround(171, -1), Walker.Feet);
        }

        [Test]
        public void CrumbReturnBuriedAtHomeUsesTheLampWithoutGivingUpTheRoom()
        {
            House(170);
            AtTheLamp();
            host.Tick(1);
            host.Tick(5);
            for (int x = 171; x <= 180; x++)
                Becomes(OnGround(x, 1), new Block(BlockKind.Stone));
            Becomes(OnGround(170, 1), new Block(BlockKind.Stone));
            host.Tick(6);
            Assert.AreEqual(ResidentAct.Fallen, Walker.Act);
            harbour.Clock.Passes(WorldClock.DayLasts);
            host.Tick(7);
            House(145);
            host.Tick(8);
            host.Tick(20);
            Assert.AreEqual((ResidentAct.Waiting, Baker), (Walker.Act, Walker.Feet));
            Assert.IsNotNull(harbour.Rooms.HomeOf(BakerKind));
            Assert.AreEqual(ResidentKind.None, Card(145).Resident);
        }

        [Test]
        public void CrumbReturnPendingRetriesWithoutARouteOrAnotherBright([Values] bool boss)
        {
            AtTheLamp();
            int saves = 0, sent = 0;
            Pc wick = JoinedHere(1, 163, With());
            wick.Guest.BakerSentHome += () => sent++;
            host.ResidentChanged += () => saves++;
            for (int x = 157; x <= 169; x++)
                Becomes(OnGround(x, -1), default);
            if (boss)
                host.SetBoss(NearBaker(163));
            else
            {
                host.ResidentFalls(BakerKind);
                harbour.Clock.Passes(WorldClock.DayLasts);
            }
            host.Tick(1);
            host.Tick(2);
            Assert.AreEqual((ResidentAct.ReturnPending, boss ? 1 : 2, boss ? 1 : 0), (Walker.Act, saves, sent));
            Reopen();
            Assert.AreEqual(ResidentAct.ReturnPending, Walker.Act);
            saves = 0;
            host.ResidentChanged += () => saves++;
            host.Changed(OnGround(159, -1));
            host.Tick(3);
            Assert.AreEqual(0, saves);
            Becomes(OnGround(169, -1), new Block(BlockKind.Stone));
            host.Tick(4);
            host.Tick(5);
            Assert.AreEqual((ResidentAct.Waiting, OnGround(169), 1, 1), (Walker.Act, Walker.Feet, saves, harbour.Residents.All.Count));
        }

        [Test]
        public void CrumbReturnPendingOnOpeningTakesTheOtherSideOfTheLamp()
        {
            AtTheLamp();
            var lamp = OnGround(LampX - 4);
            harbour.Plan.Finds.Add(new Find(FindKind.Lamp, lamp));
            objects.Put(new WorldObject(ObjectKind.Lamp, lamp));
            Becomes(OnGround(LampX - 3, 1), new Block(BlockKind.Stone));
            host.ResidentFalls(BakerKind);
            harbour.Clock.Passes(WorldClock.DayLasts);
            for (int x = LampX - 9; x <= LampX + 3; x++)
                Becomes(OnGround(x, -1), default);
            host.Tick(1);
            Assert.AreEqual(ResidentAct.ReturnPending, Walker.Act);
            Becomes(OnGround(LampX - 5, -1), new Block(BlockKind.Stone));
            Becomes(OnGround(LampX - 3, -1), new Block(BlockKind.Stone));
            Becomes(OnGround(LampX, -1), new Block(BlockKind.Stone));
            Reopen();
            Assert.AreEqual((ResidentAct.Waiting, OnGround(LampX - 5)), (Walker.Act, Walker.Feet));
        }

        [Test]
        public void CrumbReturnWaitsForTheLastCustomerAndRechecksTheDoor()
        {
            House(170);
            AtTheLamp();
            int customers = 2;
            host.ResidentBusy = who => who == BakerKind && customers > 0;
            host.Tick(1);
            customers--;
            host.Tick(20);
            Assert.AreEqual(ResidentAct.Waiting, Walker.Act);
            customers--;
            host.Tick(21);
            Assert.AreEqual((ResidentAct.ToRoom, OnGround(164)), (Walker.Act, Walker.Next.Value));
            customers++;
            host.Tick(22);
            Assert.IsNull(Walker.Next);
            TakeAway(170);
            House(150, false);
            host.Tick(40);
            Assert.AreEqual(Baker, Walker.Feet);
            customers--;
            host.Tick(41);
            Assert.AreEqual((Baker, OnGround(162), 41d), (Walker.Feet, Walker.Next.Value, Walker.Since));
            host.Tick(50);
            Assert.AreEqual((ResidentAct.Housed, OnGround(149)), (Walker.Act, Walker.Feet));
        }

        [Test]
        public void CrumbReturnSentHomeIsOneEventEvenTwoStepsAway()
        {
            AtTheLamp();
            Pc wick = JoinedHere(1, 159, With()), reed = Joined(2, 159);
            int here = 0, there = 0, other = 0, closed = 0;
            wick.Guest.BakerSentHome += () => here++;
            reed.Guest.BakerSentHome += () => there++;
            reed.Guest.BakerWaits += () => other++;
            reed.Guest.BakerFell += () => other++;
            host.ResidentUnavailable += _ => closed++;
            House(170);
            PlayATick();
            // One update has two completed steps. Distance alone says nothing.
            now += 0.5;
            host.Tick(now);
            Assert.AreEqual(OnGround(165), Walker.Feet);
            host.SetBoss(NearBaker(159));
            Assert.AreEqual(ResidentAct.ToRoom, Walker.Act);
            host.SetBoss(NearBaker(159).In(BossPhase.Lost, now));
            BossState fight = NearBaker(165, 1);
            host.SetBoss(fight);
            Assert.AreEqual((ResidentAct.Waiting, Baker, 1), (Walker.Act, Walker.Feet, here));
            host.SetBoss(fight.With(90, 0));
            Play(1);
            Assert.AreEqual((1, 1, 0, 1), (here, there, other, closed));
            byte[] mark = reed.ToGuest.Sent.Last(bytes => bytes[0] == 136);
            Assert.AreEqual((9, (byte)1), (mark.Length, mark.Last()));
            reed.Guest.Hear(mark);
            Assert.AreEqual(1, there);
            Pc late = Connect(3);
            late.Guest.BakerSentHome += () => other++;
            late.Guest.Join();
            Play(2);
            Assert.AreEqual(8, late.ToGuest.Sent.Single(bytes => bytes[0] == 136).Length);
            Assert.AreEqual((Baker, 0), (late.Guest.Residents[BakerKind].Feet, other));
            host.SetBoss(fight.In(BossPhase.Lost, now));
            Play(3);
            Assert.AreEqual(ResidentAct.Housed, Walker.Act);
            Assert.AreEqual((1, 1, 0), (here, there, other));
        }

        [Test]
        public void CrumbReturnSentHomeIsNoArrivalAndAFallIsNoRescue()
        {
            AtTheLamp(LampX, new ResidentState(BakerKind, ResidentAct.ToLamp, OnGround(165)));
            host.ResidentBusy = _ => true;
            Pc reed = Joined(1);
            int sent = 0, falls = 0, greetings = 0;
            reed.Guest.BakerSentHome += () => sent++;
            reed.Guest.BakerFell += () => falls++;
            reed.Guest.BakerWaits += () => greetings++;
            reed.Guest.BakerWoke += _ => greetings++;
            BossState fight = NearBaker(165);
            host.SetBoss(fight);
            Play(0.5);
            Assert.AreEqual((Baker, 1, 0, 0), (reed.Guest.Residents[BakerKind].Feet, sent, falls, greetings));
            host.SetBoss(fight.In(BossPhase.Lost, now));
            host.ResidentFalls(BakerKind);
            host.SetBoss(NearBaker(LampX));
            Play(0.5);
            Assert.AreEqual((ResidentAct.Fallen, 1, 1, 0), (reed.Guest.Residents[BakerKind].Act, sent, falls, greetings));
            harbour.Clock.Passes(WorldClock.DayLasts);
            Play(0.5);
            Assert.AreEqual((ResidentAct.Waiting, 1, 1, 0), (reed.Guest.Residents[BakerKind].Act, sent, falls, greetings));
        }

        [Test]
        public void CrumbReturnSentHomeCanBeTheSameHomeAgain()
        {
            House(170);
            AtTheLamp();
            Pc wick = JoinedHere(1, 171.5f, With());
            Pc reed = Joined(2, 171.5f);
            Assert.AreEqual(ResidentAct.Housed, Walker.Act);
            int here = 0, there = 0, moved = 0;
            wick.Guest.BakerSentHome += () => here++;
            reed.Guest.BakerSentHome += () => there++;
            reed.Guest.BakerMovedIn += () => moved++;
            BossState fight = NearBaker(171);
            for (int i = 1; i <= 2; i++)
            {
                host.SetBoss(fight.In(BossPhase.Fighting, now));
                Play(0.5);
                Assert.AreEqual((i, i, 0), (here, there, moved));
                Assert.AreEqual((ResidentAct.Housed, OnGround(171)), (Walker.Act, Walker.Feet));
                host.SetBoss(fight.In(BossPhase.Lost, now));
            }
        }

        [Test]
        public void CrumbReturnRefusesFalseMarksBeforeChangingTheGuest()
        {
            AtTheLamp();
            Pc reed = Joined(1);
            byte[] state = reed.ToGuest.Sent.Single(bytes => bytes[0] == 136);
            state[3] = 42;
            int heard = 0;
            reed.Guest.BakerSentHome += () => heard++;
            foreach (byte[] tail in new[] { new byte[] { 0 }, new byte[] { 2 }, new byte[] { 255 }, new byte[] { 1, 1 } })
                reed.Guest.Hear(state.Concat(tail).ToArray());
            state[2] = (byte)ResidentAct.Stopped;
            reed.Guest.Hear(state.Append((byte)1).ToArray());
            Assert.AreEqual((Baker, 0), (reed.Guest.Residents[BakerKind].Feet, heard));
        }

        [Test]
        public void CrumbReturnBeforeADelayedShutterCloses()
        {
            OpenTheCrookedHouse();
            Pc reed = Comes(1, 1);
            Comes(2, 10);
            AssertShut(0, false);
            // While a player held this shutter up the baker began a step into the gap.
            var walking = new ResidentState(BakerKind, ResidentAct.ToLamp, At(-1, 0), next: At(0, 0), since: now);
            typeof(WorldResidents).GetMethod("Set", BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(harbour.Residents, new object[] { walking });
            int sent = 0;
            host.ResidentUnavailable += _ =>
            {
                AssertShut(0, false);
                sent++;
            };
            Stand(reed, -6);
            Play(0.1);
            AssertShut(0, true);
            Assert.AreEqual((1, ResidentAct.Waiting), (sent, Walker.Act));
        }
    }
}
