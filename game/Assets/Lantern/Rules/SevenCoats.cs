using System;

namespace Lantern.Rules
{
    /// <summary>
    /// A little snow general in a drift with a lance: docs/sandbox/first-lands-mobs.md. Its numbers, also those of its
    /// lower drift and of the general on foot, are its lines in Mob (MobState.Line). Here is what only its picture needs.
    /// </summary>
    public static class SevenCoats
    {
        public const int Coats = 7;

        /// <summary>So long a lost coat lies in the snow, in seconds. Each PC draws them for itself.</summary>
        public const double CoatsLieFor = 30;

        /// <summary>How many it still wears with so much health: one for each eighth, and under them the general.</summary>
        public static int CoatsOn(int health)
        {
            int eighth = Mob.Of(MobKind.SevenCoats).Health / (Coats + 1);
            return Math.Max(0, (health + eighth - 1) / eighth - 1);
        }
    }
}
