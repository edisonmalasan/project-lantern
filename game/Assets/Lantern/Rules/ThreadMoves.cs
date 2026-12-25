using System;

namespace Lantern.Rules
{
    /// <summary>Whose thread was tied to what a moment ago, for a use that says it was made on it.</summary>
    public readonly struct ThreadHistory
    {
        private readonly ThreadEnd now, before;
        // When the one before ended.
        private readonly double ended;

        public ThreadHistory(ThreadEnd now, ThreadEnd before, double ended)
        {
            // A wake has the same address as a hook. Only the Host knows whether the player hung from it.
            this.now = now.IsWake ? default : now;
            this.before = before.IsWake ? default : before;
            this.ended = ended;
        }

        /// <summary>Whether they hung from this at that time.</summary>
        internal bool IsLive(ThreadEnd end, double at) => !end.IsNothing && (end.Equals(now) || end.Equals(before) && at < ended);

        /// <summary>The same, or they had let go of it a moment before.</summary>
        internal bool IsLately(ThreadEnd end, double at) =>
            IsLive(end, at) || !end.IsNothing && end.Equals(before) && at <= ended + ThreadMoves.Lately + 1e-6;
    }

    /// <summary>
    /// What a thread adds to a weapon, by its class: docs/sandbox/first-weapons.md, "What the thread does", and slice 0 of
    /// ticket-land-weapons.md. The player's PC says how fast they moved and from what they hung; the Host allows it or
    /// makes an ordinary use of it.
    /// </summary>
    public static class ThreadMoves
    {
        /// <summary>No speed counts for more, in Blocks a second.</summary>
        public const float Fastest = 22;
        /// <summary>So long after letting go a shot still takes the speed along, in seconds. This moment counts too.</summary>
        public const double Lately = 0.3;
        /// <summary>So near is a Helper that a tap calls, from middle to middle, and so fast it comes.</summary>
        public const float CallsFrom = 6, Calls = 18;

        /// <summary>The blow with as much of its thread as its class and the thread allow.</summary>
        internal static Blow Allowed(Blow said, WeaponClass of, bool isLive, bool isLately)
        {
            // A Spark takes the way and not the speed.
            if (of == WeaponClass.Spark)
                return said.On(isLive && ThreadSpark.MayRun(said) ? said.Thread : default, 0, 0);
            bool counts = of == WeaponClass.Steel ? isLive : of == WeaponClass.Shot && isLately;
            double speed = Math.Sqrt((double)said.MovesX * said.MovesX + (double)said.MovesY * said.MovesY);
            // It comes from another PC: anything may stand in it.
            if (!counts || !double.IsFinite(speed))
                return said.On(default, 0, 0);
            double part = speed > Fastest ? Fastest / speed : 1;
            return said.On(said.Thread, (float)(said.MovesX * part), (float)(said.MovesY * part));
        }

        /// <summary>What a swing of Steel does: from all of its damage standing still to half as much again at Fastest.</summary>
        public static int Steel(int damage, Blow blow)
        {
            double speed = Math.Sqrt((double)blow.MovesX * blow.MovesX + (double)blow.MovesY * blow.MovesY);
            // Halves go up, also where the rounding of the two numbers has made a hair less of them.
            return (int)Math.Floor(damage * (1 + speed / (2 * Fastest)) + 0.5 + 1e-4);
        }
    }
}
