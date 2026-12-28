using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // Ticket 2J-1. Check the Resident's actual search, independently of the player's jump
    // check in WorldCheck and before implementing the thread that wakes Peg.
    public sealed class PegRouteTests
    {
        private const BindingFlags Instance = BindingFlags.Instance | BindingFlags.NonPublic;
        private const BindingFlags Shared = BindingFlags.Static | BindingFlags.NonPublic;
        private static readonly Type Ways = typeof(World).Assembly.GetType("Lantern.Rules.ResidentWays", true);

        [Test]
        public void PegCanWalkToTheFirstLampAfterOnlyTheTwoTimberBlocksAreDug()
        {
            int longest = 0, longestSeed = 0;
            var failed = new List<int>();
            var details = new List<string>();
            var examples = new Dictionary<string, string>();
            var stages = new List<string>();
            for (int seed = 1; seed <= 100; seed++)
            {
                // This test digs. Never edit the Worlds shared by the maker's other tests.
                MadeWorld made = WorldMaker.Make((ulong)seed, WorldRecipe.Larger);
                Assert.NotNull(made.World, $"seed {seed} was not made");
                World world = made.World;
                WorldPlan plan = made.Plan;
                WorldObjects objects = WorldObjects.Of(world, plan);
                Spot peg = plan.Finds.Single(it => it.Kind == FindKind.Peg).Spot;
                Assert.AreEqual(ObjectKind.Peg, objects[peg]?.Kind, $"seed {seed}");
                Area cellar = plan.Reserved.Find(area => area.Contains(peg));
                int door = world[new Spot(cellar.X, peg.Y)].Kind == BlockKind.Timber ? cellar.X : cellar.Right;
                for (int up = 0; up < 2; up++)
                {
                    var at = new Spot(door, peg.Y + up);
                    Assert.AreEqual(BlockKind.Timber, world[at].Kind, $"seed {seed}, door at {at}");
                    world[at] = world[at].Dug();
                }

                // Use the internal pathfinder and the same choice of destination as WorldHost.WayToLamp.
                object ways = Activator.CreateInstance(Ways, Instance, null, new object[] { world, peg }, null);
                bool CanStand(Spot at) =>
                    (bool)Ways.GetMethod("Stands", Shared).Invoke(null, new object[] { world, at })
                    && Ways.GetMethod("Distance", Instance).Invoke(ways, new object[] { at }) != null;
                var goal = (Spot?)Ways.GetMethod("ByLamp", Shared).Invoke(null,
                    new object[] { plan, objects, (Func<Spot, bool>)CanStand });
                if (!goal.HasValue)
                {
                    failed.Add(seed);
                    var reached = (Dictionary<Spot, (Spot From, int Steps)>)Ways.GetField("reached", Instance).GetValue(ways);
                    Spot highest = reached.Keys.OrderByDescending(at => at.Y).ThenBy(at => Math.Abs(at.X - plan.Start.X)).First();
                    var outside = new Spot(door + Math.Sign(door - peg.X), peg.Y);
                    Area shaft = plan.Ways.First(way => way.IsShaft && way.Space.Contains(outside)).Space;
                    string stage = !reached.ContainsKey(outside) ? "inside cellar"
                        : highest.Y <= shaft.Top ? "in cellar shaft"
                        : highest.Y < plan.Start.Y ? "above cellar shaft, below start row" : "at or above start row";
                    stages.Add(stage);
                    details.Add($"{seed} from {peg}, door {door}, reached columns {reached.Keys.Min(at => at.X)}" +
                        $" to {reached.Keys.Max(at => at.X)}, highest {highest}, shaft top {shaft.Top}");
                    if (!examples.ContainsKey(stage))
                        examples.Add(stage, $"Seed {seed} ({stage}) " + Map(world, reached.Keys.ToHashSet(), highest));
                    continue;
                }

                var path = (Stack<Spot>)Ways.GetMethod("To", Instance).Invoke(ways, new object[] { goal.Value });
                int length = path.Count;
                Spot feet = peg;
                while (path.Count > 0)
                {
                    Spot next = path.Pop();
                    Assert.IsTrue((bool)Ways.GetMethod("CanStep", Shared).Invoke(null, new object[] { world, feet, next }),
                        $"seed {seed}, from {feet} to {next}");
                    feet = next;
                }
                Assert.AreEqual(goal.Value, feet);
                if (length > longest)
                    (longest, longestSeed) = (length, seed);
            }
            string report = $"Peg reached the lamp in {100 - failed.Count}/100 Larger Worlds. " +
                (longest == 0 ? "No complete route." : $"Longest {longest} steps on seed {longestSeed}.");
            WorldMessagesTests.Measured(report);
            if (failed.Count > 0)
                Assert.Fail($"{report}\nFailed seeds {string.Join(", ", failed)}\n" +
                    string.Join("\n", stages.GroupBy(s => s).Select(group => $"{group.Count()} {group.Key}")) + "\n" +
                    string.Join("\n", examples.Values) + "\n" + string.Join("\n", details));
        }

        private static string Map(World world, HashSet<Spot> reached, Spot top)
        {
            string map = $"near {top}. # solid, - platform, o reachable feet, + reachable platform\n";
            for (int y = top.Y + 6; y >= top.Y - 8; y--)
            {
                map += $"{y} ";
                for (int x = top.X - 20; x <= top.X + 20; x++)
                {
                    var at = new Spot(x, y);
                    Block block = world[at];
                    bool platform = block.Shape == BlockShape.Platform && !block.IsOff;
                    map += reached.Contains(at) ? platform ? '+' : 'o'
                        : platform ? '-' : block.Kind == BlockKind.None || block.IsOff ? '.' : '#';
                }
                map += "\n";
            }
            return map;
        }
    }
}
