using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
        private Refusal AskAnswer(Pc pc, Refusal sent)
        {
            Assert.AreEqual(Refusal.None, sent, "nothing was sent");
            Play(0.5);
            return pc.ToGuest == null ? Refusal.None : (Refusal)pc.ToGuest.Sent.Last(message => message[0] == TellsAnswer)[5];
        }

        // Slice 1: Turnip Grin and Wooden Head (#3H.2).

        [Test]
        public void ACostumeMaskHidesOnlyItsPlaceAndNotAnotherCopyOrTheHat([Values] bool local)
        {
            SavedCharacter who = With(new Stack(ItemKind.TurnipGrin, 1), new Stack(ItemKind.TurnipGrin, 1),
                new Stack(ItemKind.WoodenHead, 1));
            Pc reed = local ? JoinedHere(1, 160.5f, who) : Joined(1, character: who);
            Pc friend = Joined(2, 163.5f);

            for (int place = 10; place <= 12; place++)
                Assert.AreEqual(Refusal.None, AskAnswer(reed, reed.Guest.Wear(place, reed.Body)));

            Assert.AreEqual(0, HostsBag(reed).ArmourPoints);
            foreach (Pc pc in new[] { reed, friend })
            {
                IReadOnlyDictionary<WearPlace, Thing> shown = pc.Guest.WornBy(1);
                Assert.AreEqual((true, true), pc.Guest.CostumesOf(1));
                Assert.AreEqual(2, shown.Values.Count(thing => thing.Kind == ItemKind.TurnipGrin));
                Assert.AreEqual(1, shown.Values.Count(thing => thing.Kind == ItemKind.WoodenHead));
            }

            Assert.AreEqual(Refusal.None, AskAnswer(reed, reed.Guest.HideWear(Accessory(0), true, reed.Body)));
            Assert.IsTrue(HostsBag(reed).IsWearing(ItemKind.TurnipGrin));
            foreach (Pc pc in new[] { reed, friend })
            {
                IReadOnlyDictionary<WearPlace, Thing> shown = pc.Guest.WornBy(1);
                Assert.AreEqual((true, true), pc.Guest.CostumesOf(1));
                Assert.AreEqual(1, shown.Values.Count(thing => thing.Kind == ItemKind.TurnipGrin));
                Assert.AreEqual(ItemKind.TurnipGrin, shown[Accessory(1)].Kind);
                Assert.AreEqual(ItemKind.WoodenHead, shown[Accessory(2)].Kind);
            }

            Assert.AreEqual(Refusal.None, AskAnswer(reed, reed.Guest.HideWear(Accessory(1), true, reed.Body)));
            foreach (Pc pc in new[] { reed, friend })
            {
                IReadOnlyDictionary<WearPlace, Thing> shown = pc.Guest.WornBy(1);
                Assert.AreEqual((false, true), pc.Guest.CostumesOf(1));
                Assert.AreEqual(0, shown.Values.Count(thing => thing.Kind == ItemKind.TurnipGrin));
                Assert.AreEqual(ItemKind.WoodenHead, shown[Accessory(2)].Kind);
            }
        }

        // Slice 2: Shopping List (#3H.2).

        [Test]
        public void ShoppingListUpdatesPrivatelyWhenOneFriendMeetsAMobInSunkCity([Values] bool local)
        {
            truth.Fix(LandKind.SunkCity, new Area(140, Ground - 20, 40, 40));
            var spot = new Spot(160, Ground);

            var emptyWorld = new World(40, 40);
            var emptyObjects = new WorldObjects(emptyWorld);
            var shownBefore = new LandShown(emptyWorld, emptyObjects, new ArrivedChunks(emptyWorld, emptyObjects));
            Assert.IsEmpty(ShoppingList.Of(shownBefore.Look(new Spot(20, 20)), new Met()), "none before that land arrives");

            SavedCharacter Reader() => With(new Stack(ItemKind.ShoppingList, 1));
            Pc reed = local ? JoinedHere(1, 160.5f, Reader()) : Joined(1, character: Reader());
            Pc friend = Joined(2, 163.5f, Reader());
            var shownReed = new LandShown(reed.Guest.World, reed.Guest.Objects, local ? null : reed.Guest.Ground);
            var shownFriend = new LandShown(friend.Guest.World, friend.Guest.Objects, friend.Guest.Ground);
            Assert.AreEqual(Refusal.None, AskAnswer(friend, friend.Guest.Wear(10, friend.Body)));
            Assert.IsEmpty(friend.Guest.StillToMeet(shownFriend), "none before the first look");
            shownReed.Look(spot);
            shownFriend.Look(spot);
            Assert.IsEmpty(reed.Guest.StillToMeet(shownReed), "in the bag only");
            Assert.AreEqual(Refusal.None, AskAnswer(reed, reed.Guest.Wear(10, reed.Body)));
            Assert.AreEqual(Refusal.None, AskAnswer(reed, reed.Guest.HideWear(Accessory(0), true, reed.Body)));

            CollectionAssert.AreEqual(
                new[] { MobKind.Trundler, MobKind.WickSnipper, MobKind.Downpipe },
                reed.Guest.StillToMeet(shownReed));
            CollectionAssert.AreEqual(
                new[] { MobKind.Trundler, MobKind.WickSnipper, MobKind.Downpipe },
                friend.Guest.StillToMeet(shownFriend));

            int mob = Mobs.Add(new MobState(MobKind.Trundler, 162, Ground + 0.5f, true));
            host.MobBeaten(mob, new[] { 1 }, new Rolls(_ => 0), _ => 0);
            Play(0.5);

            CollectionAssert.AreEqual(
                new[] { MobKind.WickSnipper, MobKind.Downpipe, MobKind.MothLamp },
                reed.Guest.StillToMeet(shownReed));
            CollectionAssert.AreEqual(
                new[] { MobKind.Trundler, MobKind.WickSnipper, MobKind.Downpipe },
                friend.Guest.StillToMeet(shownFriend));

            foreach (MobKind rest in new[] { MobKind.WickSnipper, MobKind.Downpipe, MobKind.MothLamp, MobKind.ButtonThief, MobKind.SiltDiver })
            {
                int next = Mobs.Add(new MobState(rest, 162, Ground + 0.5f, true));
                host.MobBeaten(next, new[] { 1 }, new Rolls(_ => 0), _ => 0);
            }
            Play(0.5);

            Assert.IsEmpty(reed.Guest.StillToMeet(shownReed));
            CollectionAssert.AreEqual(
                new[] { MobKind.Trundler, MobKind.WickSnipper, MobKind.Downpipe },
                friend.Guest.StillToMeet(shownFriend));

            Assert.IsTrue(host.Hurt(2, 100, HurtFrom.NoArmourHelps));
            Play(0.3);
            Assert.IsEmpty(friend.Guest.StillToMeet(shownFriend), "a Ghost keeps the picture only");
        }

        // Slice 3: Dirty Fingernails (#3H.2).

        [Test]
        public void DirtyFingernailsSpeedsHandAndFriendViewAndRestartsWhenRateChanges()
        {
            Set(162, 150, BlockKind.Silt);
            Set(162, 151, BlockKind.MeadowSoil);
            Set(163, 150, BlockKind.Stone);
            (Pc reed, WorldHand hand) = Handed((10, new Stack(ItemKind.DirtyFingernails, 1)),
                (11, new Stack(ItemKind.DirtyFingernails, 1)));
            Pc wick = Joined(2, 158.5f);

            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.Wear(10, reed.Body)));
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.Wear(11, reed.Body)));

            // Two-Spot column takes the slower Spot (MeadowSoil: 1 / 1.875).
            Use(hand, reed, Point(162.5f, 150.5f, use: true), 0.04);
            Assert.AreEqual(1.0 / 1.875, hand.Duration, 0.0001);

            // Taking off the second copy keeps the faster swing running; taking off the last restarts it at 2/3 s.
            Assert.AreEqual(Refusal.None, reed.Guest.TakeOff(Accessory(0), reed.Body));
            Use(hand, reed, Point(162.5f, 150.5f, use: true), 0.2);
            HandPicture seen = WatchHand(wick);
            Assert.AreEqual(1.0 / 1.875, hand.Duration, 0.0001, "still worn in the other place");
            Assert.AreEqual(hand.Duration, seen.Duration, 0.0001);
            Assert.AreEqual(hand.Progress, seen.Progress, 0.001);

            Assert.AreEqual(Refusal.None, reed.Guest.TakeOff(Accessory(1), reed.Body));
            Use(hand, reed, Point(162.5f, 150.5f, use: true), 0.22);
            Assert.AreEqual(2.0 / 3, hand.Duration, 0.0001);
            Assert.Less(hand.Progress, 0.4, "restarted when rate changed");
            Assert.AreEqual(BlockKind.MeadowSoil, KindAt(162, 151), "unfinished swing did not finish early");

            // Only the time since confirmation counts towards the new swing.
            Use(hand, reed, Point(162.5f, 150.5f, use: true), hand.Duration * (1 - hand.Progress) + Tick);
            Play(0.5);
            Assert.AreEqual(BlockKind.None, KindAt(162, 150));
            Assert.AreEqual(BlockKind.None, KindAt(162, 151));

            // Ordinary stone stays at 2/3 s even while wearing Dirty Fingernails.
            int nails = Enumerable.Range(1, Bag.Places - 1).First(i => reed.Character.Bag[i].Kind == ItemKind.DirtyFingernails);
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.Wear(nails, reed.Body)));
            Use(hand, reed, Point(163.5f, 150.5f, use: true), 0.3);
            Assert.AreEqual(2.0 / 3, hand.Duration, 0.0001);
            Assert.AreEqual(2.0 / 3, WatchHand(wick).Duration, 0.0001);
        }

        [Test]
        public void DirtyFingernailsLetHonestFastDiggingThrough([Values] bool local)
        {
            for (int x = 161; x <= 170; x++)
            {
                truth[new Spot(x, Ground - 1)] = new Block(BlockKind.Silt);
                truth[new Spot(x, Ground - 2)] = default(Block).Placed(BlockKind.MeadowSoil);
            }
            SavedCharacter who = With(new Stack(ItemKind.BellPick, 1), new Stack(ItemKind.DirtyFingernails, 1));
            Pc reed = local ? JoinedHere(1, 165.5f, who) : Joined(1, 165.5f, who);
            var hand = new WorldHand(reed.Guest, reed.Character);
            var refused = new List<Refusal>();
            reed.Guest.HostRefused += refused.Add;
            Assert.AreEqual(Refusal.None, AskAnswer(reed, reed.Guest.Wear(10, reed.Body)));
            Assert.AreEqual(Refusal.None, AskAnswer(reed, reed.Guest.Wear(11, reed.Body)));

            for (int x = 163; x <= 167; x++)
            {
                Use(hand, reed, Point(x + 0.5f, Ground - 0.5f, use: true), 0.44);
                Use(hand, reed, new HandInput(), Tick);
            }
            Play(0.5);
            CollectionAssert.IsEmpty(refused, "honest fast digging at 150 ms is never refused");
            for (int x = 163; x <= 167; x++)
                Assert.AreEqual(BlockKind.None, KindAt(x, Ground - 1));
        }

        // Locate the charge for one loose Spot to within 10 microseconds using only accepted digs.
        // Twelve stone Spots cost 12 / (1.5 * 1.75 * 3) seconds. The Host starts with 1.5 seconds saved.
        [Test]
        public void DirtyFingernailsChangeTheHostsChargeForOneLooseSpot([Values] bool worn, [Values] bool enough)
        {
            var silt = new Spot(160, Ground - 1);
            truth[silt] = new Block(BlockKind.Silt);
            Pc reed = JoinedHere(1, 160.5f, With(new Stack(ItemKind.DirtyFingernails, 1)));
            if (worn)
                Assert.AreEqual(Refusal.None, reed.Guest.Wear(10, reed.Body));
            Assert.AreEqual(Refusal.None, reed.Guest.Dig(silt, reed.Body));
            Assert.AreEqual(BlockKind.None, truth[silt].Kind);

            var stone = (from x in Enumerable.Range(158, 4)
                         from y in Enumerable.Range(Ground - 4, 3)
                         select new Spot(x, y)).ToArray();
            foreach (Spot spot in stone.Take(11))
            {
                Assert.AreEqual(Refusal.None, reed.Guest.Dig(spot, reed.Body));
                Assert.AreEqual(BlockKind.None, truth[spot].Kind);
            }
            double charge = worn ? 1.0 / 18 : 1.0 / 15.75;
            now += 12 / 7.875 + charge - 1.5 + (enough ? 0.000009 : -0.000009);
            host.Tick(now);
            Assert.AreEqual(Refusal.None, reed.Guest.Dig(stone.Last(), reed.Body));
            Assert.AreEqual(enough ? BlockKind.None : BlockKind.Stone, truth[stone.Last()].Kind);
        }

        [Test]
        public void DirtyFingernailsLoseAnUnfinishedDigAtHomeAndCannotSwingAsAGhost()
        {
            LampAt(164);
            Set(163, Ground, BlockKind.Silt);
            var who = With(new Stack(ItemKind.DirtyFingernails, 1));
            Assert.IsTrue(who.Bag.Wear(10, ItemKind.DirtyFingernails));
            Pc reed = JoinedHere(1, 160.5f, who);
            Joined(2, 170.5f);
            var hand = new WorldHand(reed.Guest, who);
            HandInput dig = Point(163.5f, Ground + 0.5f, use: true);
            Use(hand, reed, dig, 0.18);
            Assert.Greater(hand.Progress, 0);
            Assert.AreEqual(HealUse.Begin, HomeKey(reed));
            SendHeld(reed);
            Play(3.2);
            Assert.AreEqual(HomeResult.Arrived, reed.Guest.HomeAnswer);
            Use(hand, reed, dig, 0.12);
            Assert.AreEqual(BlockKind.Silt, KindAt(163, Ground));
            Assert.Greater(hand.Progress, 0);
            Assert.IsTrue(host.Hurt(1, 100, HurtFrom.NoArmourHelps));
            Assert.AreEqual(LifeState.Ghost, Life(1).State);
            Use(hand, reed, dig, 0.04);
            Assert.AreEqual(0, hand.Progress);
        }

        [Test]
        public void DirtyFingernailsOffAndOnBetweenHandStepsRestartsTheSwing([Values] bool local)
        {
            Set(162, Ground, BlockKind.Silt);
            Pc reed = WearingFinds(local, ItemKind.DirtyFingernails);
            Pc wick = Joined(2, 158.5f);
            var hand = new WorldHand(reed.Guest, reed.Character);
            HandInput dig = Point(162.5f, Ground + 0.5f, use: true);
            Use(hand, reed, dig, 0.18);
            Assert.AreEqual(0.18 * 3.75, hand.Progress, 0.0001);

            Assert.AreEqual(Refusal.None, reed.Guest.TakeOff(Accessory(0), reed.Body));
            if (!local)
                Play(0.3);
            int place = Enumerable.Range(1, Bag.Places - 1).Single(i => reed.Character.Bag[i].Kind == ItemKind.DirtyFingernails);
            Assert.AreEqual(Refusal.None, reed.Guest.Wear(place, reed.Body));
            if (!local)
                Play(0.3);
            Assert.IsTrue(reed.Character.Bag.IsWearing(ItemKind.DirtyFingernails));

            Use(hand, reed, dig, 0.12);
            for (int i = 0; i < 5; i++)
                PlayATick();
            Assert.AreEqual(BlockKind.Silt, KindAt(162, Ground));
            Assert.AreEqual(0.12 * 3.75, hand.Progress, 0.0001);
            Assert.AreEqual(0.22 * 3.75, WatchHand(wick).Progress, 0.0001);
            Use(hand, reed, dig, 0.16);
            Play(0.3);
            Assert.AreEqual(BlockKind.None, KindAt(162, Ground));
        }

        [TestCase("hide")]
        [TestCase("spare")]
        [TestCase("swap")]
        [TestCase("slower stone")]
        public void DirtyFingernailsKeepTheSwingWhenItsRateNeverChanged(string change)
        {
            Set(162, Ground, BlockKind.Silt);
            if (change == "slower stone")
                Set(162, Ground + 1, BlockKind.Stone);
            var who = With(new Stack(ItemKind.DirtyFingernails, 1),
                new Stack(new Thing(ItemKind.DirtyFingernails, colour: 1), 1));
            Assert.IsTrue(who.Bag.Wear(10, ItemKind.DirtyFingernails));
            if (change == "spare")
                Assert.IsTrue(who.Bag.Wear(11, who.Bag[11].Thing));
            Pc reed = JoinedHere(1, 160.5f, who);
            var hand = new WorldHand(reed.Guest, who);
            HandInput dig = Point(162.5f, Ground + 0.5f, use: true);
            Use(hand, reed, dig, 0.18);
            if (change == "hide")
                Assert.AreEqual(Refusal.None, reed.Guest.HideWear(Accessory(0), true, reed.Body));
            else if (change == "swap")
                Assert.AreEqual(Refusal.None, reed.Guest.Wear(11, reed.Body, Accessory(0)));
            else
                Assert.AreEqual(Refusal.None, reed.Guest.TakeOff(Accessory(0), reed.Body));
            Use(hand, reed, dig, change == "slower stone" ? 0.5 : 0.12);
            Assert.AreEqual(BlockKind.None, KindAt(162, Ground));
        }

        [Test]
        public void DirtyFingernailsRestartWhenTheColumnGetsASlowerSecondSpot()
        {
            Set(162, Ground, BlockKind.Silt);
            Pc reed = WearingFinds(true, ItemKind.DirtyFingernails);
            var hand = new WorldHand(reed.Guest, reed.Character);
            HandInput dig = Point(162.5f, Ground + 0.5f, use: true);
            Use(hand, reed, dig, 0.18);
            Set(162, Ground + 1, BlockKind.MeadowSoil);
            Use(hand, reed, dig, 0.12);
            Assert.AreEqual(0.12 * 1.875, hand.Progress, 0.0001);
        }

        // Slice 4: Bucket and Spade (#3H.2).

        [Test]
        public void BucketAndSpadeDoublesOnlyNaturalUnlentLooseGroundAndNeverObjectsWallsOrFalls([Values] bool local)
        {
            Spot naturalSand = new Spot(162, Ground), onLamp = new Spot(163, Ground), wallSpot = new Spot(162, Ground - 1),
                secondSand = new Spot(163, Ground - 1), stoneSpot = new Spot(161, Ground - 1);
            truth[naturalSand] = new Block(BlockKind.Sand);
            truth[onLamp] = new Block(BlockKind.Sand);
            truth[wallSpot] = new Block(BlockKind.Sand, wall: WallKind.BuiltStone);
            truth[secondSand] = new Block(BlockKind.Sand);
            objects.Put(new WorldObject(ItemKind.Lamp, new Spot(163, Ground + 1)));

            SavedCharacter full = With(new Stack(ItemKind.BucketAndSpade, 1), new Stack(ItemKind.DirtyFingernails, 1),
                new Stack(ItemKind.RoundEyes, 1));
            Assert.IsTrue(full.Bag.Wear(10, ItemKind.BucketAndSpade));
            Assert.IsTrue(full.Bag.Wear(11, ItemKind.DirtyFingernails));
            Assert.IsTrue(full.Bag.Wear(12, ItemKind.RoundEyes));
            for (int place = 1; place < Bag.Places; place++)
                if (full.Bag[place].IsNothing)
                    full.Bag.Put(place, new Stack(ItemKind.Brick, 1));

            Pc reed = local ? JoinedHere(1, 160.5f, full) : Joined(1, 160.5f, full);
            Pc friend = Joined(2, 164.5f, With(new Stack(ItemKind.Sand, 2)));

            IReadOnlyList<Stack> LooseAt(Spot spot) =>
                loose.Ids.Where(id => loose.At(id) == spot).Select(id => loose[id]).ToList();

            // Both reach naturalSand; winner digs first -> one loose stack of 2 even with a full bag, friend's dig gets nothing.
            Assert.AreEqual(Refusal.None, reed.Guest.Dig(naturalSand, reed.Body));
            byte[] original = reed.ToHost?.Sent.Last();
            PlayATick();
            Assert.AreEqual(Refusal.None, friend.Guest.Dig(naturalSand, friend.Body));
            Play(0.5);
            CollectionAssert.AreEqual(new[] { new Stack(ItemKind.Sand, 2) }, LooseAt(naturalSand));
            CollectionAssert.AreEqual(LooseAt(naturalSand),
                friend.Guest.Loose.Values.Where(one => one.Spot == naturalSand).Select(one => one.Stack).ToList());
            Assert.IsEmpty(host.WhoIs(reed.Player).Owed.Things);

            // Place sand back and dig it again -> only 1.
            Assert.AreEqual(Refusal.None, friend.Guest.Place(10, naturalSand, BlockShape.Full, friend.Body, Nobody));
            Play(0.5);
            if (original != null)
                host.Hear(reed.Player, original);
            Assert.IsTrue(truth[naturalSand].IsPlaced, "a replay cannot dig its replacement");
            Assert.AreEqual(Refusal.None, reed.Guest.Dig(naturalSand, reed.Body));
            Play(0.5);
            CollectionAssert.AreEqual(new[] { new Stack(ItemKind.Sand, 2), new Stack(ItemKind.Sand, 1) }, LooseAt(naturalSand));

            // Dislodged object stays 1 while natural sand doubles; built wall stays 1; Firm stone stays 1.
            Assert.AreEqual(Refusal.None, reed.Guest.Dig(onLamp, reed.Body));
            Play(0.5);
            CollectionAssert.AreEqual(new[] { new Stack(ItemKind.Sand, 2) }, LooseAt(onLamp));
            CollectionAssert.AreEqual(new[] { new Stack(ItemKind.Lamp, 1) }, LooseAt(new Spot(163, Ground + 1)));

            Assert.AreEqual(Refusal.None, reed.Guest.Dig(wallSpot, reed.Body));
            Play(0.5);
            Assert.AreEqual(Refusal.None, reed.Guest.BreakWall(wallSpot, reed.Body));
            Play(0.5);
            CollectionAssert.AreEquivalent(new[] { new Stack(ItemKind.Sand, 2), new Stack(ItemKind.StoneWall, 1) }, LooseAt(wallSpot));

            Assert.AreEqual(Refusal.None, reed.Guest.Dig(stoneSpot, reed.Body));
            Play(0.5);
            CollectionAssert.AreEqual(new[] { new Stack(ItemKind.Stone, 1) }, LooseAt(stoneSpot));

            // Natural lent Spot gives 0.
            var lentSand = new Spot(157, Ground);
            truth[lentSand] = new Block(BlockKind.Sand);
            host.Changed(lentSand);
            Play(0.5);
            HushFights();
            host.BossFightsOn(Hush.Number, new Area(lentSand.X, Ground, 1, 1));
            Assert.AreEqual(Refusal.None, reed.Guest.Dig(lentSand, reed.Body));
            Play(0.5);
            Assert.AreEqual(BlockKind.None, truth[lentSand].Kind);
            Assert.IsEmpty(LooseAt(lentSand));

            // Make room, remove Bucket before the winning dig -> 1.
            Assert.AreEqual(Refusal.None, reed.Guest.Throw(10, 1, 160.5f, Ground + 0.5f, reed.Body));
            Play(0.5);
            Assert.AreEqual(Refusal.None, reed.Guest.TakeOff(Accessory(0), reed.Body));
            Play(0.5);
            Assert.AreEqual(Refusal.None, reed.Guest.Dig(secondSand, reed.Body));
            Play(0.5);
            CollectionAssert.AreEqual(new[] { new Stack(ItemKind.Sand, 1) }, LooseAt(secondSand));
        }

        [Test]
        public void BucketAndSpadeFollowsNaturalVsPlacedThroughFallingSand()
        {
            // Natural sand at 163, Ground + 2 over Stone at 163, Ground + 1 over air at 163, Ground.
            truth[new Spot(163, Ground)] = new Block(BlockKind.None);
            truth[new Spot(163, Ground + 1)] = new Block(BlockKind.Stone);
            truth[new Spot(163, Ground + 2)] = new Block(BlockKind.Sand);
            // Placed sand at 164, Ground + 2 over Stone at 164, Ground + 1 over air at 164, Ground.
            truth[new Spot(164, Ground)] = new Block(BlockKind.None);
            truth[new Spot(164, Ground + 1)] = new Block(BlockKind.Stone);
            truth[new Spot(164, Ground + 2)] = default(Block).Placed(BlockKind.Sand);
            // Natural sand falling onto a lent Spot at 166, Ground.
            truth[new Spot(166, Ground)] = new Block(BlockKind.None);
            truth[new Spot(166, Ground + 1)] = new Block(BlockKind.Stone);
            truth[new Spot(166, Ground + 2)] = new Block(BlockKind.Sand);
            // Two high natural sand at 168, Ground + 11..12 over Stone at Ground + 10; Timber arrives at Ground + 1 mid-fall so the second spills as 1.
            truth[new Spot(168, Ground)] = new Block(BlockKind.None);
            truth[new Spot(168, Ground + 1)] = new Block(BlockKind.None, wall: WallKind.Stone);
            truth[new Spot(168, Ground + 10)] = new Block(BlockKind.Stone);
            truth[new Spot(168, Ground + 11)] = new Block(BlockKind.Sand);
            truth[new Spot(168, Ground + 12)] = new Block(BlockKind.Sand);

            HushFights();
            host.BossFightsOn(Hush.Number, new Area(166, Ground, 1, 1));

            Pc reed = Joined(1, 165.5f, With(new Stack(ItemKind.BucketAndSpade, 1)));
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.Wear(10, reed.Body)));

            IReadOnlyList<Stack> LooseAt(Spot spot) =>
                loose.Ids.Where(id => loose.At(id) == spot).Select(id => loose[id]).ToList();

            foreach (int x in new[] { 163, 164, 166, 168 })
                Undercut(x, x == 168 ? Ground + 10 : Ground + 1);
            // The Guest still sees sand as it leaves. The request arrives while the Spot is empty.
            Play(LooseFalls.Warning);
            Assert.AreEqual(Refusal.None, reed.Guest.Dig(new Spot(163, Ground + 2), reed.Body));
            Play(0.2);
            Assert.AreEqual(BlockKind.None, truth[new Spot(163, Ground + 2)].Kind);
            Assert.AreEqual(BlockKind.None, truth[new Spot(163, Ground)].Kind);
            // Put Timber inside the falling column when only its lowest Block can still land.
            LooseFall tall = reed.Guest.LooseFalls.Values.Single(fall => fall.From.X == 168);
            while (tall.FootAt(now) >= Ground + 1)
                PlayATick();
            truth[new Spot(168, Ground + 1)] = new Block(BlockKind.None, wall: WallKind.Stone).Placed(BlockKind.Timber);
            host.Changed(new Spot(168, Ground + 1));
            Play(2.0);
            Assert.IsEmpty(LooseAt(new Spot(163, Ground + 2)));
            Assert.IsTrue(truth[new Spot(166, Ground)].IsPlaced);
            Assert.AreEqual(BlockKind.Sand, truth[new Spot(168, Ground)].Kind);

            // Settled natural sand -> 2; settled placed sand -> 1; natural sand settled onto lent -> marked Placed -> 1; blocked fall -> 1.
            Assert.AreEqual(Refusal.None, reed.Guest.Dig(new Spot(163, Ground), reed.Body));
            Assert.AreEqual(Refusal.None, reed.Guest.Dig(new Spot(164, Ground), reed.Body));
            Assert.AreEqual(Refusal.None, reed.Guest.Dig(new Spot(166, Ground), reed.Body));
            Play(0.5);

            CollectionAssert.AreEqual(new[] { new Stack(ItemKind.Sand, 2) }, LooseAt(new Spot(163, Ground)));
            CollectionAssert.AreEqual(new[] { new Stack(ItemKind.Sand, 1) }, LooseAt(new Spot(164, Ground)));
            CollectionAssert.AreEqual(new[] { new Stack(ItemKind.Sand, 1) }, LooseAt(new Spot(166, Ground)));
            CollectionAssert.AreEqual(new[] { new Stack(ItemKind.Sand, 1) }, LooseAt(new Spot(168, Ground + 2)));
        }

        // Slice 5: One More Coat (#3H.2).

        [Test]
        public void OneMoreCoatStartsAgainBetweenTwoTicksButNotOnASingleExchange()
        {
            Pc reed = JoinedHere(1, 160.5f, With(new Stack(ItemKind.OneMoreCoat, 1),
                new Stack(new Thing(ItemKind.OneMoreCoat, colour: 1), 1)));
            Assert.AreEqual(Refusal.None, reed.Guest.Wear(10, reed.Body));
            Play(20);
            Assert.AreEqual(Refusal.None, reed.Guest.Wear(11, reed.Body, Accessory(0)));
            Assert.IsTrue(host.Hurt(1, 11, HurtFrom.NoArmourHelps));
            Assert.AreEqual(94, Life(1).Health);

            Play(20);
            Assert.AreEqual(Refusal.None, reed.Guest.TakeOff(Accessory(0), reed.Body));
            Assert.IsFalse(HostsBag(reed).IsWearing(ItemKind.OneMoreCoat));
            Assert.AreEqual(Refusal.None, reed.Guest.Wear(11, reed.Body));
            Assert.IsTrue(HostsBag(reed).IsWearing(ItemKind.OneMoreCoat));
            Assert.IsTrue(host.Hurt(1, 11, HurtFrom.NoArmourHelps));
            Assert.AreEqual(83, Life(1).Health);
        }

        [Test]
        public void OneMoreCoatWaitsForTheHostAndIgnoresARepeatedWear()
        {
            Pc reed = Joined(1, character: With(new Stack(ItemKind.OneMoreCoat, 1)));
            reed.ToHost.StandStillUntil(now + 1);
            Assert.AreEqual(Refusal.None, reed.Guest.Wear(10, reed.Body));
            byte[] wear = reed.ToHost.Sent.Last();
            Play(0.5);
            Assert.IsFalse(HostsBag(reed).IsWearing(ItemKind.OneMoreCoat));
            Play(19.6);
            Assert.IsTrue(host.Hurt(1, 11, HurtFrom.NoArmourHelps));
            Assert.AreEqual(89, Life(1).Health, "the first second was spent on the line");
            Play(19);
            host.Hear(reed.Player, wear);
            Play(1.1);
            Assert.IsTrue(host.Hurt(1, 11, HurtFrom.NoArmourHelps));
            Assert.AreEqual(83, Life(1).Health);
        }

        [TestCase(false, false, 11)]
        [TestCase(false, true, 6)]
        [TestCase(true, false, 11)]
        [TestCase(true, true, 6)]
        public void OneMoreCoatHalvesAtTwentyHostSecondsAndIgnoresSenderClock(bool local, bool twenty, int expected)
        {
            Pc reed = local ? JoinedHere(1, 160.5f, With(new Stack(ItemKind.OneMoreCoat, 1)))
                : Joined(1, 160.5f, With(new Stack(ItemKind.OneMoreCoat, 1)));
            Assert.AreEqual(Refusal.None, reed.Guest.Wear(10, reed.Body));
            while (!HostsBag(reed).IsWearing(ItemKind.OneMoreCoat))
                PlayATick();
            double equippedAt = local ? now : now - Tick;
            Play(0.5);
            HushFights();
            host.BossHurts = _ => 11;
            BossAttack slam = Slam(160.5f);

            // Step to just before 20 s (counting PretendLine) or 20.00 s by Host clock; send struck at +20.01 (within HurtsAhead).
            Play(19.2);
            double target = equippedAt + (twenty ? (local ? 20.0 : 19.96) : (local ? 19.99 : 19.86));
            if (target > now)
            {
                now = target;
                host.Tick(now);
            }
            var hurts = HurtsOf(reed);
            reed.Guest.BeHit(HurtBy.Boss(Hush.Number, slam.Number), equippedAt + 20.01, reed.Body);
            Play(0.3);

            Assert.AreEqual(100 - expected, Life(1).Health);
            CollectionAssert.AreEqual(new[] { (HurtOf.Boss, expected) }, hurts);

            // Second hit inside protection takes 0 and does not alter state.
            reed.Guest.BeHit(HurtBy.Boss(Hush.Number, Slam(160.5f).Number), now, reed.Body);
            Play(0.3);
            CollectionAssert.AreEqual(new[] { (HurtOf.Boss, expected), (HurtOf.Boss, 0) }, hurts);
        }

        [Test]
        public void OneMoreCoatKeepsClockOnRefusedHitsAndCactusZeroAndHalvesAfterArmourAndNoArmourHelps()
        {
            // Full stage-8 Lamplighter set gives 30 + 40 + 30 = 100 Armour; Mob floor on 100 health is 5, so Coat leaves 3.
            SavedCharacter armoured = With(
                new Stack(new Thing(ItemKind.LamplighterCage, 8), 1),
                new Stack(new Thing(ItemKind.LamplighterCoat, 8), 1),
                new Stack(new Thing(ItemKind.LamplighterBoots, 8), 1),
                new Stack(ItemKind.OneMoreCoat, 1));
            Pc reed = Joined(1, 160.5f, armoured);
            for (int place = 10; place <= 13; place++)
                Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.Wear(place, reed.Body)));
            Assert.AreEqual(100, HostsBag(reed).ArmourPoints);

            // Friend with 0 Armour also wears One More Coat.
            Pc friend = Joined(2, 163.5f, With(new Stack(ItemKind.OneMoreCoat, 1)));
            Assert.AreEqual(Refusal.None, Asked(friend, friend.Guest.Wear(10, friend.Body)));

            Play(20.1);
            // 10 raw at 100 Armour -> 5 (floor), halved by Coat -> 3. (Halving before Armour would stay 5.)
            Assert.IsTrue(host.Hurt(1, 10, HurtFrom.Mob));
            Assert.AreEqual(97, Life(1).Health);

            // Refused hit (forged attack) on friend at 20 s leaves friend's Coat ready for the next real hit.
            friend.Guest.BeHit(HurtBy.Host, now, friend.Body);
            Play(0.3);
            Assert.AreEqual(100, Life(2).Health);
            Assert.IsTrue(host.Hurt(2, 11, HurtFrom.NoArmourHelps));
            Assert.AreEqual(94, Life(2).Health, "6 taken after NoArmourHelps");

            // Accepted hurt restarted friend's clock: immediate next hit after protection takes full 11.
            Play(1.1);
            Assert.IsTrue(host.Hurt(2, 11, HurtFrom.NoArmourHelps));
            Assert.AreEqual(83, Life(2).Health);

            // At 1 health Cactus takes 0 and does not restart Coat's 20 s clock.
            objects.Put(new WorldObject(ObjectKind.Cactus, new Spot(165, Ground), 3));
            host.ObjectsChanged(Chunk.Of(new Spot(165, Ground)));
            Play(1.1);
            Assert.IsTrue(host.Hurt(2, Life(2).Health - 1, HurtFrom.NoArmourHelps));
            Assert.AreEqual(1, Life(2).Health);
            Play(20.1);
            var cactusBody = new Body(165.5f, Ground + 0.4f, 0.8f, 0.8f);
            host.See(2, cactusBody);
            friend.Guest.BeHit(HurtBy.Cactus(new Spot(165, Ground)), now, cactusBody);
            Play(0.3);
            Assert.AreEqual(1, Life(2).Health);
            host.GiveHealth(2, 100);
            Assert.IsTrue(host.Hurt(2, 11, HurtFrom.NoArmourHelps));
            Assert.AreEqual(94, Life(2).Health, "still ready after 0 cactus hurt");
        }

        [Test]
        public void OneMoreCoatHalvesPinsAndFallingLooseGround()
        {
            (_, int organ) = TrapCellar();
            Pc reed = Joined(1, 160.5f, With(new Stack(ItemKind.OneMoreCoat, 1)));
            List<(HurtOf, int)> hurts = TrapHurts(reed);
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.Wear(10, reed.Body)));

            // Prepare falling natural sand above 175, Ground for friend (clear of the trap cellar).
            truth[new Spot(175, Ground + 3)] = new Block(BlockKind.Stone);
            truth[new Spot(175, Ground + 4)] = new Block(BlockKind.Sand);
            Pc friend = Joined(2, 175.5f, With(new Stack(ItemKind.OneMoreCoat, 1)));
            Assert.AreEqual(Refusal.None, Asked(friend, friend.Guest.Wear(10, friend.Body)));

            Play(20.1);
            TrapWalk(reed, 156.5f);
            Play(1.0);
            double began = reed.Guest.Traps[organ].Began;
            TrapClaim(reed, organ, began, 0, 0.93);
            Undercut(175, Ground + 3);
            Play(2.0);

            int pinDamage = (PinOrgan.ToPlayers + 1) / 2;
            Assert.AreEqual(100 - pinDamage, Life(1).Health);
            CollectionAssert.AreEqual(new[] { (HurtOf.Trap, pinDamage) }, hurts);

            int fallDamage = (WorldHost.LooseGroundHurts + 1) / 2;
            Assert.AreEqual(100 - fallDamage, Life(2).Health);
        }

        [Test]
        public void OneMoreCoatKeepsClockThroughHideSwapAndHomeAndResetsOnRemovalFallAndRejoin()
        {
            LampAt(185);
            SavedCharacter who = With(new Stack(ItemKind.OneMoreCoat, 1), new Stack(ItemKind.OneMoreCoat, 1));
            for (int place = 1; place < Bag.Places; place++)
                if (who.Bag[place].IsNothing)
                    who.Bag.Put(place, new Stack(ItemKind.Brick, 1));
            Pc reed = Joined(1, 160.5f, who);
            Pc watcher = Joined(2, 163.5f);
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.Wear(10, reed.Body)));
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.Wear(11, reed.Body)));

            // Fill places 10 and 11 with non-Coat items so every bag slot is occupied and TakeOff(Accessory(0)) is refused.
            int timber = loose.Add(new Stack(ItemKind.Timber, 1), OnGround(160));
            int sand = loose.Add(new Stack(ItemKind.Sand, 1), OnGround(160));
            Play(0.5);
            Assert.AreEqual(Refusal.None, reed.Guest.PickUp(timber, reed.Body));
            Assert.AreEqual(Refusal.None, reed.Guest.PickUp(sand, reed.Body));
            Play(0.5);

            // Hide, refused TakeOff, swap Coat for Coat in Accessory(0), remove 1 of 2 -> clock stays running.
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.HideWear(Accessory(0), true, reed.Body)));
            Assert.AreEqual(Refusal.NoRoom, Asked(reed, reed.Guest.TakeOff(Accessory(0), reed.Body)));
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.Throw(11, 1, 162.5f, Ground + 0.5f, reed.Body)));
            int thirdCoat = loose.Add(new Stack(new Thing(ItemKind.OneMoreCoat, colour: 1), 1), OnGround(160));
            Play(0.5);
            Assert.AreEqual(Refusal.None, reed.Guest.PickUp(thirdCoat, reed.Body));
            Play(0.5);
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.Wear(11, reed.Body, Accessory(0))));
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.Throw(11, 1, 162.5f, Ground + 0.5f, reed.Body)));
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.TakeOff(Accessory(1), reed.Body)));

            // Around 16 s worn, start Home: arrives at ~19.2 s; wait 1.5 s -> Coat finishes > 20 s (6 instead of 11).
            Play(10.0);
            Assert.AreEqual(HealUse.Begin, HomeKey(reed));
            Play(0.5);
            SendHeld(reed);
            Play(3.2);
            AssertAt(186.5f, reed.Body);
            Play(1.5);
            Assert.IsTrue(host.Hurt(1, 11, HurtFrom.NoArmourHelps));
            Assert.AreEqual(94, Life(1).Health, "home kept Coat's original clock");

            // Taking off last Coat resets clock; re-wearing starts 20 s fresh.
            Play(20.1);
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.Throw(11, 1, 186.5f, Ground + 0.5f, reed.Body)));
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.TakeOff(Accessory(0), reed.Body)));
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.Wear(11, reed.Body)));
            Play(1.0);
            Assert.IsTrue(host.Hurt(1, 11, HurtFrom.NoArmourHelps));
            Assert.AreEqual(83, Life(1).Health);

            // Falling to Ghost and getting up resets Coat's clock.
            Play(19.0);
            Assert.IsTrue(host.Hurt(1, 200, HurtFrom.NoArmourHelps));
            Play(0.3);
            Assert.AreEqual(LifeState.Ghost, Life(1).State);
            host.See(2, reed.Body);
            Play(4.0);
            Assert.AreEqual(LifeState.Stands, Life(1).State);
            // Over 20 seconds since the fatal hit, less than 20 since getting up.
            Play(16.5);
            int healthAfterGetUp = Life(1).Health;
            Assert.IsTrue(host.Hurt(1, 11, HurtFrom.NoArmourHelps));
            Assert.AreEqual(healthAfterGetUp - 11, Life(1).Health, "getting up restarts Coat");

            // Leaving after 19 s and rejoining costs all 20 s.
            Play(19.0);
            SavedCharacter saved = AsTheyWere(reed);
            Leave(reed);
            Play(0.5);
            reed = Joined(1, 160.5f, saved);
            Play(1.5);
            int healthAfterRejoin = Life(1).Health;
            Assert.IsTrue(host.Hurt(1, 11, HurtFrom.NoArmourHelps));
            Assert.AreEqual(healthAfterRejoin - 11, Life(1).Health, "rejoining restarts Coat");
            Assert.NotNull(watcher);
        }
    }
}
