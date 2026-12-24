using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>A thousand small Worlds with holes, walls, doors and lamps that come and go (#47, part 5).</summary>
    public sealed class FallingRandomTests
    {
        private const int Width = 30, Height = 24, EachSeed = 100;

        [Test]
        public void WhoeverWakesOrGetsUpHasRoomAndCanGoOn([Range(1, 10)] int seed)
        {
            var random = new Random(seed);
            int woke = 0, gotUp = 0;
            for (int i = 0; i < EachSeed; i++)
            {
                World world = Made(random);
                var objects = new WorldObjects(world);
                var lamps = new LastLamps();
                Guid wren = Guid.NewGuid();
                Strew(random, world, objects, lamps, wren);
                Change(random, world, objects, 40);
                Spot[] good = All.Where(spot => Places.IsGood(world, objects, spot)).ToArray();
                if (good.Length == 0)
                    continue;

                Body up = Waking.Place(world, objects, lamps.Of(wren), Places.Wide, Places.High);
                CollectionAssert.Contains(good, Places.Feet(up), $"World {i}: woke at {Places.Feet(up)}");
                Assert.AreEqual(Places.Standing(Places.Feet(up).X, Places.Feet(up).Y), up);
                woke++;

                // The friend is anywhere with room, also over a hole. Their last safe ground may have changed since.
                Spot[] free = All.Where(spot => Places.HasRoom(world, objects, spot) && Places.CanGoOn(world, objects, spot)).ToArray();
                Spot friend = free[random.Next(free.Length)], safe = good[random.Next(good.Length)];
                if (random.Next(3) == 0 && safe != friend && safe != new Spot(friend.X, friend.Y + 1) && objects[safe] == null)
                    world[safe] = new Block(BlockKind.Stone);
                if (!Places.HasRoom(world, objects, friend) || !Places.CanGoOn(world, objects, friend))
                    continue;
                Spot feet = Places.Feet(GettingUp.Place(world, objects, Places.Standing(friend.X, friend.Y), Places.Standing(safe.X, safe.Y), Places.Wide, Places.High));
                string where = $"World {i}: friend at {friend}, safe at {safe}, got up at {feet}";
                Assert.IsTrue(Places.HasRoom(world, objects, feet) && Places.CanGoOn(world, objects, feet), where);
                if (feet != friend)
                {
                    Assert.LessOrEqual(Places.Drop(world, feet), 3, where);
                    Assert.LessOrEqual(Places.Away(feet, Places.Drop(world, friend) <= 3 ? friend : safe), 12.001f, where);
                }
                gotUp++;
            }
            Assert.Greater(woke, EachSeed * 9 / 10, "Otherwise nothing was tried.");
            Assert.Greater(gotUp, EachSeed * 8 / 10, "Otherwise nothing was tried.");
        }

        private static readonly Spot[] All = Enumerable.Range(0, Width * Height).Select(i => new Spot(i % Width, i / Width)).ToArray();

        private static World Made(Random random)
        {
            var world = new World(Width, Height);
            int fullness = random.Next(20, 80);
            foreach (Spot spot in All)
                if (random.Next(100) < fullness)
                    world[spot] = Any(random);
            for (int hole = random.Next(6); hole > 0; hole--)
            {
                int x = random.Next(Width - 6), y = random.Next(Height - 8);
                Places.Fill(world, x, y, x + random.Next(6), y + random.Next(8), default);
            }
            return world;
        }

        private static Block Any(Random random) => random.Next(12) switch
        {
            0 => new Block(BlockKind.Frame),
            1 => new Block(BlockKind.Timber, BlockShape.Platform),
            2 => new Block(BlockKind.Stone, BlockShape.Half),
            3 => new Block(BlockKind.Stone, BlockShape.RisesLeft),
            4 => new Block(BlockKind.Stone).Switched(true),
            _ => new Block(BlockKind.Stone)
        };

        private static void Strew(Random random, World world, WorldObjects objects, LastLamps lamps, Guid wren)
        {
            ObjectKind[] kinds = { ObjectKind.Lamp, ObjectKind.Bed, ObjectKind.PaperLantern, ObjectKind.Door, ObjectKind.LampPost, ObjectKind.Chair };
            for (int i = 0; i < 12; i++)
            {
                var it = new WorldObject(kinds[random.Next(kinds.Length)], new Spot(random.Next(Width - 2), random.Next(Height - 3)));
                if (it.Spots.Any(spot => objects[spot] != null))
                    continue;
                foreach (Spot spot in it.Spots)
                    world[spot] = default;
                objects.Put(it);
                if (random.Next(3) > 0)
                    lamps.Touch(wren, world, it);
            }
            // One that is not there any more.
            lamps.Touch(wren, world, new WorldObject(ObjectKind.Lamp, new Spot(random.Next(Width), random.Next(Height))));
        }

        private static void Change(Random random, World world, WorldObjects objects, int times)
        {
            for (int i = 0; i < times; i++)
            {
                Spot spot = All[random.Next(All.Length)];
                if (objects[spot] == null)
                    world[spot] = random.Next(2) == 0 ? default : Any(random);
            }
        }
    }
}
