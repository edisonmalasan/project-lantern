using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    // What stands in the Whitewood and the Singing Dunes: docs/sandbox/ticket-lands-places.md, slices 2 and 3, exactly as
    // ticket-side-drawings.md draws it. Its trees are WorldMaker.SidePlants' to plant. Nothing here is by chance: SideLayout has drawn all.
    public sealed partial class WorldMaker
    {
        // Of each column the lowest row that is drawn, 0 where nothing is. Null in the first World.
        private int[] drawnFrom;
        // Columns in which nothing is strewn: under a roof, and the grounds of the bosses.
        private bool[] isKeptBare;
        // Columns with something drawn above their ground that is no picture and no hook.
        private bool[] isCovered;

        private bool IsDrawn(Spot spot) => drawnFrom != null && drawnFrom[spot.X] > 0 && spot.Y >= drawnFrom[spot.X];

        /// <summary>Each column of each drawn piece: its column in the World, its drawing, and its column there.</summary>
        internal static IEnumerable<(SideLand Land, SidePart Part, SideDrawing Drawing, int X, int I)> DrawnColumns(IEnumerable<SideLayout> sides)
        {
            foreach (SideLayout side in sides)
                foreach (SidePart part in side.Parts)
                {
                    SideDrawing drawing = SideDrawing.Of(part);
                    for (int i = 0; i < part.Width; i++)
                        yield return (side.Land, part, drawing, part.Flipped ? part.Right - i : part.X + i, i);
                }
        }

        private void LaySideSurface()
        {
            drawnFrom = new int[recipe.Width];
            isKeptBare = new bool[recipe.Width];
            isCovered = new bool[recipe.Width];
            foreach ((_, SidePart part, SideDrawing drawing, int x, int i) in DrawnColumns(sides))
            {
                plan.Surface[x] = recipe.FlatRow + drawing.SurfaceAt(i);
                drawnFrom[x] = recipe.FlatRow + drawing.Low;
                for (int rise = drawing.SurfaceAt(i) + 1; rise <= drawing.High; rise++)
                    isCovered[x] |= ".!o".IndexOf(drawing.At(i, rise)) < 0;
                isKeptBare[x] = isCovered[x] || part.Kind == SideKind.WhiteStair || part.Kind == SideKind.FrozenFall
                    || part.Kind == SideKind.NeverbackRun || part.Kind == SideKind.SandglassGround;
            }
        }

        private void StampSidePieces()
        {
            foreach ((SideLand land, SidePart part, SideDrawing drawing, int x, int i) in DrawnColumns(sides))
            {
                bool isWayDown = plan.Entrances.Exists(entrance => entrance.HasColumn(x));
                for (int rise = drawing.Low; rise <= drawing.High; rise++)
                {
                    // A way down goes through the ground of what it stands between.
                    if (isWayDown && rise <= 0)
                        continue;
                    var spot = new Spot(x, recipe.FlatRow + rise);
                    char letter = drawing.At(i, rise);
                    BlockKind kind = KindOf(letter);
                    // As everywhere: sand is never the wall of a way.
                    if (BlockType.Of(kind).Falls && waysides.Contains(spot))
                        kind = BlockKind.Sandstone;
                    WallKind own = land == SideLand.Whitewood ? WallKind.FrozenSoil : WallKind.Sandstone;
                    world[spot] = new Block(kind, letter == '-' ? BlockShape.Platform : BlockShape.Full,
                        rise <= drawing.SurfaceAt(i) ? own
                        : !IsIndoors(part, drawing, i, rise) ? WallKind.None
                        : part.Kind == SideKind.LeaningTower ? own : WallKind.Stone);
                    if (FindOf(letter) is FindKind find)
                        Add(find, spot);
                }
            }
        }

        internal static BlockKind KindOf(char letter) => letter switch
        {
            'n' => BlockKind.Snow,
            'z' => BlockKind.FrozenSoil,
            'I' => BlockKind.Ice,
            'j' => BlockKind.ClearIce,
            'a' => BlockKind.Sand,
            'A' => BlockKind.PackedSand,
            'u' => BlockKind.Sandstone,
            'U' => BlockKind.CutSandstone,
            '#' => BlockKind.Stone,
            'w' => BlockKind.HouseTimber,
            '-' => BlockKind.HouseTimber,
            't' => BlockKind.Timber,
            'E' => BlockKind.Frame,
            'v' => BlockKind.BrassOre,
            _ => BlockKind.None
        };

        internal static FindKind? FindOf(char letter) => letter switch
        {
            'o' => FindKind.Hook,
            'p' => FindKind.Pot,
            'c' => FindKind.Chest,
            'H' => FindKind.ScrapHeap,
            _ => (FindKind?)null
        };

        // The hut, the ruin and the tower have a back wall: between the outermost built Blocks of a row, and in a row without
        // any, as at a doorway, as wide as in the row above.
        private static bool IsIndoors(SidePart part, SideDrawing drawing, int i, int rise)
        {
            if (part.Kind != SideKind.WhiteStair && part.Kind != SideKind.LeaningTower && part.Form != SideForm.Ruin)
                return false;
            for (; rise <= drawing.High; rise++)
            {
                int first = -1, last = -1;
                for (int column = 0; column < drawing.Width; column++)
                    if ("wU".IndexOf(drawing.At(column, rise)) >= 0)
                    {
                        first = first < 0 ? column : first;
                        last = column;
                    }
                if (first >= 0)
                    return i >= first && i <= last;
            }
            return false;
        }
    }
}
