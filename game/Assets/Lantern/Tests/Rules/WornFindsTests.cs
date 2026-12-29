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
                int mob = host.MobsThere.Add(new MobState(kind, 21.5f, 10.5f, true,
                    kind == MobKind.Gulp ? Swallowed.FlowerBed : Swallowed.Nothing));
                host.MobBeaten(mob, new[] { 1 }, new Rolls(_ => 0), _ => 0);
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
                    Night = new MobShare[] { (MobKind.Gulp, 50), (MobKind.HillRam, 50) },
                    Below = new MobShare[] { (MobKind.ChimneyMole, 50) },
                    InWeather = new[] { (Weather.SootFog, (MobShare)(MobKind.Crowcoat, 30)) },
                    Rare = new[] { (MobKind.LuckyGulp, new[] { MobTime.Day }) }
                }
            }, new Dictionary<Sickness, MobList>());

            CollectionAssert.AreEqual(
                new[] { MobKind.Gulp, MobKind.HillRam, MobKind.ChimneyMole },
                ShoppingList.Of(new LandHere(LandKind.LongMeadow), MetOf(), custom));

            CollectionAssert.AreEqual(
                new[] { MobKind.Crowcoat, MobKind.LuckyGulp },
                ShoppingList.Of(new LandHere(LandKind.LongMeadow), MetOf(MobKind.Gulp, MobKind.HillRam, MobKind.ChimneyMole), custom));
        }

        [TestCase(LandKind.Caverns)]
        [TestCase(LandKind.OpenSky)]
        public void ShoppingListHasNoListWhereNoMobLives(LandKind land)
        {
            Assert.AreEqual(ShoppingSays.NoListHere, ShoppingList.Says(new LandHere(land), MetOf()));
            Assert.AreEqual(ShoppingSays.NotKnownYet, ShoppingList.Says(null, MetOf()));
        }

        // Each of the five parts of a list alone makes it one, and only whoever has met all of it has met everybody.
        [Test]
        public void ShoppingListTellsNamesFromEverybodyInEachPartOfAList()
        {
            MobShare one = (MobKind.Gulp, 50);
            foreach (MobList list in new[]
            {
                new MobList { Day = new[] { one } },
                new MobList { Night = new[] { one } },
                new MobList { Below = new[] { one } },
                new MobList { InWeather = new[] { (Weather.SootFog, one) } },
                new MobList { Rare = new[] { (MobKind.Gulp, new[] { MobTime.Day }) } }
            })
            {
                var lists = new MobLists(new Dictionary<LandKind, MobList> { [LandKind.LongMeadow] = list }, new Dictionary<Sickness, MobList>());
                var here = new LandHere(LandKind.LongMeadow);
                Assert.AreEqual(ShoppingSays.Names, ShoppingList.Says(here, MetOf(), lists));
                Assert.AreEqual(ShoppingSays.MetEverybody, ShoppingList.Says(here, MetOf(MobKind.Gulp), lists));
            }
        }

        // Slice 3: Dirty Fingernails (#3H.2).

        [Test]
        public void DirtyFingernailsSpeedsUpOnlyLooseAndSoilEvenWhenPlacedOrStacked()
        {
            var wornTwice = new Bag();
            wornTwice.Put(10, new Stack(ItemKind.DirtyFingernails, 1));
            wornTwice.Put(11, new Stack(ItemKind.DirtyFingernails, 1));
            Assert.IsTrue(wornTwice.Wear(10, ItemKind.DirtyFingernails));
            Assert.IsTrue(wornTwice.Wear(11, ItemKind.DirtyFingernails));

            var inBagOnly = new Bag();
            inBagOnly.Put(10, new Stack(ItemKind.DirtyFingernails, 1));

            double Speed(Block block, int pick, Bag bag, int extra = 0) =>
                1.0 / Digging.SecondsFor(block, pick, Digging.Faster(bag, block.Kind, extra)).Value;

            foreach (BlockKind loose in new[] { BlockKind.Rubble, BlockKind.Silt, BlockKind.Snow, BlockKind.Sand, BlockKind.PackedSand })
            {
                Assert.AreEqual(3.75, Speed(new Block(loose), 1, wornTwice), 0.001, loose.ToString());
                Assert.AreEqual(3.75, Speed(default(Block).Placed(loose), 1, wornTwice), 0.001, $"placed {loose}");
                Assert.AreEqual(3.0, Speed(new Block(loose), 1, inBagOnly), 0.001, $"unworn {loose}");
            }

            foreach (BlockKind soil in new[] { BlockKind.MeadowSoil, BlockKind.FrozenSoil })
            {
                Assert.AreEqual(1.875, Speed(new Block(soil), 1, wornTwice), 0.001, soil.ToString());
                Assert.AreEqual(1.875, Speed(default(Block).Placed(soil), 1, wornTwice), 0.001, $"placed {soil}");
                Assert.AreEqual(1.5, Speed(new Block(soil), 1, inBagOnly), 0.001, $"unworn {soil}");
            }

            foreach (BlockKind other in new[] { BlockKind.Stone, BlockKind.Timber, BlockKind.Sandstone, BlockKind.Ice, BlockKind.Brick })
                Assert.AreEqual(1.5, Speed(new Block(other), 1, wornTwice), 0.001, other.ToString());

            Assert.AreEqual(4.05, Speed(new Block(BlockKind.Silt), 1, wornTwice, 10), 0.001, "percentage points add");
            Assert.AreEqual(6, Speed(new Block(BlockKind.Silt), 1, wornTwice, 90), 0.001, "total bonus caps at 100%");
            Assert.AreEqual(8.5, Speed(new Block(BlockKind.Silt), 10, wornTwice), 0.001, "caps at 8.5");
            Assert.IsNull(Digging.SecondsFor(new Block(BlockKind.HardStone), 2, Digging.Faster(wornTwice, BlockKind.HardStone)));
            Assert.AreEqual(4.0 / 3, Speed(new Block(BlockKind.HardStone), 3, wornTwice), 0.001);
        }
    }
}
