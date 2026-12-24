using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// What the Silt Diver's burst hurts, from the moment it comes up. The place is the one the Diver was at when the
    /// bubbles stopped. It takes Mob.HeavyHit.
    /// </summary>
    public sealed class Burst
    {
        public const float LastsFor = 0.3f;

        private readonly Spot bed;
        // How high each column goes: to the first solid Block, and no further than the burst does.
        private readonly int[] high = new int[(int)SiltDiver.BurstWide];
        private readonly HashSet<int> hurt = new HashSet<int>();
        private double age;

        public Burst(World world, Spot at, BurstShape shape) : this(world, at) { }

        public Burst(World world, Spot at)
        {
            bed = at;
            int far = (int)Mob.Of(MobKind.SiltDiver).AttackFar;
            for (int x = 0; x < high.Length; x++)
                while (high[x] < far && !world[new Spot(at.X + x, at.Y + 1 + high[x])].IsSolid)
                    high[x]++;
        }

        public bool IsOver => age >= LastsFor;

        public bool Covers(Body body)
        {
            for (int x = 0; x < high.Length; x++)
                if (high[x] > 0 && body.Overlaps(bed.X + x, bed.Y + 1, bed.X + x + 1, bed.Y + 1 + high[x]))
                    return true;
            return false;
        }

        /// <summary>True once for each player it hurts.</summary>
        public bool TryHit(int player, Body body) => !IsOver && Covers(body) && hurt.Add(player);

        public void Passes(double seconds) => age += seconds;
    }
}
