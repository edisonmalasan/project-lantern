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
            if (kind <= BlockKind.Frame || kind == BlockKind.HouseTimber || kind > Block.NewestKind || shape > Block.NewestShape)
                return Refusal.CannotBePlaced;
            // Platforms are made of Timber; no other kind has such an Item.
            if (shape == BlockShape.Platform && kind != BlockKind.Timber)
                return Refusal.CannotBePlaced;
            if (!player.Reaches(spot))
                return Refusal.TooFar;
            if (!world.Contains(spot) || isProtected != null && isProtected(spot))
                return Refusal.Protected;
            if (world[spot].Kind != BlockKind.None)
                return Refusal.Taken;
            if (!HasHold(world, spot))
                return Refusal.NothingToHoldOn;
            if (player.IsIn(spot, shape))
                return Refusal.SomebodyThere;
            foreach (Body other in others)
                if (other.IsIn(spot, shape))
                    return Refusal.SomebodyThere;
            return Refusal.None;
        }

        private static bool HasHold(World world, Spot spot) =>
            world[spot].Wall != WallKind.None
            || IsBlock(world, spot.X - 1, spot.Y) || IsBlock(world, spot.X + 1, spot.Y)
            || IsBlock(world, spot.X, spot.Y - 1) || IsBlock(world, spot.X, spot.Y + 1);

        private static bool IsBlock(World world, int x, int y) => world[new Spot(x, y)].Kind != BlockKind.None;
    }
}
