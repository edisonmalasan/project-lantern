using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // The conversation with Crumb: docs/sandbox/ticket-ask-crumb.md, sections 7 and 9, slice 5 (#100).
    public sealed partial class WorldMessagesTests
    {
        private const byte TellsHurt = 106, TellsResident = 136;

        // What the Host says of the line. It says it again only when it changes, so this one stays.
        private static void NowTells(Pc pc, AdviceLine line, params Rumour[] rumours) =>
            pc.Guest.Hear(new[] { TellsAdvice, (byte)line, (byte)rumours.Length }.Concat(rumours.Select(one => (byte)one)).ToArray());

        private void HushWins(int times)
        {
            if (host.BossNow(Hush.Number) == null)
                host.SetBoss(Hanging);
            for (int i = 0; i < times; i++)
                host.BossLost(Hush.Number, new BossLoss(3, 0.5f, 1, 4, 2, 1));
            Play(0.3);
        }

        private Pc BesideCrumb()
        {
            AtTheLamp();
            return JoinedHere(1, CrumbAt, With());
        }

        private static CrumbTalk OpensTalk(Pc pc)
        {
            Assert.IsTrue(pc.Guest.CrumbTalk.Open(pc.Body), $"player {pc.Player}");
            Assert.IsTrue(pc.Guest.CrumbTalk.IsOpen);
            return pc.Guest.CrumbTalk;
        }

        private static string Ring(CrumbTalk talk) => $"{talk.Heard.Says} {talk.Number}/{talk.Count}";

        private static string Asks(CrumbTalk talk)
        {
            Assert.IsTrue(talk.Ask());
            return Ring(talk);
        }

        private bool IsStillOpen(Pc pc)
        {
            pc.Guest.CrumbTalk.Step(pc.Body, now);
            return pc.Guest.CrumbTalk.IsOpen;
        }

        // The last message of this kind to them, as a copy.
        private static byte[] LastTold(Pc pc, byte kind) => (byte[])pc.ToGuest.Sent.Last(bytes => bytes[0] == kind).Clone();

        // ---- The order

        [TestCase(AdviceLine.Room, false, 0, "Nothing 0/2, Hint 1/2, Plain 2/2, Hint 1/2, Plain 2/2, Hint 1/2")]
        [TestCase(AdviceLine.Forge, false, 0, "Nothing 0/2, Hint 1/2, Plain 2/2, Hint 1/2, Plain 2/2, Hint 1/2")]
        [TestCase(AdviceLine.OldHush, true, 2, "Nothing 0/3, Hint 1/3, Plain 2/3, Rumour 3/3, Hint 1/3, Plain 2/3")]
        [TestCase(AdviceLine.OldHush, true, 3, "Nothing 0/4, Hint 1/4, Plain 2/4, Help 3/4, Rumour 4/4, Hint 1/4")]
        [TestCase(AdviceLine.OldHush, false, 4, "Nothing 0/3, Hint 1/3, Plain 2/3, Help 3/3, Hint 1/3, Plain 2/3")]
        [TestCase(AdviceLine.RingingWood, false, 3, "Nothing 0/2, Hint 1/2, Plain 2/2, Hint 1/2, Plain 2/2, Hint 1/2")]
        [TestCase(AdviceLine.AllTold, true, 0, "Nothing 0/3, Hint 1/3, Plain 2/3, Rumour 3/3, Hint 1/3, Plain 2/3")]
        [TestCase(AdviceLine.CaveUnderSnow, true, 0, "Nothing 0/3, Hint 1/3, Plain 2/3, Rumour 3/3, Hint 1/3, Plain 2/3")]
        [TestCase(AdviceLine.CaveUnderSand, true, 0, "Nothing 0/3, Hint 1/3, Plain 2/3, Rumour 3/3, Hint 1/3, Plain 2/3")]
        public void TalkGivesTheAnswersInTheirOrder(AdviceLine line, bool isRumoured, int lost, string answers)
        {
            Pc wick = BesideCrumb();
            HushWins(lost);
            NowTells(wick, line, isRumoured ? OfUncle : None);
            CrumbTalk talk = OpensTalk(wick);
            var heard = new List<string> { Ring(talk) };
            for (int i = 0; i < 5; i++)
            {
                heard.Add(Asks(talk));
                Assert.AreEqual(line, talk.Heard.Line);
                Assert.AreEqual(talk.Heard.Says == CrumbSays.Rumour ? Rumour.GreatUncleGulp : 0, talk.Heard.Rumour);
            }
            Assert.AreEqual(answers, string.Join(", ", heard));
        }

        [Test]
        public void TalkBeginsWithTheHintEachTime()
        {
            Pc wick = BesideCrumb();
            NowTells(wick, AdviceLine.Room);
            CrumbTalk talk = OpensTalk(wick);
            Assert.AreEqual("Hint 1/2", Asks(talk));
            talk.Close();
            Assert.IsFalse(talk.IsOpen);
            Assert.AreEqual("Nothing 0/2", Ring(OpensTalk(wick)));
            Assert.AreEqual("Hint 1/2", Asks(talk));
        }

        [Test]
        public void TalkAnswersNobodyWhoHasNotOpenedIt()
        {
            Pc wick = BesideCrumb();
            CrumbTalk talk = wick.Guest.CrumbTalk;
            Assert.IsFalse(talk.Ask());
            Assert.AreEqual("Nothing 0/2", Ring(talk));
            OpensTalk(wick);
            Asks(talk);
            Assert.IsFalse(talk.Open(wick.Body), "it is open already");
            Assert.AreEqual("Hint 1/2", Ring(talk));
            talk.Close();
            Assert.IsFalse(talk.Ask());
        }

        [Test]
        public void TalkIsEachPlayersOwn()
        {
            Pc wick = BesideCrumb(), reed = Joined(2, CrumbAt);
            CrumbTalk a = OpensTalk(wick), b = OpensTalk(reed);
            Asks(a);
            Assert.AreEqual("Plain 2/2", Asks(a));
            Assert.AreEqual("Hint 1/2", Asks(b));
            Assert.AreEqual("Plain 2/2", Ring(a));
        }

        [Test]
        public void TalkGoesOnWithTheNewLineWhenCrumbHasMovedIn()
        {
            Pc wick = BesideCrumb();
            CrumbTalk talk = OpensTalk(wick);
            Asks(talk);
            Assert.AreEqual(AdviceLine.Room, talk.Heard.Line);
            House(170);
            for (double end = now + 20; Walker.Act != ResidentAct.Housed && now < end;)
            {
                PlayATick();
                Goes(wick, Walker.FeetAt(now).X);
                Assert.IsTrue(IsStillOpen(wick), "they walk beside Crumb");
            }
            Assert.AreEqual(ResidentAct.Housed, Walker.Act);
            Play(1.1);
            Assert.AreEqual("Hint 1/2", Ring(talk), "until they ask");
            Assert.AreEqual(AdviceLine.Room, talk.Heard.Line);
            Assert.AreEqual("Hint 1/2", Asks(talk));
            Assert.AreEqual(AdviceLine.Forge, talk.Heard.Line);
        }

        [Test]
        public void TalkBeginsAnewWhenTheLineChanges()
        {
            Pc wick = BesideCrumb();
            NowTells(wick, AdviceLine.Forge, OfUncle);
            CrumbTalk talk = OpensTalk(wick);
            Asks(talk);
            Assert.AreEqual("Plain 2/3", Asks(talk));
            NowTells(wick, AdviceLine.OldHush);
            Assert.AreEqual(("Plain 2/3", AdviceLine.Forge), (Ring(talk), talk.Heard.Line));
            Assert.AreEqual(("Hint 1/2", AdviceLine.OldHush), (Asks(talk), talk.Heard.Line));
        }

        [Test]
        public void TalkPassesOverARumourThatEndsAndCountsAnewOnlyWhenAsked()
        {
            Pc wick = BesideCrumb();
            NowTells(wick, AdviceLine.OldHush, OfUncle);
            CrumbTalk talk = OpensTalk(wick);
            Asks(talk);
            Assert.AreEqual("Plain 2/3", Asks(talk));
            NowTells(wick, AdviceLine.OldHush);
            Assert.AreEqual("Plain 2/3", Ring(talk), "while they read");
            Assert.AreEqual("Hint 1/2", Asks(talk));
        }

        [Test]
        public void TalkTellsTheRumoursOneAfterTheOther()
        {
            Pc wick = BesideCrumb();
            NowTells(wick, AdviceLine.OldHush, Rumour.GreatUncleGulp, Rumour.NobodyHome);
            CrumbTalk talk = OpensTalk(wick);
            var told = new List<Rumour>();
            for (int i = 0; i < 5; i++)
            {
                Assert.IsTrue(talk.Ask());
                told.Add(talk.Heard.Rumour);
            }
            CollectionAssert.AreEqual(new[] { default, default, Rumour.GreatUncleGulp, Rumour.NobodyHome, default }, told);
        }

        [Test]
        public void TalkGoesOnToARumourThatOpens()
        {
            Pc wick = BesideCrumb();
            NowTells(wick, AdviceLine.Room);
            CrumbTalk talk = OpensTalk(wick);
            Assert.AreEqual("Hint 1/2", Asks(talk));
            NowTells(wick, AdviceLine.Room, OfUncle);
            Assert.AreEqual("Hint 1/2", Ring(talk), "while they read");
            Assert.AreEqual("Plain 2/3", Asks(talk));
            Assert.AreEqual("Rumour 3/3", Asks(talk));
        }

        [Test]
        public void TalkCountsWhatThereIsNowBeforeTheFirstQuestion()
        {
            Pc wick = BesideCrumb();
            NowTells(wick, AdviceLine.Room);
            CrumbTalk talk = OpensTalk(wick);
            Assert.AreEqual("Nothing 0/2", Ring(talk));
            NowTells(wick, AdviceLine.Room, OfUncle);
            Assert.AreEqual("Nothing 0/3", Ring(talk));
        }

        // ---- The help

        [Test]
        public void TalkDoesNotGoBackToTheHelpFromTheRumour()
        {
            Pc wick = BesideCrumb();
            HushWins(2);
            NowTells(wick, AdviceLine.OldHush, OfUncle);
            CrumbTalk talk = OpensTalk(wick);
            Asks(talk);
            Asks(talk);
            Assert.AreEqual("Rumour 3/3", Asks(talk));
            HushWins(1);
            Assert.AreEqual("Rumour 3/3", Ring(talk));
            Assert.AreEqual("Hint 1/4", Asks(talk));
        }

        [Test]
        public void TalkHelpsOnlyAfterThreeFightsThatThisPcHeardOf()
        {
            Pc wick = BesideCrumb();
            HushWins(3);
            Pc reed = Joined(2, CrumbAt);
            foreach (Pc pc in pcs)
                NowTells(pc, AdviceLine.OldHush);
            Assert.AreEqual((3, 2), (OpensTalk(wick).Count, OpensTalk(reed).Count));
            HushWins(2);
            Assert.AreEqual(2, reed.Guest.CrumbTalk.Count);
            HushWins(1);
            Assert.AreEqual((3, 3), (wick.Guest.CrumbTalk.Count, reed.Guest.CrumbTalk.Count));
        }

        [Test]
        public void TalkDoesNotHelpForFightsWithAnotherBoss()
        {
            Pc wick = BesideCrumb();
            NowTells(wick, AdviceLine.OldHush);
            host.SetBoss(NearBaker(20).In(BossPhase.Waiting, now));
            for (int i = 0; i < 3; i++)
                host.BossLost(17, new BossLoss(3, 0.5f, 1, 4, 2, 1));
            Assert.AreEqual(2, OpensTalk(wick).Count);
        }

        // ---- Beginning

        // Crumb's middle is one over their feet.
        [TestCase(3f, 0f, true)]
        [TestCase(-3f, 0f, true)]
        [TestCase(3.1f, 0f, false)]
        [TestCase(-3.1f, 0f, false)]
        [TestCase(0f, 3f, true)]
        [TestCase(0f, 3.1f, false)]
        [TestCase(2.5f, 2.5f, false)]
        public void TalkBeginsWithinThreeBlocks(float x, float y, bool may)
        {
            Pc wick = BesideCrumb();
            wick.Body = new Body(CrumbAt + x, Ground + 1 + y, 0.8f, 0.8f);
            Assert.AreEqual(may, wick.Guest.CrumbTalk.MayOpen(wick.Body));
            Assert.AreEqual(may, wick.Guest.CrumbTalk.Open(wick.Body));
            Assert.AreEqual(may, wick.Guest.CrumbTalk.IsOpen);
            Assert.IsFalse(wick.Guest.CrumbTalk.MayOpen(wick.Body), "no help line while it is open");
        }

        [Test]
        public void TalkBeginsForNobodyWhoHeals()
        {
            AtTheLamp();
            Pc reed = Joined(1, CrumbAt);
            host.Hurt(1, 50, HurtFrom.NoArmourHelps);
            Play(1);
            Assert.IsTrue(reed.Guest.CrumbTalk.MayOpen(reed.Body), "a hit before does not matter");
            reed.Guest.Heal(reed.Body);
            Play(0.4);
            Assert.IsNotNull(reed.Guest.Lives[1].HealsAt);
            Assert.IsFalse(reed.Guest.CrumbTalk.MayOpen(reed.Body));
            Play(1);
            Assert.IsTrue(reed.Guest.CrumbTalk.MayOpen(reed.Body));
        }

        [Test]
        public void TalkBeginsForNoGhost()
        {
            Pc wick = BesideCrumb();
            Joined(2, 150.5f);
            host.Hurt(1, 100, HurtFrom.NoArmourHelps);
            Assert.AreEqual(LifeState.Ghost, wick.Guest.Lives[1].State);
            Assert.IsFalse(wick.Guest.CrumbTalk.MayOpen(wick.Body));
        }

        [Test]
        public void TalkBeginsWithNobodyWhoIsNotInOrWhereThereIsNoCrumb()
        {
            Pc wick = JoinedHere(1, CrumbAt, With());
            Assert.IsFalse(wick.Guest.CrumbTalk.MayOpen(wick.Body));
            AtTheLamp();
            pcs.Clear();
            Pc early = Connect(2, CrumbAt);
            Assert.IsFalse(early.Guest.CrumbTalk.MayOpen(early.Body));
            Assert.AreEqual(0, early.Guest.CrumbTalk.Count);
        }

        [Test]
        public void TalkBeginsWithNoCrumbWhoSleeps()
        {
            StoppedBaker();
            Pc wick = JoinedHere(1, CrumbAt, With());
            Assert.AreEqual(ResidentAct.Stopped, wick.Guest.Residents[BakerKind].Act);
            Assert.IsFalse(wick.Guest.CrumbTalk.MayOpen(wick.Body));
        }

        [Test]
        public void TalkBeginsWithNoCrumbWhoWalks()
        {
            Pc wick = BesideCrumb();
            Assert.IsTrue(wick.Guest.CrumbTalk.MayOpen(wick.Body));
            House(170);
            for (double end = now + 20; !wick.Guest.Residents[BakerKind].Next.HasValue && now < end;)
                PlayATick();
            Assert.IsTrue(wick.Guest.Residents[BakerKind].Next.HasValue);
            Assert.IsFalse(wick.Guest.CrumbTalk.MayOpen(wick.Body));
            for (double end = now + 20; wick.Guest.Residents[BakerKind].Act != ResidentAct.Housed && now < end;)
                PlayATick();
            Goes(wick, 171.5f);
            Assert.AreEqual(ResidentAct.Housed, wick.Guest.Residents[BakerKind].Act);
            Assert.IsTrue(wick.Guest.CrumbTalk.MayOpen(wick.Body), "at home");
        }

        [Test]
        public void TalkBeginsWithNoCrumbWhoHasFallen()
        {
            Pc wick = BesideCrumb();
            host.ResidentFalls(BakerKind);
            Assert.IsFalse(wick.Guest.CrumbTalk.MayOpen(wick.Body));
        }

        [TestCase(ResidentAct.ReturnPending)]
        [TestCase(ResidentAct.RestorePending)]
        public void TalkBeginsWithNoCrumbWhoIsStillToComeBack(ResidentAct act)
        {
            AtTheLamp();
            Pc reed = Joined(1, CrumbAt);
            byte[] told = LastTold(reed, TellsResident);
            told[2] = (byte)act;
            reed.Guest.Hear(told);
            Assert.AreEqual(act, reed.Guest.Residents[BakerKind].Act);
            Assert.IsFalse(reed.Guest.CrumbTalk.MayOpen(reed.Body));
        }

        // ---- Ending

        [TestCase(5f, 0f, true)]
        [TestCase(5.1f, 0f, false)]
        [TestCase(-5.1f, 0f, false)]
        [TestCase(0f, 5f, true)]
        [TestCase(0f, 5.1f, false)]
        public void TalkEndsBeyondFiveBlocks(float x, float y, bool isOpen)
        {
            Pc wick = BesideCrumb();
            Asks(OpensTalk(wick));
            wick.Body = new Body(CrumbAt + x, Ground + 1 + y, 0.8f, 0.8f);
            Assert.AreEqual(isOpen, IsStillOpen(wick));
            Assert.AreEqual(isOpen ? "Hint 1/2" : "Nothing 0/2", Ring(wick.Guest.CrumbTalk));
        }

        [Test]
        public void TalkEndsForWhoeverIsHitAndForNobodyElse()
        {
            AtTheLamp();
            Pc wick = JoinedHere(1, CrumbAt, With()), reed = Joined(2, CrumbAt);
            OpensTalk(wick);
            OpensTalk(reed);
            host.Hurt(2, 5, HurtFrom.NoArmourHelps);
            Play(0.3);
            Assert.AreEqual((true, false), (wick.Guest.CrumbTalk.IsOpen, reed.Guest.CrumbTalk.IsOpen));
            Assert.AreEqual(LifeState.Stands, reed.Guest.Lives[2].State);
            byte[] hurt = LastTold(reed, TellsHurt);
            BitConverter.GetBytes(0).CopyTo(hurt, hurt.Length - 4);
            OpensTalk(reed);
            reed.Guest.Hear(hurt);
            Assert.IsTrue(IsStillOpen(reed), "a hit that took nothing");
        }

        [Test]
        public void TalkEndsForWhoeverFalls()
        {
            AtTheLamp();
            JoinedHere(1, 150.5f, With());
            Pc reed = Joined(2, CrumbAt);
            OpensTalk(reed);
            host.Hurt(2, 100, HurtFrom.NoArmourHelps);
            // Only how they are, before they hear of any hit.
            byte[] life = reed.ToGuest.Sent.Last(bytes => bytes[0] == TellsLife && BitConverter.ToInt32(bytes, 1) == 2);
            Assert.IsTrue(IsStillOpen(reed), "it is still on its way");
            reed.Guest.Hear(life);
            Assert.AreEqual(LifeState.Ghost, reed.Guest.Lives[2].State);
            Assert.IsFalse(IsStillOpen(reed));
        }

        [Test]
        public void TalkEndsForEverybodyWhenCrumbFallsAndBeginsAnewAfterTheNextBright()
        {
            Pc wick = BesideCrumb(), reed = Joined(2, CrumbAt);
            CrumbTalk a = OpensTalk(wick), b = OpensTalk(reed);
            Asks(a);
            Assert.AreEqual("Plain 2/2", Asks(a));
            Asks(b);
            Assert.IsTrue(host.ResidentFalls(BakerKind));
            Play(0.3);
            Assert.AreEqual((false, false), (a.IsOpen, b.IsOpen));
            harbour.Clock.Passes(WorldClock.DayLasts);
            Play(0.5);
            Assert.AreEqual(ResidentAct.Waiting, wick.Guest.Residents[BakerKind].Act);
            Assert.AreEqual("Hint 1/2", Asks(OpensTalk(wick)));
        }

        [Test]
        public void TalkEndsForEverybodyWhenABossSendsCrumbHome()
        {
            Pc wick = BesideCrumb(), reed = Joined(2, CrumbAt);
            CrumbTalk a = OpensTalk(wick), b = OpensTalk(reed);
            BossState fight = NearBaker(LampX);
            host.SetBoss(fight);
            Assert.AreEqual(Baker, Walker.Feet, "not even a step away");
            Play(0.3);
            Assert.AreEqual((false, false), (a.IsOpen, b.IsOpen));
            Pc late = Joined(3, CrumbAt);
            Assert.IsTrue(late.Guest.CrumbTalk.MayOpen(late.Body), "whoever comes later");
            OpensTalk(late);
            OpensTalk(reed);
            host.SetBoss(fight.With(90, 0));
            Play(0.3);
            Assert.AreEqual((true, true), (IsStillOpen(late), IsStillOpen(reed)), "the same fight goes on");
        }

        [Test]
        public void TalkEndsOnlyByDistanceWhenCrumbsFeetJump()
        {
            AtTheLamp();
            Pc reed = Joined(1, CrumbAt);
            CrumbTalk talk = OpensTalk(reed);
            Asks(talk);
            byte[] told = LastTold(reed, TellsResident);
            told[3] = LampX + 4;
            reed.Guest.Hear(told);
            Assert.AreEqual(LampX + 4, reed.Guest.Residents[BakerKind].Feet.X);
            Assert.AreEqual((true, "Hint 1/2"), (IsStillOpen(reed), Ring(talk)));
            told[3] = LampX + 6;
            reed.Guest.Hear(told);
            Assert.IsFalse(IsStillOpen(reed));
        }
    }
}
