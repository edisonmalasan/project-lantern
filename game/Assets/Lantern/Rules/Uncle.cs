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

        /// <summary>He breathes in: how far in front of him, how fast that draws, for how long, and from how near one goes in.</summary>
        public const float SlurpWarning = 1.2f, SlurpFar = 10, SlurpSpeed = 3, SlurpTakes = 1.5f, SlurpCatches = 1.5f;

        /// <summary>How long he is Open after it, and if a friend has pulled somebody out of him.</summary>
        public const float SlurpOpen = 1, SlurpOpenPulled = 2;

        /// <summary>What going in costs, once. Whoever has no more than that is not swallowed.</summary>
        public const int SlurpDamage = 26;

        /// <summary>So long somebody is inside him, in a bubble so wide and high. Then he spits them out, so high.</summary>
        public const float Inside = 3, BubbleWide = 6, BubbleHigh = 4, SpitsHigh = 10;

        /// <summary>So much every blow from inside him counts.</summary>
        public const int BlowFromInside = 2;

        public const int BiteSize = 5;
        public const float BiteWarning = 0.8f, BiteOpen = 1;

        /// <summary>How long he keeps a shape, and from the end of his bite to the warning of his Pour.</summary>
        public const float KeepsShape = 20, AfterBite = 3;

        /// <summary>
        /// Whoever is further away from his body, to the side or up and down, is not in the fight. If nobody is in it for so
        /// many seconds, he goes back into his bed. And from so many players on, Pips come in two rows.
        /// </summary>
        public const float Near = 40, NearHigh = 20, GoesToBed = 10;
        public const int TwoRowsFrom = 3;

        /// <summary>How fast the hill hops in his rests, by how many things are out of him.</summary>
        public static readonly float[] HopSpeed = { 2.5f, 3, 3.5f, 4 };

        /// <summary>So long he climbs out of a hole.</summary>
        public const float Climbs = 0.5f;

        /// <summary>So deep the ground of his green is without a stone.</summary>
        public const int SoilDeep = 8;

        /// <summary>So many different things wake him.</summary>
        public const int Meals = 3;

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

        /// <summary>What is out flies so long and hurts nobody. Then it lies on the green, so wide and so high.</summary>
        public const float ThingFlies = 0.4f;
        public const int CartWide = 4, CartHigh = 2, BoatWide = 5, BoatHigh = 3, TreeWide = 1, TreeHook = 6;

        /// <summary>The apples of the tree: how far from its trunk each falls, and what one heals.</summary>
        public static readonly int[] Apples = { -3, -1, 1, 3 };
        public const int AppleHeals = 10;

        /// <summary>
        /// What stays in a World after his first defeat there, for whoever wants it: UncleThings.Stay. If it stands on his
        /// green when he wakes, he has swallowed it until the fight is over: for WorldHost.BossFightsOn.
        /// </summary>
        public static readonly ItemKind[] Swallows = { ItemKind.Boat, ItemKind.AppleTree };

        /// <summary>For WorldHost.GivePrize, at each win.</summary>
        public static readonly BossPrize Prize = new BossPrize(Number, new Stack(ItemKind.Jelly, 20),
            new[] { ItemKind.PondOnAStick, ItemKind.StayThere, ItemKind.TenDrops, ItemKind.LittleUncle }, ItemKind.SoftLanding);
    }

    /// <summary>Great-Uncle Gulp's place in a World: the village green, between two low garden walls.</summary>
    public sealed class UncleGreen
    {
        private const int BedWide = 14, BedDeep = 3;

        /// <summary>The whole place: its outermost columns are the walls.</summary>
        public Area Place { get; }

        /// <summary>What lies between the walls. He never goes past them, and no hole counts beyond.</summary>
        public Area Inside { get; }

        /// <summary>The row of its highest Blocks, and the height one stands at.</summary>
        public int Grass { get; }
        public int Floor => Grass + 1;

        public float LeftWall => Inside.X;
        public float RightWall => Inside.Right + 1;

        /// <summary>The pond he sleeps in, 14 wide and 3 deep, at one end of the green. In the fight it is empty.</summary>
        public Area Bed { get; }

        /// <summary>isMirrored: his bed is at the right.</summary>
        public UncleGreen(Area place, int grass, bool isMirrored = false)
        {
            Bed = new Area(isMirrored ? place.Right - BedWide : place.X + 1, grass + 1 - BedDeep, BedWide, BedDeep);
            Place = place;
            Inside = new Area(place.X + 1, place.Y, place.Width - 2, place.Height);
            Grass = grass;
        }

        /// <summary>The pond with the one Block of ground round it, that nobody digs or fills while he sleeps: for WorldHost.BossKeeps.</summary>
        public Area Pond => new Area(Bed.X - 1, Bed.Y - 1, Bed.Width + 2, Bed.Height + 1);

        /// <summary>
        /// What goes back to how it was after each fight: the whole place, down to the rock. For WorldHost.BossFightsOn.
        /// It is the Place of his BossState too: so whoever falls in a hole is in his fight.
        /// </summary>
        public Area Ground => new Area(Place.X, Floor - Uncle.SoilDeep, Place.Width, Place.Top - Floor + 1 + Uncle.SoilDeep);

        /// <summary>
        /// Whether somebody is near enough to him to be in the fight, if his box of this size stands with its middle at x.
        /// </summary>
        public bool IsNear(Body player, float x, (int Wide, int High) box) => System.Math.Abs(player.X - x) <= box.Wide / 2f + Uncle.Near
            && player.Y >= Floor - Uncle.NearHigh && player.Y <= Floor + box.High + Uncle.NearHigh;

        /// <summary>The middle of something so wide, no nearer to a wall than there is room for it.</summary>
        public float AtMost(float x, float wide) => System.Math.Max(LeftWall + wide / 2, System.Math.Min(RightWall - wide / 2, x));
    }
}
