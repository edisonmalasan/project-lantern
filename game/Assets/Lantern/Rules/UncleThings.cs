using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>One thing that was pulled out of him and lies on the green. Nothing breaks it, moves it or stops at it but Pips.</summary>
    public readonly struct UncleProp
    {
        public readonly UncleThing Kind;
        /// <summary>Its first column, and the row it stands in.</summary>
        public readonly int X, Feet;

        public UncleProp(UncleThing kind, int x, int feet)
        {
            Kind = kind;
            X = x;
            Feet = feet;
        }

        public int Wide => WideOf(Kind);

        /// <summary>One stands on a cart and a boat as on a Platform, at Top, and under the boat there is room for two.</summary>
        public bool IsRoof => Kind == UncleThing.HayCart || Kind == UncleThing.Boat;
        public int Top => Feet + (Kind == UncleThing.HayCart ? Uncle.CartHigh : Kind == UncleThing.Boat ? Uncle.BoatHigh : 0);

        /// <summary>The Spot of the tree's hook. Null for the others.</summary>
        public Spot? Hook => Kind == UncleThing.AppleTree ? new Spot(X, Feet + Uncle.TreeHook) : (Spot?)null;

        public bool Covers(int column) => column >= X && column < X + Wide;

        internal static int WideOf(UncleThing kind) => kind switch
        {
            UncleThing.HayCart => Uncle.CartWide,
            UncleThing.Boat => Uncle.BoatWide,
            UncleThing.AppleTree => Uncle.TreeWide,
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "That is not in him.")
        };
    }

    /// <summary>The Host's: what lies on the green of the things that were pulled out of him, and the apples.</summary>
    public sealed class UncleThings
    {
        private readonly World world;
        private readonly UncleGreen green;
        private readonly List<UncleProp> all = new List<UncleProp>();
        private readonly List<Spot> apples = new List<Spot>();

        public UncleThings(World world, UncleGreen green)
        {
            this.world = world;
            this.green = green;
        }

        public IReadOnlyList<UncleProp> All => all;
        public IReadOnlyList<Spot> Apples => apples;

        /// <summary>
        /// It comes out of him, or of one little uncle, and lands right beside him on the side of toX, where the nearest player
        /// stands. Never in his bed, and never on another thing.
        /// </summary>
        public UncleProp ComesOut(UncleThing kind, Body him, float toX)
        {
            int wide = UncleProp.WideOf(kind);
            bool right = toX >= him.X;
            int x = Beside(him, wide, right) ?? Beside(him, wide, !right)
                ?? Enumerable.Range(green.Inside.X, green.Inside.Width + 1 - wide).Where(left => IsFree(left, wide))
                    .OrderBy(left => Math.Abs(left + wide / 2f - him.X)).First();
            var thing = new UncleProp(kind, x, GroundUnder(x, wide, green.Floor));
            all.Add(thing);
            if (kind == UncleThing.AppleTree)
                foreach (int away in Uncle.Apples)
                {
                    int column = Math.Max(green.Inside.X, Math.Min(green.Inside.Right, x + away));
                    apples.Add(new Spot(column, GroundUnder(column, 1, green.Floor)));
                }
            return thing;
        }

        // The first free place from his edge on, away from him.
        private int? Beside(Body him, int wide, bool right)
        {
            int first = green.Inside.X, last = green.Inside.Right + 1 - wide;
            int left = right ? Math.Min(last, (int)Math.Ceiling(him.X + him.Width / 2)) : Math.Max(first, (int)Math.Floor(him.X - him.Width / 2) - wide);
            for (; left >= first && left <= last; left += right ? 1 : -1)
                if (IsFree(left, wide))
                    return left;
            return null;
        }

        private bool IsFree(int left, int wide) => (left + wide <= green.Bed.X || left > green.Bed.Right)
            && all.All(other => left + wide <= other.X || other.X + other.Wide <= left);

        /// <summary>After every change of the ground: what has none under it any more sinks, and stays level.</summary>
        public void Settle()
        {
            for (int i = 0; i < all.Count; i++)
                all[i] = new UncleProp(all[i].Kind, all[i].X, GroundUnder(all[i].X, all[i].Wide, all[i].Feet));
            for (int i = 0; i < apples.Count; i++)
                apples[i] = new Spot(apples[i].X, GroundUnder(apples[i].X, 1, apples[i].Y));
        }

        // The highest ground under its width, no higher than it is.
        private int GroundUnder(int left, int wide, int feet)
        {
            while (feet > 0 && !Enumerable.Range(left, wide).Any(x => world[new Spot(x, feet - 1)].IsSolid))
                feet--;
            return feet;
        }

        /// <summary>
        /// In every step for each player. True if they eat an apple, which heals Uncle.AppleHeals and is gone then. Nobody
        /// eats who is down or has full health.
        /// </summary>
        public bool Eats(BossPlayer player, bool isWhole)
        {
            int touched = player.IsDown || isWhole ? -1 : apples.FindIndex(apple => player.Body.Touches(apple.X + 0.5f, apple.Y + 0.5f, 0.5f));
            if (touched < 0)
                return false;
            apples.RemoveAt(touched);
            return true;
        }

        /// <summary>
        /// At his first defeat in a World, when all that was in him is out: what stays there, and where. For
        /// WorldHost.BossLeaves. Over a hole from the fight it stands on the grass, for the ground comes back.
        /// </summary>
        public IEnumerable<(ItemKind Kind, Spot Spot)> Stay => all.Where(thing => thing.Kind != UncleThing.HayCart)
            .Select(thing => (thing.Kind == UncleThing.Boat ? ItemKind.Boat : ItemKind.AppleTree, new Spot(thing.X, green.Floor)));

        /// <summary>The fight is over: all go.</summary>
        public void Clear()
        {
            all.Clear();
            apples.Clear();
        }
    }
}
