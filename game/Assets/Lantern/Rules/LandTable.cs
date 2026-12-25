using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// Which land a place is: docs/sandbox/lands.md, "Which land a place is". It is worked out from the World, so no
    /// land is ever sent: every PC that has the same Blocks gets the same answer. The Host asks At for the Spot where a
    /// Mob appears or a float lies. For picture and music, which must not flicker, there is LandShown.
    /// </summary>
    public sealed class LandTable
    {
        /// <summary>How far the window goes to each side, and up and down.</summary>
        public const int Across = 24, Up = 16;

        /// <summary>The middle of the window is never higher over the lowest ground: up there it would find too little.</summary>
        public const int HighestMiddle = 3;

        /// <summary>From so many rows over the lowest ground, only the height counts.</summary>
        public const int SkyFrom = 48;

        /// <summary>So many Blocks with its mark make an evil.</summary>
        public const int EvilNeeded = 150;

        // Where two are equal the first one wins.
        private static readonly Sickness[] evils = { Sickness.Hurry, Sickness.Crumble, Sickness.Hush };

        /// <summary>The lands there are. Where two of one line are equal, the one that stands first wins.</summary>
        public static readonly LandTable Real = new LandTable(
            new Land(LandKind.Whitewood, LandLine.Large, 300, new[] { BlockKind.Snow, BlockKind.Ice, BlockKind.FrozenSoil }),
            new Land(LandKind.SingingDunes, LandLine.Large, 300, new[] { BlockKind.Sand, BlockKind.Sandstone, BlockKind.PackedSand }),
            new Land(LandKind.LongMeadow, LandLine.Meadow, 200, new[] { BlockKind.MeadowSoil }),
            new Land(LandKind.Caverns),
            new Land(LandKind.SunkCity),
            new Land(LandKind.OpenSky));

        private readonly Land[] lands;
        // For each kind of Block and of object the number of its land in the table, or -1.
        private readonly int[] byBlock, byThing;
        private readonly bool countsThings;

        public LandTable(params Land[] lands)
        {
            this.lands = lands ?? throw new ArgumentNullException(nameof(lands));
            byBlock = LandsOf(lands, land => land.Blocks.Select(kind => (int)kind), Last<BlockKind>());
            byThing = LandsOf(lands, land => land.Things.Select(kind => (int)kind), Last<ObjectKind>());
            countsThings = lands.Any(land => land.Things.Count > 0);
            if (lands.Select(land => land.Kind).Distinct().Count() != lands.Length)
                throw new ArgumentException("Every land has one line.", nameof(lands));
        }

        private static int Last<T>() => Enum.GetValues(typeof(T)).Cast<T>().Max(kind => Convert.ToInt32(kind));

        private static int[] LandsOf(Land[] lands, Func<Land, IEnumerable<int>> counting, int last)
        {
            var found = new int[last + 1];
            Array.Fill(found, -1);
            for (int i = 0; i < lands.Length; i++)
                foreach (int kind in counting(lands[i]))
                    found[kind] = found[kind] < 0 ? i : throw new ArgumentException($"{lands[i].Kind} counts what another land counts.");
            return found;
        }

        /// <summary>The ordinary ground, over and under the surface: there an evil stands alone.</summary>
        internal static bool IsOrdinary(LandKind kind) => kind == LandKind.LongMeadow || kind == LandKind.Caverns;

        public bool Has(LandKind kind) => Array.Exists(lands, land => land.Kind == kind);

        /// <summary>What the land at this Spot is, with no memory. objects are those of this World.</summary>
        public LandHere At(World world, WorldObjects objects, Spot spot) =>
            WithoutCounting(world, spot) ?? Decide(Count(world, objects, spot), IsSurface(world, spot), null);

        /// <summary>Whether such Blocks make a land.</summary>
        public bool CountsForALand(BlockKind kind) => byBlock[(int)kind] >= 0;

        /// <summary>
        /// Whether this Spot is of that land and stays so when somebody digs a little: a tenth more than it needs, as much as one
        /// land must be over another before the picture changes. At the ends of the World, where the window reaches out of it,
        /// just enough will do. On the surface the Meadow needs nothing.
        /// </summary>
        public bool Holds(World world, WorldObjects objects, Spot spot, LandKind kind, out int count)
        {
            int land = Array.FindIndex(lands, one => one.Kind == kind);
            (int[] Lands, int[] Evils) counts = Count(world, objects, spot);
            count = counts.Lands[land];
            LandKind here = (WithoutCounting(world, spot) ?? Decide(counts, IsSurface(world, spot), null)).Land;
            bool isAsked = lands[land].Line != LandLine.Meadow || !IsSurface(world, spot);
            Area window = Window(world, spot);
            int tenths = window.X < 0 || window.Right >= world.Width ? 10 : 11;
            return here == kind && (!isAsked || count * 10 >= lands[land].Needed * tenths);
        }

        /// <summary>At or above the lowest dry ground.</summary>
        public static bool IsSurface(World world, Spot spot) => spot.Y >= world.LowestGround;

        /// <summary>The land where the Blocks do not matter, or null: in a fixed place, and high up.</summary>
        internal static LandHere? WithoutCounting(World world, Spot spot)
        {
            if (world.FixedPlaceAt(spot) is FixedPlace there)
                return new LandHere(there.Land);
            return spot.Y >= world.LowestGround + SkyFrom ? new LandHere(LandKind.OpenSky) : (LandHere?)null;
        }

        /// <summary>The Spots that are counted for somebody at this one. It may reach out of the World.</summary>
        internal static Area Window(World world, Spot spot) =>
            new Area(spot.X, Math.Min(spot.Y, world.LowestGround + HighestMiddle), 1, 1).Around(Across, Up);

        /// <summary>How much of each land and of each evil is in the window.</summary>
        internal (int[] Lands, int[] Evils) Count(World world, WorldObjects objects, Spot spot)
        {
            Area window = Window(world, spot);
            var counts = new int[lands.Length];
            var sick = new int[(int)Sickness.Hurry + 1];
            int right = Math.Min(window.Right, world.Width - 1), top = Math.Min(window.Top, world.Height - 1);
            for (int y = Math.Max(window.Y, 0); y <= top; y++)
                for (int x = Math.Max(window.X, 0); x <= right; x++)
                {
                    var at = new Spot(x, y);
                    if (countsThings && objects[at] is WorldObject it && it.Spot == at && byThing[(int)it.Kind] is int of && of >= 0)
                        counts[of]++;
                    Block block = world[at];
                    // A Block that is switched off is still there. A Platform is furniture.
                    if (block.Shape == BlockShape.Platform)
                        continue;
                    sick[(int)block.Sickness]++;
                    int land = byBlock[(int)block.Kind];
                    if (land >= 0)
                        counts[land]++;
                }
            return (counts, Array.ConvertAll(evils, evil => sick[(int)evil]));
        }

        /// <summary>The land these numbers make. before is what a picture shows until now, or null for the plain count.</summary>
        internal LandHere Decide((int[] Lands, int[] Evils) counts, bool isSurface, LandHere? before)
        {
            int land = Winner(counts.Lands, i => lands[i].Needed, i => (int)lands[i].Line,
                before == null ? -1 : Array.FindIndex(lands, it => it.Kind == before.Value.Land));
            int evil = Winner(counts.Evils, i => EvilNeeded, i => 0, before == null ? -1 : Array.IndexOf(evils, before.Value.Evil));
            return new LandHere(
                land >= 0 ? lands[land].Kind : isSurface ? LandKind.LongMeadow : LandKind.Caverns,
                evil >= 0 ? evils[evil] : Sickness.None);
        }

        // Of those that reach their number: the upper line, then the largest share of its number, then the first. The
        // one that was there before keeps its place down to nine tenths of its number, unless one of an upper line
        // reaches its own or one of the same line has a tenth more share. -1 if there is none.
        private static int Winner(int[] counts, Func<int, int> needed, Func<int, int> line, int before)
        {
            int best = -1;
            for (int i = 0; i < counts.Length; i++)
                if (needed(i) > 0 && counts[i] >= needed(i) && (best < 0 || line(i) < line(best)
                    || line(i) == line(best) && counts[i] * needed(best) > counts[best] * needed(i)))
                    best = i;
            if (before < 0 || needed(before) == 0 || counts[before] * 10 < needed(before) * 9)
                return best;
            bool gives = best >= 0 && (line(best) < line(before)
                || line(best) == line(before) && counts[best] * needed(before) * 10 >= counts[before] * needed(best) * 11);
            return gives ? best : before;
        }
    }
}
