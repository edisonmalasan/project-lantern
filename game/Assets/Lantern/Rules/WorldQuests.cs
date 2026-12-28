using System;
using System.IO;

namespace Lantern.Rules
{
    /// <summary>Only the two endings and the door Peg came in by survive closing a World.</summary>
    public sealed class WorldQuests
    {
        public bool BunDone { get; internal set; }
        public bool DoorDone { get; internal set; }
        public Spot? Mark { get; internal set; }

        public byte[] Pack() => PackedRecord.Write('Q', writer =>
        {
            writer.Write(BunDone);
            WriteDoor(writer, DoorDone, Mark);
        });

        internal void Unpack(byte[] bytes, World world)
        {
            (BunDone, (DoorDone, Mark)) = PackedRecord.Read(bytes, 'Q', reader =>
                (PackedRecord.ReadYesOrNo(reader), ReadDoor(reader, world)));
        }

        internal static void WriteDoor(BinaryWriter writer, bool done, Spot? mark)
        {
            writer.Write(done);
            writer.Write(mark.HasValue);
            if (mark.HasValue)
                Messages.Write(writer, mark.Value);
        }

        internal static (bool, Spot?) ReadDoor(BinaryReader reader, World world)
        {
            bool done = PackedRecord.ReadYesOrNo(reader);
            Spot? mark = PackedRecord.ReadYesOrNo(reader) ? Messages.ReadSpot(reader) : (Spot?)null;
            if (mark is Spot at && (done || !world.Contains(at) || at.Y + 1 >= world.Height))
                throw new InvalidDataException("Invalid marked door.");
            return (done, mark);
        }
    }

    public enum QuestWish : byte { TakeBun = 1, GiveBun = 2, Door = 3 }
    public enum BunStage : byte { NotYet, Ready, Warm, Cold, Done }

    /// <summary>Only when a Quest ends. By is shared, the colours and Owed are personal.</summary>
    public readonly struct QuestReward
    {
        public readonly int By;
        public readonly bool Door, Owed;
        public readonly byte First, Second, Third;

        public QuestReward(int by, bool door, bool owed, byte first = 0, byte second = 0, byte third = 0)
        {
            By = by;
            Door = door;
            Owed = owed;
            First = first;
            Second = second;
            Third = third;
        }

        internal void Write(BinaryWriter writer)
        {
            writer.Write(By);
            writer.Write(Door);
            writer.Write(Owed);
            if (Door)
            {
                writer.Write(First);
                writer.Write(Second);
                writer.Write(Third);
            }
        }

        internal static QuestReward Read(BinaryReader reader)
        {
            int by = reader.ReadInt32();
            bool door = PackedRecord.ReadYesOrNo(reader), owed = PackedRecord.ReadYesOrNo(reader);
            if (!door)
                return new QuestReward(by, false, owed);
            byte a = reader.ReadByte(), b = reader.ReadByte(), c = reader.ReadByte();
            if (a < 1 || a > 12 || b < 1 || b > 12 || c < 1 || c > 12 || a == b || a == c || b == c)
                throw new InvalidDataException("Invalid paint reward.");
            return new QuestReward(by, true, owed, a, b, c);
        }
    }

    /// <summary>Seconds at the time of the message. A warm or cold bun without a carrier lies on the ground.</summary>
    public readonly struct QuestState
    {
        public readonly BunStage Bun;
        public readonly int? Carrier;
        public readonly float Seconds;
        public readonly bool? PegRight;
        public readonly int Depth;
        public readonly Spot? Mark;
        public readonly bool DoorDone;

        public QuestState(BunStage bun, int? carrier = null, float seconds = 0, bool? pegRight = null, int depth = 0,
            Spot? mark = null, bool doorDone = false)
        {
            Bun = bun;
            Carrier = carrier;
            Seconds = seconds;
            PegRight = pegRight;
            Depth = depth;
            Mark = mark;
            DoorDone = doorDone;
        }

        public byte[] Pack(QuestReward? reward = null)
        {
            QuestState state = this;
            return Messages.Write(MessageKind.Quests, writer =>
            {
                state.Write(writer);
                writer.Write(reward.HasValue);
                reward?.Write(writer);
            });
        }

        private void Write(BinaryWriter writer)
        {
            writer.Write((byte)Bun);
            if (Bun == BunStage.Warm || Bun == BunStage.Cold)
            {
                writer.Write(Carrier.HasValue);
                if (Carrier.HasValue)
                    writer.Write(Carrier.Value);
                if (Bun == BunStage.Warm)
                    writer.Write(Seconds);
            }
            writer.Write(PegRight.HasValue);
            if (PegRight.HasValue)
            {
                writer.Write(PegRight.Value);
                writer.Write(Depth);
            }
            WorldQuests.WriteDoor(writer, DoorDone, Mark);
        }

        internal static (QuestState, QuestReward?) Read(BinaryReader reader, World world, Func<int, bool> here)
        {
            var bun = (BunStage)Messages.ReadUpTo(reader, (int)BunStage.Done);
            int? carrier = null;
            float seconds = 0;
            if (bun == BunStage.Warm || bun == BunStage.Cold)
            {
                if (PackedRecord.ReadYesOrNo(reader))
                {
                    carrier = reader.ReadInt32();
                    if (!here(carrier.Value))
                        throw new InvalidDataException("Unknown carrier.");
                }
                if (bun == BunStage.Warm)
                {
                    seconds = reader.ReadSingle();
                    if (!(seconds > 0 && seconds <= 300))
                        throw new InvalidDataException("Invalid time left.");
                }
            }
            bool? right = null;
            int depth = 0;
            if (PackedRecord.ReadYesOrNo(reader))
            {
                right = PackedRecord.ReadYesOrNo(reader);
                depth = reader.ReadInt32();
                if (depth < 0 || depth > world.Height + 5 || depth % 10 != 0)
                    throw new InvalidDataException("Invalid directions.");
            }
            (bool done, Spot? mark) = WorldQuests.ReadDoor(reader, world);
            QuestReward? reward = PackedRecord.ReadYesOrNo(reader) ? QuestReward.Read(reader) : (QuestReward?)null;
            if (reward is QuestReward gift && (!here(gift.By) || !(gift.Door ? done : bun == BunStage.Done)))
                throw new InvalidDataException("Invalid Quest ending.");
            return (new QuestState(bun, carrier, seconds, right, depth, mark, done), reward);
        }
    }
}
