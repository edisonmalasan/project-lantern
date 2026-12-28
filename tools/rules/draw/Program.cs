using System;
using System.Diagnostics;
using Lantern.Rules;

/// <summary>Makes Worlds for tools/world.py: "draw TEXT" writes one as letters, "draw TEXT east" and "draw TEXT west" a Small one by the side of its Belfry, "check FROM TO" tries many seeds.</summary>
internal static class Program
{
    private static int Main(string[] args)
    {
        if (args[0] == "small")
            return MeasureGround.Small(int.Parse(args[1]), bool.Parse(args[2]));
        if (args[0] == "larger")
            return MeasureGround.Larger(int.Parse(args[1]), int.Parse(args[2]));
        if (args[0] == "draw")
        {
            ulong seed = Seed.FromText(args[1]).Value;
            WorldRecipe recipe = WorldRecipe.First;
            if (args.Length > 2)
            {
                recipe = WorldRecipe.Small;
                recipe.MirrorSmall = args[2] == "west";
            }
            MadeWorld made = WorldMaker.Make(seed, recipe);
            foreach (string failure in made.Failures)
                Console.Error.WriteLine(failure);
            if (made.World == null)
                return 1;
            Console.Error.WriteLine($"seed {seed}, attempt {made.Plan.Attempt}");
            Console.Write(WorldText.Draw(made.World, made.Plan));
            return 0;
        }

        int least = int.Parse(args[1]), most = int.Parse(args[2]), first = 0, none = 0, faults = 0;
        long slowest = 0, all = 0;
        for (int seed = least; seed <= most; seed++)
        {
            var clock = Stopwatch.StartNew();
            MadeWorld made = WorldMaker.Make((ulong)seed, WorldRecipe.First);
            long time = clock.ElapsedMilliseconds;
            slowest = Math.Max(slowest, time);
            all += time;
            foreach (string failure in made.Failures)
                Console.WriteLine($"seed {seed}, {failure}");
            foreach (Exception fault in made.Faults)
                Console.WriteLine(fault);
            faults += made.Faults.Count;
            first += made.World != null && made.Failures.Count == 0 ? 1 : 0;
            none += made.World == null ? 1 : 0;
        }
        int seeds = most - least + 1;
        Console.WriteLine($"{seeds} seeds: {first} passed at the first attempt, {none} never, {faults} errors in the maker. One World takes {all / seeds} ms, the slowest took {slowest} ms.");
        // The health test of the sheet: 950 of 1000 at the first attempt.
        return none == 0 && faults == 0 && first * 100L >= seeds * 95L ? 0 : 1;
    }
}
