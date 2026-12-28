using System.Collections.Generic;
using System.IO;

namespace Lantern.Rules
{
    public sealed partial class WorldGuest
    {
        private readonly Dictionary<ResidentKind, ResidentState> residents = new Dictionary<ResidentKind, ResidentState>();

        /// <summary>All Residents, even beyond the Chunks that have arrived.</summary>
        public IReadOnlyDictionary<ResidentKind, ResidentState> Residents => residents;

        /// <summary>Once for everybody present (resident.awake and crumb.wake), with the rescuer's number.</summary>
        public event System.Action<int> BakerWoke;
        /// <summary>Only for the rescuer (resident.follows).</summary>
        public event System.Action BakerFollows;
        /// <summary>Once on arrival for those present (resident.waits, resident.waits.do and crumb.no_room).</summary>
        public event System.Action BakerWaits;
        /// <summary>Once when they move into a room, for those present (resident.moved_in).</summary>
        public event System.Action BakerMovedIn;
        /// <summary>Show resident.fell once for a fall witnessed during play.</summary>
        public event System.Action BakerFell;
        /// <summary>A boss sent the baker home. Never inferred from the distance between updates.</summary>
        public event System.Action BakerSentHome;
        private readonly HashSet<ResidentKind> sentHome = new HashSet<ResidentKind>();
        /// <summary>Show refuse.no_light for one Light. A fresh hold is needed.</summary>
        public event System.Action WakeNeedsLight;

        /// <summary>The cell to point at for help.wake_thread. While Held.IsWake, show help.wake instead.</summary>
        public Spot? WakeAim(Body from) =>
            residents.TryGetValue(ResidentKind.Crumb, out ResidentState it) && it.Act == ResidentAct.Stopped
                && Objects[it.Feet]?.Kind == ObjectKind.Crumb
                ? WakeThread.Aim(World, from, it.Feet, Ground == null ? null : Ground.Has) : null;

        private ThreadEnd WakeEnd(ThreadEnd end)
        {
            if (end.To == ThreadTo.Object && residents.TryGetValue(ResidentKind.Crumb, out ResidentState it)
                && it.Act == ResidentAct.Stopped && it.Feet.X == end.Spot.X
                && (it.Feet.Y == end.Spot.Y || it.Feet.Y + 1 == end.Spot.Y))
                return ThreadEnd.Waking(it.Feet);
            return end;
        }

        private void HearResident(BinaryReader reader)
        {
            (ResidentState it, int? rescuer, bool sent) = Messages.ReadAll(reader, r =>
            {
                ResidentState state = ResidentState.Read(r, World, step: true);
                int? by = state.Act == ResidentAct.ToLamp && !state.Next.HasValue && r.BaseStream.Position < r.BaseStream.Length
                    ? r.ReadInt32() : (int?)null;
                bool marked = r.BaseStream.Position < r.BaseStream.Length;
                if (marked && (state.Act != ResidentAct.Waiting && state.Act != ResidentAct.Housed
                    && state.Act != ResidentAct.ReturnPending || r.ReadByte() != 1))
                    throw new InvalidDataException("Invalid sent-home mark.");
                return (state, by, marked);
            });
            bool knew = residents.TryGetValue(it.Kind, out ResidentState was);
            bool arrived = knew && it.Act == ResidentAct.Waiting && was.Act == ResidentAct.ToLamp;
            // The lamp itself may be in a room: then no walk to it is told.
            bool movedIn = knew && it.Act == ResidentAct.Housed
                && (was.Act == ResidentAct.ToLamp || was.Act == ResidentAct.Waiting || was.Act == ResidentAct.ToRoom);
            residents[it.Kind] = it;
            if (sent)
            {
                if (knew && sentHome.Add(it.Kind))
                    BakerSentHome?.Invoke();
                return;
            }
            if (knew && it.Act == ResidentAct.Fallen && was.Act != ResidentAct.Fallen)
                BakerFell?.Invoke();
            if (arrived)
                BakerWaits?.Invoke();
            if (movedIn)
                BakerMovedIn?.Invoke();
            if (rescuer is int winner)
            {
                BakerWoke?.Invoke(winner);
                if (Player == winner)
                    BakerFollows?.Invoke();
            }
        }
    }
}
