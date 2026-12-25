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
            public int? Of;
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
        /// </summary>
        public void SeeBossPart(int boss, int part, Body? body, int? partOf = null)
        {
            BossThere there = Fighting(boss);
            if (there.Parts.All(one => one.Number != part))
                throw new InvalidOperationException("The boss has no such part.");
            if (!(body is Body at))
            {
                there.PartBodies.Remove(part);
                return;
            }
            if (!there.PartBodies.TryGetValue(part, out PartThere seen))
                there.PartBodies.Add(part, seen = new PartThere());
            seen.Body = at;
            seen.Of = partOf;
        }

        private Body? BodyOfPart(HitTarget target) =>
            bosses.TryGetValue(target.Number, out BossThere there) && there.PartBodies.TryGetValue(target.Part, out PartThere part)
                ? part.Body
                : (Body?)null;

        // The number the weapons know a target by. One blow hurts only one of those that have the same.
        private int EnemyOf(HitTarget target)
        {
            if (target.Part == 0)
                return target.Enemy;
            int? of = bosses.TryGetValue(target.Number, out BossThere there) && there.PartBodies.TryGetValue(target.Part, out PartThere part)
                ? part.Of
                : null;
            return HitTarget.BossPart(target.Number, (byte)(of ?? target.Part)).Enemy;
        }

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
            HitTarget target = HitTarget.BossPart(there.Now.Boss, part);
            Weapons.Doors.Gone(target.Enemy);
            Follow(target, null);
            there.PartBodies.Remove(part);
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
        });
    }
}
