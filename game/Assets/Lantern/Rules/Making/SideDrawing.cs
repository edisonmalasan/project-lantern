using System;

namespace Lantern.Rules
{
    /// <summary>
    /// One piece of a side land, drawn cell by cell: docs/sandbox/ticket-side-drawings.md. A rise is counted from the row of
    /// level ground, which is 0. Below its lowest row lies the land's own ground.
    /// </summary>
    internal sealed class SideDrawing
    {
        // The natural ground. What is built, a boat and a picture are none.
        private const string Natural = "nzIjaAu#";

        public readonly int Low;
        // The highest row first.
        private readonly string[] rows;
        private readonly int[] surface;

        public SideDrawing(int low, params string[] rows)
        {
            Low = low;
            this.rows = rows;
            surface = new int[Width];
            for (int i = 0; i < Width; i++)
            {
                surface[i] = High;
                while (surface[i] > Low && Natural.IndexOf(At(i, surface[i])) < 0)
                    surface[i]--;
            }
        }

        public int High => Low + rows.Length - 1;
        public int Width => rows[0].Length;

        public char At(int i, int rise) => rows[High - rise][i];

        /// <summary>The rise of the highest natural Block of a column, or its lowest row where all is built.</summary>
        public int SurfaceAt(int i) => surface[i];

        /// <summary>What is drawn right on that Block.</summary>
        public char FootOver(int i) => surface[i] < High ? At(i, surface[i] + 1) : '.';

        public static SideDrawing Of(SidePart part) => part.Kind switch
        {
            SideKind.WhiteStair => SideDrawings.Stair,
            SideKind.FrozenFall => SideDrawings.Fall,
            SideKind.FrozenLake => SideDrawings.Lake,
            SideKind.FirWood => SideDrawings.Firs,
            SideKind.NeverbackRun => SideDrawings.Run,
            SideKind.SandglassGround => SideDrawings.Sandglass,
            SideKind.LeaningTower => SideDrawings.Tower,
            SideKind.Ribs => SideDrawings.Ribs,
            SideKind.StoneShelf => SideDrawings.Shelf,
            _ => part.Form switch
            {
                SideForm.SnowField => SideDrawings.Field,
                SideForm.Drifts => SideDrawings.Drifts,
                SideForm.Crevasse => SideDrawings.Crevasse,
                SideForm.Ruin => SideDrawings.Ruin,
                SideForm.HareHollow => SideDrawings.Hare,
                _ => throw new ArgumentOutOfRangeException(nameof(part), part, "Nobody has drawn it.")
            }
        };
    }
}
