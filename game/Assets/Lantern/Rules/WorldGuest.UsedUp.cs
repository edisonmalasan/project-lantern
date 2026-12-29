namespace Lantern.Rules
{
    // Using something up out of the bag (#77).
    public sealed partial class WorldGuest
    {
        /// <summary>
        /// Uses up one of what lies in this place of the bag, such as a potion or a map letter. It works, and leaves the bag, when the Host
        /// has said so. The Host says NotYet while they must wait (LifeNow.DrinksAgainAt) and NotNeeded at full health. Of a map letter: NamedChest.
        /// </summary>
        public Refusal UseUp(int bagPlace, Body player)
        {
            Thing thing = Seen(bagPlace);
            if (!IsIn || thing == null || !IsLeft(thing))
                return Refusal.NotInTheBag;
            if (!UsedUp.Is(thing.Kind))
                return Refusal.CannotBeUsedUp;
            Ask(MessageKind.UseUp, player, writer =>
            {
                writer.Write((byte)bagPlace);
                PackedBag.Write(writer, thing);
            }, Used(thing, bagPlace));
            return Refusal.None;
        }
    }
}
