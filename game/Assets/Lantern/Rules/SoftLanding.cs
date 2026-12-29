using System;

namespace Lantern.Rules
{
    /// <summary>
    /// The cushion of jelly that Soft Landing leaves where somebody lands. No Block and nothing in the World: one stands on it
    /// as on the ground under it, and only players know of it. docs/sandbox/boss-fights.md, Soft Landing, exactly.
    /// </summary>
    public readonly struct JellyCushion : IEquatable<JellyCushion>
    {
        public const float Wide = 3f;
        public const double Lasts = 3;

        /// <summary>Whoever jumps from it jumps so high, in Blocks. With something else that helps, the higher jump counts.</summary>
        public const float JumpsHigh = 6f;

        /// <summary>Its middle, and the height of the feet of whoever landed there.</summary>
        public readonly float X, Feet;

        /// <summary>What they landed on. When that is gone, so is the cushion.</summary>
        public readonly Spot On;

        /// <summary>When they landed, on the Host's clock.</summary>
        public readonly double Since;

        public JellyCushion(float x, float feet, Spot on, double since)
        {
            X = x;
            Feet = feet;
            On = on;
            Since = since;
        }

        /// <summary>For whoever has just landed. Null if there is no ground under them here.</summary>
        public static JellyCushion? Under(World world, Body lands, double now)
        {
            float feet = FeetOf(lands);
            // The Block at their feet too: they may stand on a slope or half a Block. Their middle first, for they may stand on an edge.
            foreach (float x in new[] { lands.X, lands.X - lands.Width / 2 + Body.Touch, lands.X + lands.Width / 2 - Body.Touch })
                foreach (float y in new[] { feet + Body.Touch, feet - 0.5f })
                {
                    var on = new Spot((int)Math.Floor(x), (int)Math.Floor(y));
                    if (IsGround(world, on))
                        return new JellyCushion(lands.X, feet, on, now);
                }
            return null;
        }

        internal static float FeetOf(Body body) => body.Y - body.Height / 2;

        private static bool IsGround(World world, Spot spot) => world.Contains(spot) && world[spot].CarriesFeet;

        /// <summary>Whether it is still there.</summary>
        public bool Lies(World world, double now) => now < Since + Lasts && IsGround(world, On);

        /// <summary>Whether they stand on it, so that a jump goes JumpsHigh.</summary>
        public bool Carries(Body stands) =>
            Math.Abs(stands.X - X) < (Wide + stands.Width) / 2 && Math.Abs(FeetOf(stands) - Feet) <= 2 * Body.Touch;

        public bool Equals(JellyCushion other) => (X, Feet, On, Since) == (other.X, other.Feet, other.On, other.Since);
        public override bool Equals(object other) => other is JellyCushion cushion && Equals(cushion);
        public override int GetHashCode() => (X, Feet, On, Since).GetHashCode();
    }

    /// <summary>
    /// When a player who has Soft Landing lands on a cushion. One for this PC's own player, who decides it: keep it also while
    /// they do not have the thing, so that it knows how far they have fallen.
    /// </summary>
    public sealed class SoftLanding
    {
        /// <summary>So far below the highest point of the fall, in Blocks.</summary>
        public const float From = 8f;

        private float? highest;
        private bool isInTheAir, leavesNone;

        /// <summary>
        /// Call it in every step, with where they are after it. holds: a thread or a ledge, or they are in water. True if they
        /// land now and a cushion belongs under them.
        /// </summary>
        public bool Lands(Body player, bool stands, bool holds) => Lands(player, stands, holds, out _);

        // The same fall decides Bouncing Boots. Only a new landing has a distance.
        internal bool Lands(Body player, bool stands, bool holds, out float drop)
        {
            float feet = JellyCushion.FeetOf(player);
            drop = 0;
            if (!stands)
            {
                isInTheAir = true;
                highest = holds ? feet : Math.Max(highest ?? feet, feet);
                return false;
            }
            bool isDeep = highest - feet >= From - Body.Touch, lands = isInTheAir, isSpent = leavesNone;
            if (lands && !holds && highest is float top)
                drop = Math.Max(0, top - feet);
            highest = feet;
            isInTheAir = false;
            if (lands)
                leavesNone = false;
            return lands && isDeep && !isSpent && !holds;
        }

        /// <summary>They jump from a cushion, their own or a friend's: their next landing leaves none, however deep it is.</summary>
        public void JumpsFromACushion() => leavesNone = true;

        /// <summary>They are somewhere else at once, such as at their lamp. That was no fall.</summary>
        public void IsMoved() => highest = null;
    }
}
