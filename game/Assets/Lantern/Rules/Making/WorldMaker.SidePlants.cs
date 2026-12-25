using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    // What grows in the Whitewood and the Singing Dunes: docs/sandbox/ticket-side-drawings.md, "Where the maker strews the
    // other trees and the herbs". Its step has the number 50.
    public sealed partial class WorldMaker
    {
        // In the frozen fall's drawing the first column of the Ringing field.
        private const int RingingField = 24;

        // Which drawing a column of the World belongs to, and its column there.
        private sealed class DrawnColumn
        {
            public SidePart Part;
            public SideDrawing Drawing;
            public int I;
        }

        private void PlantSideLands(Chance chance)
        {
            foreach (SideLayout side in sides)
            {
                bool isWhitewood = side.Land == SideLand.Whitewood;
                var drawn = new DrawnColumn[recipe.Width];
                foreach ((_, SidePart part, SideDrawing drawing, int x, int i) in DrawnColumns(new[] { side }))
                    drawn[x] = new DrawnColumn { Part = part, Drawing = drawing, I = i };
                // From the World's edge to the Meadow. Whatever is chosen from left to right in the one land is so in the other.
                int[] columns = Enumerable.Range(recipe.SideGrows.Least, recipe.SideGrows.Most - recipe.SideGrows.Least + 1)
                    .Select(i => side.IsEast ? recipe.Width - 1 - i : i).ToArray();

                PlantTrees(chance, isWhitewood ? FindKind.Fir : FindKind.Cactus, columns, drawn);
                PlantHerbs(chance, isWhitewood ? FindKind.FrostMint : FindKind.Saltwort, columns, drawn);
            }
        }

        // First those of the drawings, then as many as there is room for.
        private void PlantTrees(Chance chance, FindKind kind, int[] columns, DrawnColumn[] drawn)
        {
            var trees = new List<int>();
            void Plant(FindKind tree, int x)
            {
                Amount height = tree == FindKind.Fir ? recipe.FirHeight : tree == FindKind.Palm ? recipe.PalmHeight
                    : new Amount(recipe.CactusHeight, recipe.CactusHeight);
                // A hook hangs over some, and stays free.
                Add(tree, OnTheGround(x), Math.Min(Pick(chance, height), FreeOver(x, drawn[x], height.Most)));
                trees.Add(x);
            }
            foreach (int x in columns)
                if (drawn[x] != null && !HasWayDown(x) && TreeOf(drawn[x].Drawing.FootOver(drawn[x].I)) is FindKind tree)
                    Plant(tree, x);

            int least = kind == FindKind.Fir ? recipe.FirHeight.Least : recipe.CactusHeight;
            foreach (int x in columns)
                if (Grows(kind, x) && plan.Surface[x - 1] == plan.Surface[x] && plan.Surface[x + 1] == plan.Surface[x]
                    && !IsBossGround(drawn[x]) && FreeOver(x, drawn[x], least) == least
                    && trees.TrueForAll(other => Math.Abs(other - x) >= recipe.SideTreesApart)
                    && !(kind == FindKind.Cactus && IsNearAHook(x)))
                    Plant(kind, x);
        }

        // Half of them in the nearer half of the land, where somebody finds them on the first walk.
        private void PlantHerbs(Chance chance, FindKind kind, int[] columns, DrawnColumn[] drawn)
        {
            var nearer = new List<Spot>();
            var farther = new List<Spot>();
            int last = int.MinValue / 2;
            for (int i = 0; i < columns.Length; i++)
            {
                int x = columns[i];
                if (i - last < recipe.HerbsApart || !Grows(kind, x) || FreeOver(x, drawn[x], 1) == 0 || IsOnACliff(x, drawn[x]))
                    continue;
                (recipe.SideGrows.Least + i >= recipe.SideNearer ? nearer : farther).Add(OnTheGround(x));
                last = i;
            }
            int count = CountOf(chance, kind), far = Math.Min(count / 2, farther.Count);
            Spread(chance, kind, count - far, nearer);
            Spread(chance, kind, far, farther);
        }

        private bool HasWayDown(int x) => plan.Entrances.Exists(entrance => entrance.HasColumn(x));

        // On its ground, and not over a way down.
        private bool Grows(FindKind kind, int x)
        {
            BlockKind ground = world[new Spot(x, plan.Surface[x])].Kind;
            return !HasWayDown(x) && (kind == FindKind.Fir || kind == FindKind.FrostMint
                ? ground == BlockKind.Snow || ground == BlockKind.FrozenSoil
                : ground == BlockKind.Sand || ground == BlockKind.PackedSand || ground == BlockKind.Sandstone);
        }

        // How many Spots over the ground hold nothing, neither in the World nor in the drawing, a picture neither.
        private int FreeOver(int x, DrawnColumn drawn, int most)
        {
            int free = 0;
            for (; free < most; free++)
            {
                var spot = new Spot(x, plan.Surface[x] + 1 + free);
                int rise = spot.Y - recipe.FlatRow;
                char letter = drawn == null || rise > drawn.Drawing.High ? '.' : drawn.Drawing.At(drawn.I, rise);
                if (world[spot].Kind != BlockKind.None || used.Contains(spot) || letter != '.' && TreeOf(letter) == null)
                    break;
            }
            return free;
        }

        private bool IsNearAHook(int x) => plan.Finds.Exists(find =>
        {
            if (find.Kind != FindKind.Hook)
                return false;
            int across = find.Spot.X - x;
            for (int up = 1; up <= recipe.CactusHeight; up++)
            {
                int over = find.Spot.Y - plan.Surface[x] - up;
                if (across * across + over * over <= recipe.CactusFromHook * recipe.CactusFromHook)
                    return true;
            }
            return false;
        });

        // Neverback, Old Sandglass and the Ringing Wood need theirs free.
        private static bool IsBossGround(DrawnColumn drawn) => drawn != null
            && (drawn.Part.Kind == SideKind.NeverbackRun || drawn.Part.Kind == SideKind.SandglassGround
                || drawn.Part.Kind == SideKind.FrozenFall && drawn.I >= RingingField);

        // Nobody gets up on those at the ends of Neverback's run.
        private bool IsOnACliff(int x, DrawnColumn drawn) =>
            drawn != null && drawn.Part.Kind == SideKind.NeverbackRun && plan.Surface[x] > recipe.FlatRow;

        private static FindKind? TreeOf(char letter) => letter switch
        {
            'F' => FindKind.Fir,
            'P' => FindKind.Palm,
            'C' => FindKind.Cactus,
            _ => (FindKind?)null
        };
    }
}
