using System.Linq;

namespace Lantern.Rules
{
    // The Night's stall (#98, slice 2R-5). Nothing changes here before the Host has said so.
    public sealed partial class WorldGuest
    {
        /// <summary>
        /// Whether this player has bought one of these in this Night, also before they left and came back: it is sold out for
        /// them (refuse.sold_out).
        /// </summary>
        public bool IsSoldOut(ItemKind kind) => Night.Sold?.Contains((Player, kind)) == true;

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
            if (IsSoldOut(wanted))
                return Refusal.SoldOut;
            Ask(MessageKind.BuyStall, player, writer => writer.Write((ushort)wanted));
            return Refusal.None;
        }
    }
}
