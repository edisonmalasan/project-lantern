using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>A trap as this PC knows it: enough to draw it, and to know where each of its pins is.</summary>
    public sealed class TrapSeen
    {
        public readonly int Number;
        public readonly TrapKind Kind;
        /// <summary>Where it is: for a thread one of its ends, and End is the other.</summary>
        public readonly Spot At, End;
        public readonly bool FacesRight;
        public readonly PinPhase Phase;
        /// <summary>When the organ's key began to turn, by the Host's clock.</summary>
        public readonly double Began;
        /// <summary>One bit for each pin that flies no more.</summary>
        public readonly int Stopped;

        private TrapSeen(int number, TrapKind kind, Spot at, Spot end, bool facesRight, PinPhase phase, double began, int stopped)
        {
            Number = number;
            Kind = kind;
            At = at;
            End = end;
            FacesRight = facesRight;
            Phase = phase;
            Began = began;
            Stopped = stopped;
        }

        /// <summary>Where the tip of this pin is across the World at this time of the Host's clock, or null.</summary>
        public float? PinAt(int pin, double time)
        {
            if (Kind != TrapKind.PinOrgan || Phase == PinPhase.Idle || pin < 0 || pin >= PinOrgan.Pins || (Stopped & 1 << pin) != 0)
                return null;
            double flown = (time - Began - PinOrgan.FiresAt(pin)) * PinOrgan.Speed;
            if (!(flown >= 0 && flown <= PinOrgan.Far))
                return null;
            return (float)(At.X + (FacesRight ? 1 + flown : -flown));
        }

        internal static byte[] Message(Trap trap) => Messages.Write(MessageKind.Trap, writer =>
        {
            writer.Write(trap.Number);
            writer.Write((byte)trap.Kind);
            Messages.Write(writer, trap.At);
            if (trap.Kind == TrapKind.TripThread)
            {
                Messages.Write(writer, trap.End);
                return;
            }
            PinOrganState state = trap.Organ.Save();
            writer.Write(trap.FacesRight);
            writer.Write((byte)state.Phase);
            writer.Write(trap.Now?.Began ?? 0);
            writer.Write((byte)state.Stopped);
        });

        // Kind 0: it is no more.
        internal static byte[] Gone(int number) => Messages.Write(MessageKind.Trap, writer =>
        {
            writer.Write(number);
            writer.Write((byte)0);
        });

        // Null: the trap of this number is gone.
        internal static TrapSeen Read(BinaryReader reader, out int number)
        {
            number = reader.ReadInt32();
            var kind = (TrapKind)Messages.ReadUpTo(reader, (int)TrapKind.TripThread);
            if (kind == 0)
                return null;
            Spot at = Messages.ReadSpot(reader);
            if (kind == TrapKind.TripThread)
            {
                Spot end = Messages.ReadSpot(reader);
                return TripThread.MayStretch(at, end)
                    ? new TrapSeen(number, kind, at, end, false, PinPhase.Idle, 0, 0)
                    : throw new InvalidDataException("No thread stretches like that.");
            }
            bool facesRight = reader.ReadBoolean();
            var phase = (PinPhase)Messages.ReadUpTo(reader, (int)PinPhase.Resetting);
            double began = Messages.ReadTime(reader);
            return new TrapSeen(number, kind, at, at, facesRight, phase, began, Messages.ReadUpTo(reader, PinOrgan.Every));
        }
    }

    public sealed partial class WorldGuest
    {
        private readonly SortedDictionary<int, TrapSeen> traps = new SortedDictionary<int, TrapSeen>();
        // The goings-off of which this player has said that a pin hit them: it hits them no more.
        private readonly HashSet<(int Organ, double Began)> struckBy = new HashSet<(int, double)>();

        /// <summary>The traps of the World, by the Host's numbers.</summary>
        public IReadOnlyDictionary<int, TrapSeen> Traps => traps;

        /// <summary>
        /// Call it in every step with where this player was and is, and the Host's time then and now; whoever was put
        /// somewhere, by a lamp, a door or a load, was there all along. A thread that they crossed is said at once. It
        /// gives the pins that met them on this PC: for each, BeHit at once, unless nothing hurts them yet.
        /// </summary>
        public IReadOnlyList<(HurtBy By, double Struck)> SweepTraps(Body was, Body now, double before, double time)
        {
            var hits = new List<(HurtBy, double)>();
            if (!IsIn || !lives.TryGetValue(Player, out LifeNow life) || life.State != LifeState.Stands)
                return hits;
            // A copy, for the Host's own player has the answer to a crossing at once.
            foreach (TrapSeen trap in traps.Values.ToList())
                if (trap.Kind == TrapKind.TripThread)
                {
                    if (TripThread.Crosses(trap.At, trap.End, was, now))
                        CrossLine(trap.Number, was, now);
                }
                else if (trap.Phase != PinPhase.Idle && !struckBy.Contains((trap.Number, trap.Began)))
                {
                    var organ = new PinOrgan(trap.At, trap.FacesRight);
                    int first = -1;
                    double struck = double.PositiveInfinity;
                    for (int pin = 0; pin < PinOrgan.Pins; pin++)
                        if ((trap.Stopped & 1 << pin) == 0 && organ.Reaches(World, pin, before - trap.Began, time - trap.Began,
                                was, now, out double part) && before + part * (time - before) < struck)
                        {
                            first = pin;
                            struck = before + part * (time - before);
                        }
                    if (first >= 0)
                        hits.Add((HurtBy.Trap(trap.Number, trap.Began, first), struck));
                }
            return hits;
        }

        /// <summary>This player went from the one place to the other and so crossed this thread. SweepTraps says it.</summary>
        public void CrossLine(int thread, Body from, Body to)
        {
            if (IsIn)
                Ask(MessageKind.CrossLine, to, writer =>
                {
                    writer.Write(thread);
                    writer.Write(from.X);
                    writer.Write(from.Y);
                    writer.Write(to.X);
                    writer.Write(to.Y);
                });
        }

        private void HearTrap(BinaryReader reader)
        {
            (TrapSeen trap, int number) = Messages.ReadAll(reader, r => (TrapSeen.Read(r, out int of), of));
            if (trap == null)
                traps.Remove(number);
            else
                traps[number] = trap;
        }
    }
}
