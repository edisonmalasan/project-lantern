using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class TempLedgeTests
    {
        [Test] public void LedgeOld() => Look(14, 14);
        [Test] public void LedgeA() => Look(1, 500);
        [Test] public void LedgeB() => Look(501, 1000);

        private static void Look(int from, int to)
        {
            const BindingFlags inside = BindingFlags.NonPublic | BindingFlags.Instance;
            int plans = 0;
            var lines = new List<string>();
            Parallel.For(from, to + 1, new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount }, seed =>
            {
                WorldRecipe recipe = WorldRecipe.Small;
                recipe.MirrorSmall = false;
                MadeWorld made = WorldMaker.Make((ulong)seed, recipe);
                var text = new StringBuilder();
                foreach (string failure in made.Failures.Where(one => !one.Contains("would cut") && !one.Contains("there is no room")))
                {
                    text.AppendLine($"SEED {seed}: {failure}");
                    int at = failure.IndexOf("C16: no way to stand on (");
                    if (at < 0)
                        continue;
                    int attempt = int.Parse(failure.Split(' ')[1].TrimEnd(':'));
                    string[] spot = failure.Substring(at + 25).Split(')')[0].Split(',');
                    int x = int.Parse(spot[0]), y = int.Parse(spot[1]);
                    SmallPlan small = SmallPlan.Draw((ulong)seed, attempt, false, out _);
                    object maker = Activator.CreateInstance(typeof(WorldMaker), inside, null, new object[] { (ulong)seed, attempt, WorldRecipe.SmallFor(small) }, null);
                    typeof(WorldMaker).GetMethod("RunSteps", inside).Invoke(maker, new object[] { small, false });
                    var world = (World)typeof(WorldMaker).GetField("world", inside).GetValue(maker);
                    var plan = (WorldPlan)typeof(WorldMaker).GetField("plan", inside).GetValue(maker);
                    Chamber chamber = plan.Chambers.First(one => one.Inside.Around(1, 6).Contains(new Spot(x, y)));
                    text.AppendLine($"MAP {seed} {chamber.Kind} {chamber.Inside} ledges {string.Join(" ", chamber.Ledges)}");
                    for (int row = chamber.Inside.Top + 2; row >= chamber.Inside.Y - 6; row--)
                    {
                        text.Append($"MAP {seed} {row} ");
                        for (int column = chamber.Inside.X - 4; column <= chamber.Inside.Right + 4; column++)
                        {
                            Block block = world[new Spot(column, row)];
                            Find find = plan.Finds.FirstOrDefault(one => one.Spot == new Spot(column, row));
                            text.Append(column == x && row == y ? 'X' : block.Shape == BlockShape.Platform ? '-' : block.Kind != BlockKind.None ? block.Kind.ToString()[0]
                                : find.Kind == FindKind.Hook && find.Spot == new Spot(column, row) ? 'o' : '.');
                        }
                        text.AppendLine();
                    }
                }
                lock (lines)
                {
                    plans += made.WorldsBuilt;
                    if (text.Length > 0)
                        lines.Add(text.ToString());
                }
            });
            Assert.Fail($"PLANS {plans}\n{string.Join("", lines)}");
        }
    }
}
