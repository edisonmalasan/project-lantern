using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>The line one strike of the Low Note runs along, and what it does there.</summary>
    public sealed class NoteLine
    {
        // How far under the floor line feet may be and still stand on it, and how far above.
        private const float Under = 0.25f, Over = 1f;
        // A body is looked at in points no further apart than this.
        private const float Looks = 0.5f;

        private readonly (float X, float Y)[] path;
        private readonly float middleX, middleY;

        internal NoteLine(float middleX, float middleY, bool inFloor, int damage, (float X, float Y)[] path)
        {
            this.middleX = middleX;
            this.middleY = middleY;
            InFloor = inFloor;
            Damage = damage;
            this.path = path;
        }

        /// <summary>Where the dust jumps: from the start to the end, along the floor or straight.</summary>
        public IReadOnlyList<(float X, float Y)> Path => path;
        /// <summary>Whether it runs in the floor you stand on.</summary>
        public bool InFloor { get; }
        public int Damage { get; }

        public bool Strikes(Body target)
        {
            float left = target.X - target.Width / 2f, right = target.X + target.Width / 2f;
            float bottom = target.Y - target.Height / 2f, top = target.Y + target.Height / 2f;
            if (!InFloor)
            {
                (float fromX, float fromY) = path[0];
                (float toX, float toY) = path[path.Length - 1];
                float half = LowNote.Wide / 2f;
                float aside = fromX == toX ? half : 0f, up = fromX == toX ? 0f : half;
                return left < Math.Max(fromX, toX) + aside && right > Math.Min(fromX, toX) - aside
                    && bottom < Math.Max(fromY, toY) + up && top > Math.Min(fromY, toY) - up;
            }
            for (int i = 1; i < path.Length; i++)
            {
                (float ax, float ay) = path[i - 1];
                (float bx, float by) = path[i];
                float low = Math.Max(Math.Min(ax, bx), left), high = Math.Min(Math.Max(ax, bx), right);
                if (!(high > low))
                    continue;
                // The floor under the part of the target that is over this piece of it.
                float x = Math.Max(low, Math.Min(high, target.X));
                float floor = ay + (by - ay) * (x - ax) / (bx - ax);
                if (bottom >= floor - Under && bottom <= floor + Over)
                    return true;
            }
            return false;
        }

        /// <summary>A boss takes half where no clear line leads from your middle to any part of it.</summary>
        public int DamageOn(World world, Body target, bool boss) =>
            !boss || Seen(world, target) ? Damage : Damage / 2;

        private bool Seen(World world, Body target)
        {
            int across = (int)Math.Ceiling(target.Width / Looks), up = (int)Math.Ceiling(target.Height / Looks);
            for (int i = 0; i <= across; i++)
                for (int j = 0; j <= up; j++)
                {
                    float x = target.X + target.Width * 0.99f * (across == 0 ? 0f : (float)i / across - 0.5f);
                    float y = target.Y + target.Height * 0.99f * (up == 0 ? 0f : (float)j / up - 0.5f);
                    if (CellCast.First(world, middleX, middleY, x, y, 0f, false) == null)
                        return true;
                }
            return false;
        }
    }

    /// <summary>
    /// The Low Note (docs/sandbox/first-weapons.md, section 8). Every PC works out the line and the answer of a hollow
    /// from its own Blocks and the blow alone.
    /// </summary>
    public static class LowNote
    {
        /// <summary>A Block this near means full strength, and the note goes on this far from its face.</summary>
        public const float Finds = 1.5f, Through = 5.5f;
        /// <summary>How far it runs where there is no Block to go through, and what it does there.</summary>
        public const float Air = 3f;
        public const int InAir = 13;
        /// <summary>What each line of a Big Spark does there.</summary>
        public const int BigInAir = 30;
        public const float Wide = 1f;
        /// <summary>How far along its line it listens for a hollow, and how far from you it ever reads.</summary>
        public const int Listens = 10, Hears = 20;

        /// <summary>From a player's middle to each side of their body.</summary>
        internal const float HalfBody = 0.4f;
        // Feet this near to a floor stand on it.
        private const float Stands = 0.1f;
        // The highest step up or down that the floor line takes.
        private const float Step = 1f;

        /// <summary>
        /// The four lines of a Big Spark, as blows of their own, to Strike and to Listen with: right, left, up and down.
        /// The number of one is WeaponHit.Piece.
        /// </summary>
        public static Blow[] Ways(Blow blow) =>
            new[] { blow.Towards(1, 0), blow.Towards(-1, 0), blow.Towards(0, 1), blow.Towards(0, -1) };

        /// <summary>Which of these lines hits this target hardest: a Big Spark hits it once. Null if none is on it.</summary>
        public static int? Hardest(IReadOnlyList<NoteLine> lines, Body target)
        {
            int? hardest = null;
            for (int i = 0; i < lines.Count; i++)
                if (lines[i].Strikes(target) && !(hardest is int best && lines[best].Damage >= lines[i].Damage))
                    hardest = i;
            return hardest;
        }

        /// <summary>The one line in the direction of this blow, also of a Big Spark.</summary>
        public static NoteLine Strike(World world, Blow blow)
        {
            if (world == null)
                throw new ArgumentNullException(nameof(world));
            (int wayX, int wayY) = Way(blow);
            (float startX, float startY) = Start(blow);
            int strong = Weapon.LowNote.Of(blow).Damage;
            if (wayY == 0 && FloorUnder(world, blow.X, blow.Y - HalfBody) is float floor)
            {
                (float X, float Y)[] run = Run(world, startX, floor, wayX, out bool wall);
                // A higher step right in front of you takes the note into the wall instead.
                if (!(wall && Math.Abs(run[run.Length - 1].X - startX) <= Finds))
                    return new NoteLine(blow.X, blow.Y, true, strong, run);
            }

            // Only the middle line says whether there is a Block.
            CellHit? block = CellCast.First(world, startX, startY, startX + wayX * Finds, startY + wayY * Finds, 0f, false);
            float length = Air;
            int damage = blow.IsBig ? BigInAir : InAir;
            if (block is CellHit met)
            {
                length = (met.Along > 0 ? met.Along * Finds + CellCast.Hair : 0f) + Through;
                damage = strong;
            }
            return new NoteLine(blow.X, blow.Y, false, damage,
                new[] { (startX, startY), (startX + wayX * length, startY + wayY * length) });
        }

        /// <summary>The Spots of the hollow that answers; none if none does. How many they are sets how low it sounds.</summary>
        public static IReadOnlyList<Spot> Listen(World world, Blow blow)
        {
            if (world == null)
                throw new ArgumentNullException(nameof(world));
            (int wayX, int wayY) = Way(blow);
            (float startX, float startY) = Start(blow);
            var near = new Near(world, blow.X, blow.Y);

            // Your own air: where your middle is, or the Spot above it if you stand on a half Block.
            var yours = new HashSet<Spot>();
            var middle = new Spot((int)Math.Floor(blow.X), (int)Math.Floor(blow.Y));
            if (!near.IsAir(middle))
                middle = new Spot(middle.X, middle.Y + 1);
            near.Fill(middle, yours);

            var spot = new Spot((int)Math.Floor(startX + wayX * CellCast.Hair), (int)Math.Floor(startY + wayY * CellCast.Hair));
            while (true)
            {
                // From the start to the side of this Spot that the line comes to first.
                float away = wayX > 0 ? spot.X - startX : wayX < 0 ? startX - spot.X - 1
                    : wayY > 0 ? spot.Y - startY : startY - spot.Y - 1;
                if (away > Listens || !world.Contains(spot))
                    return Array.Empty<Spot>();
                // Air that is joined to yours is passed over. Any other lies behind a Block.
                if (near.IsAir(spot) && !yours.Contains(spot))
                {
                    var hollow = new HashSet<Spot>();
                    near.Fill(spot, hollow);
                    return new List<Spot>(hollow);
                }
                spot = new Spot(spot.X + wayX, spot.Y + wayY);
            }
        }

        // The World as far as anybody hears.
        private readonly struct Near
        {
            private readonly World world;
            private readonly float x, y;

            internal Near(World world, float x, float y)
            {
                this.world = world;
                this.x = x;
                this.y = y;
            }

            internal bool IsAir(Spot spot) => world.Contains(spot) && !world[spot].IsSolid;

            private bool Hears(Spot spot)
            {
                float dx = spot.X + 0.5f - x, dy = spot.Y + 0.5f - y;
                return dx * dx + dy * dy <= LowNote.Hears * LowNote.Hears;
            }

            // All the air that is joined to this Spot, side by side.
            internal void Fill(Spot from, HashSet<Spot> air)
            {
                var next = new Stack<Spot>();
                Look(from, air, next);
                while (next.Count > 0)
                {
                    Spot spot = next.Pop();
                    Look(new Spot(spot.X - 1, spot.Y), air, next);
                    Look(new Spot(spot.X + 1, spot.Y), air, next);
                    Look(new Spot(spot.X, spot.Y - 1), air, next);
                    Look(new Spot(spot.X, spot.Y + 1), air, next);
                }
            }

            private void Look(Spot spot, HashSet<Spot> air, Stack<Spot> next)
            {
                if (IsAir(spot) && Hears(spot) && air.Add(spot))
                    next.Push(spot);
            }
        }

        // One of the four directions.
        internal static (int X, int Y) Way(Blow blow) => Math.Abs(blow.DirY) > Math.Abs(blow.DirX)
            ? (0, blow.DirY > 0 ? 1 : -1)
            : (blow.DirX < 0 ? -1 : 1, 0);

        // At the front of your body, at your head going up, at your feet going down.
        internal static (float X, float Y) Start(Blow blow)
        {
            (int x, int y) = Way(blow);
            return (blow.X + x * HalfBody, blow.Y + y * HalfBody);
        }

        // The floor these feet stand on, looked for under both sides of the body and its middle.
        private static float? FloorUnder(World world, float x, float feet)
        {
            float? floor = null;
            foreach (float under in new[] { x - HalfBody + 0.05f, x, x + HalfBody - 0.05f })
            {
                int column = (int)Math.Floor(under);
                if (Surface(world, column, under - column, feet - Stands, feet + Stands) is (float found, _)
                    && !(floor >= found))
                    floor = found;
            }
            return floor;
        }

        // Along the floor from here, column by column: over steps and slopes, until a gap, a higher step or its length.
        private static (float X, float Y)[] Run(World world, float from, float floor, int way, out bool wall)
        {
            var path = new List<(float X, float Y)>();
            float end = from + way * Weapon.LowNote.Of(1).Reach, at = from, height = floor;
            wall = false;
            // The column the line is about to be in.
            for (int column = (int)Math.Floor(from + way * CellCast.Hair); way * (end - at) > 0; column += way)
            {
                float enters = Math.Max(0f, Math.Min(1f, at - column));
                float within = Math.Max(0.001f, Math.Min(0.999f, enters + way * 0.001f));
                if (!(Surface(world, column, within, height - Step, height + Step) is (float found, BlockShape shape)))
                {
                    wall = IsSolid(world, column, within, height + 0.5f) && IsSolid(world, column, within, height + Step + 0.01f);
                    break;
                }
                float leaves = way > 0 ? Math.Min(1f, end - column) : Math.Max(0f, end - column);
                float cell = found - Height(shape, within);
                path.Add((at, cell + Height(shape, enters)));
                at = column + leaves;
                height = cell + Height(shape, leaves);
                path.Add((at, height));
            }
            if (path.Count == 0)
                path.Add((from, floor));
            return path.ToArray();
        }

        // The highest floor in this column between these heights that has air over it, and the shape that carries it.
        // Outside the World there is none.
        private static (float Top, BlockShape Shape)? Surface(World world, int column, float within, float low, float high)
        {
            for (int y = (int)Math.Floor(high); y >= (int)Math.Floor(low) - 1; y--)
            {
                var spot = new Spot(column, y);
                Block block = world[spot];
                if (!world.Contains(spot) || !block.IsSolid)
                    continue;
                float top = y + Height(block.Shape, within);
                if (top <= high + 0.002f && top >= low - 0.002f && !IsSolid(world, column, within, top + 0.01f))
                    return (top, block.Shape);
            }
            return null;
        }

        private static bool IsSolid(World world, int column, float within, float height)
        {
            var spot = new Spot(column, (int)Math.Floor(height));
            Block block = world[spot];
            if (!block.IsSolid)
                return false;
            float v = height - spot.Y;
            return block.Shape switch
            {
                BlockShape.Half => v < 0.5f,
                BlockShape.RisesRight => v < within,
                BlockShape.RisesLeft => v < 1f - within,
                BlockShape.CeilingRisesRight => v > within,
                BlockShape.CeilingRisesLeft => v > 1f - within,
                _ => true
            };
        }

        // How high the top of a shape is, this far from its left side.
        private static float Height(BlockShape shape, float within) => shape switch
        {
            BlockShape.Half => 0.5f,
            BlockShape.RisesRight => within,
            BlockShape.RisesLeft => 1f - within,
            _ => 1f
        };
    }
}
