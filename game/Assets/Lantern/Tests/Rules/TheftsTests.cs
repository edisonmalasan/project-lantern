using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class TheftsTests
    {
        private static readonly Guid Ann = Guid.NewGuid(), Ben = Guid.NewGuid();

        // Draws the first of everything: coins before material, the first kind.
        private static Rolls First => new Rolls(below => 0);

        private static Bag With(params Stack[] stacks)
        {
            var bag = new Bag();
            for (int i = 0; i < stacks.Length; i++)
                bag.Put(i + 1, stacks[i]);
            return bag;
        }

        private static Stack Scrap(int count) => new Stack(ItemKind.Scrap, count);

        private static Bag Full()
        {
            var bag = new Bag();
            for (int place = 1; place < Bag.Places; place++)
                bag.Put(place, new Stack(ItemKind.Stone, 999));
            return bag;
        }

        [TestCase(10, 3)]
        [TestCase(4, 3)]
        [TestCase(3, 2)]
        [TestCase(2, 1)]
        public void ItTakesThreeOfAMaterialAndLeavesOne(int held, int taken)
        {
            var thefts = new Thefts();
            Bag bag = With(Scrap(held));
            int coins = 0;

            Assert.IsTrue(thefts.Grab(1, Ann, bag, ref coins, First));
            Assert.AreEqual(held - taken, bag.CountOf(ItemKind.Scrap));
            CollectionAssert.AreEqual(new[] { Scrap(taken) }, thefts.ThingsOf(1));
            Assert.AreEqual((Ann, 0, 0), (thefts.OwnerOf(1), thefts.CoinsOf(1), coins));
        }

        [Test]
        public void ItNeverTakesAFavouriteOrTheLastOfAnythingOrWhatIsNoMaterial()
        {
            var thefts = new Thefts();
            int coins = 1;
            var bag = With(Scrap(1), new Stack(ItemKind.Stone, 50), new Stack(ItemKind.Springbow, 1));
            bag.Put(4, new Stack(ItemKind.Felt, 20), favourite: true);

            Assert.IsFalse(thefts.Grab(1, Ann, bag, ref coins, First));
            Assert.IsFalse(thefts.Holds(1));
            Assert.AreEqual((1, 50, 20, 1),
                (bag.CountOf(ItemKind.Scrap), bag.CountOf(ItemKind.Stone), bag.CountOf(ItemKind.Felt), coins));

            // The favourite stays in the bag, so all the others of its kind may go.
            bag.Put(5, new Stack(ItemKind.Felt, 2));
            Assert.IsTrue(thefts.Grab(1, Ann, bag, ref coins, First));
            CollectionAssert.AreEqual(new[] { new Stack(ItemKind.Felt, 2) }, thefts.ThingsOf(1));
            Assert.AreEqual(new Stack(ItemKind.Felt, 20), bag[4]);
            Assert.IsTrue(bag.IsFavourite(4));
        }

        [Test]
        public void TheThreeMayLieInTwoPlaces()
        {
            var thefts = new Thefts();
            var bag = With(Scrap(2), new Stack(ItemKind.Stone, 5), Scrap(2));
            int coins = 0;

            Assert.IsTrue(thefts.Grab(1, Ann, bag, ref coins, First));
            Assert.AreEqual(1, bag.CountOf(ItemKind.Scrap));
            Assert.AreEqual(3, thefts.ThingsOf(1).Sum(stack => stack.Count));
        }

        [TestCase(100, 30)]
        [TestCase(31, 30)]
        [TestCase(10, 9)]
        [TestCase(2, 1)]
        public void OrItTakesTheCoinsOfFiveMobsButNeverTheLast(int purse, int taken)
        {
            var thefts = new Thefts();
            int coins = purse;

            Assert.IsTrue(thefts.Grab(1, Ann, new Bag(), ref coins, First));
            Assert.AreEqual((purse - taken, taken), (coins, thefts.CoinsOf(1)));
            Assert.IsEmpty(thefts.ThingsOf(1));
        }

        [Test]
        public void CoinsOrAMaterialAreAnEvenChance()
        {
            var thefts = new Thefts();
            int coins = 100;
            Bag bag = With(Scrap(10), new Stack(ItemKind.Felt, 10));
            var asked = new List<int>();

            thefts.Grab(1, Ann, bag, ref coins, new Rolls(below => { asked.Add(below); return below - 1; }));
            Assert.AreEqual(100, coins, "The other side of the chance is a material.");
            CollectionAssert.AreEqual(new[] { 2, 2 }, asked, "Coins or material, then which of the two kinds.");
            Assert.AreEqual(3, thefts.ThingsOf(1).Single().Count);
        }

        [Test]
        public void WhileOneThiefHoldsSomethingOfYoursNoOtherGrabsFromYou()
        {
            var thefts = new Thefts();
            int anns = 100, bens = 100;

            Assert.IsTrue(thefts.Grab(1, Ann, new Bag(), ref anns, First));
            Assert.IsFalse(thefts.Grab(2, Ann, new Bag(), ref anns, First));
            Assert.IsFalse(thefts.Grab(1, Ben, new Bag(), ref bens, First), "Its hands are full.");
            Assert.AreEqual((70, 100), (anns, bens));
            Assert.AreEqual(1, thefts.ThiefOf(Ann));
            Assert.IsNull(thefts.ThiefOf(Ben));
            Assert.IsTrue(thefts.Grab(2, Ben, new Bag(), ref bens, First));
            CollectionAssert.AreEquivalent(new[] { 1, 2 }, thefts.Thieves);
        }

        [Test]
        public void EverythingGoesStraightBackToItsOwner()
        {
            var thefts = new Thefts();
            var loose = new LooseItems();
            Bag bag = With(Scrap(10));
            int coins = 0;
            thefts.Grab(1, Ann, bag, ref coins, First);

            Assert.IsEmpty(thefts.GiveBack(1, bag, ref coins, loose));
            Assert.AreEqual(10, bag.CountOf(ItemKind.Scrap));
            Assert.IsFalse(thefts.Holds(1));
            Assert.IsNull(thefts.ThiefOf(Ann));
            Assert.IsEmpty(thefts.GiveBack(1, bag, ref coins, loose), "A second time gives nothing.");
            Assert.AreEqual(10, bag.CountOf(ItemKind.Scrap));

            coins = 50;
            thefts.Grab(1, Ann, new Bag(), ref coins, First);
            thefts.GiveBack(1, bag, ref coins, loose);
            Assert.AreEqual(50, coins);
        }

        [Test]
        public void WithNoRoomInTheBagItLiesAtTheirFeet()
        {
            var thefts = new Thefts();
            var loose = new LooseItems();
            int coins = 0;
            thefts.Grab(1, Ann, With(Scrap(10)), ref coins, First);

            int id = thefts.GiveBack(1, Full(), ref coins, loose).Single();
            Assert.AreEqual(Scrap(3), loose[id]);
            Assert.IsFalse(thefts.Holds(1));
        }

        [Test]
        public void GivingUpCoinsGoBackAndMaterialFallsIfTheOwnerIsNear()
        {
            var thefts = new Thefts();
            var loose = new LooseItems();
            Bag bag = With(Scrap(10));
            int coins = 0;
            thefts.Grab(1, Ann, bag, ref coins, First);

            int id = thefts.GiveUp(1, bag, ref coins, ownerIsNear: true, loose).Single();
            Assert.AreEqual(Scrap(3), loose[id]);
            Assert.AreEqual(7, bag.CountOf(ItemKind.Scrap));
            Assert.IsTrue(loose.MayPickUp(id, player: 2, now: 0), "Anybody may pick it up.");

            thefts.Grab(1, Ann, bag, ref coins, First);
            Assert.IsEmpty(thefts.GiveUp(1, bag, ref coins, ownerIsNear: false, loose));
            Assert.AreEqual(7, bag.CountOf(ItemKind.Scrap), "Too far to search: straight back.");

            coins = 50;
            thefts.Grab(1, Ann, new Bag(), ref coins, First);
            Assert.IsEmpty(thefts.GiveUp(1, bag, ref coins, true, loose));
            Assert.AreEqual(50, coins);
        }

        private sealed class Player
        {
            public readonly Guid Id = Guid.NewGuid();
            public Bag Bag = new Bag();
            public int Coins;
            /// <summary>Their bag while they are gone.</summary>
            public byte[] Away;

            public Bag Held
            {
                get
                {
                    if (Away == null)
                        return Bag;
                    var bag = new Bag();
                    bag.Unpack(Away);
                    return bag;
                }
            }
        }

        private static readonly ItemKind[] Kinds =
            { ItemKind.Scrap, ItemKind.Felt, ItemKind.Button, ItemKind.LeadPipe, ItemKind.Stone };

        private static long[] Count(IEnumerable<Player> players, Thefts thefts, LooseItems loose) => Kinds.Select(kind =>
            players.Sum(player => (long)player.Held.CountOf(kind))
            + thefts.Thieves.SelectMany(thefts.ThingsOf).Where(stack => stack.Kind == kind).Sum(stack => (long)stack.Count)
            + loose.Ids.Select(id => loose[id]).Where(stack => stack.Kind == kind).Sum(stack => (long)stack.Count)).ToArray();

        // Thieves grab, are beaten, give up, are taken away; players play on, leave and come back; the World is saved.
        // Every Item and every coin is counted after each step.
        [Test]
        public void WhateverHappensNothingStolenIsEverLostOrDoubled([Range(1, 40)] int seed)
        {
            var random = new Random(seed);
            var rolls = new Rolls(random.Next);
            var thefts = new Thefts();
            var loose = new LooseItems();
            Player[] players = Enumerable.Range(0, 3).Select(_ => new Player { Coins = random.Next(120) }).ToArray();
            foreach (Player player in players)
                for (int i = random.Next(2, 12); i > 0; i--)
                {
                    int place = random.Next(1, Bag.Places);
                    player.Bag.Put(place, new Stack(Kinds[random.Next(Kinds.Length)], random.Next(1, 9)), random.Next(4) == 0);
                }
            long[] things = Count(players, thefts, loose);
            long coins = players.Sum(player => player.Coins);
            int grabs = 0;

            void Back(int thief)
            {
                Player owner = players.Single(player => player.Id == thefts.OwnerOf(thief));
                Assert.IsNull(owner.Away, "Nothing is held of somebody who is gone.");
                thefts.GiveBack(thief, owner.Bag, ref owner.Coins, loose);
            }

            for (int step = 0; step < 1500; step++)
            {
                int thief = random.Next(1, 5);
                Player player = players[random.Next(players.Length)];
                bool present = player.Away == null;
                switch (random.Next(8))
                {
                    case 0:
                    case 1:
                        if (!present)
                            break;
                        var favourites = Enumerable.Range(1, Bag.Places - 1).Where(player.Bag.IsFavourite)
                            .Select(place => (place, player.Bag[place])).ToList();
                        long had = player.Coins;
                        if (!thefts.Grab(thief, player.Id, player.Bag, ref player.Coins, rolls))
                            break;
                        grabs++;
                        foreach ((int place, Stack stack) in favourites)
                            Assert.AreEqual((stack, true), (player.Bag[place], player.Bag.IsFavourite(place)));
                        Assert.IsTrue(had == player.Coins || player.Coins >= 1, "Never the last coin.");
                        foreach (Stack stolen in thefts.ThingsOf(thief))
                            Assert.GreaterOrEqual(player.Bag.CountOf(stolen.Kind), 1, "Never the last of anything.");
                        break;
                    case 2:
                        if (thefts.Holds(thief))
                            Back(thief);
                        break;
                    case 3:
                        if (!thefts.Holds(thief))
                            break;
                        Player robbed = players.Single(one => one.Id == thefts.OwnerOf(thief));
                        thefts.GiveUp(thief, robbed.Bag, ref robbed.Coins, random.Next(2) == 0, loose);
                        break;
                    case 4:
                        if (present)
                        {
                            if (thefts.ThiefOf(player.Id) is int theirs)
                                Back(theirs);
                            player.Away = player.Bag.Pack();
                            player.Bag = null;
                        }
                        else
                        {
                            player.Bag = player.Held;
                            player.Away = null;
                        }
                        break;
                    case 5:
                        // The World is closed with a save.
                        if (random.Next(10) != 0)
                            break;
                        foreach (int one in thefts.Thieves.ToList())
                            Back(one);
                        foreach (Player one in players.Where(one => one.Away == null))
                        {
                            byte[] packed = one.Bag.Pack();
                            one.Bag = new Bag();
                            one.Bag.Unpack(packed);
                        }
                        Assert.IsEmpty(thefts.Thieves);
                        break;
                    case 6:
                        if (!present)
                            break;
                        int from = random.Next(1, Bag.Places), to = random.Next(1, Bag.Places);
                        Thing seen = player.Bag[from].Thing;
                        if (random.Next(3) == 0)
                            player.Bag.Mark(from, seen, !player.Bag.IsFavourite(from));
                        else if (random.Next(2) == 0)
                            player.Bag.Move(from, to, seen);
                        else if (!player.Bag[from].IsNothing)
                        {
                            things[Array.IndexOf(Kinds, player.Bag[from].Kind)]--;
                            Assert.IsTrue(player.Bag.Use(from, seen));
                        }
                        break;
                    case 7:
                        if (present && loose.Ids.Any())
                            loose.PickUp(loose.Ids.First(), player.Bag, player: 1, now: step);
                        break;
                }
                CollectionAssert.AreEqual(things, Count(players, thefts, loose), $"Step {step}.");
                Assert.AreEqual(coins,
                    players.Sum(one => (long)one.Coins) + thefts.Thieves.Sum(one => (long)thefts.CoinsOf(one)), $"Step {step}.");
            }
            Assert.Greater(grabs, 20, "The run stole too little to prove anything.");
        }
    }
}
