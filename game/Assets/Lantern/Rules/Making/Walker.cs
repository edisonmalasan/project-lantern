namespace Lantern.Rules
{
    /// <summary>A careful test player on the grid of Blocks.</summary>
    public static class Walker
    {
        /// <summary>Whether a player can stand there: two free rows, and something under the feet.</summary>
        public static bool IsStanding(World world, Spot spot) =>
            !world[spot].IsSolid && !world[new Spot(spot.X, spot.Y + 1)].IsSolid && world[new Spot(spot.X, spot.Y - 1)].Kind != BlockKind.None;
    }
}
