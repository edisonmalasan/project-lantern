using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // #99, slice 2. Both Residents have walked here from their stopped figures.
    public sealed partial class WorldMessagesTests
    {
        private void BothByTheLamp()
        {
            PegWorld(crumb: true);
            Pc one = FreePeg();
            host.Tick(30);
            ReaderAt(one, 215);
            Assert.AreEqual(Refusal.None, one.Guest.Hold(ThreadEnd.OnObject(OnGround(215)), one.Body));
            host.Tick(30.5);
            ReaderAt(one, 150);
            host.Tick(34);
            StillReading(BakerKind, 209);
            StillReading(Carpenter, 211);
        }

        [Test]
        public void ResidentWaitOneRoomPerResidentEvenWithTwoDoors([Values] bool secondRoom)
        {
            BothByTheLamp();
            House(220, isDoorAtBothEnds: true);
            if (secondRoom)
                House(190, toTheRight: false);
            host.Tick(100);
            FirstStep(BakerKind, 100, 209);
            Assert.AreEqual(BakerKind, Card(220).WaitingResident);
            Assert.AreEqual(BakerKind, Card(231).WaitingResident);
            if (secondRoom)
                Assert.AreEqual((ResidentAct.ToRoom, (Spot?)OnGround(190), 100d), (Peg.Act, Peg.Door, Peg.Since));
            else
                StillReading(Carpenter, 211);
            host.Tick(110);
            Assert.AreEqual(BakerKind, Card(220).Resident);
            Assert.AreEqual(BakerKind, Card(231).Resident);
            if (secondRoom)
                Assert.AreEqual(Carpenter, Card(190).Resident);
            else
                StillReading(Carpenter, 211);
        }

        [Test]
        public void ResidentWaitTheRoomPegHasChosenStaysTheirsWhenCrumbWakes()
        {
            PegWorld(crumb: true);
            House(230);
            Pc a = FreePeg();
            host.Tick(26);
            Assert.AreEqual((ResidentAct.ToRoom, (Spot?)OnGround(230)), (Peg.Act, Peg.Door));
            ReaderAt(a, 215);
            a.Guest.Hold(ThreadEnd.OnObject(OnGround(215)), a.Body);
            host.Tick(26.5);
            ReaderAt(a, 150);
            host.Tick(28);
            Assert.AreEqual(Carpenter, Card(230).WaitingResident);
            Assert.AreEqual(ResidentAct.Waiting, Walker.Act);
            host.Tick(36);
            Assert.AreEqual(Carpenter, Card(230).Resident);
            Becomes(OnGround(234, 1), default);
            host.Tick(40);
            Assert.IsFalse(Card(230).IsRoom);
            Assert.AreEqual((ResidentAct.Housed, OnGround(231)), (Peg.Act, Peg.Feet));
            Assert.IsTrue(harbour.Rooms.HomeOf(Carpenter).HasValue);
        }

        [Test]
        public void ResidentWaitTwoReadersHaveIndependentDeadlines()
        {
            BothByTheLamp();
            Pc byCrumb = Reader(2, 207);
            Reader(3, 213);
            House(220);
            House(190, toTheRight: false);
            host.Tick(100);
            StillReading(BakerKind, 209);
            StillReading(Carpenter, 211);
            Assert.AreEqual(BakerKind, Card(220).WaitingResident);
            Assert.AreEqual(Carpenter, Card(190).WaitingResident);
            ReaderAt(byCrumb, 150);
            host.Tick(104);
            FirstStep(BakerKind, 104, 209);
            host.Tick(109.9);
            StillReading(Carpenter, 211);
            host.Tick(110);
            Assert.AreEqual((ResidentAct.ToRoom, (Spot?)OnGround(210), 110d), (Peg.Act, Peg.Next, Peg.Since));
        }

        [Test]
        public void ResidentWaitOnePromiseAtEitherDoorAndTwoDifferentStartTimes()
        {
            BothByTheLamp();
            Reader(2, 207);
            Reader(3, 213);
            House(220, isDoorAtBothEnds: true);
            host.Tick(100);
            Assert.AreEqual(BakerKind, Card(231).WaitingResident);
            StillReading(Carpenter, 211);
            House(190, toTheRight: false);
            host.Tick(104);
            Assert.AreEqual(Carpenter, Card(190).WaitingResident);
            host.Tick(110);
            FirstStep(BakerKind, 110, 209);
            host.Tick(113.9);
            StillReading(Carpenter, 211);
            host.Tick(114);
            Assert.AreEqual((OnGround(190), 114d), (Peg.Door.Value, Peg.Since));
        }

        [Test]
        public void ResidentWaitPegsShopOnlyHoldsPeg()
        {
            BothByTheLamp();
            Pc byPeg = Reader(2, 213);
            // The shop itself is slice 3. Open it through the same counter hook as the shop tests.
            var live = host.Counters;
            host.Counters = kind => kind == Carpenter ? new Body(Peg.Feet.X + 0.5f, Ground + 1, 1, 2) : live(kind);
            byPeg.Guest.OpenShop(Carpenter, byPeg.Body);
            Assert.IsTrue(byPeg.Guest.Counter.IsOpen);
            House(220);
            House(190, toTheRight: false);
            host.Tick(100);
            FirstStep(BakerKind, 100, 209);
            host.Tick(129.9);
            StillReading(Carpenter, 211);
            Assert.AreEqual(ResidentAct.Housed, Walker.Act);
            byPeg.Guest.CloseShop(byPeg.Body);
            host.Tick(130);
            host.Tick(139.9);
            StillReading(Carpenter, 211);
            host.Tick(140);
            Assert.AreEqual((ResidentAct.ToRoom, (Spot?)OnGround(210), 140d), (Peg.Act, Peg.Next, Peg.Since));
        }
    }
}
