namespace Lantern.Rules
{
    /// <summary>
    /// Step 11: which corners of natural ground are cut off, so that caves look less like stairs. A cut Block stays
    /// solid for everything that counts in whole Blocks.
    /// </summary>
    internal static class Slopes
    {
        /// <summary>The shape a Block here should have. It looks only at what is solid, so cutting one changes no other.</summary>
        public static BlockShape ShapeAt(World world, Spot spot, bool cutFloors)
        {
            for (int side = -1; side <= 1; side += 2)
            {
                if (IsCorner(world, spot, side, down: -1))
                    return side > 0 ? BlockShape.CeilingRisesRight : BlockShape.CeilingRisesLeft;
                if (cutFloors && IsCorner(world, spot, side, down: 1))
                    return side > 0 ? BlockShape.RisesLeft : BlockShape.RisesRight;
            }
            return BlockShape.Full;
        }

        public static bool IsNatural(BlockKind kind) =>
            kind == BlockKind.Stone || kind == BlockKind.HardStone || kind == BlockKind.Rubble || kind == BlockKind.Silt
            || kind == BlockKind.BrassOre || kind == BlockKind.ColdIronOre;

        // A step of exactly one, with open space of two or more beside it. down is the side of the open space.
        private static bool IsCorner(World world, Spot spot, int side, int down)
        {
            bool Solid(int across, int up) => world[new Spot(spot.X + across, spot.Y + up)].IsSolid;
            return !Solid(0, down) && !Solid(side, 0) && !Solid(2 * side, 0) && !Solid(side, down)
                && Solid(side, -down) && Solid(0, -down) && Solid(-side, 0) && !Solid(-side, down);
        }
    }
}
