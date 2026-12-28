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
    }
}
