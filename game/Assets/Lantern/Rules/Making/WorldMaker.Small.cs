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
            plan.Small = small;
            plan.Start = small.Start;
            plan.Belfry = small.Belfry;
            plan.BelfryFloor = new Spot(plan.Belfry.X + plan.Belfry.Width / 2, plan.Start.Y);
            Reserve(small.Belfry);
            Reserve(small.CrumbPocket);
            Reserve(StartZone);
            lampColumn = recipe.StartColumn - Pick(ChanceOf(3), recipe.LampFromStart);
            // A named place is already in the Small Plan. Keep it out of the list used to choose Peg's cellar.
            foreach (SmallPlace place in small.Places)
                MarkReserved(place.Bounds);

            plan.Surface = new int[recipe.Width];
            Array.Fill(plan.Surface, recipe.FlatRow);
            LayMeadowSurface(ChanceOf(42));
            sides = SmallLayouts.Draw(seed, attempt).Sides;
            LaySideSurface();
            FillGround(ChanceOf(2));
            StampBelfry();
            StampMeadow();
            StampMeadowPlaces(ChanceOf(43));
            StrewStonePatches(ChanceOf(41));
            DigBurrows(ChanceOf(45));
            FindMobStretches();
            foreach (SideLayout side in sides)
                foreach (int shaft in side.Shafts)
                    plan.Entrances.Add(new Area(shaft, recipe.FlatRow, recipe.ShaftWidth, 1));
            SetCrumb();
            Add(FindKind.Start, plan.Start);
            Add(FindKind.Lamp, new Spot(lampColumn, StandingRow));
            PlantMeadow(ChanceOf(44));
            CutSmallWays(small);
            CutShaftsOfTheSeed(small);
            LayBurrowFloors();
            foreach (GreatPlace place in GreatPlace.Of(small, seed, attempt))
                AddGreatPlace(place, SlotOf(place.Whole.X + place.Whole.Width / 2));
            FindWaysides();
            LaySideLands(ChanceOf(48), ChanceOf(49));
            StampSidePieces();
            StampGreatPlaces();
            PlantSideLands(ChanceOf(50));

            if (mirror)
                TurnRound(world, plan);
            world.SkyFrom = plan.SkyFrom;
            world.LowestGround = SmallPlaces.FlatRow;
            world.Fix(LandKind.SunkCity, mirror ? SmallPlaces.Mirrored(SmallPlaces.City) : SmallPlaces.City);
            world.Fix(LandKind.SunkCity, plan.Belfry);
        }

        // Down to the street, and where one turns aside, to its drift and from there on.
        private void CutShaftsOfTheSeed(SmallPlan small)
        {
            foreach (SmallPlace place in small.Places.Where(SmallPlan.IsShaftOfTheSeed))
            {
                Area way = place.Bounds;
                if (SmallPlan.IsDrift(place))
                    CutTunnel(way.X, way.Right, way.Y + 1, way.Height - 1);
                else
                    // As in every World the near one is an open hole.
                    CutShaft(way.X, way.Y + 1, way.Top, hasTop: way.Top < recipe.FlatRow || way.X != plan.Entrances[0].X);
            }
        }

        private void CutSmallWays(SmallPlan small)
        {
            // The first row of each named box is the floor. CutTunnel and CutShaft take feet.
            var roads = small.Places.Where(SmallPlan.IsRoad).ToArray();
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
