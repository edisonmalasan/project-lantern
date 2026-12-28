using System;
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
    }
}
