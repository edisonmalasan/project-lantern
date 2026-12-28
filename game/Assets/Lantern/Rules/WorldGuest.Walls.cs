using System.Linq;

namespace Lantern.Rules
{
    // Back walls: docs/sandbox/ticket-back-walls.md (#89).
    public sealed partial class WorldGuest
    {
        /// <summary>
        /// Puts up a back wall, out of the loose ones in the bag or out of a Block. None if it may: then it is there at once,
        /// and the Host is asked. It leaves the bag when the Host has said so. For a whole box ask WallPlacing.Box, and this
        /// for each of its Spots until it says no.
        /// </summary>
        public Refusal PlaceWall(Spot spot, WallKind wall, Body player)
        {
            if (!IsIn || IsUnknown(spot))
                return Refusal.Protected;
            if (IsStallProtected(spot))
                return Refusal.StallProtected;
            Refusal refusal = WallBag.Take(Left(), wall);
            if (refusal != Refusal.None)
                return refusal;
            BlockRequest request = default;
            refusal = guess != null ? guess.PlaceWall(spot, wall, player, out request)
                : WallPlacing.MayPlace(World, spot, wall, player, Objects.IsWallProtected);
            if (refusal != Refusal.None)
                return refusal;
            Ask(MessageKind.PlaceWall, guess != null ? request.Number : NextNumber(), player, writer =>
            {
                Messages.Write(writer, spot);
                writer.Write((ushort)wall);
            }, new Moving { Wall = wall });
            return Refusal.None;
        }

        /// <summary>
        /// Takes a back wall down with the hammer that is worn. None if it may: then it is gone at once, and the Host is asked.
        /// One swing takes WallDigging.MostInASwing, one above the other: ask for each.
        /// </summary>
        public Refusal BreakWall(Spot spot, Body player)
        {
            if (!IsIn || IsUnknown(spot))
                return Refusal.Protected;
            if (IsStallProtected(spot))
                return Refusal.StallProtected;
            int hammer = character.Bag.PowerOf(Tool.Hammer);
            WallKind saw = World[spot].Wall;
            BlockRequest request = default;
            Refusal refusal = guess != null ? guess.BreakWall(spot, hammer, player, out request)
                : WallDigging.MayBreak(World, spot, hammer, player, Objects.NeedsWall);
            if (refusal == Refusal.None)
                Send(MessageKind.BreakWall, guess != null ? request.Number : NextNumber(), player, writer =>
                {
                    Messages.Write(writer, spot);
                    writer.Write((ushort)saw);
                });
            return refusal;
        }

        private bool IsUnknown(Spot spot) => Ground != null && Ground.IsUnknown(spot);

        // What the bag will hold when the Host has said yes to all that is on its way into the World.
        private Bag Left()
        {
            Bag left = character.Bag.Copy();
            foreach (Moving one in moving.OrderBy(one => one.Key).Select(one => one.Value))
                if (one.Wall != WallKind.None)
                    WallBag.Take(left, one.Wall);
                // Out of its own place, as on the Host. If the last there has gone already, out of the next.
                else if (one.Used != null && !left.Use(one.From, one.Used))
                    for (int place = 1; place < Bag.Places; place++)
                        if (left[place].Thing == one.Used)
                        {
                            left.Take(place, one.Used, 1);
                            break;
                        }
            return left;
        }
    }
}
