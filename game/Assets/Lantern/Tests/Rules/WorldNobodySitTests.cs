using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
        [Test]
        public void NobodySitCalmAndTiltAreNeverDrawnAndSixIsNoOrder()
        {
            var chooser = new NobodyChooser(n => n - 1, (NobodyMove[])Enum.GetValues(typeof(NobodyMove)));
            for (int i = 0; i < 100; i++)
                Assert.Less((int)chooser.Next(true, new[] { 1 }).Value.Move, 4);
            Pc reed = Chairs();
            host.BossAttacks(NobodyHome.Number, 6, 1, now, house.Stove.X);
            Fight(0.4);
            Assert.IsFalse(reed.Guest.Attacks.ContainsKey(NobodyHome.Number));
        }

        [TestCase(NobodyMove.Cough, 0.9)]
        [TestCase(NobodyMove.Fetch, 0.9)]
        [TestCase(NobodyMove.Slam, 0.4)]
        public void NobodySitInterruptsTheOldOrderAndRefusesItsLateHit(NobodyMove move, double elapsed)
        {
            Pc reed = move == NobodyMove.Fetch ? BeforeFetch() : move == NobodyMove.Cough ? BeforeACough() : ByHisStove();
            int column = move == NobodyMove.Fetch ? 9 : 7;
            Furniture(ItemKind.Chair, column);
            WaitFor(() => reed.Guest.Attacks.ContainsKey(NobodyHome.Number));
            BossAttack first = AttackOn(reed);
            Assert.AreEqual((int)move, first.Move);
            WaitFor(() => now >= first.Begins + elapsed);
            if (move == NobodyMove.Cough)
                Assert.IsNotNull(reed.Guest.Soot);
            host.Hear(1, AsksToSit(reed, column));
            Fight(0.3);
            Assert.AreEqual((int)NobodyMove.Calm, AttackOn(reed).Move);
            Assert.IsNull(reed.Guest.Soot);
            reed.Guest.BeHit(HurtBy.Boss(NobodyHome.Number, first.Number), now, reed.Body);
            reed.Guest.BeHit(HurtBy.Boss(NobodyHome.Number, AttackOn(reed).Number), now, reed.Body);
            Fight(0.5);
            Assert.AreEqual(100, Life(1).Health);
            Assert.IsFalse(IsStoveOpen());
            Assert.IsFalse(Parts.Any(p => p.Kind == (byte)NobodyPart.HenHouse));
            reed.Guest.StepHouse(reed.Body, now, now + Tick, true, true);
            Assert.IsFalse(reed.Guest.IsSitting);
            Sign(NobodyPart.Calm);
            Fight(1.6);
            Assert.IsFalse(IsStoveOpen());
            Assert.IsFalse(Parts.Any(p => p.Kind == (byte)NobodyPart.HenHouse));
        }

        [TestCase(true)]
        [TestCase(false)]
        public void NobodySitStopsTheGustWhereItIsAndRestartsOnlyATippedTurn(bool guarded)
        {
            Pc reed = Furnish(all: false);
            Furniture(ItemKind.Lamp, 8);
            Furniture(ItemKind.Chair, 12);
            BossPart first = Sign(NobodyPart.GlowLight);
            Stand(reed, guarded ? 10 : 14);
            BossAttack order = NextGust(reed);
            WaitFor(() => now >= order.Begins + 1.35);
            var gust = (NobodyGust)NobodyOrders.Strike(order, house);
            float edge = gust.LeftAt((float)(now - order.Begins)) - house.Whole.X;
            Sign(guarded ? NobodyPart.GlowLight : NobodyPart.TippedTurnLight);
            host.Hear(1, AsksToSit(reed, 12));
            Assert.AreEqual(edge, SetLeft(Parts), 0.01);
            Assert.AreEqual(guarded, Sign(NobodyPart.GlowLight).Number == first.Number);
            Fight(0.4);
            Assert.AreEqual(edge, SetLeft(reed.Guest.PartsOf(NobodyHome.Number)), 0.01);
            double began = AttackOn(reed).Begins;
            Body riding = InHouse(3, 2);
            Assert.AreEqual(riding.X, reed.Guest.StepHouse(riding, began + 0.8, began + 0.9, false, true).X);
            Pc late = Connect(2, house.Whole.X + 13);
            Stand(late, 13);
            late.Guest.Join();
            Fight(0.7);
            Assert.AreEqual(edge, SetLeft(late.Guest.PartsOf(NobodyHome.Number)), 0.01);
            Stand(reed, 10);
            BossAttack next = NextGust(reed, order.Number);
            Fight(0.3);
            CollectionAssert.AreEqual(next.Details, AttackOn(late).Details);
            Assert.AreEqual(edge, next.Details[0], 0.01);
            Assert.AreEqual(1, next.Details[1]);
            WaitForTheOpenStove();
            Fight(0.3);
            Assert.AreEqual(16, SetLeft(Parts));
            Assert.AreEqual(16, SetLeft(late.Guest.PartsOf(NobodyHome.Number)));
        }

        [Test]
        public void NobodySitSpendsTheSpotThroughReplacementUntilTheFightEnds()
        {
            Pc reed = Chairs(), wick = pcs.Single(p => p.Player == 2);
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.Sit(At(10, 0), 0, reed.Body)));
            Spot floor = At(10, -1);
            Block was = truth[floor];
            truth[floor] = default;
            objects.LetGo(floor, loose);
            truth[floor] = was;
            Furniture(ItemKind.Chair, 10);
            Fight(2);
            Assert.AreEqual(Refusal.NotYet, Asked(wick, wick.Guest.Sit(At(10, 0), 0, wick.Body)));
            Stand(reed, -6);
            Stand(wick, -6);
            Fight(4);
            Assert.IsEmpty(Parts);
            Stand(reed, 10);
            Fight(0.5);
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.Sit(At(10, 0), 0, reed.Body)));
            Use(Reopened(harbour));
            Assert.IsEmpty(Parts);
            reed = Comes(1, 10);
            Assert.IsTrue(reed.Guest.CanSit(At(10, 0), 0, reed.Body));
        }

        [Test]
        public void NobodySitCannotTurnTheGhostsChairIntoADoorRequest()
        {
            OpenTheCrookedHouse(false);
            Furniture(ItemKind.Door, 9);
            Furniture(ItemKind.Chair, 11);
            Pc reed = Comes(1, 10);
            Comes(2, 13);
            TheDimBegins();
            Fight(0.5);
            host.Hurt(1, 500, HurtFrom.NoArmourHelps);
            Fight(0.3);
            Assert.AreEqual(LifeState.Ghost, Life(1).State);
            Assert.AreEqual(Refusal.TooFast, Asked(reed, reed.Guest.UseDoor(At(9, 0), true, reed.Body)));
            Assert.IsTrue(objects.IsShutDoor(At(9, 0)));
            Assert.AreEqual(Refusal.Changed, Asked(reed, reed.Guest.Sit(At(9, 0), 0, reed.Body)));
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.Sit(At(11, 0), 0, reed.Body)));
        }

        [Test]
        public void NobodySitCannotSpendATippedSeat()
        {
            Pc reed = Furnish(all: false);
            Furniture(ItemKind.Chair, 8);
            Stand(reed, 12);
            BossAttack gust = NextGust(reed);
            WaitFor(() => now - gust.Begins > 1.3);
            Sign(NobodyPart.TippedTurnChair);
            Assert.AreEqual(Refusal.NotYet, Asked(reed, reed.Guest.Sit(At(8, 0), 0, reed.Body)));
            WaitForTheOpenStove();
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.Sit(At(8, 0), 0, reed.Body)));
            Assert.IsFalse(IsStoveOpen());
        }

        [Test]
        public void NobodySitAllFourUseTheirOwnChairOnceAndOnlyOnce()
        {
            OpenTheCrookedHouse(false);
            for (int i = 0; i < 4; i++)
                Furniture(ItemKind.Chair, 8 + i);
            Pc[] all = Enumerable.Range(1, 4).Select(i => Comes(i, 7.5f + i)).ToArray();
            TheDimBegins();
            Fight(0.5);
            for (int i = 0; i < 4; i++)
            {
                Pc pc = all[i];
                Assert.AreEqual(Refusal.None, Asked(pc, pc.Guest.Sit(At(8 + i, 0), 0, pc.Body)));
                Assert.IsTrue(pc.Guest.IsSitting);
                pc.Guest.StepHouse(pc.Body, now, now + Tick, false, true, moves: true);
                Assert.IsFalse(pc.Guest.IsSitting);
                Fight(1.9);
                Assert.AreEqual(i + 1, Parts.Count(p => p.Kind == (byte)NobodyPart.Spent));
            }
            foreach (Pc pc in all)
                CollectionAssert.AreEqual(Parts, pc.Guest.PartsOf(NobodyHome.Number));
        }

        [Test]
        public void NobodySitAnOutsiderHasToJoinTheFightBeforeSitting()
        {
            Pc reed = Chairs();
            Pc outside = Connect(3, house.Whole.X - 6);
            Stand(outside, -6);
            outside.Guest.Join();
            Fight(0.9);
            // Between two Ticks, inside for the first time, not yet in the fight.
            Stand(outside, 10);
            byte[] request = AsksToSit(outside, 10);
            host.Hear(3, request);
            Fight(0.4);
            Assert.AreEqual(Refusal.NotYet, (Refusal)outside.ToGuest.Sent.Last(bytes => bytes[0] == TellsAnswer)[5]);
            Assert.AreEqual(Refusal.None, Asked(outside, outside.Guest.Sit(At(10, 0), 0, outside.Body)));
        }

        [Test]
        public void NobodySitAnOldClaimCannotSpendTheNewFight()
        {
            Pc reed = Chairs();
            byte[] old = AsksToSit(reed, 10);
            host.Hurt(1, 500, HurtFrom.NoArmourHelps);
            host.Hurt(2, 500, HurtFrom.NoArmourHelps);
            Fight(0.3);
            Assert.IsEmpty(Parts);
            Fight(5);
            Stand(reed, 10);
            Fight(0.5);
            Assert.IsTrue(IsFighting);
            Assert.AreEqual(Refusal.Changed, Forged(reed, old));
            Assert.AreEqual(Refusal.None, Forged(reed, old, bytes => BitConverter.GetBytes(Home.Since).CopyTo(bytes, 15)));
        }

        [Test]
        public void NobodySitAFalsePlaceAndASeatBeyondTheRoomAreRefused()
        {
            Pc reed = Chairs();
            Stand(reed, 4);
            Fight(1);
            Assert.AreEqual(Refusal.TooFar, Asked(reed, reed.Guest.Sit(At(13, 0), 0, InHouse(15))));
            Assert.AreEqual(Refusal.TooFar, Asked(reed, reed.Guest.Sit(At(1, 0), 0, reed.Body)));
            Assert.AreEqual(Refusal.Changed, Asked(reed, reed.Guest.Sit(At(5, 0), 0, reed.Body)));
        }

        private Pc Chairs()
        {
            OpenTheCrookedHouse(false);
            host.Rolls = new Rolls(n => 0);
            Furniture(ItemKind.Chair, 10);
            Furniture(ItemKind.Chair, 13);
            Pc reed = Comes(1, 10);
            Comes(2, 14);
            TheDimBegins();
            Fight(0.4);
            return reed;
        }

        private byte[] AsksToSit(Pc pc, int column, byte part = 0)
        {
            Assert.AreEqual(Refusal.None, pc.Guest.Sit(At(column, 0), part, pc.Body));
            byte[] sent = pc.ToHost.Sent.Last();
            Assert.AreEqual(63, sent[0]);
            Assert.AreEqual(Home.Since, BitConverter.ToDouble(sent, 15));
            Assert.AreEqual(part, sent[27]);
            pc.ToHost.Cut();
            return sent;
        }

        [TestCase(true)]
        [TestCase(false)]
        public void NobodySitFirstRequestWinsBothTurnsTogether(bool reedFirst)
        {
            Pc reed = Chairs(), wick = pcs.Single(pc => pc.Player == 2);
            Pc first = reedFirst ? reed : wick, last = reedFirst ? wick : reed;
            byte[] a = AsksToSit(first, 10), b = AsksToSit(last, 10);
            int before = first.ToGuest.Sent.Count;
            host.Hear(first.Player, a);
            host.Hear(last.Player, b);
            host.Hear(first.Player, a);
            Fight(0.4);
            Assert.AreEqual(1, Told(first, TellsAnswer, before));
            Assert.AreEqual(first.Player, Sign(NobodyPart.Calm).Sitter);
            foreach (Pc pc in new[] { first, last })
            {
                BossAttack order = AttackOn(pc);
                Assert.AreEqual(((int)NobodyMove.Calm, first.Player), (order.Move, order.Target));
                CollectionAssert.AreEqual(new float[] { At(10, 0).X, At(10, 0).Y, 0 }, order.Details);
                Assert.IsFalse(pc.Guest.CanSit(At(13, 0), 0, pc.Body));
                CollectionAssert.AreEqual(Parts, pc.Guest.PartsOf(NobodyHome.Number));
            }
            Assert.AreEqual(Refusal.NotYet, Asked(last, last.Guest.Sit(At(13, 0), 0, last.Body)));
            Assert.IsTrue(first.Guest.IsSitting);
            host.Hurt(first.Player, 4, HurtFrom.NoArmourHelps);
            Fight(0.5);
            Assert.IsFalse(first.Guest.IsSitting);
            Assert.AreEqual(first.Player, Sign(NobodyPart.Calm).Sitter);
            Fight(1);
            Assert.AreEqual(first.Player, Sign(NobodyPart.Spent).Sitter);
            Assert.IsFalse(first.Guest.CanSit(At(13, 0), 0, first.Body));
            Assert.IsFalse(last.Guest.CanSit(At(10, 0), 0, last.Body));
            Assert.IsTrue(last.Guest.CanSit(At(13, 0), 0, last.Body));
            Assert.AreEqual(Refusal.NotYet, Asked(last, last.Guest.Sit(At(10, 0), 0, last.Body)));
            Assert.AreEqual(Refusal.NotYet, Asked(first, first.Guest.Sit(At(13, 0), 0, first.Body)));
            Assert.AreEqual(Refusal.None, Asked(last, last.Guest.Sit(At(13, 0), 0, last.Body)));
        }

        [Test]
        public void NobodySitLateArrivalsKnowWhoSatEvenAfterTheyLeave()
        {
            Pc reed = Chairs();
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.Sit(At(10, 0), 0, reed.Body)));
            Leave(reed);
            Pc late = Connect(3, house.Whole.X + 11);
            Stand(late, 11);
            late.Guest.Join();
            Fight(0.6);
            Assert.IsFalse(late.Guest.Attacks.ContainsKey(NobodyHome.Number));
            Assert.AreEqual(1, late.Guest.PartsOf(NobodyHome.Number).Single(part => part.Sitter.HasValue).Sitter);
            Assert.IsFalse(late.Guest.CanSit(At(13, 0), 0, late.Body));
            Fight(1.4);
            Assert.IsTrue(late.Guest.CanSit(At(13, 0), 0, late.Body));
            Pc back = Connect(1, house.Whole.X + 11, new SavedCharacter(reed.Character.Id, "Reed", Bag.ToStartWith()));
            Stand(back, 11);
            back.Guest.Join();
            Fight(0.7);
            Assert.IsFalse(back.Guest.CanSit(At(13, 0), 0, back.Body));
            Assert.AreEqual(Refusal.NotYet, Asked(back, back.Guest.Sit(At(13, 0), 0, back.Body)));
        }

        [Test]
        public void NobodySitRefusesWrongPartStaleFightAndFalsePositionWithoutSpending()
        {
            Pc reed = Chairs();
            byte[] sit = AsksToSit(reed, 10);
            Assert.AreEqual(Refusal.Changed, Forged(reed, sit, bytes => bytes[27] = 99));
            Assert.AreEqual(Refusal.Changed, Forged(reed, sit, bytes => Array.Clear(bytes, 15, 8)));
            Stand(reed, -6);
            Fight(1);
            Assert.AreEqual(Refusal.TooFar, Forged(reed, sit));
            Stand(reed, 10);
            Assert.AreEqual(Refusal.None, Forged(reed, sit));
        }

        [Test]
        public void NobodySitWaitingToWakeDoesNotSpendAChair()
        {
            Pc reed = Chairs(), wick = pcs.Single(pc => pc.Player == 2);
            host.Hurt(1, 500, HurtFrom.NoArmourHelps);
            host.StartAgain(new[] { 1 });
            Fight(0.4);
            Assert.AreEqual(LifeState.Waits, Life(1).State);
            Assert.IsFalse(reed.Guest.CanSit(At(10, 0), 0, reed.Body));
            Assert.AreEqual(Refusal.NotYet, Asked(reed, reed.Guest.Sit(At(10, 0), 0, reed.Body)));
            Assert.AreEqual(Refusal.None, Asked(wick, wick.Guest.Sit(At(10, 0), 0, wick.Body)));
        }

        [Test]
        public void NobodySitClosesAStoveHeldPastItsTime()
        {
            Pc reed = ByHisStove();
            Furniture(ItemKind.Chair, 8);
            WaitForTheOpenStoveAfterASlam(reed);
            ThreadEnd door = OnTheStove;
            Assert.AreEqual(Refusal.None, reed.Guest.Hold(door, reed.Body));
            Fight(1.4);
            Assert.AreEqual(1, host.HoldersOf(door).Count);
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.Sit(At(8, 0), 0, reed.Body)));
            Assert.IsFalse(IsStoveOpen());
            Assert.IsEmpty(host.HoldersOf(door));
            Assert.IsFalse(reed.Guest.Threads.ContainsKey(reed.Player));
        }

        [Test]
        public void NobodySitAGhostCanStillTakeAChair()
        {
            Pc reed = Chairs();
            host.Hurt(1, 500, HurtFrom.NoArmourHelps);
            Fight(0.4);
            Assert.AreEqual(LifeState.Ghost, Life(1).State);
            Assert.IsTrue(reed.Guest.CanSit(At(10, 0), 0, reed.Body));
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.Sit(At(10, 0), 0, reed.Body)));
        }

        [TestCase(true)]
        [TestCase(false)]
        public void NobodySitAtFiveButNoFartherAlsoForTheHostsOwnPlayer(bool own)
        {
            OpenTheCrookedHouse(false);
            Furniture(ItemKind.Chair, 10);
            Pc pc = own ? JoinedHere(1, house.Whole.X + 5.5f, With()) : Comes(1, 5.5f);
            Stand(pc, 5.49f, 0.1f);
            TheDimBegins();
            Fight(0.4);
            pc.Guest.Sit(At(10, 0), 0, pc.Body);
            Fight(0.4);
            Assert.IsFalse(Parts.Any(part => part.Sitter.HasValue));
            Stand(pc, 5.5f, 0.1f);
            pc.Guest.Sit(At(10, 0), 0, pc.Body);
            Fight(0.4);
            Assert.AreEqual(1, Sign(NobodyPart.Calm).Sitter);
            pc.Guest.StandUp();
            Assert.IsFalse(pc.Guest.IsSitting);
            Assert.AreEqual(1, Sign(NobodyPart.Calm).Sitter);
        }
    }
}
