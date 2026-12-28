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
        public void PegCanLeaveTheCellarAndGetHomeAfterOnlyTheTwoTimberBlocksAreDug()
        {
            int longest = 0, longestSeed = 0;
            var failed = new List<int>();
            int waits = 0;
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

                object ways = Activator.CreateInstance(Ways, Instance, null, new object[] { world, peg }, null);
                var route = ((Spot? Walk, bool Wait, Spot? Arrival))Ways.GetMethod("PegRoute", Instance)
                    .Invoke(ways, new object[] { world, plan, objects, (Func<Spot, bool>)(_ => true) });
                Spot? goal = route.Walk;
                bool Stands(Spot at) => (bool)Ways.GetMethod("Stands", Shared).Invoke(null, new object[] { world, at });
                Spot lamp = plan.Finds.Single(it => it.Kind == FindKind.Lamp && it.Spot.Y == plan.Start.Y
                    && Math.Abs(it.Spot.X - plan.Start.X) <= 6).Spot;
                if (goal == null || cellar.Contains(goal.Value) || !Stands(goal.Value)
                    || route.Arrival is not Spot end || !Stands(end) || end.Y != lamp.Y || Math.Abs(end.X - lamp.X) != 1)
                {
                    failed.Add(seed);
                    continue;
                }
                var reached = (Dictionary<Spot, (Spot From, int Steps)>)Ways.GetField("reached", Instance).GetValue(ways);
                bool whole = new[] { -1, 1 }.Any(dx => {
                    var at = new Spot(lamp.X + dx, lamp.Y);
                    return Stands(at) && reached.ContainsKey(at);
                });
                Assert.AreEqual(!whole, route.Wait, $"seed {seed}");
                if (whole)
                    Assert.AreEqual(end, goal.Value);
                else
                {
                    waits++;
                    Spot nearest = reached.Keys.Where(at => !cellar.Contains(at) && Stands(at))
                        .OrderBy(at => Math.Abs(at.X - lamp.X) + Math.Abs(at.Y - lamp.Y))
                        .ThenBy(at => reached[at].Steps).ThenBy(at => at.X).ThenBy(at => at.Y).First();
                    Assert.AreEqual(nearest, goal.Value, $"seed {seed}");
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
            string report = $"Peg has a way home in {100 - failed.Count}/100 Larger Worlds. " +
                $"{waits} wait. Longest walk {longest} steps on seed {longestSeed}.";
            WorldMessagesTests.Measured(report);
            Assert.IsEmpty(failed, $"{report} Failed seeds {string.Join(", ", failed)}");
        }
    }
}
