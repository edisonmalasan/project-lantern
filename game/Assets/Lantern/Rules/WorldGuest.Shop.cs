namespace Lantern.Rules
{
    // Crumb's shop (#94). Nothing changes here before the Host has said so. Prices and reasons are read from Prices.
    public sealed partial class WorldGuest
    {
        /// <summary>This player's shop as the Host last told it.</summary>
        public ShopNow Counter { get; private set; } = ShopNow.Never;

        public Refusal OpenShop(ResidentKind with, Body player) => AskShop(ShopWish.Open, player, writer => writer.Write((byte)with));

        public Refusal Buy(Thing thing, Body player) => thing == null
            ? Refusal.NotForSale
            : AskShop(ShopWish.Buy, player, writer => PackedBag.Write(writer, thing));

        /// <summary>One of what lies in this place of the bag, or all of it.</summary>
        public Refusal Sell(int bagPlace, int count, Body player)
        {
            Thing thing = Seen(bagPlace);
            if (thing == null)
                return Refusal.Changed;
            if (count < 1 || count > ushort.MaxValue)
                return Refusal.NotForSale;
            return AskShop(ShopWish.Sell, player, writer =>
            {
                writer.Write((byte)bagPlace);
                PackedBag.Write(writer, thing);
                writer.Write((ushort)count);
            }, Moving.InBag(bagPlace));
        }

        public Refusal Swap(int bagPlace, ItemKind wanted, Body player)
        {
            Thing thing = Seen(bagPlace);
            if (thing == null)
                return Refusal.Changed;
            return AskShop(ShopWish.Swap, player, writer =>
            {
                writer.Write((byte)bagPlace);
                PackedBag.Write(writer, thing);
                writer.Write((ushort)wanted);
            }, Moving.InBag(bagPlace));
        }

        public Refusal TakeBack(SoldRow row, Body player) => AskShop(ShopWish.TakeBack, player, writer =>
        {
            writer.Write(row.Number);
            writer.Write((ushort)row.Things.Count);
        });

        public Refusal CloseShop(Body player) => AskShop(ShopWish.Close, player, writer => { });

        private Refusal AskShop(ShopWish wish, Body player, System.Action<System.IO.BinaryWriter> holds, Moving moves = null)
        {
            if (!IsIn)
                return Refusal.ShopShut;
            Ask(MessageKind.Shop, player, writer =>
            {
                writer.Write((byte)wish);
                holds(writer);
            }, moves);
            return Refusal.None;
        }
    }
}
