using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// What Move and Details of a BossAttack mean for Old Hush. Move is a HushMove. The Host and every Guest make the attack
    /// from the same order with Strike or Rings, each from its own World and at once when they hear of it.
    /// </summary>
    public static class HushOrders
    {
        public static float[] Slam(float targetX) => new[] { targetX };

        public static float[] Sweep(bool toTheRight, bool withoutClapper) => new[] { toTheRight ? 1f : 0, withoutClapper ? 1f : 0 };

        /// <summary>The middle of each ring's gap in degrees, as HushToll takes them.</summary>
        public static float[] Toll(IEnumerable<float> gaps) => gaps.ToArray();

        /// <summary>A Slam or a Sweep. Null if it is neither, or no order of his.</summary>
        public static HushAttack Strike(BossAttack attack, World world, HushHall hall)
        {
            if (attack.Move >= 0)
                return null;
            // He is never further out than the walls let him.
            float from = hall.AtMost(attack.FromX);
            return ((HushMove)attack.Move, attack.Details.Count) switch
            {
                (HushMove.Slam, 1) => new HushSlam(world, hall, from, attack.Details[0]),
                (HushMove.Sweep, 2) => new HushSweep(world, hall, from, attack.Details[0] != 0, attack.Details[1] != 0),
                _ => null
            };
        }

        /// <summary>A Toll. Null if it is none.</summary>
        public static HushToll Rings(BossAttack attack, HushHall hall) =>
            (HushMove)attack.Move == HushMove.Toll && attack.Details.Count > 0 ? new HushToll(hall, attack.Details) : null;
    }
}
