using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// The small extra on a weapon, an Accessory or a pick. The numbers are saved: never change one, add new ones at
    /// the end, and let Thing.NewestTuning follow.
    /// </summary>
    public enum Tuning : byte
    {
        None = 0,
        Snappy = 1,
        Long = 2,
        Shoving = 3,
        Biting = 4,
        Glowing = 5,
        Airy = 6,
        Taut = 7,
        Waiting = 8,
        Stubborn = 9,
        Giving = 10,
        Jingling = 11,
        Friendly = 12,
        Sturdy = 13,
        Striding = 14,
        Beaming = 15,
        Muffled = 16,
        Generous = 17
    }

    /// <summary>
    /// One thing that can lie in a bag, with all that makes it different from another of its kind. It never changes:
    /// tuning or dyeing gives another Thing. Two that are the same in every way are equal and share a place.
    /// A plain ItemKind can be used wherever a Thing is asked for; ItemKind.None is null.
    /// </summary>
    public sealed class Thing : IEquatable<Thing>
    {
        internal const Tuning NewestTuning = Tuning.Generous;
        internal const int LastStage = 8, MostParts = 6, MostJoins = 8;

        /// <summary>
        /// Parts, their parts, and so on, all together. The largest thing in the sheets, the Good Watch, has 17
        /// (docs/sandbox/gear-and-growing.md, section 4). Without a limit one saved thing could fill the memory.
        /// </summary>
        internal const int MostPartsInAll = 32;

        private static readonly Thing[] noParts = new Thing[0];
        private readonly Thing[] parts;

        public readonly ItemKind Kind;

        /// <summary>1 to 8. An upgrade raises it above the stage in which its kind is found.</summary>
        public readonly int Stage;
        public readonly Tuning Tuning;

        /// <summary>The number of a dye, or 0 for its own colour. Which number is which dye is not decided yet.</summary>
        public readonly byte Colour;

        /// <summary>What was joined into it, in that order, so that it can be taken apart again. Mostly empty.</summary>
        public IReadOnlyList<Thing> Parts => parts;

        /// <summary>How often things were joined, one after the other, to make this. 0 for a simple thing.</summary>
        internal readonly int Joins;

        /// <summary>Parts, their parts, and so on.</summary>
        internal readonly int PartsInAll;

        /// <summary>Stage 0 means the stage in which its kind is found.</summary>
        public Thing(ItemKind kind, int stage = 0, Tuning tuning = Tuning.None, byte colour = 0, params Thing[] parts)
        {
            if (parts == null)
                throw new ArgumentNullException(nameof(parts));
            int first = Item.Of(kind).Stage;
            if (stage != 0 && (stage < first || stage > LastStage))
                throw new ArgumentOutOfRangeException(nameof(stage), stage, $"{kind} has stage {first} to {LastStage}.");
            if (tuning > NewestTuning)
                throw new ArgumentOutOfRangeException(nameof(tuning), tuning, "There is no such Tuning.");
            if (parts.Length > MostParts || parts.Contains(null))
                throw new ArgumentException($"A thing is joined from at most {MostParts} others, and none may be missing.", nameof(parts));

            Kind = kind;
            Stage = stage == 0 ? first : stage;
            Tuning = tuning;
            Colour = colour;
            // A copy, so that nobody can change it from outside.
            this.parts = parts.Length == 0 ? noParts : (Thing[])parts.Clone();
            foreach (Thing part in this.parts)
            {
                Joins = Math.Max(Joins, 1 + part.Joins);
                PartsInAll += 1 + part.PartsInAll;
            }
            if (Joins > MostJoins || PartsInAll > MostPartsInAll)
                throw new ArgumentException($"At most {MostJoins} joins, one after the other, and {MostPartsInAll} parts in all.", nameof(parts));
        }

        public static implicit operator Thing(ItemKind kind) => kind == ItemKind.None ? null : new Thing(kind);

        public bool Equals(Thing other) => !(other is null) && Kind == other.Kind && Stage == other.Stage
            && Tuning == other.Tuning && Colour == other.Colour && parts.SequenceEqual(other.parts);

        public override bool Equals(object other) => Equals(other as Thing);
        public override int GetHashCode() => HashCode.Combine(Kind, Stage, Tuning, Colour, parts.Length);
        public static bool operator ==(Thing a, Thing b) => a is null ? b is null : a.Equals(b);
        public static bool operator !=(Thing a, Thing b) => !(a == b);

        public override string ToString() => $"{Kind} stage {Stage}, {Tuning}, colour {Colour}"
            + (parts.Length == 0 ? "" : $" ({string.Join(" + ", (object[])parts)})");
    }

    /// <summary>Some things that are the same in every way, at most as many as fit in one place. The default is nothing.</summary>
    public readonly struct Stack : IEquatable<Stack>
    {
        /// <summary>Null if this is nothing.</summary>
        public readonly Thing Thing;
        public readonly int Count;

        public Stack(Thing thing, int count)
        {
            if (thing is null)
                throw new ArgumentNullException(nameof(thing));
            int largest = Item.Of(thing.Kind).Largest;
            if (count < 1 || count > largest)
                throw new ArgumentOutOfRangeException(nameof(count), count, $"One place holds 1 to {largest} of {thing.Kind}.");
            Thing = thing;
            Count = count;
        }

        public bool IsNothing => Count == 0;
        public ItemKind Kind => IsNothing ? ItemKind.None : Thing.Kind;

        /// <summary>The same things, but this many. Nothing for 0.</summary>
        internal Stack With(int count) => count == 0 ? default : new Stack(Thing, count);

        /// <summary>
        /// Puts as many of the one onto the other as fit there, if they are the same. Both change, their sum never does.
        /// False if none could move.
        /// </summary>
        internal static bool Pour(ref Stack from, ref Stack onto)
        {
            if (from.IsNothing || from.Thing != onto.Thing)
                return false;
            int moved = Math.Min(from.Count, Item.Of(onto.Kind).Largest - onto.Count);
            onto = onto.With(onto.Count + moved);
            from = from.With(from.Count - moved);
            return moved > 0;
        }

        public bool Equals(Stack other) => Count == other.Count && Thing == other.Thing;
        public override bool Equals(object other) => other is Stack stack && Equals(stack);
        public override int GetHashCode() => HashCode.Combine(Thing, Count);
        public static bool operator ==(Stack a, Stack b) => a.Equals(b);
        public static bool operator !=(Stack a, Stack b) => !a.Equals(b);
        public override string ToString() => IsNothing ? "nothing" : $"{Count} x {Thing}";
    }
}
