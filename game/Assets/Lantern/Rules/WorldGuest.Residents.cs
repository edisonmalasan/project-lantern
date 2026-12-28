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

        public event System.Action<int> PegWoke;
        public event System.Action PegFollows;
        public event System.Action PegWaits;
        public event System.Action PegMovedIn;
        public event System.Action PegFell;
        public event System.Action PegSentHome;

        private static bool Matches(ResidentState it, ObjectKind? kind) =>
            it.Kind == ResidentKind.Peg ? kind == ObjectKind.Peg : kind == ObjectKind.Crumb;

        /// <summary>The cell to point at for help.wake_thread. While Held.IsWake, show help.wake instead.</summary>
        public Spot? WakeAim(Body from)
        {
            foreach (ResidentState it in residents.Values)
                if (it.Act == ResidentAct.Stopped && Matches(it, Objects[it.Feet]?.Kind)
                    && WakeThread.Aim(World, from, it.Feet, Ground == null ? null : Ground.Has) is Spot aim)
                    return aim;
            return null;
        }

        private ThreadEnd WakeEnd(ThreadEnd end)
        {
            if (end.To == ThreadTo.Object)
                foreach (ResidentState it in residents.Values)
                    if (it.Act == ResidentAct.Stopped && it.Feet.X == end.Spot.X
                        && (it.Feet.Y == end.Spot.Y || it.Feet.Y + 1 == end.Spot.Y))
                        return ThreadEnd.Waking(it.Feet);
            return end;
        }

        private void HearResident(BinaryReader reader)
        {
            (ResidentState it, int? rescuer, byte move) = Messages.ReadAll(reader, r =>
            {
                ResidentState state = ResidentState.Read(r, World, step: true);
                int? by = state.Act == ResidentAct.ToLamp && !state.Next.HasValue && r.BaseStream.Position < r.BaseStream.Length
                    ? r.ReadInt32() : (int?)null;
                if (r.BaseStream.Position == r.BaseStream.Length)
                    return (state, by, (byte)0);
                byte mark = r.ReadByte();
                if (mark == 2 && state.Kind == ResidentKind.Peg && state.Act == ResidentAct.Waiting)
                    return (state, by, mark);
                if (state.Act != ResidentAct.Waiting && state.Act != ResidentAct.Housed
                    && state.Act != ResidentAct.ReturnPending || mark != 1)
                    throw new InvalidDataException("Invalid sent-home mark.");
                return (state, by, mark);
            });
            bool knew = residents.TryGetValue(it.Kind, out ResidentState was);
            bool arrived = knew && it.Act == ResidentAct.Waiting && was.Act == ResidentAct.ToLamp;
            // The lamp itself may be in a room: then no walk to it is told.
            bool movedIn = knew && it.Act == ResidentAct.Housed
                && (was.Act == ResidentAct.ToLamp || was.Act == ResidentAct.Waiting || was.Act == ResidentAct.ToRoom);
            residents[it.Kind] = it;
            bool peg = it.Kind == ResidentKind.Peg;
            if (move == 2)
                return;
            if (move == 1)
            {
                if (knew && sentHome.Add(it.Kind))
                    (peg ? PegSentHome : BakerSentHome)?.Invoke();
                return;
            }
            if (knew && it.Act == ResidentAct.Fallen && was.Act != ResidentAct.Fallen)
                (peg ? PegFell : BakerFell)?.Invoke();
            if (arrived)
                (peg ? PegWaits : BakerWaits)?.Invoke();
            if (movedIn)
                (peg ? PegMovedIn : BakerMovedIn)?.Invoke();
            if (rescuer is int winner)
            {
                (peg ? PegWoke : BakerWoke)?.Invoke(winner);
                if (Player == winner)
                    (peg ? PegFollows : BakerFollows)?.Invoke();
            }
        }
    }
}
