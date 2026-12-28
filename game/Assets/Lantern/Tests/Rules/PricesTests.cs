using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>Slice 1 of docs/sandbox/ticket-shop.md: what Crumb sells and pays, and what may be swapped.</summary>
    public sealed class PricesTests
    {
        private static IEnumerable<ItemKind> Kinds => ((ItemKind[])Enum.GetValues(typeof(ItemKind)))
            .Where(kind => kind != ItemKind.None);

        // The whole table of section 2, copied, with the Items that came since.
        private static readonly (int Coins, ItemKind[] Items)[] Table =
        {
            (108, new[] { ItemKind.ReturnedPost, ItemKind.OtherBoot }),
            (72, new[] { ItemKind.StreetLamp, ItemKind.LowNote, ItemKind.GrumpyBox, ItemKind.PorchLight, ItemKind.ButtonMice,
                ItemKind.SnowRoller, ItemKind.Icicle, ItemKind.ThighBone, ItemKind.CamelSpit }),
            (40, new[] { ItemKind.LamplighterCage }),
            (25, new[] { ItemKind.LamplighterCoat, ItemKind.LamplighterBoots }),
            (18, new[] { ItemKind.SecondKnot, ItemKind.SpareFuse, ItemKind.OneMoreCoat, ItemKind.HoldYourBreath,
                ItemKind.BucketAndSpade, ItemKind.ShoppingList, ItemKind.WoodenHead, ItemKind.ColdNose, ItemKind.LongSting }),
            (17, new[] { ItemKind.WalkingKettle }),
            (14, new[] { ItemKind.Springbow }),
            (15, new[] { ItemKind.Forge3 }),
            (13, new[] { ItemKind.SnipperAxe }),
            (12, new[] { ItemKind.FeltSoles, ItemKind.BouncingBoots, ItemKind.TurnipGrin,
                ItemKind.DirtyFingernails, ItemKind.RoundEyes, ItemKind.Bed, ItemKind.DinnerBell, ItemKind.ParasolHat }),
            (11, new[] { ItemKind.Forge2 }),
            (9, new[] { ItemKind.PocketCandle, ItemKind.NineSkips }),
            (8, new[] { ItemKind.StrayHand, ItemKind.Conker, ItemKind.ShadeLamp, ItemKind.BrewingShelf }),
            (7, new[] { ItemKind.PearlLamp, ItemKind.HardHead, ItemKind.ThumbSkates }),
            (6, new[] { ItemKind.Chest, ItemKind.RestPotion }),
            (5, new[] { ItemKind.Workbench, ItemKind.PracticeDummy, ItemKind.LampPost, ItemKind.Stamp,
                ItemKind.MapLetter }),
            (4, new[] { ItemKind.Table, ItemKind.BellPick }),
            (3, new[] { ItemKind.SnipperIron, ItemKind.LeadPipe, ItemKind.SiltPearl, ItemKind.PaperWing, ItemKind.Button,
                ItemKind.ThreadWax, ItemKind.Fur, ItemKind.WhiteHide, ItemKind.Claw, ItemKind.SummerGem, ItemKind.Bandage,
                ItemKind.ColdIronOre, ItemKind.FrostMint, ItemKind.Saltwort, ItemKind.Door, ItemKind.Bone, ItemKind.LongBone,
                ItemKind.StripedSkin, ItemKind.Sacking, ItemKind.PaintPot,
                ItemKind.ColdIronBar, ItemKind.HouseDoor, ItemKind.HouseTable, ItemKind.HouseChair,
                ItemKind.HouseBed, ItemKind.HouseChest, ItemKind.HouseLamp, ItemKind.TurnipLamp, ItemKind.ConeLamp }),
            (2, new[] { ItemKind.FlatStone, ItemKind.CandleWax, ItemKind.BedSpring, ItemKind.LampOil, ItemKind.Scrap,
                ItemKind.Felt, ItemKind.Jelly, ItemKind.FlowerSeed, ItemKind.Honey, ItemKind.MossWool, ItemKind.RootHorn,
                ItemKind.PatchCloth, ItemKind.TurnipLantern, ItemKind.Velvet, ItemKind.Acorn, ItemKind.DandelionDown,
                ItemKind.Lampcap, ItemKind.Glowbud, ItemKind.BrassOre, ItemKind.BrassBar, ItemKind.FirCone, ItemKind.Cactus,
                ItemKind.Chair, ItemKind.PaperLantern, ItemKind.Chestnut }),
            (1, new[] { ItemKind.Timber, ItemKind.Lamp })
        };

        private static readonly (NoSale Why, ItemKind[] Items)[] NotTaken =
        {
            (NoSale.Quest, new[] { ItemKind.Bun, ItemKind.ColdBun }),
            (NoSale.Boss, new[] { ItemKind.BellBronze, ItemKind.Doorknocker, ItemKind.SleepyBells, ItemKind.PondOnAStick,
                ItemKind.StayThere, ItemKind.TenDrops, ItemKind.LittleUncle, ItemKind.SoftLanding, ItemKind.Boat,
                ItemKind.AppleTree, ItemKind.Reel, ItemKind.BellPull, ItemKind.UnderGlass, ItemKind.HouseNail, ItemKind.Latchkey }),
            (NoSale.Ground, new[] { ItemKind.Stone, ItemKind.Rubble, ItemKind.Silt, ItemKind.HardStone, ItemKind.MeadowSoil,
                ItemKind.Snow, ItemKind.FrozenSoil, ItemKind.Ice, ItemKind.Sand, ItemKind.Sandstone, ItemKind.CutSandstone }),
            (NoSale.TooLittle, new[] { ItemKind.ScrapPick, ItemKind.Axe, ItemKind.Hammer, ItemKind.SnipperHammer,
                ItemKind.Platform, ItemKind.Glass, ItemKind.Brick, ItemKind.Hook, ItemKind.RopeShot, ItemKind.Popper,
                ItemKind.StoneWall, ItemKind.TimberWall, ItemKind.BrickWall, ItemKind.GlassWall,
                ItemKind.Brush, ItemKind.PaintRoller, ItemKind.Scraper }),
            (NoSale.Ticket, new[] { ItemKind.ClaimTicket })
        };

        [Test]
        public void EveryKnownItemHasALineWithCoinsOrAReasonNeverBoth()
        {
            foreach (ItemKind kind in Kinds)
            {
                Paid paid = Prices.Pays(kind);
                Assert.AreEqual(paid.Coins > 0, paid.Why == NoSale.None, $"{kind}: {paid.Coins}, {paid.Why}");
                Assert.GreaterOrEqual(paid.Coins, 0, kind.ToString());
            }
        }

        [Test]
        public void TheTableIsThatOfTheTicket()
        {
            var expected = new Dictionary<ItemKind, (int, NoSale)>();
            foreach (var (coins, items) in Table)
                foreach (ItemKind kind in items)
                    expected.Add(kind, (coins, NoSale.None));
            foreach (var (why, items) in NotTaken)
                foreach (ItemKind kind in items)
                    expected.Add(kind, (0, why));

            foreach (ItemKind kind in Kinds)
            {
                Assert.IsTrue(expected.ContainsKey(kind), $"{kind} has no line in this test.");
                Paid paid = Prices.Pays(kind);
                Assert.AreEqual(expected[kind], (paid.Coins, paid.Why), kind.ToString());
            }
        }

        [TestCase(ItemKind.Button, 3)]
        [TestCase(ItemKind.Felt, 2)]
        [TestCase(ItemKind.BrassOre, 2)]
        [TestCase(ItemKind.FrostMint, 3)]
        [TestCase(ItemKind.Timber, 1)]
        [TestCase(ItemKind.StreetLamp, 72)]
        [TestCase(ItemKind.FeltSoles, 12)]
        [TestCase(ItemKind.SecondKnot, 18)]
        [TestCase(ItemKind.Jelly, 2)]
        public void CrumbPays(ItemKind kind, int coins) => Assert.AreEqual(coins, Prices.Pays(kind).Coins);

        // Half of all that went into it: the Forge 2 that grew, and the ten bars. A boss's piece brings nothing.
        [Test]
        public void AForge3PaysHalfOfItsForge2AndItsBars() => Assert.AreEqual(
            (Prices.Pays(ItemKind.Forge2).Coins + 10 * Prices.Pays(ItemKind.BrassBar).Coins) / 2, Prices.Pays(ItemKind.Forge3).Coins);

        [Test]
        public void AStrayHandMadeStrongerPaysHalfOfTheStepOnTop()
        {
            Assert.AreEqual(8, Prices.Pays(new Thing(ItemKind.StrayHand, 1)).Coins);
            Assert.AreEqual(16, Prices.Pays(new Thing(ItemKind.StrayHand, 2)).Coins);
            // Found in stage 2, so never made stronger.
            Assert.AreEqual(72, Prices.Pays(new Thing(ItemKind.StreetLamp, 2)).Coins);
            // Only a weapon can be made stronger.
            Assert.AreEqual(3, Prices.Pays(new Thing(ItemKind.Button, 3)).Coins);
        }

        [Test]
        public void TheOnlyStepThatMakesAWeaponStrongerIsTheOneWithALineHere()
        {
            foreach (Recipe recipe in Recipe.All.Where(recipe => recipe.UpgradesTo > 0))
            {
                Assert.AreEqual(2, recipe.UpgradesTo, "A higher stage needs a line in Prices.");
                int on = Prices.Pays(new Thing(ItemKind.StrayHand, 2)).Coins - Prices.Pays(ItemKind.StrayHand).Coins;
                Assert.AreEqual(Brings(recipe.Needs) / 2, on);
            }
        }

        [Test]
        public void ATuningAColourAndJoinedPartsChangeNothing()
        {
            var thing = new Thing(ItemKind.StrayHand, 2, Tuning.Snappy, 3, ItemKind.StreetLamp);
            Assert.AreEqual(16, Prices.Pays(thing).Coins);
            for (byte colour = 1; colour <= Block.LastColour; colour++)
                Assert.AreEqual(3, Prices.Pays(new Thing(ItemKind.PaintPot, colour: colour)).Coins, $"a pot of colour {colour}");
        }

        [Test]
        public void TheFirstReasonThatIsTrueIsGiven()
        {
            Assert.AreEqual(NoSale.Boss, Prices.Pays(ItemKind.BellBronze).Why);
            Paid marked = Prices.Pays(ItemKind.BellBronze, favourite: true);
            Assert.AreEqual((0, NoSale.Favourite), (marked.Coins, marked.Why));
            Assert.AreEqual(NoSale.Favourite, Prices.Pays(ItemKind.Button, favourite: true).Why);
            Assert.AreEqual(NoSale.Ground, Prices.Pays(ItemKind.Stone).Why);
            Assert.AreEqual(NoSale.TooLittle, Prices.Pays(ItemKind.SnipperHammer).Why);
            Assert.AreEqual(NoSale.TooLittle, Prices.Pays(ItemKind.Hook).Why);
        }

        [Test]
        public void WhatCrumbDoesNotTakeIsNotTakenStrongerEither()
        {
            // No recipe makes this one, but a character who visits can bring it.
            var raised = new Thing(ItemKind.Doorknocker, 3);
            Paid paid = Prices.Pays(raised), marked = Prices.Pays(raised, favourite: true);
            Assert.AreEqual((0, NoSale.Boss), (paid.Coins, paid.Why));
            Assert.AreEqual((0, NoSale.Favourite), (marked.Coins, marked.Why));
        }

        [Test]
        public void EverythingABossGivesButJellyIsABossPiece()
        {
            var given = new List<ItemKind>(Uncle.Swallows);
            foreach (BossPrize prize in BossPrize.All)
            {
                given.AddRange(prize.Weapons);
                given.AddRange(new[] { prize.Material.Kind, prize.First, prize.Remembered });
            }
            foreach (ItemKind kind in given.Where(kind => kind != ItemKind.None && kind != ItemKind.Jelly))
                Assert.AreEqual(NoSale.Boss, Prices.Pays(kind).Why, kind.ToString());
        }

        [Test]
        public void MakingNeverEarnsMoreThanSellingWhatItIsMadeOf()
        {
            // The Producer's one named exception (3I.1): Rest at the Brewing Shelf. It takes a minute or a Light, and
            // BrewingShelfTests holds that nobody can buy what goes into it for less. No other brewing is excused.
            Recipe rest = Recipe.All.Single(recipe => recipe.Station == ItemKind.BrewingShelf && recipe.Makes.Any(made => made.Kind == ItemKind.RestPotion));
            Assert.AreEqual("1 x Glowbud, 2 x Glass, 2 x Lampcap", string.Join(", ", rest.Needs.Select(need => need.ToString()).OrderBy(need => need, StringComparer.Ordinal)));
            Assert.AreEqual("2 x RestPotion", string.Join(", ", rest.Makes));
            Assert.AreEqual((6, 12), (Brings(rest.Needs), Brings(rest.Makes)));
            Assert.AreEqual((true, 60.0, 1), (rest.IsBatch, Brewing.Seconds, Brewing.LightToFinish));

            foreach (Recipe recipe in Recipe.All.Where(recipe => recipe.UpgradesTo == 0 && recipe != rest))
                Assert.LessOrEqual(Brings(recipe.Makes), Brings(recipe.Needs), recipe.Makes[0].ToString());
            foreach (Recipe recipe in Recipe.All.Where(recipe => recipe.UpgradesTo > 0))
                foreach (ItemKind weapon in Kinds.Where(kind => Item.Of(kind).Group == ItemGroup.Weapon
                    && Item.Of(kind).Stage < recipe.UpgradesTo))
                    Assert.LessOrEqual(Prices.Pays(new Thing(weapon, recipe.UpgradesTo)).Coins,
                        Prices.Pays(weapon).Coins + Brings(recipe.Needs), weapon.ToString());
        }

        [Test]
        public void ABrewingShelfPaysHalfOfWhatWentIntoIt() => Assert.AreEqual(
            Brings(Recipe.All.Single(recipe => recipe.Makes.Any(made => made.Kind == ItemKind.BrewingShelf)).Needs) / 2,
            Prices.Pays(ItemKind.BrewingShelf).Coins);

        [Test]
        public void LampsBringLessThanWhatTheyAreMadeOf()
        {
            Assert.AreEqual(2, 2 * Prices.Pays(ItemKind.Lamp).Coins);
            Assert.AreEqual(6, 2 * Prices.Pays(ItemKind.Scrap).Coins + Prices.Pays(ItemKind.LampOil).Coins);
        }

        private static int Brings(IEnumerable<ItemCount> counts) =>
            counts.Sum(one => one.Count * Prices.Pays(one.Kind).Coins);

        [Test]
        public void CrumbSellsLampOilAndRestPotions()
        {
            CollectionAssert.AreEquivalent(new[] { ItemKind.LampOil, ItemKind.RestPotion },
                Prices.Sold.Where(offer => offer.Seller == ResidentKind.Crumb).Select(offer => offer.Thing.Kind));
            Offer oil = Prices.Asks(ResidentKind.Crumb, ItemKind.LampOil);
            Offer potion = Prices.Asks(ResidentKind.Crumb, ItemKind.RestPotion);
            Assert.AreEqual((4, 0), (oil.Coins, oil.PerDay));
            Assert.AreEqual((30, 5), (potion.Coins, potion.PerDay));
        }

        [Test]
        public void PegShopSellsFiveThingsAndFifteenPaintPotsWithoutADailyLimit()
        {
            byte[] expectedColours = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 25, 26, 27 };
            var rows = Prices.Sold.Where(offer => offer.Seller == ResidentKind.Peg).ToArray();
            CollectionAssert.AreEqual(new[]
            {
                (ItemKind.Door, 12, 0), (ItemKind.Table, 40, 0), (ItemKind.Chair, 40, 0),
                (ItemKind.Chest, 40, 0), (ItemKind.Bed, 60, 0)
            }, rows.Take(5).Select(offer => (offer.Thing.Kind, offer.Coins, offer.PerDay)));
            CollectionAssert.AreEqual(expectedColours, rows.Skip(5).Select(offer => offer.Thing.Colour));
            Assert.IsTrue(rows.Skip(5).All(offer => offer.Thing.Kind == ItemKind.PaintPot && offer.Coins == 12 && offer.PerDay == 0));
            foreach (byte bad in new byte[] { 0, 13, 24, 28 })
                Assert.IsNull(Prices.Asks(ResidentKind.Peg, new Thing(ItemKind.PaintPot, colour: bad)));
            Assert.AreEqual(3, Prices.Pays(new Thing(ItemKind.PaintPot, colour: 1)).Coins);
            foreach (ItemKind tool in new[] { ItemKind.Brush, ItemKind.PaintRoller, ItemKind.Scraper })
                Assert.AreEqual(NoSale.TooLittle, Prices.Pays(tool).Why);
        }

        [TestCase(ItemKind.Door, 3, 6)]
        [TestCase(ItemKind.Table, 4, 8)]
        [TestCase(ItemKind.Chair, 2, 4)]
        [TestCase(ItemKind.Chest, 6, 12)]
        [TestCase(ItemKind.Bed, 12, 32)]
        public void PegShopCostsMoreThanCrumbPaysWholeOrInParts(ItemKind kind, int whole, int parts)
        {
            Offer offer = Prices.Asks(ResidentKind.Peg, kind);
            Assert.NotNull(offer);
            Assert.IsNull(Prices.Asks(ResidentKind.Crumb, kind));
            Assert.AreEqual(whole, Prices.Pays(offer.Thing).Coins);
            Assert.Less(whole, offer.Coins);
            // Even returning every ingredient of any Workbench recipe cannot earn the price back.
            var recipes = Recipe.All.Where(recipe => recipe.Makes.Any(one => one.Kind == kind)).ToArray();
            Assert.IsNotEmpty(recipes);
            foreach (Recipe recipe in recipes)
            {
                Assert.AreEqual(ItemKind.Workbench, recipe.Station);
                Assert.AreEqual(1, recipe.Makes.Single().Count);
                Assert.AreEqual(recipe.Stage, offer.Thing.Stage);
                Assert.AreEqual(parts, Brings(recipe.Needs));
                Assert.Less(Brings(recipe.Needs), offer.Coins);
                foreach (ItemCount ingredient in recipe.Needs)
                    Assert.IsFalse(Recipe.All.Any(r => r.Makes.Any(one => one.Kind == ingredient.Kind)),
                        $"Check further ways to take apart {ingredient.Kind}.");
            }
        }

        [Test]
        public void WhatIsNotOfferedIsNotSold()
        {
            Assert.IsNull(Prices.Asks(ResidentKind.Crumb, ItemKind.RopeShot));
            Assert.IsNull(Prices.Asks(ResidentKind.Crumb, new Thing(ItemKind.RestPotion, 2)));
            // Somebody else sells only what has their name on it.
            Assert.IsNull(Prices.Asks(ResidentKind.Peg, ItemKind.LampOil));
            Assert.IsNull(Prices.Asks(ResidentKind.Crumb, new Thing(ItemKind.PaintPot, colour: 1)));
        }

        [Test]
        public void EverythingCrumbSellsCostsMoreThanCrumbPaysForIt()
        {
            foreach (Offer offer in Prices.Sold)
                Assert.Greater(offer.Coins, Prices.Pays(offer.Thing).Coins, offer.Thing.ToString());
        }

        [Test]
        public void EverySwapThatIsAllowedBringsLessThanTheThreeThatWereGiven()
        {
            int allowed = 0;
            foreach (ItemKind give in Kinds)
                foreach (ItemKind get in Kinds.Where(get => Prices.MaySwap(give, get)))
                {
                    allowed++;
                    Assert.Less(Prices.Pays(get).Coins, 3 * Prices.Pays(give).Coins, $"{give} for {get}");
                }
            Assert.Greater(allowed, 0);
        }

        [TestCase(ItemKind.Button, ItemKind.BedSpring, true)]
        [TestCase(ItemKind.Button, ItemKind.PaperWing, true, Description = "the same stage")]
        [TestCase(ItemKind.Scrap, ItemKind.Jelly, true)]
        [TestCase(ItemKind.Jelly, ItemKind.Scrap, true)]
        [TestCase(ItemKind.Felt, ItemKind.Button, false, Description = "a higher stage")]
        [TestCase(ItemKind.Button, ItemKind.Button, false)]
        [TestCase(ItemKind.BellBronze, ItemKind.Button, false)]
        [TestCase(ItemKind.ColdIronOre, ItemKind.BellBronze, false)]
        [TestCase(ItemKind.Timber, ItemKind.Scrap, false, Description = "a Block")]
        [TestCase(ItemKind.Button, ItemKind.Timber, false)]
        public void Swaps(ItemKind give, ItemKind get, bool allowed) => Assert.AreEqual(allowed, Prices.MaySwap(give, get));

        [Test]
        public void AFavouritePlaceGivesNothingToSwap()
        {
            Assert.IsFalse(Prices.MaySwap(ItemKind.Button, ItemKind.BedSpring, favourite: true));
        }
    }
}
