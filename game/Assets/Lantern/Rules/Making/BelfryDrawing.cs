namespace Lantern.Rules
{
    /// <summary>
    /// The Bell's place, as today's BossArena to the nearest whole Block, but with all hooks in one row (decision 53): = frame, - platform, o hook, . air.
    /// The Bell is not a Block and hangs itself up.
    /// </summary>
    internal static class BelfryDrawing
    {
        public const int Width = 32, Height = 17;

        /// <summary>The highest row first.</summary>
        private static readonly string[] Rows =
        {
            "================================",
            "================================",
            "==............................==",
            "==............................==",
            "==............................==",
            "==............................==",
            "==............................==",
            "==............................==",
            "==............................==",
            "==.....o.......o........o.....==",
            "==............................==",
            "==............................==",
            "......----............----......",
            "................................",
            "................................",
            "================================",
            "================================",
        };

        public static char At(int column, int row) => Rows[Height - 1 - row][column];
    }
}
