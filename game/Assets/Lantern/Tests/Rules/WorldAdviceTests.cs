using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // Crumb's "What now?": docs/sandbox/ticket-ask-crumb.md, sections 6 and 8, slice 4 (#100).
    public sealed partial class WorldMessagesTests
    {
        private const byte TellsAdvice = 137;
        private const int ForgeX = 165;

        private static readonly Area Wood = new Area(200, Ground, 40, 16), Hill = new Area(250, Ground, 50, 20);
        private static readonly Rumour[] None = { }, OfUncle = { Rumour.GreatUncleGulp };

        private void AllPlacesAreThere() => host.AdvicePlaces = new AdvicePlaces(true, true, Wood, Hill);

        private void CrumbHasARoom()
        {
            House(170);
            Assert.AreEqual(Refusal.None, harbour.Rooms.Assign(ResidentKind.Crumb, OnGround(170), 172));
        }

        private void AForgeStands(ItemKind kind = ItemKind.Forge2) => objects.Put(new WorldObject(kind, OnGround(ForgeX)));

        // Everything before the two places to be found.
        private void OldHushIsBeaten()
        {
            CrumbHasARoom();
            AForgeStands();
            harbour.Bosses.IsBeaten(Hush.Number);
        }

        private Pc HostsOwn(float x = 160.5f) => JoinedHere(9, x, NewCharacter("Wick"));

        private void Goes(Pc pc, float x, float y = Ground + 0.4f)
        {
            pc.Body = new Body(x, y, 0.8f, 0.8f);
            host.See(pc.Player, pc.Body);
        }

        private static void Tells(Pc pc, AdviceLine line, params Rumour[] rumours) =>
            Assert.AreEqual(new Advice(line, rumours), pc.Guest.Advice, $"player {pc.Player}");

        private static int TimesTold(Pc pc) => pc.ToGuest.Sent.Count(bytes => bytes[0] == TellsAdvice);

        // ---- Which line

        // The whole table, with all four places there.
        [TestCase(false, false, false, false, AdviceLine.Room, false)]
        [TestCase(true, false, false, false, AdviceLine.Forge, false)]
        [TestCase(false, true, false, false, AdviceLine.Room, true)]
        [TestCase(true, true, false, false, AdviceLine.OldHush, true)]
        [TestCase(true, true, false, true, AdviceLine.OldHush, false)]
        [TestCase(true, true, true, false, AdviceLine.RingingWood, true)]
        [TestCase(true, true, true, true, AdviceLine.RingingWood, false)]
        [TestCase(false, true, true, false, AdviceLine.Room, true)]
        [TestCase(false, false, true, false, AdviceLine.Room, false)]
        [TestCase(true, false, true, false, AdviceLine.Forge, false)]
        public void AdviceIsTheFirstThatIsNotDone(bool hasRoom, bool hasForge, bool isHushBeaten, bool isUncleBeaten, AdviceLine line, bool isRumoured)
        {
            AllPlacesAreThere();
            if (hasRoom)
                CrumbHasARoom();
            if (hasForge)
                AForgeStands();
            if (isHushBeaten)
                harbour.Bosses.IsBeaten(Hush.Number);
            if (isUncleBeaten)
                harbour.Bosses.IsBeaten(Uncle.Number);
            Tells(HostsOwn(), line, isRumoured ? OfUncle : None);
        }

        [Test]
        public void AdviceTakesNoWorkbenchForAForge()
        {
            AllPlacesAreThere();
            AForgeStands(ItemKind.Workbench);
            Pc wick = HostsOwn();
            Tells(wick, AdviceLine.Room);
            CrumbHasARoom();
            Play(1.1);
            Tells(wick, AdviceLine.Forge);
        }

        [Test]
        public void AdviceTakesAForge3ForItGrewFromAForge2()
        {
            AllPlacesAreThere();
            CrumbHasARoom();
            AForgeStands(ItemKind.Forge3);
            Tells(HostsOwn(), AdviceLine.OldHush, OfUncle);
        }

        [Test]
        public void AdviceStaysWithTheRoomWhenOnlyPegHasOne()
        {
            House(170);
            Assert.AreEqual(Refusal.None, harbour.Rooms.Assign(ResidentKind.Peg, OnGround(170), 172));
            AtTheLamp();
            AllPlacesAreThere();
            Pc wick = HostsOwn();
            Play(3);
            Assert.AreEqual((ResidentAct.Waiting, (Spot?)null), (Walker.Act, harbour.Rooms.HomeOf(ResidentKind.Crumb)));
            Tells(wick, AdviceLine.Room);
        }

        [Test]
        public void AdviceCountsARoomThatLostAWallWhileCrumbStillLivesThere()
        {
            AllPlacesAreThere();
            CrumbHasARoom();
            Pc wick = HostsOwn();
            Becomes(OnGround(174, 1), default);
            Play(2);
            Assert.IsFalse(Card(170).IsRoom, "it is no room any more");
            Tells(wick, AdviceLine.Forge);
        }

        [Test]
        public void AdviceGoesBackToTheForgeWhenItIsTakenAway()
        {
            AllPlacesAreThere();
            CrumbHasARoom();
            AForgeStands();
            Pc wick = HostsOwn();
            Tells(wick, AdviceLine.OldHush, OfUncle);
            TakeAway(ForgeX);
            Play(1.1);
            Tells(wick, AdviceLine.Forge);
        }

        [Test]
        public void AdviceIsSilentOfUncleOnceHeWasBeatenAlsoWhenHeCanBeFedAgain()
        {
            AllPlacesAreThere();
            AForgeStands();
            Pc wick = HostsOwn();
            Tells(wick, AdviceLine.Room, OfUncle);
            harbour.Bosses.IsBeaten(Uncle.Number);
            Play(1.1);
            Tells(wick, AdviceLine.Room);
            harbour.Clock.Passes(3 * WorldClock.DayLasts);
            Play(1.1);
            Tells(wick, AdviceLine.Room);
        }

        // ---- The crooked house

        [Test]
        public void AdviceTellsOfTheCrookedHouseFromItsFirstSmokeUntilNobodyHomeIsBeaten()
        {
            host.AdvicePlaces = new AdvicePlaces(hasUncleGreen: true, hasCrookedHouse: true);
            Pc wick = HostsOwn();
            Tells(wick, AdviceLine.Room);
            harbour.Clock.Passes(WorldClock.BrightLasts - 180.1 - harbour.Clock.Time);
            Play(1.1);
            Tells(wick, AdviceLine.Room);
            // In the last three minutes of the first Bright, in the Dim and on every day after it, also by noon.
            foreach (double time in new[] { WorldClock.BrightLasts - 179.9, WorldClock.BrightLasts + 1, WorldClock.DayLasts + 1 })
            {
                harbour.Clock.Passes(time - harbour.Clock.Time);
                Play(1.1);
                Tells(wick, AdviceLine.Room, Rumour.NobodyHome);
            }
            AForgeStands();
            Play(1.1);
            Tells(wick, AdviceLine.Room, Rumour.GreatUncleGulp, Rumour.NobodyHome);
            harbour.Bosses.IsBeaten(NobodyHome.Number);
            Play(1.1);
            Tells(wick, AdviceLine.Room, Rumour.GreatUncleGulp);
        }

        [Test]
        public void AdviceTellsOfNoCrookedHouseWhereNoneStands()
        {
            AllPlacesAreThere();
            harbour.Clock.Passes(WorldClock.DayLasts);
            Tells(HostsOwn(), AdviceLine.Room);
        }

        // ---- What this World lacks

        [Test]
        public void AdvicePassesOverWhatThisWorldLacks()
        {
            CrumbHasARoom();
            AForgeStands();
            Pc wick = HostsOwn();
            void With(AdvicePlaces places, AdviceLine line, params Rumour[] rumours)
            {
                host.AdvicePlaces = places;
                Play(1.1);
                Tells(wick, line, rumours);
            }

            With(new AdvicePlaces(true, false, Wood, Hill), AdviceLine.OldHush);
            With(new AdvicePlaces(false, true, Wood, Hill), AdviceLine.RingingWood, OfUncle);
            With(new AdvicePlaces(false, true, null, Hill), AdviceLine.Sandglass, OfUncle);
            With(new AdvicePlaces(false, true, Wood, null), AdviceLine.RingingWood, OfUncle);
            With(new AdvicePlaces(), AdviceLine.AllTold);
            With(new AdvicePlaces(true, false), AdviceLine.OldHush);
            harbour.Bosses.IsBeaten(Hush.Number);
            With(new AdvicePlaces(true, false), AdviceLine.AllTold);
            Assert.Throws<ArgumentNullException>(() => host.AdvicePlaces = null);
        }

        // ---- Places to be found

        [Test]
        public void AdviceHasBothPlacesFoundLongBeforeCrumbSpokeOfThem()
        {
            AllPlacesAreThere();
            Pc wick = HostsOwn();
            Goes(wick, 220.5f);
            Play(0.1);
            Goes(wick, 160.5f);
            Tells(wick, AdviceLine.Room);
            OldHushIsBeaten();
            Play(1.1);
            Tells(wick, AdviceLine.Sandglass, OfUncle);
            Goes(wick, 270.5f);
            Play(1.1);
            Tells(wick, AdviceLine.AllTold, OfUncle);
            CollectionAssert.AreEqual(new[] { AdviceLine.RingingWood, AdviceLine.Sandglass }, harbour.Been.Places);
        }

        [Test]
        public void AdviceHasTheHillFoundFirstAndStillSpeaksOfTheWood()
        {
            AllPlacesAreThere();
            OldHushIsBeaten();
            Pc wick = HostsOwn();
            Goes(wick, 270.5f);
            Play(1.1);
            Tells(wick, AdviceLine.RingingWood, OfUncle);
            Goes(wick, 220.5f);
            Play(1.1);
            Tells(wick, AdviceLine.AllTold, OfUncle);
        }

        // Once is enough, however short: between two looks of the Host too.
        [TestCase(200.1f, 150.1f, true)]
        [TestCase(239.9f, 165.9f, true)]
        [TestCase(199.9f, 150.4f, false)]
        [TestCase(240.1f, 150.4f, false)]
        [TestCase(220.5f, 149.9f, false)]
        [TestCase(220.5f, 166.1f, false)]
        public void AdviceTakesAPlaceForFoundByTheMiddleOfWhoeverIsInIt(float x, float y, bool isFound)
        {
            AllPlacesAreThere();
            Pc wick = HostsOwn();
            Play(0.1);
            Goes(wick, x, y);
            Play(0.04);
            Goes(wick, 160.5f);
            Play(1.1);
            Assert.AreEqual(isFound, harbour.Been.Has(AdviceLine.RingingWood));
            Assert.IsFalse(harbour.Been.Has(AdviceLine.Sandglass));
        }

        [Test]
        public void AdviceDoesNotTakeAPlaceForFoundByAGhost()
        {
            AllPlacesAreThere();
            OldHushIsBeaten();
            Pc reed = Joined(1), wick = HostsOwn(162.5f);
            host.Hurt(1, 100, HurtFrom.Mob);
            Play(0.5);
            Assert.AreEqual(LifeState.Ghost, host.LifeOf(1).Value.State);
            Goes(reed, 220.5f);
            Play(1.1);
            Tells(wick, AdviceLine.RingingWood, OfUncle);
            Assert.IsEmpty(harbour.Been.Places);
            Goes(wick, 220.5f);
            Play(1.1);
            Tells(wick, AdviceLine.Sandglass, OfUncle);
        }

        [Test]
        public void AdviceStillHasAPlaceFoundAfterTheWorldWasOpenedAgain()
        {
            AllPlacesAreThere();
            OldHushIsBeaten();
            Pc wick = HostsOwn();
            Goes(wick, 220.5f);
            Play(0.1);
            pcs.Clear();
            host.Disconnect(wick.Player);
            Reopen();
            AllPlacesAreThere();
            Tells(HostsOwn(), AdviceLine.Sandglass, OfUncle);
        }

        [TestCase(false, AdviceLine.CaveUnderSnow, 7)]
        [TestCase(true, AdviceLine.CaveUnderSand, 8)]
        public void TheCaveComesAfterTheHillAndBeforeBothRumours(bool sand, AdviceLine line, int number)
        {
            Assert.AreEqual(number, (int)line);
            AtTheLamp();
            host.AdvicePlaces = new AdvicePlaces(true, true, null, Hill, true, Wood, sand);
            OldHushIsBeaten();
            harbour.Clock.Passes(WorldClock.DayLasts);
            Pc wick = JoinedHere(9, CrumbAt, With()), reed = Joined(1);
            Tells(wick, AdviceLine.Sandglass, Rumour.GreatUncleGulp, Rumour.NobodyHome);
            Goes(reed, 270.5f);
            Play(2);
            Pc late = Joined(2, 158.5f, NewCharacter("Fern"), seed: 2);
            foreach (Pc pc in new[] { wick, reed, late })
                Tells(pc, line, Rumour.GreatUncleGulp, Rumour.NobodyHome);

            CrumbTalk talk = OpensTalk(wick);
            Assert.AreEqual("Hint 1/4", Asks(talk));
            Assert.AreEqual("Plain 2/4", Asks(talk));
            Assert.AreEqual(line, talk.Heard.Line);
            Assert.AreEqual("Rumour 3/4", Asks(talk));
            Assert.AreEqual(Rumour.GreatUncleGulp, talk.Heard.Rumour);
            Assert.AreEqual("Rumour 4/4", Asks(talk));
            Assert.AreEqual(Rumour.NobodyHome, talk.Heard.Rumour);
            Asks(talk);
            Asks(talk);
            Goes(reed, 240.1f, 165.9f);
            Play(0.1);
            Assert.IsFalse(harbour.Been.Has(line));
            Goes(reed, 239.9f, 165.9f);
            Play(2);
            foreach (Pc pc in new[] { wick, reed, late })
                Tells(pc, AdviceLine.AllTold, Rumour.GreatUncleGulp, Rumour.NobodyHome);
            Assert.AreEqual("Hint 1/4", Asks(talk));
            Assert.AreEqual(AdviceLine.AllTold, talk.Heard.Line);
        }

        [Test]
        public void OnlyTheLivingFindTheCaveEvenBeforeCrumbSpeaksOfIt([Values] bool sand)
        {
            var places = new AdvicePlaces(greatCave: Wood, caveUnderSand: sand);
            host.AdvicePlaces = places;
            Pc reed = Joined(1), wick = HostsOwn();
            host.Hurt(1, 100, HurtFrom.Mob);
            Play(0.5);
            Goes(reed, 220.5f);
            Play(1.1);
            Assert.IsEmpty(harbour.Been.Places);
            Goes(wick, 220.5f);
            Play(0.1);
            Tells(wick, AdviceLine.Room);
            host.Disconnect(reed.Player);
            host.Disconnect(wick.Player);
            pcs.Clear();
            Reopen();
            host.AdvicePlaces = places;
            CollectionAssert.AreEqual(new[] { sand ? AdviceLine.CaveUnderSand : AdviceLine.CaveUnderSnow }, harbour.Been.Places);
            OldHushIsBeaten();
            Tells(HostsOwn(), AdviceLine.AllTold);
        }

        // ---- Saying it

        [Test]
        public void AdviceKnowsAForgeInAChunkThatAGuestNeverGot()
        {
            AllPlacesAreThere();
            CrumbHasARoom();
            Pc near = Joined(1), far = Joined(2, 20.5f);
            Tells(far, AdviceLine.Forge);
            AForgeStands();
            Play(2);
            Assert.IsNull(far.Guest.Objects[OnGround(ForgeX)], "its Chunk never came");
            Tells(near, AdviceLine.OldHush, OfUncle);
            Tells(far, AdviceLine.OldHush, OfUncle);
        }

        [Test]
        public void AdviceComesWithTheWelcomeAndOnlyOnce()
        {
            AllPlacesAreThere();
            CrumbHasARoom();
            AForgeStands();
            Joined(1);
            Pc late = Connect(3);
            int atTheWelcome = 0;
            host.CameIn += player => atTheWelcome += player == 3 ? TimesTold(late) : 0;
            late.Guest.Join();
            Play(5);
            Tells(late, AdviceLine.OldHush, OfUncle);
            Assert.AreEqual((1, 1), (atTheWelcome, TimesTold(late)));
        }

        [Test]
        public void AdviceSendsNothingWhileNothingChanges()
        {
            AllPlacesAreThere();
            Pc reed = Joined(1);
            Play(60);
            Assert.AreEqual(1, TimesTold(reed));
            AForgeStands();
            Play(5);
            Assert.AreEqual(2, TimesTold(reed), "a rumour more is a change");
            Tells(reed, AdviceLine.Room, OfUncle);
        }

        [Test]
        public void AdviceReachesEveryPcWithinTwoSeconds()
        {
            AllPlacesAreThere();
            CrumbHasARoom();
            var all = new List<Pc> { HostsOwn(162.5f), Joined(1), Joined(2, 158.5f, NewCharacter("Fern"), seed: 2) };
            AForgeStands();
            Play(2);
            foreach (Pc pc in all)
                Tells(pc, AdviceLine.OldHush, OfUncle);
        }

        [Test]
        public void AdviceThatCannotBeChangesNothing()
        {
            AllPlacesAreThere();
            Pc reed = Joined(1);
            reed.Guest.Hear(new byte[] { TellsAdvice, 3, 1, 1 });
            Tells(reed, AdviceLine.OldHush, OfUncle);
            foreach (byte[] wrong in new[]
            {
                new byte[] { TellsAdvice }, new byte[] { TellsAdvice, 1 }, new byte[] { TellsAdvice, 1, 1 }, new byte[] { TellsAdvice, 0, 0 },
                new byte[] { TellsAdvice, 9, 0 }, new byte[] { TellsAdvice, 1, 1, 0 }, new byte[] { TellsAdvice, 1, 1, 3 },
                new byte[] { TellsAdvice, 1, 2, 1, 1 }, new byte[] { TellsAdvice, 1, 0, 1 }
            })
            {
                Assert.DoesNotThrow(() => reed.Guest.Hear(wrong));
                Tells(reed, AdviceLine.OldHush, OfUncle);
            }
            reed.Guest.Hear(new byte[] { TellsAdvice, 6, 0 });
            Tells(reed, AdviceLine.AllTold);
        }
    }
}
