using System;
using System.Linq;

namespace Lantern.Rules
{
    public sealed partial class WorldHost
    {
        /// <summary>Slowing refreshes the end without adding another multiplier. It spends no stop.</summary>
        public void Slow(int mob, double seconds)
        {
            if (!MobsThere.Has(mob) || !(seconds > 0) || !double.IsFinite(seconds))
                return;
            MobState it = MobsThere[mob];
            MobsThere.Change(mob, it.Under(it.Lasting.Slowed(clock + seconds)));
        }

        /// <summary>One wait for this body, whoever next tries to lead it astray.</summary>
        public bool Mislead(int mob, Body point, double seconds, double wait)
        {
            if (!MobsThere.Has(mob) || !(seconds > 0) || !double.IsFinite(seconds) || wait < 0 || !double.IsFinite(wait)
                || !float.IsFinite(point.X) || !float.IsFinite(point.Y))
                return false;
            MobState it = MobsThere[mob];
            if (clock < it.Lasting.Decoy.Again)
                return false;
            MobsThere.Change(mob, it.Under(it.Lasting.Misled(point, clock, seconds, wait)));
            return true;
        }

        private bool HeldOnThread(int mob) =>
            guests.Values.Any(guest => guest.Thread.Id == mob && guest.Thread.To is ThreadTo.Mob or ThreadTo.CamelHead);

        /// <summary>Voluntary walk, climb or flight. The mover still chooses the route.</summary>
        public float TravelSpeed(int mob) => MobsThere[mob].TravelSpeed(clock, HeldOnThread(mob));
    }
}
