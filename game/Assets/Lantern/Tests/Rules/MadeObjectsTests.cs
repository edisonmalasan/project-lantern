using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>What the World maker strewed, as objects, and what is of use near a player.</summary>
    public sealed class MadeObjectsTests
    {
        [Test]
        public void EveryFindOfTheWorldMakerStandsWhereItWasPut([Range(1, 12)] int seed)
        {
            MadeWorld made = WorldMaker.Make((ulong)seed, WorldRecipe.First);
            WorldObjects objects = WorldObjects.Of(made.World, made.Plan);

            Assert.AreEqual(made.Plan.Finds.Count, objects.All.Count());
            foreach (Find find in made.Plan.Finds)
            {
                WorldObject it = objects[find.Spot];
                Assert.AreEqual(find.Kind == FindKind.Bed ? "OldBed" : find.Kind.ToString(), it.Kind.ToString());
                Assert.AreEqual(find.Spot, it.Spot);
                Assert.IsTrue(it.IsOfTheWorld);
                Assert.AreEqual(it.Type.IsAsHighAsMade ? find.Size : it.Type.Height, it.Height, it.ToString());
                foreach (Spot spot in it.Spots)
                    Assert.AreEqual(it.Kind == ObjectKind.StreetLamp, made.World[spot].Kind != BlockKind.None, $"{it}, {spot}");
                Assert.AreEqual(it.Kind == ObjectKind.Chest, it.Chest != null);

                if (it.Type.Hold == Hold.Ground)
                    Assert.IsTrue(objects.IsProtected(new Spot(find.Spot.X, find.Spot.Y - 1)), $"the ground of {it}");
                else if (it.Kind == ObjectKind.PipeMouth)
                    Assert.IsTrue(objects.IsProtected(new Spot(find.Spot.X - 1, find.Spot.Y)) || objects.IsProtected(new Spot(find.Spot.X + 1, find.Spot.Y)), $"the wall of {it}");
                else
                    Assert.AreNotEqual(WallKind.None, made.World[find.Spot].Wall, $"the back wall of {it}");
            }
        }

        [Test]
        public void EveryKindOfFindHasAnObject()
        {
            foreach (FindKind kind in Enum.GetValues(typeof(FindKind)))
            {
                var plan = new WorldPlan();
                plan.Finds.Add(new Find(kind, new Spot(1, 1)));
                Assert.AreEqual(1, WorldObjects.Of(new World(9, 6), plan).All.Count(), kind.ToString());
            }
            var broken = new WorldPlan();
            broken.Finds.Add(new Find((FindKind)99, new Spot(1, 1)));
            Assert.Throws<ArgumentOutOfRangeException>(() => WorldObjects.Of(new World(4, 4), broken));
            Assert.Throws<ArgumentNullException>(() => WorldObjects.Of(new World(4, 4), null));
        }

        [Test]
        public void TheNumbersOfObjectsNeverChange()
        {
            Assert.AreEqual(
                "None=0 Start=1 Tree=2 ScrapHeap=3 Glowbud=4 OldBed=5 Lampcap=6 FlatStone=7 Pot=8 SpareFlame=9 StreetLamp=10 PipeMouth=11 "
                + "Chest=12 Lamp=13 Hook=14 Workbench=15 Forge2=16 Door=17 Table=18 Chair=19 Bed=20 PracticeDummy=21 LampPost=22 "
                + "PaperLantern=23 PearlLamp=24 DinnerBell=25 Popper=26 Crumb=27 Boat=28 AppleTree=29 "
                + "EmptyPlot=30 UnlitLamp=31 Signpost=32 Peg=33 Fir=34 Palm=35 Cactus=36 FrostMint=37 Saltwort=38 MemoryLamp=39 Forge3=40 TurnipLamp=41 ConeLamp=42 ShadeLamp=43 BrewingShelf=45",
                string.Join(" ", Enum.GetValues(typeof(ObjectKind)).Cast<ObjectKind>().Select(kind => $"{kind}={(int)kind}")));
        }

        private static WorldObjects Empty() => new WorldObjects(new World(60, 60));

        // The player's middle is in the middle of the Spot (30, 30).
        private static readonly Body Player = new Body(30.5f, 30.5f, 0.8f, 1.8f);

        [Test]
        public void StationsWithinSixteenBlocksCountToTheirNearestSpot()
        {
            WorldObjects objects = Empty();
            objects.Put(new WorldObject(ItemKind.Workbench, new Spot(47, 30)));
            objects.Put(new WorldObject(ItemKind.Forge2, new Spot(12, 31)));
            objects.Put(new WorldObject(ItemKind.Table, new Spot(33, 30)));
            Assert.IsEmpty(objects.StationsNear(Player), "17 to the right, 17 to the left");

            objects.Put(new WorldObject(ItemKind.Workbench, new Spot(46, 40)));
            Assert.IsEmpty(objects.StationsNear(Player), "too far on a slant");
            objects.Put(new WorldObject(ItemKind.Forge2, new Spot(13, 29)));
            Assert.AreEqual(new[] { ItemKind.Forge2 }, objects.StationsNear(Player).ToArray(), "its right side is 16 away");
            objects.Put(new WorldObject(ItemKind.Workbench, new Spot(30, 46)));
            objects.Put(new WorldObject(ItemKind.Workbench, new Spot(30, 40)));
            Assert.AreEqual(new[] { ItemKind.Forge2, ItemKind.Workbench }, objects.StationsNear(Player).OrderByDescending(kind => kind).ToArray(), "each kind once");
        }

        [Test]
        public void ChestsNearComeWithTheNearestFirst()
        {
            WorldObjects objects = Empty();
            WorldObject Chest(int x, int y)
            {
                var it = new WorldObject(ItemKind.Chest, new Spot(x, y));
                objects.Put(it);
                return it;
            }
            WorldObject far = Chest(46, 30), right = Chest(35, 30), near = Chest(28, 30), above = Chest(30, 35), below = Chest(30, 25);
            Chest(47, 30);
            var found = new WorldObject(ObjectKind.Chest, new Spot(30, 33));
            objects.Put(found);

            Assert.AreEqual(new[] { near.Chest, found.Chest, below.Chest, right.Chest, above.Chest, far.Chest }, objects.ChestsNear(Player).ToArray());
        }

        [Test]
        public void LampsTellTheLight()
        {
            var world = new World(20, 20);
            var objects = new WorldObjects(world);
            objects.Put(new WorldObject(ItemKind.Lamp, new Spot(1, 1)));
            objects.Put(new WorldObject(ItemKind.PearlLamp, new Spot(3, 1)));
            objects.Put(new WorldObject(ItemKind.LampPost, new Spot(5, 1)));
            objects.Put(new WorldObject(ItemKind.PaperLantern, new Spot(7, 1)));
            objects.Put(new WorldObject(ObjectKind.Lampcap, new Spot(9, 1)));
            objects.Put(new WorldObject(ItemKind.Chair, new Spot(11, 1)));
            world[new Spot(13, 1)] = new Block(BlockKind.Stone);
            objects.Put(new WorldObject(ObjectKind.StreetLamp, new Spot(13, 1)));

            var expected = new List<LightSource>
            {
                LightSource.Lamp(new Spot(1, 1)), LightSource.Round(new Spot(3, 1), 18), LightSource.Round(new Spot(5, 3), 12),
                LightSource.Round(new Spot(7, 1), 8), LightSource.Lampcap(new Spot(9, 1))
            };
            Assert.AreEqual(expected, objects.Lights.OrderBy(light => light.At.X).ToList());

            world[new Spot(13, 1)] = default;
            expected.Add(LightSource.Round(new Spot(13, 1), 12));
            Assert.AreEqual(expected, objects.Lights.OrderBy(light => light.At.X).ToList(), "The Street Lamp is dug out.");
        }
    }
}
