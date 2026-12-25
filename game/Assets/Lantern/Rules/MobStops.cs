using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// The Host's: whatever makes a Mob stand still, wait or skip its attack asks here first, whichever weapon it is, so
    /// that four friends cannot freeze a fight: docs/sandbox/weapons-and-rarity.md, "Stopping a Mob".
    /// </summary>
    public sealed class MobStops
    {
        /// <summary>After any stop nothing stops it again for so many seconds.</summary>
        public const double Free = 3;

        private readonly Dictionary<int, double> until = new Dictionary<int, double>();

        public bool MayStop(int mob, double now) => !until.TryGetValue(mob, out double last) || now >= last + Free;

        /// <summary>It is stopped until then. Say it again if that comes to an end sooner.</summary>
        public void Stops(int mob, double until) => this.until[mob] = until;

        public void Gone(int mob) => until.Remove(mob);
    }
}
