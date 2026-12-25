using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// What a burst out of the ground hurts, from the moment it comes up: a BurstShape, first the Silt Diver's. The place
    /// is the one it was at when the warning ended. It takes Mob.HeavyHit.
    /// </summary>
    public sealed class Burst
    {
        /// <summary>How long the Silt Diver's hurts.</summary>
        public const float LastsFor = 0.3f;

        private readonly Spot bed;
        private readonly BurstShape shape;
        // How high each column goes: to the first solid Block, and no further than the burst does.
        private readonly int[] high;
        private readonly HashSet<int> hurt = new HashSet<int>();
        private double age;

        /// <summary>The Silt Diver's. at is the left one of its Spots.</summary>
        public Burst(World world, Spot at) : this(world, at, (BurstShape)Mob.Of(MobKind.SiltDiver).Attack) { }

        public Burst(World world, Spot at, BurstShape shape)
        {
            this.shape = shape ?? throw new ArgumentNullException(nameof(shape));
            bed = at;
            high = new int[shape.Wide];
            int far = (int)shape.Far;
            for (int x = 0; x < high.Length; x++)
                while (high[x] < far && IsOpen(world[new Spot(at.X + x, at.Y + 1 + high[x])]))
                    high[x]++;
        }

        /// <summary>That of a Mob that digs: from the middle of its Spots, if the burst is less wide than it is long.</summary>
        public static Burst Of(World world, Mob digger, Spot at)
        {
            var shape = (BurstShape)digger.Attack;
            return new Burst(world, new Spot(at.X + (digger.Columns - shape.Wide) / 2, at.Y), shape);
        }

        private bool IsOpen(Block block) => !block.IsSolid && !(shape.SparesBuilt && block.IsPlaced);

        public bool IsOver => age >= shape.LastsFor;

        public bool Covers(Body body)
        {
            for (int x = 0; x < high.Length; x++)
                if (high[x] > 0 && body.Overlaps(bed.X + x, bed.Y + 1, bed.X + x + 1, bed.Y + 1 + high[x]))
                    return true;
            return false;
        }

        /// <summary>Whether it goes through this Spot: for what stands there.</summary>
        public bool Covers(Spot spot)
        {
            int column = spot.X - bed.X, up = spot.Y - bed.Y - 1;
            return column >= 0 && column < high.Length && up >= 0 && up < high[column];
        }

        /// <summary>True once for each player it hurts.</summary>
        public bool TryHit(int player, Body body) => !IsOver && Covers(body) && hurt.Add(player);

        public void Passes(double seconds) => age += seconds;
    }
}
