using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>What a beaten boss leaves for one character, besides its material.</summary>
    public readonly struct BossGift
    {
        /// <summary>A weapon to be given now, because its cards still lay open from the last win; else None.</summary>
        public readonly ItemKind Settled;

        /// <summary>So much more of the boss's material, for who has all its weapons and sees no cards.</summary>
        public readonly int Material;

        internal BossGift(ItemKind settled, int material)
        {
            Settled = settled;
            Material = material;
        }
    }

    /// <summary>
    /// What bosses gave to one character that they give only once, such as each weapon, and the cards that lie open before them. There is no hurry to choose, and
    /// however it ends, every win gives one weapon. The Host's; it belongs in the character's file beside the bag, so that
    /// a weapon and the choice it came from are saved together.
    /// </summary>
    public sealed class BossGifts
    {
        /// <summary>For who has every weapon the boss offers.</summary>
        public const int MaterialInstead = 8;

        private const char Mark = 'G';
        private const int MostCards = 2;

        private HashSet<ItemKind> given;
        private ItemKind[] cards;

        public BossGifts() : this(new ItemKind[0], new ItemKind[0]) { }

        /// <summary>As they were saved.</summary>
        public BossGifts(IEnumerable<ItemKind> given, IEnumerable<ItemKind> cards)
        {
            this.given = new HashSet<ItemKind>(given);
            this.cards = cards.ToArray();
        }

        public IReadOnlyCollection<ItemKind> Given => given;

        /// <summary>The weapons to choose from now: two, one or none.</summary>
        public IReadOnlyList<ItemKind> Cards => cards;

        /// <summary>
        /// A boss is beaten and offers these. Only what this character was never given and does not have lies on a card. has
        /// says what is in their bag. Of more than two, rolls draws two.
        /// </summary>
        public BossGift Offer(IReadOnlyList<ItemKind> weapons, Predicate<ItemKind> has, Rolls rolls = null)
        {
            ItemKind settled = Settle(has);
            List<ItemKind> left = weapons.Where(weapon => !given.Contains(weapon) && !has(weapon)).ToList();
            if (left.Count > MostCards && rolls == null)
                throw new ArgumentNullException(nameof(rolls));
            while (left.Count > MostCards)
                left.RemoveAt(rolls.OneOf(Enumerable.Repeat(1, left.Count).ToArray()));
            cards = left.ToArray();
            return new BossGift(settled, cards.Length == 0 ? MaterialInstead : 0);
        }

        /// <summary>The special thing of a boss's first win. True only the first time in a character's life.</summary>
        internal bool GivesOnce(ItemKind special) => given.Add(special);

        /// <summary>The weapon to give now, or None: they have chosen already, or it is on no card of theirs.</summary>
        public ItemKind Choose(ItemKind weapon)
        {
            if (!cards.Contains(weapon))
                return ItemKind.None;
            cards = new ItemKind[0];
            given.Add(weapon);
            return weapon;
        }

        /// <summary>
        /// A PackedRecord with the letter G: how many things were given, and those by their numbers; how many cards lie
        /// open, and those in their order.
        /// </summary>
        public byte[] Pack() => PackedRecord.Write(Mark, writer =>
        {
            foreach (ItemKind[] kinds in new[] { given.OrderBy(kind => kind).ToArray(), cards })
            {
                writer.Write((byte)kinds.Length);
                foreach (ItemKind kind in kinds)
                    writer.Write((ushort)kind);
            }
        });

        /// <summary>Throws InvalidDataException, and changes nothing, if the bytes are not what Pack writes.</summary>
        public void Unpack(byte[] packed) => (given, cards) = PackedRecord.Read(packed, Mark, reader =>
        {
            ItemKind[] gave = ReadKinds(reader), open = ReadKinds(reader);
            for (int i = 1; i < gave.Length; i++)
                if (gave[i] <= gave[i - 1])
                    throw new InvalidDataException("What was given is there twice or not in order.");
            if (open.Length > MostCards || open.Distinct().Count() != open.Length || open.Intersect(gave).Any())
                throw new InvalidDataException("Such cards never lie open.");
            return (new HashSet<ItemKind>(gave), open);
        });

        private static ItemKind[] ReadKinds(BinaryReader reader)
        {
            var kinds = new ItemKind[reader.ReadByte()];
            for (int i = 0; i < kinds.Length; i++)
            {
                kinds[i] = (ItemKind)reader.ReadUInt16();
                // Throws for None and for what this game does not know.
                Item.Of(kinds[i]);
            }
            return kinds;
        }

        /// <summary>
        /// They go without having chosen, or come back after a game that ended without a goodbye: the first card they do not
        /// have. None if no card lies open, so doing it twice gives nothing more.
        /// </summary>
        public ItemKind Settle(Predicate<ItemKind> has) =>
            cards.Length == 0 ? ItemKind.None : Choose(cards.Where(card => !has(card)).Append(cards[0]).First());
    }
}
