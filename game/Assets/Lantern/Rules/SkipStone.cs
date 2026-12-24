using System;

namespace Lantern.Rules
{
    /// <summary>Where a skipping stone is at one time, and what it has been through.</summary>
    public readonly struct StoneState
    {
        public readonly float X, Y;
        public readonly int Skips;
        /// <summary>Whether a wall or a ceiling has turned it since the last bat.</summary>
        public readonly bool Turned;

        public StoneState(float x, float y, int skips, bool turned)
        {
            X = x;
            Y = y;
            Skips = skips;
            Turned = turned;
        }
    }

    /// <summary>
    /// A stone of the Nine Skips (docs/sandbox/first-weapons.md, section 7). Every PC works out its flight from the throw,
    /// the bats and its own Blocks, and gets the same however often it asks. Times are network times.
    /// </summary>
    public sealed class SkipStone
    {
        public const int MostSkips = 9;
        public const float Up = 4f, Faster = 1.25f, Fastest = 28f;
        /// <summary>How long a bat holds it before it leaves.</summary>
        public const double Held = 0.10;
        /// <summary>A batted stone with nine skips lasts this long after its last bat.</summary>
        public const double LastsAfterBat = 1.8;
        /// <summary>It is gone this long after its last touch or bat.</summary>
        public const double Idle = 3;

        public SkipStone(Blow thrown) => throw new NotImplementedException();

        /// <summary>Who threw it, and in which use: what tells it apart.</summary>
        public int Thrower => throw new NotImplementedException();
        public int Use => throw new NotImplementedException();
        /// <summary>0 as thrown, one more for each bat.</summary>
        public int Flight => throw new NotImplementedException();
        /// <summary>Who touched it last: its hits are theirs.</summary>
        public int Owner => OwnerOf(Flight);
        public float Speed => throw new NotImplementedException();
        /// <summary>When it was gone; endless while it is not, as far as it has been flown.</summary>
        public double EndsAt => throw new NotImplementedException();

        public int OwnerOf(int flight) => throw new NotImplementedException();
        /// <summary>When this flight left, and when the bat that began it touched the stone.</summary>
        public double LeftAt(int flight) => throw new NotImplementedException();
        public double TouchedAt(int flight) => flight == 0 ? LeftAt(0) : LeftAt(flight) - Held;

        /// <summary>Works the flight out up to this time.</summary>
        public void FlyTo(World world, double time) => throw new NotImplementedException();

        /// <summary>As it was, or is, at this time; after its end, as it ended.</summary>
        public StoneState At(World world, double time) => throw new NotImplementedException();

        /// <summary>A bat: held at this place, it leaves at this time where the batter aims, with so many skips.</summary>
        public void Bat(World world, int player, float x, float y, float dirX, float dirY, bool facesLeft, double leaves,
            int skips) => throw new NotImplementedException();

        /// <summary>What it does with so many skips.</summary>
        public static int Damage(int skips) => throw new NotImplementedException();
    }
}
