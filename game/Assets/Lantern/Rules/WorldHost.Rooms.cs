using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    // The card of a door: docs/sandbox/ticket-rooms.md (#90).
    public sealed partial class WorldHost
    {
        private readonly WorldRooms rooms;

        private bool IsBossPlace(Spot spot) => plan != null && plan.Belfry.Contains(spot) || objects[spot]?.Kind == ObjectKind.EmptyPlot
            || bosses.Values.Any(there => there.Keeps.Any(place => place.Contains(spot))) || IsStillHis(spot);

        private void WatchDoor(Asked asked, Spot spot)
        {
            StopWatching(asked.Guest);
            WorldObject it = objects[spot];
            Refusal refusal = it?.Kind != ObjectKind.Door ? Refusal.NothingThere
                : asked.IsFarFromThere || !objects.Reaches(asked.There, it, Body.Reach) ? Refusal.TooFar
                : Refusal.None;
            if (refusal == Refusal.None)
            {
                asked.Guest.Watch = rooms.Watch(spot, asked.There.X);
                TellDoor(asked.Guest);
            }
            Finish(asked, refusal);
        }

        private void StopWatching(Guest guest)
        {
            if (guest.Watch != null)
                rooms.Stop(guest.Watch);
            guest.Watch = null;
        }

        // Nothing is looked at while nothing near a door that somebody watches has changed.
        private void TellDoors()
        {
            IReadOnlyList<RoomWatch> changed = rooms.TakeChanged();
            if (changed.Count == 0)
                return;
            foreach (Guest guest in Everybody())
                if (changed.Contains(guest.Watch))
                    TellDoor(guest);
        }

        // Without a report when the door is gone: then nobody watches it any longer.
        private static void TellDoor(Guest guest)
        {
            RoomWatch watch = guest.Watch;
            if (watch.Report == null)
                guest.Watch = null;
            guest.Send(Messages.Write(MessageKind.DoorReport, writer =>
            {
                Messages.Write(writer, watch.Door);
                writer.Write(watch.Report != null);
                if (watch.Report != null)
                    Messages.Write(writer, watch.Report);
            }));
        }
    }
}
