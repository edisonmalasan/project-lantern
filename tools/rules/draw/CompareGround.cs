using System;
using System.IO;
using Lantern.Rules;

// Standalone entry point for the one-off comparison, also built against the maker before Small.
internal static class CompareGround
{
    private static void Main()
    {
        Console.WriteLine($"First {Number(WorldRecipe.First)}, Larger {Number(WorldRecipe.Larger)}");
    }

    private static ulong Number(WorldRecipe recipe)
    {
        ulong number = 0;
        for (ulong seed = 1; seed <= 100; seed++)
        {
            MadeWorld made = WorldMaker.Make(seed, recipe);
            if (made.World == null || made.Faults.Count > 0)
                throw new InvalidDataException($"seed {seed}: {string.Join(", ", made.Failures)}");
            number = unchecked(number * 31 + made.CheckNumber());
        }
        return number;
    }
}
