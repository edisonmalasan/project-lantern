using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    // What was asked for and not answered yet. The screens show it as moving: it still lies where it lay.
    public sealed partial class WorldGuest
    {
        private sealed class Moving
        {
            /// <summary>One of this goes into the World, or null.</summary>
            public Thing Used;
            /// <summary>Out of this place of the bag.</summary>
            public int From;
            /// <summary>One such back wall goes up, out of the bag, or None.</summary>
            public WallKind Wall;
            public Spot Chest;
            /// <summary>Which places of the bag and of that chest it may change.</summary>
            public Func<Place, bool> Changes = place => false;
            public int? Recipe, Loose;
            /// <summary>Where they take what is there for each player.</summary>
            public Spot? Find;
            /// <summary>Where something is put on or taken off.</summary>
            public WearPlace? Worn;
            /// <summary>One small thrown thing was stopped by the moths round this player.</summary>
            public bool StopsShot;
            public bool Shelf;

            public static Moving Between(Spot chest, params Place[] places) => new Moving { Chest = chest, Changes = place => places.Contains(place) };
            public static Moving InBag(params int[] places) => new Moving { Changes = place => !place.IsInChest && places.Contains(place.Number) };
        }

        internal void ConnectionEnded() => moving.Clear();

        // By the number of the request.
        private readonly Dictionary<int, Moving> moving = new Dictionary<int, Moving>();

        /// <summary>Whether the Host was asked for something that may change this place of the bag, and has not answered yet.</summary>
        public bool IsMoving(int bagPlace) => moving.Values.Any(one => one.Changes(Lantern.Rules.Place.InBag(bagPlace)));

        /// <summary>The same for a place in the chest at this Spot.</summary>
        public bool IsMoving(Spot chest, int place) =>
            moving.Values.Any(one => one.Chest == chest && one.Changes(Lantern.Rules.Place.InChest(place)));

        /// <summary>Whether this loose thing was asked for, by the Host's number, and there is no answer yet.</summary>
        public bool IsPickingUp(int id) => moving.Values.Any(one => one.Loose == id);

        /// <summary>Whether this recipe was asked for, and there is no answer yet.</summary>
        public bool IsMaking(int recipe) => moving.Values.Any(one => one.Recipe == recipe);

        // Which places a wish for the whole chest may change. Null for a mark, which moves nothing.
        private static Moving MovedBy(ChestWish wish, Spot chest)
        {
            switch (wish)
            {
                case ChestWish.NotForCrafting:
                case ChestWish.ForCrafting:
                    return null;
                case ChestWish.Sort:
                    return new Moving { Chest = chest, Changes = place => place.IsInChest };
                default:
                    return new Moving { Chest = chest, Changes = place => true };
            }
        }
    }
}
