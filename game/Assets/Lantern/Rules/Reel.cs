using System;

namespace Lantern.Rules
{
    /// <summary>
    /// A tap of the Tether flies its player there: docs/sandbox/world.md, "The Reel (step 2)". The numbers, and what a tap
    /// does. The owner's PC decides and moves its own player; it tells the Host only what the thread is tied to.
    /// Distances are in Blocks, speeds in Blocks a second, times in seconds.
    /// </summary>
    public static class Reel
    {
        /// <summary>Let go within this time it was a tap, and later a swing.</summary>
        public const double Tap = 0.18;

        public const float Speed = 18f;

        /// <summary>The flight is over then, wherever they are.</summary>
        public const double Longest = 0.5;

        /// <summary>The hop: this speed upwards, whatever it was, and no more than this sideways.</summary>
        public const float HopUp = 13f, HopAcross = 8f;

        /// <summary>So fast the hop carries them over the edge of the Block they flew to.</summary>
        public const float OverTheEdge = 3f;

        /// <summary>Under a ceiling the flight is over when so much thread is left.</summary>
        public const float ThreadLeft = 1.5f;

        // Two times that should be the same may differ by this.
        private const double Same = 1e-6;

        public static bool IsTap(double heldFor) => heldFor <= Tap + Same;

        /// <summary>
        /// The flight that a tap on this begins, or null: then the tap does what it does without the Reel. atX, atY: where
        /// the thread is tied, for a hook, a lamp post or a Street Lamp; a Block says that by itself.
        /// </summary>
        public static ReelFlight? To(World world, ThreadEnd end, float atX, float atY, Body from, double now)
        {
            switch (end.To)
            {
                case ThreadTo.Object when !end.IsWake:
                case ThreadTo.Lamp:
                    return new ReelFlight(end, atX, atY, ReelEnding.Hops, now);
                case ThreadTo.Block:
                    return ThreadAim.Holds(world, end.Spot, end.Side) is ThreadHold hold
                        ? ToBlock(end, hold, world[end.Spot].Shape, from, now)
                        : (ReelFlight?)null;
                default:
                    return null;
            }
        }

        private static ReelFlight ToBlock(ThreadEnd end, ThreadHold hold, BlockShape shape, Body from, double now)
        {
            bool isCeiling = shape == BlockShape.CeilingRisesLeft || shape == BlockShape.CeilingRisesRight;
            switch (hold.Side)
            {
                case CellSide.Left:
                case CellSide.Right:
                    int towards = hold.Side == CellSide.Left ? 1 : -1;
                    return new ReelFlight(end, hold.X - towards * from.Width / 2, hold.Y, ReelEnding.Hops, now, towards,
                        hold.Spot.Y + (shape == BlockShape.Half ? 0.5f : 1f));
                case CellSide.Bottom:
                case CellSide.Slope when isCeiling:
                    float x = from.X - hold.X, y = from.Y - hold.Y, far = (float)Math.Sqrt(x * x + y * y);
                    // Whoever is nearer already stays where they are.
                    float part = far > ThreadLeft ? ThreadLeft / far : 1f;
                    return new ReelFlight(end, hold.X + x * part, hold.Y + y * part, ReelEnding.Drops, now);
                default:
                    return new ReelFlight(end, hold.X, hold.Y + from.Height / 2, ReelEnding.Lands, now);
            }
        }
    }

    /// <summary>What happens where a flight ends.</summary>
    public enum ReelEnding
    {
        Hops,
        /// <summary>Under a ceiling. Holding again hangs them there.</summary>
        Drops,
        /// <summary>On the ground.</summary>
        Lands
    }

    /// <summary>Why a flight is over.</summary>
    public enum ReelOver
    {
        Arrived,
        Jumped,
        /// <summary>The dash takes over.</summary>
        Dashed,
        TimeUp,
        /// <summary>A hit, a friend's pull, a fall, the pause menu, or what they flew to is gone.</summary>
        BrokenOff
    }

    /// <summary>One flight. What is in its way is for whoever moves the player: they slide along it.</summary>
    public readonly struct ReelFlight
    {
        // Nobody stops nearer than this to a place.
        private const float There = 0.02f;

        public readonly ThreadEnd End;

        /// <summary>Where the middle of the player goes.</summary>
        public readonly float X, Y;
        public readonly ReelEnding Ending;
        public readonly double Since;

        // To the side of a Block: 1 if that is to the right of them, -1 to the left, else 0; and how high it is.
        private readonly int towards;
        private readonly float top;

        internal ReelFlight(ThreadEnd end, float x, float y, ReelEnding ending, double since, int towards = 0, float top = 0f)
        {
            End = end;
            X = x;
            Y = y;
            Ending = ending;
            Since = since;
            this.towards = towards;
            this.top = top;
        }

        public bool IsThere(Body player) => player.IsWithin(There, X, Y);

        public bool IsTimeUp(double now) => now >= Since + Reel.Longest - 1e-6;

        /// <summary>The speed for the next step of so many seconds: straight there, and never past it.</summary>
        public (float X, float Y) Moves(Body player, double seconds)
        {
            float x = X - player.X, y = Y - player.Y, far = (float)Math.Sqrt(x * x + y * y);
            if (far == 0f)
                return (0f, 0f);
            float speed = Math.Min(Reel.Speed, far / (float)seconds);
            return (x / far * speed, y / far * speed);
        }

        /// <summary>
        /// The speed of the hop, which also gives the dash in the air back, or null if there is none. across: how fast they
        /// are sideways.
        /// </summary>
        public (float X, float Y)? Hop(ReelOver why, float across) =>
            why == ReelOver.Jumped || why == ReelOver.Arrived && Ending == ReelEnding.Hops
                ? (Math.Max(-Reel.HopAcross, Math.Min(Reel.HopAcross, across)), Reel.HopUp)
                : ((float, float)?)null;

        /// <summary>
        /// After the hop at the side of a Block, in every step until they land: at least so fast they go sideways, so that
        /// they come down on that Block. Null while it has nothing to say. steers: Move as it is held, to the right or left.
        /// </summary>
        public float? Carries(Body player, float steers)
        {
            bool isAbove = player.Y - player.Height / 2 > top;
            // Its middle over the middle of the Block is far enough. After a hook they always are.
            bool isOver = towards * (player.X - (X + towards * (player.Width / 2 + 0.5f))) >= 0;
            return isAbove && !isOver && steers * towards >= 0 ? towards * Reel.OverTheEdge : (float?)null;
        }
    }

    /// <summary>
    /// Which flight may come next, so that nobody hovers or climbs for ever. One for this PC's own player. Swinging is always
    /// allowed.
    /// </summary>
    public sealed class ReelTurns
    {
        // The hook, lamp post or Street Lamp of the last flight; nothing if something else came since.
        private ThreadEnd last;
        private bool flewToABlock;

        public bool MayFly(ThreadEnd to) => !to.IsWake && (to.To == ThreadTo.Block ? !flewToABlock : !IsHook(to) || !to.Equals(last));

        /// <summary>A flight has begun. It counts, however it ends.</summary>
        public void Flies(ThreadEnd to)
        {
            if (to.To == ThreadTo.Block)
            {
                flewToABlock = true;
                last = default;
                return;
            }
            flewToABlock = false;
            last = to;
        }

        /// <summary>They hold on to this and swing.</summary>
        public void Swings(ThreadEnd from)
        {
            if (!IsHook(from))
                return;
            flewToABlock = false;
            if (!from.Equals(last))
                last = default;
        }

        /// <summary>They stand on something, were put somewhere, or have fallen.</summary>
        public void Lands()
        {
            last = default;
            flewToABlock = false;
        }

        private static bool IsHook(ThreadEnd end) => end.To == ThreadTo.Object || end.To == ThreadTo.Lamp;
    }
}
