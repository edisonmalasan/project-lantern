using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>A friend who stands, as the Host sees them.</summary>
    public readonly struct StandingFriend
    {
        public readonly Body Body;
        /// <summary>In the same boss fight as the one who asks.</summary>
        public readonly bool IsInTheSameFight;

        public StandingFriend(Body body, bool isInTheSameFight = false)
        {
            Body = body;
            IsInTheSameFight = isInTheSameFight;
        }
    }

    /// <summary>What becomes of somebody who fell. The Host asks.</summary>
    public static class Falling
    {
        /// <summary>So near must a standing friend be, from middle to middle, in Blocks.</summary>
        public const float FriendWithin = 60f;

        /// <summary>So long until one plays again at the lamp, in seconds, and after so long Jump skips the rest.</summary>
        public const double WakesAfter = 3, MaySkipAfter = 1;

        /// <summary>A Ghost, if a friend stands near enough or in the same boss fight. Otherwise their last lamp.</summary>
        public static bool BecomesGhost(Body fallen, IEnumerable<StandingFriend> standing) =>
            standing.Any(friend => friend.IsInTheSameFight || friend.Body.IsWithin(FriendWithin, fallen.X, fallen.Y));

        /// <summary>
        /// Whether this Ghost goes to its lamp by itself, because all its friends are too far away. Never in a boss fight:
        /// there it waits until it is brought back or the fight ends.
        /// </summary>
        public static bool GhostGoesToItsLamp(Body ghost, bool isInAFight, IEnumerable<StandingFriend> standing) =>
            !isInAFight && !BecomesGhost(ghost, standing);

        /// <summary>For one alone and for everybody down alike. since is how long ago they fell, or all fell.</summary>
        public static bool PlaysAgain(double since, bool pressesJump) => since >= WakesAfter || pressesJump && since >= MaySkipAfter;
    }
}
