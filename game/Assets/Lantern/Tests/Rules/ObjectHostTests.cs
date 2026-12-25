using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class ObjectHostTests
    {
        private const int Wick = 1, Reed = 2;
        private static readonly Guid Character = new Guid("7c9e6679-7425-40de-944b-e07fc1f90ae7");
        private static readonly Body[] Nobody = new Body[0];
        private static readonly Body Player = new Body(3.5f, 1.9f, 0.8f, 1.8f);

        private World world;
        private WorldObjects objects;
        private LooseItems loose;
        private ObjectHost host;
        private BlockHost blocks;
        private Bag bag;
        private int number;

        /// <summary>A room 12 wide with 4 free rows between a floor and a ceiling.</summary>
        [SetUp]
        public void Start()
        {
            world = new World(12, 6);
            for (int x = 0; x < 12; x++)
                world[new Spot(x, 0)] = world[new Spot(x, 5)] = new Block(BlockKind.Stone);
            objects = new WorldObjects(world);
            loose = new LooseItems();
            host = new ObjectHost(objects, loose);
            blocks = new BlockHost(world, objects, loose);
            bag = new Bag();
            number = 0;
        }

        private ObjectAnswer Place(Thing thing, int x, int y, int from = 1, int player = Wick) =>
            host.Decide(player, ObjectRequest.Place(++number, new Spot(x, y), Player.X, Player.Y, from, thing), Player, Nobody, bag, Character);

        private ObjectAnswer Take(ObjectKind seen, int x, int y, int player = Wick) =>
            host.Decide(player, ObjectRequest.Take(++number, new Spot(x, y), Player.X, Player.Y, seen), Player, Nobody, bag, Character);

        private ObjectAnswer UseDoor(bool open, int x, int y, params Body[] others) =>
            host.Decide(Wick, ObjectRequest.UseDoor(++number, new Spot(x, y), Player.X, Player.Y, open), Player, others, bag, Character);

        private BlockAnswer Dig(int x, int y) =>
            blocks.Decide(Wick, BlockRequest.Dig(++number, new Spot(x, y), Player.X, Player.Y, 1, world[new Spot(x, y)]), Player, Nobody);

        private Stack[] Lying => loose.Ids.Select(id => loose[id]).ToArray();

        [Test]
        public void PlacingTakesOneFromTheBagAndPutsItInTheWorld()
        {
            bag.Put(1, new Stack(ItemKind.Lamp, 3));

            ObjectAnswer answer = Place(ItemKind.Lamp, 5, 1);

            Assert.AreEqual(Refusal.None, answer.Refusal);
            Assert.AreEqual(ObjectKind.Lamp, answer.Truth.Kind);
            Assert.AreSame(answer.Truth, objects[new Spot(5, 1)]);
            Assert.IsFalse(answer.Truth.IsOfTheWorld);
            Assert.AreEqual(2, bag[1].Count);
        }

        [Test]
        public void TheWorldNotesWhichCharacterPlacedAChest()
        {
            bag.Put(1, new Stack(ItemKind.Chest, 1));
            bag.Put(2, new Stack(ItemKind.Lamp, 1));

            Assert.AreEqual(Character, Place(ItemKind.Chest, 5, 1).Truth.PlacedBy);
            Assert.AreEqual(Guid.Empty, Place(ItemKind.Lamp, 6, 1, 2).Truth.PlacedBy, "Nobody needs it of a lamp.");
            Assert.AreEqual(Refusal.None, Take(ObjectKind.Chest, 5, 1, Reed).Refusal, "It gives nobody a right.");
        }

        [Test]
        public void ARefusedPlacingKeepsTheThing()
        {
            bag.Put(1, new Stack(ItemKind.Lamp, 3));
            Assert.AreEqual(Refusal.NothingToHoldOn, Place(ItemKind.Lamp, 5, 2).Refusal);
            Assert.AreEqual(3, bag[1].Count);
        }

        [Test]
        public void WhatIsNotInTheBagIsNotPlaced()
        {
            bag.Put(1, new Stack(ItemKind.Lamp, 1));
            Assert.AreEqual(Refusal.NotInTheBag, Place(ItemKind.Chest, 5, 1).Refusal);
            Assert.AreEqual(Refusal.NotInTheBag, Place(ItemKind.Lamp, 5, 1, from: 2).Refusal);
            Assert.AreEqual(Refusal.NotInTheBag, Place(ItemKind.Lamp, 5, 1, from: 999).Refusal);
            Assert.IsEmpty(objects.All);
            Assert.AreEqual(1, bag[1].Count);
        }

        [Test]
        public void WhatIsNoObjectIsNotPlaced()
        {
            bag.Put(1, new Stack(ItemKind.Stone, 1));
            Assert.AreEqual(Refusal.CannotBePlaced, Place(ItemKind.Stone, 5, 1).Refusal);
            Assert.AreEqual(Refusal.CannotBePlaced, Place(null, 5, 1).Refusal);
            Assert.AreEqual(1, bag[1].Count);
        }

        [Test]
        public void TakingAwayGivesExactlyItsOwnItem()
        {
            var red = new Thing(ItemKind.Lamp, colour: 7);
            bag.Put(1, new Stack(red, 1));
            Place(red, 5, 1);

            ObjectAnswer answer = Take(ObjectKind.Lamp, 5, 1);

            Assert.AreEqual(Refusal.None, answer.Refusal);
            Assert.IsNull(answer.Truth);
            Assert.IsNull(objects[new Spot(5, 1)]);
            Assert.AreEqual(new[] { new Stack(red, 1) }, Lying);
            Assert.AreEqual(new Spot(5, 1), answer.Dropped.Value.Spot);
            Assert.AreEqual(new Stack(red, 1), loose[answer.Dropped.Value.Id]);
            Assert.AreEqual(Refusal.NothingThere, Take(ObjectKind.Lamp, 5, 1).Refusal);
            Assert.AreEqual(1, Lying.Length);
        }

        [Test]
        public void AnyOfItsSpotsWillDo()
        {
            objects.Put(new WorldObject(ItemKind.Forge2, new Spot(5, 1)));
            Assert.AreEqual(Refusal.None, Take(ObjectKind.Forge2, 6, 2).Refusal);
            Assert.IsEmpty(objects.All);
            Assert.IsNull(objects[new Spot(5, 1)]);
        }

        [Test]
        public void AChestIsTakenOnlyWhenItIsEmpty()
        {
            var it = new WorldObject(ItemKind.Chest, new Spot(5, 1));
            objects.Put(it);
            it.Chest.Put(7, new Stack(ItemKind.Scrap, 1));
            Assert.AreEqual(Refusal.NotEmpty, Take(ObjectKind.Chest, 5, 1).Refusal);
            Assert.IsFalse(it.Chest.IsGone);
            Assert.AreSame(it, objects[new Spot(5, 1)]);

            it.Chest.Put(7, default);
            Assert.AreEqual(Refusal.None, Take(ObjectKind.Chest, 5, 1).Refusal);
            Assert.IsTrue(it.Chest.IsGone, "A late request finds it gone.");
        }

        [Test]
        public void WhatTheWorldSetIsNotTaken([Values(ObjectKind.Hook, ObjectKind.Chest, ObjectKind.Lamp, ObjectKind.Pot, ObjectKind.Start)] ObjectKind kind)
        {
            objects.Put(new WorldObject(kind, new Spot(5, 1)));
            Assert.AreEqual(Refusal.Protected, Take(kind, 5, 1).Refusal);
            Assert.IsNotNull(objects[new Spot(5, 1)]);
            Assert.IsEmpty(Lying);
        }

        [Test]
        public void SomethingElseThanThePlayerSawStays()
        {
            objects.Put(new WorldObject(ItemKind.Chair, new Spot(5, 1)));
            Assert.AreEqual(Refusal.Changed, Take(ObjectKind.Chest, 5, 1).Refusal);
            Assert.IsNotNull(objects[new Spot(5, 1)]);
        }

        [Test]
        public void TakingHasTheReachOfDigging()
        {
            objects.Put(new WorldObject(ItemKind.Workbench, new Spot(7, 1)));
            objects.Put(new WorldObject(ItemKind.Chair, new Spot(9, 1)));
            Assert.AreEqual(Refusal.None, Take(ObjectKind.Workbench, 8, 1).Refusal, "Its nearest Spot is near enough.");
            Assert.AreEqual(Refusal.TooFar, Take(ObjectKind.Chair, 9, 1).Refusal);
        }

        [Test]
        public void NobodyAsksFromWhereTheHostDoesNotSeeThem()
        {
            bag.Put(1, new Stack(ItemKind.Lamp, 1));
            var far = ObjectRequest.Place(1, new Spot(8, 1), 7.5f, 1.9f, 1, ItemKind.Lamp);
            Assert.AreEqual(Refusal.TooFar, host.Decide(Wick, far, Player, Nobody, bag, Character).Refusal);
            var near = ObjectRequest.Place(2, new Spot(8, 1), 6.4f, 1.9f, 1, ItemKind.Lamp);
            Assert.AreEqual(Refusal.None, host.Decide(Wick, near, Player, Nobody, bag, Character).Refusal);
        }

        [Test]
        public void ARequestCountsOnceAndEachPlayerHasTheirOwnNumbers()
        {
            bag.Put(1, new Stack(ItemKind.Lamp, 9));
            ObjectRequest Ask(int id, int x) => ObjectRequest.Place(id, new Spot(x, 1), Player.X, Player.Y, 1, ItemKind.Lamp);

            Assert.AreEqual(Refusal.None, host.Decide(Wick, Ask(5, 5), Player, Nobody, bag, Character).Refusal);
            Assert.AreEqual(Refusal.AlreadyAnswered, host.Decide(Wick, Ask(5, 6), Player, Nobody, bag, Character).Refusal);
            Assert.AreEqual(Refusal.AlreadyAnswered, host.Decide(Wick, Ask(4, 6), Player, Nobody, bag, Character).Refusal);
            Assert.AreEqual(Refusal.None, host.Decide(Reed, Ask(1, 6), Player, Nobody, bag, Character).Refusal);
            host.Forget(Wick);
            Assert.AreEqual(Refusal.None, host.Decide(Wick, Ask(1, 7), Player, Nobody, bag, Character).Refusal);
            Assert.AreEqual(Refusal.AlreadyAnswered, host.Decide(Reed, Ask(1, 2), Player, Nobody, bag, Character).Refusal);
        }

        [Test]
        public void OfTwoFriendsWhoTakeTheSameThingOneGetsIt()
        {
            objects.Put(new WorldObject(ItemKind.Chair, new Spot(5, 1)));
            Refusal[] refusals = { Take(ObjectKind.Chair, 5, 1, Wick).Refusal, Take(ObjectKind.Chair, 5, 1, Reed).Refusal };
            Assert.AreEqual(new[] { Refusal.None, Refusal.NothingThere }, refusals);
            Assert.AreEqual(1, Lying.Length);
        }

        [Test]
        public void ADoorOpensAndShutsButNotOnSomebody()
        {
            for (int x = 5; x <= 5; x++)
                for (int y = 3; y <= 4; y++)
                    world[new Spot(x, y)] = new Block(BlockKind.Stone);
            bag.Put(1, new Stack(ItemKind.Door, 1));
            WorldObject door = Place(ItemKind.Door, 5, 1).Truth;
            Assert.IsFalse(door.IsOpen, "It is shut at first.");
            var inIt = new Body(5.5f, 1.9f, 0.8f, 1.8f);

            Assert.AreEqual(Refusal.None, UseDoor(true, 5, 2, inIt).Refusal);
            Assert.IsTrue(door.IsOpen);
            Assert.AreEqual(Refusal.SomebodyThere, UseDoor(false, 5, 1, inIt).Refusal);
            ObjectRequest own = ObjectRequest.UseDoor(++number, new Spot(5, 1), inIt.X, inIt.Y, false);
            Assert.AreEqual(Refusal.SomebodyThere, host.Decide(Wick, own, inIt, Nobody, bag, Character).Refusal, "the player themselves");
            Assert.IsTrue(door.IsOpen);
            Assert.AreEqual(Refusal.None, UseDoor(false, 5, 1).Refusal);
            Assert.IsFalse(door.IsOpen);
            Assert.AreEqual(Refusal.None, UseDoor(false, 5, 1, inIt).Refusal, "It is shut already.");
            Assert.AreSame(door, objects[new Spot(5, 1)], "Open or shut, it is the same door.");
        }

        [Test]
        public void OnlyADoorIsUsedAsADoor()
        {
            objects.Put(new WorldObject(ItemKind.Chair, new Spot(5, 1)));
            Assert.AreEqual(Refusal.Changed, UseDoor(true, 5, 1).Refusal);
            Assert.IsFalse(objects[new Spot(5, 1)].IsOpen);
            Assert.AreEqual(Refusal.NothingThere, UseDoor(true, 6, 1).Refusal);
        }

        [Test]
        public void DiggingDropsTheBlockAndWhatStoodOnIt()
        {
            objects.Put(new WorldObject(ItemKind.Workbench, new Spot(4, 1)));
            objects.Put(new WorldObject(ItemKind.Chair, new Spot(6, 1)));

            BlockAnswer answer = Dig(5, 0);

            Assert.AreEqual(Refusal.None, answer.Refusal);
            Assert.AreEqual(new Stack[] { new Stack(ItemKind.Stone, 1), new Stack(ItemKind.Workbench, 1) }, answer.Drops.Select(drop => loose[drop.Id]).ToArray());
            Assert.AreEqual(new[] { new Spot(5, 0), new Spot(4, 1) }, answer.Drops.Select(drop => drop.Spot).ToArray());
            Assert.AreEqual(2, Lying.Length);
            Assert.IsNull(objects[new Spot(4, 1)]);
            Assert.IsNull(objects[new Spot(5, 1)]);
            Assert.IsNotNull(objects[new Spot(6, 1)], "its own ground is there");
        }

        [Test]
        public void ARefusedDigAndAPlacingDropNothing()
        {
            objects.Put(new WorldObject(ItemKind.Chest, new Spot(5, 1)));
            BlockAnswer refused = Dig(5, 0);
            Assert.AreEqual(Refusal.Protected, refused.Refusal);
            Assert.IsEmpty(refused.Drops);
            BlockAnswer placed = blocks.Decide(Wick, BlockRequest.Place(++number, new Spot(6, 1), Player.X, Player.Y, BlockKind.Stone, BlockShape.Full), Player, Nobody);
            Assert.AreEqual(Refusal.None, placed.Refusal);
            Assert.IsEmpty(placed.Drops);
            Assert.IsEmpty(Lying);
        }

        [Test]
        public void AHookFallsWithTheLastBlockThatHeldIt()
        {
            world[new Spot(5, 2)] = world[new Spot(7, 2)] = new Block(BlockKind.Stone);
            objects.Put(new WorldObject(ItemKind.Hook, new Spot(6, 2)));

            Assert.AreEqual(1, Dig(5, 2).Drops.Count);
            Assert.IsNotNull(objects[new Spot(6, 2)]);
            Assert.AreEqual(2, Dig(7, 2).Drops.Count);
            Assert.IsNull(objects[new Spot(6, 2)]);
        }

        [Test]
        public void ALanternAndADoorFallWithTheBlockAbove()
        {
            world[new Spot(4, 3)] = world[new Spot(5, 3)] = new Block(BlockKind.Stone);
            objects.Put(new WorldObject(ItemKind.PaperLantern, new Spot(4, 2)));
            objects.Put(new WorldObject(ItemKind.Door, new Spot(5, 1)));

            Assert.AreEqual(ItemKind.PaperLantern, loose[Dig(4, 3).Drops[1].Id].Kind);
            Assert.AreEqual(ItemKind.Door, loose[Dig(5, 3).Drops[1].Id].Kind);
            Assert.IsEmpty(objects.All);
        }

        [Test]
        public void AChestAndWhatTheWorldSetStayEvenIfTheirGroundGoesInAnotherWay()
        {
            objects.Put(new WorldObject(ItemKind.Chest, new Spot(5, 1)));
            objects.Put(new WorldObject(ObjectKind.Lamp, new Spot(6, 1)));
            world[new Spot(5, 0)] = world[new Spot(6, 0)] = default;

            Assert.IsEmpty(objects.LetGo(new Spot(5, 0), loose));
            Assert.IsEmpty(objects.LetGo(new Spot(6, 0), loose));
            Assert.AreEqual(2, objects.All.Count());
        }

        [Test]
        public void WhatIsUsedUpGoesOnceAndFreesItsGround()
        {
            objects.Put(new WorldObject(ObjectKind.Tree, new Spot(5, 1), 3));
            Assert.AreEqual(Refusal.Protected, Dig(5, 0).Refusal);

            Assert.IsFalse(objects.UseUp(new Spot(5, 1), ObjectKind.Pot), "not what the player saw");
            Assert.IsTrue(objects.UseUp(new Spot(5, 3), ObjectKind.Tree, out int down));
            Assert.AreEqual((1, 2), (down, objects[new Spot(5, 1)].Height), "what is below the cut stays");
            Assert.AreEqual(Refusal.Protected, Dig(5, 0).Refusal);
            Assert.IsTrue(objects.UseUp(new Spot(5, 1), ObjectKind.Tree, out down));
            Assert.AreEqual(2, down);
            Assert.IsFalse(objects.UseUp(new Spot(5, 1), ObjectKind.Tree));
            Assert.IsNull(objects[new Spot(5, 2)]);
            Assert.AreEqual(Refusal.None, Dig(5, 0).Refusal);
        }

        [Test]
        public void WhatStaysForGoodIsNotUsedUp([Values(ObjectKind.Start, ObjectKind.Hook, ObjectKind.Chest, ObjectKind.PipeMouth, ObjectKind.StreetLamp, ObjectKind.Lamp, ObjectKind.SpareFlame)] ObjectKind kind)
        {
            objects.Put(new WorldObject(kind, new Spot(5, 1)));
            Assert.IsFalse(objects.UseUp(new Spot(5, 1), kind));
            Assert.IsNotNull(objects[new Spot(5, 1)]);
        }

        [Test]
        public void WithoutWhatItNeedsItSaysSo()
        {
            Assert.Throws<ArgumentNullException>(() => new ObjectHost(null, loose));
            Assert.Throws<ArgumentNullException>(() => new ObjectHost(objects, null));
            Assert.Throws<ArgumentNullException>(() => new BlockHost(world, null, loose));
            Assert.Throws<ArgumentNullException>(() => new BlockHost(world, objects, null));
            Assert.Throws<ArgumentNullException>(() => new WorldObjects(null));
            Assert.Throws<ArgumentNullException>(() => host.Decide(Wick, default, Player, null, bag, Character));
            Assert.Throws<ArgumentNullException>(() => host.Decide(Wick, default, Player, Nobody, null, Character));
        }
    }
}
