using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using Lantern.Rules;

// One isolated Release process per seed and side. Make and check Small, including all rejected attempts.
internal static class MeasureGround
{
    public static int Larger(int first, int last)
    {
        ulong number = 0;
        for (int seed = first; seed <= last; seed++)
        {
            MadeWorld made = WorldMaker.Make((ulong)seed, WorldRecipe.Larger);
            if (made.World == null || made.Faults.Count > 0)
                throw new InvalidDataException($"seed {seed}: {string.Join(", ", made.Failures)}");
            number = unchecked(number * 31 + made.CheckNumber());
        }
        Console.WriteLine(number);
        return 0;
    }

    public static int Small(int seed, bool mirrored)
    {
        // Warm both walks and the JIT without keeping a full-size World in the baseline.
        _ = SmallPlan.Draw(1, 0, mirrored, out _);
        _ = WorldMaker.Make(1, WorldRecipe.First);
        WorldRecipe recipe = WorldRecipe.Small;
        recipe.MirrorSmall = mirrored;
        GC.Collect();
        using var process = Process.GetCurrentProcess();
        long baseline = process.WorkingSet64;
        var watch = Stopwatch.StartNew();
        MadeWorld made = WorldMaker.Make((ulong)seed, recipe);
        foreach (string failure in made.Failures)
            Console.Error.WriteLine($"seed {seed}, mirrored {mirrored}, {failure}");
        if (made.World == null || made.Faults.Count != 0)
            throw new InvalidDataException($"seed {seed}, mirrored {mirrored}: {string.Join(", ", made.Faults)}");

        World world = made.World;
        watch.Stop();
        process.Refresh();
        long peak = process.PeakWorkingSet64;
        // Packing is separate from the creation limits. These are ground Chunks, not a save file.
        // Independently walk the accepted ground outside the creation timing and memory window.
        var walker = new Walker(world, made.Plan.Finds);
        string walking = walker.From(made.Plan.Start, false).Trap?.ToString();
        string digging = walker.From(made.Plan.Start, true).Trap?.ToString();
        long bytes = world.Chunks.Sum(chunk => (long)world.Pack(chunk).Length);
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            seed, mirrored, attempts = made.Plan.Attempt + 1, plans = made.WorldsBuilt,
            walk_trap = walking, dig_trap = digging,
            baseline, peak, extra = peak - baseline, bytes,
            total_ms = watch.Elapsed.TotalMilliseconds
        }));
        return 0;
    }
}
