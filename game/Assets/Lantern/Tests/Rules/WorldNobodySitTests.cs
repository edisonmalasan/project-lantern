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
