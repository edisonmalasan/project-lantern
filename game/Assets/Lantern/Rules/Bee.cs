using System.Collections.Generic;

namespace Lantern.Rules
{
    public enum BeeStep
    {
        Nothing,
        /// <summary>Now it flies: where to is fixed.</summary>
        Leaves,
        /// <summary>It is no more: at a Block, at the end of its way, back before a flame, or it has stung.</summary>
        Over
    }

    /// <summary>One bee out of a Gulp, after whoever hit it. The Host's, and it outlives the Gulp.</summary>
    public sealed class Bee
    {
        /// <summary>So many for each hit, one after the other.</summary>
        public const int EachHit = 3;

        /// <summary>How long the first one warns, and how long after it the next leaves.</summary>
        public const double Warning = 0.6, Apart = 0.2;

        public const int Hurt = 10;

        /// <summary>A lit flame this near sends it back.</summary>
        public const float FlamesKeepOff = 2;

        public static readonly FanShape Flight = new FanShape(shots: 1, degrees: 0, speed: 8, far: 8, across: 0.4f);

        public readonly int Player;

        private readonly float x, y;
        private readonly double leaves;
        private double since;
        // Null while it warns.
        private MothFan flight;

        public bool IsFlying => flight != null && !IsOver;
        public bool IsOver { get; private set; }
        public float X => flight?.At(0).X ?? x;
        public float Y => flight?.At(0).Y ?? y;
        /// <summary>Where it flies to, once it does.</summary>
        public float ToX { get; private set; }
        public float ToY { get; private set; }

        /// <summary>The number-th of its hit, from 0. It waits there until it leaves.</summary>
        public Bee(int player, float x, float y, int number)
        {
            Player = player;
            this.x = x;
            this.y = y;
            leaves = Warning + number * Apart;
        }

        /// <summary>player: whom it is after, or null when they have fallen or gone. flames: all that burn near.</summary>
        public BeeStep Passes(World world, double seconds, Body? player, IEnumerable<(float X, float Y)> flames)
        {
            if (IsOver)
                return BeeStep.Nothing;
            bool goes = false;
            if (flight != null)
                flight.Passes(world, seconds);
            else
            {
                since += seconds;
                goes = since >= leaves;
            }
            if (flight is { IsOver: true } || goes && player == null || IsNearOne(flames))
            {
                IsOver = true;
                return BeeStep.Over;
            }
            if (!goes)
                return BeeStep.Nothing;
            Body at = player.Value;
            ToX = at.X;
            ToY = at.Y;
            flight = new MothFan(x, y, ToX, ToY, Flight);
            return BeeStep.Leaves;
        }

        private bool IsNearOne(IEnumerable<(float X, float Y)> flames)
        {
            foreach ((float X, float Y) flame in flames)
                if ((flame.X - X) * (flame.X - X) + (flame.Y - Y) * (flame.Y - Y) <= FlamesKeepOff * FlamesKeepOff)
                    return true;
            return false;
        }

        /// <summary>True when it stings this player now. Then it is over.</summary>
        public bool Stings(int player, Body body) => IsFlying && player == Player && (IsOver = flight.Hurts(player, body));
    }
}
