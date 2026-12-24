using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class LooseItemsTests
    {
        private const ItemKind Stone = ItemKind.Stone, Silt = ItemKind.Silt, Hand = ItemKind.StrayHand;
        private const int Wick = 1, Reed = 2;

        private static Stack Of(ItemKind kind, int count) => new Stack(kind, count);

        private static Bag BagWith(ItemKind kind, int count)
        {
            var bag = new Bag();
            bag.Put(1, Of(kind, count));
            return bag;
        }

        [Test]
        public void PickingUpMovesItIntoTheBagAndTheSecondFriendGetsNothing()
        {
            var loose = new LooseItems();
            int id = loose.Add(Of(Stone, 3));
            Bag first = new Bag(), second = new Bag();

            Assert.AreEqual(3, loose.PickUp(id, first, Wick, 0));
            Assert.AreEqual(0, loose.PickUp(id, second, Reed, 0));

            Assert.AreEqual((3, 0), (first.CountOf(Stone), second.CountOf(Stone)));
            Assert.IsTrue(loose[id].IsNothing);
            Assert.IsEmpty(loose.Ids);
        }

        [Test]
        public void WhatDoesNotFitStaysLoose()
        {
            var loose = new LooseItems();
            var bag = new Bag();
            for (int place = 1; place < Bag.Places; place++)
                bag.Put(place, Of(Stone, place == 1 ? 998 : 999));
            int stone = loose.Add(Of(Stone, 5)), silt = loose.Add(Of(Silt, 5));

            Assert.AreEqual(1, loose.PickUp(stone, bag, Wick, 0));
            Assert.AreEqual(0, loose.PickUp(silt, bag, Wick, 0));

            Assert.AreEqual((Of(Stone, 4), Of(Silt, 5)), (loose[stone], loose[silt]));
        }

        [Test]
        public void ThrownItemsLeaveTheBagAndOnlyAFriendCanTakeThemAtOnce()
        {
            var loose = new LooseItems();
            Bag bag = BagWith(Stone, 10);
            int before = bag.Version;

            int id = loose.Throw(bag, 1, Stone, 4, Wick, 100);

            Assert.AreEqual(Of(Stone, 4), loose[id]);
            Assert.AreEqual(6, bag.CountOf(Stone));
            Assert.AreNotEqual(before, bag.Version, "Or its owner would never see it go.");
            Assert.IsFalse(loose.MayPickUp(id, Wick, 100.9));
            Assert.AreEqual(0, loose.PickUp(id, bag, Wick, 100.9));
            Assert.IsTrue(loose.MayPickUp(id, Reed, 100));
            Assert.IsTrue(loose.MayPickUp(id, Wick, 101));
            Assert.AreEqual(4, loose.PickUp(id, bag, Wick, 101));
            Assert.IsFalse(loose.MayPickUp(id, Reed, 200), "It is gone.");
        }

        [Test]
        public void ThrowingMoreThanThereIsThrowsAll()
        {
            var loose = new LooseItems();
            Bag bag = BagWith(Stone, 10);

            Assert.AreEqual(Of(Stone, 10), loose[loose.Throw(bag, 1, Stone, int.MaxValue, Wick, 0)]);

            Assert.AreEqual(0, bag.CountOf(Stone));
        }

        [Test]
        public void ThrowingAwayAWholeStackDoesNotPullTheNextOneIntoTheHand()
        {
            var loose = new LooseItems();
            Bag bag = BagWith(Stone, 5);
            bag.Put(12, Of(Stone, 5));

            loose.Throw(bag, 1, Stone, 5, Wick, 0);

            Assert.IsTrue(bag[1].IsNothing, "Or holding the button would empty the whole bag.");
            Assert.AreEqual(Of(Stone, 5), bag[12]);
        }

        [Test]
        public void AFavouriteAWrongKindOrNoneIsNeverThrown()
        {
            var loose = new LooseItems();
            Bag bag = BagWith(Stone, 10);
            Assert.AreEqual(0, loose.Throw(bag, 1, Silt, 1, Wick, 0));
            Assert.AreEqual(0, loose.Throw(bag, 1, Stone, 0, Wick, 0));
            Assert.AreEqual(0, loose.Throw(bag, 1, Stone, -5, Wick, 0));
            Assert.AreEqual(0, loose.Throw(bag, 2, null, 1, Wick, 0));
            Assert.AreEqual(0, loose.Throw(bag, 99, Stone, 1, Wick, 0));
            bag.Mark(1, Stone, true);
            Assert.AreEqual(0, loose.Throw(bag, 1, Stone, 1, Wick, 0));

            Assert.AreEqual(10, bag.CountOf(Stone));
            Assert.IsEmpty(loose.Ids);
        }

        [Test]
        public void TwoOfAKindBecomeOneUpToTheLargestStack()
        {
            var loose = new LooseItems();
            int a = loose.Add(Of(Stone, 600)), b = loose.Add(Of(Stone, 500)), silt = loose.Add(Of(Silt, 1));
            int hand = loose.Add(Of(Hand, 1)), other = loose.Add(new Stack(new Thing(Hand, tuning: Tuning.Airy), 1));

            Assert.IsTrue(loose.Join(a, b, 0));
            Assert.AreEqual((Of(Stone, 101), Of(Stone, 999)), (loose[a], loose[b]));
            Assert.IsFalse(loose.Join(a, b, 0), "It is full now.");
            Assert.IsFalse(loose.Join(a, silt, 0));
            Assert.IsFalse(loose.Join(hand, other, 0));
            Assert.IsFalse(loose.Join(a, a, 0));
            Assert.IsFalse(loose.Join(a, 12345, 0));
            Assert.IsFalse(loose.Join(12345, 12346, 0));

            int c = loose.Add(Of(Silt, 4));
            Assert.IsTrue(loose.Join(c, silt, 0));
            Assert.AreEqual(Of(Silt, 5), loose[silt]);
            CollectionAssert.DoesNotContain(loose.Ids, c);
        }

        [Test]
        public void WhatWasJustThrownDoesNotJoinSoItsThrowerCannotPullItBack()
        {
            var loose = new LooseItems();
            int lying = loose.Add(Of(Stone, 1)), thrown = loose.Throw(BagWith(Stone, 5), 1, Stone, 5, Wick, 10);

            Assert.IsFalse(loose.Join(thrown, lying, 10.5));
            Assert.IsFalse(loose.Join(lying, thrown, 10.5));
            Assert.IsTrue(loose.Join(thrown, lying, 11));
        }

        [Test]
        public void PastTheLimitTheOldestBlocksGoAndNothingElseEver()
        {
            var loose = new LooseItems();
            int hand = loose.Add(Of(Hand, 1)), ore = loose.Add(Of(ItemKind.BrassOre, 1)), lamp = loose.Add(Of(ItemKind.Lamp, 1));
            int oldest = loose.Add(Of(Stone, 1)), next = loose.Add(Of(Silt, 1));
            for (int i = 5; i < LooseItems.Most; i++)
                loose.Add(Of(Stone, 1));
            Assert.IsFalse(loose[oldest].IsNothing, "The limit itself is allowed.");

            int last = loose.Add(Of(Hand, 1));

            Assert.AreEqual(LooseItems.Most, loose.Ids.Count());
            Assert.IsTrue(loose[oldest].IsNothing);
            foreach (int kept in new[] { hand, ore, lamp, next, last })
                Assert.IsFalse(loose[kept].IsNothing);

            var weapons = new LooseItems();
            for (int i = 0; i <= LooseItems.Most; i++)
                weapons.Add(Of(Hand, 1));
            Assert.AreEqual(LooseItems.Most + 1, weapons.Ids.Count(), "A weapon is worth more than the limit.");
            int block = weapons.Add(Of(ItemKind.Platform, 1));
            Assert.IsFalse(weapons[block].IsNothing, "What you just dug is there, even if it is the only Block.");
            weapons.Add(Of(Hand, 1));
            Assert.IsTrue(weapons[block].IsNothing, "A platform is a Block too.");
        }

        [Test]
        public void AnIdIsNeverUsedAgainSoALateRequestTakesNothingElse()
        {
            var loose = new LooseItems();
            int first = loose.Add(Of(Stone, 1));
            loose.PickUp(first, new Bag(), Wick, 0);
            int second = loose.Add(Of(Hand, 1));

            Assert.AreNotEqual(first, second);
            Assert.AreEqual(0, loose.PickUp(first, new Bag(), Wick, 0));
        }

        [Test]
        public void IdsAreOldestFirstEvenAfterSomethingWasTaken()
        {
            var loose = new LooseItems();
            int first = loose.Add(Of(Stone, 1)), second = loose.Add(Of(Stone, 2)), third = loose.Add(Of(Stone, 3));
            loose.PickUp(second, new Bag(), Wick, 0);
            int fourth = loose.Add(Of(Stone, 4));

            CollectionAssert.AreEqual(new[] { first, third, fourth }, loose.Ids);
        }

        [Test]
        public void NothingCannotLieInTheWorld()
        {
            Assert.Throws<ArgumentException>(() => new LooseItems().Add(default));
        }

        private static int Carried(Bag bag, Thing thing) =>
            Enumerable.Range(0, Bag.Places).Where(place => !bag[place].IsNothing && bag[place].Thing == thing).Sum(place => bag[place].Count)
                + WornBy(bag).Count(stack => stack.Thing == thing);

        private static IEnumerable<Stack> WornBy(Bag bag) =>
            new[] { Tool.Pick, Tool.Axe, Tool.Hammer }.Where(tool => bag.Worn(tool) != null).Select(tool => new Stack(bag.Worn(tool), 1));

        /// <summary>
        /// Four players do anything at all, with wrong numbers too, and after each step every item is counted.
        /// </summary>
        [Test]
        public void WhateverFourPlayersDoNothingIsCopiedAndNothingIsLost([Range(1, 5)] int seed)
        {
            var random = new Random(seed);
            // Every kind, and some that differ only in what one cannot see at once.
            Thing[] things = Enum.GetValues(typeof(ItemKind)).Cast<ItemKind>().Skip(1).Select(kind => (Thing)kind)
                .Append(new Thing(Hand, tuning: Tuning.Airy)).Append(new Thing(Hand, parts: new Thing[] { Hand, Hand })).ToArray();
            Dictionary<Thing, long> there = things.ToDictionary(thing => thing, thing => 0L);
            Bag[] bags = { new Bag(), new Bag(), new Bag(), new Bag() };
            var loose = new LooseItems();
            var done = new int[9];
            double now = 0;

            for (int step = 0; step < 4000; step++)
            {
                now += random.NextDouble() * 0.3;
                int player = random.Next(4), from = random.Next(-1, Bag.Places + 1), to = random.Next(-1, Bag.Places + 1);
                Bag bag = bags[player];
                // Mostly what is there, sometimes what a slow PC still believes.
                bool wrong = from < 0 || from >= Bag.Places || random.Next(10) == 0;
                Thing seen = wrong ? things[random.Next(things.Length)] : bag[from].Thing;
                int[] ids = loose.Ids.ToArray();
                int id = ids.Length == 0 ? 7 : ids[random.Next(ids.Length)], other = ids.Length == 0 ? 7 : ids[random.Next(ids.Length)];
                // Past the limit Blocks may go. That has its own test.
                bool room = ids.Length < LooseItems.Most;

                int what = random.Next(done.Length);
                bool worked = false;
                switch (what)
                {
                    case 0:
                        if (!room)
                            break;
                        Thing thing = things[random.Next(things.Length)];
                        int count = random.Next(1, Item.Of(thing.Kind).Largest + 1);
                        loose.Add(new Stack(thing, count));
                        there[thing] += count;
                        worked = true;
                        break;
                    case 1:
                        Stack lying = loose[id];
                        int had = Carried(bag, lying.Thing), answer = loose.PickUp(id, bag, player, now);
                        Assert.AreEqual((had + answer, lying.Count - answer), (Carried(bag, lying.Thing), loose[id].Count), $"Picked up in step {step}.");
                        worked = answer > 0;
                        break;
                    case 2: worked = bag.Move(from, to, seen); break;
                    case 3: worked = bag.MoveHalf(from, to, seen); break;
                    case 4: worked = room && loose.Throw(bag, from, seen, random.Next(-1, 1200), player, now) != 0; break;
                    case 5:
                        // With so many kinds, two at random are hardly ever the same: mostly take one that is.
                        int[] same = ids.Where(i => i != id && loose[i].Thing == loose[id].Thing).ToArray();
                        if (same.Length > 0 && random.Next(4) > 0)
                            other = same[random.Next(same.Length)];
                        worked = loose.Join(id, other, now);
                        break;
                    case 6: worked = bag.Mark(from, seen, random.Next(3) == 0); break;
                    case 7:
                        int before = bag.Version;
                        bag.Sort();
                        worked = bag.Version != before;
                        break;
                    case 8:
                        worked = bag.Use(from, seen);
                        if (worked)
                            there[seen]--;
                        break;
                }
                if (worked)
                    done[what]++;
                if (step % 20 == 0)
                {
                    // Sent or saved and opened again.
                    var opened = new Bag();
                    opened.Unpack(bag.Pack());
                    for (int place = 0; place < Bag.Places; place++)
                        Assert.AreEqual((bag[place], bag.IsFavourite(place)), (opened[place], opened.IsFavourite(place)), $"Place {place}, step {step}.");
                    bags[player] = opened;
                }

                Dictionary<Thing, long> found = things.ToDictionary(thing => thing, thing => 0L);
                foreach (Stack stack in bags.SelectMany(b => Enumerable.Range(0, Bag.Places).Select(place => b[place]).Concat(WornBy(b))).Concat(loose.Ids.Select(i => loose[i])))
                    if (!stack.IsNothing)
                        found[stack.Thing] += stack.Count;
                foreach (Thing each in things)
                    Assert.AreEqual(there[each], found[each], $"{each} after step {step}, which was {what}.");
                foreach (Bag b in bags)
                    for (int place = 0; place < Bag.Places; place++)
                        Assert.IsFalse(b[place].IsNothing && b.IsFavourite(place), $"An empty favourite after step {step}.");
            }
            Assert.IsTrue(done.All(times => times > 20), "Each thing really happened: " + string.Join(" ", done));
        }
    }
}
