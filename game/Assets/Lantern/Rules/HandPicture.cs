using System;
using System.IO;
using Deed = Lantern.Rules.WorldHand.Deed;

namespace Lantern.Rules
{
    /// <summary>One step of the hand, on this PC or a friend's. Push lasts one step, at its Spot.</summary>
    public readonly struct HandPicture
    {
        public readonly WorldHand.Deed Action;
        public readonly Spot? Target, Second;
        public readonly double Duration, Progress;
        public Spot? Push => Action is Deed.Place or Deed.Pick or Deed.TakeBack ? Target : null;

        internal HandPicture(WorldHand.Deed action, Spot? target, Spot? second, double duration, double progress)
        {
            Action = action;
            Target = target;
            Second = second;
            Duration = duration;
            Progress = progress;
        }
    }

    // One start, including its network time, or one push. Null ends a swing.
    internal sealed class HandMotion
    {
        public readonly Deed Action;
        public readonly Spot Target;
        public readonly Spot? Second;
        public readonly double Start, Duration;
        public bool Swings => Action is Deed.Dig or Deed.Cut;

        public HandMotion(Deed action, Spot target, Spot? second = null, double start = 0, double duration = 0)
        {
            Action = action;
            Target = target;
            Second = second;
            Start = start;
            Duration = duration;
        }

        public HandPicture At(double now) => new HandPicture(Action, Target, Second, Duration,
            Swings ? Math.Max(0, Math.Min(1, (now - Start) / Duration)) : 0);

        public static void Write(BinaryWriter writer, HandMotion motion)
        {
            writer.Write((byte)(motion?.Action ?? Deed.None));
            if (motion == null)
                return;
            Messages.Write(writer, motion.Target);
            if (!motion.Swings)
                return;
            writer.Write(motion.Second.HasValue);
            if (motion.Second is Spot second)
                Messages.Write(writer, second);
            writer.Write(motion.Start);
            writer.Write(motion.Duration);
        }

        public static HandMotion Read(BinaryReader reader)
        {
            var deed = (Deed)Messages.ReadUpTo(reader, (int)Deed.TakeBack);
            if (deed == Deed.None)
                return null;
            Spot target = Messages.ReadSpot(reader);
            if (deed != Deed.Dig && deed != Deed.Cut)
                return new HandMotion(deed, target);
            Spot? second = PackedRecord.ReadYesOrNo(reader) ? Messages.ReadSpot(reader) : (Spot?)null;
            double start = Messages.ReadTime(reader), duration = Messages.ReadTime(reader);
            if (duration <= 0 || (second is Spot other && (deed != Deed.Dig || target.X != other.X || Math.Abs(target.Y - other.Y) != 1)))
                throw new InvalidDataException("That is no swing.");
            return new HandMotion(deed, target, second, start, duration);
        }
    }
}
