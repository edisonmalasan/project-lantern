using System;
using System.Collections.Generic;
using System.IO;

namespace Lantern.Rules
{
    // Shops (#94, #99). What is said about them and what a World keeps.

    /// <summary>Which of the six things a player asks of a shop. The numbers are sent: never change one.</summary>
    internal enum ShopWish : byte
    {
        Open = 1,
        Buy = 2,
        Sell = 3,
        Swap = 4,
        TakeBack = 5,
        Close = 6
    }

    /// <summary>Why a shop is shut. None while it is open and before it ever was. The numbers are sent: never change one.</summary>
    public enum ShopClosed : byte
    {
        None = 0,
        /// <summary>The player shut it.</summary>
        Chose = 1,
        Hit = 2,
        ResidentHit = 3,
        SentHome = 4,
        Fell = 5,
        Away = 6
    }

    /// <summary>One row of "Just sold": what was sold, what was paid for all of it, and the number by which it is taken back.</summary>
    public readonly struct SoldRow
    {
        public readonly int Number;
        public readonly Stack Things;
        public readonly int Coins;

        public SoldRow(int number, Stack things, int coins)
        {
            Number = number;
            Things = things;
            Coins = coins;
        }
    }

    // Private to one visit. Even after a row is taken back or expires, its number stays spent.
    internal sealed class JustSold
    {
        internal readonly List<SoldRow> Rows = new List<SoldRow>();
        private int lastNumber;

        internal void Add(Stack sold, int each, int received)
        {
            int largest = Item.Of(sold.Kind).Largest;
            int count = sold.Count;
            int index = Rows.FindIndex(row => row.Things.Thing == sold.Thing && row.Things.Count < largest);
            if (index >= 0)
            {
                SoldRow row = Rows[index];
                int added = Math.Min(largest - row.Things.Count, count);
                // When only some coins fit, credit the first things sold first.
                int paid = Math.Min(received, added * each);
                Rows.RemoveAt(index);
                Rows.Insert(0, new SoldRow(row.Number, row.Things.With(row.Things.Count + added), row.Coins + paid));
                count -= added;
                received -= paid;
            }
            if (count == 0)
                return;
            Rows.Insert(0, new SoldRow(++lastNumber, sold.With(count), received));
            if (Rows.Count > ShopNow.MostRows)
                Rows.RemoveAt(ShopNow.MostRows);
        }
    }

    /// <summary>What the Host last told a player about their shop. It is theirs alone.</summary>
    public sealed class ShopNow
    {
        internal const int MostRows = 40;
        internal const float KeptSeconds = 60;

        public readonly bool IsOpen;
        /// <summary>Whose shop it is, or was. None before the first.</summary>
        public readonly ResidentKind With;
        public readonly ShopClosed Why;
        /// <summary>How many Rest potions they bought today in this World.</summary>
        public readonly int PotionsToday;
        public readonly IReadOnlyList<SoldRow> Rows;
        /// <summary>How long Crumb still kept the rows when this was said, even while shopping with Peg.</summary>
        public readonly float SecondsLeft;

        public bool BuyOnly => IsOpen && With == ResidentKind.Peg;
        public string FooterKey => BuyOnly ? "shop.peg_only_sells" : null;

        /// <summary>The Buy tab in price list order. The same list is checked by the Host.</summary>
        public IEnumerable<Offer> Offers
        {
            get
            {
                if (IsOpen)
                    foreach (Offer offer in Prices.Sold)
                        if (offer.Seller == With)
                            yield return offer;
            }
        }

        internal ShopNow(bool isOpen, ResidentKind with, ShopClosed why, int potionsToday, IReadOnlyList<SoldRow> rows, float secondsLeft)
        {
            IsOpen = isOpen;
            With = with;
            Why = why;
            PotionsToday = potionsToday;
            Rows = rows;
            SecondsLeft = secondsLeft;
        }

        internal static readonly ShopNow Never = new ShopNow(false, ResidentKind.None, ShopClosed.None, 0, Array.Empty<SoldRow>(), 0);

        internal void Write(BinaryWriter writer)
        {
            writer.Write(IsOpen);
            writer.Write((byte)With);
            writer.Write((byte)Why);
            writer.Write((ushort)Math.Min(PotionsToday, ushort.MaxValue));
            writer.Write((byte)Rows.Count);
            foreach (SoldRow row in Rows)
            {
                writer.Write(row.Number);
                writer.Write((ushort)row.Things.Count);
                writer.Write(row.Coins);
                PackedBag.Write(writer, row.Things.Thing);
            }
            writer.Write(SecondsLeft);
        }

        internal static ShopNow Read(BinaryReader reader)
        {
            bool isOpen = PackedRecord.ReadYesOrNo(reader);
            var with = (ResidentKind)Messages.ReadUpTo(reader, (int)ResidentKind.Peg);
            var why = (ShopClosed)Messages.ReadUpTo(reader, (int)ShopClosed.Away);
            int potions = reader.ReadUInt16();
            var rows = new SoldRow[Messages.ReadUpTo(reader, MostRows)];
            if (with == ResidentKind.Peg && rows.Length != 0)
                throw new InvalidDataException("Peg has no sales to take back.");
            for (int i = 0; i < rows.Length; i++)
            {
                int number = reader.ReadInt32(), count = reader.ReadUInt16(), coins = reader.ReadInt32();
                if (coins < 0)
                    throw new InvalidDataException("Nobody was paid less than nothing.");
                rows[i] = new SoldRow(number, new Stack(Messages.ReadThing(reader), count), coins);
            }
            float left = Messages.ReadNumber(reader);
            if (left < 0 || left > KeptSeconds)
                throw new InvalidDataException("Nothing is kept so long.");
            return new ShopNow(isOpen, with, why, potions, rows, left);
        }
    }

    /// <summary>
    /// How much of what has a limit each character bought in this World, also at the stall of the Night, and on which day:
    /// saved with the World, so that the coins that the World keeps and the count are of the same moment. Only the last day
    /// of each counts.
    /// </summary>
    public sealed class WorldShop
    {
        private const char Mark = 'H';

        private SortedDictionary<(Guid, ItemKind), (long Day, int Count)> bought =
            new SortedDictionary<(Guid, ItemKind), (long, int)>();

        /// <summary>How many this character bought on this day.</summary>
        public int Bought(Guid character, ItemKind kind, long day) =>
            bought.TryGetValue((character, kind), out (long Day, int Count) last) && last.Day == day ? last.Count : 0;

        internal void Buys(Guid character, ItemKind kind, long day) =>
            bought[(character, kind)] = (day, Bought(character, kind, day) + 1);

        public byte[] Pack() => PackedRecord.Write(Mark, writer =>
        {
            writer.Write(bought.Count);
            foreach (KeyValuePair<(Guid Who, ItemKind Kind), (long Day, int Count)> one in bought)
            {
                writer.Write(one.Key.Who.ToByteArray());
                writer.Write((ushort)one.Key.Kind);
                writer.Write(one.Value.Day);
                writer.Write(one.Value.Count);
            }
        });

        internal void Unpack(byte[] packed) => bought = PackedRecord.Read(packed, Mark, reader =>
        {
            var read = new SortedDictionary<(Guid, ItemKind), (long, int)>();
            for (int left = PackedRecord.ReadCount(reader); left > 0; left--)
            {
                Guid who = Messages.ReadId(reader);
                ItemKind kind = Item.Of((ItemKind)reader.ReadUInt16()).Kind;
                long day = reader.ReadInt64();
                int count = reader.ReadInt32();
                if (day < 0 || count < 1)
                    throw new InvalidDataException("Nobody bought that.");
                // Add refuses the same one twice.
                read.Add((who, kind), (day, count));
            }
            return read;
        });
    }
}
