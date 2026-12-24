namespace Lantern.Rules
{
    /// <summary>
    /// What a player's PC asks the Host: to put an object down, to take one away, or to open or shut a door. Anything
    /// may stand in it, because it comes from another PC.
    /// </summary>
    public readonly struct ObjectRequest
    {
        internal enum Wish : byte { Place, Take, Open, Shut }

        /// <summary>Each request of a player to the ObjectHost has a higher number than the one before.</summary>
        public readonly int Number;

        /// <summary>For placing: the lowest left Spot. Otherwise any Spot of the object.</summary>
        public readonly Spot Spot;

        /// <summary>The middle of the player on their own PC as they asked. The Host sees them there only later.</summary>
        public readonly float FromX, FromY;

        internal readonly Wish What;

        /// <summary>For placing: the place in the bag, and what the player saw there.</summary>
        public readonly int BagPlace;
        public readonly Thing Thing;

        /// <summary>For taking: what the player saw there.</summary>
        public readonly ObjectKind Seen;

        private ObjectRequest(int number, Spot spot, float fromX, float fromY, Wish what, int bagPlace, Thing thing, ObjectKind seen)
        {
            Number = number;
            Spot = spot;
            FromX = fromX;
            FromY = fromY;
            What = what;
            BagPlace = bagPlace;
            Thing = thing;
            Seen = seen;
        }

        public static ObjectRequest Place(int number, Spot spot, float fromX, float fromY, int bagPlace, Thing thing) =>
            new ObjectRequest(number, spot, fromX, fromY, Wish.Place, bagPlace, thing, ObjectKind.None);

        public static ObjectRequest Take(int number, Spot spot, float fromX, float fromY, ObjectKind seen) =>
            new ObjectRequest(number, spot, fromX, fromY, Wish.Take, 0, null, seen);

        public static ObjectRequest UseDoor(int number, Spot spot, float fromX, float fromY, bool open) =>
            new ObjectRequest(number, spot, fromX, fromY, open ? Wish.Open : Wish.Shut, 0, null, ObjectKind.Door);
    }
}
