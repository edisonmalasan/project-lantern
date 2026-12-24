using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class ThingTests
    {
        private const ItemKind Stone = ItemKind.Stone, Hand = ItemKind.StrayHand, Lamp = ItemKind.Lamp;

        private static readonly Thing Joined = new Thing(Hand, 3, Tuning.Airy, 5, Hand, new Thing(Hand, tuning: Tuning.Long));

        /// <summary>Joined again, but one detail is another each time.</summary>
        private static readonly Thing[] NotTheSame =
        {
            new Thing(Lamp, 3, Tuning.Airy, 5, Hand, new Thing(Hand, tuning: Tuning.Long)),
            new Thing(Hand, 4, Tuning.Airy, 5, Hand, new Thing(Hand, tuning: Tuning.Long)),
            new Thing(Hand, 3, Tuning.Taut, 5, Hand, new Thing(Hand, tuning: Tuning.Long)),
            new Thing(Hand, 3, Tuning.Airy, 6, Hand, new Thing(Hand, tuning: Tuning.Long)),
            new Thing(Hand, 3, Tuning.Airy, 5, Hand, Hand),
            new Thing(Hand, 3, Tuning.Airy, 5, new Thing(Hand, tuning: Tuning.Long), Hand),
            new Thing(Hand, 3, Tuning.Airy, 5, Hand),
            new Thing(Hand, 3, Tuning.Airy, 5)
        };

        [Test]
        public void TheNumbersOfTuningsNeverChange()
        {
            Assert.AreEqual("None Snappy Long Shoving Biting Glowing Airy Taut Waiting Stubborn Giving Jingling Friendly Sturdy Striding Beaming Muffled Generous",
                string.Join(" ", Enumerable.Range(0, Enum.GetValues(typeof(Tuning)).Length).Select(number => (Tuning)number)));
        }

        [Test]
        public void ThingsThatAreTheSameInEveryWayShareAPlace()
        {
            var again = new Thing(Hand, 3, Tuning.Airy, 5, new Thing(Hand), new Thing(Hand, tuning: Tuning.Long));
            var bag = new Bag();
            bag.Add(new Stack(Joined, 1));
            bag.Add(new Stack(again, 2));

            Assert.AreEqual(Joined, again);
            Assert.IsTrue(new Dictionary<Thing, int> { [Joined] = 1 }.ContainsKey(again), "The same as a key.");
            Assert.AreEqual(new Stack(Joined, 3), bag[1]);
        }

        [Test]
        public void ThingsThatDifferInAnyWayDoNotShareAPlace([ValueSource(nameof(NotTheSame))] Thing other)
        {
            var bag = new Bag();
            bag.Add(new Stack(Joined, 1));
            bag.Add(new Stack(other, 1));

            Assert.AreNotEqual(Joined, other);
            Assert.AreEqual((new Stack(Joined, 1), new Stack(other, 1)), (bag[1], bag[2]));
        }

        [Test]
        public void AKindAloneIsAPlainThingOfItsFirstStage()
        {
            Thing ore = ItemKind.BrassOre;
            Assert.AreEqual((2, Tuning.None, (byte)0, 0), (ore.Stage, ore.Tuning, ore.Colour, ore.Parts.Count));
            Assert.IsNull((Thing)ItemKind.None);
        }

        [Test]
        public void NobodyCanChangeAThingThroughTheListItWasMadeFrom()
        {
            var parts = new Thing[] { Hand, Hand };
            var thing = new Thing(Hand, parts: parts);
            parts[0] = null;
            Assert.IsNotNull(thing.Parts[0]);
        }

        [Test]
        public void AThingThatCannotBeIsRefused()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new Thing(ItemKind.None));
            Assert.Throws<ArgumentOutOfRangeException>(() => new Thing(ItemKind.BrassOre, 1));
            Assert.Throws<ArgumentOutOfRangeException>(() => new Thing(Hand, 9));
            Assert.Throws<ArgumentOutOfRangeException>(() => new Thing(Hand, tuning: (Tuning)18));
            Assert.Throws<ArgumentException>(() => new Thing(Hand, parts: new Thing[] { null }));
            Assert.Throws<ArgumentException>(() => new Thing(Hand, parts: Enumerable.Repeat((Thing)Hand, 7).ToArray()));
            Assert.Throws<ArgumentException>(() => Chain(9));
            Assert.Throws<ArgumentException>(() => new Thing(Hand, parts: new[] { Hand, Chain(8) }), "Any part may be the deepest.");
            Assert.Throws<ArgumentNullException>(() => new Thing(Hand, parts: null));
            Assert.AreEqual(6, new Thing(Hand, parts: Enumerable.Repeat((Thing)Hand, 6).ToArray()).Parts.Count);
            Assert.DoesNotThrow(() => Chain(8));
        }

        [Test]
        public void AThingHoldsAtMost32OthersAtAllDepthsTogether()
        {
            // The Good Watch, the largest thing in the sheets: four trios and a Latchkey, 17 in all.
            Thing trio = new Thing(Hand, parts: new Thing[] { Hand, Hand, Hand });
            Assert.DoesNotThrow(() => new Thing(Hand, parts: new[] { trio, trio, trio, trio, Hand }));

            Thing seven = new Thing(Hand, parts: Enumerable.Repeat((Thing)Hand, 6).ToArray());
            Assert.DoesNotThrow(() => new Thing(Hand, parts: new[] { seven, seven, seven, seven, trio }));
            Assert.Throws<ArgumentException>(() => new Thing(Hand, parts: new[] { seven, seven, seven, seven, trio, Hand }));
        }

        /// <summary>A thing joined into a thing joined into a thing.</summary>
        internal static Thing Chain(int joins)
        {
            Thing thing = Hand;
            for (int i = 0; i < joins; i++)
                thing = new Thing(Hand, parts: thing);
            return thing;
        }

        [Test]
        public void OnePlaceHoldsManyBlocksButFewerWeapons()
        {
            Assert.AreEqual(999, new Stack(Stone, 999).Count);
            Assert.AreEqual(999, new Stack(Lamp, 999).Count);
            Assert.AreEqual(99, new Stack(Joined, 99).Count);
            Assert.Throws<ArgumentOutOfRangeException>(() => new Stack(Stone, 1000));
            Assert.Throws<ArgumentOutOfRangeException>(() => new Stack(Stone, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => new Stack(Stone, -1));
            Assert.Throws<ArgumentOutOfRangeException>(() => new Stack(Joined, 100));
            Assert.Throws<ArgumentNullException>(() => new Stack(null, 1));
        }
    }
}
