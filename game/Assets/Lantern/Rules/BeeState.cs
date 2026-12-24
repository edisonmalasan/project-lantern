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
            if (!Flies || when <= Leaves)
                return (FromX, FromY);
            // As in MothFan, also when it leaves from right where the player is.
            double toward = Math.Atan2(ToY - FromY, ToX - FromX);
            double gone = Math.Min(Bee.Flight.Far, Bee.Flight.Speed * (when - Leaves));
            return ((float)(FromX + Math.Cos(toward) * gone), (float)(FromY + Math.Sin(toward) * gone));
        }
    }
}
