using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class SmallGroundTests
    {
        // Stop between steps to compare the maker's answers with the Plan it will save.
        private const BindingFlags Inside = BindingFlags.NonPublic | BindingFlags.Instance;
        private WorldMaker maker;
        private WorldPlan plan;
        private World world;

        [SetUp]
        public void EmptyGround()
        {
            var recipe = new WorldRecipe { Width = 17, Height = 11 };
            maker = (WorldMaker)Activator.CreateInstance(typeof(WorldMaker), Inside, null, new object[] { 1UL, 0, recipe }, null);
            plan = (WorldPlan)typeof(WorldMaker).GetField("plan", Inside).GetValue(maker);
            world = (World)typeof(WorldMaker).GetField("world", Inside).GetValue(maker);
        }

        private object Ask(string name, params object[] args) => typeof(WorldMaker).GetMethod(name, Inside).Invoke(maker, args);

        [Test]
        public void EverySpotAgreesWithTheListAfterEachReservation()
        {
            Area[] areas =
            {
                new Area(1, 2, 4, 3), new Area(4, 3, 3, 5), new Area(-2, -2, 4, 4),
                new Area(15, 9, 5, 4), new Area(16, 0, 1, 1), new Area(0, 10, 1, 1), new Area(19, 3, 2, 3)
            };
            foreach (Area area in areas)
            {
                Ask("Reserve", area, false);
                for (int y = -2; y <= world.Height + 3; y++)
                    for (int x = -2; x <= world.Width + 3; x++)
                    {
                        var spot = new Spot(x, y);
                        Assert.AreEqual(plan.Reserved.Any(place => place.Contains(spot)), Ask("IsReserved", spot), $"{spot} after {area}");
                    }
            }
            CollectionAssert.AreEqual(areas, plan.Reserved);
        }

        [Test]
        public void APlatformLeavesTheHookWhereItWas()
        {
            var hook = new Spot(7, 5);
            Ask("Add", FindKind.Hook, hook, 1);
            Ask("LayPlatform", new Area(6, 5, 3, 1));
            Assert.AreEqual(BlockShape.Platform, world[new Spot(6, 5)].Shape);
            Assert.AreEqual(BlockKind.None, world[hook].Kind);
            Assert.AreEqual(BlockShape.Platform, world[new Spot(8, 5)].Shape);
            Assert.AreEqual(hook, plan.Finds.Single().Spot);
        }

        private const int Left = 720, Right = 783, Ditch = 750;

        // One burrow between two ways down, under a ditch as wide as that of a fallen trunk.
        private void DigUnderADitch(ulong seed, int ditch)
        {
            if (plan.Surface == null || plan.Surface.Length != 2000)
            {
                int attempt = 0;
                SmallPlan small;
                while ((small = SmallPlan.Draw(1, attempt, false, out _)) == null)
                    attempt++;
                maker = (WorldMaker)Activator.CreateInstance(typeof(WorldMaker), Inside, null, new object[] { 1UL, attempt, WorldRecipe.SmallFor(small) }, null);
                plan = (WorldPlan)typeof(WorldMaker).GetField("plan", Inside).GetValue(maker);
                world = (World)typeof(WorldMaker).GetField("world", Inside).GetValue(maker);
                plan.Surface = Enumerable.Repeat(420, 2000).ToArray();
                plan.Entrances.Add(new Area(Left, 420, 4, 1));
                plan.Entrances.Add(new Area(Right - 3, 420, 4, 1));
            }
            for (int i = 0; i < 8; i++)
                plan.Surface[Ditch + i] = i == 0 || i == 7 ? (420 + ditch) / 2 : ditch;
            for (int x = Left; x <= Right; x++)
                for (int y = 400; y <= 420; y++)
                    world[new Spot(x, y)] = y <= plan.Surface[x] ? new Block(BlockKind.MeadowSoil, wall: WallKind.Stone) : default;
            typeof(WorldMaker).GetField("burrowFloor", Inside).SetValue(maker, new int[2000]);
            Ask("DigBurrow", new Chance(seed, 0, 45), new Area(Left - 10, 410, 100, 1), new List<int[]>(), new List<Area>());
        }

        [Test]
        public void ABurrowGoesLowerWhereTheGroundSinks()
        {
            int high = 0;
            for (ulong seed = 1; seed <= 20; seed++)
            {
                DigUnderADitch(seed, 416);
                for (int x = Left; x <= Right; x++)
                {
                    int[] air = Enumerable.Range(400, plan.Surface[x] - 399).Where(y => world[new Spot(x, y)].Kind == BlockKind.None).ToArray();
                    Assert.AreEqual(3, air.Length, $"seed {seed}, column {x}");
                    Assert.That(air[0], Is.InRange(411, 413), $"seed {seed}, column {x}");
                    Assert.GreaterOrEqual(plan.Surface[x] - air[2], 2, $"seed {seed}, column {x}");
                    high += air[0] == 413 ? 1 : 0;
                }
            }
            Assert.Greater(high, 100, "Elsewhere it goes as high as it may.");
        }

        [Test]
        public void WhereNoBurrowHasRoomTheAttemptIsOver()
        {
            Exception why = Assert.Throws<TargetInvocationException>(() => DigUnderADitch(1, 414)).InnerException;
            Assert.AreEqual("no room for ground above a burrow", why.Message);
        }
    }
}
