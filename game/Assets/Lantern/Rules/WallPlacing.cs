using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>Where a player may put up a back wall: docs/sandbox/ticket-back-walls.md, 3.</summary>
    public static class WallPlacing
    {
        /// <summary>
        /// Whether this player may put up such a wall there. Who or what stands before it does not matter, only a Block does.
        /// Whether they have one is a question for WallBag. isProtected names Spots whose back must stay as it is:
        /// WorldObjects.IsWallProtected.
        /// </summary>
        public static Refusal MayPlace(World world, Spot spot, WallKind wall, Body player, Predicate<Spot> isProtected = null) =>
            !WallType.IsKnown(wall) || !WallType.Of(wall).IsBuilt ? Refusal.CannotBePlaced
            : !player.Reaches(spot) ? Refusal.TooFar
            : !IsInside(world, spot) || isProtected != null && isProtected(spot) ? Refusal.Protected
            : world[spot].Kind != BlockKind.None ? Refusal.Taken
            : world[spot].Wall != WallKind.None ? Refusal.WallThere
            : !HasHold(world, spot) ? Refusal.NothingToHoldOn
            : Refusal.None;

        /// <summary>Not in the outermost rows and columns: they are the edge of the World.</summary>
        internal static bool IsInside(World world, Spot spot) =>
            spot.X > 0 && spot.Y > 0 && spot.X < world.Width - 1 && spot.Y < world.Height - 1;

        // Beside a Block or another back wall.
        private static bool HasHold(World world, Spot spot) => HasHold(at => world[at], spot);

        internal static bool HasHold(Func<Spot, Block> read, Spot spot) =>
            Beside(spot).Any(one => read(one).Kind != BlockKind.None || read(one).Wall != WallKind.None);

        private static IEnumerable<Spot> Beside(Spot spot)
        {
            yield return new Spot(spot.X, spot.Y - 1);
            yield return new Spot(spot.X - 1, spot.Y);
            yield return new Spot(spot.X + 1, spot.Y);
            yield return new Spot(spot.X, spot.Y + 1);
        }

        /// <summary>
        /// For filling a box on the back from one corner to the other: the Spots in it that can get a wall from where the
        /// player is, in the order in which to ask for them. Each has a hold once those before it are up, so that whoever runs out
        /// leaves no hole behind. What has nothing to hold on to is not among them.
        /// </summary>
        public static IReadOnlyList<Spot> Box(World world, Spot corner, Spot other, Body player, Predicate<Spot> isProtected = null)
        {
            var free = new HashSet<Spot>();
            // A box may be as large as the World, but nobody reaches further than this.
            int reach = (int)Body.Reach + 1, middleX = (int)Math.Floor(player.X), middleY = (int)Math.Floor(player.Y);
            for (int y = Math.Max(Math.Min(corner.Y, other.Y), middleY - reach); y <= Math.Min(Math.Max(corner.Y, other.Y), middleY + reach); y++)
                for (int x = Math.Max(Math.Min(corner.X, other.X), middleX - reach); x <= Math.Min(Math.Max(corner.X, other.X), middleX + reach); x++)
                    // Which kind it will be makes no difference here.
                    if (MayPlace(world, new Spot(x, y), WallKind.BuiltStone, player, isProtected) is Refusal.None or Refusal.NothingToHoldOn)
                        free.Add(new Spot(x, y));

            var order = new List<Spot>();
            List<Spot> next = free.Where(spot => HasHold(world, spot)).ToList();
            while (next.Count > 0)
            {
                next = next.OrderBy(spot => spot.Y).ThenBy(spot => spot.X).ToList();
                order.AddRange(next);
                free.ExceptWith(next);
                next = next.SelectMany(Beside).Where(free.Contains).Distinct().ToList();
            }
            return order;
        }
    }
}
