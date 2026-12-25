using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>Putting up back walls and taking them down: docs/sandbox/ticket-back-walls.md, 3 and 4 (#89).</summary>
    public sealed class BackWallTests
    {
        private const int Wick = 1, Reed = 2;
        private static readonly Body[] Nobody = new Body[0];
        private static readonly WallKind[] Built = { WallKind.BuiltStone, WallKind.BuiltTimber, WallKind.BuiltBrick, WallKind.BuiltGlass };

        // On a floor whose top is at 10, in the open.
        private static readonly Body Player = new Body(10.5f, 10.4f, 0.8f, 0.8f);
        private static readonly Spot OnTheFloor = new Spot(12, 10), InTheAir = new Spot(12, 12);

        private World world;
        private WorldObjects objects;
        private LooseItems loose;
        private BlockHost host;
        private int number;

        [SetUp]
        public void AFloorInTheOpen()
        {
            world = Floor();
            objects = new WorldObjects(world);
            loose = new LooseItems();
            host = new BlockHost(world, objects, loose);
            number = 0;
        }

        private static World Floor()
        {
            var world = new World(30, 30);
            for (int x = 0; x < 30; x++)
                world[new Spot(x, 9)] = new Block(BlockKind.Stone, wall: WallKind.Stone);
            return world;
        }

        private void Wall(Spot spot, WallKind wall) => world[spot] = world[spot].Walled(wall);

        private BlockAnswer Place(Spot spot, WallKind wall = WallKind.BuiltBrick, Body? player = null, int who = Wick)
        {
            Body from = player ?? Player;
            return host.Decide(who, BlockRequest.PlaceWall(++number, spot, from.X, from.Y, wall), from, Nobody);
        }

        private BlockAnswer Break(Spot spot, WallKind? seen = null, int hammer = 1, Body? player = null, int who = Wick)
        {
            Body from = player ?? Player;
            return host.Decide(who, BlockRequest.BreakWall(++number, spot, from.X, from.Y, hammer, seen ?? world[spot].Wall), from, Nobody);
        }

        private (ItemKind, int, Spot)[] Lying() => loose.Ids.Select(id => (loose[id].Kind, loose[id].Count, loose.At(id))).ToArray();

        // ---- Putting one up

        [Test]
        public void EachOfTheFourGoesUpBesideABlockAndNothingElseChanges([ValueSource(nameof(Built))] WallKind wall)
        {
            BlockAnswer answer = Place(OnTheFloor, wall);

            Assert.AreEqual((1, OnTheFloor, Refusal.None), (answer.Number, answer.Spot, answer.Refusal));
            Assert.AreEqual(default(Block).Walled(wall), world[OnTheFloor]);
            Assert.AreEqual(world[OnTheFloor], answer.Truth);
            Assert.AreEqual((BlockKind.None, WallKind.None, 0), (answer.CameOut, answer.CameDown, answer.Drops.Count));
            Assert.AreEqual(1, Enumerable.Range(0, 30).Sum(x => Enumerable.Range(0, 30).Count(y => Built.Contains(world[new Spot(x, y)].Wall))));
        }

        [TestCase(11, 12)]
        [TestCase(13, 12)]
        [TestCase(12, 11)]
        [TestCase(12, 13)]
        public void ItHoldsOnToABlockOrAWallOnAnyOfItsFourSides(int x, int y)
        {
            Assert.AreEqual(Refusal.NothingToHoldOn, Place(InTheAir).Refusal);
            foreach (Block hold in new[]
                { new Block(BlockKind.Silt), default(Block).Placed(BlockKind.Timber, BlockShape.Platform), default(Block).Walled(WallKind.FrozenSoil), default(Block).Walled(WallKind.BuiltGlass) })
            {
                world[InTheAir] = default;
                world[new Spot(x, y)] = hold;
                Assert.AreEqual(Refusal.None, Place(InTheAir).Refusal, hold.ToString());
            }
        }

        [TestCase(11, 11)]
        [TestCase(13, 13)]
        [TestCase(14, 12)]
        public void OverACornerOrAGapItDoesNotHold(int x, int y)
        {
            world[new Spot(x, y)] = new Block(BlockKind.Stone, wall: WallKind.Stone);
            Assert.AreEqual(Refusal.NothingToHoldOn, Place(InTheAir).Refusal);
        }

        [TestCase(ObjectKind.Door)]
        [TestCase(ObjectKind.Table)]
        [TestCase(ObjectKind.Chair)]
        [TestCase(ObjectKind.Lamp)]
        [TestCase(ObjectKind.Hook)]
        [TestCase(ObjectKind.Chest)]
        [TestCase(ObjectKind.Tree)]
        public void WhatStandsBeforeItIsNotInTheWay(ObjectKind kind)
        {
            objects.Put(new WorldObject(kind, OnTheFloor));
            Assert.AreEqual(Refusal.None, Place(OnTheFloor).Refusal);
            Assert.AreEqual(kind, objects[OnTheFloor].Kind);
        }

        [Test]
        public void WhoStandsBeforeItIsNotInTheWay()
        {
            var under = new Spot(10, 10);
            var friend = new Body(10.6f, 10.4f, 0.8f, 0.8f);
            Assert.AreEqual(Refusal.None, host.Decide(Wick, BlockRequest.PlaceWall(1, under, Player.X, Player.Y, WallKind.BuiltStone), Player, new[] { friend }).Refusal);
        }

        [Test]
        public void WhatIsNoBuiltWallIsNotPutUp([Values((WallKind)1, (WallKind)2, (WallKind)3, (WallKind)8, (WallKind)60000)] WallKind wall)
        {
            Assert.AreEqual(Refusal.CannotBePlaced, Place(OnTheFloor, wall).Refusal);
            Assert.AreEqual(default(Block), world[OnTheFloor]);
        }

        [Test]
        public void NotWhereABlockOrAWallIs()
        {
            foreach (Block there in new[] { new Block(BlockKind.Stone), default(Block).Placed(BlockKind.Timber, BlockShape.Platform), new Block(BlockKind.Stone).Switched(true) })
            {
                world[OnTheFloor] = there;
                Assert.AreEqual(Refusal.Taken, Place(OnTheFloor).Refusal, there.ToString());
                Assert.AreEqual(there, world[OnTheFloor]);
            }
            foreach (WallKind there in new[] { WallKind.Stone, WallKind.BuiltBrick, WallKind.BuiltGlass })
            {
                world[OnTheFloor] = default(Block).Walled(there);
                BlockAnswer answer = Place(OnTheFloor);
                Assert.AreEqual((Refusal.WallThere, default(Block).Walled(there)), (answer.Refusal, answer.Truth));
            }
        }

        [Test]
        public void OnlyWithinReachAndFromWhereTheHostSeesThem()
        {
            // From middle to middle it is 4 and a little to the one, 5 and a little to the other.
            Assert.AreEqual(Refusal.None, Place(new Spot(14, 10)).Refusal);
            Assert.AreEqual(Refusal.TooFar, Place(new Spot(15, 10)).Refusal);
            Wall(new Spot(15, 10), WallKind.BuiltBrick);
            Assert.AreEqual(Refusal.TooFar, Break(new Spot(15, 10)).Refusal);
            BlockRequest far = BlockRequest.PlaceWall(100, new Spot(17, 10), 16.5f, 10.4f, WallKind.BuiltBrick);
            Assert.AreEqual(Refusal.TooFar, host.Decide(Wick, far, Player, Nobody).Refusal, "They are not there.");
        }

        [TestCase(0, 15)]
        [TestCase(29, 15)]
        [TestCase(15, 0)]
        [TestCase(15, 29)]
        [TestCase(-1, 15)]
        [TestCase(15, 30)]
        public void TheEdgeOfTheWorldStaysAsItIs(int x, int y)
        {
            var edge = new Spot(x, y);
            var near = new Body(Math.Clamp(x, 1, 28) + 0.5f, Math.Clamp(y, 1, 28) + 0.5f, 0.8f, 0.8f);
            var beside = new Spot(Math.Clamp(x, 1, 28), Math.Clamp(y, 1, 28));
            if (world.Contains(edge))
                Wall(beside, WallKind.Stone);
            Assert.AreEqual(Refusal.Protected, Place(edge, player: near).Refusal);
            if (!world.Contains(edge))
                return;
            Wall(edge, WallKind.Stone);
            Assert.AreEqual(Refusal.Protected, Break(edge, player: near).Refusal);
            Assert.AreEqual(Refusal.None, Break(beside, player: near).Refusal, "The next one is free.");
        }

        [Test]
        public void ThePlotOfACottageStaysAsItIsAllOverIt()
        {
            objects.Put(new WorldObject(ObjectKind.EmptyPlot, new Spot(8, 10)));
            var high = new Spot(12, 13);
            Assert.AreEqual(Refusal.Protected, Place(high).Refusal);
            Wall(high, WallKind.Stone);
            Assert.AreEqual(Refusal.Protected, Break(high).Refusal);
        }

        [Test]
        public void AnOldRequestIsNotAnsweredTwice()
        {
            BlockRequest request = BlockRequest.PlaceWall(5, OnTheFloor, Player.X, Player.Y, WallKind.BuiltBrick);
            Assert.AreEqual(Refusal.None, host.Decide(Wick, request, Player, Nobody).Refusal);
            Assert.AreEqual(Refusal.AlreadyAnswered, host.Decide(Wick, request, Player, Nobody).Refusal);
        }

        // ---- Taking one down

        [TestCase(WallKind.BuiltStone, ItemKind.StoneWall)]
        [TestCase(WallKind.BuiltTimber, ItemKind.TimberWall)]
        [TestCase(WallKind.BuiltBrick, ItemKind.BrickWall)]
        [TestCase(WallKind.BuiltGlass, ItemKind.GlassWall)]
        public void ABuiltOneLiesThereAsAThing(WallKind wall, ItemKind item)
        {
            Wall(InTheAir, wall);

            BlockAnswer answer = Break(InTheAir);

            Assert.AreEqual((Refusal.None, default(Block), wall, BlockKind.None), (answer.Refusal, answer.Truth, answer.CameDown, answer.CameOut));
            Assert.AreEqual(default(Block), world[InTheAir]);
            CollectionAssert.AreEqual(new[] { (item, 1, InTheAir) }, Lying());
            Assert.AreEqual(loose.Ids.Single(), answer.Drops.Single().Id);
        }

        [TestCase(WallKind.Stone)]
        [TestCase(WallKind.FrozenSoil)]
        [TestCase(WallKind.Sandstone)]
        public void ANaturalOneGivesNothing(WallKind wall)
        {
            Wall(InTheAir, wall);
            BlockAnswer answer = Break(InTheAir);
            Assert.AreEqual((Refusal.None, default(Block), wall, 0), (answer.Refusal, world[InTheAir], answer.CameDown, answer.Drops.Count));
            Assert.IsEmpty(Lying());
        }

        [Test]
        public void WhatIsNotTakenDown()
        {
            Assert.AreEqual(Refusal.NothingThere, Break(InTheAir).Refusal);
            Wall(InTheAir, WallKind.BuiltBrick);
            Assert.AreEqual(Refusal.PickTooWeak, Break(InTheAir, hammer: 0).Refusal);
            Assert.AreEqual(Refusal.Changed, Break(InTheAir, seen: WallKind.BuiltStone).Refusal, "Somebody has put up another since.");
            Block behind = world[InTheAir].Placed(BlockKind.Timber, BlockShape.Platform);
            world[InTheAir] = behind;
            Assert.AreEqual(Refusal.Taken, Break(InTheAir).Refusal, "A platform is a Block too.");
            Assert.AreEqual(behind, world[InTheAir]);
            Assert.IsEmpty(Lying());
        }

        [Test]
        public void OfTwoWhoTakeDownTheSameOneExactlyOneGetsIt()
        {
            Wall(InTheAir, WallKind.BuiltBrick);
            Assert.AreEqual(Refusal.None, Break(InTheAir, WallKind.BuiltBrick, who: Reed).Refusal);
            Assert.AreEqual(Refusal.NothingThere, Break(InTheAir, WallKind.BuiltBrick).Refusal);
            Assert.AreEqual(1, Lying().Length);
        }

        [Test]
        public void HowFastAHammerIs()
        {
            Assert.IsNull(WallDigging.SecondsFor(0));
            Assert.AreEqual((1f / 3f, 1f / 6f, 1f / 6f), (WallDigging.SecondsFor(1).Value, WallDigging.SecondsFor(2).Value, WallDigging.SecondsFor(3).Value));
            Assert.AreEqual(2, WallDigging.MostInASwing);
        }

        // ---- What hangs on it

        [Test]
        public void APlayersHookThatHungOnTheWallAloneFallsWithIt()
        {
            Wall(InTheAir, WallKind.BuiltBrick);
            objects.Put(new WorldObject(ItemKind.Hook, InTheAir));

            BlockAnswer answer = Break(InTheAir);

            Assert.IsNull(objects[InTheAir]);
            CollectionAssert.AreEqual(new[] { (ItemKind.BrickWall, 1, InTheAir), (ItemKind.Hook, 1, InTheAir) }, Lying());
            CollectionAssert.AreEqual(loose.Ids, answer.Drops.Select(drop => drop.Id));
        }

        [Test]
        public void AHookThatHasABlockToHoldOnStays([Values] bool isPlayers)
        {
            Wall(InTheAir, WallKind.Stone);
            world[new Spot(13, 12)] = new Block(BlockKind.Stone);
            objects.Put(isPlayers ? new WorldObject(ItemKind.Hook, InTheAir) : new WorldObject(ObjectKind.Hook, InTheAir));
            Assert.AreEqual(Refusal.None, Break(InTheAir).Refusal);
            Assert.IsNotNull(objects[InTheAir]);
            Assert.IsEmpty(Lying());
        }

        [Test]
        public void AFixedHookKeepsTheWallItHangsOn()
        {
            Wall(InTheAir, WallKind.Stone);
            objects.Put(new WorldObject(ObjectKind.Hook, InTheAir));
            Assert.AreEqual(Refusal.Protected, Break(InTheAir).Refusal);
            Assert.AreEqual(WallKind.Stone, world[InTheAir].Wall);
        }

        [Test]
        public void WhatStandsOnTheGroundDoesNotNeedTheWall([Values(ObjectKind.Lamp, ObjectKind.Tree)] ObjectKind kind)
        {
            // On a platform, so that no firm Block is beside it that could hold it as well.
            world[new Spot(InTheAir.X, InTheAir.Y - 1)] = default(Block).Placed(BlockKind.Timber, BlockShape.Platform);
            foreach (Spot spot in new[] { OnTheFloor, InTheAir })
            {
                Wall(spot, WallKind.Stone);
                objects.Put(new WorldObject(kind, spot));
                Assert.AreEqual(Refusal.None, Break(spot).Refusal, spot.ToString());
                Assert.AreEqual(kind, objects[spot].Kind);
            }
        }

        // ---- What it costs

        private static Bag With(params (int Place, ItemKind Kind, int Count, bool Favourite)[] stacks)
        {
            var bag = new Bag();
            foreach ((int place, ItemKind kind, int count, bool favourite) in stacks)
                bag.Put(place, new Stack(kind, count), favourite);
            return bag;
        }

        private static Bag Full(params (int Place, ItemKind Kind, int Count, bool Favourite)[] stacks)
        {
            Bag bag = With(stacks);
            for (int place = 1; place < Bag.Places; place++)
                if (bag[place].IsNothing)
                    bag.Put(place, new Stack(ItemKind.Silt, 999));
            return bag;
        }

        private static string Holds(Bag bag) => string.Join(", ", Enumerable.Range(1, Bag.Places - 1).Where(place => !bag[place].IsNothing && bag[place].Kind != ItemKind.Silt)
            .Select(place => $"{place}: {bag[place].Count} {bag[place].Kind}"));

        [Test]
        public void EachWallIsMadeFromItsOwnBlock()
        {
            Bag bag = With((1, ItemKind.Stone, 1, false), (2, ItemKind.Timber, 2, false), (3, ItemKind.Brick, 3, false), (4, ItemKind.Glass, 4, false), (5, ItemKind.GlassWall, 5, false));
            CollectionAssert.AreEqual(new[] { 4, 8, 12, 21 }, Built.Select(wall => WallBag.Available(bag, wall)));
            Assert.AreEqual((0, 0), (WallBag.Available(bag, WallKind.None), WallBag.Available(bag, WallKind.Stone)));
        }

        [Test]
        public void WhatIsNotBuiltIsNotInAnyBag([Values(WallKind.None, WallKind.Stone, (WallKind)8, (WallKind)60000)] WallKind wall) =>
            Assert.AreEqual(Refusal.CannotBePlaced, WallBag.Take(With((1, ItemKind.Stone, 1, false)), wall));

        [Test]
        public void LooseWallsGoFirstAndTheLowestPlaceBeforeTheOthers()
        {
            Bag bag = With((3, ItemKind.Stone, 5, false), (9, ItemKind.StoneWall, 1, false), (20, ItemKind.StoneWall, 2, false));

            foreach (string then in new[] { "3: 5 Stone, 20: 2 StoneWall", "3: 5 Stone, 20: 1 StoneWall", "3: 5 Stone" })
            {
                int before = WallBag.Available(bag, WallKind.BuiltStone);
                Assert.AreEqual(Refusal.None, WallBag.Take(bag, WallKind.BuiltStone));
                Assert.AreEqual((then, before - 1), (Holds(bag), WallBag.Available(bag, WallKind.BuiltStone)));
            }
        }

        [Test]
        public void OneBlockBecomesFourAndThreeOfThemStay()
        {
            Bag bag = With((5, ItemKind.Brick, 2, false), (6, ItemKind.Brick, 9, false));
            Assert.AreEqual(Refusal.None, WallBag.Take(bag, WallKind.BuiltBrick));
            Assert.AreEqual((1, 9, 3), (bag[5].Count, bag[6].Count, bag.CountOf(ItemKind.BrickWall)));
            Assert.AreEqual(4 * 10 + 3, WallBag.Available(bag, WallKind.BuiltBrick));
        }

        [Test]
        public void FavouritesAreLeftAlone()
        {
            Bag bag = With((1, ItemKind.StoneWall, 4, true), (2, ItemKind.Stone, 4, true));
            int before = bag.Version;
            Assert.AreEqual((0, Refusal.NotInTheBag), (WallBag.Available(bag, WallKind.BuiltStone), WallBag.Take(bag, WallKind.BuiltStone)));
            Assert.AreEqual(("1: 4 StoneWall, 2: 4 Stone", before), (Holds(bag), bag.Version));

            bag.Put(7, new Stack(ItemKind.Stone, 1));
            Assert.AreEqual(4, WallBag.Available(bag, WallKind.BuiltStone));
            Assert.AreEqual(Refusal.None, WallBag.Take(bag, WallKind.BuiltStone));
            Assert.AreEqual("1: 7 StoneWall, 2: 4 Stone", Holds(bag), "What is over lies with the others.");
        }

        [Test]
        public void InAFullBagTheLastBlockMakesRoomForTheRest()
        {
            Bag bag = Full((12, ItemKind.Glass, 1, false));
            Assert.AreEqual(Refusal.None, WallBag.Take(bag, WallKind.BuiltGlass));
            Assert.AreEqual("12: 3 GlassWall", Holds(bag));
        }

        [TestCase(996, ExpectedResult = "None: 11: 999 GlassWall, 12: 1 Glass")]
        [TestCase(997, ExpectedResult = "NoRoom: 11: 997 GlassWall, 12: 2 Glass")]
        [TestCase(0, ExpectedResult = "NoRoom: 12: 2 Glass")]
        public string WithoutRoomForTheRestNothingChanges(int started)
        {
            // The started stack is a favourite: it is not used up, but what is over may lie there.
            Bag bag = started == 0 ? Full((12, ItemKind.Glass, 2, false)) : Full((11, ItemKind.GlassWall, started, true), (12, ItemKind.Glass, 2, false));
            int before = bag.Version;
            Refusal refusal = WallBag.Take(bag, WallKind.BuiltGlass);
            Assert.AreEqual(refusal == Refusal.None, bag.Version != before);
            return $"{refusal}: {Holds(bag)}";
        }

        // ---- A whole box

        // From here all of these boxes are within reach.
        private static readonly Body InTheMiddle = new Body(11.5f, 12.5f, 0.8f, 0.8f);

        private string Box(int x, int y, int toX, int toY) =>
            string.Join(" ", WallPlacing.Box(world, new Spot(x, y), new Spot(toX, toY), InTheMiddle, objects.IsWallProtected).Select(spot => $"{spot.X},{spot.Y}"));

        [Test]
        public void ABoxFillsFromWhereItHolds()
        {
            Wall(new Spot(10, 12), WallKind.Stone);
            const string outward = "11,12 12,12 11,13 13,12 12,13 11,14 13,13 12,14 13,14";
            Assert.AreEqual(outward, Box(11, 12, 13, 14));
            Assert.AreEqual(outward, Box(13, 14, 11, 12), "from whichever corner it is drawn");
        }

        [Test]
        public void EachOfABoxHasAHoldWhenItsTurnComes()
        {
            Wall(new Spot(9, 13), WallKind.Stone);
            world[new Spot(11, 12)] = new Block(BlockKind.Stone);
            IReadOnlyList<Spot> order = WallPlacing.Box(world, new Spot(8, 11), new Spot(13, 14), InTheMiddle);
            Assert.AreEqual(6 * 4 - 2, order.Count);
            CollectionAssert.AllItemsAreUnique(order);
            foreach (Spot spot in order)
                Assert.AreEqual(Refusal.None, Place(spot, player: InTheMiddle).Refusal, spot.ToString());
        }

        [Test]
        public void ABoxLeavesOutWhatIsTakenOrStaysAndGoesRoundIt()
        {
            // In the row on the floor all have a hold.
            world[new Spot(11, 10)] = new Block(BlockKind.Stone);
            Wall(new Spot(12, 10), WallKind.BuiltGlass);
            Assert.AreEqual("9,10 10,10 13,10", Box(9, 10, 13, 10));
            objects.Put(new WorldObject(ObjectKind.EmptyPlot, new Spot(13, 10)));
            Assert.AreEqual("9,10 10,10", Box(9, 10, 13, 10));
        }

        [Test]
        public void ABoxWithNothingToHoldOnIsEmptyAndNoneIsLargerThanTheReach()
        {
            Assert.AreEqual("", Box(9, 12, 12, 14));
            IReadOnlyList<Spot> all = WallPlacing.Box(world, new Spot(-1000000, -1000000), new Spot(1000000, 1000000), Player);
            CollectionAssert.AreEquivalent(
                from x in Enumerable.Range(0, 30) from y in Enumerable.Range(0, 30) let spot = new Spot(x, y)
                where world[spot] == default && Player.Reaches(spot) select spot, all);
        }

        // ---- On a Guest's PC

        private World mine;
        private BlockGuess guess;

        private void AGuest()
        {
            mine = Floor();
            guess = new BlockGuess(mine, objects: new WorldObjects(mine));
        }

        private BlockAnswer Ask(BlockRequest request) => host.Decide(Reed, request, Player, Nobody);

        [Test]
        public void MyWallIsThereAtOnceAndGoneAtOnceAndTheHostAgrees()
        {
            AGuest();
            Assert.AreEqual(Refusal.None, guess.PlaceWall(OnTheFloor, WallKind.BuiltTimber, Player, out BlockRequest place));
            Assert.AreEqual((WallKind.BuiltTimber, WallKind.None), (mine[OnTheFloor].Wall, world[OnTheFloor].Wall));
            guess.Hear(Ask(place));
            Assert.AreEqual((world[OnTheFloor], WallKind.BuiltTimber), (mine[OnTheFloor], mine[OnTheFloor].Wall));

            Assert.AreEqual(Refusal.None, guess.BreakWall(OnTheFloor, 1, Player, out BlockRequest down));
            Assert.AreEqual((WallKind.None, WallKind.BuiltTimber), (mine[OnTheFloor].Wall, world[OnTheFloor].Wall));
            BlockAnswer answer = Ask(down);
            guess.Hear(answer);
            Assert.AreEqual((Refusal.None, default(Block), default(Block)), (answer.Refusal, world[OnTheFloor], mine[OnTheFloor]));
        }

        [Test]
        public void WhatIsRefusedHereIsNotAsked()
        {
            AGuest();
            Assert.AreEqual(Refusal.NothingToHoldOn, guess.PlaceWall(InTheAir, WallKind.BuiltTimber, Player, out BlockRequest place));
            Assert.AreEqual(Refusal.NothingThere, guess.BreakWall(InTheAir, 1, Player, out BlockRequest down));
            Assert.AreEqual((0, 0, default(Block)), (place.Number, down.Number, mine[InTheAir]));
        }

        [Test]
        public void ThisPCKnowsWhatMustStay()
        {
            AGuest();
            var known = new WorldObjects(mine);
            guess = new BlockGuess(mine, objects: known);
            mine[InTheAir] = default(Block).Walled(WallKind.Stone);
            known.Put(new WorldObject(ObjectKind.Hook, InTheAir));
            known.Put(new WorldObject(ObjectKind.EmptyPlot, new Spot(3, 10)));
            Assert.AreEqual(Refusal.Protected, guess.BreakWall(InTheAir, 1, Player, out _));
            Assert.AreEqual(Refusal.Protected, guess.PlaceWall(new Spot(8, 10), WallKind.BuiltStone, Player, out _));
        }

        [Test]
        public void ANoPutsBackExactlyTheWallThatWasThere()
        {
            AGuest();
            foreach (World one in new[] { world, mine })
                one[OnTheFloor] = default(Block).Walled(WallKind.BuiltBrick);
            Wall(OnTheFloor, WallKind.BuiltGlass);
            guess.BreakWall(OnTheFloor, 1, Player, out BlockRequest down);
            BlockAnswer answer = Ask(down);
            Assert.AreEqual(Refusal.Changed, answer.Refusal);
            guess.Hear(answer);
            Assert.AreEqual(default(Block).Walled(WallKind.BuiltGlass), mine[OnTheFloor]);
        }

        [Test]
        public void NewsOfASpotDoesNotUndoWhatIsOnItsWay()
        {
            AGuest();
            guess.PlaceWall(OnTheFloor, WallKind.BuiltTimber, Player, out BlockRequest wall);
            guess.Hear(OnTheFloor, default);
            Assert.AreEqual(WallKind.BuiltTimber, mine[OnTheFloor].Wall);

            // The Block before it is asked for next. The first answer knows nothing of it yet.
            guess.Place(OnTheFloor, BlockKind.Brick, BlockShape.Full, Player, Nobody, out BlockRequest block);
            guess.Hear(Ask(wall));
            Assert.AreEqual(default(Block).Walled(WallKind.BuiltTimber).Placed(BlockKind.Brick), mine[OnTheFloor]);
            guess.Hear(Ask(block));
            Assert.AreEqual(world[OnTheFloor], mine[OnTheFloor]);
            Assert.AreEqual((BlockKind.Brick, WallKind.BuiltTimber), (mine[OnTheFloor].Kind, mine[OnTheFloor].Wall));
        }
    }
}
