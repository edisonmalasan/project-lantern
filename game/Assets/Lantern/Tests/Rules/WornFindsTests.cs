using System;
using System.Collections.Generic;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class WornFindsTests
    {
        private static Met MetOf(params MobKind[] kinds)
        {
            var met = new Met();
            if (kinds.Length == 0)
                return met;
            var world = new World(40, 40);
            var host = new WorldHost(new SavedWorld(Guid.NewGuid(), "Test", world));
            var bag = Bag.ToStartWith();
            var who = new SavedCharacter(Guid.NewGuid(), "Reed", bag);
            host.JoinHere(1, who, new Body(20.5f, 10.4f, 0.8f, 0.8f));
            foreach (MobKind kind in kinds)
            {
                int mob = host.MobsThere.Add(new MobState(kind, 21.5f, 10.5f, true));
                host.MobBeaten(mob, new[] { 1 }, new Rolls(), _ => 0);
            }
            return who.Met;
        }

        // Slice 2: Shopping List (#3H.2).

        [Test]
        public void ShoppingListReturnsNothingBeforeTheFirstLandOrWhenAllAreMet()
        {
            Met fresh = MetOf();
            Assert.IsEmpty(ShoppingList.Of(null, fresh));
            Assert.IsEmpty(ShoppingList.Of(new LandHere(LandKind.OpenSky), fresh));

            Met allSunkCity = MetOf(MobKind.Trundler, MobKind.WickSnipper, MobKind.Downpipe,
                MobKind.MothLamp, MobKind.ButtonThief, MobKind.SiltDiver);
            Assert.IsEmpty(ShoppingList.Of(new LandHere(LandKind.SunkCity), allSunkCity));
        }

        [Test]
        public void ShoppingListReadsInPrintedOrderIgnoresSicknessAndSkipsRepeatsAndMet()
        {
            CollectionAssert.AreEqual(
                new[] { MobKind.Trundler, MobKind.WickSnipper, MobKind.Downpipe },
                ShoppingList.Of(new LandHere(LandKind.SunkCity, Sickness.Hush), MetOf()));

            CollectionAssert.AreEqual(
                new[] { MobKind.WickSnipper, MobKind.Downpipe, MobKind.MothLamp },
                ShoppingList.Of(new LandHere(LandKind.SunkCity), MetOf(MobKind.Trundler)));

            CollectionAssert.AreEqual(
                new[] { MobKind.ButtonThief, MobKind.SiltDiver },
                ShoppingList.Of(new LandHere(LandKind.SunkCity),
                    MetOf(MobKind.Trundler, MobKind.WickSnipper, MobKind.Downpipe, MobKind.MothLamp)));

            CollectionAssert.AreEqual(
                new[] { MobKind.LuckyGulp },
                ShoppingList.Of(new LandHere(LandKind.LongMeadow, Sickness.Crumble),
                    MetOf(MobKind.Gulp, MobKind.HillRam, MobKind.Crowcoat, MobKind.DandelionOwlet, MobKind.ChimneyMole)));

            var custom = new MobLists(new Dictionary<LandKind, MobList>
            {
                [LandKind.LongMeadow] = new MobList
                {
                    Day = new MobShare[] { (MobKind.Gulp, 50) },
                    Night = new MobShare[] { (MobKind.Gulp, 50) },
                    Below = new MobShare[] { (MobKind.ChimneyMole, 50) },
                    InWeather = new[] { (Weather.SootFog, (MobShare)(MobKind.Crowcoat, 30)) },
                    Rare = new[] { (MobKind.LuckyGulp, new[] { MobTime.Day }) }
                }
            }, new Dictionary<Sickness, MobList>());

            CollectionAssert.AreEqual(
                new[] { MobKind.Crowcoat, MobKind.LuckyGulp },
                ShoppingList.Of(new LandHere(LandKind.LongMeadow), MetOf(MobKind.Gulp, MobKind.ChimneyMole), custom));
        }
    }
}
