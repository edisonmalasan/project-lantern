namespace Lantern.Rules
{
    /// <summary>
    /// The numbers of the boss Great-Uncle Gulp, in Blocks and seconds. They are those of docs/sandbox/boss-fights.md,
    /// section 7, and tests read them there.
    /// </summary>
    public static class Uncle
    {
        /// <summary>Alone, in Normal.</summary>
        public const int Health = 1050;

        /// <summary>His box, wide and high. The hill gets smaller with each thing that is pulled out of him.</summary>
        public static readonly (int Wide, int High)[] Hill = { (14, 9), (12, 8), (10, 7), (8, 6) };
        public const int TowerWide = 2, TowerHigh = 10, PancakeWide = 8, PancakeHigh = 2, BallSize = 5, LittleSize = 3, LittleOnes = 3;

        /// <summary>So long what fell still hurts once it is down.</summary>
        public const float Impact = 0.05f;

        public const float FlopWarning = 0.8f, FlopFar = 8, FlopHigh = 4, FlopTakes = 0.4f, FlopOpen = 1.5f;

        public const int Pips = 6, PipEvery = 4;
        public const float PipsWarning = 0.7f, PipsApart = 0.15f, PipFalls = 0.3f, PipsOpen = 0.8f;

        public const int PourFar = 14;
        public const float PourWarning = 1, WaveHigh = 1, WaveLong = 3, PourSpeed = 8;

        /// <summary>How long he sets in his hole; longer while a thread holds him.</summary>
        public const float Sets = 2, SetsHeld = 3;

        public const float ToppleWarning = 0.8f, ToppleLong = 10, ToppleHigh = 2, ToppleTakes = 0.3f, ToppleOpen = 3, ToppleOpenWithNotch = 5;
        public const float ClapWarning = 1, ClapLong = 8, ClapHigh = 2, ClapTakes = 0.3f, ClapOpen = 2, PancakeSpeed = 3;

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

        /// <summary>How fast the hill hops in his rests, by how many things are out of him.</summary>
        public static readonly float[] HopSpeed = { 2.5f, 3, 3.5f, 4 };

        /// <summary>So many things can be pulled out of him: one at each quarter of his health.</summary>
        public const int Things = 3;

        /// <summary>How long a thread must hold a bulge: one, two or more, and that of the only one who stands.</summary>
        public const float Pull = 1.5f, PullByTwo = 0.8f, PullAlone = 3;

        /// <summary>Of a tower everything comes out so much faster. And blows on a bulge that a thread holds count so much.</summary>
        public const int TowerFaster = 2, HeldBlow = 2;

        /// <summary>How long a thing bulges out, comes again after he sucked it in, and comes after the last one was out.</summary>
        public const float Bulges = 8, BulgesAgain = 10, BulgesNext = 3;

        /// <summary>The health he has back from sucking a thing in, against one player.</summary>
        public const int SucksBack = 40;

        /// <summary>For whoever is alone: so many hits bring a thing out too, and so long afterwards every blow counts double.</summary>
        public const int HitsOut = 5;
        public const float DoubleAlone = 2;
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
