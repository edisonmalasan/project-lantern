namespace Lantern.Rules
{
    // The candle's stuck flames that are hit, and what sets on fire (#82).
    public sealed partial class WeaponHost
    {
        /// <summary>
        /// A player's PC says that a use hit the flame on this side of this Block, anybody's. If the answer is None, it may leap;
        /// if it does, say UseUp.
        /// </summary>
        public HitRefusal HitFlame(int player, int use, World world, Spot spot, CellSide side, double now, WorldObjects objects = null)
        {
            Made made = Find(player, use);
            if (made == null || made.Stopped || made.Arrived <= now - Keep)
                return HitRefusal.UnknownUse;
            if (made.Refusal != HitRefusal.None)
                return made.Refusal;
            // It passes this too.
            if (made.Follows)
                return HitRefusal.UnknownUse;
            // The flame that sticks makes the one that is there burn as if new: Stick.
            if (made.Blow.Weapon == ItemKind.PocketCandle && made.Blow.Strength == 2)
                return HitRefusal.UnknownUse;
            if (!(Flames.Of(world, spot, side, now) is StuckFlame flame))
                return HitRefusal.NothingThere;
            bool shot = Weapon.Find(made.Blow.Weapon).Shoots && !made.Blow.IsBig;
            if (made.Flames.Contains((spot, side)) || shot && (made.Struck.Count > 0 || made.Stuck))
                return HitRefusal.AlreadyHit;
            (float x, float y) = flame.Middle(world);
            if (!CanReach(player, made, new Body(x, y, 2 * Shot.Radius, 2 * Shot.Radius), world, now, objects))
                return HitRefusal.TooFar;
            // A hit of a pull-out is its blow.
            if (made.Blow.Weapon == ItemKind.StreetLamp && made.Blow.Strength >= 2 && !TakeUp(made))
                return HitRefusal.NothingThere;
            made.Flames.Add((spot, side));
            return HitRefusal.None;
        }

        /// <summary>The flame that this use hit has leapt: an ordinary shot ends there. To anything else, Stuck says nothing.</summary>
        public void UseUp(int player, int use)
        {
            if (Find(player, use) is Made made)
                made.Stuck = true;
        }

        /// <summary>How whom this use hit burns, if they do.</summary>
        public Burn? BurnOf(int player, int use) =>
            Find(player, use) is Made made && made.Blow.IsBig ? find(made.Blow.Weapon).Big.Burns : null;
    }
}
