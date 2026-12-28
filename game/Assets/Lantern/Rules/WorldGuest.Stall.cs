namespace Lantern.Rules
{
    // The Night's stall (#98, slice 2R-5). Nothing changes here before the Host has said so.
    public sealed partial class WorldGuest
    {
        /// <summary>
        /// One of these for its Claim tickets (Stall.Stock). None: it is asked, and HostRefused says if not. Else the bag
        /// has it.
        /// </summary>
        public Refusal BuyStall(ItemKind wanted, Body player)
        {
            if (!IsIn || Night.Phase != NightPhase.Open)
                return Refusal.ShopShut;
            if (wanted == ItemKind.None)
                return Refusal.NotForSale;
            Ask(MessageKind.BuyStall, player, writer => writer.Write((ushort)wanted));
            return Refusal.None;
        }
    }
}
