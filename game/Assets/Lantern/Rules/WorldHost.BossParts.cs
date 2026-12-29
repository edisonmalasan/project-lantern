using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    // A boss with several parts (#74): what everybody hears of them, and which one a hit is on.
    public sealed partial class WorldHost
    {
        // Where a part can be hit, and whose number it has for the weapons: see EnemyOf.
        private sealed class PartThere
        {
            public Body Body;
            public byte? Of;
            public bool HoldsThread;
        }

        /// <summary>The parts of this boss as they were set last.</summary>
        public IReadOnlyList<BossPart> PartsOf(int boss) =>
            bosses.TryGetValue(boss, out BossThere there) ? there.Parts : Array.Empty<BossPart>();

        /// <summary>
        /// All the parts that this boss has now. Say so at every change: what is no longer in the list is gone. When the boss
        /// does not fight any longer, all are.
        /// </summary>
        public void SetBossParts(int boss, IReadOnlyList<BossPart> parts)
        {
            if (parts == null)
                throw new ArgumentNullException(nameof(parts));
            BossPart[] now = BossPart.Checked(parts);
            BossThere there = Fighting(boss);
            foreach (BossPart gone in there.Parts.Where(one => now.All(part => part.Number != one.Number)))
                ForgetPart(there, gone.Number);
            there.Parts = now;
            if (now.Length != there.PartsTold.Length || now.Zip(there.PartsTold, (part, told) => part.IsOnlyHurtSince(told)).Contains(false))
                TellParts(there);
        }

        /// <summary>
        /// Where the Host has this part of the boss now. Null for what cannot be hit. Call it as often as it moves, for a part
        /// that was set. partOf: a blow is on it or on that one, never on both, as with a bulge and the body it is in; 0 is the
        /// boss himself. Without it, it is a body of its own: one swing through two of those hurts each.
        /// holdsThread: a thread takes hold of it: count them with HoldersOf(ThreadEnd.OnBossPart). All let go when the part is
        /// gone, is nowhere, or no longer holds one.
        /// </summary>
        public void SeeBossPart(int boss, int part, Body? body, byte? partOf = null, bool holdsThread = false)
        {
            BossThere there = Fighting(boss);
            if (there.Parts.All(one => one.Number != part))
                throw new InvalidOperationException("The boss has no such part.");
            if (!(body is Body at))
            {
                LosePart(there, (byte)part);
                return;
            }
            if (!there.PartBodies.TryGetValue(part, out PartThere seen))
                there.PartBodies.Add(part, seen = new PartThere());
            seen.Body = at;
            seen.Of = partOf;
            seen.HoldsThread = holdsThread;
            if (!holdsThread)
                EndThreadsOn(ThreadEnd.OnBossPart(boss, (byte)part));
        }

        // Nothing can be done to it now.
        private void LosePart(BossThere there, byte part)
        {
            there.PartBodies.Remove(part);
            Follow(HitTarget.BossPart(there.Now.Boss, part), null);
            EndThreadsOn(ThreadEnd.OnBossPart(there.Now.Boss, part));
        }

        private PartThere PartAt(int boss, byte part) =>
            bosses.TryGetValue(boss, out BossThere there) && there.PartBodies.TryGetValue(part, out PartThere at) ? at : null;

        private Body? BodyOfPart(HitTarget target) => PartAt(target.Number, target.Part)?.Body;

        // The number the weapons know a target by. One blow hurts only one of those that have the same.
        private int EnemyOf(HitTarget target) => BodyWith(target).Enemy;

        // The body that this part is in, or the target itself.
        private HitTarget BodyWith(HitTarget target) => target.On == HitOn.Mob ? HitTarget.Mob(target.Number)
            : target.Part == 0 || !(PartAt(target.Number, target.Part)?.Of is byte of) ? target
            : of == 0 ? HitTarget.Boss(target.Number)
            : HitTarget.BossPart(target.Number, of);

        // What of a boss is a body of its own.
        private IEnumerable<(HitTarget Target, Body Body)> BodiesOfBosses() =>
            bosses.SelectMany(one => one.Value.PartBodies.Where(part => part.Value.Of == null)
                .Select(part => (HitTarget.BossPart(one.Key, (byte)part.Key), part.Value.Body)));

        private void FollowParts()
        {
            foreach (KeyValuePair<int, BossThere> one in bosses)
                foreach (BossPart part in one.Value.Parts)
                    Follow(HitTarget.BossPart(one.Key, part.Number),
                        one.Value.PartBodies.TryGetValue(part.Number, out PartThere there) ? there.Body : (Body?)null);
        }

        private void ForgetPart(BossThere there, byte part)
        {
            Weapons.Doors.Gone(HitTarget.BossPart(there.Now.Boss, part).Enemy);
            EndLineMarks(HitTarget.BossPart(there.Now.Boss, part), null);
            Weapons.Marks.Gone(HitTarget.BossPart(there.Now.Boss, part));
            ForgetStop(HitTarget.BossPart(there.Now.Boss, part));
            fires.Out(HitTarget.BossPart(there.Now.Boss, part));
            LosePart(there, part);
        }

        // It does not fight any longer. Every PC knows by itself that they are gone then.
        private void ForgetParts(BossThere there)
        {
            foreach (BossPart part in there.Parts)
                ForgetPart(there, part.Number);
            there.Parts = there.PartsTold = Array.Empty<BossPart>();
        }

        private void TellParts(BossThere there)
        {
            there.PartsTold = there.Parts;
            there.PartsToldNext = clock + BossHealthEvery;
            TellEverybody(AboutParts(there));
        }

        private void TellPartsHealth()
        {
            foreach (BossThere there in bosses.Values.ToList())
                if (clock >= there.PartsToldNext && !there.Parts.SequenceEqual(there.PartsTold))
                    TellParts(there);
        }

        private static byte[] AboutParts(BossThere there) => Messages.Write(MessageKind.BossParts, writer =>
        {
            writer.Write((ushort)there.Now.Boss);
            Messages.Write(writer, there.Parts);
            if (there.Now.Boss == NobodyHome.Number)
                foreach (BossPart part in there.Parts)
                    if (NobodySeats.Marker(part.Kind))
                        writer.Write(part.Sitter.Value);
        });
    }
}
