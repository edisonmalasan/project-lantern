using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>The numbers are saved and sent: never change one.</summary>
    public enum TrapKind : byte
    {
        PinOrgan = 1,
        TripThread = 2
    }

    /// <summary>One device of a World.</summary>
    public sealed class Trap
    {
        public readonly int Number;
        public readonly TrapKind Kind;
        /// <summary>Where it is: for a thread, one of its ends, and End is the other.</summary>
        public readonly Spot At, End;
        public readonly bool FacesRight;
        /// <summary>The thread that an organ is tied to, or 0.</summary>
        public int TiedTo { get; internal set; }
        /// <summary>Null for a thread. Only WorldTraps steps it.</summary>
        public PinOrgan Organ { get; internal set; }
        // Seconds until a thread is ready.
        internal double Wait;
        // The going-off that is under way.
        internal TrapShot Now;

        internal Trap(int number, TrapKind kind, Spot at, Spot end, bool facesRight)
        {
            Number = number;
            Kind = kind;
            At = at;
            End = end;
            FacesRight = facesRight;
        }
    }

    // One time that an organ went off, for as long as news of a hit may still come. In no file.
    internal sealed class TrapShot
    {
        public Trap Of;
        public Guid Activation;
        // When its key began to turn, by the Host's clock: what a PC names it by.
        public double Began;
        public double? Ended;
        // How far from the muzzle each pin was stopped by a wall or a Mob, and which have hit a player.
        public readonly double[] StoppedAt = Enumerable.Repeat(double.PositiveInfinity, PinOrgan.Pins).ToArray();
        public readonly bool[] Taken = new bool[PinOrgan.Pins];
    }

    /// <summary>
    /// The traps of a World, only on the Host, saved with it. It steps them, ties them together and says whether a pin can
    /// have hit a player. It takes no health itself and changes no Block.
    /// A circuit, which is a thread with its organs or one organ alone, runs only while all of it is near some player, and
    /// its time with it (docs/sandbox/events-and-places.md, "Out of loaded ground").
    /// </summary>
    public sealed class WorldTraps
    {
        /// <summary>So many organs turn their key or fire at once. More wait in the order in which they were set off.</summary>
        public const int MostMoving = 12;
        // News of a hit may be so late, or so far ahead of the Host's clock, in seconds.
        private const double Late = 3, Ahead = 0.1;
        // How far off a body may be from where the pin was, along its way and up or down, in Blocks.
        private const float SlackAlong = 1, SlackAcross = 0.5f;

        private readonly SortedDictionary<int, Trap> traps = new SortedDictionary<int, Trap>();
        private readonly List<(int Number, Guid Activation)> queue = new List<(int, Guid)>();
        private readonly List<TrapShot> shots = new List<TrapShot>();
        // Whom each activation has hurt: tied organs share it.
        private readonly Dictionary<Guid, HashSet<Guid>> hurt = new Dictionary<Guid, HashSet<Guid>>();
        private int last;

        public IReadOnlyList<Trap> All => traps.Values.ToList();

        public Trap Find(int number) => traps.TryGetValue(number, out Trap trap) ? trap : null;

        public int AddOrgan(Spot at, bool facesRight, int tiedTo = 0)
        {
            if (tiedTo != 0 && Find(tiedTo)?.Kind != TrapKind.TripThread)
                throw new ArgumentException("There is no such thread.", nameof(tiedTo));
            var trap = new Trap(++last, TrapKind.PinOrgan, at, at, facesRight) { TiedTo = tiedTo };
            trap.Organ = Organ(trap, default);
            traps.Add(trap.Number, trap);
            return trap.Number;
        }

        public int AddThread(Spot from, Spot to)
        {
            if (!TripThread.MayStretch(from, to))
                throw new ArgumentException("No thread stretches like that.", nameof(to));
            var trap = new Trap(++last, TrapKind.TripThread, from, to, false);
            traps.Add(trap.Number, trap);
            return trap.Number;
        }

        // It never looks for itself: here it is decided who may go off.
        private static PinOrgan Organ(Trap trap, PinOrganState state) =>
            new PinOrgan(trap.At, trap.FacesRight, state, wired: true);

        public bool Remove(int number)
        {
            if (!traps.Remove(number))
                return false;
            queue.RemoveAll(one => one.Number == number);
            shots.RemoveAll(one => one.Of.Number == number);
            foreach (Trap trap in traps.Values.Where(one => one.TiedTo == number))
                trap.TiedTo = 0;
            return true;
        }

        /// <summary>A Block may be gone: what stood on it goes with it.</summary>
        public void GroundChanged(World world, Spot spot)
        {
            if (!world.Contains(spot) || world[spot].Kind != BlockKind.None)
                return;
            foreach (Trap trap in traps.Values.ToList())
                if (StandsOn(trap, spot))
                    Remove(trap.Number);
        }

        // An organ stands on what is under it, a thread on what is under its lower end, a level one under either end.
        private static bool StandsOn(Trap trap, Spot spot)
        {
            int low = Math.Min(trap.At.Y, trap.End.Y);
            return spot.Y == low - 1 && (trap.At.Y == low && spot.X == trap.At.X || trap.End.Y == low && spot.X == trap.End.X);
        }

        /// <summary>When the organ's key began to turn, by the Host's clock, or null if it is not at work.</summary>
        public double? Began(int number) => Find(number)?.Now?.Began;

        // ---- Time

        // Every part of an organ and of its pins' way, or both ends of a thread; with a thread, all that is tied to it.
        private HashSet<Trap> Near(Func<Spot, bool> isNear)
        {
            bool Own(Trap trap) => isNear == null || isNear(trap.At) && isNear(trap.Kind == TrapKind.TripThread
                ? trap.End
                : new Spot(trap.At.X + (trap.FacesRight ? 1 : -1) * (int)PinOrgan.Far, trap.At.Y));

            var far = new HashSet<int>(traps.Values.Where(one => !Own(one)).Select(Circuit));
            return new HashSet<Trap>(traps.Values.Where(one => !far.Contains(Circuit(one))));
        }

        private static int Circuit(Trap trap) => trap.TiedTo != 0 ? trap.TiedTo : trap.Number;

        /// <summary>
        /// One step of the Host, which ends at now. players: who may set an organ off by coming before it; their pins are
        /// claimed, so no pin stops at them here. mobs: what pins stop at and what crosses threads. isNear: whether a Spot
        /// is near some player; null: everywhere. crossed: the threads that players have said they crossed since the step
        /// before. They count with what happens in this one, so that who is heard first does not matter.
        /// </summary>
        public IReadOnlyList<(int Trap, PinEvent What)> Passes(World world, double now, double seconds,
            IReadOnlyList<TrapBody> players, IReadOnlyList<TrapBody> mobs, Func<Spot, bool> isNear,
            IReadOnlyCollection<int> crossed = null)
        {
            var news = new List<(int, PinEvent)>();
            if (!(seconds > 0 && double.IsFinite(seconds) && double.IsFinite(now)))
                return news;
            HashSet<Trap> near = Near(isNear);
            // Only what was ready as the step began takes a new entry.
            List<Trap> threads = near.Where(one => one.Kind == TrapKind.TripThread && one.Wait <= PinOrgan.Soon).ToList();
            List<Trap> idle = near.Where(one => one.Organ?.Phase == PinPhase.Idle && one.TiedTo == 0).ToList();
            foreach (Trap thread in near.Where(one => one.Kind == TrapKind.TripThread))
                thread.Wait = Math.Max(0, thread.Wait - seconds);

            foreach (Trap trap in traps.Values.Where(one => near.Contains(one) && one.Organ != null))
                Step(world, trap, now, seconds, mobs, news);

            var set = new List<(Trap Organ, Guid Activation)>();
            foreach (Trap thread in threads)
                if (crossed != null && crossed.Contains(thread.Number)
                    || mobs.Any(one => one.Kind == TrapBodyKind.Mob && TripThread.Crosses(thread.At, thread.End, one.From, one.To)))
                    Fire(thread, set);
            if (idle.Count > 0)
            {
                List<TrapBody> all = players.Concat(mobs).ToList();
                foreach (Trap organ in idle)
                    if (organ.Organ.Enters(all))
                        set.Add((organ, Guid.NewGuid()));
            }
            SetOff(set, near, now);

            shots.RemoveAll(one => now - one.Ended > Late);
            foreach (Guid gone in hurt.Keys.Where(id => shots.All(one => one.Activation != id)).ToList())
                hurt.Remove(gone);
            return news;
        }

        private void Step(World world, Trap trap, double now, double seconds, IReadOnlyList<TrapBody> mobs,
            List<(int, PinEvent)> news)
        {
            PinOrgan organ = trap.Organ;
            if (organ.Phase == PinPhase.Idle)
                return;
            PinOrganState before = organ.Save();
            double began = now - seconds - before.Elapsed;
            TrapShot shot = trap.Now;
            if (shot == null)
            {
                // It comes from a file. What had stopped then hits nobody.
                shot = Shoot(trap, before.Activation, began);
                for (int pin = 0; pin < PinOrgan.Pins; pin++)
                    if ((before.Stopped & 1 << pin) != 0)
                        shot.StoppedAt[pin] = -1;
                HurtBy(before.Activation).UnionWith(before.Hit);
            }
            // It stood still for a while: its pins are where they were.
            else if (Math.Abs(shot.Began - began) > 0.001)
                shot.Began = began;

            HashSet<Guid> already = HurtBy(shot.Activation);
            organ.HurtElsewhere = already.Contains;
            foreach (PinEvent one in organ.Passes(world, seconds, mobs))
            {
                news.Add((trap.Number, one));
                if (one.News == PinNews.Hits)
                    already.Add(one.Who);
                else if (one.News == PinNews.Stops)
                    shot.StoppedAt[one.Pin] = Math.Abs(one.X - Muzzle(trap));
            }
            if (organ.Phase == PinPhase.Idle)
            {
                shot.Ended = now;
                trap.Now = null;
            }
        }

        private static int Muzzle(Trap trap) => trap.At.X + (trap.FacesRight ? 1 : 0);

        private HashSet<Guid> HurtBy(Guid activation)
        {
            if (!hurt.TryGetValue(activation, out HashSet<Guid> them))
                hurt.Add(activation, them = new HashSet<Guid>());
            return them;
        }

        private TrapShot Shoot(Trap trap, Guid activation, double began)
        {
            var shot = new TrapShot { Of = trap, Activation = activation, Began = began };
            shots.Add(shot);
            trap.Now = shot;
            return shot;
        }

        /// <summary>
        /// This thread is crossed here and now, outside a step. False if it is no thread, is not ready or does not run for
        /// want of somebody near.
        /// </summary>
        public bool Cross(int thread, double now, Func<Spot, bool> isNear)
        {
            Trap trap = Find(thread);
            if (trap == null || trap.Kind != TrapKind.TripThread || trap.Wait > PinOrgan.Soon)
                return false;
            HashSet<Trap> near = Near(isNear);
            if (!near.Contains(trap))
                return false;
            var set = new List<(Trap, Guid)>();
            Fire(trap, set);
            SetOff(set, near, now);
            return true;
        }

        private void Fire(Trap thread, List<(Trap, Guid)> set)
        {
            thread.Wait = TripThread.ResetsFor;
            Guid activation = Guid.NewGuid();
            foreach (Trap organ in traps.Values.Where(one => one.TiedTo == thread.Number))
                set.Add((organ, activation));
        }

        // What was set off in one step joins the queue by row and column, and as many go off as have a place.
        private void SetOff(List<(Trap Organ, Guid Activation)> set, HashSet<Trap> near, double now)
        {
            foreach ((Trap organ, Guid activation) in set.OrderBy(one => one.Organ.At.Y).ThenBy(one => one.Organ.At.X))
                // What is at work or resting uses the signal up.
                if (organ.Organ.Phase == PinPhase.Idle && queue.All(one => one.Number != organ.Number))
                    queue.Add((organ.Number, activation));

            int moving = near.Count(one => one.Organ?.Phase == PinPhase.Warning || one.Organ?.Phase == PinPhase.Firing);
            for (int i = 0; i < queue.Count && moving < MostMoving;)
            {
                Trap trap = Find(queue[i].Number);
                if (trap != null && !near.Contains(trap))
                {
                    i++;
                    continue;
                }
                if (trap?.Organ != null && trap.Organ.Signal(queue[i].Activation))
                {
                    Shoot(trap, queue[i].Activation, now);
                    moving++;
                }
                queue.RemoveAt(i);
            }
        }

        // ---- Who says that a pin hit them

        private TrapShot ShotOf(int organ, double began) =>
            shots.FirstOrDefault(one => one.Of.Number == organ && one.Began == began);

        /// <summary>
        /// Whether a player can have been hit as their PC says: that pin was in the air at that time, had got to where they
        /// are, had hit no player yet, and they were not hit in this activation. who is their character.
        /// </summary>
        public bool MayHit(int organ, double began, int pin, Guid who, Body there, double struck, double now)
        {
            TrapShot shot = ShotOf(organ, began);
            if (shot == null || pin < 0 || pin >= PinOrgan.Pins || shot.Taken[pin]
                || hurt.TryGetValue(shot.Activation, out HashSet<Guid> them) && them.Contains(who))
                return false;
            double fired = began + PinOrgan.FiresAt(pin);
            // Written so that a time that is no number is refused.
            if (!(struck <= now + Ahead && now - struck <= Late && struck >= fired - PinOrgan.Soon))
                return false;
            double gone = Math.Max(0, struck - fired) * PinOrgan.Speed;
            Trap trap = shot.Of;
            if (!(gone <= PinOrgan.Far && gone <= shot.StoppedAt[pin] + 0.01)
                || trap.Now == shot && !PinOrgan.Left(pin, trap.Organ.Save().Elapsed))
                return false;
            float left = there.X - there.Width / 2, right = there.X + there.Width / 2;
            float near = trap.FacesRight ? left - Muzzle(trap) : Muzzle(trap) - right, far = near + there.Width;
            return gone >= near - SlackAlong && gone <= far + SlackAlong
                && there.Y - there.Height / 2 - SlackAcross < trap.At.Y + 1 && there.Y + there.Height / 2 + SlackAcross > trap.At.Y;
        }

        /// <summary>After MayHit said yes and they are hurt: the pin flies no more, for anybody.</summary>
        public void Hits(int organ, double began, int pin, Guid who, double struck)
        {
            TrapShot shot = ShotOf(organ, began);
            if (shot == null)
                return;
            shot.Taken[pin] = true;
            HurtBy(shot.Activation).Add(who);
            if (shot.Of.Now == shot)
                shot.Of.Organ.Claim(pin, who, struck - began);
        }

        // ---- What a save keeps

        public byte[] Pack()
        {
            using var bytes = new MemoryStream();
            using var writer = new BinaryWriter(bytes);
            writer.Write(last);
            writer.Write(traps.Count);
            foreach (Trap trap in traps.Values)
            {
                byte[] one = Pack(trap);
                writer.Write(one.Length);
                writer.Write(one);
            }
            writer.Write(queue.Count);
            foreach ((int number, Guid activation) in queue)
            {
                writer.Write(number);
                writer.Write(activation.ToByteArray());
            }
            return bytes.ToArray();
        }

        private static byte[] Pack(Trap trap)
        {
            using var bytes = new MemoryStream();
            using var writer = new BinaryWriter(bytes);
            writer.Write(trap.Number);
            writer.Write((byte)trap.Kind);
            Messages.Write(writer, trap.At);
            if (trap.Kind == TrapKind.TripThread)
            {
                Messages.Write(writer, trap.End);
                writer.Write(trap.Wait);
                return bytes.ToArray();
            }
            writer.Write(trap.FacesRight);
            writer.Write(trap.TiedTo);
            PinOrganState state = trap.Organ.Save();
            writer.Write((byte)state.Phase);
            writer.Write(state.Elapsed);
            writer.Write(state.LastStop);
            writer.Write(state.Stopped);
            writer.Write(state.Activation.ToByteArray());
            writer.Write(state.Spent);
            writer.Write(state.Hit.Count);
            foreach (Guid who in state.Hit)
                writer.Write(who.ToByteArray());
            return bytes.ToArray();
        }

        /// <summary>
        /// Takes what Pack gave. A trap whose state is damaged is there again as a new, idle one, so that a World still
        /// opens; one of which not even its place can be read is left out.
        /// </summary>
        public void Unpack(byte[] packed)
        {
            using var reader = new BinaryReader(new MemoryStream(packed));
            traps.Clear();
            queue.Clear();
            shots.Clear();
            hurt.Clear();
            last = reader.ReadInt32();
            for (int i = reader.ReadInt32(); i > 0; i--)
            {
                int length = reader.ReadInt32();
                byte[] one = length >= 0 ? reader.ReadBytes(length) : null;
                if (one == null || one.Length != length)
                    throw new InvalidDataException("The traps end too soon.");
                Trap trap = Open(one);
                if (trap != null && !traps.ContainsKey(trap.Number))
                    traps.Add(trap.Number, trap);
            }
            foreach (Trap trap in traps.Values)
                if (trap.TiedTo != 0 && Find(trap.TiedTo)?.Kind != TrapKind.TripThread)
                    trap.TiedTo = 0;
            for (int i = reader.ReadInt32(); i > 0; i--)
                queue.Add((reader.ReadInt32(), new Guid(reader.ReadBytes(16))));
            last = Math.Max(last, traps.Count == 0 ? 0 : traps.Keys.Max());
        }

        private static Trap Open(byte[] packed)
        {
            using var reader = new BinaryReader(new MemoryStream(packed));
            Trap trap;
            try
            {
                int number = reader.ReadInt32();
                var kind = (TrapKind)reader.ReadByte();
                Spot at = Messages.ReadSpot(reader);
                if (kind == TrapKind.TripThread)
                {
                    Spot end = Messages.ReadSpot(reader);
                    double wait = reader.ReadDouble();
                    return number > 0 && TripThread.MayStretch(at, end)
                        ? new Trap(number, kind, at, end, false) { Wait = wait > 0 ? Math.Min(wait, TripThread.ResetsFor) : 0 }
                        : null;
                }
                if (number <= 0 || kind != TrapKind.PinOrgan)
                    return null;
                bool facesRight = reader.ReadBoolean();
                trap = new Trap(number, kind, at, at, facesRight) { TiedTo = reader.ReadInt32() };
            }
            catch (Exception wrong) when (wrong is IOException or InvalidDataException or ArgumentException)
            {
                return null;
            }

            PinOrganState state;
            try
            {
                var phase = (PinPhase)reader.ReadByte();
                double elapsed = reader.ReadDouble(), lastStop = reader.ReadDouble();
                int stopped = reader.ReadInt32();
                var activation = new Guid(reader.ReadBytes(16));
                bool spent = reader.ReadBoolean();
                var them = new List<Guid>();
                for (int i = reader.ReadInt32(); i > 0; i--)
                    them.Add(new Guid(reader.ReadBytes(16)));
                state = new PinOrganState(phase, elapsed, lastStop, stopped, them, activation, spent);
            }
            // The one check is PinOrganState's.
            catch (Exception wrong) when (wrong is IOException or ArgumentException)
            {
                state = default;
            }
            trap.Organ = Organ(trap, state);
            return trap;
        }
    }
}
