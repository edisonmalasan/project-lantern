using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>Slice 3 of docs/sandbox/ticket-ask-crumb.md (#100): the card of "What is this for?".</summary>
    public sealed class WhatForTests
    {
        private static readonly Guid Id = new Guid("6ba7b810-9dad-11d1-80b4-00c04fd430c8");
        private static readonly Body Player = new Body(30.5f, 30.5f, 0.8f, 0.8f);

        private static readonly ItemKind[] SixKinds = { ItemKind.Button, ItemKind.Felt, ItemKind.Scrap, ItemKind.Timber,
            ItemKind.PaperWing, ItemKind.FrostMint };

        private static byte[] Closed(IEnumerable<byte> bytes)
        {
            byte[] data = bytes.ToArray();
            uint number = 2166136261;
            foreach (byte one in data)
                number = unchecked((number ^ one) * 16777619);
            return data.Concat(BitConverter.GetBytes(number)).ToArray();
        }

        private static byte[] Record(char mark, Action<BinaryWriter> write)
        {
            using var bytes = new MemoryStream();
            using var writer = new BinaryWriter(bytes);
            writer.Write((byte)mark);
            writer.Write((byte)1);
            write(writer);
            return Closed(bytes.ToArray());
        }

        private static byte[] Part(byte[] record) => BitConverter.GetBytes(record.Length).Concat(record).ToArray();

        /// <summary>Somebody who has held just these kinds and met just these: as their file says it.</summary>
        private static SavedCharacter Who(ItemKind[] known, MobKind[] mobs = null, int[] bosses = null, Bag bag = null)
        {
            var blank = new SavedCharacter(Id, "Wren", bag ?? new Bag());
            byte[] knows = Record('K', writer =>
            {
                writer.Write(known.Length);
                foreach (ItemKind kind in known)
                    writer.Write((ushort)kind);
            });
            byte[] met = Record('E', writer =>
            {
                writer.Write(mobs?.Length ?? 0);
                foreach (MobKind mob in mobs ?? new MobKind[0])
                    writer.Write((byte)mob);
                writer.Write(bosses?.Length ?? 0);
                foreach (int boss in bosses ?? new int[0])
                    writer.Write((ushort)boss);
            });
            int end = 4 + Part(blank.PackKnown()).Length + Part(blank.Met.Pack()).Length;
            SavedCharacter who = SavedCharacter.Visitor(Closed(blank.Pack().SkipLast(end).Concat(Part(knows)).Concat(Part(met))));
            CollectionAssert.AreEquivalent(known, who.Known);
            return who;
        }

        private static ItemKind[] Kinds(params ItemKind[] kinds) => kinds;

        private static WhatFor Card(Thing about, SavedCharacter who, params Chest[] chests) => WhatFor.Of(about, who, chests);

        // ---- The rows

        [Test]
        public void AButtonNamesWhatIsKnownAndCountsTheMobsNotMet()
        {
            WhatFor card = Card(ItemKind.Button, Who(SixKinds, new[] { MobKind.ButtonThief }));

            CollectionAssert.AreEqual(Kinds(ItemKind.Bed), card.Makes);
            CollectionAssert.AreEqual(Kinds(ItemKind.PaperWing, ItemKind.Scrap, ItemKind.Felt), card.Swaps,
                "higher stage first; no Block, no higher stage, not itself");
            Assert.AreEqual(3, card.CrumbPays);
            CollectionAssert.AreEqual(new[] { Source.MobOften(MobKind.ButtonThief), Source.Chests }, card.From);
            Assert.AreEqual(2, card.Unknown, "Seven Coats and the Pantomime Camel");
            Assert.IsFalse(card.IsForNothing);
        }

        [Test]
        public void OnceTheyMeetTheOthersThoseAreNamedAndNothingIsUnknown()
        {
            WhatFor card = Card(ItemKind.Button,
                Who(SixKinds, new[] { MobKind.ButtonThief, MobKind.SevenCoats, MobKind.PantomimeCamel }.OrderBy(mob => mob).ToArray()));

            CollectionAssert.AreEqual(Sources.Of(ItemKind.Button), card.From);
            Assert.AreEqual(0, card.Unknown);
        }

        [Test]
        public void ABrassBarMakesAllThisInTheOrderOfTheRecipes()
        {
            ItemKind[] all = Kinds(ItemKind.Hook, ItemKind.LampPost, ItemKind.PearlLamp, ItemKind.SnipperAxe, ItemKind.SnipperHammer,
                WhatFor.Stronger, ItemKind.BellPick, ItemKind.DinnerBell, ItemKind.LamplighterCage, ItemKind.LamplighterCoat,
                ItemKind.LamplighterBoots, ItemKind.Forge3, ItemKind.Conker, ItemKind.BrewingShelf);

            WhatFor card = Card(ItemKind.BrassBar, Who(Kinds(ItemKind.BrassBar)));
            CollectionAssert.AreEqual(all, card.Makes);
            CollectionAssert.AreEqual(new[] { Source.Chests }, card.From);
            Assert.AreEqual(1, card.Unknown, "that it can be made, for whoever has held no brass ore");

            card = Card(ItemKind.BrassBar, Who(Kinds(ItemKind.BrassBar, ItemKind.BrassOre)));
            CollectionAssert.AreEqual(new[] { Source.Made(ItemKind.Forge2), Source.Chests }, card.From);
            Assert.AreEqual(0, card.Unknown);

            card = Card(ItemKind.BrassBar, Who(Kinds()));
            CollectionAssert.IsEmpty(card.Makes);
            Assert.AreEqual(all.Length + 1, card.Unknown, "a stronger weapon is one of them, and that it can be made");
        }

        [Test]
        public void ScrapMakesEightThings()
        {
            WhatFor card = Card(ItemKind.Scrap, Who(Kinds(ItemKind.Scrap)));

            CollectionAssert.AreEqual(Kinds(ItemKind.Lamp, ItemKind.StrayHand, ItemKind.Springbow, ItemKind.PocketCandle,
                ItemKind.WalkingKettle, ItemKind.Chest, ItemKind.Forge2, ItemKind.RopeShot), card.Makes);
            CollectionAssert.IsEmpty(card.Swaps, "what they do not know is left out and not counted");
            Assert.AreEqual(2, card.CrumbPays);
            CollectionAssert.AreEqual(new[] { Source.Gather(ObjectKind.ScrapHeap), Source.Pots, Source.Chests }, card.From);
            Assert.AreEqual(1, card.Unknown, "the Trundler");
        }

        [Test]
        public void TheOtherBootNamesTheStallAndTheCrossBootOnceTheyMetIt()
        {
            WhatFor card = Card(ItemKind.OtherBoot, Who(Kinds()));
            CollectionAssert.AreEqual(new[] { Source.Stall(10) }, card.From);
            Assert.AreEqual((108, 1, false), (card.CrumbPays, card.Unknown, card.StallTakes));
            card = Card(ItemKind.OtherBoot, Who(Kinds(), new[] { MobKind.CrossBoot }));
            CollectionAssert.AreEqual(new[] { Source.Stall(10), Source.MobRare(MobKind.CrossBoot) }, card.From);
            Assert.AreEqual(0, card.Unknown);
        }

        [Test]
        public void OnlyTheStallWantsAClaimTicket()
        {
            WhatFor card = Card(ItemKind.ClaimTicket, Who(Kinds()));
            CollectionAssert.AreEqual(new[] { Source.Pairs }, card.From);
            Assert.AreEqual((true, 0, 0, false), (card.StallTakes, card.CrumbPays, card.Unknown, card.IsForNothing));
            foreach (ItemKind kind in ((ItemKind[])Enum.GetValues(typeof(ItemKind))).Where(kind => kind != ItemKind.None && kind != ItemKind.ClaimTicket))
                Assert.IsFalse(Card(kind, Who(Kinds())).StallTakes, kind.ToString());
        }

        [Test]
        public void AThingNeverHeldHasItsCardToo()
        {
            WhatFor card = Card(ItemKind.RopeShot, Who(Kinds(ItemKind.Scrap)));
            CollectionAssert.IsEmpty(card.Makes);
            CollectionAssert.IsEmpty(card.Swaps);
            Assert.AreEqual(0, card.CrumbPays);
            CollectionAssert.AreEqual(new[] { Source.Made(ItemKind.Workbench), Source.Pots, Source.Chests }, card.From);
            Assert.AreEqual(0, card.Unknown);

            card = Card(ItemKind.RopeShot, Who(Kinds(ItemKind.Timber)));
            CollectionAssert.AreEqual(new[] { Source.Pots, Source.Chests }, card.From, "neither thread wax nor scrap was held");
            Assert.AreEqual(1, card.Unknown);
        }

        [Test]
        public void WhatIsMadeFromAThingNeverHeldIsNamedOnlyThroughAnotherMaterial()
        {
            WhatFor card = Card(ItemKind.LeadPipe, Who(Kinds()));
            CollectionAssert.IsEmpty(card.Makes);
            Assert.AreEqual(4, card.Unknown, "lamp post, Popper, Brewing Shelf and the Downpipe");

            card = Card(ItemKind.LeadPipe, Who(Kinds(ItemKind.BrassBar)));
            CollectionAssert.AreEqual(Kinds(ItemKind.LampPost, ItemKind.BrewingShelf), card.Makes);
            Assert.AreEqual(2, card.Unknown, "the Popper and the Downpipe");
        }

        [Test]
        public void BellBronzeNamesOldHushOnlyToWhoeverBeatHim()
        {
            WhatFor beatHim = Card(ItemKind.BellBronze, Who(Kinds(ItemKind.BellBronze, ItemKind.Scrap), bosses: new[] { Hush.Number })),
                fromAFriend = Card(ItemKind.BellBronze, Who(Kinds(ItemKind.BellBronze, ItemKind.Scrap)));

            foreach (WhatFor card in new[] { beatHim, fromAFriend })
            {
                CollectionAssert.AreEqual(Kinds(ItemKind.BellPick, ItemKind.Forge3), card.Makes);
                CollectionAssert.IsEmpty(card.Swaps, "no boss's material is swapped");
                Assert.AreEqual(0, card.CrumbPays);
            }
            CollectionAssert.AreEqual(new[] { Source.Beaten(Hush.Number) }, beatHim.From);
            Assert.AreEqual(0, beatHim.Unknown);
            CollectionAssert.IsEmpty(fromAFriend.From);
            Assert.AreEqual(1, fromAFriend.Unknown);
        }

        [Test]
        public void AMobWithLuckIsNamedOnlyToWhoeverMetIt()
        {
            WhatFor card = Card(ItemKind.Honey, Who(Kinds(ItemKind.Honey)));
            CollectionAssert.IsEmpty(card.From);
            Assert.AreEqual(1, card.Unknown);

            card = Card(ItemKind.Honey, Who(Kinds(ItemKind.Honey), new[] { MobKind.Gulp }));
            CollectionAssert.AreEqual(new[] { Source.MobRare(MobKind.Gulp) }, card.From);
            Assert.AreEqual(0, card.Unknown);
        }

        [Test]
        public void ItIsForNothingOnlyIfNoRowNamesAnything()
        {
            WhatFor boat = Card(ItemKind.Boat, Who(Kinds(ItemKind.Boat)));
            Assert.IsTrue(boat.IsForNothing);
            Assert.AreEqual(1, boat.Unknown, "what is only counted is not named");

            WhatFor pick = Card(ItemKind.ScrapPick, Who(Kinds()));
            CollectionAssert.AreEqual(new[] { Source.Start }, pick.From);
            Assert.IsFalse(pick.IsForNothing, "from the start");
            Assert.AreEqual((0, 0), (pick.CrumbPays, pick.Unknown));

            Assert.IsFalse(Card(ItemKind.Honey, Who(Kinds())).IsForNothing, "Crumb pays for it");
            Assert.IsFalse(Card(ItemKind.BellBronze, Who(Kinds(ItemKind.BellBronze))).IsForNothing, "something is made from it");
        }

        [Test]
        public void ThePriceIsThatOfTheVeryThingChosen()
        {
            SavedCharacter who = Who(Kinds());
            Assert.AreEqual(8, Card(new Thing(ItemKind.StrayHand, 1), who).CrumbPays);
            Assert.AreEqual(16, Card(new Thing(ItemKind.StrayHand, 2), who).CrumbPays);
            Assert.AreEqual(8, Card(ItemKind.StrayHand, who).CrumbPays, "by its name: a new one");
        }

        [Test]
        public void LongMeadowMaterialsAndTurnipLampSayWhatTheyAreFor()
        {
            WhatFor lantern = Card(ItemKind.TurnipLantern, Who(Kinds(ItemKind.TurnipLantern)));
            CollectionAssert.AreEqual(Kinds(ItemKind.TurnipLamp), lantern.Makes);
            CollectionAssert.IsEmpty(lantern.From);
            Assert.AreEqual(1, lantern.Unknown, "Crowcoat");

            WhatFor horn = Card(ItemKind.RootHorn, Who(Kinds(ItemKind.RootHorn)));
            CollectionAssert.AreEqual(Kinds(ItemKind.HardHead), horn.Makes);

            WhatFor lamp = Card(ItemKind.TurnipLamp, Who(Kinds()));
            Assert.AreEqual(3, lamp.CrumbPays);
            CollectionAssert.IsEmpty(lamp.From);
            Assert.AreEqual(1, lamp.Unknown);

            WhatFor knownLamp = Card(ItemKind.TurnipLamp, Who(Kinds(ItemKind.TurnipLantern)));
            CollectionAssert.AreEqual(new[] { Source.Made(ItemKind.Workbench) }, knownLamp.From);
            Assert.AreEqual(0, knownLamp.Unknown);
        }

        [Test]
        public void WhitewoodAndDunesMaterialsAndFindsSayWhatTheyAreFor()
        {
            WhatFor cone = Card(ItemKind.FirCone, Who(Kinds(ItemKind.FirCone)));
            CollectionAssert.AreEqual(Kinds(ItemKind.ConeLamp), cone.Makes);

            WhatFor ice = Card(ItemKind.Ice, Who(Kinds(ItemKind.Ice)));
            CollectionAssert.AreEqual(Kinds(ItemKind.ConeLamp, ItemKind.ThumbSkates), ice.Makes);

            WhatFor fur = Card(ItemKind.Fur, Who(Kinds(ItemKind.Fur)));
            CollectionAssert.AreEqual(Kinds(ItemKind.ThumbSkates), fur.Makes);

            WhatFor gem = Card(ItemKind.SummerGem, Who(Kinds(ItemKind.SummerGem)));
            CollectionAssert.AreEqual(Kinds(ItemKind.ThumbSkates), gem.Makes);

            WhatFor longBone = Card(ItemKind.LongBone, Who(Kinds(ItemKind.LongBone)));
            CollectionAssert.AreEqual(Kinds(ItemKind.ShadeLamp), longBone.Makes);

            WhatFor skin = Card(ItemKind.StripedSkin, Who(Kinds(ItemKind.StripedSkin)));
            CollectionAssert.AreEqual(Kinds(ItemKind.LongSting, ItemKind.ParasolHat), skin.Makes);

            WhatFor bandage = Card(ItemKind.Bandage, Who(Kinds(ItemKind.Bandage)));
            CollectionAssert.AreEqual(Kinds(ItemKind.ShadeLamp, ItemKind.ParasolHat), bandage.Makes);

            WhatFor sacking = Card(ItemKind.Sacking, Who(Kinds(ItemKind.Sacking)));
            CollectionAssert.AreEqual(Kinds(ItemKind.ShadeLamp, ItemKind.ParasolHat), sacking.Makes);

            WhatFor coneLamp = Card(ItemKind.ConeLamp, Who(Kinds()));
            Assert.AreEqual(3, coneLamp.CrumbPays);
            CollectionAssert.IsEmpty(coneLamp.From);
            Assert.AreEqual(1, coneLamp.Unknown);

            WhatFor knownConeLamp = Card(ItemKind.ConeLamp, Who(Kinds(ItemKind.FirCone, ItemKind.Ice, ItemKind.LampOil)));
            CollectionAssert.AreEqual(new[] { Source.Made(ItemKind.Workbench) }, knownConeLamp.From);
            Assert.AreEqual(0, knownConeLamp.Unknown);

            WhatFor shadeLamp = Card(ItemKind.ShadeLamp, Who(Kinds()));
            Assert.AreEqual(8, shadeLamp.CrumbPays);
            CollectionAssert.IsEmpty(shadeLamp.From);
            Assert.AreEqual(1, shadeLamp.Unknown);

            WhatFor knownShadeLamp = Card(ItemKind.ShadeLamp,
                Who(Kinds(ItemKind.LongBone, ItemKind.Sacking, ItemKind.Bandage, ItemKind.LampOil)));
            CollectionAssert.AreEqual(new[] { Source.Made(ItemKind.Workbench) }, knownShadeLamp.From);
            Assert.AreEqual(0, knownShadeLamp.Unknown);

            WhatFor knownSkates = Card(ItemKind.ThumbSkates, Who(Kinds(ItemKind.Ice, ItemKind.Fur, ItemKind.SummerGem)));
            CollectionAssert.Contains(knownSkates.From, Source.Made(ItemKind.Workbench));

            WhatFor knownHat = Card(ItemKind.ParasolHat, Who(Kinds(ItemKind.StripedSkin, ItemKind.Sacking, ItemKind.Bandage)));
            CollectionAssert.Contains(knownHat.From, Source.Made(ItemKind.Workbench));
        }

        [Test]
        public void WhatGoesIntoABatchSaysSoAndRestSaysThatItIsBrewed()
        {
            CollectionAssert.AreEqual(Kinds(ItemKind.RestPotion), Card(ItemKind.Glowbud, Who(Kinds(ItemKind.Glowbud))).Makes);
            CollectionAssert.AreEqual(Kinds(ItemKind.CandleWax, ItemKind.PocketCandle, ItemKind.RestPotion),
                Card(ItemKind.Lampcap, Who(Kinds(ItemKind.Lampcap))).Makes);
            CollectionAssert.AreEqual(Kinds(ItemKind.PearlLamp, ItemKind.GlassWall, ItemKind.BrewingShelf, ItemKind.RestPotion),
                Card(ItemKind.Glass, Who(Kinds(ItemKind.Glass))).Makes);

            WhatFor rest = Card(ItemKind.RestPotion, Who(Kinds(ItemKind.Glowbud)));
            CollectionAssert.AreEqual(new[] { Source.Sold(ResidentKind.Crumb, 30), Source.Made(ItemKind.BrewingShelf) }, rest.From);
            Assert.AreEqual((6, 0), (rest.CrumbPays, rest.Unknown));
            Assert.AreEqual(1, Card(ItemKind.RestPotion, Who(Kinds())).Unknown, "that it can be brewed");
        }

        [Test]
        public void ItIsMadeAnewWhenTheyKnowMore()
        {
            SavedCharacter who = new SavedCharacter(Id, "Wren", new Bag());
            WhatFor before = Card(ItemKind.LeadPipe, who);
            who.Follow(Who(Kinds(ItemKind.LeadPipe), new[] { MobKind.Downpipe }).Pack());
            WhatFor after = Card(ItemKind.LeadPipe, who);

            Assert.AreEqual((0, 4), (before.Makes.Count, before.Unknown));
            Assert.AreEqual((3, 0), (after.Makes.Count, after.Unknown));
        }

        [Test]
        public void EveryItemHasACardForWhoeverKnowsNothingAndNothingSecretIsOnIt()
        {
            SavedCharacter nobody = Who(Kinds());
            foreach (ItemKind kind in ((ItemKind[])Enum.GetValues(typeof(ItemKind))).Where(kind => kind != ItemKind.None))
            {
                WhatFor card = Card(kind, nobody);
                CollectionAssert.IsEmpty(card.Makes, kind.ToString());
                CollectionAssert.IsEmpty(card.Swaps, kind.ToString());
                Assert.IsFalse(card.From.Any(source => source.Kind == SourceKind.Made || source.Kind == SourceKind.MobOften
                    || source.Kind == SourceKind.MobRare || source.Kind == SourceKind.Boss), kind.ToString());
                Assert.AreEqual(kind, card.About.Kind);
            }
        }

        // ---- How many they have

        private static Bag WithButtons(bool favourite = false)
        {
            var bag = new Bag();
            bag.Put(9, new Stack(ItemKind.Button, 12), favourite);
            bag.Put(20, new Stack(ItemKind.Button, 5));
            bag.Put(21, new Stack(ItemKind.Felt, 7));
            return bag;
        }

        private static WorldObjects Empty() => new WorldObjects(new World(64, 64));

        private static Chest FourButtons(WorldObjects objects, WorldObject it)
        {
            it.Chest.Put(3, new Stack(ItemKind.Button, 4));
            it.Chest.Put(4, new Stack(ItemKind.Felt, 9));
            objects.Put(it);
            return it.Chest;
        }

        private static (int Have, int Bag, int Chests, bool HasChests) Counted(WorldObjects objects, Bag bag)
        {
            WhatFor card = WhatFor.Of(ItemKind.Button, Who(Kinds(), bag: bag), objects.PlacedChestsNear(Player));
            return (card.Have, card.InBag, card.InChests, card.HasChests);
        }

        [Test]
        public void ItCountsTheWholeBagAndTheChestsWithinSixteenBlocks()
        {
            WorldObjects objects = Empty();
            Chest chest = FourButtons(objects, new WorldObject(ItemKind.Chest, new Spot(46, 30)));
            Assert.AreEqual((21, 17, 4, true), Counted(objects, WithButtons()));
            Assert.AreEqual((21, 17, 4, true), Counted(objects, WithButtons(favourite: true)), "a mark changes nothing here");

            chest.SetNotForCrafting(true);
            Assert.AreEqual((17, 17, 0, false), Counted(objects, WithButtons()), "not for crafting");
        }

        [Test]
        public void AChestFurtherAwayAndAFoundOneDoNotCount()
        {
            WorldObjects objects = Empty();
            FourButtons(objects, new WorldObject(ItemKind.Chest, new Spot(47, 30)));
            FourButtons(objects, new WorldObject(ObjectKind.Chest, new Spot(33, 30)));
            Assert.AreEqual(1, objects.ChestsNear(Player).Count(), "the found one is near");
            Assert.AreEqual((17, 17, 0, false), Counted(objects, WithButtons()));
        }

        [Test]
        public void AnEmptyChestNearStillHasItsLine()
        {
            WorldObjects objects = Empty();
            objects.Put(new WorldObject(ItemKind.Chest, new Spot(33, 30)));
            Assert.AreEqual((17, 17, 0, true), Counted(objects, WithButtons()));
        }

        [Test]
        public void WhatIsWornIsNotCounted()
        {
            SavedCharacter who = Who(Kinds(), bag: Bag.ToStartWith());
            Assert.AreEqual(ItemKind.ScrapPick, who.Bag.Worn(Tool.Pick).Kind);
            Assert.AreEqual(0, Card(ItemKind.ScrapPick, who).Have);
        }

        [Test]
        public void PaintPotAndPainterToolsHaveTheirSourcesAndCrumbPrice()
        {
            SavedCharacter nobody = Who(Kinds());
            WhatFor pot = Card(new Thing(ItemKind.PaintPot, colour: 1), nobody);
            Assert.AreEqual(3, pot.CrumbPays);
            CollectionAssert.AreEqual(new[] { Source.Sold(ResidentKind.Peg, 12) }, pot.From);
            Assert.AreEqual(0, pot.Unknown);

            foreach (ItemKind tool in new[] { ItemKind.Brush, ItemKind.PaintRoller, ItemKind.Scraper })
            {
                WhatFor card = Card(tool, nobody);
                Assert.AreEqual(0, card.CrumbPays, tool.ToString());
                CollectionAssert.AreEqual(new[] { Source.PaintPot }, card.From, tool.ToString());
                Assert.AreEqual(0, card.Unknown, tool.ToString());
                Assert.IsFalse(card.IsForNothing, tool.ToString());
            }
        }
    }
}
