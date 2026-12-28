using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;

namespace Lantern.Rules
{
    /// <summary>
    /// Makes a World from a seed, step by step: docs/sandbox/first-world-maker.md. The same seed gives the same World
    /// on every PC: whole numbers only, own random numbers, and nothing that depends on the order of a hash table.
    /// </summary>
    public sealed partial class WorldMaker
    {
        /// <summary>A step found no room. The attempt is thrown away.</summary>
        private sealed class NoRoom : Exception
        {
            public NoRoom(string forWhat) : base($"no room for {forWhat}") { }
        }

        private const int Tries = 200;

        private readonly WorldRecipe recipe;
        private readonly ulong seed;
        private readonly int attempt;
        private readonly World world;
        private readonly WorldPlan plan;
        private readonly BitArray reserved;

        private WorldMaker(ulong seed, int attempt, WorldRecipe recipe)
        {
            this.seed = seed;
            this.attempt = attempt;
            this.recipe = recipe;
            world = new World(recipe.Width, recipe.Height);
            reserved = new BitArray(world.Width * world.Height);
            plan = new WorldPlan { Seed = seed, Attempt = attempt };
        }

        public static MadeWorld Make(ulong seed, WorldRecipe recipe)
        {
            var failures = new List<string>();
            var faults = new List<Exception>();
            int worldsBuilt = 0;
            for (int attempt = 0; attempt < recipe.Attempts; attempt++)
            {
                try
                {
                    SmallPlan small = null;
                    WorldRecipe current = recipe;
                    bool mirror = false;
                    if (recipe.IsSmall)
                    {
                        small = SmallPlan.Draw(seed, attempt, false, out string why);
                        if (small == null)
                            throw new NoRoom(why);
                        current = WorldRecipe.SmallFor(small);
                        mirror = recipe.MirrorSmall ?? SmallPlan.ShouldMirror(seed, attempt);
                    }
                    WorldMaker Build(WorldRecipe forAttempt)
                    {
                        worldsBuilt++;
                        return new WorldMaker(seed, attempt, forAttempt);
                    }
                    WorldMaker maker = Build(current);
                    maker.RunSteps(small, mirror);
                    IReadOnlyList<string> failed = WorldCheck.Failures(maker.world, maker.plan, current);
                    if (failed.Count == 0)
                        return new MadeWorld(maker.world, maker.plan, failures, faults, worldsBuilt);
                    failures.Add($"attempt {attempt}: {string.Join("; ", failed)}");
                }
                catch (NoRoom failure)
                {
                    failures.Add($"attempt {attempt}: {failure.Message}");
                }
                // An error of ours in a rare seed must not end somebody's game: the next attempt is another World.
                catch (Exception fault)
                {
                    faults.Add(fault);
                    failures.Add($"attempt {attempt}: an error in the maker: {fault.GetType().Name}: {fault.Message}");
                }
            }
            return new MadeWorld(null, null, failures, faults, worldsBuilt);
        }

        // The number of a step names its row of random numbers. A new step gets a new number, never an old one.
        // The places come first, though they are step 3: the ground must be flat under them.
        private void RunSteps(SmallPlan small, bool mirror)
        {
            if (small != null)
            {
                RunSmallSteps(small, mirror);
                return;
            }
            if (recipe.Areas.Length > 0)
            {
                RunLargerSteps();
                return;
            }
            ChoosePlaces(ChanceOf(3));
            LaySurface(ChanceOf(1));
            FillGround(ChanceOf(2));
            CutChambers(ChanceOf(4));
            CutWays(ChanceOf(5));
            Roughen(ChanceOf(6));
            StampPlaces();
            StrewLooseGround(ChanceOf(8));
            LayOres(ChanceOf(9));
            StrewFinds(ChanceOf(10));
            CutSlopes();
            world.SkyFrom = plan.SkyFrom;
            world.MakeAllSunkCity();
        }

        private Chance ChanceOf(int step) => new Chance(seed, attempt, step);

        private static int Pick(Chance chance, Amount amount) => chance.Range(amount.Least, amount.Most);

        /// <summary>Every order is equally likely.</summary>
        private static void Shuffle<T>(Chance chance, List<T> things)
        {
            for (int i = things.Count - 1; i > 0; i--)
            {
                int other = chance.Range(0, i);
                (things[i], things[other]) = (things[other], things[i]);
            }
        }

        /// <summary>
        /// Looks at every column and picks one of those that fit. Trying at random would give up too often where
        /// room is tight.
        /// </summary>
        private static int? PickColumn(Chance chance, int least, int most, Predicate<int> fits)
        {
            var columns = new List<int>();
            for (int x = least; x <= most; x++)
                if (fits(x))
                    columns.Add(x);
            return columns.Count == 0 ? (int?)null : columns[chance.Range(0, columns.Count - 1)];
        }

        // The Plan keeps the original rectangles, including parts beyond the edge.
        private void Reserve(Area area, bool isBuilt = false)
        {
            plan.Reserved.Add(area);
            if (isBuilt)
                built.Add(area);
            MarkReserved(area);
        }

        private void MarkReserved(Area area)
        {
            int right = Math.Min(area.Right, world.Width - 1), top = Math.Min(area.Top, world.Height - 1);
            for (int y = Math.Max(0, area.Y); y <= top; y++)
                for (int x = Math.Max(0, area.X); x <= right; x++)
                    reserved[y * world.Width + x] = true;
        }

        private bool IsReserved(Spot spot)
        {
            if (world.Contains(spot))
                return reserved[spot.Y * world.Width + spot.X];

            foreach (Area area in plan.Reserved)
                if (area.Contains(spot))
                    return true;
            return false;
        }
    }

    /// <summary>What came out. World and Plan are null if no attempt passed; then the player tries another seed.</summary>
    public sealed class MadeWorld
    {
        /// <summary>Attempts that reached World creation, excluding rejected Plans.</summary>
        public readonly int WorldsBuilt;
        public readonly World World;
        public readonly WorldPlan Plan;
        /// <summary>Why each earlier attempt was thrown away, for the log.</summary>
        public readonly IReadOnlyList<string> Failures;
        /// <summary>
        /// Errors in the maker itself: each threw its attempt away and is in Failures too. A player never sees one, but
        /// the tests and tools/world.py --check fail over it.
        /// </summary>
        public readonly IReadOnlyList<Exception> Faults;

        /// <summary>
        /// One number out of every Block and the whole Plan. Two Worlds with the same number are the same World.
        /// It does not use World.Pack, because squeezed bytes may differ from one .NET to the next.
        /// </summary>
        public ulong CheckNumber()
        {
            using var bytes = new MemoryStream();
            using var writer = new BinaryWriter(bytes);
            writer.Write(World.Width);
            writer.Write(World.Height);
            for (int y = 0; y < World.Height; y++)
                for (int x = 0; x < World.Width; x++)
                {
                    Block block = World[new Spot(x, y)];
                    writer.Write((ushort)block.Kind);
                    writer.Write((ushort)block.Wall);
                    writer.Write((byte)block.Shape);
                    writer.Write(block.Marks);
                }
            Plan.Write(writer);
            if (Plan.HasKinds)
                Plan.WriteKinds(writer);
            // Not a byte more for the others: their numbers stand for ever.
            Plan.Small?.Write(writer);
            writer.Flush();
            return Seed.Mix(bytes.ToArray());
        }

        internal MadeWorld(World world, WorldPlan plan, IReadOnlyList<string> failures, IReadOnlyList<Exception> faults, int worldsBuilt)
        {
            WorldsBuilt = worldsBuilt;
            World = world;
            Plan = plan;
            Failures = failures;
            Faults = faults;
        }
    }
}
