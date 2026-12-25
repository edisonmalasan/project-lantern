using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// What a back wall costs. Loose walls go first; when there are none left, one Block becomes four. Favourites are left
    /// alone, and of several stacks the one in the lowest place is used.
    /// </summary>
    public static class WallBag
    {
        /// <summary>How many of this wall somebody with this bag can still put up.</summary>
        public static int Available(Bag bag, WallKind wall) =>
            Count(bag, WallType.Of(wall).Item) + WallType.FromOneBlock * Count(bag, WallType.Of(wall).MadeFrom);

        /// <summary>
        /// Takes one wall out of the bag, if it is one that players build. After a no the bag is as it was. The caller puts the wall up in the same step.
        /// </summary>
        public static Refusal Take(Bag bag, WallKind wall)
        {
            if (!WallType.IsKnown(wall) || !WallType.Of(wall).IsBuilt)
                return Refusal.CannotBePlaced;
            WallType type = WallType.Of(wall);
            if (PlaceOf(bag, type.Item) is int lying)
            {
                bag.Take(lying, bag[lying].Thing, 1);
                return Refusal.None;
            }
            if (!(PlaceOf(bag, type.MadeFrom) is int block))
                return Refusal.NotInTheBag;

            // The Block may leave the place that the other walls need.
            Bag after = bag.Copy();
            if (!Cut(after, block, type).IsNothing)
                return Refusal.NoRoom;
            Cut(bag, block, type);
            return Refusal.None;
        }

        // Gives what did not fit.
        private static Stack Cut(Bag bag, int block, WallType type)
        {
            bag.Take(block, bag[block].Thing, 1);
            return bag.Add(new Stack(type.Item, WallType.FromOneBlock - 1));
        }

        private static int Count(Bag bag, ItemKind kind) =>
            kind == ItemKind.None ? 0 : Enumerable.Range(1, Bag.Places - 1).Where(place => IsUsed(bag, place, kind)).Sum(place => bag[place].Count);

        private static int? PlaceOf(Bag bag, ItemKind kind)
        {
            for (int place = 1; place < Bag.Places; place++)
                if (IsUsed(bag, place, kind))
                    return place;
            return null;
        }

        private static bool IsUsed(Bag bag, int place, ItemKind kind) =>
            !bag[place].IsNothing && bag[place].Kind == kind && !bag.IsFavourite(place);
    }
}
