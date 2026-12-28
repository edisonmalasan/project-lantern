using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    public sealed partial class WorldMaker
    {
        // All the work is done with the Belfry to the east. Only then do the World and its Plan turn.
        private void RunSmallSteps(SmallPlan small, bool mirror)
        {
            plan.Start = small.Start;
            plan.Belfry = small.Belfry;
            plan.BelfryFloor = new Spot(plan.Belfry.X + plan.Belfry.Width / 2, plan.Start.Y);
            Add(FindKind.Start, plan.Start);
            Reserve(small.Belfry);
            Reserve(small.CrumbPocket);
            Reserve(new Area(recipe.StartFlat.Least, recipe.FlatRow, recipe.StartFlat.Most - recipe.StartFlat.Least + 1, recipe.StartSky + 1));
            // A named place is already in the Small Plan. Keep it out of the list used to choose Peg's cellar.
            foreach (SmallPlace place in small.Places)
                MarkReserved(place.Bounds);

            plan.Surface = new int[recipe.Width];
            Array.Fill(plan.Surface, recipe.FlatRow);
            FillGround(ChanceOf(2));
            CutSmallWays(small);

            if (mirror)
            {
                TurnRound(world, plan);
                small.TurnRound();
            }
            world.SkyFrom = plan.SkyFrom;
            world.LowestGround = SmallPlaces.FlatRow;
            world.Fix(LandKind.SunkCity, mirror ? SmallPlaces.Mirrored(SmallPlaces.City) : SmallPlaces.City);
            world.Fix(LandKind.SunkCity, plan.Belfry);
        }

        private void CutSmallWays(SmallPlan small)
        {
            // The first row of each named box is the floor. CutTunnel and CutShaft take feet.
            var roads = small.Places.Where(place => place.Name.StartsWith("road_", StringComparison.Ordinal)).ToArray();
            foreach (SmallPlace place in roads)
            {
                Area road = place.Bounds;
                CutTunnel(road.X, road.Right, road.Y + 1, road.Height - 1);
            }
            Area landing = small.Places.Single(place => place.Name == "big_green_rare_2_landing").Bounds;
            CutTunnel(landing.X, landing.Right, landing.Y + 1, landing.Height - 1);
            foreach (SmallPlace place in small.Places)
            {
                bool green = place.Name == "big_green_rare_2_shaft";
                if (!green && !place.Name.StartsWith("shaft_", StringComparison.Ordinal)
                    && !place.Name.StartsWith("library_drop_shaft_", StringComparison.Ordinal))
                    continue;
                Area shaft = place.Bounds;
                // A Platform at every crossing. Begin the three-row count afresh there.
                var floors = new SortedSet<int>();
                foreach (SmallPlace road in roads)
                    if (road.Bounds.HasColumn(shaft.X) && road.Bounds.Y > shaft.Y && road.Bounds.Y <= shaft.Top)
                        floors.Add(road.Bounds.Y);
                if (green)
                {
                    floors.Add(landing.Y);
                    floors.Add(shaft.Top);
                }
                int bottom = shaft.Y;
                foreach (int floor in floors)
                {
                    CutShaft(shaft.X, bottom + 1, floor);
                    bottom = floor;
                }
            }
        }
    }
}
