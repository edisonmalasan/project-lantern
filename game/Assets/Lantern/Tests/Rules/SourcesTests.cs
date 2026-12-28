using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>Slice 1 of docs/sandbox/ticket-ask-crumb.md (#100): where things come from, and BossPrize.All.</summary>
    public sealed class SourcesTests
    {
        private static IEnumerable<ItemKind> KnownItems => ((ItemKind[])Enum.GetValues(typeof(ItemKind)))
            .Where(kind => kind != ItemKind.None);

        // Temporary allowlist for items whose source ticket is not built yet: Peg sells the pot of paint, and the tools come with the first one
        // (#95, slice 4).
        // Items 143 to 145 (Stamp, MapLetter, ReturnedPost) already have LostPostman in Mob.cs.
        private static readonly HashSet<ItemKind> WaitingForSourceTicket = new HashSet<ItemKind>
        {
            ItemKind.PaintPot,
            ItemKind.Brush,
            ItemKind.PaintRoller,
            ItemKind.Scraper
        };

        [Test]
        public void EveryKnownItemHasAtLeastOneSourceAndNoneTwice()
        {
            foreach (ItemKind kind in KnownItems)
            {
                IReadOnlyList<Source> got = Sources.Of(kind);
                CollectionAssert.AllItemsAreUnique(got, kind.ToString());
                if (WaitingForSourceTicket.Contains(kind))
                    Assert.IsEmpty(got, $"{kind} now has a source; take it out of WaitingForSourceTicket.");
                else
                    Assert.IsNotEmpty(got, $"{kind} has no source.");
            }
        }

        [Test]
        public void UnknownItemThrows()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => Sources.Of(ItemKind.None));
            Assert.Throws<ArgumentOutOfRangeException>(() => Sources.Of((ItemKind)999));
        }

        [Test]
        public void BossPrizeAllListsEveryBossWithItsOwnNumber()
        {
            CollectionAssert.AreEqual(new[] { Hush.Prize, Uncle.Prize, NobodyHome.Prize }, BossPrize.All);
            Assert.AreEqual(Hush.Number, Hush.Prize.Boss);
            Assert.AreEqual(Uncle.Number, Uncle.Prize.Boss);
            CollectionAssert.AllItemsAreUnique(BossPrize.All.Select(prize => prize.Boss));
            Assert.Throws<ArgumentOutOfRangeException>(() => new BossPrize(0, new Stack(ItemKind.Jelly, 1), Array.Empty<ItemKind>()));
        }

        // ---- Every row of the Slice 1 table in docs/sandbox/ticket-ask-crumb.md, written by hand.

        [Test]
        public void Scrap() => CollectionAssert.AreEqual(
            new[] { Source.Gather(ObjectKind.ScrapHeap), Source.MobOften(MobKind.Trundler), Source.Pots, Source.Chests },
            Sources.Of(ItemKind.Scrap));

        [Test]
        public void ButtonIncludesEveryMobThatDropsItInNumberOrder() => CollectionAssert.AreEqual(
            new[] { Source.MobOften(MobKind.ButtonThief), Source.MobOften(MobKind.SevenCoats), Source.MobOften(MobKind.PantomimeCamel), Source.Chests },
            Sources.Of(ItemKind.Button));

        [Test]
        public void LampOil() => CollectionAssert.AreEqual(
            new[] { Source.Sold(ResidentKind.Crumb, 4), Source.MobOften(MobKind.MothLamp), Source.Pots },
            Sources.Of(ItemKind.LampOil));

        [Test]
        public void TimberListsAllThreeTreesWithNoBirchThenMobs() => CollectionAssert.AreEqual(
            new[] { Source.Gather(ObjectKind.Tree), Source.Gather(ObjectKind.Fir), Source.Gather(ObjectKind.Palm),
                Source.MobOften(MobKind.StillComing), Source.MobRare(MobKind.Gulp) },
            Sources.Of(ItemKind.Timber));

        [Test]
        public void BrassBar() => CollectionAssert.AreEqual(
            new[] { Source.Made(ItemKind.Forge2), Source.Chests },
            Sources.Of(ItemKind.BrassBar));

        [Test]
        public void Door() => CollectionAssert.AreEqual(
            new[] { Source.Sold(ResidentKind.Peg, 12), Source.Made(ItemKind.Workbench), Source.MobOften(MobKind.StillComing) },
            Sources.Of(ItemKind.Door));

        [Test]
        public void PopperIsInChestsAndNotInPotsOfActivePlaces() => CollectionAssert.AreEqual(
            new[] { Source.Made(ItemKind.Workbench), Source.Chests },
            Sources.Of(ItemKind.Popper));

        [Test]
        public void LeadPipeListsDownpipeOnceThoughItDropsItTwice() => CollectionAssert.AreEqual(
            new[] { Source.MobOften(MobKind.Downpipe), Source.Chests },
            Sources.Of(ItemKind.LeadPipe));

        [Test]
        public void BouncingBoots() => CollectionAssert.AreEqual(
            new[] { Source.MobOften(MobKind.LuckyGulp), Source.Chests, Source.MobRare(MobKind.Gulp) },
            Sources.Of(ItemKind.BouncingBoots));

        [Test]
        public void JellyListsAllThreeGulpsByNumberThenGreatUncleThenChests() => CollectionAssert.AreEqual(
            new[] { Source.MobOften(MobKind.Gulp), Source.MobOften(MobKind.FrostGulp), Source.MobOften(MobKind.SandGulp),
                Source.Beaten(Uncle.Number), Source.Chests },
            Sources.Of(ItemKind.Jelly));

        [Test]
        public void Ice() => CollectionAssert.AreEqual(
            new[] { Source.Ground, Source.MobOften(MobKind.FrostGulp), Source.MobOften(MobKind.UmbrellaBat), Source.Chests },
            Sources.Of(ItemKind.Ice));

        [Test]
        public void ThighBoneHasOwnLineForNobodysTracks() => CollectionAssert.AreEqual(
            new[] { Source.Chests, Source.MobRare(MobKind.NobodysTracks) },
            Sources.Of(ItemKind.ThighBone));

        // The Night's own rule gives it, so no table of drops lists it.
        [Test]
        public void TheOtherBootComesFromTheStallAndFromACrossBootWithLuck()
        {
            CollectionAssert.AreEqual(new[] { Source.Stall(10), Source.MobRare(MobKind.CrossBoot) }, Sources.Of(ItemKind.OtherBoot));
            Assert.IsEmpty(MobDrops.LinesOf(MobKind.CrossBoot));
        }

        [Test]
        public void AllThatTheStallSellsAndNothingElseComesFromIt()
        {
            foreach (ItemKind kind in KnownItems)
                CollectionAssert.AreEqual(Stall.Stock.Where(one => one.Kind == kind).Select(one => Source.Stall(one.Tickets)),
                    Sources.Of(kind).Where(one => one.Kind == SourceKind.Stall), kind.ToString());
        }

        [Test]
        public void AClaimTicketIsForPairsAndABunIsForPeg()
        {
            foreach (ItemKind kind in KnownItems)
            {
                Source[] own = kind == ItemKind.ClaimTicket ? new[] { Source.Pairs }
                    : kind == ItemKind.Bun || kind == ItemKind.ColdBun ? new[] { Source.Quest } : new Source[0];
                IReadOnlyList<Source> got = Sources.Of(kind);
                CollectionAssert.AreEqual(own, own.Length > 0 ? got : got.Where(one => one == Source.Pairs || one == Source.Quest), kind.ToString());
            }
        }

        [Test]
        public void GulpInsideSplitsAtOneInThree()
        {
            // 40 of 100 is at least 1 in 3: often.
            CollectionAssert.AreEqual(new[] { Source.MobOften(MobKind.Gulp) }, Sources.Of(ItemKind.FlowerSeed));
            // 10 of 100 is rarer than 1 in 3: with luck.
            CollectionAssert.AreEqual(new[] { Source.MobRare(MobKind.Gulp) }, Sources.Of(ItemKind.Honey));
        }

        [Test]
        public void LampShowsFullOrderThroughStart() => CollectionAssert.AreEqual(
            new[] { Source.Made(ItemKind.None), Source.Pots, Source.Chests, Source.Start },
            Sources.Of(ItemKind.Lamp));

        [Test]
        public void RestPotionHasNoStepThreeChestRowYet() => CollectionAssert.AreEqual(
            new[] { Source.Sold(ResidentKind.Crumb, 30) },
            Sources.Of(ItemKind.RestPotion));

        [Test]
        public void Stone() => CollectionAssert.AreEqual(
            new[] { Source.Ground, Source.MobRare(MobKind.Gulp) },
            Sources.Of(ItemKind.Stone));

        [Test]
        public void SandListsTheGroundOnceFromTwoNaturalBlocks() => CollectionAssert.AreEqual(
            new[] { Source.Ground, Source.MobOften(MobKind.SandGulp) },
            Sources.Of(ItemKind.Sand));

        [Test]
        public void CutSandstoneFallsBackToNonNaturalGround() => CollectionAssert.AreEqual(
            new[] { Source.Ground },
            Sources.Of(ItemKind.CutSandstone));

        [Test]
        public void BossMaterialAndSwallowedObjects()
        {
            CollectionAssert.AreEqual(new[] { Source.Beaten(Hush.Number) }, Sources.Of(ItemKind.BellBronze));
            CollectionAssert.AreEqual(new[] { Source.Beaten(Uncle.Number) }, Sources.Of(ItemKind.Boat));
            CollectionAssert.AreEqual(new[] { Source.Beaten(Uncle.Number) }, Sources.Of(ItemKind.AppleTree));
        }

        [Test]
        public void PlanOnlyChestWeaponsHaveOwnLine()
        {
            CollectionAssert.AreEqual(new[] { Source.Chests }, Sources.Of(ItemKind.LowNote));
            CollectionAssert.AreEqual(new[] { Source.Chests }, Sources.Of(ItemKind.GrumpyBox));
        }

        [Test]
        public void AcornHasOwnLineForHillRam() => CollectionAssert.AreEqual(
            new[] { Source.MobOften(MobKind.HillRam) },
            Sources.Of(ItemKind.Acorn));

        [Test]
        public void SnipperHammerIsMadeAndFirstHammerIsFromStart()
        {
            CollectionAssert.AreEqual(new[] { Source.Made(ItemKind.Forge2) }, Sources.Of(ItemKind.SnipperHammer));
            CollectionAssert.AreEqual(new[] { Source.Start }, Sources.Of(ItemKind.Hammer));
        }

        // ---- Every remaining rule of section 5.

        [Test]
        public void WildObjectsUseForWildNotObjectName()
        {
            foreach (ItemKind kind in new[] { ItemKind.FlatStone, ItemKind.Lampcap, ItemKind.Cactus,
                ItemKind.FrostMint, ItemKind.Saltwort, ItemKind.StreetLamp })
                CollectionAssert.AreEqual(new[] { Source.Wild }, Sources.Of(kind), kind.ToString());
            CollectionAssert.AreEqual(new[] { Source.Wild, Source.MobRare(MobKind.Gulp) }, Sources.Of(ItemKind.Glowbud));
        }

        [Test]
        public void GatherAlsoReadsAtFootAndOldBed()
        {
            CollectionAssert.AreEqual(new[] { Source.Gather(ObjectKind.Fir) }, Sources.Of(ItemKind.FirCone));
            CollectionAssert.AreEqual(new[] { Source.Gather(ObjectKind.OldBed) }, Sources.Of(ItemKind.BedSpring));
        }

        [Test]
        public void BuiltBlocksAndSummerBeetleGlassAreLeftOut()
        {
            CollectionAssert.AreEqual(new[] { Source.Made(ItemKind.Forge2) }, Sources.Of(ItemKind.Brick));
            CollectionAssert.AreEqual(new[] { Source.Made(ItemKind.Forge2) }, Sources.Of(ItemKind.Glass));
            CollectionAssert.AreEqual(new[] { Source.Made(ItemKind.None) }, Sources.Of(ItemKind.Platform));
            CollectionAssert.AreEqual(new[] { Source.MobOften(MobKind.SummerBeetle) }, Sources.Of(ItemKind.SummerGem));
        }

        [Test]
        public void BossWeaponsFirstAndRememberedComeFromBossPrize()
        {
            CollectionAssert.AreEqual(new[] { Source.Beaten(Hush.Number) }, Sources.Of(ItemKind.Doorknocker));
            CollectionAssert.AreEqual(new[] { Source.Beaten(Hush.Number) }, Sources.Of(ItemKind.Reel));
            CollectionAssert.AreEqual(new[] { Source.Beaten(Uncle.Number) }, Sources.Of(ItemKind.SoftLanding));
            CollectionAssert.AreEqual(new[] { Source.Beaten(Uncle.Number) }, Sources.Of(ItemKind.PondOnAStick));
        }

        [Test]
        public void SpecialShotsAppearInBothPotsAndChests() => CollectionAssert.AreEqual(
            new[] { Source.Made(ItemKind.Workbench), Source.Pots, Source.Chests },
            Sources.Of(ItemKind.RopeShot));

        [Test]
        public void ForgeThreeRecipesAndStartToolsAreReadFromTables()
        {
            CollectionAssert.AreEqual(new[] { Source.Made(ItemKind.Forge2) }, Sources.Of(ItemKind.Forge3));
            CollectionAssert.AreEqual(new[] { Source.Made(ItemKind.Forge3) }, Sources.Of(ItemKind.ColdIronBar));
            CollectionAssert.AreEqual(new[] { Source.Start }, Sources.Of(ItemKind.ScrapPick));
            CollectionAssert.AreEqual(new[] { Source.Start }, Sources.Of(ItemKind.Axe));
            CollectionAssert.AreEqual(new[] { Source.Made(ItemKind.Workbench), Source.Start }, Sources.Of(ItemKind.StrayHand));
        }

        [Test]
        public void LostPostmanDropsGiveSourcesToItems143To145()
        {
            CollectionAssert.AreEqual(new[] { Source.MobOften(MobKind.LostPostman) }, Sources.Of(ItemKind.Stamp));
            CollectionAssert.AreEqual(new[] { Source.MobOften(MobKind.LostPostman) }, Sources.Of(ItemKind.MapLetter));
            CollectionAssert.AreEqual(new[] { Source.MobRare(MobKind.LostPostman) }, Sources.Of(ItemKind.ReturnedPost));
        }

        [Test]
        public void LongMeadowFindsHaveMadeAndMobSources()
        {
            CollectionAssert.AreEqual(new[] { Source.Made(ItemKind.Workbench) }, Sources.Of(ItemKind.TurnipLamp));
            CollectionAssert.AreEqual(new[] { Source.Made(ItemKind.Workbench), Source.Chests, Source.MobRare(MobKind.HillRam) },
                Sources.Of(ItemKind.HardHead));
            CollectionAssert.AreEqual(new[] { Source.Made(ItemKind.Workbench) }, Sources.Of(ItemKind.ConeLamp));
            CollectionAssert.AreEqual(new[] { Source.Made(ItemKind.Workbench) }, Sources.Of(ItemKind.ShadeLamp));
            CollectionAssert.AreEqual(new[] { Source.Made(ItemKind.Workbench), Source.Chests, Source.MobRare(MobKind.FrostGulp) },
                Sources.Of(ItemKind.ThumbSkates));
            CollectionAssert.AreEqual(new[] { Source.Made(ItemKind.Workbench), Source.Chests, Source.MobRare(MobKind.KindShade) },
                Sources.Of(ItemKind.ParasolHat));
        }

        [Test]
        public void SourceEqualityChecksEveryField()
        {
            Assert.IsTrue(Source.Sold(ResidentKind.Crumb, 4) == Source.Sold(ResidentKind.Crumb, 4));
            Assert.IsTrue(Source.Sold(ResidentKind.Crumb, 4) != Source.Sold(ResidentKind.Crumb, 30));
            Assert.IsTrue(Source.Sold(ResidentKind.Crumb, 4) != Source.Sold(ResidentKind.Peg, 4));
            Assert.IsTrue(Source.Stall(10) == Source.Stall(10));
            Assert.IsTrue(Source.Stall(10) != Source.Stall(15));
            Assert.IsTrue(Source.Made(ItemKind.Workbench) != Source.Made(ItemKind.Forge2));
            Assert.IsTrue(Source.MobOften(MobKind.Gulp) != Source.MobRare(MobKind.Gulp));
            Assert.IsTrue(Source.Beaten(Hush.Number) != Source.Beaten(Uncle.Number));
            Assert.AreEqual(Source.Sold(ResidentKind.Crumb, 4).GetHashCode(), Source.Sold(ResidentKind.Crumb, 4).GetHashCode());
            Assert.IsFalse(Source.Pots.Equals("Pots"));
        }
    }
}
