namespace Lantern.Rules
{
    public sealed partial class WeaponHost
    {
        /// <summary>
        /// The Little Uncles who are out, as the Host has them. It takes away: Forget for who has left, CheckUncle when a
        /// bag changes, Clear at a restart and when the World closes.
        /// </summary>
        public LittleUncles Uncles { get; } = new LittleUncles();

        /// <summary>
        /// A player's PC says that the baton of this use was held: he is poured into this Spot. If the Spot is one that he
        /// is in, he comes back instead.
        /// </summary>
        public HitRefusal Pour(int player, int use, World world, Spot spot, Body seen, double now)
        {
            Made made = Find(player, use);
            if (made == null || made.Stopped || made.Arrived <= now - Keep)
                return HitRefusal.UnknownUse;
            if (made.Refusal != HitRefusal.None)
                return made.Refusal;
            // Only his own baton pours him, and each swing once.
            if (made.Blow.Weapon != ItemKind.LittleUncle || made.Blow.Held != ItemKind.LittleUncle || made.Planted)
                return HitRefusal.UnknownUse;
            if (Uncles.IsAt(player, spot))
                Uncles.Remove(player);
            else
            {
                if (!seen.IsWithin(LittleHole.Within + OrderSlack, spot.X + 0.5f, spot.Y + 0.5f))
                    return HitRefusal.TooFar;
                if (!LittleHole.CanPour(world, seen, spot, OrderSlack))
                    return HitRefusal.NothingThere;
                if (!Uncles.Pour(player, world, spot, now))
                    return HitRefusal.TooOften;
                // One helper key.
                Boxes.Remove(player);
                Helpers.Remove(player);
                if (Stings.Enemy(player) is int enemy)
                    Uncles.Mark(player, enemy);
            }
            made.Planted = true;
            return HitRefusal.None;
        }

        /// <summary>After a bag changed: takes him away if his player carries none. True if it did.</summary>
        public bool CheckUncle(int player, Bag bag) =>
            !Carries(bag, ItemKind.LittleUncle, ItemKind.LittleUncle) && Uncles.Remove(player);
    }
}
