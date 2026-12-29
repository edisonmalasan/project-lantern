namespace Lantern.Rules
{
    /// <summary>
    /// What is used up out of the bag by hand, such as a potion, and what that does. Asking the Host and taking it out of the
    /// bag is the same for all: WorldGuest.UseUp. Another healing potion is only a line here; what does something else, such
    /// as a dish, also needs its effect in WorldHost.UseUp.
    /// </summary>
    public static class UsedUp
    {
        /// <summary>How much of full health it gives back at once, in hundredths. 0 if it is no healing potion.</summary>
        public static int HealsPercent(ItemKind kind) => kind switch
        {
            ItemKind.RestPotion => 30,
            _ => 0
        };

        /// <summary>Whether it names a chest to whoever reads it: WorldGuest.NamedChest (#96).</summary>
        public static bool NamesAChest(ItemKind kind) => kind == ItemKind.MapLetter;

        /// <summary>Whether it is used up by hand at all.</summary>
        public static bool Is(ItemKind kind) => HealsPercent(kind) > 0 || NamesAChest(kind);

        /// <summary>Where the best healing potion lies, for the button that drinks it. The first of several. Null if there is none.</summary>
        public static int? BestHealing(Bag bag)
        {
            int? best = null;
            int most = 0;
            for (int place = 0; place < Bag.Places; place++)
                if (HealsPercent(bag[place].Kind) > most)
                {
                    best = place;
                    most = HealsPercent(bag[place].Kind);
                }
            return best;
        }
    }
}
