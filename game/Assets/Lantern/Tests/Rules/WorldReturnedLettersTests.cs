using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
        private int ThrowLetters(double fly = 0.8)
        {
            int id = Postman();
            Play(0.4);
            Mobs.Set(id, Mobs[id].Doing(MobAct.Strikes, now, 160.5f, Ground + 0.9f));
            Play(fly);
            return id;
        }

        private void BatLetter(Pc pc, int id, int mask = 2, ItemKind weapon = ItemKind.StrayHand)
        {
            Blow blow = Swing(pc, weapon);
            pc.Guest.ReturnLetter(HurtBy.Mob(id, pc.Guest.Mobs[id]), blow, mask, now, pc.Body);
        }

        [Test]
        public void TwoPlayersBatTheSamePostmanLetterOnlyOnce()
        {
            Pc reed = Joined(1, 160.5f, Armed()), wick = Joined(2, 160.5f, Armed());
            Pc third = Joined(3);
            int id = ThrowLetters();
            var heard = new List<LetterTurn>();
            third.Guest.LetterTurned += heard.Add;
            var local = new List<LetterTurn>();
            reed.Guest.PredictLetter += local.Add;
            var answers = new List<LetterTurn>();
            reed.Guest.LetterTurned += answers.Add;
            wick.Guest.LetterTurned += answers.Add;
            BatLetter(reed, id);
            BatLetter(wick, id);
            Assert.AreEqual(LetterAction.Turned, local.Single().Action);
            Assert.IsEmpty(heard);
            Play(0.25);
            Assert.AreEqual((1, LetterAction.Turned), (heard.Single().Shot, heard.Single().Action));
            Assert.AreEqual(1, answers.Count(one => one.Action == LetterAction.Refused));
            Assert.AreEqual(70, Mobs[id].Health, "still on its way back");
            Play(0.5);
            Assert.IsTrue(Mobs.Has(id), "the second swing did not turn it again");
            Assert.AreEqual(35, Mobs[id].Health);
            Assert.AreEqual((3, 3), (Life(1).Light, Life(2).Light));
        }

        [Test]
        public void OneSwingCanSendTwoPostmanLettersBackAndWinTheDrops()
        {
            Pc reed = Joined(1, 160.5f, Armed());
            int id = ThrowLetters();
            BatLetter(reed, id, 3);
            Play(1);
            Assert.IsFalse(Mobs.Has(id));
            Assert.Greater(reed.Character.Bag.CountOf(ItemKind.Stamp), 0);
            Assert.AreEqual(3, Life(1).Light);
        }

        [Test]
        public void APostmanLetterAlreadyTurnedCannotHurtSomebodyLater()
        {
            Pc reed = Joined(1, 160.5f, Armed()), wick = Joined(2);
            int id = ThrowLetters();
            BatLetter(reed, id);
            Play(0.3);
            wick.Guest.BeHit(HurtBy.Letter(id, wick.Guest.Mobs[id], 1), now, wick.Body);
            Play(0.6);
            Assert.AreEqual(100, Life(2).Health);
            Assert.AreEqual(35, Mobs[id].Health);
        }

        [Test]
        public void AHitBeforeThePostmanLetterTurnedStillHurtsWhenItComesLate()
        {
            Pc reed = Joined(1, 160.5f, Armed()), wick = Joined(2);
            int id = ThrowLetters();
            double before = now - 0.01;
            BatLetter(reed, id);
            Play(0.3);
            wick.Guest.BeHit(HurtBy.Letter(id, wick.Guest.Mobs[id], 1), before, wick.Body);
            Play(0.6);
            Assert.AreEqual((66, 35), (Life(2).Health, Mobs[id].Health));
        }

        [TestCase(1, 70)]
        [TestCase(0, 35)]
        public void OnePostmanLetterHasHitAndAnotherCanStillBeBatted(int hit, int left)
        {
            Pc reed = Joined(1, 160.5f, Armed()), wick = Joined(2);
            int id = ThrowLetters(0.65);
            wick.Guest.BeHit(HurtBy.Letter(id, wick.Guest.Mobs[id], hit), now, wick.Body);
            Play(0.16);
            BatLetter(reed, id);
            Play(1);
            Assert.AreEqual((66, left), (Life(2).Health, Mobs[id].Health));
        }

        [Test]
        public void AWallBuiltOnTheWayBackStopsAPostmanLetter()
        {
            Pc reed = Joined(1, 160.5f, Armed());
            int id = ThrowLetters();
            BatLetter(reed, id);
            Play(0.2);
            truth[new Spot(167, Ground)] = new Block(BlockKind.Stone);
            Play(0.8);
            Assert.AreEqual(70, Mobs[id].Health);
        }

        [TestCase(ItemKind.Springbow)]
        [TestCase(ItemKind.PocketCandle)]
        [TestCase(ItemKind.LowNote)]
        [TestCase(ItemKind.WalkingKettle)]
        public void OnlyASwingSendsAPostmanLetterBack(ItemKind weapon)
        {
            Pc reed = Joined(1, 160.5f, Armed(weapon)), friend = Joined(2);
            int id = ThrowLetters();
            var heard = new List<LetterTurn>();
            friend.Guest.LetterTurned += heard.Add;
            BatLetter(reed, id, 2, weapon);
            Play(1);
            bool baton = weapon == ItemKind.WalkingKettle;
            Assert.AreEqual(baton ? LetterAction.Turned : LetterAction.Down, heard.Single().Action);
            Assert.AreEqual(baton ? 35 : 70, Mobs[id].Health);
        }

        [Test]
        public void ARealSwingCannotBatAPostmanLetterStillFarAway()
        {
            Pc reed = Joined(1, 160.5f, Armed());
            int id = ThrowLetters(0.25);
            var heard = new List<LetterTurn>();
            reed.Guest.LetterTurned += heard.Add;
            BatLetter(reed, id);
            Play(0.55);
            Assert.AreEqual(LetterAction.Refused, heard.Single().Action);
            BatLetter(reed, id);
            Play(0.9);
            Assert.AreEqual(35, Mobs[id].Health);
        }

        [Test]
        public void PostmanHelpNeedsAReadySwingAndGivesWayToALetterOnTheGround()
        {
            bool Shows(Weapon ready, bool warning = true, bool incoming = false, bool back = false,
                bool withinReach = false, LifeState state = LifeState.Stands) =>
                LostPostman.ShowBatHelp(ready, state, warning, incoming, back, withinReach);
            Assert.IsTrue(Shows(Weapon.StrayHand));
            Assert.IsTrue(Shows(Weapon.WalkingKettle, false, true));
            Assert.IsFalse(Shows(Weapon.StrayHand, false));
            Assert.IsFalse(Shows(Weapon.StrayHand, state: LifeState.Ghost));
            Assert.IsFalse(Shows(Weapon.Springbow));
            Assert.IsFalse(Shows(null));
            Assert.IsFalse(Shows(Weapon.StrayHand, back: true));
            Assert.IsFalse(Shows(Weapon.StrayHand, withinReach: true));
        }

        [Test]
        public void ThePostmansBatRequestIsWholeOrNothing()
        {
            Pc reed = Joined(1, 160.5f, Armed()), wick = Joined(2);
            int id = ThrowLetters();
            Blow blow = Swing(reed);
            Play(0.15);
            reed.Guest.ReturnLetter(HurtBy.Mob(id, reed.Guest.Mobs[id]), blow, 2, blow.Time, reed.Body);
            byte[] good = reed.ToHost.Sent.Last();
            Assert.AreEqual(48, BitConverter.ToUInt16(reed.ToHost.Sent.First(), 1));
            Assert.AreEqual(61, good[0]);
            reed.ToHost.Cut();
            for (int n = 0; n < good.Length; n++)
                host.Hear(1, good.Take(n).ToArray());
            host.Hear(1, good.Append((byte)0).ToArray());
            byte[] bad = (byte[])good.Clone();
            bad[15 + 4 + 8 + 4] = 10;
            host.Hear(1, bad);
            Assert.IsFalse(wick.ToGuest.Sent.Any(message => message[0] == 142));
            host.Hear(1, good);
            host.Hear(1, good);
            Play(1);
            Assert.AreEqual(1, wick.ToGuest.Sent.Count(message => message[0] == 142));
            Assert.AreEqual(35, Mobs[id].Health);
        }

        [Test]
        public void ThePostmanFanGivesTheBitsOfTheLettersCleared()
        {
            var it = new MobState(MobKind.LostPostman, 150, Ground + 5, true);
            var fan = LostPostman.Letters(it.Doing(MobAct.Strikes, now, 160, it.Y));
            fan.TakeOut(1);
            Assert.AreEqual(2, fan.Clear(it.Room, out int mask));
            Assert.AreEqual(5, mask);
            Assert.AreEqual(0, fan.Clear(it.Room, out mask));
            Assert.AreEqual(0, mask);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void ThePorchLightAndTheBatCannotBothTakeAPostmanLetter(bool stopFirst)
        {
            (Pc reed, Pc friend, Pc _) = Circled(2);
            int id = ThrowLetters(0.65);
            HurtBy by = HurtBy.Mob(id, friend.Guest.Mobs[id]);
            if (stopFirst)
                friend.Guest.StopShot(by, 1, now, friend.Body);
            else
                BatLetter(reed, id);
            Play(0.16);
            if (stopFirst)
                BatLetter(reed, id);
            else
                friend.Guest.StopShot(by, 1, now, friend.Body);
            Play(1);
            Assert.AreEqual(stopFirst ? 1 : 2, friend.Guest.StopsLeft(now));
            Assert.AreEqual(stopFirst ? 70 : 35, Mobs[id].Health);
        }

        [TestCase("broken")]
        [TestCase("refused")]
        [TestCase("over")]
        [TestCase("missing")]
        public void ThePostmanLetterNeedsASwingThatStillHits(string why)
        {
            Pc reed = Joined(1, 160.5f, Armed());
            int id = ThrowLetters(0.7);
            Blow blow = Swing(reed, why == "refused" ? ItemKind.Doorknocker : ItemKind.StrayHand);
            if (why == "broken")
                reed.Guest.BreakOff(blow.Use, reed.Body);
            if (why == "over")
                Play(0.2);
            if (why == "missing")
                blow = new Blow(1, 999, ItemKind.StrayHand, ItemKind.StrayHand, 160, Ground, 1, 0, now);
            reed.Guest.ReturnLetter(HurtBy.Mob(id, reed.Guest.Mobs[id]), blow, 2, now, reed.Body);
            Play(1);
            Assert.AreEqual(70, Mobs[id].Health);
        }

        [Test]
        public void AReturnedPostmanLetterFollowsHimToWhereHeIsAndNoFurther()
        {
            Pc reed = Joined(1, 160.5f, Armed());
            int id = ThrowLetters();
            BatLetter(reed, id);
            Play(0.2);
            Mobs.Set(id, Mobs[id].At(178, Ground + 0.9f, true));
            Play(0.45);
            Assert.AreEqual(70, Mobs[id].Health);
            Play(0.5);
            Assert.AreEqual(35, Mobs[id].Health);
            id = ThrowLetters();
            BatLetter(reed, id);
            Play(0.2);
            host.MobTakenAway(id);
            Play(0.7);
            Assert.AreEqual(0, reed.Character.Bag.CountOf(ItemKind.Stamp));
        }

        [Test]
        public void AJoinerHearsWhichPostmanLettersWereAlreadyTaken()
        {
            Pc reed = Joined(1, 160.5f, Armed()), wick = Joined(2);
            int id = ThrowLetters(0.7);
            MobState first = reed.Guest.Mobs[id];
            wick.Guest.BeHit(HurtBy.Letter(id, first, 0), now, wick.Body);
            BatLetter(reed, id);
            Play(0.14);
            Pc third = Connect(3);
            var heard = new List<LetterTurn>();
            var removed = new List<(HurtBy, int)>();
            third.Guest.LetterTurned += heard.Add;
            third.Guest.ShotStopped += (by, shot) => removed.Add((by, shot));
            third.Guest.Join();
            Play(0.4);
            HurtBy by = HurtBy.Mob(id, first);
            LetterTurn turn = heard.Single();
            Assert.AreEqual((by, 1, reed.Player, LetterAction.Turned), (turn.Throw, turn.Shot, turn.Player, turn.Action));
            Assert.AreEqual((by, 0), removed.Single());
        }

        [Test]
        public void AnOlderPostmanHitCanArriveAfterClosureAndTheNextThrow()
        {
            Pc reed = Joined(1, 160.5f, Armed()), wick = Joined(2), third = Joined(3);
            int id = ThrowLetters();
            HurtBy old = HurtBy.Letter(id, wick.Guest.Mobs[id], 1);
            double before = now;
            BatLetter(reed, id);
            Play(1.45);
            Mobs.Set(id, Mobs[id].Doing(MobAct.Strikes, now, 160.5f, Ground + 0.9f));
            Play(0.3);
            wick.Guest.BeHit(old, before, wick.Body);
            third.Guest.BeHit(old, before + 0.2, third.Body);
            Play(0.5);
            Assert.AreEqual((66, 100), (Life(2).Health, Life(3).Health));
            BatLetter(reed, id);
            Play(1);
            Assert.IsFalse(Mobs.Has(id), "the new throw has a middle letter of its own");
        }

        [Test]
        public void TheLowestPostmanLetterStillFreeWinsEvenWhenTheFanFacesRight()
        {
            Pc reed = Joined(1, 153.5f, Armed());
            int id = Mobs.Add(new MobState(MobKind.LostPostman, 150.5f, Ground + 0.9f, true));
            Play(0.4);
            var laid = new List<int>();
            host.LetterLaid += (by, shot, x, y) => laid.Add(shot);
            Mobs.Set(id, Mobs[id].Doing(MobAct.Strikes, now, reed.Body.X, Ground + 0.9f));
            Play(0.38);
            BatLetter(reed, id, 1); // Within reach, but it has already met the ground.
            Play(1.4);
            Assert.AreEqual(0, laid.Single());
            Assert.AreEqual(70, Mobs[id].Health);
        }

        [Test]
        public void APostmanThrowAgainstAWallClosesHalfASecondAfterContact()
        {
            Joined(1);
            for (int y = Ground; y <= Ground + 3; y++)
                truth[new Spot(168, y)] = new Block(BlockKind.Stone);
            var laid = new List<float>();
            host.LetterLaid += (by, shot, x, y) => laid.Add(x);
            ThrowLetters(0.57);
            Assert.IsEmpty(laid);
            Play(0.1);
            Assert.AreEqual(169.2f, laid.Single(), 0.002f);
        }

        [Test]
        public void APostmanLetterTakenDownCannotBeTurnedOrHitAPlayer()
        {
            Pc reed = Joined(1, 160.5f, Armed(ItemKind.Springbow)), wick = Joined(2, 160.5f, Armed());
            int id = ThrowLetters(0.78);
            BatLetter(reed, id, 2, ItemKind.Springbow);
            Play(0.16);
            BatLetter(wick, id);
            wick.Guest.BeHit(HurtBy.Letter(id, wick.Guest.Mobs[id], 1), now, wick.Body);
            Play(1);
            Assert.AreEqual((70, 100), (Mobs[id].Health, Life(2).Health));
        }

        [Test]
        public void AnEmptyPorchLightCannotClaimAPostmanLetter()
        {
            Pc reed = Joined(1, 160.5f, Armed());
            int id = ThrowLetters(0.65);
            // Replay a well-formed stop from a friend with no swarm on the Host.
            HurtBy by = HurtBy.Mob(id, reed.Guest.Mobs[id]);
            var stops = new List<int>();
            host.ShotStopped += (what, shot) => stops.Add(shot);
            reed.Guest.BeHit(by, now, reed.Body);
            var stop = reed.ToHost.Sent.Last().Take(15 + 14 + 1).ToArray();
            reed.ToHost.Cut();
            stop[0] = 45;
            stop[stop.Length - 1] = 1;
            host.Hear(1, stop);
            Assert.IsEmpty(stops);
            Play(0.15);
            BatLetter(reed, id);
            Play(1);
            Assert.AreEqual(35, Mobs[id].Health);
        }

        [TestCase(2.8, 66)]
        [TestCase(3.1, 100)]
        public void APostmanLetterKeepsItsFullHitWindowWhenHeWalksAway(double delay, int health)
        {
            Pc reed = Joined(1);
            int id = ThrowLetters(0.2);
            HurtBy hit = HurtBy.Letter(id, reed.Guest.Mobs[id], 1);
            Mobs.Set(id, Mobs[id].Doing(MobAct.Goes, now));
            Play(0.7);
            double touched = now;
            Play(delay);
            reed.Guest.BeHit(hit, touched, reed.Body);
            Play(0.3);
            Assert.AreEqual(health, Life(1).Health);
        }

        [Test]
        public void APostmanLetterCannotBeBattedAfterItsFlightEvenWithClockSlack()
        {
            Pc reed = JoinedHere(1, 160.5f, Armed());
            int id = ThrowLetters(1.04);
            Blow blow = Swing(reed);
            double after = Mobs[id].Since + 1.12;
            reed.Guest.ReturnLetter(HurtBy.Mob(id, reed.Guest.Mobs[id]), blow, 2, after, reed.Body);
            Play(1);
            Assert.AreEqual(70, Mobs[id].Health);
        }

        [Test]
        public void APostmanLetterTravelsTwentyBlocksASecondBackToHim()
        {
            Pc reed = JoinedHere(1, 160.5f, Armed());
            int id = ThrowLetters();
            double began = now;
            BatLetter(reed, id);
            double flight = (began - Mobs[id].Since) * 11 / 20;
            Play(flight - 0.03);
            Assert.AreEqual(70, Mobs[id].Health);
            Play(0.06);
            Assert.AreEqual(35, Mobs[id].Health);
        }

        [Test]
        public void AHitAfterThePostmanThrowClosedCannotTakeTheLetterOnTheGround()
        {
            Pc reed = Joined(1);
            int id = ThrowLetters();
            Play(1);
            reed.Guest.BeHit(HurtBy.Letter(id, reed.Guest.Mobs[id], 1), now, reed.Body);
            Play(0.2);
            Assert.AreEqual(100, Life(1).Health);
        }

        [Test]
        public void TheLowestFreePostmanLetterIsLaidOnceAndNoLateSwingCanTurnAnother()
        {
            Pc reed = Joined(1, 160.5f, Armed());
            var laid = new List<int>();
            host.LetterLaid += (by, shot, x, y) => laid.Add(shot);
            int id = ThrowLetters();
            Blow blow = Swing(reed);
            double touched = now;
            Play(0.75);
            Assert.IsEmpty(laid);
            Play(0.15);
            Assert.AreEqual(2, laid.Single());
            reed.Guest.ReturnLetter(HurtBy.Mob(id, reed.Guest.Mobs[id]), blow, 2, touched, reed.Body);
            Play(0.9);
            Assert.AreEqual(70, Mobs[id].Health);
            Assert.AreEqual(1, laid.Count);
        }
    }
}
