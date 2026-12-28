using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// The way of shots round corners: docs/sandbox/ticket-postman.md, "One search for all shots". It searches once from the
    /// target outwards, and every shot at that target reads its next Spot there. One for all the shots of a PC.
    /// </summary>
    public sealed class ShotWays
    {
        /// <summary>No way is longer, in Blocks: neither at the throw nor in flight.</summary>
        public const int Farthest = 24;
        /// <summary>No target is searched for more often, in seconds.</summary>
        public const double Every = 0.1;

        private static readonly int DoorsHigh = ObjectType.Of(ObjectKind.Door).Height;
        private const int Side = 2 * Farthest + 1;
        private static readonly (int X, int Y)[] Beside = { (1, 0), (-1, 0), (0, 1), (0, -1) };

        // How many steps it is to one target.
        private sealed class Field
        {
            public Spot Goal;
            public long Ground;
            public double At;
            // By column and row round the goal; -1 where there is no way.
            public readonly int[] Steps = new int[Side * Side];
        }

        private readonly Dictionary<HitTarget, Field> fields = new Dictionary<HitTarget, Field>();

        /// <summary>How often it has searched so far.</summary>
        public int Searches { get; private set; }

        /// <summary>
        /// This blow with whom its shot follows, if anybody: own address first, else that of the friend whose target has the
        /// shortest way. Fly that one and give it to Use. seen is all that can be hit, where this PC has it. objects:
        /// WorldGuest.Objects, for a shut door is in the way.
        /// </summary>
        public Blow Aim(World world, HitMarks marks, Blow blow, IEnumerable<(HitTarget Target, Body Body)> seen,
            WorldObjects objects = null)
        {
            if (Weapon.Find(blow.Weapon)?.Turns != true)
                return blow;
            var named = seen.GroupBy(one => TenDrops.CountAs(one.Target)).Select(one => (Target: one.Key, one.First().Body))
                .Where(one => marks.IsAddressed(one.Target, blow.Time)).ToList();
            var own = named.Where(one => marks.IsAddressedBy(one.Target, blow.Player, blow.Time)).ToList();
            HitTarget best = default;
            double shortest = double.PositiveInfinity;
            foreach ((HitTarget target, Body body) in own.Count > 0 ? own : named)
            {
                double way = Way(world, target, body, blow, objects);
                if (way > Farthest + 1e-4 || way >= shortest)
                    continue;
                best = target;
                shortest = way;
            }
            return blow.Following(best);
        }

        // From the hand to the middle of the target, in Blocks.
        private double Way(World world, HitTarget target, Body body, Blow blow, WorldObjects objects)
        {
            if (CellCast.First(world, blow.X, blow.Y, body.X, body.Y, Shot.Radius, false, objects: objects) == null)
            {
                double x = (double)body.X - blow.X, y = (double)body.Y - blow.Y;
                return Math.Sqrt(x * x + y * y);
            }
            int steps = StepsFrom(Look(world, target, body, blow.Time, objects), At(blow.X, blow.Y));
            return steps < 0 ? double.PositiveInfinity : steps;
        }

        /// <summary>The next Spot on the way from this one to that target. Null if there is none, or it is this one.</summary>
        internal Spot? Next(World world, HitTarget target, Body body, Spot from, double now, WorldObjects objects)
        {
            Field field = Look(world, target, body, now, objects);
            int steps = StepsFrom(field, from);
            if (steps > 0)
                foreach ((int x, int y) in Beside)
                    if (StepsFrom(field, new Spot(from.X + x, from.Y + y)) == steps - 1)
                        return new Spot(from.X + x, from.Y + y);
            return null;
        }

        internal static bool IsClosed(World world, Spot spot, WorldObjects objects) => world[spot].IsSolid || objects?.IsShutDoor(spot) == true;

        internal static Spot At(float x, float y) => new Spot((int)Math.Floor(x), (int)Math.Floor(y));

        private static int StepsFrom(Field field, Spot spot)
        {
            int x = spot.X - field.Goal.X + Farthest, y = spot.Y - field.Goal.Y + Farthest;
            return x < 0 || y < 0 || x >= Side || y >= Side ? -1 : field.Steps[y * Side + x];
        }

        private Field Look(World world, HitTarget target, Body body, double now, WorldObjects objects)
        {
            Spot goal = At(body.X, body.Y);
            bool known = fields.TryGetValue(target, out Field field);
            if (known && (now < field.At + Every || field.Goal == goal && field.Ground == GroundRound(world, goal, objects)))
                return field;
            if (!known)
            {
                // Whoever has not been searched for in a while is most likely gone.
                foreach (HitTarget old in fields.Where(one => one.Value.At < now - 10).Select(one => one.Key).ToList())
                    fields.Remove(old);
                fields.Add(target, field = new Field());
            }
            field.Goal = goal;
            field.Ground = GroundRound(world, goal, objects);
            field.At = now;
            Search(world, field, objects);
            return field;
        }

        // Another number whenever a Block or a door in reach of it has changed. A door may stand a little under it.
        private static long GroundRound(World world, Spot goal, WorldObjects objects)
        {
            long sum = 0;
            Chunk low = Chunk.Of(new Spot(Math.Max(0, goal.X - Farthest), Math.Max(0, goal.Y - Farthest - DoorsHigh + 1)));
            Chunk high = Chunk.Of(new Spot(Math.Min(world.Width - 1, goal.X + Farthest), Math.Min(world.Height - 1, goal.Y + Farthest)));
            for (int x = low.X; x <= high.X; x++)
                for (int y = low.Y; y <= high.Y; y++)
                {
                    var chunk = new Chunk(x, y);
                    sum += world.VersionOf(chunk) + (objects?.VersionOf(chunk) ?? 0);
                }
            return sum;
        }

        private void Search(World world, Field field, WorldObjects objects)
        {
            Searches++;
            Array.Fill(field.Steps, -1);
            var next = new Queue<Spot>();
            field.Steps[Farthest * Side + Farthest] = 0;
            next.Enqueue(field.Goal);
            while (next.Count > 0)
            {
                Spot spot = next.Dequeue();
                int steps = StepsFrom(field, spot) + 1;
                if (steps > Farthest)
                    return;
                foreach ((int x, int y) in Beside)
                {
                    var beside = new Spot(spot.X + x, spot.Y + y);
                    if (StepsFrom(field, beside) >= 0 || IsClosed(world, beside, objects))
                        continue;
                    field.Steps[(beside.Y - field.Goal.Y + Farthest) * Side + beside.X - field.Goal.X + Farthest] = steps;
                    next.Enqueue(beside);
                }
            }
        }
    }
}
