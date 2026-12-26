using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>Where objects stand, and what they protect. Drawings: the highest row first, # stone, - platform, w a back wall.</summary>
    public sealed class WorldObjectsTests
    {
        private static readonly Body[] Nobody = new Body[0];
        private World world;
        private WorldObjects objects;

        private void Draw(params string[] rows)
        {
            world = new World(rows[0].Length, rows.Length);
            for (int x = 0; x < world.Width; x++)
                for (int y = 0; y < world.Height; y++)
                    world[new Spot(x, y)] = rows[rows.Length - 1 - y][x] switch
                    {
                        '#' => new Block(BlockKind.Stone),
                        '-' => new Block(BlockKind.Timber, BlockShape.Platform),
                        'w' => new Block(BlockKind.None, wall: WallKind.Stone),
                        _ => default
                    };
            objects = new WorldObjects(world);
        }

        // Close to everything in these small drawings, and in the way of nothing.
        private static Body Near(int x, int y) => new Body(x + 0.5f, y + 0.5f, 0.1f, 0.1f);

        private Refusal MayPlace(ObjectKind kind, int x, int y) => objects.MayPlace(kind, new Spot(x, y), Near(x + 3, y), Nobody);

        [TestCase(ObjectKind.Chest, 1, 1)]
        [TestCase(ObjectKind.Chair, 1, 1)]
        [TestCase(ObjectKind.PracticeDummy, 1, 1)]
        [TestCase(ObjectKind.Lamp, 1, 1)]
        [TestCase(ObjectKind.PearlLamp, 1, 1)]
        [TestCase(ObjectKind.DinnerBell, 1, 1)]
        [TestCase(ObjectKind.Popper, 1, 1)]
        [TestCase(ObjectKind.Workbench, 2, 1)]
        [TestCase(ObjectKind.Table, 2, 1)]
        [TestCase(ObjectKind.Bed, 2, 1)]
        [TestCase(ObjectKind.Forge2, 2, 2)]
        [TestCase(ObjectKind.Forge3, 2, 2)]
        [TestCase(ObjectKind.LampPost, 1, 3)]
        public void WhatStandsNeedsItsRoomAndGroundUnderItsWholeWidth(ObjectKind kind, int width, int height)
        {
            string[] rows = Enumerable.Repeat("........", 6).Append("########").ToArray();
            Draw(rows);
            Assert.AreEqual(Refusal.None, MayPlace(kind, 2, 1));
            Assert.AreEqual(Refusal.NothingToHoldOn, MayPlace(kind, 2, 2), "in the air");

            for (int x = 2; x < 2 + width; x++)
            {
                Draw(rows);
                world[new Spot(x, 0)] = default;
                Assert.AreEqual(Refusal.NothingToHoldOn, MayPlace(kind, 2, 1), $"a hole at {x}");
                for (int y = 1; y <= height; y++)
                {
                    Draw(rows);
                    world[new Spot(x, y)] = new Block(BlockKind.Stone);
                    Assert.AreEqual(Refusal.Taken, MayPlace(kind, 2, 1), $"a Block at {x}, {y}");
                }
            }

            Draw(rows);
            world[new Spot(1, 1)] = world[new Spot(2 + width, 1)] = world[new Spot(2, 1 + height)] = new Block(BlockKind.Stone);
            Assert.AreEqual(Refusal.None, MayPlace(kind, 2, 1), "between Blocks");
        }

        [Test]
        public void APlatformIsGround()
        {
            Draw("....", "....", ".--.", "....");
            Assert.AreEqual(Refusal.None, MayPlace(ObjectKind.Workbench, 1, 2));
        }

        [Test]
        public void ADoorNeedsGroundAndABlockAboveIt()
        {
            Draw(".###", "....", "....", "##.#");
            Assert.AreEqual(Refusal.None, MayPlace(ObjectKind.Door, 1, 1));
            Assert.AreEqual(Refusal.NothingToHoldOn, MayPlace(ObjectKind.Door, 0, 1), "nothing above");
            Assert.AreEqual(Refusal.NothingToHoldOn, MayPlace(ObjectKind.Door, 2, 1), "nothing below");
            world[new Spot(1, 3)] = new Block(BlockKind.Timber, BlockShape.Platform);
            Assert.AreEqual(Refusal.NothingToHoldOn, MayPlace(ObjectKind.Door, 1, 1), "a platform above");
        }

        [Test]
        public void APaperLanternHangsFromABlockAbove()
        {
            Draw(".#-", "...", "...", "###");
            Assert.AreEqual(Refusal.None, MayPlace(ObjectKind.PaperLantern, 1, 2));
            Assert.AreEqual(Refusal.NothingToHoldOn, MayPlace(ObjectKind.PaperLantern, 0, 2));
            Assert.AreEqual(Refusal.NothingToHoldOn, MayPlace(ObjectKind.PaperLantern, 2, 2), "from a platform");
            Assert.AreEqual(Refusal.NothingToHoldOn, MayPlace(ObjectKind.PaperLantern, 1, 1), "standing on ground");
        }

        [TestCase(1, 2)]
        [TestCase(3, 2)]
        [TestCase(2, 1)]
        [TestCase(2, 3)]
        public void AHookHoldsOnToABlockOnAnySide(int x, int y)
        {
            Draw(".....", ".....", ".....", ".....", ".....");
            Assert.AreEqual(Refusal.NothingToHoldOn, MayPlace(ObjectKind.Hook, 2, 2));
            world[new Spot(x, y)] = new Block(BlockKind.Timber, BlockShape.Platform);
            Assert.AreEqual(Refusal.NothingToHoldOn, MayPlace(ObjectKind.Hook, 2, 2), "only a platform");
            world[new Spot(x, y)] = new Block(BlockKind.Stone);
            Assert.AreEqual(Refusal.None, MayPlace(ObjectKind.Hook, 2, 2));
        }

        [Test]
        public void AHookHoldsOnToABackWall()
        {
            Draw("...", ".w.", "...");
            Assert.AreEqual(Refusal.None, MayPlace(ObjectKind.Hook, 1, 1));
        }

        [Test]
        public void NoTwoObjectsShareASpot()
        {
            Draw("......", "......", "######");
            objects.Put(new WorldObject(ItemKind.Workbench, new Spot(2, 1)));

            Assert.AreEqual(Refusal.Taken, MayPlace(ObjectKind.Chest, 2, 1));
            Assert.AreEqual(Refusal.Taken, MayPlace(ObjectKind.Chest, 3, 1));
            Assert.AreEqual(Refusal.Taken, MayPlace(ObjectKind.Table, 1, 1));
            Assert.AreEqual(Refusal.None, MayPlace(ObjectKind.Chest, 1, 1));
            Assert.AreEqual(Refusal.None, MayPlace(ObjectKind.Chest, 4, 1));
            Assert.Throws<ArgumentException>(() => objects.Put(new WorldObject(ItemKind.Table, new Spot(1, 1))));
            Assert.IsNull(objects[new Spot(1, 1)], "Nothing of it was put.");
            Assert.AreEqual(1, objects.All.Count());
            Assert.AreSame(objects[new Spot(2, 1)], objects[new Spot(3, 1)]);
        }

        [Test]
        public void NothingStandsOverTheEdgeOfTheWorld()
        {
            Draw("...", "###");
            Assert.AreEqual(Refusal.Protected, objects.MayPlace(ObjectKind.Table, new Spot(2, 1), Near(1, 1), Nobody));
            Assert.Throws<ArgumentException>(() => objects.Put(new WorldObject(ItemKind.Table, new Spot(2, 1))));
        }

        [Test]
        public void ReachGoesToTheNearestSpotOfTheObject()
        {
            Draw(new string('.', 20), new string('.', 20), new string('#', 20));
            var spot = new Spot(10, 1);
            Assert.AreEqual(Refusal.None, objects.MayPlace(ObjectKind.Chest, spot, new Body(15.5f, 1.5f, 1, 1), Nobody));
            Assert.AreEqual(Refusal.TooFar, objects.MayPlace(ObjectKind.Chest, spot, new Body(15.6f, 1.5f, 1, 1), Nobody));
            Assert.AreEqual(Refusal.None, objects.MayPlace(ObjectKind.Workbench, spot, new Body(16.5f, 1.5f, 1, 1), Nobody));
            Assert.AreEqual(Refusal.TooFar, objects.MayPlace(ObjectKind.Workbench, spot, new Body(16.6f, 1.5f, 1, 1), Nobody));
        }

        [Test]
        public void OnlyADoorNeedsTheSpotsFreeOfBodies()
        {
            Draw("####", "....", "....", "####");
            var head = new Body(1.5f, 2.9f, 0.8f, 0.8f);
            Assert.AreEqual(Refusal.SomebodyThere, objects.MayPlace(ObjectKind.Door, new Spot(1, 1), Near(3, 1), new[] { head }));
            Assert.AreEqual(Refusal.SomebodyThere, objects.MayPlace(ObjectKind.Door, new Spot(1, 1), head, Nobody), "the player");
            Assert.AreEqual(Refusal.None, objects.MayPlace(ObjectKind.Door, new Spot(2, 1), head, Nobody), "beside it");
            Assert.AreEqual(Refusal.None, objects.MayPlace(ObjectKind.Chest, new Spot(1, 1), new Body(1.5f, 1.5f, 0.8f, 0.8f), Nobody));
        }

        [TestCase(ObjectKind.None)]
        [TestCase(ObjectKind.Start)]
        [TestCase(ObjectKind.Tree)]
        [TestCase(ObjectKind.OldBed)]
        [TestCase((ObjectKind)200)]
        public void WhatHasNoItemCannotBePlaced(ObjectKind kind)
        {
            Draw("...", "...", "###");
            Assert.AreEqual(Refusal.CannotBePlaced, MayPlace(kind, 1, 1));
        }

        [Test]
        public void EveryItemThatPlacesAnObjectHasOneAndNoOther()
        {
            foreach (ItemKind item in Enum.GetValues(typeof(ItemKind)).Cast<ItemKind>().Skip(1))
                Assert.AreEqual(Item.Of(item).PlacesObject, ObjectType.Of(item) != null, item.ToString());
            foreach (ObjectKind kind in Enum.GetValues(typeof(ObjectKind)).Cast<ObjectKind>().Skip(1))
                Assert.AreEqual(kind, ObjectType.Of(kind).Kind);
        }

        [Test]
        public void NoBlockGoesIntoAnObject()
        {
            Draw("....", "....", "....", "####");
            objects.Put(new WorldObject(ItemKind.Forge2, new Spot(1, 1)));

            foreach (Spot spot in new[] { new Spot(1, 1), new Spot(2, 1), new Spot(1, 2), new Spot(2, 2) })
            {
                Assert.IsTrue(objects.IsProtected(spot), spot.ToString());
                Assert.AreEqual(Refusal.Protected, Placing.MayPlace(world, spot, BlockKind.Stone, BlockShape.Full, Near(0, 3), Nobody, objects.IsProtected));
            }
            Assert.IsFalse(objects.IsProtected(new Spot(3, 1)));
            Assert.IsFalse(objects.IsProtected(new Spot(1, 3)));
        }

        // What stands at (1, 1), and whether the Blocks at (1, 0) and (2, 0) may not be dug.
        [TestCase(ItemKind.Chest, true, false)]
        [TestCase(ItemKind.Workbench, false, false)]
        [TestCase(ItemKind.Lamp, false, false)]
        public void OnlyAChestOfAPlayerProtectsItsGround(ItemKind item, bool under, bool beside)
        {
            Draw("....", "....", "####");
            objects.Put(new WorldObject(item, new Spot(1, 1)));

            Assert.AreEqual(under, objects.IsProtected(new Spot(1, 0)));
            Assert.AreEqual(beside, objects.IsProtected(new Spot(2, 0)));
            Assert.IsFalse(objects.IsProtected(new Spot(0, 0)));
        }

        [Test]
        public void WhatTheWorldSetProtectsWhatCarriesIt([Values(ObjectKind.Tree, ObjectKind.Pot, ObjectKind.Lamp, ObjectKind.Start, ObjectKind.Chest, ObjectKind.UnlitLamp)] ObjectKind kind)
        {
            Draw(".#.", ".#.", "#.#", "###");
            objects.Put(new WorldObject(kind, new Spot(1, 1)));

            Assert.IsTrue(objects.IsProtected(new Spot(1, 0)));
            Assert.IsFalse(objects.IsProtected(new Spot(0, 1)), "at its side");
            Assert.IsFalse(objects.IsProtected(new Spot(1, kind == ObjectKind.Start ? 3 : 2)), "over it");
        }

        [Test]
        public void NobodyDigsOrBuildsOnTheEmptyPlot()
        {
            string air = new string('.', 10);
            Draw(air, air, air, air, air, air, air, new string('#', 10));
            objects.Put(new WorldObject(ObjectKind.EmptyPlot, new Spot(1, 1)));
            for (int x = 0; x < 10; x++)
                for (int y = 0; y < 8; y++)
                {
                    bool isPlot = x >= 1 && x <= 8 && y <= 5;
                    Assert.AreEqual(isPlot, objects.IsProtected(new Spot(x, y)), $"{x}, {y}");
                    if (y > 0)
                        Assert.AreEqual(!isPlot, objects.IsFree(new Spot(x, y)), $"{x}, {y}");
                }
            Assert.AreEqual(Refusal.Taken, MayPlace(ObjectKind.Chest, 4, 1));
            Assert.AreEqual(Refusal.None, MayPlace(ObjectKind.Chest, 9, 1));
        }

        [Test]
        public void ATreeIsAsHighAsItWasMade()
        {
            Draw("...", "...", "...", "...", "###");
            objects.Put(new WorldObject(ObjectKind.Tree, new Spot(1, 1), 3));

            Assert.IsNotNull(objects[new Spot(1, 3)]);
            Assert.IsNull(objects[new Spot(1, 4)]);
            foreach (ObjectKind kind in Enum.GetValues(typeof(ObjectKind)).Cast<ObjectKind>().Skip(1))
                if (kind == ObjectKind.Tree || kind == ObjectKind.Fir || kind == ObjectKind.Palm || kind == ObjectKind.Cactus)
                    Assert.AreEqual(5, new WorldObject(kind, default, 5).Height, kind.ToString());
                else
                    Assert.Throws<ArgumentOutOfRangeException>(() => new WorldObject(kind, default, 2), kind.ToString());
            Assert.Throws<ArgumentOutOfRangeException>(() => new WorldObject(ObjectKind.Tree, default, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => new WorldObject(ObjectKind.Tree, default, 33));
        }

        [Test]
        public void AFixedHookOnTheBackWallProtectsNothingAndOneWithoutAWallEveryBlockThatHoldsIt()
        {
            Draw(".#.", "#w#", ".#.");
            objects.Put(new WorldObject(ObjectKind.Hook, new Spot(1, 1)));
            Spot[] around = { new Spot(1, 0), new Spot(1, 2), new Spot(0, 1), new Spot(2, 1) };
            Assert.IsFalse(around.Any(objects.IsProtected));

            Draw(".#.", "#.-", ".#.");
            objects.Put(new WorldObject(ObjectKind.Hook, new Spot(1, 1)));
            Assert.AreEqual(new[] { true, true, true, false }, around.Select(objects.IsProtected).ToArray(), "not the platform");
        }

        [Test]
        public void APipeMouthProtectsTheWallItComesOutOf()
        {
            Draw(".#.", "#.-", ".#.");
            objects.Put(new WorldObject(ObjectKind.PipeMouth, new Spot(1, 1)));

            Assert.IsTrue(objects.IsProtected(new Spot(0, 1)));
            Assert.IsFalse(objects.IsProtected(new Spot(2, 1)), "a platform");
            Assert.IsFalse(objects.IsProtected(new Spot(1, 0)));
            Assert.IsFalse(objects.IsProtected(new Spot(1, 2)));
        }

        [Test]
        public void ABlockMayBePutIntoAPipeMouthButNoFurniture()
        {
            Draw("....", "#...", "####");
            var mouth = new Spot(1, 1);
            objects.Put(new WorldObject(ObjectKind.PipeMouth, mouth));
            Assert.IsFalse(objects.IsProtected(mouth));
            Assert.AreEqual(Refusal.Taken, MayPlace(ObjectKind.Chair, 1, 1));

            world[mouth] = new Block(BlockKind.Stone);
            Assert.IsFalse(objects.IsProtected(mouth), "The Block may be dug out again.");
            Assert.IsTrue(objects.IsProtected(new Spot(0, 1)), "the wall that carries it");
            Assert.AreEqual(ObjectKind.PipeMouth, objects[mouth].Kind);
        }

        [Test]
        public void WhatIsSwitchedOffIsNoGround()
        {
            Draw("....", "....", "####");
            world[new Spot(1, 0)] = world[new Spot(1, 0)].Switched(true);

            Assert.AreEqual(Refusal.NothingToHoldOn, MayPlace(ObjectKind.Chair, 1, 1));
            world[new Spot(1, 0)] = world[new Spot(1, 0)].Switched(false);
            Assert.AreEqual(Refusal.None, MayPlace(ObjectKind.Chair, 1, 1));
        }

        [Test]
        public void TheStreetLampIsDugOutOfItsBlockAndThenKeepsItsPlace()
        {
            Draw("###", "###", "###");
            objects.Put(new WorldObject(ObjectKind.StreetLamp, new Spot(1, 1)));

            Assert.IsFalse(objects.IsProtected(new Spot(1, 1)), "the Block it lies in");
            Assert.IsTrue(objects.IsProtected(new Spot(1, 0)));
            world[new Spot(1, 1)] = world[new Spot(1, 1)].Dug();
            Assert.IsTrue(objects.IsProtected(new Spot(1, 1)), "No Block goes there again.");
        }
    }
}
