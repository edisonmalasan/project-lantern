using System;
using System.Linq;

namespace Lantern.Rules
{
    internal sealed class FourHump
    {
        private readonly Spot start, water;
        private double distance;

        public FourHump(Spot start, Spot water)
        {
            this.start = start;
            this.water = water;
        }

        public bool Walk(double passed, MobState it, out MobState next)
        {
            distance += passed * it.Line.Speed;
            next = it.At(start.X + 0.5f + (float)distance * (it.FacesRight ? 1 : -1), it.Y, it.FacesRight);
            return distance >= Math.Abs(water.X - start.X) - 1e-8;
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

        private static int Surface(World world, int x)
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
