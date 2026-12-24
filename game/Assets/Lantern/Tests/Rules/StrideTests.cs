using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>The step behind the third swing stops at a wall and before the edge of the ground.</summary>
    public sealed class StrideTests
    {
        private World world;

        [SetUp]
        public void FlatGround()
        {
            world = new World(20, 10);
            for (int x = 0; x < 20; x++)
                world[new Spot(x, 0)] = new Block(BlockKind.Stone);
        }

        private void Put(int x, int y, BlockShape shape = BlockShape.Full) => world[new Spot(x, y)] = new Block(BlockKind.Stone, shape);

        private void NoGround(int x) => world[new Spot(x, 0)] = default;

        // A player 0.8 wide and 1.8 tall whose feet are at this height.
        private float Step(float x, bool right = true, bool grounded = true, float feet = 1f) =>
            Stride.End(world, new Body(x, feet + 0.9f, 0.8f, 1.8f), right, grounded);

        private static void Is(float expected, float actual, string why = null) => Assert.AreEqual(expected, actual, 1e-4, why);

        [Test]
        public void OnFlatGroundItIsOneBlock()
        {
            Is(6f, Step(5f));
            Is(4f, Step(5f, right: false));
        }

        [Test]
        public void ItStopsAtAWall()
        {
            Put(6, 1);
            Put(3, 1);

            Is(5.6f, Step(5f));
            Is(4.4f, Step(5f, right: false));
            Is(5.6f, Step(5.6f), "Touching it already.");
        }

        [Test]
        public void AWallAtTheHeadStopsItAndOneOverTheHeadDoesNot()
        {
            Put(6, 2);
            Is(5.6f, Step(5f));

            world[new Spot(6, 2)] = default;
            Put(6, 3);
            Is(6f, Step(5f));
        }

        [Test]
        public void ItStopsShortOfAnEdge()
        {
            NoGround(7);
            NoGround(2);

            Is(6.5f, Step(6f));
            Is(3.5f, Step(4f, right: false));
            Is(6.55f, Step(6.55f), "Nearer to it already, and never backwards.");
            Is(6.8f, Step(6.8f), "Over it already.");
        }

        [Test]
        public void InTheAirOnlyAWallStopsIt()
        {
            NoGround(6);

            Is(6f, Step(5f, grounded: false));
            Put(6, 1);
            Is(5.6f, Step(5f, grounded: false));
        }

        [Test]
        public void APlatformCarriesAndIsNoWall()
        {
            NoGround(6);
            Put(6, 0, BlockShape.Platform);
            Put(7, 1, BlockShape.Platform);

            Is(7f, Step(6f));
        }

        [Test]
        public void AHalfBlockAheadOfTheFeetIsAWallAndOneUnderThemIsNot()
        {
            Put(6, 1, BlockShape.Half);
            Is(5.6f, Step(5f));

            Put(5, 1, BlockShape.Half);
            Is(6f, Step(5f, feet: 1.5f));
        }

        [Test]
        public void APlatformAboveTheFeetIsNoGround()
        {
            // On a half Block, with a hole beside it and a platform half a Block higher than the feet.
            Put(5, 1, BlockShape.Half);
            Put(6, 1, BlockShape.Platform);
            NoGround(6);

            Is(5.5f, Step(5f, feet: 1.5f));
        }

        [Test]
        public void ARampDownIsNotAnEdge()
        {
            for (int x = 0; x < 20; x++)
                Put(x, 1);
            world[new Spot(6, 1)] = default;
            Put(6, 0, BlockShape.RisesLeft);

            Is(6f, Step(5f, feet: 2f));
        }

        [Test]
        public void ASwitchedOffBlockIsNeitherWallNorGround()
        {
            world[new Spot(6, 1)] = new Block(BlockKind.Stone).Switched(true);
            Is(6f, Step(5f));

            world[new Spot(6, 0)] = new Block(BlockKind.Stone).Switched(true);
            Is(5.5f, Step(5f));
        }

        [Test]
        public void TheEndOfTheWorldIsAWall() => Is(19.6f, Step(19f));
    }
}
