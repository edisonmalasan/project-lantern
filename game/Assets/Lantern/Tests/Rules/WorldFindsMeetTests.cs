using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // Where the worn finds (#87) meet Ten Drops and the pond heads (#74), and both meet the letters, the bed of one's own,
    // The Other Boot, Hard Head and loose ground.
    public sealed partial class WorldMessagesTests
    {
        // ---- One Mob under several weapons

        // Player 2 has just taken the letter of a Postman who is on his way up.
        private (Pc Reed, Pc Friend, int Postman) ThrownUpAndRobbed()
        {
            Pc friend = Joined(2, 158.5f), reed = WithHead(PondHead.Springy);
            int id = LosesALetter();
            Mobs.Set(id, Mobs[id].At(162, Ground + 0.9f, false));
            Move(friend, LetterOf(id).Value.At.X + 0.5f);
            Play(0.3);
            Hit(reed, SwingPond(reed, Springy), HitTarget.Mob(id));
            Assert.IsTrue(host.IsSprung(id));
            Assert.AreEqual(Refusal.None, friend.Guest.TakeLetter(id, friend.Body));
            Play(0.2);
            Assert.AreEqual((true, true), (host.CarriesLetter(2), host.IsSprung(id)));
            return (reed, friend, id);
        }

        [Test]
        public void FindsMeetThePostmanWhoComesDownFromASpringBeforeHeFollows()
        {
            (_, _, int id) = ThrownUpAndRobbed();
            Assert.AreEqual((MobAct.Rests, 162f), (Mobs[id].Act, Mobs[id].X), "the spring alone moves him");
            Assert.Greater(Mobs[id].Y, Ground + 3f);
            Play(1);
            Assert.AreEqual((false, MobAct.Follows, true), (host.IsSprung(id), Mobs[id].Act, host.CarriesLetter(2)));
        }

        [Test]
        public void FindsMeetThePostmanWhomASpringLetsGoOfBeforeHeBows()
        {
            (_, Pc friend, int id) = ThrownUpAndRobbed();
            var letGo = new List<int>();
            host.MobLetGo += letGo.Add;
            Move(friend, LetterOf(id).Value.Door.X + 1);
            for (int i = 0; i < 20 && host.CarriesLetter(2); i++)
                PlayATick();
            Assert.AreEqual((false, MobAct.Bows), (host.IsSprung(id), Mobs[id].Act));
            CollectionAssert.AreEqual(new[] { id }, letGo);
            float high = Mobs[id].Y;
            Ticks(10);
            Assert.AreEqual((MobAct.Bows, high), (Mobs[id].Act, Mobs[id].Y), "only his own code moves him now");
            Play(1.5);
            Assert.IsFalse(Mobs.Has(id));
        }

        [Test]
        public void FindsMeetThePostmanWhomARollingHeadPassesWhileHeIsAtPeace()
        {
            Pc friend = Joined(2, 158.5f), reed = WithHead(PondHead.Round);
            int id = Carried(friend);
            Move(friend, 163.5f);
            Mobs.Set(id, Mobs[id].At(163, Ground + 0.9f, false));
            int behind = Dummy(165);
            int health = Mobs[id].Health;
            SwingPond(reed, RoundHead);
            Fight(1.2);
            Assert.AreEqual(60_000 - 36, Mobs[behind].Health);
            Assert.AreEqual((health, true), (Mobs[id].Health, host.CarriesLetter(2)));
        }

        [Test]
        public void FindsMeetOnOneMobAndAKickASpringAndADashMoveItOneAtATime()
        {
            Pc wick = KickerWearing(ItemKind.HardHead), reed = WithHead(PondHead.Springy);
            int mob = Dummy(161.6f);
            Kicks(wick, mob);
            Assert.AreEqual(1, pushes.Count);
            Hit(reed, SwingPond(reed, Springy), HitTarget.Mob(mob));
            Assert.IsFalse(host.IsSprung(mob), "the kick has just pushed it");
            Fight(2.1);
            Hit(reed, SwingPond(reed, Springy), HitTarget.Mob(mob));
            Assert.IsTrue(host.IsSprung(mob));
            DashHead(wick);
            Assert.AreEqual(1, pushes.Count, "nobody pushes it out of the spring");
            Assert.IsFalse(host.MayTakeAlong(mob, wick.Player));
            Fight(1);
            Assert.IsFalse(host.IsSprung(mob));
            DashHead(wick);
            Assert.AreEqual(1, pushes.Count, "the spring counts as a push");
            Fight(1.2);
            DashHead(wick);
            Assert.AreEqual(2, pushes.Count);
        }

        [Test]
        public void FindsMeetOnOneMobAndARollingHeadLeavesThePushToTheDash()
        {
            Pc wick = KickerWearing(ItemKind.HardHead), reed = WithHead(PondHead.Round);
            int mob = Dummy(161.8f);
            SwingPond(reed, RoundHead);
            Fight(0.5);
            Assert.AreEqual((60_000 - 36, 0), (Mobs[mob].Health, pushes.Count));
            DashHead(wick);
            Assert.AreEqual(1, pushes.Count);
            Fight(0.8);
            Assert.AreEqual(60_000 - 36, Mobs[mob].Health, "one roll, one hit");
        }

        // ---- Going home

        [Test]
        public void FindsMeetGoingHomeAndFeetAndFuseTravelOnTheirOwnClocks([Values] bool local)
        {
            Spot bed = HouseBedAt(165);
            LampAt(175);
            Pc reed = WearingFinds(local, ItemKind.Latchkey, ItemKind.FeltSoles, ItemKind.SpareFuse), wick = Joined(2, 158.5f);
            SleepsIn(reed, bed);
            Assert.IsTrue(host.Hurt(1, 10, HurtFrom.NoArmourHelps));
            host.GiveLight(1, 9);
            Play(4.2);
            reed.Guest.Heal(reed.Body);
            Play(1.2);
            Assert.AreEqual(Life(1).Most, Life(1).Health);
            Assert.AreEqual(HomeResult.Bed, HomeAnswers(reed));
            SendHeld(reed);
            Play(3);
            AssertAt(167.5f, reed.Body);
            foreach (Pc pc in pcs)
            {
                Assert.IsTrue(pc.Guest.SilentFeet(1), $"player {pc.Player}");
                Assert.AreEqual(2 * ReachOf(pc, reed, now + 5), ReachOf(pc, reed, now), 0.01f, $"player {pc.Player}: coming home puts out no fuse");
            }
            Play(2);
            foreach (Pc pc in pcs)
                Assert.AreEqual(ReachOf(pc, reed, now + 5), ReachOf(pc, reed, now), $"player {pc.Player}: nor does it give a new one");
        }

        [Test]
        public void FindsMeetGoingHomeAndTheCoatKeepsItsTimeThere()
        {
            LampAt(175);
            Pc reed = WearingFinds(true, ItemKind.OneMoreCoat);
            Play(17.5);
            Assert.AreEqual(HomeResult.Lamp, HomeAnswers(reed));
            SendHeld(reed);
            Play(3.2);
            AssertAt(176.5f, reed.Body);
            int before = Life(1).Health;
            Assert.IsTrue(host.Hurt(1, 21, HurtFrom.NoArmourHelps));
            Assert.AreEqual(before - 11, Life(1).Health);
        }

        [Test]
        public void FindsMeetGoingHomeAndNobodyBeginsItOnTheSecondKnot([Values] bool local)
        {
            LampAt(180);
            Pc reed = WearingFinds(local, ItemKind.SecondKnot);
            var (id, bat) = StuckBat();
            Assert.AreEqual(HomeResult.Lamp, HomeAnswers(reed));
            Holds(reed, ThreadEnd.OnMob(id));
            Assert.AreEqual((HomeResult.Thread, false), (reed.Guest.HomeAnswer, reed.Guest.HomeRing));

            RestBat(id, bat, 20);
            Play(0.2);
            Assert.IsNotNull(Knot(reed, now));
            HomeKey(reed, false);
            Assert.AreEqual(HealUse.None, HomeKey(reed), "it swings them as a thread does");
            Assert.IsFalse(reed.Guest.HomeRing);

            Play(0.4);
            Assert.IsNull(Knot(reed, now));
            Assert.AreEqual(HomeResult.Lamp, HomeAnswers(reed));
        }

        // ---- Ten Drops

        [Test]
        public void FindsMeetTenDropsAndAHalvedHitPutsThemOutToo()
        {
            ARoomToSwingIn();
            SavedCharacter who = Armed(ItemKind.TenDrops, ItemKind.OneMoreCoat);
            Assert.IsTrue(who.Bag.Wear(11, ItemKind.OneMoreCoat));
            Pc reed = JoinedHere(1, 160.5f, who);
            reed.Guest.ReadyDrops(true, reed.Body);
            TickAt(18);
            reed.Guest.Hold(OnHook, reed.Body);
            TickAt(20.1);
            Assert.AreEqual(5, reed.Guest.LitDrops);
            int most = Life(1).Health;
            Assert.IsTrue(host.Hurt(1, 21, HurtFrom.NoArmourHelps));
            Assert.AreEqual((most - 11, 0), (Life(1).Health, reed.Guest.LitDrops));
            TickAt(20.3);
            Assert.AreEqual(0, reed.Guest.LitDrops);
            TickAt(22);
            Assert.AreEqual(5, reed.Guest.LitDrops);
            Assert.IsTrue(host.Hurt(1, 21, HurtFrom.NoArmourHelps));
            Assert.AreEqual((most - 32, 0), (Life(1).Health, reed.Guest.LitDrops), "the Coat has only begun again");
        }

        [Test]
        public void FindsMeetTenDropsAndAnOlderEndingOfTheThreadPutsNoneOut()
        {
            (Pc reed, _) = HangsWithDrops();
            reed.Guest.LetGo(reed.Body);
            Play(0.5);
            byte[] ending = reed.ToGuest.Sent.Last(b => b[0] == 79 && BitConverter.ToInt32(b, 1) == 1);
            Toss(reed, 10);
            Play(1.6);
            Holds(reed, OnHook);
            reed.Guest.Hear(ending);
            Assert.AreEqual(OnHook, reed.Guest.Held);
            Assert.IsTrue(reed.Guest.Threads.ContainsKey(1));
            Play(0.7);
            int lit = reed.Guest.LitDrops;
            Assert.Greater(lit, 0);
            reed.Guest.Hear(ending);
            Assert.AreEqual(lit, reed.Guest.LitDrops);
            Play(1.5);
            Assert.AreEqual((5, OnHook), (reed.Guest.LitDrops, host.ThreadOf(1)));
        }

        // Only a shot that follows an address goes on as a straight one.
        [Test]
        public void FindsMeetReturnedPostAndDropsThatWentOutFlyNoOtherWay()
        {
            (Pc reed, _) = HangsWithDrops();
            Play(3);
            reed.Guest.LetGo(reed.Body);
            Play(0.5);
            var straight = new List<Blow>();
            reed.Guest.ShotFliesStraight += straight.Add;
            Toss(reed, 15);
            Assert.IsTrue(host.Hurt(1, 1, HurtFrom.NoArmourHelps));
            Play(0.6);
            Assert.AreEqual(0, reed.Guest.LitDrops);
            Assert.IsEmpty(straight);
        }

        // ---- Hidden wear, and digging

        [Test]
        public void FindsMeetHatAndSkatesAndBootsUnderOneCloakAndAllGoOnWorking([Values] bool local)
        {
            for (int x = 155; x < 166; x++)
                truth[new Spot(x, Ground - 1)] = new Block(BlockKind.Ice);
            Pc reed = WearingFinds(local, ItemKind.ParasolHat, ItemKind.ThumbSkates, ItemKind.BouncingBoots), wick = Joined(2, 158.5f);
            foreach (Pc pc in pcs)
                Assert.IsFalse(pc.Guest.WornBy(1).Keys.Any(place => place.Kind == WearKind.Accessory), $"player {pc.Player}");
            Assert.AreEqual(10f, reed.Guest.FallLimit(20f, up: true, dashing: false, forced: false));
            Assert.AreEqual((false, true), (reed.Guest.IsOnIce(reed.Body), wick.Guest.IsOnIce(reed.Body)));
            reed.Guest.LandingJump(Aloft(reed, 6), now, false, false);
            reed.Guest.LandingJump(Aloft(reed, 1), now + 1, false, true);
            Assert.AreEqual(4, reed.Guest.LandingJump(reed.Body, now + 1.1, true, false), "slow under the hat, and as high");
        }

        [Test]
        public void FindsMeetSandUnderABedAndADoorAndOnlyTheSandIsDoubled()
        {
            Spot bed = HouseBedAt(165), underBed = new Spot(165, Ground - 1), underDoor = new Spot(162, Ground - 1);
            truth[underBed] = truth[underDoor] = new Block(BlockKind.Sand);
            objects.Put(new WorldObject(new Thing(ItemKind.Door), new Spot(162, Ground)));
            Pc reed = WearingFinds(true, ItemKind.BucketAndSpade, ItemKind.DirtyFingernails);
            WalkTo(reed, 163.5f);
            foreach (Spot under in new[] { underBed, underDoor })
            {
                Assert.AreEqual(Refusal.None, reed.Guest.Dig(under, reed.Body));
                Play(1);
            }
            Assert.IsNull(objects[bed]);
            Assert.IsNull(objects[new Spot(162, Ground)]);
            int Lie(ItemKind kind) => loose.Ids.Where(id => loose[id].Kind == kind).Sum(id => loose[id].Count);
            Assert.AreEqual((4, 1, 1), (Lie(ItemKind.Sand), Lie(ItemKind.HouseBed), Lie(ItemKind.Door)));
        }

        // The second of the two is gone already when a change of the bag comes. That is no other speed.
        [Test]
        public void FindsMeetAFriendWhoDigsTheUpperOfTwoAndTheSwingGoesOn()
        {
            Set(162, Ground, BlockKind.Silt);
            Set(162, Ground + 1, BlockKind.Silt);
            Pc reed = WearingFinds(false, ItemKind.DirtyFingernails);
            var hand = new WorldHand(reed.Guest, reed.Character);
            HandInput dig = Point(162.5f, Ground + 0.5f, use: true);
            Use(hand, reed, dig, 0.18);
            Undercut(162, Ground + 1);
            Play(0.4);
            Assert.AreEqual(BlockKind.None, reed.Guest.World[new Spot(162, Ground + 1)].Kind);
            HostsBag(reed).Put(20, new Stack(ItemKind.Brick, 1));
            Play(0.4);
            Assert.AreEqual(ItemKind.Brick, reed.Character.Bag[20].Kind);
            Use(hand, reed, dig, 0.12);
            Play(0.3);
            Assert.AreEqual(BlockKind.None, KindAt(162, Ground));
        }

        // ---- What the page of the worn finds asked

        [Test]
        public void FindsMeetTheOpenSkyWhereRoundEyesShowNothing([Values(Light.DaylightInTheBright, Light.DaylightInTheDim)] int daylight)
        {
            truth.SkyFrom = Ground;
            Pc reed = WearingFinds(true, ItemKind.RoundEyes);
            int mob = Dummy(163, up: 0.4f);
            Play(0.4);
            var view = new Picture(162, Ground + 1);
            bool Outlined()
            {
                var picture = new LightPicture(truth);
                picture.Update(view, Array.Empty<ShiningPlayer>(), Array.Empty<LightSource>(), daylight);
                return reed.Guest.Outlines(mob, reed.Body, view, picture, now);
            }
            Assert.IsFalse(Outlined());
            // The same place deep down.
            truth.SkyFrom = 300;
            Assert.IsTrue(Outlined());
        }

        [Test]
        public void TheShoppingListSaysWhyItHasNoNames([Values] bool local)
        {
            truth.Fix(LandKind.SunkCity, new Area(140, Ground - 20, 40, 40));
            Pc reed = WearingFinds(local, ItemKind.ShoppingList);
            var shown = new LandShown(reed.Guest.World, reed.Guest.Objects, local ? null : reed.Guest.Ground);
            Assert.AreEqual(ShoppingSays.NotKnownYet, reed.Guest.ShoppingSays(shown));
            shown.Look(new Spot(160, Ground));
            Assert.AreEqual(ShoppingSays.Names, reed.Guest.ShoppingSays(shown));
            foreach (MobKind kind in new[] { MobKind.Trundler, MobKind.WickSnipper, MobKind.Downpipe, MobKind.MothLamp, MobKind.ButtonThief, MobKind.SiltDiver })
                host.MobBeaten(Mobs.Add(new MobState(kind, 162, Ground + 0.5f, true)), new[] { 1 }, new Rolls(_ => 0), _ => 0);
            Play(0.5);
            Assert.AreEqual(ShoppingSays.MetEverybody, reed.Guest.ShoppingSays(shown));
            Assert.AreEqual(Refusal.None, reed.Guest.TakeOff(Accessory(0), reed.Body));
            Play(0.5);
            Assert.AreEqual(ShoppingSays.Nothing, reed.Guest.ShoppingSays(shown), "in the bag only");
        }

        [Test]
        public void TheShoppingListSaysNothingToAGhost()
        {
            Pc reed = WearingFinds(true, ItemKind.ShoppingList);
            Joined(2, 163.5f);
            var shown = new LandShown(truth, objects);
            Assert.IsTrue(host.Hurt(1, 200, HurtFrom.NoArmourHelps));
            Assert.AreEqual(ShoppingSays.Nothing, reed.Guest.ShoppingSays(shown));
        }
    }
}
