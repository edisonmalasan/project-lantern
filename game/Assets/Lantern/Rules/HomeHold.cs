using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>Private Home answers. The numbers are sent.</summary>
    public enum HomeResult : byte
    {
        None = 0, Lamp = 1, Arrived = 2, Cancelled = 3, Retry = 4, Heal = 5, Thread = 6,
        Ghost = 7, Changed = 8, Blocked = 9, Boss = 10, Night = 11, Hit = 12, Fight = 13, Bun = 14,
        /// <summary>To a Rest: this is their bed now, or they cannot rest there.</summary>
        Rested = 15, NoBed = 16,
        /// <summary>
        /// Previews of whoever wears the Latchkey, as Lamp is of everybody else: to their own bed, or to their last lamp,
        /// for they have no bed here or it has no room beside it.
        /// </summary>
        Bed = 17, MissedBed = 18,
        /// <summary>They carry a letter with a door.</summary>
        Letter = 19
    }

    /// <summary>One accepted press on the Host. Discard it on any interruption, including leave.</summary>
    public sealed class HomeHold
    {
        public const double Seconds = 3, Timeout = 10, WaitsAfterHit = 5;
        /// <summary>A Mob with a shorter attack threatens from this near, in Blocks.</summary>
        private const float ThreatWithin = 8;
        public readonly int Number;
        public readonly Body Start;
        /// <summary>The preview that they were shown: Lamp, Bed or MissedBed.</summary>
        public readonly HomeResult Route;
        private readonly ObjectKind kind;
        private readonly Spot origin;
        private readonly double began;
        private bool held;

        public HomeHold(int number, double now, Body start, HomeResult route, WorldObject lamp)
        {
            Number = number;
            Start = start;
            Route = route;
            began = now;
            kind = lamp.Kind;
            origin = lamp.Spot;
        }

        /// <summary>For friends to see.</summary>
        public HomeSign Sign => Route == HomeResult.Bed ? HomeSign.Bed : HomeSign.Lamp;
        public bool WithKey => Route != HomeResult.Lamp;

        /// <summary>Whether this is what they were shown. Another free place beside it is fine.</summary>
        public bool SameWay(HomeResult route, WorldObject lamp) => Route == route && kind == lamp.Kind && origin == lamp.Spot;
        public bool Expired(double now) => now >= began + Timeout;
        public bool Ready(double now) => held && now >= began + Seconds;

        public void Held(int number)
        {
            if (number == Number)
                held = true;
        }

        public static bool Still(Body start, Body now) => start.IsWithin(0.25f, now.X, now.Y);

        public static HomeResult CanBegin(Vitals life, int cost, bool tied, bool busy)
        {
            if (life.State != LifeState.Stands || busy || life.IsHealing)
                return HomeResult.Retry;
            if (tied)
                return HomeResult.Thread;
            return life.CanHeal(cost) ? HomeResult.Heal : HomeResult.None;
        }

        /// <summary>Whole seconds that a hit still keeps them here. 0 from exactly five seconds on.</summary>
        public static int HitWait(double? hurtAt, double now) => now < hurtAt + WaitsAfterHit
            ? (int)Math.Min(WaitsAfterHit, Math.Ceiling(hurtAt.Value + WaitsAfterHit - now))
            : 0;

        /// <summary>Whether this Mob warns or attacks with a clear line to them. A thrower threatens as far as it throws.</summary>
        internal static bool Threatens(World world, MobState mob, Body player) =>
            mob.Health > 0
            && (Camel.IsAttack(mob.Act)
                || mob.Line.Hit > 0 && mob.Act is MobAct.Warns or MobAct.Strikes or MobAct.Slides or MobAct.Hops)
            && MobSight.Sees(world, mob.X, mob.Y, player, Math.Max(ThreatWithin, mob.Line.AttackFar));

        /// <summary>Only a Ghost who currently depends on this traveller could lose their last friend.</summary>
        public static bool Strands(Body ghost, Body here, Body landing, IEnumerable<Body> otherFriends)
        {
            bool Near(Body friend) => friend.IsWithin(Falling.FriendWithin, ghost.X, ghost.Y);
            return Near(here) && !Near(landing) && !otherFriends.Any(Near);
        }
    }
}
