using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // Where the Lost Postman's letters and Returned Post (#96) meet what other branches brought: going home, falling sand,
    // Cold Nose, Long Sting, Camel Spit and The Other Boot.
    public sealed partial class WorldMessagesTests
    {
        // ---- Going home

        [Test]
        public void LettersMeetGoingHomeAndTheirCarrierStaysUntilItIsHandedInAlsoAfterTheMorning()
        {
            LampAt(180);
            Pc reed = Joined(1), friend = Joined(2, 158.5f);
            int id = Carried(reed);
            Assert.AreEqual(HomeResult.Letter, HomeAnswers(reed));
            Assert.AreEqual(HomeResult.Lamp, HomeAnswers(friend), "only its carrier stays");
            HomeKey(friend, false);
            Play(0.4);

            // The load is named before a thread or a fight.
            Move(friend, reed.Body.X - 3);
            Play(0.2);
            friend.Guest.Hold(ThreadEnd.OnPlayer(1), friend.Body);
            Play(0.4);
            Assert.AreEqual(HomeResult.Letter, HomeAnswers(reed));
            friend.Guest.LetGo(friend.Body);
            host.SetBoss(new BossState(Hush.Number, new Area(1, Ground, 20, 20), BossPhase.Waiting, now, 2, 100, 10));
            host.SetBoss(Now.In(BossPhase.Fighting, now));
            Play(0.3);
            Assert.AreEqual(HomeResult.Letter, HomeAnswers(reed));
            host.SetBoss(Now.In(BossPhase.Lost, now));

            host.MobTakenAway(id);
            Play(0.3);
            Assert.AreEqual(HomeResult.Letter, HomeAnswers(reed), "it outlives him");
            Move(reed, LetterOf(id).Value.Door.X + 1);
            Play(0.4);
            Assert.IsFalse(host.CarriesLetter(1));
            Assert.AreEqual(HomeResult.Lamp, HomeAnswers(reed));
        }

        [Test]
        public void LettersMeetGoingHomeAndTakingOneEndsTheHold()
        {
            LampAt(180);
            Pc reed = Joined(1);
            int id = LosesALetter();
            Move(reed, LetterOf(id).Value.At.X + 0.5f);
            Play(0.3);
            Assert.AreEqual(HomeResult.Lamp, HomeAnswers(reed));
            SendHeld(reed);
            Play(2);
            Assert.AreEqual(Refusal.None, reed.Guest.TakeLetter(id, reed.Body));
            var moves = MovesOn(reed);
            Play(2);
            Assert.IsTrue(host.CarriesLetter(1));
            Assert.IsFalse(reed.Guest.HomeRing);
            Assert.IsEmpty(moves);
            Assert.AreEqual(HomeResult.Letter, HomeAnswers(reed));
        }

        [Test]
        public void LettersMeetTheLampAndWhoeverIsSentThereHasNoneAnyMore()
        {
            LampAt(180);
            Pc reed = Joined(1);
            int id = Carried(reed);
            List<LetterPlace> ends = EndsOf(reed);
            host.Hurt(1, 100, HurtFrom.Mob);
            for (int i = 0; i < 200 && Life(1).State != LifeState.Stands; i++)
                PlayATick();
            Play(0.4);
            AssertAt(181.5f, reed.Body);
            CollectionAssert.AreEqual(new[] { LetterPlace.Lost }, ends);
            Assert.IsFalse(host.CarriesLetter(1));
            Assert.AreEqual(MobAct.Goes, Mobs[id].Act);
            Assert.AreNotEqual(HomeResult.Letter, HomeAnswers(reed));
        }

        // ---- Loose ground

        [Test]
        public void LettersMeetSandThatGivesWayUnderThemAndGoDownWithIt()
        {
            Pc reed = Joined(1);
            int id = LosesALetter();
            LostLetter letter = LetterOf(id).Value;
            truth[new Spot(letter.At.X, Ground - 1)] = new Block(BlockKind.Sand);
            Undercut(letter.At.X, Ground - 2);
            Play(3);
            Assert.AreEqual(BlockKind.Sand, truth[new Spot(letter.At.X, Ground - 2)].Kind);
            Assert.AreEqual((LetterPlace.Lies, new Spot(letter.At.X, Ground - 1)), (LetterOf(id)?.Is, LetterOf(id)?.At));
            Assert.AreEqual(LetterOf(id), reed.Guest.LostLetters[id]);
            Assert.AreEqual((letter.Door, letter.Until), (LetterOf(id).Value.Door, LetterOf(id).Value.Until));
        }

        [Test]
        public void LettersMeetRubbleThatComesDownOnThemAndLieOnTop()
        {
            Pc reed = Joined(1);
            int id = LosesALetter();
            int x = LetterOf(id).Value.At.X;
            truth[new Spot(x, Ground + 6)] = new Block(BlockKind.Stone);
            Pile(x, Ground + 7, 2);
            Undercut(x, Ground + 6);
            Play(3);
            Assert.AreEqual($"{Ground} {Ground + 1}", RubbleIn(truth, x));
            Assert.AreEqual((LetterPlace.Lies, new Spot(x, Ground + 2)), (LetterOf(id)?.Is, LetterOf(id)?.At));
            Assert.AreEqual(LetterOf(id), reed.Guest.LostLetters[id]);
            reed.Body = new Body(x + 0.5f, Ground + 2.4f, 0.8f, 0.8f);
            host.See(1, reed.Body);
            Assert.AreEqual(Refusal.None, reed.Guest.TakeLetter(id, reed.Body));
            Play(0.3);
            Assert.IsTrue(host.CarriesLetter(1));
        }

        [Test]
        public void LettersMeetABlockPutOnThemWhileSandLandsSomewhereElseAndAreLost()
        {
            Pc reed = Joined(1);
            int id = LosesALetter();
            Spot at = LetterOf(id).Value.At;
            List<LetterPlace> ends = EndsOf(reed);
            int x = at.X + 4;
            truth[new Spot(x, Ground + 6)] = new Block(BlockKind.Stone);
            Pile(x, Ground + 7, 2);
            Undercut(x, Ground + 6);
            truth[at] = new Block(BlockKind.Stone);
            host.Changed(at);
            host.LooseGroundLandsNow();
            Assert.AreEqual($"{Ground} {Ground + 1}", RubbleIn(truth, x));
            Play(0.3);
            Assert.IsNull(LetterOf(id));
            CollectionAssert.AreEqual(new[] { LetterPlace.Lost }, ends);
        }

        // ---- A shut door

        [Test]
        public void LettersMeetAShutDoorAsTheyFlyAndStopThere([Values] bool isOpen)
        {
            Joined(1);
            DoorAt(168, isOpen);
            var laid = new List<float>();
            host.LetterLaid += (by, shot, x, y) => laid.Add(x);
            ThrowLetters(0.67);
            if (isOpen)
                Assert.IsEmpty(laid);
            else
                Assert.AreEqual(169.2f, laid.Single(), 0.002f);
        }

        [Test]
        public void LettersMeetAShutDoorOnTheirWayBackAndStopThere([Values] bool isOpen)
        {
            Pc reed = Joined(1, 160.5f, Armed());
            int id = ThrowLetters();
            BatLetter(reed, id);
            Play(0.2);
            DoorAt(167, isOpen);
            Play(0.8);
            Assert.AreEqual(isOpen ? 35 : 70, Mobs[id].Health);
        }

        private void DoorAt(int x, bool isOpen)
        {
            var spot = new Spot(x, Ground);
            objects.Put(new WorldObject(ObjectKind.Door, spot));
            var beside = new Body(x - 0.5f, Ground + 0.9f, 0.8f, 1.8f);
            if (isOpen)
                new ObjectHost(objects, new LooseItems()).Decide(1, ObjectRequest.UseDoor(1, spot, beside.X, beside.Y, true), beside,
                    new Body[0], Bag.ToStartWith(), System.Guid.Empty);
            Assert.AreEqual(!isOpen, objects.IsShutDoor(spot));
        }

        // ---- While something holds him

        // He is caught first. Then player 2 takes his letter, and he is held for 1.5 seconds more at least.
        private int HeldAtPeace(MobAct how)
        {
            Pc wick = Attacker(true, 161.5f, ItemKind.UnderGlass, ItemKind.StayThere, ItemKind.ColdNose), reed = JoinedHere(2, 158.5f, With());
            int id = LosesALetter();
            Move(reed, LetterOf(id).Value.At.X + 0.5f);
            Mobs.Set(id, Mobs[id].At(163.5f, Ground + 0.9f, false).With(how == MobAct.Along ? 22 : 70));
            if (how == MobAct.OnWall)
                Wall(164, Ground, Ground);
            Fight(0.2);
            if (how == MobAct.Along)
            {
                Swing(wick, ItemKind.ColdNose);
                PlayUntil(() => Nose.Mood == HelperMood.Holds, 5);
            }
            else
                Shoot(wick, id, weapon: how == MobAct.OnWall ? ItemKind.StayThere : ItemKind.UnderGlass);
            Assert.AreEqual(Refusal.None, reed.Guest.TakeLetter(id, reed.Body));
            // The Nose had to bite him first. So that no blow here beats him:
            Mobs.Set(id, Mobs[id].With(50));
            Ticks(2);
            AssertHeldAtPeace(id, how, 50);
            return id;
        }

        private void AssertHeldAtPeace(int id, MobAct how, int health)
        {
            Assert.IsTrue(Mobs.Has(id));
            Assert.AreEqual((health, how, true), (Mobs[id].Health, Mobs[id].Act, host.CarriesLetter(2)));
        }

        [Test]
        public void LettersMeetAHeldPostmanWhomTheFallingBootPasses([Values(MobAct.InJar, MobAct.OnWall, MobAct.Along)] MobAct how)
        {
            int id = HeldAtPeace(how), health = Mobs[id].Health, other = Dummy(Mobs[id].X - 0.3f);
            host.DropsBoot(9, Mobs[id].X, Ground + 0.4f, 16);
            Assert.AreEqual(60_000 - 16, Mobs[other].Health, "it came down there");
            Ticks(2);
            AssertHeldAtPeace(id, how, health);
        }

        [Test]
        public void LettersMeetAHeldPostmanToWhomNoStingJumps([Values(MobAct.InJar, MobAct.OnWall, MobAct.Along)] MobAct how)
        {
            Pc friend = JoinedHere(3, 150.5f, Armed(ItemKind.LongSting));
            int id = HeldAtPeace(how), health = Mobs[id].Health;
            float at = Mobs[id].X;
            int first = Dummy(at - 1, 30), other = Dummy(at - 4);
            Move(friend, at - 6.5f);
            Fight(0.1);
            StingAt(friend, first);
            Assert.AreEqual(HitTarget.Mob(first), host.Weapons.Stings.All.Single().Target);
            host.MobBeaten(first, new int[0], host.Rolls, host.Luck);
            Assert.AreEqual(HitTarget.Mob(other), host.Weapons.Stings.All.Single().Target);
            AssertHeldAtPeace(id, how, health);
        }

        [Test]
        public void LettersMeetAHeldPostmanWhomAKettleLeavesAlone([Values(MobAct.InJar, MobAct.OnWall, MobAct.Along)] MobAct how)
        {
            Pc friend = JoinedHere(3, 159.5f, Armed(ItemKind.WalkingKettle));
            int id = HeldAtPeace(how), health = Mobs[id].Health;
            Move(friend, Mobs[id].X - 1.5f);
            Swing(friend, ItemKind.WalkingKettle);
            Fight(1.2);
            Assert.IsNotNull(host.Weapons.Helpers.Of(3));
            AssertHeldAtPeace(id, how, health);
        }

        [Test]
        public void LettersMeetAHeldPostmanWhosePeaceABlowStillEnds([Values(MobAct.InJar, MobAct.OnWall, MobAct.Along)] MobAct how)
        {
            Pc friend = JoinedHere(3, 159.5f, Armed());
            int id = HeldAtPeace(how), health = Mobs[id].Health;
            Move(friend, Mobs[id].X - 1.5f);
            Shoot(friend, id, weapon: ItemKind.StrayHand);
            Assert.AreEqual((health - 10, false), (Mobs[id].Health, host.CarriesLetter(2)));
            Assert.IsNull(LetterOf(id));
        }

        [Test]
        public void LettersMeetAPostmanInAJarAndHisThanksBreakIt()
        {
            Pc wick = Glazier(161.5f), reed = JoinedHere(2, 158.5f, With());
            int id = LosesALetter();
            LostLetter letter = LetterOf(id).Value;
            Move(reed, letter.At.X + 0.5f);
            Mobs.Set(id, Mobs[id].At(163.5f, Ground + 0.9f, false));
            Fight(0.2);
            ThrowsAt(wick, id);
            Assert.AreEqual((1, MobAct.InJar), (caught.Count, Mobs[id].Act));
            Assert.AreEqual(Refusal.None, reed.Guest.TakeLetter(id, reed.Body));
            Mobs.Set(id, Mobs[id].With(1));
            Fight(0.7);
            Swing(wick, ItemKind.WalkingKettle);
            Fight(1.5);
            Assert.IsNotNull(host.Weapons.Helpers.Of(1));
            Assert.AreEqual((1, MobAct.InJar, 0), (Mobs[id].Health, Mobs[id].Act, fell.Count));

            var ends = new List<MobEnd>();
            reed.Guest.MobGone += (mob, last, how) => ends.Add(how);
            Move(reed, letter.Door.X + 1);
            Ticks(2);
            Assert.IsFalse(host.CarriesLetter(2));
            Assert.IsEmpty(host.Jars);
            double since = Mobs[id].Since;
            for (int i = 0; i < 20; i++)
            {
                Assert.AreEqual((1, MobAct.Bows, since, 163.5f), (Mobs[id].Health, Mobs[id].Act, Mobs[id].Since, Mobs[id].X));
                PlayATick();
            }
            Play(2);
            CollectionAssert.AreEqual(new[] { MobEnd.Thanked }, ends);
            Assert.AreEqual(1, fell.Count, "let go once");
        }

        // ---- Cold Nose

        [Test]
        public void LettersMeetAColdNoseThatFetchesOnlyWhatGoesIntoABag()
        {
            Pc wick = Attacker(true, 160.5f, ItemKind.ColdNose), reed = Joined(1);
            int id = LosesALetter();
            LostLetter letter = LetterOf(id).Value;
            Mobs.Set(id, Mobs[id].At(230.5f, Ground + 0.9f, false));
            int map = loose.Add(new Stack(ItemKind.MapLetter, 1), letter.At);
            Swing(wick, ItemKind.ColdNose);
            PlayUntil(() => loose.IsCarried(map), 5);
            Fight(4);
            Assert.AreEqual(1, HostsBag(wick).CountOf(ItemKind.MapLetter));
            Assert.AreEqual(letter, LetterOf(id));
            Assert.AreEqual(letter, reed.Guest.LostLetters[id]);
            Takes(reed, id);
        }

        [Test]
        public void LettersMeetAColdNoseWhoseOwnerCarriesOneAndItLeavesHimAlone()
        {
            Pc wick = Attacker(true, 160.5f, ItemKind.ColdNose);
            int id = Carried(wick);
            Mobs.Set(id, Mobs[id].With(22));
            Swing(wick, ItemKind.ColdNose);
            Fight(4);
            Assert.AreEqual((22, MobAct.Follows), (Mobs[id].Health, Mobs[id].Act));
            Assert.That(Nose.Mood, Is.Not.EqualTo(HelperMood.Hauls).And.Not.EqualTo(HelperMood.Holds));
            Assert.IsTrue(host.CarriesLetter(9));
        }

        [Test]
        public void LettersMeetAColdNoseThatHoldsHimAndHisThanksEndTheHold()
        {
            Pc wick = Attacker(true, 160.5f, ItemKind.ColdNose), reed = Joined(1);
            int id = LosesALetter();
            LostLetter letter = LetterOf(id).Value;
            Move(reed, letter.At.X + 0.5f);
            Mobs.Set(id, Mobs[id].At(166.5f, Ground + 0.9f, false).With(22));
            Swing(wick, ItemKind.ColdNose);
            PlayUntil(() => host.TakerOf(id).HasValue, 5);
            Assert.AreEqual(Refusal.None, reed.Guest.TakeLetter(id, reed.Body));
            Play(0.3);
            Assert.IsTrue(host.TakerOf(id).HasValue, "the Nose got him first");
            var let = new List<int>();
            host.MobLetGo += let.Add;
            var ends = new List<MobEnd>();
            reed.Guest.MobGone += (mob, last, how) => ends.Add(how);
            Move(reed, letter.Door.X + 1);
            PlayUntil(() => !host.CarriesLetter(1), 1);
            Assert.AreEqual(MobAct.Bows, Mobs[id].Act);
            Assert.IsNull(host.TakerOf(id));
            CollectionAssert.AreEqual(new[] { id }, let);
            float stands = Mobs[id].X;
            for (int i = 0; i < 10; i++)
            {
                PlayATick();
                Assert.AreEqual((MobAct.Bows, stands), (Mobs[id].Act, Mobs[id].X), "nobody drags him while he bows");
            }
            Play(2);
            CollectionAssert.AreEqual(new[] { MobEnd.Thanked }, ends);
            CollectionAssert.AreEqual(new[] { id }, let);
        }

        [Test]
        public void LettersMeetAPostmanOnAWallAndHisThanksTakeHimDown()
        {
            Pc wick = Shooter(197.5f), reed = JoinedHere(2, 160.5f, With());
            int id = LosesALetter();
            LostLetter letter = LetterOf(id).Value;
            Wall(200);
            Move(reed, letter.At.X + 0.5f);
            Mobs.Set(id, Mobs[id].At(199.5f, Ground + 0.9f, false));
            Fight(0.2);
            Shoot(wick, id);
            Assert.AreEqual((1, MobAct.OnWall), (hung.Count, Mobs[id].Act));
            Assert.AreEqual(Refusal.None, reed.Guest.TakeLetter(id, reed.Body));
            Ticks(2);
            Assert.AreEqual((MobAct.OnWall, 0), (Mobs[id].Act, fell.Count));
            Move(reed, letter.Door.X + 1);
            Ticks(2);
            Assert.IsFalse(host.CarriesLetter(2));
            Assert.AreEqual((MobAct.Bows, 1), (Mobs[id].Act, fell.Count));
            Play(3);
            Assert.IsFalse(Mobs.Has(id));
            Assert.AreEqual(1, fell.Count);
        }

        [Test]
        public void LettersMeetAWallThatTakesNoHoldOfABowingPostmanWithFreshJellyOnHim()
        {
            Pc wick = Shooter(196.5f), reed = JoinedHere(2, 160.5f, With());
            int id = LosesALetter();
            LostLetter letter = LetterOf(id).Value;
            Wall(200);
            Move(reed, letter.At.X + 0.5f);
            Mobs.Set(id, Mobs[id].At(198.5f, Ground + 0.9f, false));
            Fight(0.2);
            double hit = now;
            Shoot(wick, id);
            Assert.AreEqual((1, 0), (pushes.Count, hung.Count), "the wall is still a Block away");
            Assert.AreEqual(Refusal.None, reed.Guest.TakeLetter(id, reed.Body));
            Move(reed, letter.Door.X + 1);
            Ticks(2);
            Assert.AreEqual(MobAct.Bows, Mobs[id].Act);
            // The push has brought him to the wall.
            Mobs.Set(id, Mobs[id].At(199.5f, Ground + 0.9f, false));
            double since = Mobs[id].Since;
            Assert.Less(now, hit + 0.4, "the jelly still sticks");
            Ticks(30);
            Assert.AreEqual((MobAct.Bows, since, 199.5f), (Mobs[id].Act, Mobs[id].Since, Mobs[id].X));
            Assert.AreEqual((0, 0), (hung.Count, fell.Count));
            Play(2);
            Assert.IsFalse(Mobs.Has(id));
        }

        // ---- Returned Post

        [Test]
        public void LettersMeetALongStingAndTheirMarksStayApart()
        {
            Pc wick = Poster(true, 160.5f, ItemKind.LongSting);
            Joined(1, 158.5f, Armed());
            Sky his = SkyOf(wick);
            HitTarget mob = HitTarget.Mob(Dummy(166)), next = HitTarget.Mob(Dummy(169));
            Fight(0.1);
            Shoots(his, 1);
            FlyAll(1, his);
            StingAt(wick, mob.Number);
            Fight(0.3);
            Assert.AreEqual(mob, host.Weapons.Stings.All.Single().Target);
            Assert.AreEqual(1, AddressesOn(mob).Length, "the sting neither writes nor takes one");
            AssertTheSameAddresses(mob, next);

            // The sting adds to the hits of Helpers alone.
            int health = Mobs[mob.Number].Health;
            CollectionAssert.AreEqual(new[] { mob }, Shoots(his, -1).Aims);
            FlyAll(1.2, his);
            Assert.AreEqual(health - 14, Mobs[mob.Number].Health);

            // It passes on what a letter beat, and the address goes with him.
            Mobs.Set(mob.Number, Mobs[mob.Number].With(1));
            CollectionAssert.AreEqual(new[] { mob }, Shoots(his, -1).Aims);
            FlyAll(1.2, his);
            Assert.IsFalse(Mobs.Has(mob.Number));
            Assert.AreEqual((next, true), (host.Weapons.Stings.All.Single().Target, host.Weapons.Stings.All.Single().Passed));
            Assert.IsEmpty(AddressesOn(next));
            AssertTheSameAddresses(mob, next);
            CollectionAssert.IsEmpty(Shoots(his, -1).Aims);
        }

        [Test]
        public void LettersMeetALongStingThatDoesNotJumpToAPostmanAtPeace()
        {
            Pc wick = Attacker(true, 160.5f, ItemKind.LongSting), reed = Joined(1);
            int id = Carried(reed);
            Play(1);
            float at = Mobs[id].X;
            int first = Dummy(at - 1, 30), other = Dummy(at - 4);
            Move(wick, at - 6.5f);
            Fight(0.1);
            StingAt(wick, first);
            Assert.AreEqual(HitTarget.Mob(first), host.Weapons.Stings.All.Single().Target);
            host.MobBeaten(first, new int[0], host.Rolls, host.Luck);
            Assert.AreEqual(HitTarget.Mob(other), host.Weapons.Stings.All.Single().Target);
            Assert.AreEqual(MobAct.Follows, Mobs[id].Act);
        }

        [Test]
        public void LettersMeetCamelSpitThatFliesStraightPastAnAddressAndStillSlows()
        {
            Pc spitter = Spitter(2), wick = Poster(true, 160.5f);
            Sky his = SkyOf(wick), theirs = SkyOf(spitter);
            HitTarget mob = HitTarget.Mob(Dummy(164));
            Fight(0.1);
            Stabs(wick, mob, ItemKind.ReturnedPost);
            Fight(0.5);
            CollectionAssert.IsEmpty(Shoots(theirs, -1, ItemKind.CamelSpit).Aims);
            Fight(0.6);
            int health = Mobs[mob.Number].Health;
            Shoots(theirs, -1, ItemKind.CamelSpit, forged: mob);
            Fight(0.1);
            CollectionAssert.IsEmpty(his.Heard.Last().Aims);
            Fight(0.5);
            Assert.AreEqual(health, Mobs[mob.Number].Health);

            SpitAt(spitter, mob);
            double until = Mobs[mob.Number].Lasting.SlowedUntil;
            Assert.Greater(until, now);
            Stabs(wick, mob, ItemKind.ReturnedPost);
            Fight(0.5);
            health = Mobs[mob.Number].Health;
            CollectionAssert.AreEqual(new[] { mob }, Shoots(his, -1).Aims);
            FlyAll(1.5, his);
            Assert.AreEqual((health - 14, until), (Mobs[mob.Number].Health, Mobs[mob.Number].Lasting.SlowedUntil));
        }

        // ---- The Other Boot

        [Test]
        public void LettersMeetAKickThatEndsHisPeaceAndPushesHim()
        {
            Pc wick = Kicker(true, 176.5f), reed = Joined(1);
            int id = Carried(reed);
            Move(reed, 175.5f);
            Fight(2);
            List<LetterPlace> ends = EndsOf(reed);
            Mobs.Set(id, Mobs[id].At(178, Ground + 0.9f, false));
            Kicks(wick, id);
            Fight(0.3);
            Assert.AreEqual((60, MobAct.Goes), (Mobs[id].Health, Mobs[id].Act));
            CollectionAssert.AreEqual(new[] { LetterPlace.Lost }, ends);
            Assert.IsTrue(pushes.Single().Push.Right, "away from the kicker");
            Assert.AreEqual(id, pushes.Single().Mob);
            Fight(0.8);
            Assert.AreEqual(44, Mobs[id].Health, "an enemy again, also for the boot that falls");
        }

        [Test]
        public void LettersMeetAFallingBootThatLeavesThemAndThePeaceAlone([Values] bool playedAgain)
        {
            Pc wick = Kicker(true, 176.5f), reed = Joined(1);
            int id = Carried(reed);
            Move(reed, 175.5f);
            Fight(2);
            int other = Dummy(178.2f);
            Mobs.Set(id, Mobs[id].At(177.9f, Ground + 0.9f, false));
            if (playedAgain)
                host.DropsBoot(9, 177.9f, Ground + 0.4f, 16);
            else
                Kicks(wick);
            Fight(1.1);
            Assert.AreEqual(60_000 - 16, Mobs[other].Health, "it came down there");
            Assert.AreEqual((70, MobAct.Follows, true), (Mobs[id].Health, Mobs[id].Act, host.CarriesLetter(1)));
        }

        [Test]
        public void LettersMeetTheBootWhereTheyLieAndStay()
        {
            Pc wick = Kicker(true), reed = Joined(1);
            int id = LosesALetter();
            LostLetter letter = LetterOf(id).Value;
            Move(wick, letter.At.X - 0.9f);
            Fight(0.1);
            Kicks(wick);
            Fight(1.2);
            Assert.AreEqual(letter, LetterOf(id));
            Takes(reed, id);
        }
    }
}
