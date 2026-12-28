using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using Lantern.Rules;

// One isolated Release process per seed and side. This measures the plain road network until the maker builds Small.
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
        var little = new World(100, 60);
        Fill(little, 40);
        var practice = new Walker(little, Array.Empty<Find>());
        var here = new Spot(50, 41);
        practice.From(here, false);
        practice.From(here, true);
        GC.Collect();
        using var process = Process.GetCurrentProcess();
        long baseline = process.WorkingSet64;
        var watch = Stopwatch.StartNew();
        SmallPlan plan = null;
        int attempts = 0;
        int limit = WorldRecipe.Larger.Attempts;
        while (attempts < limit && plan == null)
        {
            plan = SmallPlan.Draw((ulong)seed, attempts++, mirrored, out string why);
            if (plan == null)
                Console.Error.WriteLine($"seed {seed}, mirrored {mirrored}, attempt {attempts}: {why}");
        }
        if (plan == null)
            throw new InvalidDataException($"No Plan for {seed}, mirrored {mirrored}.");

        var world = new World(SmallPlaces.Width, SmallPlaces.Height);
        Fill(world, SmallPlaces.FlatRow);
        CutRoads(world, plan);
        Spot At(int x, int floor) => new Spot(mirrored ? world.Width - 1 - x : x, floor + 1);
        Spot start = At(901, 350);
        var walker = new Walker(world, Array.Empty<Find>());
        double built = watch.Elapsed.TotalMilliseconds;
        Walk walking = walker.From(start, false);
        double walked = watch.Elapsed.TotalMilliseconds;
        Walk digging = walker.From(start, true);
        double dug = watch.Elapsed.TotalMilliseconds;
        foreach (Spot end in new[] { At(276, 350), At(1863, 350), At(12, 250), At(1987, 250),
            At(12, 140), At(1987, 140), At(12, 56), At(1987, 56), At(901, 2) })
            if (!walking.ReachesAndReturns(end) || !digging.ReachesAndReturns(end))
                throw new InvalidDataException($"No return from {end} for {seed}, mirrored {mirrored}.");
        Spot? walkTrap = walking.Trap, digTrap = digging.Trap;
        watch.Stop();
        process.Refresh();
        long peak = process.PeakWorkingSet64;
        // Packing is separate from the creation limits. These are ground Chunks, not a save file.
        long bytes = world.Chunks.Sum(chunk => (long)world.Pack(chunk).Length);
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            seed, mirrored, attempts, baseline, peak, extra = peak - baseline, bytes,
            build_ms = built, walk_ms = walked - built, dig_ms = dug - walked, total_ms = watch.Elapsed.TotalMilliseconds,
            walk_trap = walkTrap?.ToString(), dig_trap = digTrap?.ToString()
        }));
        return 0;
    }

    private static void Fill(World world, int surface)
    {
        const int edge = SmallPlaces.Edge;
        for (int y = 0; y < world.Height; y++)
            for (int x = 0; x < world.Width; x++)
                if (x < edge || x >= world.Width - edge || y < edge || y >= world.Height - edge)
                    world[new Spot(x, y)] = new Block(BlockKind.Frame);
                else if (y <= surface)
                    world[new Spot(x, y)] = new Block(BlockKind.Stone);
    }

    private static void CutRoads(World world, SmallPlan plan)
    {
        // A road's first row is its floor. Each crossing resets the three-row staircase.
        foreach (SmallPlace place in plan.Places)
        {
            Area a = place.Bounds;
            if (place.Name.StartsWith("road_", StringComparison.Ordinal))
                for (int y = a.Y + 1; y <= a.Top; y++)
                    for (int x = a.X; x <= a.Right; x++)
                        world[new Spot(x, y)] = default;
        }
        foreach (SmallPlace place in plan.Places)
        {
            Area a = place.Bounds;
            bool dip = place.Name.StartsWith("library_drop_shaft_", StringComparison.Ordinal);
            if (!dip && !(place.Kind == SmallKind.Road && place.Name.StartsWith("shaft_", StringComparison.Ordinal)))
                continue;
            int floor = a.Y;
            foreach (int top in dip ? new[] { 250 } : new[] { 56, 140, 250, 350 })
            {
                if (top <= floor)
                    continue;
                for (int y = floor + 1; y <= top; y++)
                    for (int x = a.X; x <= a.Right; x++)
                        world[new Spot(x, y)] = y == top || (y - floor) % 3 == 0
                            ? new Block(BlockKind.Timber, BlockShape.Platform) : default;
                floor = top;
            }
        }
    }
}
