using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class TheftsTests
    {
        private static readonly DateTime Evening = new DateTime(2026, 12, 24, 20, 30, 0, DateTimeKind.Utc);
        private static readonly Spot AtThief = new Spot(3, 3), AtOwner = new Spot(30, 3);

        // Draws the first of everything: coins before material, the first kind.
        private static Rolls First => new Rolls(below => 0);

        private static Bag With(params Stack[] stacks)
        {
            var bag = new Bag();
            for (int i = 0; i < stacks.Length; i++)
                bag.Put(i + 1, stacks[i]);
            return bag;
        }

        private static SavedCharacter Player(Bag bag, int coins = 0, Guid? id = null) =>
            new SavedCharacter(id ?? Guid.NewGuid(), "Reed", bag) { Coins = coins };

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
            SavedCharacter ann = Player(With(Scrap(held)));

            Assert.IsTrue(thefts.Grab(1, ann, First));
            Assert.AreEqual(held - taken, ann.Bag.CountOf(ItemKind.Scrap));
            CollectionAssert.AreEqual(new[] { Scrap(taken) }, thefts.ThingsOf(1));
            Assert.AreEqual((ann.Id, 0, 0), (thefts.OwnerOf(1), thefts.CoinsOf(1), ann.Coins));
            CollectionAssert.AreEqual(new[] { Scrap(taken) }, ann.Owed.Things, "It is theirs all the while.");
        }

        [Test]
        public void ItNeverTakesAFavouriteOrTheLastOfAnythingOrWhatIsNoMaterial()
        {
            var thefts = new Thefts();
            Bag bag = With(Scrap(1), new Stack(ItemKind.Stone, 50), new Stack(ItemKind.Springbow, 1));
            bag.Put(4, new Stack(ItemKind.Felt, 20), favourite: true);
            SavedCharacter ann = Player(bag, 1);

            Assert.IsFalse(thefts.Grab(1, ann, First));
            Assert.IsFalse(thefts.Holds(1));
            Assert.AreEqual((1, 50, 20, 1),
                (bag.CountOf(ItemKind.Scrap), bag.CountOf(ItemKind.Stone), bag.CountOf(ItemKind.Felt), ann.Coins));

            // The favourite stays in the bag, so all the others of its kind may go.
            bag.Put(5, new Stack(ItemKind.Felt, 2));
            Assert.IsTrue(thefts.Grab(1, ann, First));
            CollectionAssert.AreEqual(new[] { new Stack(ItemKind.Felt, 2) }, thefts.ThingsOf(1));
            Assert.AreEqual(new Stack(ItemKind.Felt, 20), bag[4]);
            Assert.IsTrue(bag.IsFavourite(4));
        }

        [Test]
        public void TheThreeMayLieInTwoPlaces()
        {
            var thefts = new Thefts();
            SavedCharacter ann = Player(With(Scrap(2), new Stack(ItemKind.Stone, 5), Scrap(2)));

            Assert.IsTrue(thefts.Grab(1, ann, First));
            Assert.AreEqual(1, ann.Bag.CountOf(ItemKind.Scrap));
            Assert.AreEqual(3, thefts.ThingsOf(1).Sum(stack => stack.Count));

            thefts.GiveBack(1, new LooseItems(), AtOwner);
            Assert.AreEqual((4, true), (ann.Bag.CountOf(ItemKind.Scrap), ann.Owed.IsNothing));
        }

        [TestCase(100, 30)]
        [TestCase(31, 30)]
        [TestCase(10, 9)]
        [TestCase(2, 1)]
        public void OrItTakesTheCoinsOfFiveMobsButNeverTheLast(int purse, int taken)
        {
            var thefts = new Thefts();
            SavedCharacter ann = Player(new Bag(), purse);

            Assert.IsTrue(thefts.Grab(1, ann, First));
            Assert.AreEqual((purse - taken, taken, taken), (ann.Coins, thefts.CoinsOf(1), ann.Owed.Coins));
            Assert.IsEmpty(thefts.ThingsOf(1));
        }

        [Test]
        public void CoinsOrAMaterialAreAnEvenChance()
        {
            var thefts = new Thefts();
            SavedCharacter ann = Player(With(Scrap(10), new Stack(ItemKind.Felt, 10)), 100);
            var asked = new List<int>();

            thefts.Grab(1, ann, new Rolls(below => { asked.Add(below); return below - 1; }));
            Assert.AreEqual(100, ann.Coins, "The other side of the chance is a material.");
            CollectionAssert.AreEqual(new[] { 2, 2 }, asked, "Coins or material, then which of the two kinds.");
            Assert.AreEqual(3, thefts.ThingsOf(1).Single().Count);
        }

        [Test]
        public void WhileOneThiefHoldsSomethingOfYoursNoOtherGrabsFromYou()
        {
            var thefts = new Thefts();
            SavedCharacter ann = Player(new Bag(), 100), ben = Player(new Bag(), 100);

            Assert.IsTrue(thefts.Grab(1, ann, First));
            Assert.IsFalse(thefts.Grab(2, ann, First));
            Assert.IsFalse(thefts.Grab(1, ben, First), "Its hands are full.");
            Assert.AreEqual((70, 100), (ann.Coins, ben.Coins));
            Assert.AreEqual(1, thefts.ThiefOf(ann.Id));
            Assert.IsNull(thefts.ThiefOf(ben.Id));
            Assert.IsTrue(thefts.Grab(2, ben, First));
            CollectionAssert.AreEquivalent(new[] { 1, 2 }, thefts.Thieves);
        }

        [Test]
        public void EverythingGoesStraightBackToItsOwner()
        {
            var thefts = new Thefts();
            var loose = new LooseItems();
            SavedCharacter ann = Player(With(Scrap(10)));
            thefts.Grab(1, ann, First);

            Assert.IsEmpty(thefts.GiveBack(1, loose, AtOwner));
            Assert.AreEqual((10, true), (ann.Bag.CountOf(ItemKind.Scrap), ann.Owed.IsNothing));
            Assert.IsFalse(thefts.Holds(1));
            Assert.IsNull(thefts.ThiefOf(ann.Id));
            Assert.IsEmpty(thefts.GiveBack(1, loose, AtOwner), "A second time gives nothing.");
            Assert.AreEqual(10, ann.Bag.CountOf(ItemKind.Scrap));

            SavedCharacter ben = Player(new Bag(), 50);
            thefts.Grab(1, ben, First);
            thefts.GiveBack(1, loose, AtOwner);
            Assert.AreEqual((50, 0), (ben.Coins, ben.Owed.Coins));
        }

        [Test]
        public void WithNoRoomInTheBagItLiesAtTheirFeet([Values] bool givesUpFarAway)
        {
            var thefts = new Thefts();
            var loose = new LooseItems();
            SavedCharacter ann = Player(With(Scrap(10)));
            thefts.Grab(1, ann, First);
            ann.Bag.Unpack(Full().Pack());

            int id = (givesUpFarAway ? thefts.GiveUp(1, false, loose, AtThief, AtOwner) : thefts.GiveBack(1, loose, AtOwner)).Single();
            Assert.AreEqual((Scrap(3), AtOwner), (loose[id], loose.At(id)));
            Assert.IsFalse(thefts.Holds(1));
            Assert.IsTrue(ann.Owed.IsNothing, "It is there only once.");
        }

        [Test]
        public void GivingUpCoinsGoBackAndMaterialFallsIfTheOwnerIsNear()
        {
            var thefts = new Thefts();
            var loose = new LooseItems();
            SavedCharacter ann = Player(With(Scrap(10)));
            thefts.Grab(1, ann, First);

            int id = thefts.GiveUp(1, ownerIsNear: true, loose, AtThief, AtOwner).Single();
            Assert.AreEqual((Scrap(3), AtThief), (loose[id], loose.At(id)));
            Assert.AreEqual((7, true), (ann.Bag.CountOf(ItemKind.Scrap), ann.Owed.IsNothing));
            Assert.IsTrue(loose.MayPickUp(id, player: 2, now: 0), "Anybody may pick it up.");

            thefts.Grab(1, ann, First);
            Assert.IsEmpty(thefts.GiveUp(1, ownerIsNear: false, loose, AtThief, AtOwner));
            Assert.AreEqual(7, ann.Bag.CountOf(ItemKind.Scrap), "Too far to search: straight back.");

            SavedCharacter ben = Player(new Bag(), 50);
            thefts.Grab(1, ben, First);
            Assert.IsEmpty(thefts.GiveUp(1, true, loose, AtThief, AtOwner));
            Assert.AreEqual((50, 0), (ben.Coins, ben.Owed.Coins));
        }

        // What it holds is owed

        [Test]
        public void WhatWasOwedBeforeComesTooWhenTheThiefGivesBack()
        {
            var thefts = new Thefts();
            SavedCharacter ann = Player(With(Scrap(10)));
            ann.Owed.Add(Scrap(5));
            ann.Owed.Add(new Stack(ItemKind.Felt, 2));
            ann.Owed.AddCoins(7);
            thefts.Grab(1, ann, First);
            Assert.AreEqual(new[] { Scrap(8), new Stack(ItemKind.Felt, 2) }, ann.Owed.Things);

            thefts.GiveBack(1, new LooseItems(), AtOwner);

            // Nobody holds anything of theirs any more, so what waited goes into the bag too.
            Assert.IsTrue(ann.Owed.IsNothing);
            Assert.AreEqual((15, 2, 7), (ann.Bag.CountOf(ItemKind.Scrap), ann.Bag.CountOf(ItemKind.Felt), ann.Coins));
            Assert.IsTrue(thefts.Grab(2, ann, First), "So another may take something.");
        }

        [Test]
        public void OfMoreThanAFullPlaceNothingIsLostOrDoubled()
        {
            var thefts = new Thefts();
            SavedCharacter ann = Player(With(Scrap(10)));
            ann.Owed.Add(Scrap(999));
            ann.Owed.Add(Scrap(5));
            thefts.Grab(1, ann, First);

            thefts.GiveBack(1, new LooseItems(), AtOwner);

            Assert.AreEqual((1014, true), (ann.Bag.CountOf(ItemKind.Scrap), ann.Owed.IsNothing));
        }

        [Test]
        public void WhatWaitedComesAlsoWhenTheMaterialFallsAtTheThief()
        {
            var thefts = new Thefts();
            SavedCharacter ann = Player(With(Scrap(10)));
            thefts.Grab(1, ann, First);
            ann.Owed.Add(new Stack(ItemKind.Felt, 2));
            var loose = new LooseItems();

            int id = thefts.GiveUp(1, true, loose, AtThief, AtOwner).Single();

            Assert.AreEqual(Scrap(3), loose[id]);
            Assert.AreEqual((7, 2, true), (ann.Bag.CountOf(ItemKind.Scrap), ann.Bag.CountOf(ItemKind.Felt), ann.Owed.IsNothing));
        }

        [Test]
        public void NobodyGetsMoreCoinsThanANumberHolds()
        {
            var thefts = new Thefts();
            SavedCharacter ann = Player(new Bag(), int.MaxValue);
            thefts.Grab(1, ann, First);
            Assert.Greater(thefts.CoinsOf(1), 0);
            ann.Coins = int.MaxValue;

            thefts.GiveBack(1, new LooseItems(), AtOwner);

            Assert.AreEqual(int.MaxValue, ann.Coins);
        }

        [Test]
        public void NobodyTakesWhatAThiefHolds()
        {
            var thefts = new Thefts();
            SavedCharacter ann = Player(With(Scrap(10)));
            thefts.Grab(1, ann, First);

            Assert.IsFalse(ann.TakeOwed());

            Assert.AreEqual((7, 3), (ann.Bag.CountOf(ItemKind.Scrap), thefts.ThingsOf(1).Single().Count));
        }

        [Test]
        public void WhoLeavesHasItBackAndTheThiefHasEmptyHands()
        {
            var thefts = new Thefts();
            var loose = new LooseItems();
            var visits = new SavedWorld(Guid.NewGuid(), "Old Harbour", new World(40, 35)).Visits;
            SavedCharacter ann = Player(With(Scrap(10))), ben = Player(new Bag(), 100);
            visits.Enter(ann, Guid.NewGuid());
            thefts.Grab(1, ann, First);

            visits.Leave(ann.Id);

            Assert.AreEqual((10, true), (ann.Bag.CountOf(ItemKind.Scrap), ann.Owed.IsNothing));
            Assert.IsFalse(thefts.Holds(1));
            Assert.IsEmpty(thefts.Thieves);
            Assert.IsNull(thefts.ThiefOf(ann.Id));
            Assert.AreEqual((0, 0), (thefts.ThingsOf(1).Count, thefts.CoinsOf(1)));
            Assert.IsEmpty(thefts.GiveUp(1, true, loose, AtThief, AtOwner));
            Assert.IsEmpty(loose.Ids);
            Assert.AreEqual(10, ann.Bag.CountOf(ItemKind.Scrap));
            Assert.IsTrue(thefts.Grab(1, ben, First), "Its hands are free.");
        }

        private static readonly ItemKind[] Kinds =
            { ItemKind.Scrap, ItemKind.Felt, ItemKind.Button, ItemKind.LeadPipe, ItemKind.Stone };

        // What a thief holds is in what is owed, so it is not counted again.
        private static long[] Count(IEnumerable<SavedCharacter> players, LooseItems loose) => Kinds.Select(kind =>
            players.Sum(player => (long)player.Bag.CountOf(kind) + player.Owed.Things.Where(stack => stack.Kind == kind).Sum(stack => (long)stack.Count))
            + loose.Ids.Select(id => loose[id]).Where(stack => stack.Kind == kind).Sum(stack => (long)stack.Count)).ToArray();

        // Thieves grab, are beaten, give up, are taken away; players play on, leave and come back; the World is saved, and
        // the PC crashes right after. Every Item and every coin is counted after each step.
        [Test]
        public void WhateverHappensNothingStolenIsEverLostOrDoubled([Range(1, 40)] int seed)
        {
            var random = new Random(seed);
            var rolls = new Rolls(random.Next);
            var thefts = new Thefts();
            var harbour = new SavedWorld(Guid.NewGuid(), "Old Harbour", new World(40, 35));
            SavedCharacter[] players = Enumerable.Range(0, 3).Select(_ => Player(new Bag(), random.Next(120))).ToArray();
            foreach (SavedCharacter player in players)
            {
                for (int i = random.Next(2, 12); i > 0; i--)
                {
                    int place = random.Next(1, Bag.Places);
                    player.Bag.Put(place, new Stack(Kinds[random.Next(Kinds.Length)], random.Next(1, 9)), random.Next(4) == 0);
                }
                harbour.Visits.Enter(player, Guid.NewGuid());
            }
            long[] things = Count(players, harbour.Loose);
            long coins = players.Sum(player => (long)player.Coins);
            int grabs = 0, crashesWithAThief = 0;

            // As from a file that knows of no visit yet: the World's copy counts.
            void ComesBack(int i)
            {
                SavedCharacter back = Player(new Bag(), 0, players[i].Id);
                Assert.AreEqual(Entered.AsKept, harbour.Visits.Enter(back, Guid.NewGuid()));
                players[i] = back;
            }

            for (int step = 0; step < 1500; step++)
            {
                int thief = random.Next(1, 5), who = random.Next(players.Length);
                SavedCharacter player = players[who];
                bool present = harbour.Visits.IsHere(player.Id);
                switch (random.Next(9))
                {
                    case 0:
                    case 1:
                        if (!present)
                            break;
                        var favourites = Enumerable.Range(1, Bag.Places - 1).Where(player.Bag.IsFavourite)
                            .Select(place => (place, player.Bag[place])).ToList();
                        long had = player.Coins;
                        if (!thefts.Grab(thief, player, rolls))
                            break;
                        grabs++;
                        foreach ((int place, Stack stack) in favourites)
                            Assert.AreEqual((stack, true), (player.Bag[place], player.Bag.IsFavourite(place)));
                        Assert.IsTrue(had == player.Coins || player.Coins >= 1, "Never the last coin.");
                        foreach (Stack stolen in thefts.ThingsOf(thief))
                            Assert.GreaterOrEqual(player.Bag.CountOf(stolen.Kind), 1, "Never the last of anything.");
                        break;
                    case 2:
                        thefts.GiveBack(thief, harbour.Loose, AtOwner);
                        break;
                    case 3:
                        thefts.GiveUp(thief, random.Next(2) == 0, harbour.Loose, AtThief, AtOwner);
                        break;
                    case 4:
                        if (present)
                            harbour.Visits.Leave(player.Id);
                        else
                            ComesBack(who);
                        break;
                    case 5:
                        // A save, and then the Host's PC crashes, whatever the thieves hold.
                        if (random.Next(5) != 0)
                            break;
                        crashesWithAThief += thefts.Thieves.Any() ? 1 : 0;
                        var disk = new PretendDisk();
                        new Saves(disk).Save(harbour, Evening);
                        harbour = new Saves(new PretendDisk(disk.Files)).OpenWorld(harbour.Id).It;
                        thefts = new Thefts();
                        for (int i = 0; i < players.Length; i++)
                            ComesBack(i);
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
                        if (present && harbour.Loose.Ids.Any())
                            harbour.Loose.PickUp(harbour.Loose.Ids.First(), player.Bag, player: 1, now: step);
                        break;
                    case 8:
                        if (present)
                            player.TakeOwed();
                        break;
                }
                CollectionAssert.AreEqual(things, Count(players, harbour.Loose), $"Step {step}.");
                Assert.AreEqual(coins, players.Sum(one => (long)one.Coins + one.Owed.Coins), $"Step {step}.");
                foreach (int one in thefts.Thieves)
                {
                    SavedCharacter owner = players.Single(each => each.Id == thefts.OwnerOf(one));
                    Assert.IsTrue(harbour.Visits.IsHere(owner.Id), "Nothing is held of somebody who is gone.");
                    Assert.GreaterOrEqual(owner.Owed.Coins, thefts.CoinsOf(one));
                    foreach (Stack stolen in thefts.ThingsOf(one))
                        Assert.IsTrue(owner.Owed.Things.Any(stack => stack.Thing == stolen.Thing), "It is owed all the while.");
                }
            }
            Assert.Greater(grabs, 20, "The run stole too little to prove anything.");
            Assert.Greater(crashesWithAThief, 0, "No crash while a thief held something.");
        }
    }
}
