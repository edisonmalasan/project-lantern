using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>Where a Ghost gets up: docs/sandbox/modes-and-together.md, section 2.</summary>
    public sealed class GettingUpTests
    {
        private static readonly Block Stone = new Block(BlockKind.Stone), Board = new Block(BlockKind.Timber, BlockShape.Platform);

        private static Body Up(World world, Body friend, Body? lastSafe = null, Func<Spot, bool> isUnknown = null, WorldObjects objects = null) =>
            GettingUp.Place(world, objects ?? new WorldObjects(world), friend, lastSafe ?? friend, Places.Wide, Places.High, isUnknown);

        [Test]
        public void BesideTheFriend()
        {
            World world = Drawing.Hall();
            Body friend = Places.Standing(10, 1);
            Assert.AreEqual(Places.Standing(11, 1), Up(world, friend));

            world[new Spot(11, 1)] = Stone;
            Assert.AreEqual(Places.Standing(9, 1), Up(world, friend));
        }

        [Test]
        public void InATunnelTwoHigh()
        {
            World world = Places.Solid(40, 20);
            Places.Fill(world, 5, 5, 15, 6, default);

            Assert.AreEqual(Places.Standing(14, 5), Up(world, Places.Standing(15, 5)));
        }

        [Test]
        public void InALadderShaftOneWide()
        {
            World world = Places.Solid(40, 30);
            Places.Fill(world, 10, 1, 10, 25, default);
            for (int y = 3; y <= 24; y += 3)
                world[new Spot(10, y)] = Board;

            Assert.AreEqual(Places.Standing(10, 8), Up(world, Places.Standing(10, 7)));
        }

        /// <summary>Two ledges with a hole of 20 Blocks between them, from x = 10 to 29.</summary>
        private static World Hole()
        {
            var world = new World(40, 50);
            Places.Fill(world, 0, 0, 9, 25, Stone);
            Places.Fill(world, 30, 0, 39, 25, Stone);
            return world;
        }

        [Test]
        public void AtTheLastSafeGroundOfAFriendWhoHangsOverAHole()
        {
            World world = Hole();
            Body hangs = Places.Standing(12, 26), ledge = Places.Standing(35, 26);
            Assert.AreEqual(ledge, Up(world, hangs, ledge));

            // Somebody has built there since.
            world[new Spot(35, 26)] = Stone;
            Assert.AreEqual(Places.Standing(36, 26), Up(world, hangs, ledge));
        }

        [Test]
        public void ThreeBlocksOverTheGroundIsNotOverAHole()
        {
            World world = Hole();
            Body ledge = Places.Standing(35, 26);

            Assert.AreEqual(Places.Standing(6, 29), Up(world, Places.Standing(5, 29), ledge));
            Assert.AreEqual(ledge, Up(world, Places.Standing(5, 30), ledge));
        }

        [Test]
        public void NeverOverADropDeeperThanThree()
        {
            // At the edge: at its right it goes down 25.
            Assert.AreEqual(Places.Standing(8, 26), Up(Hole(), Places.Standing(9, 26)));
        }

        [Test]
        public void AFriendOnHalfABlockDoesNotHang()
        {
            World world = Hole();
            world[new Spot(20, 30)] = new Block(BlockKind.Stone, BlockShape.Half);
            Body friend = new Body(20.5f, 30.5f + Places.High / 2f, Places.Wide, Places.High);

            Assert.AreEqual(Places.Standing(20, 31), Up(world, friend, Places.Standing(35, 26)));
        }

        [Test]
        public void NotAtTheOtherSideOfAWallOrAShutDoor()
        {
            World world = Places.Solid(40, 20);
            Places.Fill(world, 10, 5, 10, 6, default);
            Places.Fill(world, 12, 5, 20, 8, default);
            Body friend = Places.Standing(10, 5);
            Assert.AreEqual(friend, Up(world, friend), "There is no other place, so it is the friend's own.");

            Places.Fill(world, 11, 5, 11, 6, default);
            Assert.AreEqual(Places.Standing(11, 5), Up(world, friend));
            var objects = new WorldObjects(world);
            objects.Put(new WorldObject(ObjectKind.Door, new Spot(11, 5)));
            Assert.AreEqual(friend, Up(world, friend, objects: objects));
        }

        [Test]
        public void NeverWhereTheGroundHasNotArrived()
        {
            World world = Drawing.Hall();
            Body friend = Places.Standing(10, 1);

            Assert.AreEqual(Places.Standing(9, 1), Up(world, friend, isUnknown: spot => spot.X > 10));
            Assert.AreEqual(Places.Standing(9, 1), Up(world, friend, isUnknown: spot => spot.X > 10 && spot.Y == 0), "nor above such ground");
            Assert.AreEqual(Places.Standing(9, 1), Up(world, friend, isUnknown: spot => spot.X > 10 && spot.Y > 0), "nor in it, above ground that has");
        }

        [Test]
        public void TheNearestPlaceAsTheCrowFlies()
        {
            // Three to the side, or two to the side and two down: more steps, but nearer.
            var world = new World(40, 50);
            world[new Spot(23, 29)] = Stone;
            world[new Spot(22, 24)] = Stone;

            Assert.AreEqual(Places.Standing(22, 28), Up(world, Places.Standing(20, 30)));
        }

        [TestCase(14, 18)]
        [TestCase(13, null)]
        public void NoFurtherThanTwelveBlocks(int ground, int? feet)
        {
            var world = new World(40, 50);
            world[new Spot(20, ground)] = Stone;
            Body friend = Places.Standing(20, 30);

            Assert.AreEqual(feet is int y ? Places.Standing(20, y) : friend, Up(world, friend));
        }

        [Test]
        public void ASmallFriendsOwnPlaceIsTheirFeet()
        {
            World world = Places.Solid(40, 20);
            Places.Fill(world, 10, 5, 10, 6, default);
            var small = new Body(10.5f, 5.5f, 0.6f, 1);

            Assert.AreEqual(Places.Standing(10, 5), Up(world, small));
        }
    }
}
