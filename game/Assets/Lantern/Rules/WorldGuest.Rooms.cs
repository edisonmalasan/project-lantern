using System.IO;

namespace Lantern.Rules
{
    // The card of a door: docs/sandbox/ticket-rooms.md (#90).
    public sealed partial class WorldGuest
    {
        // The door whose card is open, and what the Host said of it last.
        private Spot? watched;
        private RoomReport doorSays;

        /// <summary>
        /// What the open card shows: whether the space behind the door is a room, and what is missing. It changes while somebody
        /// builds. Null until the Host has answered, and once the door is gone: then the card shuts. Only the Host can say it,
        /// for no other PC has all of the World.
        /// </summary>
        public RoomReport DoorSays => watched is Spot door && Objects[door]?.Kind == ObjectKind.Door ? doorSays : null;

        /// <summary>
        /// Opens the card of this door, either of whose Spots will do. One card at a time: the one before is shut. It is about
        /// the side where the player stands now, wherever they go afterwards.
        /// </summary>
        public Refusal WatchDoor(Spot spot, Body player)
        {
            WorldObject it = !IsIn || Ground != null && Ground.IsUnknown(spot) ? null : Objects[spot];
            if (it?.Kind != ObjectKind.Door)
                return Refusal.NothingThere;
            // First, for the Host's own player has the answer before Ask is over.
            watched = it.Spot;
            doorSays = null;
            Ask(MessageKind.WatchDoor, player, writer => Messages.Write(writer, it.Spot));
            return Refusal.None;
        }

        /// <summary>The card is shut. Nothing if none is open.</summary>
        public void StopWatching(Body player)
        {
            if (watched == null)
                return;
            watched = null;
            doorSays = null;
            Ask(MessageKind.StopWatching, player, writer => { });
        }

        // Whether it was about that.
        private bool HearOfRooms(MessageKind kind, BinaryReader reader)
        {
            if (kind != MessageKind.DoorReport)
                return false;
            (Spot door, RoomReport report) = Messages.ReadAll(reader, r =>
            {
                Spot spot = Messages.ReadSpot(r);
                return (spot, PackedRecord.ReadYesOrNo(r) ? Messages.ReadReport(r, spot) : null);
            });
            // One about the card before this one may still have been on its way.
            if (door == watched)
                doorSays = report;
            return true;
        }
    }
}
