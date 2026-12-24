namespace Lantern.Rules
{
    /// <summary>
    /// The numbers of the boss Great-Uncle Gulp, in Blocks and seconds. They are those of docs/sandbox/boss-fights.md,
    /// section 7, and tests read them there.
    /// </summary>
    public static class Uncle
    {
        /// <summary>By this Guests know him from other bosses. It is sent: never change it.</summary>
        public const int Number = 2;

        /// <summary>Alone, in Normal.</summary>
        public const int Health = 1050;

        /// <summary>His box, wide and high. The hill gets smaller with each thing that is pulled out of him.</summary>
        public static readonly (int Wide, int High)[] Hill = { (14, 9), (12, 8), (10, 7), (8, 6) };
        public const int TowerWide = 4, TowerHigh = 13, PancakeWide = 16, PancakeHigh = 3, BallSize = 5, LittleSize = 3, LittleOnes = 3;

        /// <summary>So long what fell still hurts once it is down.</summary>
        public const float Impact = 0.05f;

        public const float FlopWarning = 0.8f, FlopFar = 8, FlopHigh = 4, FlopTakes = 0.4f, FlopOpen = 1.5f;

        public const int Pips = 6, PipEvery = 4;
        public const float PipsWarning = 0.7f, PipsApart = 0.15f, PipFalls = 0.3f, PipsOpen = 0.8f;

        public const int PourFar = 14;
        public const float PourWarning = 1, WaveHigh = 1, WaveLong = 3, PourSpeed = 8;

        /// <summary>How long he sets in his hole; longer while a thread holds him.</summary>
        public const float Sets = 2, SetsHeld = 3;
        /// <summary>The heap he is meanwhile: so much wider than the hole, but at least so wide; and so high.</summary>
        public const int HeapWider = 2, HeapLeast = 5, HeapHigh = 2;

        public const float ToppleWarning = 0.8f, ToppleLong = 13, ToppleHigh = 2, ToppleTakes = 0.3f, ToppleOpen = 3, ToppleOpenWithNotch = 5;
        public const float ClapWarning = 1, ClapLong = 8, ClapHigh = 2, ClapTakes = 0.3f, ClapOpen = 2;
        /// <summary>With less room than this up to a garden wall he falls to his other side.</summary>
        public const float LeastRoom = 4;
        /// <summary>If nobody stands so near to his edge, tower and pancake spit Pips instead. These fall from so high at most.</summary>
        public const float ToppleNear = 15, ClapNear = 10;
        public const int PipsHighest = 9;

        public const float RollWarning = 0.7f, RollSpeed = 7, Dizzy = 2, LimpSpeed = 3.5f, DizzyWithNotch = 3;
        /// <summary>A hole so deep hides a player from the ball, unless it is so wide: then he drops into it.</summary>
        public const int HidesDeep = 2, StopsWide = 4;

        public const float LittleWarning = 0.6f, LittleFar = 3, LittleHigh = 2, LittleTakes = 0.3f, LittleOpen = 1;

        public const int BiteSize = 5;
        public const float BiteWarning = 0.8f, BiteOpen = 1;

        /// <summary>How long he keeps a shape, and from the end of his bite to the warning of his Pour.</summary>
        public const float KeepsShape = 20, AfterBite = 3;

        /// <summary>Whoever is further away is not in the fight; and from so many players on, Pips come in two rows.</summary>
        public const float Near = 40;
        public const int TwoRowsFrom = 3;
    }

    /// <summary>Great-Uncle Gulp's place in a World: the village green, between two low garden walls.</summary>
    public sealed class UncleGreen
    {
        /// <summary>The whole place: its outermost columns are the walls.</summary>
        public Area Place { get; }

        /// <summary>What lies between the walls. He never goes past them, and no hole counts beyond.</summary>
        public Area Inside { get; }

        /// <summary>The row of its highest Blocks, and the height one stands at.</summary>
        public int Grass { get; }
        public int Floor => Grass + 1;

        public float LeftWall => Inside.X;
        public float RightWall => Inside.Right + 1;

        public UncleGreen(Area place, int grass)
        {
            Place = place;
            Inside = new Area(place.X + 1, place.Y, place.Width - 2, place.Height);
            Grass = grass;
        }

        /// <summary>The middle of something so wide, no nearer to a wall than there is room for it.</summary>
        internal float AtMost(float x, float wide) => System.Math.Max(LeftWall + wide / 2, System.Math.Min(RightWall - wide / 2, x));
    }
}
