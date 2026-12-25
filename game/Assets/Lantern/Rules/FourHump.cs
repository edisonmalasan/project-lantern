using System;
using System.Linq;

namespace Lantern.Rules
{
    internal sealed class FourHump
    {
        internal enum Result { Walking, Dune, Water }
        private readonly int direction;
        private Spot feet;
        public readonly Spot Destination;
        private double fraction, blocked, frightened;

        public readonly WorldClock Time;
        public double Elapsed;
        public double Encounter => Elapsed < 15 ? 15 : Elapsed < 35 ? 35 : double.PositiveInfinity;

        public FourHump(Spot start, Spot water, WorldClock time)
        {
            Time = time;
            feet = start;
            Destination = water;
            direction = Math.Sign(water.X - start.X);
        }

        public Result Walk(World world, ref double passed, MobState it, Func<Body, bool> threatened, out MobState next)
        {
            next = it;
            while (passed > 1e-9)
            {
                bool stop = threatened(next.Room);
                bool clear = Step(world, out Spot to);
                if (!clear || stop)
                {
                    if (!clear)
                        blocked += passed;
                    if (stop)
                        frightened += passed;
                    return blocked >= 10 - 1e-8 || frightened >= 20 - 1e-8 ? Result.Dune : Result.Walking;
                }
                blocked = 0;
                double seconds = Math.Min(passed, (1 - fraction) / it.Line.Speed);
                passed -= seconds;
                fraction += seconds * it.Line.Speed;
                // Step up before advancing the nose, down once the back has cleared the ledge.
                if (fraction >= 1 - 1e-8)
                {
                    feet = to;
                    fraction = 0;
                }
                next = it.At(feet.X + 0.5f + direction * (float)fraction,
                    Math.Max(feet.Y, to.Y) + it.Line.Height / 2, direction > 0);
                if (feet.Equals(Destination))
                    return Result.Water;
            }
            return Result.Walking;
        }

        private bool Step(World world, out Spot to)
        {
            to = feet;
            int x = feet.X + direction;
            if ((x - Destination.X) * direction > 0)
                return false;
            int nose = x + 2 * direction;
            // Do not start out over a gap until there is a landing within four empty columns.
            int landing = nose;
            int? bank;
            while ((bank = Floor(landing)) == null)
            {
                landing += direction;
                if (Math.Abs(landing - nose) > 4)
                    return false;
            }
            // A floor alone is no landing. The nose must fit under the roof even before a step down.
            if (landing != nose)
                for (int y = bank.Value; y < Math.Max(feet.Y, bank.Value) + 4; y++)
                    if (world[new Spot(landing, y)].IsSolid)
                        return false;
            int? highest = null;
            for (int i = x - 2; i <= x + 2; i++)
                if (Floor(i) is int y && (!highest.HasValue || y > highest))
                    highest = y;
            if (highest == null)
                return false;
            to = new Spot(x, highest.Value);
            if (x == Destination.X && !to.Equals(Destination))
                return false;
            int top = Math.Max(feet.Y, to.Y) + 4;
            for (int i = Math.Min(feet.X, x) - 2; i <= Math.Max(feet.X, x) + 2; i++)
                for (int j = i == nose ? to.Y : feet.Y; j < top; j++)
                    if (world[new Spot(i, j)].IsSolid)
                        return false;
            return true;

            int? Floor(int column)
            {
                for (int y = feet.Y + 3; y >= feet.Y - 3; y--)
                    if (world[new Spot(column, y - 1)].CarriesFeet)
                        return y;
                return null;
            }
        }

        public static Spot? Water(World world, WorldObjects objects, WorldPlan plan, Spot start)
        {
            SidePart? basin = plan != null && world.Width == WorldRecipe.Larger.Width
                ? SideLayout.Draw(plan.Seed, plan.Attempt).SelectMany(side => side.Parts).Single(p => p.Kind == SideKind.SandglassGround)
                : (SidePart?)null;

            // Count surface columns on each side. Only the 21 possible landings need a full clearance check.
            var left = Side(-1);
            var right = Side(1);
            return right.Count >= left.Count ? right.Best ?? left.Best : left.Best ?? right.Best;

            (int Count, Spot? Best) Side(int direction)
            {
                int count = 0;
                Spot? best = null;
                var score = (2, 0, 0);
                for (int x = start.X + direction; x >= 0 && x < world.Width; x += direction)
                {
                    int y = Surface(world, x);
                    var place = new Spot(x, y);
                    if (y < world.LowestGround || y >= world.Height || LandTable.Real.At(world, objects, place).Land != LandKind.SingingDunes)
                        continue;
                    count++;
                    int away = Math.Abs(x - start.X);
                    if (away < 100 || away > 120 || !ClearSand(world, place))
                        continue;
                    // The dry basin between the two palms, mirrored with the drawing.
                    int local = basin is SidePart part ? (part.Flipped ? part.Right - x : x - part.X) : -1;
                    var rank = (local >= 6 && local <= 15 ? 0 : 1, Math.Abs(away - 110), x);
                    if (rank.CompareTo(score) < 0)
                    {
                        best = place;
                        score = rank;
                    }
                }
                return (count, best);
            }
        }

        internal static int Surface(World world, int x)
        {
            for (int y = world.Height - 1; y >= world.LowestGround - 1 && y >= 0; y--)
                if (world[new Spot(x, y)].CarriesFeet)
                    return y + 1;
            return -1;
        }

        private static bool ClearSand(World world, Spot place)
        {
            for (int x = place.X - 2; x <= place.X + 2; x++)
            {
                Block floor = world[new Spot(x, place.Y - 1)];
                if (!floor.CarriesFeet || floor.Kind != BlockKind.Sand && floor.Kind != BlockKind.PackedSand)
                    return false;
            }
            return MobWalking.HasRoom(world, Mob.Of(MobKind.FourHump), new Spot(place.X - 2, place.Y));
        }
    }
}
