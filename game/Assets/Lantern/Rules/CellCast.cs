namespace Lantern.Rules
{
    /// <summary>Which side of a cell. Slope is its slanted face. The numbers are sent: never change one.</summary>
    public enum CellSide : byte
    {
        Left = 0,
        Right = 1,
        Bottom = 2,
        Top = 3,
        Slope = 4
    }

    /// <summary>The first cell a circle met on its way.</summary>
    public readonly struct CellHit
    {
        public readonly Spot Spot;
        /// <summary>Where the middle of the circle was then, in Blocks.</summary>
        public readonly float X, Y;
        /// <summary>How far along its way that was, from 0 to 1.</summary>
        public readonly float Along;
        public readonly CellSide Side;

        public CellHit(Spot spot, float x, float y, float along, CellSide side)
        {
            Spot = spot;
            X = x;
            Y = y;
            Along = along;
            Side = side;
        }
    }

    public static class CellCast
    {
        public static CellHit? First(World world, float fromX, float fromY, float toX, float toY, float radius,
            bool platformsStop) => null;
    }
}
