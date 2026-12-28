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

        private bool HeldOnThread(int mob) =>
            guests.Values.Any(guest => guest.Thread.Id == mob && guest.Thread.To is ThreadTo.Mob or ThreadTo.CamelHead);

        /// <summary>Voluntary walk, climb or flight. The mover still chooses the route.</summary>
        public float TravelSpeed(int mob) => MobsThere[mob].TravelSpeed(clock, HeldOnThread(mob));
    }
}
