using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>Where a player may put a Block.</summary>
    public static class Placing
    {
        /// <summary>
        /// Whether this player may place that there. others are all other players and Mobs near by, never null;
        /// the player is looked at anyway. Whether they have such a Block is a question for the bag.
        /// </summary>
        public static Refusal MayPlace(World world, Spot spot, BlockKind kind, BlockShape shape, Body player,
            IEnumerable<Body> others, Predicate<Spot> isProtected = null)
        {
            if (others == null)
                throw new ArgumentNullException(nameof(others));
            if (!BlockType.IsKnown(kind) || shape > Block.NewestShape || !BlockType.Of(kind).IsBuiltWith(shape))
                return Refusal.CannotBePlaced;
            if (!player.Reaches(spot))
                return Refusal.TooFar;
            if (!world.Contains(spot) || isProtected != null && isProtected(spot))
                return Refusal.Protected;
            if (world[spot].Kind != BlockKind.None)
                return Refusal.Taken;
            if (!HasHold(at => world[at], spot))
                return Refusal.NothingToHoldOn;
            if (player.IsIn(spot, shape))
                return Refusal.SomebodyThere;
            foreach (Body other in others)
                if (other.IsIn(spot, shape))
                    return Refusal.SomebodyThere;
            return Refusal.None;
        }

        internal static bool HasHold(Func<Spot, Block> read, Spot spot)
        {
            bool IsBlock(int x, int y) => read(new Spot(x, y)).Kind != BlockKind.None;
            return read(spot).Wall != WallKind.None
                || IsBlock(spot.X - 1, spot.Y) || IsBlock(spot.X + 1, spot.Y)
                || IsBlock(spot.X, spot.Y - 1) || IsBlock(spot.X, spot.Y + 1);
        }
    }
}
