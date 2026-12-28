using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // #99. The two Items have the same rules wherever they are carried.
    public sealed class BunTests
    {
        [TestCase(137, "Bun")]
        [TestCase(138, "Cold bun")]
        public void OneForPegAlone(int number, string name)
        {
            ItemKind kind = (ItemKind)number;
            Item item = Item.Of(kind);
            Assert.AreEqual((name, ItemGroup.Other, 2, 1), (item.Name, item.Group, item.Stage, item.Largest));
            Assert.AreEqual(NoSale.Quest, Prices.Pays(kind).Why);
            Assert.IsFalse(Prices.MaySwap(kind, ItemKind.Scrap));
            Assert.IsFalse(Prices.MaySwap(ItemKind.Button, kind));
            var bag = new Bag();
            bag.Put(1, new Stack(kind, 1));
            Assert.IsFalse(bag.Wear(1, kind));
        }
    }
}
