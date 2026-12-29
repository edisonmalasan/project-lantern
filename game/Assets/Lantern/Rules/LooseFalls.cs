using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// A piece of loose ground in the air, for its picture. The Host says it when the piece leaves the World, and again if it
    /// comes to land in another row. WorldGuest.FootOf says where it is.
    /// </summary>
    public sealed class LooseFall
    {
        /// <summary>Its lowest Spot, before it fell.</summary>
        public readonly Spot From;
        /// <summary>The row in which its lowest Block comes to lie, as the World is now.</summary>
        public readonly int Landing;
        /// <summary>From the bottom up. All fall as one.</summary>
        public readonly IReadOnlyList<Block> Blocks;
        /// <summary>When it began to fall, by the Host's clock. The dust came before that.</summary>
        public readonly double Since;

        internal LooseFall(Spot from, int landing, IReadOnlyList<Block> blocks, double since)
        {
            From = from;
            Landing = landing;
            Blocks = blocks;
            Since = since;
        }

        /// <summary>How high its lower edge is then, if no other piece is in its way.</summary>
        public float FootAt(double now) => (float)Math.Max(Landing, From.Y - LooseFalls.FallenAfter(Math.Max(0, now - Since)));
    }

    /// <summary>
    /// Loose ground in its turns, only on the Host (ticket-lands-maker.md, ticket 2d). When the Spot under it became empty
    /// it waits for a moment, then leaves the World, falls, and is back in the World where it lands. Nothing is ever scanned:
    /// say Changed for every Spot whose Block changes. What stands in the World says so by itself when it goes.
    /// </summary>
    public sealed class LooseFalls
    {
        /// <summary>So long there is only dust, in seconds. The rest of a long column waits as long.</summary>
        public const double Warning = 0.5;
        /// <summary>So many pieces are in the air at once at most. The others wait their turn.</summary>
        public const int MostInAir = 32;
        /// <summary>In Blocks a second, and how fast it gathers to that.</summary>
        public const double Speed = 16, Gathers = 32;

        private sealed class Falling
        {
            public int Number;
            public Spot From;
            public IReadOnlyList<Block> Blocks;
            public double Since;
            // The lowest row that is all its own. It is on its way into the one below.
            public int Row;
            public int Over => Row + Blocks.Count;
        }

        private readonly World world;
        private readonly WorldObjects objects;
        private readonly LooseItems loose;
        private readonly Predicate<Spot> isKept, isLent;
        // Whoever waited longest first.
        private readonly List<(Spot Spot, double At)> waiting = new List<(Spot, double)>();
        private readonly List<Falling> inAir = new List<Falling>();
        private double clock;
        private int last;

        /// <summary>
        /// isKept: a Spot whose Block stays, besides what WorldObjects protects. isLent: ground that goes back to how it was
        /// (BossGround.IsLent). It stays too, and what lands on it counts as placed, so that it comes out as a thing.
        /// </summary>
        public LooseFalls(World world, WorldObjects objects, LooseItems loose, Predicate<Spot> isKept, Predicate<Spot> isLent)
        {
            this.world = world ?? throw new ArgumentNullException(nameof(world));
            this.objects = objects ?? throw new ArgumentNullException(nameof(objects));
            this.loose = loose ?? throw new ArgumentNullException(nameof(loose));
            this.isKept = isKept ?? throw new ArgumentNullException(nameof(isKept));
            this.isLent = isLent ?? throw new ArgumentNullException(nameof(isLent));
            objects.Removed += (it, kept) =>
            {
                foreach (Spot spot in it.Spots)
                    Emptied(spot, clock);
                // They may have been undercut long ago, and only it held them.
                foreach (Spot spot in kept)
                    Emptied(new Spot(spot.X, spot.Y - 1), clock);
            };
        }

        public int InAir => inAir.Count;

        // Once per piece, at its lowest Block. A warning can still be cancelled by building under it.
        internal event Action<Spot> Trickle;
        internal event Action<Spot> Lands;

        // Its foot came down through these rows just now: whoever is there is hit. With its number.
        internal event Action<int, LooseFall, Area> ComesThrough;

        /// <summary>
        /// For whoever is where these Blocks land, the lowest first: makes room, and says how many of them may lie there. The
        /// rest are things. Null if there is nobody.
        /// </summary>
        internal Func<Spot, IReadOnlyList<Block>, int> MakesRoom { get; set; }

        /// <summary>What is in the air now, by numbers that are never given twice while the World is open.</summary>
        internal IReadOnlyDictionary<int, LooseFall> Pieces => inAir.ToDictionary(piece => piece.Number, Now);

        /// <summary>Nothing falls, and nothing waits to.</summary>
        public bool IsStill => inAir.Count == 0 && waiting.Count == 0;

        /// <summary>Whether something falls through this Spot now, or is about to: nobody may put anything there.</summary>
        public bool IsInTheWay(Spot spot) => inAir.Exists(piece => piece.From.X == spot.X && spot.Y >= piece.Row - 1 && spot.Y < piece.Over);

        /// <summary>The Block of this Spot or the wall behind it has just changed: it was dug, broken or put there.</summary>
        public void Changed(Spot spot, double now)
        {
            Emptied(spot, now);
            // Loose ground that somebody put over a hole.
            Emptied(new Spot(spot.X, spot.Y - 1), now);
            // A back wall came behind a hook: it hangs there now, and the ground under it need not stay for it.
            Emptied(new Spot(spot.X, spot.Y - 2), now);
        }

        /// <summary>This Spot has just become empty. If it did not, nothing happens.</summary>
        public void Emptied(Spot spot, double now)
        {
            clock = Math.Max(clock, now);
            if (!waiting.Exists(one => one.Spot == spot) && Over(spot) != null)
            {
                waiting.Add((spot, clock + Warning));
                Trickle?.Invoke(new Spot(spot.X, spot.Y + 1));
            }
        }

        /// <summary>
        /// Call it often. Gives the Spots whose Block changed, and the Chunks in which an object lost its hold.
        /// </summary>
        public (IReadOnlyList<Spot> Blocks, IReadOnlyCollection<Chunk> Objects) Step(double now)
        {
            clock = Math.Max(clock, now);
            var changed = new List<Spot>();
            var letGo = new HashSet<Chunk>();
            Turn(changed, letGo, atOnce: false);
            return (changed, letGo);
        }

        /// <summary>
        /// Everything that falls or waits to is down at once: before the World is saved, for no file has a Block in the air.
        /// </summary>
        public (IReadOnlyList<Spot> Blocks, IReadOnlyCollection<Chunk> Objects) LandNow(double now)
        {
            clock = Math.Max(clock, now);
            var changed = new List<Spot>();
            var letGo = new HashSet<Chunk>();
            while (!IsStill)
                Turn(changed, letGo, atOnce: true);
            return (changed.Distinct().ToList(), letGo);
        }

        private void Turn(List<Spot> changed, HashSet<Chunk> letGo, bool atOnce)
        {
            foreach (Falling piece in inAir.ToArray())
            {
                int before = piece.Row;
                bool isDown = ComesDown(piece, atOnce ? int.MaxValue : (int)FallenAfter(clock - piece.Since));
                if (piece.Row < before)
                    ComesThrough?.Invoke(piece.Number, Now(piece), new Area(piece.From.X, piece.Row, 1, before - piece.Row));
                if (isDown)
                {
                    inAir.Remove(piece);
                    Land(piece, changed);
                }
            }
            while (waiting.Count > 0 && inAir.Count < MostInAir && (atOnce || waiting[0].At <= clock))
            {
                Spot spot = waiting[0].Spot;
                waiting.RemoveAt(0);
                // Somebody may have dug or built there meanwhile, so it is looked at again.
                if (Over(spot) is FallingPiece piece)
                    Leave(piece, changed, letGo);
            }
        }

        internal static double FallenAfter(double seconds)
        {
            const double gathered = Speed / Gathers;
            return seconds < gathered ? Gathers / 2 * seconds * seconds : Speed * (seconds - gathered / 2);
        }

        private FallingPiece Over(Spot emptied) =>
            LooseGround.Above(world, emptied, objects, spot => isKept(spot) || isLent(spot) || objects.IsProtected(spot)).FirstOrDefault();

        private void Leave(FallingPiece piece, List<Spot> changed, HashSet<Chunk> letGo)
        {
            Spot[] spots = piece.Blocks.Select((block, up) => new Spot(piece.From.X, piece.From.Y + up)).ToArray();
            foreach (Spot spot in spots)
                world[spot] = world[spot].Dug();
            changed.AddRange(spots);
            inAir.Add(new Falling { Number = ++last, From = piece.From, Blocks = piece.Blocks, Since = clock, Row = piece.From.Y });
            foreach (Spot spot in spots)
                letGo.UnionWith(objects.LetGo(spot, loose).Select(drop => Chunk.Of(drop.Spot)));
            // The rest of a long column.
            Emptied(spots[spots.Length - 1], clock);
        }

        private LooseFall Now(Falling piece) => new LooseFall(piece.From, LandingOf(piece), piece.Blocks, piece.Since);

        // On the first thing that holds, and on those that will lie there before it.
        private int LandingOf(Falling piece)
        {
            int floor = piece.Row;
            while (LooseGround.IsEmpty(world, new Spot(piece.From.X, floor - 1), objects))
                floor--;
            return floor + inAir.Where(other => other.From.X == piece.From.X && other.Row >= floor && other.Row < piece.Row)
                .Sum(other => other.Blocks.Count);
        }

        // Moves it down by as many rows in all. Whether it has come to lie on something.
        private bool ComesDown(Falling piece, int rows)
        {
            while (!inAir.Exists(other => other.From.X == piece.From.X && other.Over == piece.Row))
            {
                if (!LooseGround.IsEmpty(world, new Spot(piece.From.X, piece.Row - 1), objects))
                    return true;
                if (piece.From.Y - piece.Row >= rows)
                    return false;
                piece.Row--;
            }
            return false;
        }

        private void Land(Falling piece, List<Spot> changed)
        {
            var filled = new HashSet<Spot>();
            var spot = new Spot(piece.From.X, piece.Row);
            int landed = 0, most = MakesRoom?.Invoke(spot, piece.Blocks) ?? piece.Blocks.Count;
            // Something may have come into its room on the way.
            for (; landed < most && LooseGround.IsEmpty(world, spot, objects); landed++, spot = new Spot(spot.X, spot.Y + 1))
            {
                Block block = piece.Blocks[landed];
                world[spot] = isLent(spot) ? world[spot].Placed(block.Kind, block.Shape).Painted(block.Paint) : block.InFrontOf(world[spot]);
                filled.Add(spot);
            }
            changed.AddRange(filled);

            while (world.Contains(spot) && world[spot].IsSolid)
                spot = new Spot(spot.X, spot.Y + 1);
            // Full up to the top. There somebody can dig it out.
            if (!world.Contains(spot))
                spot = new Spot(spot.X, world.Height - 1);
            foreach (int id in loose.Ids.Where(id => filled.Contains(loose.At(id))).ToList())
                loose.MoveTo(id, spot);
            foreach (Block block in piece.Blocks.Skip(landed))
                loose.Add(Item.Dug(block), spot);
            Lands?.Invoke(new Spot(piece.From.X, piece.Row));
        }
    }
}
