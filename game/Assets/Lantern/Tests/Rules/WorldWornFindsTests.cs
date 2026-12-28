using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
        // Slice 1: Turnip Grin and Wooden Head (#3H.2).

        [Test]
        public void ACostumeMaskHidesOnlyItsPlaceAndNotAnotherCopyOrTheHat([Values] bool local)
        {
            SavedCharacter who = With(new Stack(ItemKind.TurnipGrin, 1), new Stack(ItemKind.TurnipGrin, 1),
                new Stack(ItemKind.WoodenHead, 1));
            Pc reed = local ? JoinedHere(1, 160.5f, who) : Joined(1, character: who);
            Pc friend = Joined(2, 163.5f);

            for (int place = 10; place <= 12; place++)
                Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.Wear(place, reed.Body)));

            Assert.AreEqual(0, HostsBag(reed).ArmourPoints);
            foreach (Pc pc in new[] { reed, friend })
            {
                IReadOnlyDictionary<WearPlace, Thing> shown = pc.Guest.WornBy(1);
                Assert.AreEqual(2, shown.Values.Count(thing => thing.Kind == ItemKind.TurnipGrin));
                Assert.AreEqual(1, shown.Values.Count(thing => thing.Kind == ItemKind.WoodenHead));
            }

            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.HideWear(Accessory(0), true, reed.Body)));
            Assert.IsTrue(HostsBag(reed).IsWearing(ItemKind.TurnipGrin));
            foreach (Pc pc in new[] { reed, friend })
            {
                IReadOnlyDictionary<WearPlace, Thing> shown = pc.Guest.WornBy(1);
                Assert.AreEqual(1, shown.Values.Count(thing => thing.Kind == ItemKind.TurnipGrin));
                Assert.AreEqual(ItemKind.TurnipGrin, shown[Accessory(1)].Kind);
                Assert.AreEqual(ItemKind.WoodenHead, shown[Accessory(2)].Kind);
            }

            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.HideWear(Accessory(1), true, reed.Body)));
            foreach (Pc pc in new[] { reed, friend })
            {
                IReadOnlyDictionary<WearPlace, Thing> shown = pc.Guest.WornBy(1);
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

            Pc one = Connect(1, 160.5f);
            var shownOneBefore = new LandShown(one.Guest.World, one.Guest.Objects, one.Guest.Ground);
            Assert.IsEmpty(ShoppingList.Of(shownOneBefore.Look(spot), one.Character.Met), "none before the first land arrives");
            Leave(one);

            Pc reed = local ? JoinedHere(1, 160.5f, With()) : Joined(1);
            Pc friend = Joined(2, 163.5f);
            var shownReed = new LandShown(reed.Guest.World, reed.Guest.Objects, local ? null : reed.Guest.Ground);
            var shownFriend = new LandShown(friend.Guest.World, friend.Guest.Objects, friend.Guest.Ground);

            CollectionAssert.AreEqual(
                new[] { MobKind.Trundler, MobKind.WickSnipper, MobKind.Downpipe },
                ShoppingList.Of(shownReed.Look(spot), reed.Character.Met));
            CollectionAssert.AreEqual(
                new[] { MobKind.Trundler, MobKind.WickSnipper, MobKind.Downpipe },
                ShoppingList.Of(shownFriend.Look(spot), friend.Character.Met));

            int mob = Mobs.Add(new MobState(MobKind.Trundler, 162, Ground + 0.5f, true));
            host.MobBeaten(mob, new[] { 1 }, new Rolls(), _ => 0);
            Play(0.5);

            CollectionAssert.AreEqual(
                new[] { MobKind.WickSnipper, MobKind.Downpipe, MobKind.MothLamp },
                ShoppingList.Of(shownReed.Now, reed.Character.Met));
            CollectionAssert.AreEqual(
                new[] { MobKind.Trundler, MobKind.WickSnipper, MobKind.Downpipe },
                ShoppingList.Of(shownFriend.Now, friend.Character.Met));

            foreach (MobKind rest in new[] { MobKind.WickSnipper, MobKind.Downpipe, MobKind.MothLamp, MobKind.ButtonThief, MobKind.SiltDiver })
            {
                int next = Mobs.Add(new MobState(rest, 162, Ground + 0.5f, true));
                host.MobBeaten(next, new[] { 1 }, new Rolls(), _ => 0);
            }
            Play(0.5);

            Assert.IsEmpty(ShoppingList.Of(shownReed.Now, reed.Character.Met));
            CollectionAssert.AreEqual(
                new[] { MobKind.Trundler, MobKind.WickSnipper, MobKind.Downpipe },
                ShoppingList.Of(shownFriend.Now, friend.Character.Met));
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
            Use(hand, reed, Point(162.5f, 150.5f, use: true), 0.2);
            HandPicture seen = WatchHand(wick);
            Assert.AreEqual(1.0 / 1.875, hand.Duration, 0.0001);
            Assert.AreEqual(hand.Duration, seen.Duration, 0.0001);
            Assert.AreEqual(hand.Progress, seen.Progress, 0.001);

            // Taking off the second copy keeps the faster swing running; taking off the last restarts it at 2/3 s.
            Assert.AreEqual(Refusal.None, reed.Guest.TakeOff(Accessory(0), reed.Body));
            Use(hand, reed, Point(162.5f, 150.5f, use: true), 0.2);
            Assert.AreEqual(1.0 / 1.875, hand.Duration, 0.0001, "still worn in the other place");

            Assert.AreEqual(Refusal.None, reed.Guest.TakeOff(Accessory(1), reed.Body));
            Use(hand, reed, Point(162.5f, 150.5f, use: true), 0.2);
            Assert.AreEqual(2.0 / 3, hand.Duration, 0.0001);
            Assert.Less(hand.Progress, 0.4, "restarted when rate changed");
            Assert.AreEqual(BlockKind.MeadowSoil, KindAt(162, 151), "unfinished swing did not finish early");

            Use(hand, reed, Point(162.5f, 150.5f, use: true), 0.5);
            Play(0.5);
            Assert.AreEqual(BlockKind.None, KindAt(162, 150));
            Assert.AreEqual(BlockKind.None, KindAt(162, 151));

            // Ordinary stone stays at 2/3 s even while wearing Dirty Fingernails.
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.Wear(10, reed.Body)));
            Use(hand, reed, Point(163.5f, 150.5f, use: true), 0.3);
            Assert.AreEqual(2.0 / 3, hand.Duration, 0.0001);
            Assert.AreEqual(2.0 / 3, WatchHand(wick).Duration, 0.0001);
        }

        [Test]
        public void HonestDiggingWithFingernailsPassesOverTheLineWhileCheatingBeyondAllowancesIsRefused([Values] bool local)
        {
            for (int x = 161; x <= 170; x++)
            {
                truth[new Spot(x, Ground - 1)] = new Block(BlockKind.Silt);
                truth[new Spot(x, Ground - 2)] = default(Block).Placed(BlockKind.MeadowSoil);
            }
            SavedCharacter who = With(new Stack(ItemKind.FuriousPick, 1), new Stack(ItemKind.DirtyFingernails, 1));
            Pc reed = local ? JoinedHere(1, 165.5f, who) : Joined(1, 165.5f, who);
            var hand = new WorldHand(reed.Guest, reed.Character);
            var refused = new List<Refusal>();
            reed.Guest.HostRefused += refused.Add;
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.Wear(11, reed.Body)));

            for (int x = 163; x <= 167; x++)
            {
                Use(hand, reed, Point(x + 0.5f, Ground - 1.5f, use: true), 0.3);
                Use(hand, reed, new HandInput(), Tick);
            }
            Play(0.5);
            CollectionAssert.IsEmpty(refused, "honest fast digging at 150 ms is never refused");
            for (int x = 163; x <= 167; x++)
                Assert.AreEqual(BlockKind.None, KindAt(x, Ground - 1));

            // Without Fingernails, or on Stone, Host stays at 75% (not 100%). With Fingernails on MeadowSoil, 100% is allowed.
            var burstSpots = new List<Spot>();
            for (int y = Ground - 4; y < Ground; y++)
                for (int x = 158; x <= 162; x++)
                    burstSpots.Add(new Spot(x, y));
            for (int x = 163; x <= 164; x++)
                for (int y = Ground - 2; y < Ground; y++)
                    burstSpots.Add(new Spot(x, y));

            void FillBurst(BlockKind kind)
            {
                foreach (Spot spot in burstSpots)
                {
                    truth[spot] = new Block(kind);
                    host.Changed(spot);
                }
                Play(0.5);
            }

            int DigBurst(Pc pc, int fastCount, int steadyCount)
            {
                int dug = 0;
                for (int i = 0; i < fastCount + steadyCount; i++)
                {
                    Spot spot = burstSpots[i];
                    pc.Guest.Dig(spot, pc.Body);
                    Play(i < fastCount ? 0.02 : 0.115);
                    if (truth[spot].Kind == BlockKind.None)
                        dug++;
                }
                return dug;
            }

            FillBurst(BlockKind.MeadowSoil);
            Pc noNails = Joined(2, 160.5f);
            int noNailsDug = DigBurst(noNails, 14, 10);
            Leave(noNails);

            FillBurst(BlockKind.MeadowSoil);
            Pc withNails = Joined(3, 160.5f, With(new Stack(ItemKind.DirtyFingernails, 1)));
            Assert.AreEqual(Refusal.None, Asked(withNails, withNails.Guest.Wear(10, withNails.Body)));
            int withNailsSoilDug = DigBurst(withNails, 14, 10);
            Play(2);

            FillBurst(BlockKind.Stone);
            int withNailsStoneDug = DigBurst(withNails, 14, 10);

            Assert.Less(noNailsDug, burstSpots.Count, "without Fingernails stays capped at 75%");
            Assert.AreEqual(burstSpots.Count, withNailsSoilDug, "with Fingernails gets 100% allowance on soil");
            Assert.Less(withNailsStoneDug, burstSpots.Count, "with Fingernails stays capped at 75% on stone");
        }
    }
}
