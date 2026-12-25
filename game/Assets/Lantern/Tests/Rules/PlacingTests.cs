using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class PlacingTests
    {
        private static readonly Body[] Nobody = new Body[0];
        // On a floor whose top is at 10, in the middle of the Spot (10, 10).
        private static readonly Body Player = new Body(10.5f, 10.4f, 0.8f, 0.8f);
        private static readonly Spot OnTheFloor = new Spot(12, 10);

        [Test]
        public void ABlockMayStandOnTheFloor([Values] BlockShape shape)
        {
            Assert.AreEqual(Refusal.None, Place(Floor(), OnTheFloor, BlockKind.Timber, shape));
        }

        [Test]
        public void OnlyTimberBecomesAPlatform()
        {
            foreach (BlockKind kind in Enum.GetValues(typeof(BlockKind)))
                Assert.AreEqual(kind == BlockKind.Timber ? Refusal.None : Refusal.CannotBePlaced,
                    Place(Floor(), OnTheFloor, kind, BlockShape.Platform), kind.ToString());
        }

        [Test]
        public void WhatNoItemPlacesIsNotPlaced()
        {
            foreach (BlockKind kind in Enum.GetValues(typeof(BlockKind)))
            {
                bool isBuiltWith = kind != BlockKind.None && kind != BlockKind.Frame && kind != BlockKind.HouseTimber
                    && kind != BlockKind.PackedSand && kind != BlockKind.ClearIce;
                Assert.AreEqual(isBuiltWith ? Refusal.None : Refusal.CannotBePlaced, Place(Floor(), OnTheFloor, kind), kind.ToString());
            }
        }

        [Test]
        public void APlatformMayGoWhereSomebodyStandsBecauseEverybodyPassesThroughIt()
        {
            var others = new[] { new Body(12.5f, 10.4f, 0.8f, 0.8f) };

            Assert.AreEqual(Refusal.None, Place(Floor(), new Spot(10, 10), BlockKind.Timber, BlockShape.Platform));
            Assert.AreEqual(Refusal.None, Place(Floor(), OnTheFloor, BlockKind.Timber, BlockShape.Platform, others));
        }

        [TestCase(12, 10)]
        [TestCase(12, 12)]
        [TestCase(11, 11)]
        [TestCase(13, 11)]
        public void ABlockHoldsOnToAnyOfItsFourNeighbours(int x, int y)
        {
            var world = new World(20, 20);
            Assert.AreEqual(Refusal.NothingToHoldOn, Place(world, new Spot(12, 11)));

            world[new Spot(x, y)] = new Block(BlockKind.Silt);

            Assert.AreEqual(Refusal.None, Place(world, new Spot(12, 11)));
        }

        [Test]
        public void ABlockDoesNotHoldOnToACorner()
        {
            var world = new World(20, 20);
            world[new Spot(11, 10)] = world[new Spot(13, 12)] = new Block(BlockKind.Stone);

            Assert.AreEqual(Refusal.NothingToHoldOn, Place(world, new Spot(12, 11)));
        }

        [Test]
        public void AWallBehindIsEnoughToHoldOnTo()
        {
            var world = new World(20, 20);
            world[new Spot(12, 11)] = new Block(BlockKind.None, wall: WallKind.Stone);

            Assert.AreEqual(Refusal.None, Place(world, new Spot(12, 11)));
        }

        [Test]
        public void TheEdgeOfTheWorldIsSomethingToHoldOnTo()
        {
            var player = new Body(2.5f, 10.4f, 0.8f, 0.8f);

            Assert.AreEqual(Refusal.None, Placing.MayPlace(new World(20, 20), new Spot(0, 10), BlockKind.Stone, BlockShape.Full, player, Nobody));
        }

        [Test]
        public void ASpotWithABlockIsTakenAlsoWhenItIsSwitchedOff()
        {
            World world = Floor();
            Assert.AreEqual(Refusal.Taken, Place(world, new Spot(12, 9)));

            world[OnTheFloor] = new Block(BlockKind.Stone).Switched(true);

            Assert.AreEqual(Refusal.Taken, Place(world, OnTheFloor));
        }

        [Test]
        public void NothingIsPlacedTooFarAwayInAProtectedSpotOrOutsideTheWorld()
        {
            Assert.AreEqual(Refusal.TooFar, Place(Floor(), new Spot(16, 10)));
            Assert.AreEqual(Refusal.Protected, Place(Floor(), OnTheFloor, isProtected: spot => spot == OnTheFloor));
            var player = new Body(2.5f, 10.4f, 0.8f, 0.8f);
            Assert.AreEqual(Refusal.Protected, Placing.MayPlace(Floor(), new Spot(-1, 10), BlockKind.Stone, BlockShape.Full, player, Nobody));
        }

        [Test]
        public void OnlyABlockThisGameKnowsCanBePlaced()
        {
            foreach (BlockKind kind in new[] { BlockKind.None, BlockKind.Frame, (BlockKind)60000 })
                Assert.AreEqual(Refusal.CannotBePlaced, Place(Floor(), OnTheFloor, kind), kind.ToString());
            Assert.AreEqual(Refusal.CannotBePlaced, Place(Floor(), OnTheFloor, shape: (BlockShape)200));

            // The very next numbers, which a newer game would use first.
            var nextKind = (BlockKind)(Enum.GetValues(typeof(BlockKind)).Cast<BlockKind>().Max(kind => (int)kind) + 1);
            var nextShape = (BlockShape)(Enum.GetValues(typeof(BlockShape)).Cast<BlockShape>().Max(shape => (int)shape) + 1);
            Assert.AreEqual(Refusal.CannotBePlaced, Place(Floor(), OnTheFloor, nextKind));
            Assert.AreEqual(Refusal.CannotBePlaced, Place(Floor(), OnTheFloor, shape: nextShape));
        }

        [Test]
        public void NotSayingWhoIsNearIsAnErrorBecauseSomebodyCouldBeTrapped()
        {
            Assert.Throws<ArgumentNullException>(() =>
                Placing.MayPlace(Floor(), OnTheFloor, BlockKind.Stone, BlockShape.Full, Player, null));
            // Also when the answer would have been no before anybody is looked at.
            Assert.Throws<ArgumentNullException>(() =>
                Placing.MayPlace(Floor(), new Spot(16, 10), BlockKind.Stone, BlockShape.Full, Player, null));
        }

        [Test]
        public void ABlockIsNeverPutIntoThePlayerOrAnybodyElse()
        {
            Assert.AreEqual(Refusal.SomebodyThere, Place(Floor(), new Spot(10, 10)));

            // The left edge of the Spot is 12. This body reaches from 11.3 to 12.1.
            var halfInside = new Body(11.7f, 10.4f, 0.8f, 0.8f);
            Assert.AreEqual(Refusal.SomebodyThere, Place(Floor(), OnTheFloor, others: new[] { new Body(3f, 10.4f, 0.8f, 0.8f), halfInside }));
        }

        // The Spot reaches from 12 to 13 across and from 11 to 12 upwards. Each body is a thousandth inside one edge,
        // because the sum of the numbers is never quite exact.
        [TestCase(11.601f, 11.5f, TestName = "YouMayPlaceABlockYouTouchFromTheLeft")]
        [TestCase(13.399f, 11.5f, TestName = "YouMayPlaceABlockYouTouchFromTheRight")]
        [TestCase(12.5f, 12.399f, TestName = "YouMayPlaceABlockYouStandOn")]
        [TestCase(12.5f, 10.601f, TestName = "YouMayPlaceABlockYourHeadTouches")]
        public void YouMayPlaceABlockYouOnlyTouch(float x, float y)
        {
            World world = Floor();
            world[new Spot(13, 12)] = world[new Spot(12, 12)] = new Block(BlockKind.Stone);

            Assert.AreEqual(Refusal.None, Place(world, new Spot(12, 11), others: new[] { new Body(x, y, 0.8f, 0.8f) }));
        }

        // Today's players are square; a Mob need not be. Both have their middle at 11.5, 11.5, in the Spot (11, 11).
        [TestCase(0.8f, 1.6f, 11, 10, Refusal.SomebodyThere, TestName = "ATallBodyReachesDown")]
        [TestCase(0.8f, 1.6f, 11, 12, Refusal.SomebodyThere, TestName = "ATallBodyReachesUp")]
        [TestCase(0.8f, 1.6f, 12, 11, Refusal.None, TestName = "ATallBodyDoesNotReachAside")]
        [TestCase(1.6f, 0.8f, 11, 10, Refusal.None, TestName = "AWideBodyDoesNotReachDown")]
        [TestCase(1.6f, 0.8f, 11, 12, Refusal.None, TestName = "AWideBodyDoesNotReachUp")]
        [TestCase(1.6f, 0.8f, 12, 11, Refusal.SomebodyThere, TestName = "AWideBodyReachesAside")]
        public void ABodyIsAsWideAndAsTallAsItSays(float width, float height, int x, int y, Refusal expected)
        {
            World world = Floor();
            world[new Spot(13, 11)] = world[new Spot(11, 13)] = new Block(BlockKind.Stone);

            Assert.AreEqual(expected, Place(world, new Spot(x, y), others: new[] { new Body(11.5f, 11.5f, width, height) }));
        }

        [Test]
        public void ABlockMayGoRightAboveAHead()
        {
            World world = Floor();
            world[new Spot(9, 11)] = new Block(BlockKind.Stone);

            Assert.AreEqual(Refusal.None, Place(world, new Spot(10, 11)));
        }

        [Test]
        public void AHalfBlockFitsUnderSomebodyWhoIsHalfABlockUp()
        {
            // Its lower edge is at 10.6.
            var above = new[] { new Body(12.5f, 11f, 0.8f, 0.8f) };

            Assert.AreEqual(Refusal.None, Place(Floor(), OnTheFloor, shape: BlockShape.Half, others: above));
            Assert.AreEqual(Refusal.SomebodyThere, Place(Floor(), OnTheFloor, shape: BlockShape.Full, others: above));
        }

        [Test]
        public void APlacedBlockNeverTrapsAPlayer()
        {
            var chance = new Random(41);
            int placed = 0, refused = 0;
            for (int i = 0; i < 20000; i++)
            {
                World world = Floor();
                var bodies = Enumerable.Range(0, 3)
                    .Select(_ => new Body(9f + 4f * (float)chance.NextDouble(), 10.4f + 2f * (float)chance.NextDouble(), 0.8f, 0.8f)).ToArray();
                var spot = new Spot(chance.Next(8, 14), chance.Next(10, 13));
                var shape = (BlockShape)chance.Next(6);

                Refusal answer = Placing.MayPlace(world, spot, BlockKind.Stone, shape, bodies[0], bodies.Skip(1));
                if (answer == Refusal.SomebodyThere)
                    refused++;
                if (answer != Refusal.None)
                    continue;
                placed++;
                foreach (Body body in bodies)
                    Assert.IsFalse(IsInside(body, spot, shape), $"{shape} at {spot} is inside the body at {body.X}, {body.Y}.");
            }
            Assert.Greater(placed, 1000);
            Assert.Greater(refused, 1000);
        }

        /// <summary>Looks at many points of the body, a hair inside its edge, and asks of each whether it is in the Block.</summary>
        private static bool IsInside(Body body, Spot spot, BlockShape shape)
        {
            const int Points = 12;
            const float Edge = 0.03f;
            for (int i = 0; i <= Points; i++)
                for (int j = 0; j <= Points; j++)
                {
                    float across = body.X - spot.X + (body.Width - 2 * Edge) * (i / (float)Points - 0.5f);
                    float up = body.Y - spot.Y + (body.Height - 2 * Edge) * (j / (float)Points - 0.5f);
                    if (across <= 0f || across >= 1f || up <= 0f || up >= 1f)
                        continue;
                    bool solid = shape switch
                    {
                        BlockShape.Full => true,
                        BlockShape.Half => up < 0.5f,
                        BlockShape.RisesRight => up < across,
                        BlockShape.RisesLeft => up < 1f - across,
                        BlockShape.CeilingRisesRight => up > across,
                        BlockShape.CeilingRisesLeft => up > 1f - across,
                        _ => throw new ArgumentOutOfRangeException(nameof(shape))
                    };
                    if (solid)
                        return true;
                }
            return false;
        }

        private static Refusal Place(World world, Spot spot, BlockKind kind = BlockKind.Stone, BlockShape shape = BlockShape.Full,
            Body[] others = null, Predicate<Spot> isProtected = null) =>
            Placing.MayPlace(world, spot, kind, shape, Player, others ?? Nobody, isProtected);

        private static World Floor()
        {
            var world = new World(20, 20);
            for (int x = 0; x < 20; x++)
                world[new Spot(x, 9)] = new Block(BlockKind.Stone);
            return world;
        }
    }
}
