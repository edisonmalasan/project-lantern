using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class AccessoryTests
    {
        private const ItemKind Soles = ItemKind.FeltSoles, Boots = ItemKind.BouncingBoots;
        private static WearPlace At(int i) => new WearPlace((WearKind)7, i);

        [Test]
        public void ThreeFindsInOrderThenThePlayerChooses()
        {
            var bag = new Bag();
            var finds = new[] { Soles, ItemKind.SecondKnot, ItemKind.SpareFuse, Boots };
            for (int i = 0; i < finds.Length; i++)
                bag.Put(i + 10, new Stack(finds[i], 1), favourite: true);
            for (int i = 0; i < 3; i++)
            {
                Assert.IsTrue(bag.Wear(i + 10, finds[i]));
                Assert.AreEqual(finds[i], bag.Worn(At(i)).Kind);
                Assert.IsTrue(bag[i + 10].IsNothing);
                Assert.IsFalse(bag.IsFavourite(i + 10));
            }
            int version = bag.Version;
            Assert.IsFalse(bag.Wear(13, Boots));
            Assert.IsFalse(bag.Wear(13, Boots, At(3)));
            Assert.AreEqual(version, bag.Version);
            Assert.IsTrue(bag.Wear(13, Boots, At(1)));
            Assert.AreEqual(Boots, bag.Worn(At(1)).Kind);
            Assert.AreEqual(ItemKind.SecondKnot, bag[13].Kind);
            Assert.IsFalse(bag.IsFavourite(13));
        }
    }
}
