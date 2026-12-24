using System;

namespace Lantern.Rules
{
    /// <summary>One bee as everybody sees it. It flies straight, so this is all that is needed to draw it.</summary>
    public readonly struct BeeState
    {
        /// <summary>The Gulp it came out of, and the player it is after.</summary>
        public readonly int Mob, Player;
        /// <summary>To is where that player is now, until it flies: then it stays as it is.</summary>
        public readonly float FromX, FromY, ToX, ToY;
        /// <summary>When it leaves or has left, by the Host's clock. Until then it warns.</summary>
        public readonly double Leaves;
        public readonly bool Flies;

        internal BeeState(int mob, int player, float fromX, float fromY, float toX, float toY, double leaves, bool flies)
        {
            Mob = mob;
            Player = player;
            FromX = fromX;
            FromY = fromY;
            ToX = toX;
            ToY = toY;
            Leaves = leaves;
            Flies = flies;
        }

        /// <summary>Where it is then. Blocks and flames in its way are the Host's to see: it says so when it is over.</summary>
        public (float X, float Y) At(double when)
        {
            float across = ToX - FromX, up = ToY - FromY, far = (float)Math.Sqrt(across * across + up * up);
            if (!Flies || when <= Leaves || far == 0)
                return (FromX, FromY);
            float gone = (float)Math.Min(Bee.Flight.Far, Bee.Flight.Speed * (when - Leaves));
            return (FromX + across / far * gone, FromY + up / far * gone);
        }
    }
}
