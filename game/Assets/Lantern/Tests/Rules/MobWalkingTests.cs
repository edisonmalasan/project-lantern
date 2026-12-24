using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class MobWalkingTests
    {
        // One column wide, and two.
        private static readonly Mob Snipper = Mob.Of(MobKind.WickSnipper), Trundler = Mob.Of(MobKind.Trundler);
        private static readonly MobKind[] Walkers = { MobKind.WickSnipper, MobKind.Trundler };

        private sealed class Scene
        {
            public World World;
            public Spot Mob;
            public Body Player;
        }

        private static Body PlayerOn(int x, int y) => new Body(x + 0.5f, y + 1, 1, 2);

        // Highest row first. '#' stone, '-' platform, '_' half, 'm' the Mob (its left Spot), 'p' the player's feet.
        private static Scene Draw(params string[] rows)
        {
            var scene = new Scene { World = new World(rows[0].Length, rows.Length) };
            for (int y = 0; y < rows.Length; y++)
                for (int x = 0; x < rows[0].Length; x++)
                {
                    char letter = rows[rows.Length - 1 - y][x];
                    var spot = new Spot(x, y);
                    if (letter == '#')
                        scene.World[spot] = new Block(BlockKind.Stone);
                    if (letter == '-')
                        scene.World[spot] = new Block(BlockKind.Timber, BlockShape.Platform);
                    if (letter == '_')
                        scene.World[spot] = new Block(BlockKind.Stone, BlockShape.Half);
                    if (letter == 'm')
                        scene.Mob = spot;
                    if (letter == 'p')
                        scene.Player = PlayerOn(x, y);
                }
            return scene;
        }

        private static MobWay Way(Scene scene, Mob mob) => MobWalking.Way(scene.World, mob, scene.Mob, scene.Player);

        // Every place it goes to until it goes nowhere. It must come to an end.
        private static List<Spot> Follow(Scene scene, Mob mob)
        {
            var path = new List<Spot> { scene.Mob };
            for (int step = 0; step < 300; step++)
            {
                Spot next = MobWalking.Way(scene.World, mob, path[path.Count - 1], scene.Player).Next;
                if (next == path[path.Count - 1])
                    return path;
                path.Add(next);
            }
            Assert.Fail("It never stops: " + string.Join(" ", path.Take(20)));
            return path;
        }

        [Test]
        public void OnFlatGroundItWalksOneBlockAtATimeUntilItIsBesideThePlayer()
        {
            Scene scene = Draw(
                "..........",
                "..........",
                "m......p..",
                "##########");

            CollectionAssert.AreEqual(Enumerable.Range(0, 7).Select(x => new Spot(x, 1)), Follow(scene, Snipper));
            // Two wide: its right half is beside them one step sooner.
            CollectionAssert.AreEqual(Enumerable.Range(0, 6).Select(x => new Spot(x, 1)), Follow(scene, Trundler));
            Assert.IsTrue(Way(scene, Snipper).Reaches);
        }

        [Test]
        public void ItComesToAPlayerOnItsLeftToo()
        {
            Scene scene = Draw(
                "..........",
                "..........",
                ".p.....m..",
                "##########");

            Assert.AreEqual(new Spot(2, 1), Follow(scene, Snipper).Last());
            Assert.AreEqual(new Spot(2, 1), Follow(scene, Trundler).Last());
        }

        [TestCaseSource(nameof(Walkers))]
        public void ItStepsUpOneAndJumpsTwo(MobKind kind)
        {
            Scene one = Draw(
                "............",
                "............",
                "........p...",
                "......######",
                "############");
            Scene two = Draw(
                "............",
                "............",
                "........p...",
                "......######",
                "m.....######",
                "############");
            one.Mob = new Spot(0, 1);
            two.Mob = new Spot(0, 1);

            Assert.IsTrue(Way(one, Mob.Of(kind)).Reaches);
            Assert.IsTrue(Way(two, Mob.Of(kind)).Reaches);
            Assert.AreEqual(3, Follow(two, Mob.Of(kind)).Last().Y);
        }

        [TestCaseSource(nameof(Walkers))]
        public void ButNotThree(MobKind kind)
        {
            Scene scene = Draw(
                "............",
                "............",
                "........p...",
                "......######",
                "......######",
                "m.....######",
                "############");

            Assert.IsFalse(Way(scene, Mob.Of(kind)).Reaches);
            // It comes to the foot of the wall and stays there.
            Assert.AreEqual(new Spot(6 - Mob.Of(kind).Columns, 1), Follow(scene, Mob.Of(kind)).Last());
        }

        // It drops as deep as near reaches. A way is looked for no further down than that, however deep the player is.
        [TestCaseSource(nameof(Walkers))]
        public void ItLooksAsFarDownAsNearAndNoFurther(MobKind kind)
        {
            Assert.IsTrue(Way(Ledge(20), Mob.Of(kind)).Reaches);
            Assert.AreEqual(20, Follow(Ledge(20), Mob.Of(kind)).Last().Y);
            Assert.IsFalse(Way(Ledge(21), Mob.Of(kind)).Reaches);
        }

        // The Mob on a ledge, and the player so many Blocks lower.
        private static Scene Ledge(int down)
        {
            var world = new World(10, 60);
            for (int x = 0; x < 3; x++)
                world[new Spot(x, 39)] = new Block(BlockKind.Stone);
            for (int x = 0; x < world.Width; x++)
                world[new Spot(x, 39 - down)] = new Block(BlockKind.Stone);
            return new Scene { World = world, Mob = new Spot(0, 40), Player = PlayerOn(6, 40 - down) };
        }

        // Each of these lies outside a World of 20 by 10.
        [TestCaseSource(nameof(Walkers))]
        public void FromAPlaceOutsideTheWorldThereIsNoWay(MobKind kind)
        {
            var world = new World(20, 10);
            for (int x = 0; x < world.Width; x++)
                world[new Spot(x, 0)] = new Block(BlockKind.Stone);

            foreach (Spot outside in new[] { new Spot(-1, 1), new Spot(20, 1), new Spot(5, -1), new Spot(5, 10),
                new Spot(500, 500), new Spot(-500, -500) })
            {
                MobWay way = MobWalking.Way(world, Mob.Of(kind), outside, PlayerOn(outside.X < 10 ? 1 : 18, 1));

                Assert.IsFalse(way.Reaches, $"from {outside.X}, {outside.Y}");
                Assert.AreEqual(outside, way.Next, $"from {outside.X}, {outside.Y}");
            }
        }

        // A level floor with a hole in it, and the Mob to the left of the hole.
        private static Scene Gap(int wide, int deep, int farSideHigher = 0)
        {
            const int left = 6, right = 8;
            var world = new World(left + wide + right, deep + 6);
            for (int y = 0; y < deep; y++)
                for (int x = 0; x < world.Width; x++)
                    if (x < left || x >= left + wide)
                        world[new Spot(x, y)] = new Block(BlockKind.Stone);
            // Raise or lower the far side.
            for (int x = left + wide; x < world.Width; x++)
                for (int up = 0; up < Math.Abs(farSideHigher); up++)
                    world[new Spot(x, farSideHigher > 0 ? deep + up : deep - 1 - up)] =
                        farSideHigher > 0 ? new Block(BlockKind.Stone) : default;
            return new Scene { World = world, Mob = new Spot(1, deep), Player = PlayerOn(left + wide + 3, deep + farSideHigher) };
        }

        [Test]
        public void ItJumpsAGapOfTwo([ValueSource(nameof(Walkers))] MobKind kind, [Values(1, 2)] int wide)
        {
            Scene scene = Gap(wide, deep: 3);

            Assert.IsTrue(Way(scene, Mob.Of(kind)).Reaches);
            List<Spot> path = Follow(scene, Mob.Of(kind));
            Assert.IsTrue(path.All(place => place.Y == 3), "It went into the hole: " + string.Join(" ", path));
        }

        [TestCaseSource(nameof(Walkers))]
        public void AGapOfThreeStopsItAtTheEdge(MobKind kind)
        {
            Scene scene = Gap(3, deep: 3);

            Assert.IsFalse(Way(scene, Mob.Of(kind)).Reaches);
            // Down there it would be nearer to the player, and could not get out again.
            Assert.AreEqual(new Spot(5, 3), Follow(scene, Mob.Of(kind)).Last());
        }

        [TestCaseSource(nameof(Walkers))]
        public void ADitchItCanJumpOutOfDoesNotStopIt(MobKind kind)
        {
            Scene scene = Gap(3, deep: 3);
            for (int x = 6; x < 9; x++)
                scene.World[new Spot(x, 0)] = new Block(BlockKind.Stone);

            Assert.IsTrue(Way(scene, Mob.Of(kind)).Reaches);
        }

        [TestCaseSource(nameof(Walkers))]
        public void ALeapEndsNoHigherThanItBegan(MobKind kind)
        {
            Assert.IsTrue(Way(Gap(2, deep: 4, farSideHigher: -1), Mob.Of(kind)).Reaches);
            Assert.IsFalse(Way(Gap(2, deep: 4, farSideHigher: 1), Mob.Of(kind)).Reaches);
        }

        [TestCaseSource(nameof(Walkers))]
        public void ItWalksOverPlatformsAndHalves(MobKind kind)
        {
            Scene platforms = Draw(
                "............",
                "............",
                "m.........p.",
                "---------###");
            Scene halves = Draw(
                "............",
                "............",
                "m...__....p.",
                "############");

            Assert.IsTrue(Way(platforms, Mob.Of(kind)).Reaches);
            Assert.IsTrue(Way(halves, Mob.Of(kind)).Reaches);
        }

        [TestCaseSource(nameof(Walkers))]
        public void ItDropsThroughAPlatformToAPlayerBelow(MobKind kind)
        {
            // The empty row on top is for its head.
            Scene scene = Draw(
                "..........",
                "..m.......",
                "----------",
                "..........",
                "..........",
                "......p...",
                "##########");

            Assert.IsTrue(Way(scene, Mob.Of(kind)).Reaches);
        }

        [TestCaseSource(nameof(Walkers))]
        public void ItNeedsATunnelTwoHigh(MobKind kind)
        {
            Scene low = Draw(
                "....####....",
                "....####....",
                "....####....",
                "....####....",
                "m.........p.",
                "############");
            Scene high = Draw(
                "....####....",
                "....####....",
                "....####....",
                "............",
                "m.........p.",
                "############");

            Assert.IsFalse(Way(low, Mob.Of(kind)).Reaches);
            Assert.IsTrue(Way(high, Mob.Of(kind)).Reaches);
        }

        [Test]
        public void AHoleOneBlockWideIsTooNarrowForTheTrundler()
        {
            Scene scene = Draw(
                "..........",
                "..........",
                "m.........",
                "####.#####",
                "####.#####",
                "####.#####",
                "####p#####",
                "##########");

            Assert.IsTrue(Way(scene, Snipper).Reaches);
            Assert.IsFalse(Way(scene, Trundler).Reaches);
        }

        [TestCaseSource(nameof(Walkers))]
        public void AWayIsToTheGroundUnderAPlayerInTheAir(MobKind kind)
        {
            Scene scene = Draw(
                "..........",
                "......p...",
                "..........",
                "..........",
                "..........",
                "m.........",
                "##########");

            Assert.IsTrue(Way(scene, Mob.Of(kind)).Reaches);
        }

        [TestCaseSource(nameof(Walkers))]
        public void ABlockPlacedInItsWayCountsAtTheNextStep(MobKind kind)
        {
            Scene scene = Gap(0, deep: 1);
            Assert.IsTrue(Way(scene, Mob.Of(kind)).Reaches);

            for (int y = 1; y <= 3; y++)
                scene.World[new Spot(5, y)] = new Block(BlockKind.Stone);
            Assert.IsFalse(Way(scene, Mob.Of(kind)).Reaches);

            scene.World[new Spot(5, 3)] = default;
            Assert.IsTrue(Way(scene, Mob.Of(kind)).Reaches);
        }

        [TestCaseSource(nameof(Walkers))]
        public void WhenTheGroundUnderItIsDugItFallsAtTheNextStep(MobKind kind)
        {
            var world = new World(30, 20);
            for (int x = 0; x < 30; x++)
                world[new Spot(x, 9)] = new Block(BlockKind.Stone);
            var scene = new Scene { World = world, Mob = new Spot(5, 10), Player = PlayerOn(15, 10) };
            Assert.AreEqual(new Spot(6, 10), Way(scene, Mob.Of(kind)).Next);

            world[new Spot(5, 9)] = default;
            world[new Spot(6, 9)] = default;

            Assert.AreEqual(new Spot(5, 0), Way(scene, Mob.Of(kind)).Next);
        }

        [TestCaseSource(nameof(Walkers))]
        public void AWayIsNotLookedForBeyondWhatIsNear(MobKind kind)
        {
            var world = new World(100, 10);
            var scene = new Scene { World = world, Mob = new Spot(5, 0), Player = PlayerOn(80, 0) };

            Assert.IsFalse(Way(scene, Mob.Of(kind)).Reaches);
            // It comes nearer all the same, and then there is one.
            Assert.AreEqual(80 - Mob.Of(kind).Columns, Follow(scene, Mob.Of(kind)).Last().X);
        }

        // The player's ledge is far below, over nothing: the lowest row looked at is that ledge's, and nobody may walk
        // there on a floor that is only the end of the search.
        [TestCaseSource(nameof(Walkers))]
        public void NoFloorIsImaginedWhereTheSearchEnds(MobKind kind)
        {
            var world = new World(40, 60);
            for (int x = 0; x < 10; x++)
                world[new Spot(x, 39)] = new Block(BlockKind.Stone);
            for (int x = 20; x < 30; x++)
                world[new Spot(x, 9)] = new Block(BlockKind.Stone);
            var scene = new Scene { World = world, Mob = new Spot(2, 40), Player = PlayerOn(25, 10) };

            Assert.IsFalse(Way(scene, Mob.Of(kind)).Reaches);
        }

        // A body rests a hair above the floor. The Platform it stands in is not what it stands on.
        [TestCaseSource(nameof(Walkers))]
        public void APlayerAHairAboveTheFloorStandsOnItAndNotOnAPlatformThere(MobKind kind)
        {
            Scene scene = Draw(
                "..........",
                "..........",
                "m.....-...",
                "##########");
            scene.Player = new Body(6.5f, 2.01f, 1, 2);

            Assert.IsTrue(Way(scene, Mob.Of(kind)).Reaches);
            Assert.AreEqual(1, Follow(scene, Mob.Of(kind)).Last().Y);
        }

        [TestCaseSource(nameof(Walkers))]
        public void APlayerWhoStandsOnAHalfCanBeReached(MobKind kind)
        {
            Scene scene = Draw(
                "............",
                "............",
                "m.......__..",
                "############");
            // Their feet are half a Block up in the Spot of the half.
            scene.Player = new Body(8.5f, 2.5f, 1, 2);

            Assert.IsTrue(Way(scene, Mob.Of(kind)).Reaches);
        }

        [Test]
        public void TheDownpipeDoesNotWalk()
        {
            Scene scene = Gap(0, deep: 1);

            Assert.Throws<ArgumentException>(() => Way(scene, Mob.Of(MobKind.Downpipe)));
        }

        [TestCase(MobKind.Trundler, 3, 5, 4f, 5.6f)]
        [TestCase(MobKind.WickSnipper, 3, 5, 3.5f, 5.8f)]
        [TestCase(MobKind.Downpipe, 3, 5, 3.5f, 5.5f)]
        public void ItsBodyStandsOnTheBottomOfItsSpots(MobKind kind, int x, int y, float middleX, float middleY)
        {
            Mob mob = Mob.Of(kind);

            Body body = mob.BodyAt(new Spot(x, y));

            Assert.AreEqual(middleX, body.X, 0.0001f);
            Assert.AreEqual(middleY, body.Y, 0.0001f);
            Assert.AreEqual(mob.Width, body.Width);
            Assert.AreEqual(mob.Height, body.Height);
            Assert.AreEqual(new Spot(x, y), MobWalking.PlaceOf(mob, body));
        }

        // Moved a little by physics, or resting on a half: still the place it came from, or the one above.
        [Test]
        public void TheSpotsOfABodyAreThoseItMostlyFills()
        {
            Assert.AreEqual(new Spot(3, 5), MobWalking.PlaceOf(Trundler, new Body(4.4f, 5.59f, 1.6f, 1.2f)));
            Assert.AreEqual(new Spot(4, 5), MobWalking.PlaceOf(Trundler, new Body(4.6f, 5.6f, 1.6f, 1.2f)));
            Assert.AreEqual(new Spot(3, 6), MobWalking.PlaceOf(Snipper, new Body(3.5f, 6.3f, 1, 1.6f)));
            // A hair above its row, as physics leaves it.
            Assert.AreEqual(new Spot(3, 5), MobWalking.PlaceOf(Trundler, new Body(4f, 5.61f, 1.6f, 1.2f)));
        }

        [TestCaseSource(nameof(Walkers))]
        public void ABlockIsRefusedWhereItStands(MobKind kind)
        {
            var world = new World(20, 10);
            for (int x = 0; x < 20; x++)
                world[new Spot(x, 0)] = new Block(BlockKind.Stone);
            Mob mob = Mob.Of(kind);
            var mobs = new[] { mob.BodyAt(new Spot(8, 1)) };
            Refusal Place(int x, int y) =>
                Placing.MayPlace(world, new Spot(x, y), BlockKind.Stone, BlockShape.Full, PlayerOn(12, 1), mobs);

            for (int x = 8; x < 8 + mob.Columns; x++)
                Assert.AreEqual(Refusal.SomebodyThere, Place(x, 1));
            Assert.AreEqual(Refusal.None, Place(8 + mob.Columns, 1));
        }

        // The Host's World and a Guest's copy, sent Chunk by Chunk: the same answer.
        [Test]
        public void TheAnswerDependsOnTheBlocksAlone()
        {
            var random = new Random(7);
            for (int round = 0; round < 50; round++)
            {
                Scene host = Rough(random, 70, 40);
                var guest = new World(70, 40);
                foreach (Chunk chunk in host.World.Chunks)
                    guest.Unpack(host.World.Pack(chunk));

                foreach (MobKind kind in Walkers)
                {
                    MobWay here = MobWalking.Way(host.World, Mob.Of(kind), host.Mob, host.Player);
                    MobWay there = MobWalking.Way(guest, Mob.Of(kind), host.Mob, host.Player);
                    Assert.AreEqual(here.Reaches, there.Reaches, $"round {round}");
                    Assert.AreEqual(here.Next, there.Next, $"round {round}");
                }
            }
        }

        private static Scene Rough(Random random, int width, int height)
        {
            var world = new World(width, height);
            int ground = height / 3;
            for (int x = 0; x < width; x++)
            {
                ground = Math.Max(0, Math.Min(height - 4, ground + random.Next(-3, 4)));
                for (int y = 0; y < height; y++)
                {
                    var spot = new Spot(x, y);
                    int roll = random.Next(100);
                    if (y < ground ? roll < 90 : roll < 8)
                        world[spot] = new Block(BlockKind.Stone);
                    else if (roll < 14)
                        world[spot] = new Block(BlockKind.Timber, BlockShape.Platform);
                }
            }
            return new Scene
            {
                World = world,
                Mob = new Spot(random.Next(width), random.Next(height)),
                Player = PlayerOn(random.Next(width), random.Next(height))
            };
        }

        // Against a slow model that says each move over again, in small random Worlds.
        [TestCaseSource(nameof(Walkers))]
        public void ItFindsAWayExactlyWhereThereIsOne(MobKind kind)
        {
            Mob mob = Mob.Of(kind);
            var random = new Random(kind == MobKind.Trundler ? 11 : 12);
            int tried = 0, with = 0;
            while (tried < 400)
            {
                Scene scene = Rough(random, 18, 12);
                if (!MobWalking.CanStand(scene.World, mob, scene.Mob))
                    continue;
                tried++;
                var model = new Model(scene.World, mob.Columns);
                HashSet<Spot> reached = model.From(scene.Mob);
                int column = (int)scene.Player.X;
                int row = model.GroundUnder(column, (int)(scene.Player.Y - 1));
                bool IsThere(Spot place) => place.Y == row && column >= place.X - 1 && column <= place.X + mob.Columns;
                bool should = reached.Any(IsThere);
                string what = $"world {tried}, from {scene.Mob}, to column {column} row {row}";

                Assert.AreEqual(should, Way(scene, mob).Reaches, what);

                List<Spot> path = Follow(scene, mob);
                for (int i = 1; i < path.Count; i++)
                    CollectionAssert.Contains(model.Moves(path[i - 1]), path[i], $"{what}: no such move from {path[i - 1]}");
                if (should)
                {
                    with++;
                    Assert.IsTrue(IsThere(path.Last()), $"{what}: it ends at {path.Last()}");
                }
                else
                    foreach (Spot place in path)
                        Assert.IsTrue(model.From(place).Contains(scene.Mob), $"{what}: no way back from {place}");
            }
            // Both sorts of World were met.
            Assert.That(with, Is.InRange(40, 360));
        }

        private sealed class Model
        {
            private readonly World world;
            private readonly int wide;

            public Model(World world, int wide)
            {
                this.world = world;
                this.wide = wide;
            }

            private bool Carries(Block block) => block.Kind != BlockKind.None && !block.IsOff;
            private bool Stops(Block block) => Carries(block) && block.Shape != BlockShape.Platform;

            private bool IsFree(int x, int y) =>
                Enumerable.Range(0, wide).All(i => !Stops(world[new Spot(x + i, y)]) && !Stops(world[new Spot(x + i, y + 1)]));

            private bool IsCarried(int x, int y) => Enumerable.Range(0, wide).Any(i => Carries(world[new Spot(x + i, y - 1)]));

            public int GroundUnder(int column, int row)
            {
                while (row > 0 && !Carries(world[new Spot(column, row - 1)]))
                    row--;
                return row;
            }

            // Each place is asked for again and again, so its moves are worked out once.
            private readonly Dictionary<Spot, List<Spot>> known = new Dictionary<Spot, List<Spot>>();

            public List<Spot> Moves(Spot from)
            {
                if (!known.TryGetValue(from, out List<Spot> moves))
                    known.Add(from, moves = WorkOut(from).ToList());
                return moves;
            }

            // Up its own column to some height, along that row, and down the other column.
            private IEnumerable<Spot> WorkOut(Spot from)
            {
                int farthest = Math.Max(1, 4 - wide);
                for (int x = Math.Max(0, from.X - farthest); x <= Math.Min(world.Width - 1, from.X + farthest); x++)
                    for (int y = 0; y < world.Height; y++)
                    {
                        int across = Math.Abs(x - from.X), side = Math.Sign(x - from.X);
                        if (x == from.X && y == from.Y || !IsCarried(x, y))
                            continue;
                        if (across > 1 && (across > 4 - wide || y > from.Y
                            || Enumerable.Range(1, across - 1).Any(i => IsCarried(from.X + side * i, from.Y))))
                            continue;
                        bool Clear(int height) =>
                            height >= y
                            && Enumerable.Range(from.Y, height - from.Y + 1).All(row => IsFree(from.X, row))
                            && Enumerable.Range(0, across + 1).All(i => IsFree(from.X + side * i, height))
                            && Enumerable.Range(y, height - y + 1).All(row => IsFree(x, row));
                        if (Enumerable.Range(from.Y, 3).Any(Clear))
                            yield return new Spot(x, y);
                    }
            }

            public HashSet<Spot> From(Spot start)
            {
                var reached = new HashSet<Spot> { start };
                var next = new Queue<Spot>();
                next.Enqueue(start);
                while (next.Count > 0)
                    foreach (Spot to in Moves(next.Dequeue()))
                        if (reached.Add(to))
                            next.Enqueue(to);
                return reached;
            }
        }
    }
}
