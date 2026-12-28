using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>What each kind of tree, plant, pot and heap gives (#83).</summary>
    public sealed class GatherTests
    {
        private static Rolls First => new Rolls(below => 0);
        private static Rolls Last => new Rolls(below => below - 1);

        [Test]
        public void WhateverIsUsedUpOrThereForEachHasOneLineAndNothingElseHas()
        {
            CollectionAssert.AreEquivalent(
                Enum.GetValues(typeof(ObjectKind)).Cast<ObjectKind>().Skip(1).Where(kind => ObjectType.Of(kind).IsUsedUp || ObjectType.Of(kind).IsForEach),
                Gather.All.Select(line => line.Kind));
            Assert.IsNull(Gather.Of(ObjectKind.Hook));
            Assert.IsNull(Gather.Of((ObjectKind)200));
        }

        [Test]
        public void OnlyAFirAndARoundTreeGiveSomethingMoreAtTheirFeet()
        {
            CollectionAssert.AreEquivalent(new[] { ObjectKind.Fir, ObjectKind.Tree },
                Gather.All.Where(line => line.AtFoot != null).Select(line => line.Kind));
            Gather fir = Gather.Of(ObjectKind.Fir);
            Assert.AreEqual(ObjectKind.Fir, fir.Kind);
            Assert.AreEqual(new[] { new Stack(ItemKind.Timber, 8), new Stack(ItemKind.FirCone, 1) }, fir.Falls(8, true, First, 0));
            Assert.AreEqual(new[] { new Stack(ItemKind.Timber, 8), new Stack(ItemKind.FirCone, 2) }, fir.Falls(8, true, Last, 0));
        }

        [Test]
        public void EachGivesWhatItsSheetSays()
        {
            var gives = new Dictionary<ObjectKind, (GatherBy, Stack)>
            {
                [ObjectKind.Tree] = (GatherBy.Axe, new Stack(ItemKind.Timber, 1)),
                [ObjectKind.Lampcap] = (GatherBy.Press, new Stack(ItemKind.Lampcap, 1)),
                [ObjectKind.Glowbud] = (GatherBy.Press, new Stack(ItemKind.Glowbud, 1)),
                [ObjectKind.Pot] = (GatherBy.Swing, default),
                [ObjectKind.ScrapHeap] = (GatherBy.Press, new Stack(ItemKind.Scrap, 4)),
                [ObjectKind.OldBed] = (GatherBy.Press, new Stack(ItemKind.BedSpring, 1)),
                [ObjectKind.FlatStone] = (GatherBy.Press, new Stack(ItemKind.FlatStone, 1)),
                [ObjectKind.StreetLamp] = (GatherBy.Press, new Stack(ItemKind.StreetLamp, 1)),
                [ObjectKind.SpareFlame] = (GatherBy.Press, default),
                [ObjectKind.Fir] = (GatherBy.Axe, new Stack(ItemKind.Timber, 1)),
                [ObjectKind.Palm] = (GatherBy.Axe, new Stack(ItemKind.Timber, 1)),
                [ObjectKind.Cactus] = (GatherBy.Axe, new Stack(ItemKind.Cactus, 1)),
                [ObjectKind.FrostMint] = (GatherBy.Press, new Stack(ItemKind.FrostMint, 1)),
                [ObjectKind.Saltwort] = (GatherBy.Press, new Stack(ItemKind.Saltwort, 1))
            };
            foreach (Gather line in Gather.All)
                Assert.AreEqual(gives[line.Kind], (line.By, line.Gives), line.Kind.ToString());
        }

        [Test]
        public void ACutTakesAsLongAsTheSheetSays()
        {
            Match says = Regex.Match(Sheets.Read("docs/sandbox/lands-table.md"), "one cut takes ([0-9.]+) s with the Axe and ([0-9.]+) s with the Snipper axe");
            Assert.IsTrue(says.Success);
            foreach ((int group, ItemKind axe) in new[] { (1, ItemKind.Axe), (2, ItemKind.SnipperAxe) })
                Assert.AreEqual(double.Parse(says.Groups[group].Value, CultureInfo.InvariantCulture), Gather.SecondsToCut(Item.Of(axe).Power).Value, 1e-9);
            Assert.IsNull(Gather.SecondsToCut(0));
        }

        [Test]
        public void WhatStandsAtTheFootComesOnlyWithAllOfIt()
        {
            var fir = new Gather(ObjectKind.Tree, GatherBy.Axe, new Stack(ItemKind.Timber, 1), new LootLine(ItemKind.Acorn, 1, 2, Odds.Always));

            Assert.AreEqual(new[] { new Stack(ItemKind.Timber, 8), new Stack(ItemKind.Acorn, 1) }, fir.Falls(8, true, First, 0));
            Assert.AreEqual(new[] { new Stack(ItemKind.Timber, 8), new Stack(ItemKind.Acorn, 2) }, fir.Falls(8, true, Last, 0));
            Assert.AreEqual(new[] { new Stack(ItemKind.Timber, 5) }, fir.Falls(5, false, First, 0));
            Assert.AreEqual(new[] { new Stack(ItemKind.Timber, 7) }, Gather.Of(ObjectKind.Tree).Falls(7, true, Last, 0));
            var seldom = new Gather(ObjectKind.Tree, GatherBy.Axe, new Stack(ItemKind.Timber, 1), new LootLine(ItemKind.Acorn, 1, 2, new Odds(1, 3, 0)));
            Assert.AreEqual(1, seldom.Falls(8, true, Last, 0).Count);
        }
    }
}
