using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // Where a bed of one's own and the Latchkey (#101) and the land finds (#91) meet each other, the Lost Postman's letters,
    // loose ground, doors and The Other Boot.
    public sealed partial class WorldMessagesTests
    {
        // ---- A letter

        [Test]
        public void BedsMeetALetterAndTheKeyLeadsItsCarrierNowhereUntilItIsHandedIn([Values] bool local)
        {
            Spot bed = HouseBedAt(165);
            LampAt(175);
            Pc reed = local ? JoinedHere(1, 160.5f, WithKey()) : Joined(1, character: WithKey());
            SleepsIn(reed, bed);
            int id = Carried(reed);
            var moves = MovesOn(reed);
            Assert.AreEqual(HomeResult.Letter, HomeAnswers(reed));
            Play(3.5);
            Assert.IsFalse(reed.Guest.HomeRing);
            Assert.IsEmpty(moves);

            Move(reed, LetterOf(id).Value.Door.X + 1);
            Play(3);
            Assert.IsFalse(host.CarriesLetter(1));
            WalkTo(reed, 160.5f);
            Assert.AreEqual(HomeResult.Bed, HomeAnswers(reed));
        }

        [Test]
        public void BedsMeetALetterAndItsCarrierMayRestAndStillCarriesIt()
        {
            Spot bed = HouseBedAt(165);
            Pc reed = JoinedHere(1, 160.5f, WithKey());
            int id = Carried(reed);
            WalkTo(reed, bed.X + 1);
            Assert.IsTrue(reed.Guest.Rest(reed.Body));
            Play(0.3);
            Assert.AreEqual((bed, true), (BedOf(reed), host.CarriesLetter(1)));
            Assert.AreEqual(1, LetterOf(id).Value.Carrier);
            Assert.AreEqual(HomeResult.Letter, HomeAnswers(reed), "nobody goes to it with a letter");
        }

        [Test]
        public void BedsMeetALetterThatIsTakenOnTheWayAndTheHoldEnds()
        {
            Spot bed = HouseBedAt(165);
            LampAt(175);
            Pc reed = JoinedHere(1, 160.5f, WithKey());
            SleepsIn(reed, bed);
            int id = LosesALetter();
            WalkTo(reed, LetterOf(id).Value.At.X + 0.5f);
            Assert.AreEqual(HomeResult.Bed, HomeAnswers(reed));
            SendHeld(reed);
            Play(2);
            var moves = MovesOn(reed);
            Assert.AreEqual(Refusal.None, reed.Guest.TakeLetter(id, reed.Body));
            Assert.AreEqual((HomeResult.Cancelled, false), (reed.Guest.HomeAnswer, reed.Guest.HomeRing), "at once");
            Play(2);
            Assert.AreEqual((true, false), (host.CarriesLetter(1), reed.Guest.HomeRing));
            Assert.IsEmpty(moves);
        }

        [Test]
        public void BedsMeetALetterThatLiesWhereTheyLandAndBlocksNothing()
        {
            Pc reed = JoinedHere(1, 160.5f, WithKey());
            int id = LosesALetter();
            Spot at = LetterOf(id).Value.At;
            HouseBedAt(at.X - 2);
            WalkTo(reed, at.X - 1);
            Assert.IsTrue(reed.Guest.Rest(reed.Body));
            WalkTo(reed, at.X - 10.5f);
            Assert.AreEqual(HomeResult.Bed, HomeAnswers(reed));
            SendHeld(reed);
            Play(3.5);
            AssertAt(at.X + 0.5f, reed.Body);
            Assert.AreEqual(LetterPlace.Lies, LetterOf(id).Value.Is, "being there takes nothing");
            Assert.AreEqual(id, reed.Guest.LetterToTake(reed.Body));
        }

        [Test]
        public void BedsMeetTheDoorOfALetterWhichNeverStandsInOneButMayStandBesideIt()
        {
            LampAt(150);
            Pc reed = JoinedHere(1, 160.5f, WithKey());
            int id = LosesALetter();
            Spot first = LetterOf(id).Value.Door;
            List<LetterPlace> ends = EndsOf(reed);
            Spot bed = HouseBedAt(first.X);
            Play(0.2);
            Assert.IsNull(LetterOf(id), "a bed was put in its door");
            CollectionAssert.AreEqual(new[] { LetterPlace.Lost }, ends);

            SleepsIn(reed, bed);
            LosesALetter(id);
            Spot door = LetterOf(id).Value.Door;
            Assert.AreEqual(bed.X, door.X + LostLetter.DoorWide, "right beside it");
            Wall(bed.X + 2, true);
            // Without the letter they come home into that door, and it is no carrier who stands there.
            Assert.AreEqual(HomeResult.Bed, Preview(reed));
            Assert.AreEqual(bed.X - 0.5f, ComesHomeTo(reed));
            Assert.AreEqual(LetterPlace.Lies, LetterOf(id).Value.Is);
            Takes(reed, id);
            Assert.AreEqual(HomeResult.Letter, HomeAnswers(reed));
            Move(reed, door.X + 1);
            Play(3);
            CollectionAssert.AreEqual(new[] { LetterPlace.Lost, LetterPlace.HandedIn }, ends);
            WalkTo(reed, 160.5f);
            Assert.AreEqual(HomeResult.Bed, HomeAnswers(reed));
        }

        // ---- A shut door

        private void OpensDoor(int x)
        {
            var spot = new Spot(x, Ground);
            var beside = new Body(x - 0.5f, Ground + 0.9f, 0.8f, 1.8f);
            new ObjectHost(objects, new LooseItems()).Decide(1, ObjectRequest.UseDoor(1, spot, beside.X, beside.Y, true), beside,
                new Body[0], Bag.ToStartWith(), Guid.Empty);
            Assert.IsFalse(objects.IsShutDoor(spot));
        }

        [Test]
        public void BedsMeetShutDoorsAtTheirEndsAndNobodyLandsInOne()
        {
            Spot bed = HouseBedAt(165);
            LampAt(175);
            Pc reed = JoinedHere(1, 160.5f, WithKey());
            SleepsIn(reed, bed);
            DoorAt(167, false);
            Assert.AreEqual(164.5f, ComesHomeTo(reed));
            DoorAt(164, false);
            Assert.AreEqual(HomeResult.MissedBed, Preview(reed));
            Assert.AreEqual(176.5f, ComesHomeTo(reed));

            var moves = MovesOn(reed);
            Assert.AreEqual(HomeResult.MissedBed, HomeAnswers(reed));
            SendHeld(reed);
            Play(2);
            OpensDoor(167);
            Play(2);
            Assert.AreEqual(HomeResult.Changed, reed.Guest.HomeAnswer, "the bed can be used again");
            Assert.IsEmpty(moves);
            HomeKey(reed, false);
            Assert.AreEqual(HomeResult.Bed, Preview(reed));
            Assert.AreEqual(167.5f, ComesHomeTo(reed), "an open door is no wall");
        }

        // ---- Loose ground

        // A Block that something stands on stays, so a bed keeps its sand until somebody digs that very Block.
        [Test]
        public void BedsMeetSandWhichStaysUnderThemUntilItIsDug()
        {
            Spot bed = HouseBedAt(165), under = new Spot(bed.X, Ground - 1);
            LampAt(175);
            truth[under] = new Block(BlockKind.Sand);
            Pc reed = JoinedHere(1, 160.5f, WithKey());
            SleepsIn(reed, bed);
            Assert.AreEqual(HomeResult.Bed, HomeAnswers(reed));
            SendHeld(reed);
            Undercut(bed.X, Ground - 2);
            Play(3.5);
            Assert.AreEqual((BlockKind.Sand, ObjectKind.Bed), (truth[under].Kind, objects[bed]?.Kind));
            AssertAt(167.5f, reed.Body);

            WalkTo(reed, 160.5f);
            Pc friend = JoinedHere(2, 163.5f, With());
            var moves = MovesOn(reed);
            Assert.AreEqual(HomeResult.Bed, HomeAnswers(reed));
            SendHeld(reed);
            Play(1);
            Assert.AreEqual(Refusal.None, friend.Guest.Dig(under, friend.Body));
            Play(0.1);
            Assert.IsNull(objects[bed], "its other half does not hold it");
            Assert.AreEqual((HomeResult.Changed, false), (reed.Guest.HomeAnswer, reed.Guest.HomeRing));
            Play(2.5);
            Assert.IsEmpty(moves);
            Assert.AreEqual(1, loose.Ids.Count(one => loose[one].Kind == ItemKind.HouseBed), "it lies there");

            HomeKey(reed, false);
            Assert.AreEqual(HomeResult.MissedBed, Preview(reed));
            truth[under] = new Block(BlockKind.Stone);
            host.Changed(under);
            HouseBedAt(bed.X);
            Assert.AreEqual(HomeResult.Bed, Preview(reed));
        }

        // Rubble over a Block of stone, which goes.
        private void RubbleDown(int x, int from, int many)
        {
            truth[new Spot(x, from)] = new Block(BlockKind.Stone);
            Pile(x, from + 1, many);
            Undercut(x, from);
        }

        [Test]
        public void BedsMeetRubbleThatComesDownOnThemAndBesideThem()
        {
            Spot bed = HouseBedAt(165);
            LampAt(175);
            Pc reed = JoinedHere(1, 160.5f, WithKey());
            SleepsIn(reed, bed);
            RubbleDown(bed.X, Ground + 6, 2);
            Play(3);
            Assert.AreEqual($"{Ground + 1} {Ground + 2}", RubbleIn(truth, bed.X), "the bed holds it");
            Assert.AreEqual(ObjectKind.Bed, objects[bed]?.Kind);
            Assert.AreEqual(167.5f, ComesHomeTo(reed));

            RubbleDown(bed.X + 2, Ground + 4, 1);
            Play(3);
            Assert.AreEqual(164.5f, ComesHomeTo(reed));

            var moves = MovesOn(reed);
            Assert.AreEqual(HomeResult.Bed, HomeAnswers(reed));
            SendHeld(reed);
            RubbleDown(bed.X - 1, Ground + 4, 1);
            Play(3.5);
            Assert.AreEqual($"{Ground}", RubbleIn(truth, bed.X - 1));
            Assert.AreEqual(HomeResult.Changed, reed.Guest.HomeAnswer);
            Assert.IsEmpty(moves);
            HomeKey(reed, false);
            Assert.AreEqual(HomeResult.MissedBed, Preview(reed), "both ends are full");
        }

        // ---- The Other Boot

        [Test]
        public void BedsMeetTheBootThatComesDownOnThemAndStay()
        {
            Spot bed = HouseBedAt(165);
            LampAt(175);
            Pc reed = JoinedHere(2, 160.5f, WithKey());
            SleepsIn(reed, bed);
            Pc wick = Kicker(true, 164.1f);
            int other = Dummy(165.8f);
            Assert.AreEqual(HomeResult.Bed, HomeAnswers(reed));
            SendHeld(reed);
            Kicks(wick);
            Fight(1.2);
            Assert.AreEqual(60_000 - 16, Mobs[other].Health, "it came down there");
            Assert.AreEqual(ObjectKind.Bed, objects[bed]?.Kind);
            Assert.AreEqual((HomeResult.Bed, true), (reed.Guest.HomeAnswer, reed.Guest.HomeRing), "a friend's boot ends nobody's hold");
            Play(2.3);
            AssertAt(167.5f, reed.Body);
        }

        private Pc KickerWearing(params ItemKind[] finds)
        {
            pushes.Clear();
            nextDash = 0;
            host.MobPushed += (mob, push) => pushes.Add((mob, push));
            SavedCharacter who = Armed(finds.Prepend(Boot).ToArray());
            for (int i = 0; i < finds.Length; i++)
                Assert.IsTrue(who.Bag.Wear(11 + i, finds[i]));
            return JoinedHere(9, 160.5f, who);
        }

        [Test]
        public void FindsMeetTheBootAndHatAndSkatesChangeNothingOfAKickDownwards()
        {
            for (int x = 155; x < 166; x++)
                truth[new Spot(x, Ground - 1)] = new Block(BlockKind.Ice);
            Pc wick = KickerWearing(ItemKind.ParasolHat, ItemKind.ThumbSkates), plain = JoinedHere(2, 158.5f, With());
            int mob = Dummy(160.5f);
            wick.Body = new Body(160.5f, Ground + 1.8f, 0.8f, 0.8f);
            host.See(9, wick.Body);
            Blow kick = Kicks(wick, 0, -1, false, HitTarget.Mob(mob));
            Assert.IsTrue(OtherBoot.Bounces(kick, 0));
            Assert.AreEqual(60_000 - 10, Mobs[mob].Health);
            // The way up from the bounce is the kick's. On the way down again the hat holds.
            Assert.AreEqual(20f, wick.Guest.FallLimit(20f, up: true, dashing: false, forced: true));
            Assert.AreEqual(10f, wick.Guest.FallLimit(20f, up: true, dashing: false, forced: false));
            Assert.IsNotNull(wick.Guest.BootsOf(9, now).Waiting);
            Fight(1.2);
            Assert.AreEqual(60_000 - 26, Mobs[mob].Health, "the boot falls on ice as on anything");
            var feet = new Body(160.5f, Ground + 0.4f, 0.8f, 0.8f);
            Assert.AreEqual((false, true), (wick.Guest.IsOnIce(feet), plain.Guest.IsOnIce(feet)));
        }

        [Test]
        public void FindsMeetTheBootAndAKickAndADashPushAMobOnlyOnceInTwoSeconds()
        {
            Pc wick = KickerWearing(ItemKind.HardHead);
            int mob = Dummy(161.6f);
            Kicks(wick, mob);
            Assert.AreEqual(OtherBoot.Pushes, pushes.Single().Push.ToX - pushes.Single().Push.FromX, 1e-4f);
            DashHead(wick);
            Assert.AreEqual(1, pushes.Count, "the kick has just pushed it");
            Fight(2.1);
            DashHead(wick);
            Assert.AreEqual(2, pushes.Count);
            Assert.AreEqual(3f, pushes[1].Push.ToX - pushes[1].Push.FromX, 1e-4f);
            Fight(0.4);
            Kicks(wick, mob);
            Assert.AreEqual(2, pushes.Count, "and the dash counts for the kick");
        }

        // ---- Hard Head

        [Test]
        public void FindsMeetGoingHomeAndADashEndsTheHold()
        {
            Spot bed = HouseBedAt(165);
            SavedCharacter who = With(new Stack(ItemKind.Latchkey, 1), new Stack(ItemKind.HardHead, 1));
            Assert.IsTrue(who.Bag.Wear(10, ItemKind.Latchkey) && who.Bag.Wear(11, ItemKind.HardHead));
            Pc reed = JoinedHere(1, 160.5f, who);
            nextDash = 0;
            LampAt(175);
            SleepsIn(reed, bed);
            var moves = MovesOn(reed);
            Assert.AreEqual(HomeResult.Bed, HomeAnswers(reed));
            SendHeld(reed);
            Play(1);
            DashHead(reed);
            Assert.AreEqual((HomeResult.Cancelled, false), (reed.Guest.HomeAnswer, reed.Guest.HomeRing));
            Play(3);
            Assert.IsEmpty(moves);
        }

        [Test]
        public void FindsMeetThePostmanWhomNoDashPushesWhileHeIsAtPeaceOrBows()
        {
            Pc wick = HardHeadDasher(true, 176.5f), reed = JoinedHere(2, 160.5f, With());
            int id = LosesALetter();
            Mobs.Set(id, Mobs[id].At(178, Ground + 0.9f, false));
            DashHead(wick);
            Assert.AreEqual(id, pushes.Single().Mob, "an enemy like any other");
            Play(2.1);

            Takes(reed, id);
            Move(reed, 175.5f);
            Play(2);
            int other = Dummy(178.2f);
            Mobs.Set(id, Mobs[id].At(178, Ground + 0.9f, false));
            pushes.Clear();
            DashHead(wick);
            CollectionAssert.AreEqual(new[] { other }, pushes.Select(one => one.Mob));
            Assert.AreEqual((70, MobAct.Follows, true), (Mobs[id].Health, Mobs[id].Act, host.CarriesLetter(2)));
            Play(2.1);

            Move(reed, LetterOf(id).Value.Door.X + 1);
            Ticks(2);
            Assert.AreEqual(MobAct.Bows, Mobs[id].Act);
            Move(wick, Mobs[id].X - 1.5f);
            int beside = Dummy(Mobs[id].X + 0.2f);
            pushes.Clear();
            DashHead(wick);
            CollectionAssert.Contains(pushes.Select(one => one.Mob), beside);
            CollectionAssert.DoesNotContain(pushes.Select(one => one.Mob), id, "nor while he bows");
            Assert.AreEqual(MobAct.Bows, Mobs[id].Act);
        }

        // ---- The new lamps

        [Test]
        public void FindsMeetGoingHomeAndANewLampIsALastLampWithTheKeyToo()
        {
            LampAt(190);
            var lamp = new Spot(175, Ground);
            objects.Put(new WorldObject((Thing)ItemKind.TurnipLamp, lamp));
            Pc reed = JoinedHere(1, 160.5f, WithKey());
            WalkTo(reed, 175.5f);
            WalkTo(reed, 160.5f);
            Assert.AreEqual(lamp, harbour.Lamps.Of(reed.Character.Id)[0]);
            Assert.AreEqual(HomeResult.MissedBed, Preview(reed), "no bed here");
            Assert.AreEqual(176.5f, ComesHomeTo(reed));
        }
    }
}
