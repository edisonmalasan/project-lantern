using System.Collections.Generic;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class MobSpawningTests
    {
        private static readonly Body[] NoMobs = new Body[0];
        private static readonly Spot[] NoLamps = new Spot[0];

        private static readonly World Wide = new World(600, 300);

        private static PlayerThere Player(float x, float y, MobPlace place = MobPlace.LitSurface, bool stoodStill = false) =>
            new PlayerThere(new Body(x, y, 1, 2), place, stoodStill);

        private static Body Mob(float x, float y) => new Body(x, y, 1, 1);

        private static bool MayAppear(Body mob, PlayerThere[] players, Body[] mobs = null, Spot[] lamps = null,
            World world = null) =>
            MobSpawning.MayComeAt(world ?? Wide, mob, players, mobs ?? NoMobs, lamps ?? NoLamps);

        [Test]
        public void AMobMayAppearOffTheScreenAndNotFarOff()
        {
            Assert.IsTrue(MayAppear(Mob(220, 100), new[] { Player(200, 100) }));
        }

        // The screen is 25 x 14 round the player, and 3 Blocks more are kept clear of the Mob's body.
        [TestCase(215.9f, 100f, false)]
        [TestCase(216f, 100f, true)]
        [TestCase(184.1f, 100f, false)]
        [TestCase(184f, 100f, true)]
        [TestCase(200f, 110.4f, false)]
        [TestCase(200f, 110.5f, true)]
        [TestCase(200f, 89.6f, false)]
        [TestCase(200f, 89.5f, true)]
        public void ItKeepsThreeBlocksClearOfTheScreen(float x, float y, bool may)
        {
            Assert.AreEqual(may, MayAppear(Mob(x, y), new[] { Player(200, 100) }));
        }

        private static World WithWall(WallKind wall, params Spot[] spots)
        {
            var world = new World(600, 300);
            foreach (Spot spot in spots)
                world[spot] = default(Block).Walled(wall);
            return world;
        }

        // No lamp is lit, and it is one wall that stands alone.
        [TestCase(WallKind.Stone, true)]
        [TestCase(WallKind.FrozenSoil, true)]
        [TestCase(WallKind.Sandstone, true)]
        [TestCase(WallKind.BuiltStone, false)]
        [TestCase(WallKind.BuiltTimber, false)]
        [TestCase(WallKind.BuiltBrick, false)]
        [TestCase(WallKind.BuiltGlass, false)]
        public void NoMobAppearsInFrontOfABuiltBackWall(WallKind wall, bool may)
        {
            var players = new[] { Player(200, 100) };
            Assert.AreEqual(may, MayAppear(new Body(220.5f, 100.5f, 1, 1), players, world: WithWall(wall, new Spot(220, 100))));
            // Two high, and only its upper Spot is before the wall; then only its lower one.
            Assert.AreEqual(may, MayAppear(new Body(220.5f, 101, 1, 2), players, world: WithWall(wall, new Spot(220, 101))));
            Assert.AreEqual(may, MayAppear(new Body(220.5f, 101, 1, 2), players, world: WithWall(wall, new Spot(220, 100))));
            // Two wide, and only its left side, then only its right one.
            Assert.AreEqual(may, MayAppear(new Body(221, 100.5f, 2, 1), players, world: WithWall(wall, new Spot(220, 100))));
            Assert.AreEqual(may, MayAppear(new Body(221, 100.5f, 2, 1), players, world: WithWall(wall, new Spot(221, 100))));
        }

        [Test]
        public void ABuiltBackWallBesideItDoesNotMatter()
        {
            World world = WithWall(WallKind.BuiltStone, new Spot(219, 100), new Spot(221, 100), new Spot(220, 99), new Spot(220, 101));

            Assert.IsTrue(MayAppear(new Body(220.5f, 100.5f, 1, 1), new[] { Player(200, 100) }, world: world));
            // It only touches, as a body that was pushed against something does.
            Assert.IsTrue(MayAppear(new Body(220.51f, 100.49f, 1, 1), new[] { Player(200, 100) }, world: world));
            Assert.IsTrue(MayAppear(new Body(220.49f, 100.51f, 1, 1), new[] { Player(200, 100) }, world: world));
        }

        [Test]
        public void NoDownpipeComesByAMouthInFrontOfABuiltBackWall()
        {
            var mouth = new PipeMouth(new Spot(220, 100), looksRight: true);
            var players = new[] { Player(200, 100) };
            bool May(WallKind wall) => MobSpawning.MayAppear(WithWall(wall, new Spot(220, 100)), mouth, players, NoMobs, NoLamps);

            Assert.IsTrue(May(WallKind.Stone));
            Assert.IsFalse(May(WallKind.BuiltGlass));
        }

        [Test]
        public void ItIsOffEveryPlayersScreen()
        {
            Assert.IsFalse(MayAppear(Mob(220, 100), new[] { Player(200, 100), Player(230, 100) }));
            Assert.IsTrue(MayAppear(Mob(220, 100), new[] { Player(200, 100), Player(240, 100) }));
        }

        // The camera keeps its view inside the World, so near an edge the screen is not round the player.
        [TestCase(6f, 100f, 28.4f, 100f, false)]
        [TestCase(6f, 100f, 28.5f, 100f, true)]
        [TestCase(594f, 100f, 571.6f, 100f, false)]
        [TestCase(594f, 100f, 571.5f, 100f, true)]
        [TestCase(200f, 4f, 200f, 17.4f, false)]
        [TestCase(200f, 4f, 200f, 17.5f, true)]
        [TestCase(200f, 296f, 200f, 282.6f, false)]
        [TestCase(200f, 296f, 200f, 282.5f, true)]
        public void AtTheEdgesOfTheWorldTheScreenStaysInside(float px, float py, float x, float y, bool may)
        {
            Assert.AreEqual(may, MayAppear(Mob(x, y), new[] { Player(px, py) }));
        }

        [Test]
        public void AWorldNarrowerThanTheScreenIsSeenAllAtOnce()
        {
            Assert.IsFalse(MayAppear(Mob(19, 100), new[] { Player(1, 100) }, world: new World(20, 300)));
        }

        [TestCase(224f, 100f, true)]
        [TestCase(224.5f, 100f, false)]
        [TestCase(176f, 100f, true)]
        [TestCase(175.5f, 100f, false)]
        [TestCase(220f, 114f, true)]
        [TestCase(220f, 114.5f, false)]
        [TestCase(220f, 86f, true)]
        [TestCase(220f, 85.5f, false)]
        public void ItComesNoFurtherOffThan24AcrossAnd14UpOrDown(float x, float y, bool may)
        {
            Assert.AreEqual(may, MayAppear(Mob(x, y), new[] { Player(200, 100) }));
        }

        [Test]
        public void ItIsEnoughToBeThatCloseToOnePlayer()
        {
            var players = new[] { Player(200, 100), Player(400, 100) };

            Assert.IsTrue(MayAppear(Mob(420, 100), players));
            Assert.IsFalse(MayAppear(Mob(300, 100), players));
        }

        // The lamp's middle is (231.5, 100.5).
        [TestCase(219.5f, 100.5f, false)]
        [TestCase(219.4f, 100.5f, true)]
        [TestCase(222.5f, 108.4f, false)]
        [TestCase(222.5f, 108.5f, true)]
        public void NeverWithinTwelveBlocksOfALitLamp(float x, float y, bool may)
        {
            var lamps = new[] { new Spot(500, 100), new Spot(231, 100) };

            Assert.AreEqual(may, MayAppear(Mob(x, y), new[] { Player(200, 100) }, lamps: lamps));
        }

        [Test]
        public void NothingNewComesToAPlayerWhoHasStoodStill()
        {
            var apart = new[] { Player(200, 100, stoodStill: true), Player(400, 100) };
            var together = new[] { Player(200, 100, stoodStill: true), Player(202, 100) };

            Assert.IsFalse(MayAppear(Mob(220, 100), apart));
            Assert.IsTrue(MayAppear(Mob(420, 100), apart));
            // A friend who walks about beside them still meets Mobs.
            Assert.IsTrue(MayAppear(Mob(220, 100), together));
        }

        [TestCase(MobPlace.LitSurface, 0, 3)]
        [TestCase(MobPlace.DimOrUnderground, 0, 5)]
        [TestCase(MobPlace.Deep, 0, 7)]
        [TestCase(MobPlace.LitSurface, 1, 5)]
        [TestCase(MobPlace.Deep, 2, 11)]
        [TestCase(MobPlace.Deep, 3, 12)]
        [TestCase(MobPlace.LitSurface, 7, 12)]
        public void HowManyThereMayBeNearOnePlayer(MobPlace place, int friends, int most)
        {
            Assert.AreEqual(most, MobSpawning.MostNear(place, friends));
        }

        // Mobs a little way off the screen of a player at (200, 100), all near.
        private static Body[] Around(float x, int many)
        {
            var mobs = new Body[many];
            for (int i = 0; i < many; i++)
                mobs[i] = Mob(x + i, 100);
            return mobs;
        }

        [TestCase(MobPlace.LitSurface, 3)]
        [TestCase(MobPlace.DimOrUnderground, 5)]
        [TestCase(MobPlace.Deep, 7)]
        public void NoMoreThanThatComeNearOnePlayer(MobPlace place, int most)
        {
            var players = new[] { Player(200, 100, place) };

            Assert.IsTrue(MayAppear(Mob(220, 100), players, Around(218, most - 1)));
            Assert.IsFalse(MayAppear(Mob(220, 100), players, Around(218, most)));
        }

        // Who counts as near, for Mobs and for friends: from middle to middle, on all four sides.
        [TestCase(232f, 100f, true)]
        [TestCase(232.5f, 100f, false)]
        [TestCase(168f, 100f, true)]
        [TestCase(167.5f, 100f, false)]
        [TestCase(200f, 120f, true)]
        [TestCase(200f, 120.5f, false)]
        [TestCase(200f, 80f, true)]
        [TestCase(200f, 79.5f, false)]
        public void NearIs32AcrossAnd20UpOrDown(float x, float y, bool near)
        {
            Assert.AreEqual(near, MobSpawning.IsNear(new Body(200, 100, 1, 2), Mob(x, y)));
        }

        [Test]
        public void MobsThatAreNotNearDoNotCount()
        {
            Assert.IsTrue(MayAppear(Mob(220, 100), new[] { Player(200, 100) }, Around(300, 8)));
        }

        [Test]
        public void EachFriendNearbyAddsTwo()
        {
            var near = new[] { Player(200, 100), Player(201, 100) };
            var apart = new[] { Player(200, 100), Player(500, 100) };

            Assert.IsTrue(MayAppear(Mob(220, 100), near, Around(216, 4)));
            Assert.IsFalse(MayAppear(Mob(220, 100), near, Around(216, 5)));
            Assert.IsFalse(MayAppear(Mob(220, 100), apart, Around(216, 3)));
        }

        // Nobody may go over their number, whoever it came for.
        [Test]
        public void EveryPlayerItWouldBeNearHasRoomForIt()
        {
            // 44 apart: no friends to each other, and the new Mob is near both.
            var players = new[] { Player(200, 100), Player(244, 100) };

            Assert.IsTrue(MayAppear(Mob(222, 100), players, Around(270, 2)));
            Assert.IsFalse(MayAppear(Mob(222, 100), players, Around(270, 3)));
        }

        // Ground with its top at 100, and one player on it.
        private static World Floor()
        {
            var world = new World(600, 300);
            for (int x = 0; x < world.Width; x++)
                world[new Spot(x, 99)] = new Block(BlockKind.Stone);
            return world;
        }

        private static bool Appears(World world, MobKind kind, Spot at) => MobSpawning.MayAppear(world,
            Lantern.Rules.Mob.Of(kind), at, new[] { Player(200, 101) }, NoMobs, NoLamps);

        [Test]
        public void ItAppearsOnGroundItCanStandOn()
        {
            World world = Floor();

            Assert.IsTrue(Appears(world, MobKind.Trundler, new Spot(218, 100)));
            Assert.IsTrue(Appears(world, MobKind.WickSnipper, new Spot(218, 100)));
            Assert.IsFalse(Appears(world, MobKind.Trundler, new Spot(218, 101)));
        }

        // The Trundler is 1.6 wide, so it takes two columns, and two rows.
        [TestCase(218, 100)]
        [TestCase(219, 100)]
        [TestCase(218, 101)]
        [TestCase(219, 101)]
        public void ItNeedsRoomForItsWholeBody(int x, int y)
        {
            World world = Floor();
            world[new Spot(x, y)] = new Block(BlockKind.Stone);

            Assert.IsFalse(Appears(world, MobKind.Trundler, new Spot(218, 100)));
        }

        [Test]
        public void GroundUnderOneOfItsColumnsHoldsIt()
        {
            World world = Floor();
            world[new Spot(218, 99)] = default;
            Assert.IsTrue(Appears(world, MobKind.Trundler, new Spot(218, 100)));

            world[new Spot(219, 99)] = default;
            Assert.IsFalse(Appears(world, MobKind.Trundler, new Spot(218, 100)));
        }

        [Test]
        public void APlatformIsGroundToStandOn()
        {
            var world = new World(600, 300);
            world[new Spot(218, 99)] = new Block(BlockKind.Timber, BlockShape.Platform);

            Assert.IsTrue(Appears(world, MobKind.WickSnipper, new Spot(218, 100)));
        }

        // The Downpipe looks out of a mouth in a wall and stands on nothing.
        [Test]
        public void TheDownpipeNeedsAMouthThatIsNotShutAndNoGround()
        {
            World world = Floor();
            var mouth = new PipeMouth(new Spot(218, 105), looksRight: true);
            bool Comes() => MobSpawning.MayAppear(world, mouth, new[] { Player(200, 101) }, NoMobs, NoLamps);
            Assert.IsTrue(Comes());
            // It comes by a mouth and never by a bare Spot, and nothing that walks comes by one.
            Assert.IsFalse(Appears(world, MobKind.Trundler, mouth.At));
            Assert.IsFalse(Appears(world, MobKind.Downpipe, mouth.At));

            world[mouth.At] = new Block(BlockKind.Stone);
            Assert.IsFalse(Comes());
            world[mouth.At] = default;
            world[mouth.Front] = new Block(BlockKind.Stone);
            Assert.IsFalse(Comes());
        }

        [Test]
        public void EveryOtherRuleHoldsOnTheGroundToo()
        {
            World world = Floor();

            // On the player's screen.
            Assert.IsFalse(Appears(world, MobKind.Trundler, new Spot(205, 100)));
        }

        private static PlayerThere[] Alone(MobPlace place = MobPlace.LitSurface, bool stoodStill = false) =>
            new[] { Player(200, 100, place, stoodStill) };

        [TestCase(MobPlace.LitSurface, 15)]
        [TestCase(MobPlace.DimOrUnderground, 8)]
        [TestCase(MobPlace.Deep, 6)]
        public void OneComesSoOftenForAPlayerBelowTheirNumber(MobPlace place, int seconds)
        {
            var clock = new SpawnClock();

            for (int time = 0; time < 2; time++)
            {
                Assert.IsFalse(clock.Passes(seconds - 1, 0, Alone(place), NoMobs));
                Assert.IsTrue(clock.Passes(1, 0, Alone(place), NoMobs));
            }
        }

        [Test]
        public void TheWaitStartsOverWhenThePlayerHasTheirNumber()
        {
            var clock = new SpawnClock();
            clock.Passes(14, 0, Alone(), NoMobs);

            Assert.IsFalse(clock.Passes(60, 0, Alone(), Around(218, 3)));

            Assert.IsFalse(clock.Passes(14, 0, Alone(), Around(218, 2)));
            Assert.IsTrue(clock.Passes(1, 0, Alone(), Around(218, 2)));
        }

        [Test]
        public void NothingIsDueForAPlayerWhoHasStoodStill()
        {
            var clock = new SpawnClock();

            Assert.IsFalse(clock.Passes(100, 0, Alone(stoodStill: true), NoMobs));
            Assert.IsFalse(clock.Passes(14, 0, Alone(), NoMobs));
        }

        [Test]
        public void EachPlayersNumberIsTheirOwn()
        {
            var players = new[] { Player(200, 100), Player(500, 100) };

            Assert.IsFalse(new SpawnClock().Passes(15, 0, players, Around(218, 3)));
            Assert.IsTrue(new SpawnClock().Passes(15, 1, players, Around(218, 3)));
        }

        [Test]
        public void WhereNoPlaceWasFoundTheNextTryIsASecondLater()
        {
            var clock = new SpawnClock();
            Assert.IsTrue(clock.Passes(15, 0, Alone(), NoMobs));

            clock.FoundNoPlace();
            Assert.IsFalse(clock.Passes(0.5, 0, Alone(), NoMobs));
            Assert.IsTrue(clock.Passes(0.5, 0, Alone(), NoMobs));

            // And after that the usual wait again.
            Assert.IsFalse(clock.Passes(14, 0, Alone(), NoMobs));
            Assert.IsTrue(clock.Passes(1, 0, Alone(), NoMobs));
        }
    }
}
