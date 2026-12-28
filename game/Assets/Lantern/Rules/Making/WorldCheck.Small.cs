using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    public sealed partial class WorldCheck
    {
        // A player confined to one segment. DashAcross is the walker's maximum horizontal reach even
        // on a normal jump, so cap it at JumpAcross. There is no thread or pick.
        public static bool OnFoot(World world, Area segment, Spot from, Spot to)
        {
            var gait = new Walker.Gait { JumpUp = 3, JumpAcross = 5, DashAcross = 5 };
            var walker = new Walker(world, segment, 1, 2, gait);
            Walk walk = walker.From(from, false);
            // Walk stores the reached Spots relative to the rectangle's lower left.
            return walk.ReachesAndReturns(new Spot(to.X - segment.X, to.Y - segment.Y));
        }

        // Check the routes named in the Plan, independently of what the maker recorded in Ways.
        private static IReadOnlyList<string> SmallFailures(World world, WorldPlan plan)
        {
            SmallPlan small = plan.Small;
            if (small == null)
                return new[] { "S1 missing Small Plan" };
            var errors = new List<string>();
            var opened = new BitArray(world.Width * world.Height);
            var platforms = new BitArray(opened.Length);
            int At(int x, int y) => y * world.Width + x;
            SmallPlace[] roads = small.Places.Where(p => p.Name.StartsWith("road_", StringComparison.Ordinal)).ToArray();
            SmallPlace green = small.Places.Single(p => p.Name == "big_green_rare_2_shaft");
            SmallPlace landing = small.Places.Single(p => p.Name == "big_green_rare_2_landing");

            void Report(string check, string name, Spot spot) => errors.Add($"{check} {name} at {spot}");
            // Loose ground falls through air and Platforms, however far, onto whoever walks below.
            void AskLoose(string name, Area area, int above)
            {
                for (int x = area.X; x <= area.Right; x++)
                {
                    int y = above;
                    while (y < world.Height && !world[new Spot(x, y)].IsSolid)
                        y++;
                    if (y < world.Height && Digging.GroundOf(world[new Spot(x, y)].Kind) == Ground.Loose)
                        Report("S4", name, new Spot(x, y));
                }
            }
            void Open(Area area)
            {
                for (int y = area.Y + 1; y <= area.Top; y++)
                    for (int x = area.X; x <= area.Right; x++)
                        opened[At(x, y)] = true;
            }

            // S1. Walk each piece with only that piece available. Start above a shaft so a missing
            // Platform still lets us get there but prevents our return.
            int startX = plan.Start.X;
            var mouth = new Spot(green.Bounds.X + 1, green.Bounds.Top + 1);
            var surface = new Area(Math.Min(startX, mouth.X), green.Bounds.Top, Math.Abs(startX - mouth.X) + 1, 7);
            if (!OnFoot(world, surface, plan.Start, mouth))
                Report("S1", green.Name, mouth);

            foreach (SmallPlace shaft in small.Places)
            {
                if (shaft != green && !shaft.Name.StartsWith("shaft_", StringComparison.Ordinal)
                    && !shaft.Name.StartsWith("library_drop_shaft_", StringComparison.Ordinal))
                    continue;
                Area a = shaft.Bounds;
                int top = shaft == green ? a.Top : a.Top - 6;
                var segment = new Area(a.X, a.Y, a.Width, top - a.Y + 3);
                Open(new Area(a.X, a.Y, a.Width, top - a.Y + 1));
                var high = new Spot(a.X + 1, top + 1);
                var low = new Spot(a.X + 1, a.Y + 1);
                if (!OnFoot(world, segment, high, low))
                    Report("S1", shaft.Name, low);

                AskLoose(shaft.Name, a, top + 1);
                int previous = a.Y;
                bool broken = false;
                for (int y = a.Y + 1; y <= top; y++)
                {
                    bool crossing = y == top || shaft == green && y == landing.Bounds.Y
                        || roads.Any(road => road.Bounds.Y == y && road.Bounds.HasColumn(a.X));
                    bool platform = crossing || (y - previous) % 3 == 0;
                    if (crossing)
                        previous = y;
                    for (int x = a.X; x <= a.Right; x++)
                    {
                        platforms[At(x, y)] = platform;
                        Block block = world[new Spot(x, y)];
                        if (broken || (platform ? block.Shape == BlockShape.Platform && block.CarriesFeet : block.Kind == BlockKind.None))
                            continue;
                        broken = true;
                        Report("S4", shaft.Name, new Spot(x, y));
                    }
                }
            }

            foreach (SmallPlace road in roads.Append(landing))
            {
                Area a = road.Bounds;
                Open(a);
                var left = new Spot(a.X, a.Y + 1);
                var right = new Spot(a.Right, a.Y + 1);
                if (!OnFoot(world, a, left, right))
                    Report("S1", road.Name, right);
                // A walk may jump a Block or start inside one. The path at foot and head height must be open too.
                bool blocked = false, wrong = false;
                for (int x = a.X; x <= a.Right; x++)
                {
                    for (int y = a.Y + 1; y <= a.Top; y++)
                    {
                        var spot = new Spot(x, y);
                        Block block = world[spot];
                        if (block.Kind == BlockKind.None || platforms[At(x, y)] && block.Shape == BlockShape.Platform)
                            continue;
                        if (!blocked && y <= a.Y + 2)
                        {
                            Report("S1", road.Name, spot);
                            blocked = true;
                        }
                        if (!wrong)
                        {
                            Report("S4", road.Name, spot);
                            wrong = true;
                        }
                    }
                }
                AskLoose(road.Name, a, a.Top + 1);
            }

            // S3. Only the intended road and shaft interiors can cross an unbuilt reservation.
            var (_, hardBand) = WorldMaker.GroundLines(new Chance(plan.Seed, plan.Attempt, 2), WorldRecipe.SmallFor(small));
            if (small.Mirrored)
                Array.Reverse(hardBand);
            foreach (SmallPlace place in small.Places)
            {
                Area a = place.Bounds;
                bool cut = false;
                for (int y = a.Y; !cut && y <= a.Top; y++)
                    for (int x = a.X; x <= a.Right; x++)
                    {
                        if (opened[At(x, y)])
                            continue;
                        var spot = new Spot(x, y);
                        Block block = world[spot];
                        Block natural = y > SmallPlaces.FlatRow ? default
                            : new Block(y <= hardBand[x] ? BlockKind.HardStone : BlockKind.Stone, wall: WallKind.Stone);
                        if (block != natural)
                        {
                            Report("S3", place.Name, spot);
                            cut = true;
                            break;
                        }
                    }
            }
            if (errors.Count != 0)
                return errors;

            var check = new WorldCheck(world, plan, WorldRecipe.SmallFor(small));
            check.AskSmall(small);
            return check.failures;
        }

        // Only the checks whose subjects already exist on the level stone surface.
        private void AskSmall(SmallPlan small)
        {
            Ask("C01", Edge());
            Ask("C02", Walker.IsStanding(world, plan.Start) && plan.Start == small.Start
                && FindsOf(FindKind.Start).Select(find => find.Spot).SequenceEqual(new[] { plan.Start }) ? null : "nobody can stand at the start");
            Ask("C08", RubbleOnGround());
            Ask("C09", (walking.Trap ?? digging.Trap) is Spot trap ? $"no way back from {trap}" : null);
            Ask("C10", SurfaceLine());
            Ask("C11", FlatStart());
            Ask("C13", HardGroundOnlyBelow());
        }
    }
}
