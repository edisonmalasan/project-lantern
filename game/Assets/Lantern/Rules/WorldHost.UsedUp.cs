namespace Lantern.Rules
{
    // Using something up out of the bag (#77).
    public sealed partial class WorldHost
    {
        // What it does and that it is gone are one step: nothing works that is not there, and nothing goes that does nothing.
        private void UseUp(Asked asked, int place, Thing seen)
        {
            Refusal refusal = !Bag.CanHold(place) || asked.Bag[place].Thing != seen ? Refusal.NotInTheBag
                : !UsedUp.Is(seen.Kind) ? Refusal.CannotBeUsedUp
                : UsedUp.NamesAChest(seen.Kind) ? NameChest(asked)
                : Drink(asked.Guest.Life, UsedUp.HealsPercent(seen.Kind));
            if (refusal == Refusal.None)
                asked.Bag.Use(place, seen);
            Finish(asked, refusal);
            TellLives();
        }

        private Refusal Drink(Vitals life, int percent) =>
            life.MustWait(clock) ? Refusal.NotYet : life.Drink(percent, clock) > 0 ? Refusal.None : Refusal.NotNeeded;
    }
}
