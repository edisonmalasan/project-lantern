using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    // The gate in a Gulp (GardenGate): docs/sandbox/meadow-mobs.md, "What it ate". What it guards is in the Mob's state,
    // which everybody is told; here is only how long it has been turning.
    public sealed partial class WorldHost
    {
        private readonly Dictionary<int, GardenGate> gates = new Dictionary<int, GardenGate>();
        private Func<int, Body, bool> isGuarded;
        private Func<int, bool> isCross;

        /// <summary>
        /// Whether something that this Mob carries stops a blow that began there. Unless somebody says otherwise it is the
        /// gate in a Gulp.
        /// </summary>
        public Func<int, Body, bool> IsGuarded { get => isGuarded ?? GateStops; set => isGuarded = value; }

        /// <summary>
        /// Whether this Mob is cross. Whoever moves the Mobs keeps its Temper and says so here. Until then one that has been
        /// hurt is cross.
        /// </summary>
        public Func<int, bool> IsCross { get => isCross ?? IsHurt; set => isCross = value; }

        private bool IsHurt(int mob) => MobsThere[mob].Health < GulpInside.HealthOf(MobsThere[mob].Kind, MobsThere[mob].Inside);

        private bool GateStops(int mob, Body from) => MobsThere.Has(mob) && MobsThere[mob] is { Inside: Swallowed.GardenGate } it
            && new GardenGate(it.GateGuardsRight).Stops(it.Room, from);

        private void StepGates(double passed)
        {
            foreach (int mob in MobsThere.Ids.ToList())
            {
                MobState it = MobsThere[mob];
                if (it.Inside != Swallowed.GardenGate)
                    continue;
                if (!gates.TryGetValue(mob, out GardenGate gate))
                    gates.Add(mob, gate = new GardenGate(it.GateGuardsRight));
                gate.Passes(passed, it.Room, IsCross(mob) ? NearestStanding(it) : null);
                // Said once, as it began: else it would be told anew in every step.
                double since = gate.Turning > 0 ? it.GateTurnsSince > 0 ? it.GateTurnsSince : clock - gate.Turning : 0;
                if (gate.GuardsRight != it.GateGuardsRight || since != it.GateTurnsSince)
                    MobsThere.Change(mob, it.Gated(gate.GuardsRight, since));
            }
        }

        // A Ghost is nobody to be cross with.
        private Body? NearestStanding(MobState it) => Players()
            .Where(one => one.Guest.Stands && one.Guest.Seen is Body body && VisibleFrom(one.Guest, body, it.X, it.Y))
            .OrderBy(one => Squared(one.Guest.Seen.Value.X - it.X) + Squared(one.Guest.Seen.Value.Y - it.Y))
            .ThenBy(one => one.Player)
            .Select(one => one.Guest.Seen)
            .FirstOrDefault();

        private static float Squared(float number) => number * number;
    }
}
