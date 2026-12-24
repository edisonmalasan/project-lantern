using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class ItemTests
    {
        [Test]
        public void TheNumbersInSavedBagsNeverChange()
        {
            Assert.AreEqual(
                new[] { "None=0", "Stone=1", "Rubble=2", "Silt=3", "Timber=4", "BrassOre=5", "Lamp=6", "StrayHand=7",
                    "HardStone=8", "ColdIronOre=9" },
                Enum.GetValues(typeof(ItemKind)).Cast<ItemKind>().Select(kind => $"{kind}={(int)kind}").ToArray());
        }

        [Test]
        public void EveryKindIsInTheTableAtItsOwnPlace()
        {
            foreach (ItemKind kind in Enum.GetValues(typeof(ItemKind)).Cast<ItemKind>().Skip(1))
                Assert.AreEqual(kind, Item.Of(kind).Kind);
            Assert.Throws<ArgumentOutOfRangeException>(() => Item.Of(ItemKind.None));
            Assert.Throws<ArgumentOutOfRangeException>(() => Item.Of((ItemKind)60000));
        }

        [Test]
        public void EveryBlockThatCanBeDugGivesOneOfTheItemThatPlacesIt()
        {
            foreach (BlockKind kind in Enum.GetValues(typeof(BlockKind)))
            {
                if (kind == BlockKind.None || kind == BlockKind.Frame)
                    continue;
                Stack given = Item.Dug(new Block(kind));
                Assert.AreEqual(1, given.Count, kind.ToString());
                Assert.AreEqual(kind, Item.Of(given.Kind).Block);
            }
        }

        [Test]
        public void ShapeAndMarksDoNotChangeWhatABlockGives()
        {
            Block sick = default(Block).Placed(BlockKind.Silt, BlockShape.RisesLeft).Turned(Sickness.Hush).Switched(true);

            Assert.AreEqual(new Stack(ItemKind.Silt, 1), Item.Dug(sick));
        }

        [Test]
        public void AirAndFrameGiveNothing()
        {
            Assert.IsTrue(Item.Dug(new Block(BlockKind.None, wall: WallKind.Stone)).IsNothing);
            Assert.IsTrue(Item.Dug(new Block(BlockKind.Frame)).IsNothing);
        }
    }
}
