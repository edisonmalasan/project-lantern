using System;
using System.Collections.Generic;
using System.IO;

namespace Lantern.Rules
{
    // Saved and sent. Absence is an empty list, never another figure.
    public enum ResidentAct : byte
    {
        Stopped = 1, ToLamp = 2, Waiting = 3, ToRoom = 4, Housed = 5, Fallen = 6, ReturnPending = 7, RestorePending = 8
    }

    /// <summary>The last completed step. A step in progress is sent but never saved.</summary>
    public readonly struct ResidentState
    {
        public const double StepSeconds = 0.25;
        // Only in a World file. Beside the same wall the baker can be clinging or dropping past it.
        private const byte DropBit = 0x80;
        // Peg may take the unseen way only on the first trip, even across a save.
        private const byte ReturnBit = 0x40;
        internal readonly bool Returning;
        internal readonly bool Dropping;
        public readonly ResidentKind Kind;
        public readonly ResidentAct Act;
        public readonly Spot Feet;
        public readonly Spot? Door, Next;
        public readonly bool Right;
        public readonly long FellOn;
        public readonly double Since;

        public ResidentState(ResidentKind kind, ResidentAct act, Spot feet, Spot? door = null,
            bool right = false, long fellOn = 0, Spot? next = null, double since = 0, bool dropping = false, bool returning = false)
        {
            Kind = kind;
            Act = act;
            Feet = feet;
            Door = door;
            Right = right;
            FellOn = fellOn;
            Next = next;
            Since = since;
            Dropping = dropping;
            Returning = returning;
        }

        internal ResidentState OnReturn() => new ResidentState(Kind, Act, Feet, Door, Right, FellOn, Next, Since, Dropping, true);

        /// <summary>Middle of the feet in Blocks at Host time. A diagonal goes round its high corner.</summary>
        public (float X, float Y) FeetAt(double now)
        {
            if (Next is not Spot to)
                return (Feet.X + 0.5f, Feet.Y);
            float part = (float)Math.Clamp((now - Since) / StepSeconds, 0, 1);
            int dx = to.X - Feet.X, dy = to.Y - Feet.Y;
            float across = part, rise = part;
            if (dx != 0 && dy != 0)
            {
                float first = Math.Min(1, 2 * part), last = Math.Max(0, 2 * part - 1);
                (across, rise) = dy > 0 ? (last, first) : (first, last);
            }
            return (Feet.X + 0.5f + dx * across, Feet.Y + dy * rise);
        }

        internal void Write(BinaryWriter writer, bool step)
        {
            writer.Write((byte)Kind);
            writer.Write((byte)((byte)Act | (!step && Dropping ? DropBit : 0) | (!step && Returning ? ReturnBit : 0)));
            Messages.Write(writer, Feet);
            if (Act == ResidentAct.ToRoom)
            {
                Messages.Write(writer, Door.Value);
                writer.Write(Right);
            }
            if (Act == ResidentAct.Fallen)
                writer.Write(FellOn);
            if (!step)
                return;
            writer.Write(Next.HasValue);
            if (Next is Spot next)
            {
                Messages.Write(writer, next);
                writer.Write(Since);
            }
        }

        internal static ResidentState Read(BinaryReader reader, World world, bool step)
        {
            var kind = (ResidentKind)reader.ReadByte();
            if (kind != ResidentKind.Crumb && kind != ResidentKind.Peg)
                throw new InvalidDataException("Unknown Resident.");
            byte saved = reader.ReadByte();
            bool dropping = (saved & DropBit) != 0;
            bool returning = (saved & ReturnBit) != 0;
            var act = (ResidentAct)(saved & ~(DropBit | ReturnBit));
            if (returning && (step || kind != ResidentKind.Peg || act != ResidentAct.ToLamp))
                throw new InvalidDataException("Invalid return to the lamp.");
            if (dropping && (step || act != ResidentAct.ToLamp && act != ResidentAct.ToRoom))
                throw new InvalidDataException("Invalid Resident drop.");
            Spot feet = Messages.ReadSpot(reader);
            if (act == 0 || act > ResidentAct.RestorePending || kind == ResidentKind.Peg && act == ResidentAct.RestorePending
                || !world.Contains(feet) || feet.Y + 1 >= world.Height)
                throw new InvalidDataException("Invalid Resident.");
            Spot? door = null, next = null;
            bool right = false;
            double since = 0;
            if (act == ResidentAct.ToRoom)
            {
                door = Messages.ReadSpot(reader);
                if (!world.Contains(door.Value))
                    throw new InvalidDataException("Door outside the World.");
                right = PackedRecord.ReadYesOrNo(reader);
            }
            long fellOn = act == ResidentAct.Fallen ? reader.ReadInt64() : 0;
            if (fellOn < 0)
                throw new InvalidDataException("A fall before the first Bright.");
            if (step && PackedRecord.ReadYesOrNo(reader))
            {
                Spot to = Messages.ReadSpot(reader);
                if (act != ResidentAct.ToLamp && act != ResidentAct.ToRoom || !world.Contains(to) || to.Y + 1 >= world.Height
                    || to == feet || Math.Abs(to.X - feet.X) > 1 || Math.Abs(to.Y - feet.Y) > 1)
                    throw new InvalidDataException("Invalid step.");
                next = to;
                since = Messages.ReadTime(reader);
            }
            return new ResidentState(kind, act, feet, door, right, fellOn, next, since, dropping, returning);
        }
    }

    // Both ends of the line aim at a visible cell, but name the figure by its feet.
    internal static class WakeThread
    {
        public static Spot? Aim(World world, Body from, Spot feet, Func<Chunk, bool> known)
        {
            var head = new Spot(feet.X, feet.Y + 1);
            bool Sees(Spot cell)
            {
                float x = cell.X + 0.5f, y = cell.Y + 0.5f;
                if (!from.IsWithin(6, x, y))
                    return false;
                if (known != null)
                {
                    Chunk a = Chunk.Of(new Spot((int)Math.Floor(from.X), (int)Math.Floor(from.Y))), b = Chunk.Of(cell);
                    for (int i = Math.Min(a.X, b.X); i <= Math.Max(a.X, b.X); i++)
                        for (int j = Math.Min(a.Y, b.Y); j <= Math.Max(a.Y, b.Y); j++)
                            if (!known(new Chunk(i, j)))
                                return false;
                }
                return CellCast.First(world, from.X, from.Y, x, y, 0, platformsStop: false) == null;
            }

            bool lower = from.Y <= feet.Y + 1;
            Spot first = lower ? feet : head, other = lower ? head : feet;
            return Sees(first) ? first : Sees(other) ? other : (Spot?)null;
        }
    }

    /// <summary>One beat for both the flame and the sound. First also shows help.knock.</summary>
    public readonly struct ResidentKnock
    {
        public readonly ResidentKind Kind;
        public readonly float X, Y, Gain;
        public readonly bool First;

        internal ResidentKnock(ResidentKind kind, float x, float y, float distance, bool first)
        {
            Kind = kind;
            X = distance == 0 ? 0 : x / distance;
            Y = distance == 0 ? 0 : y / distance;
            Gain = 1 - 0.9f * distance / ResidentListener.Range;
            First = first;
        }
    }

    /// <summary>One per listener, stepped with WorldClock.Time even with the sound off.</summary>
    public sealed class ResidentListener
    {
        public const float Range = 40;
        private double? last;
        private bool heard;

        public ResidentKnock? Listen(IEnumerable<ResidentState> residents, Body listener, double time)
        {
            double after = last ?? time - 0.000001;
            last = time;
            if (time < 240)
                return null;
            double start = 240 + 4 * Math.Floor((time - 240) / 4);
            double beat = time >= start + 0.6 ? start + 0.6 : time >= start + 0.3 ? start + 0.3 : start;
            if (beat <= after)
                return null;
            float nearest = Range * Range;
            ResidentKnock? knock = null;
            foreach (ResidentState it in residents)
            {
                if (it.Act != ResidentAct.Stopped)
                    continue;
                float x = it.Feet.X + 0.5f - listener.X, y = it.Feet.Y + 1 - listener.Y;
                float square = x * x + y * y;
                if (square > nearest || square == nearest && knock.HasValue && it.Kind >= knock.Value.Kind)
                    continue;
                nearest = square;
                knock = new ResidentKnock(it.Kind, x, y, (float)Math.Sqrt(square), !heard);
            }
            heard |= knock.HasValue;
            return knock;
        }
    }
}
