using System.IO;

namespace Lantern.Rules
{
    // The card of a door: docs/sandbox/ticket-rooms.md (#90).
    public sealed partial class WorldGuest
    {
        // The door whose card is open, and what the Host said of it last.
        private Spot? watched;
        private RoomReport doorSays;
        private int watchAsked;

        /// <summary>
        /// What the open card shows: whether the space behind the door is a room, and what is missing. It changes while somebody
        /// builds. Null until the Host has answered, and when no card is open (IsDoorWatched). Only the Host can say it, for no other PC
        /// has all of the World.
        /// </summary>
        public RoomReport DoorSays => watched is Spot door && Objects[door]?.Kind == ObjectKind.Door ? doorSays : null;

        /// <summary>
        /// Whether a card is open. No longer once its door is gone, or the Host has refused to look at it: then the screen shuts it.
        /// </summary>
        public bool IsDoorWatched => watched is Spot spot && Objects[spot]?.Kind == ObjectKind.Door;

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
            Ask(MessageKind.WatchDoor, watchAsked = NextNumber(), player, writer => Messages.Write(writer, it.Spot), null);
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

        // Of a card before this one it does not matter.
        private void HearDoorAnswer(int number, Refusal refusal)
        {
            if (number == watchAsked && refusal != Refusal.None)
                watched = null;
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
