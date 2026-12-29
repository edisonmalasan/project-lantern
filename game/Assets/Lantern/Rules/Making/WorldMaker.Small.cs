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
            {
                AddGreatPlace(place, SlotOf(place.Whole.X + place.Whole.Width / 2));
                if (place.WayIn is Area way)
                    CutShaft(way.X, way.Y, way.Top);
            }
            StandLamps();
            CutSmallChambers(small);
            DigPegsCellar(ChamberAt((pegSlot, TheCitysRow)));
            FitOutSmallChambers();
            FitOutChambers(ChanceOf(52), isInASideLand: false);
            Roughen(ChanceOf(6));
            StrewLooseGround(ChanceOf(8));
            LaySideLands(ChanceOf(48), ChanceOf(49));
            StampSidePieces();
            StampGreatPlaces();
            ChooseNiches(ChanceOf(53));
            FitOutChambers(ChanceOf(52), isInASideLand: true);
            PlantSideLands(ChanceOf(50));
            StrewFinds(ChanceOf(10));
            CutSlopes();

            if (mirror)
                TurnRound(world, plan);
            world.SkyFrom = plan.SkyFrom;
            world.LowestGround = SmallPlaces.FlatRow;
            world.Fix(LandKind.SunkCity, mirror ? SmallPlaces.Mirrored(SmallPlaces.City) : SmallPlaces.City);
            world.Fix(LandKind.SunkCity, plan.Belfry);
        }

        // A lamp that nobody has lit at the foot of each shaft. Two parts of one shaft, joined at a road or by a drift, have one foot.
        private void StandLamps()
        {
            foreach (Way way in plan.Ways.FindAll(way => way.IsShaft))
            {
                Area shaft = way.Space;
                if (plan.Ways.Exists(other => other.IsShaft && other.Space.X == shaft.X && other.Space.Top == shaft.Y - 1)
                    || IsAboveADrift(shaft))
                    continue;
                int x = shaft.X;
                // Not over a shaft that goes on from this road elsewhere.
                while (x <= shaft.Right && !world[new Spot(x, shaft.Y - 1)].IsSolid)
                    x++;
                if (x > shaft.Right)
                    throw new NoRoom("a lamp at the foot of a shaft");
                Add(FindKind.UnlitLamp, new Spot(x, shaft.Y));
            }
        }

        private bool IsAboveADrift(Area shaft) =>
            plan.Small.Places.Any(place => SmallPlan.IsDrift(place) && place.Bounds.Y == shaft.Y - 1 && place.Bounds.HasColumn(shaft.X));

        // The Caverns' row is the lowest of the three, the City's the highest.
        private const int TheCavernsRow = 0, TheCitysRow = 2, LeastOfTheCity = 6;

        private void CutSmallChambers(SmallPlan small)
        {
            Chance sizes = ChanceOf(57), rooms = ChanceOf(46);
            List<SmallChamber> alone = SmallChambers.DrawAlone(small.Places, sizes, recipe.ChamberWidth, recipe.ChamberHeight);
            List<SmallChamber> city = SmallChambers.DrawCity(small.Places, sizes, recipe.ChamberWidth, recipe.ChamberHeight)
                .Where(chamber => chamber.Skipped == null).ToList();
            if (city.Count < LeastOfTheCity)
                throw new NoRoom($"the City: only {city.Count} chambers");

            ChoosePegsSlot(ChanceOf(13), small, city);
            ChooseCellars(rooms, small, city);
            ChooseLamplightersRoom(rooms, small, alone);
            foreach (SmallChamber drawn in SmallChambers.Joined(alone).Where(chamber => chamber.Skipped == null))
            {
                AddSmallChamber(drawn, isSmallRoom: room == (drawn.Slot, recipe.SlotRowAt(drawn.Inside.Y)));
                if (drawn.Passage is Area way && way.Width > 0)
                    CutTunnel(way.X, way.Right, way.Y);
            }
            foreach (SmallChamber drawn in city)
                AddSmallChamber(drawn, isSmallRoom: cellars.Contains((drawn.Slot, TheCitysRow)));
            JoinTheCity(small, city);
        }

        private void AddSmallChamber(SmallChamber drawn, bool isSmallRoom)
        {
            Area inside = drawn.Inside;
            var middle = new Spot(inside.X + inside.Width / 2, inside.Y);
            plan.Chambers.Add(new Chamber(inside, drawn.Slot, isUpper: KindsIn(middle) != CavernKinds, isSmallRoom));
            Cut(inside);
            if (isSmallRoom)
                Reserve(inside.Around(1));
        }

        // Under a chamber that stands. The cellar and the shaft to it touch no place of the Plan and no way down of the seed.
        private void ChoosePegsSlot(Chance chance, SmallPlan small, List<SmallChamber> city)
        {
            const int FromTheStart = 100;
            var slots = new List<int>();
            foreach (SmallChamber over in city.Where(chamber => Array.IndexOf(recipe.PegSlots, chamber.Slot) >= 0))
            {
                (Area cellar, int shaft, _) = PegsCellarUnder(over.Slot, over.Inside.X + over.Inside.Width / 2);
                var down = new Area(shaft, cellar.Y, recipe.ShaftWidth, over.Inside.Y - cellar.Y);
                bool isFar = Math.Min(Math.Abs(cellar.X - recipe.StartColumn), Math.Abs(cellar.Right - recipe.StartColumn)) >= FromTheStart;
                if (isFar && !small.Places.Any(place => SmallPlan.Share(place.Bounds, cellar.Around(1)) || SmallPlan.Share(place.Bounds, down.Around(1, 0))))
                    slots.Add(over.Slot);
            }
            if (slots.Count == 0)
                throw new NoRoom("Peg's cellar");
            pegSlot = slots[chance.Range(0, slots.Count - 1)];
        }

        private bool HasNoWayDown(SmallPlan small, SmallChamber chamber) => !small.Places.Any(place => place.Kind == SmallKind.Road
            && SmallPlan.Share(place.Bounds, new Area(SlotStart(chamber.Slot), chamber.Inside.Y, recipe.SlotWidth, recipe.ChamberHeight.Most)));

        private void ChooseCellars(Chance chance, SmallPlan small, List<SmallChamber> city)
        {
            SmallChamber CellarIn(SmallChamber chamber) =>
                SmallChambers.InTheCity(small.Places, chamber.Slot, recipe.CellarWidth, recipe.CellarHeight, recipe.CellarHeight);
            List<SmallChamber> free = city.FindAll(chamber => chamber.Slot != pegSlot && HasNoWayDown(small, chamber) && CellarIn(chamber).Skipped == null);
            if (free.Count < recipe.Cellars)
                throw new NoRoom("the Lampcap Cellars");
            Shuffle(chance, free);
            foreach (SmallChamber chamber in free.GetRange(0, recipe.Cellars))
            {
                cellars.Add((chamber.Slot, TheCitysRow));
                city[city.IndexOf(chamber)] = CellarIn(chamber);
            }
        }

        // Its chest and its lamp come with the finds.
        private void ChooseLamplightersRoom(Chance chance, SmallPlan small, List<SmallChamber> alone)
        {
            SmallChamber RoomIn(SmallChamber chamber) =>
                SmallChambers.At(small.Places, chamber.Slot, SmallChambers.LowerFloor, recipe.RoomWidth, recipe.RoomHeight);
            List<SmallChamber> free = alone.FindAll(chamber => chamber.Skipped == null && chamber.Inside.Y == SmallChambers.LowerFloor + 1
                && HasNoWayDown(small, chamber) && RoomIn(chamber).Skipped == null);
            if (free.Count == 0)
                throw new NoRoom("the Lamplighter's Room");
            SmallChamber chosen = free[chance.Range(0, free.Count - 1)];
            room = (chosen.Slot, TheCavernsRow);
            alone[alone.IndexOf(chosen)] = RoomIn(chosen);
        }

        // From the way under the Whitewood through all of them to the way under the Dunes. The ways down keep their Platforms.
        private void JoinTheCity(SmallPlan small, List<SmallChamber> city)
        {
            int from = recipe.SunkCity.X;
            foreach (int to in city.Select(chamber => chamber.Inside.X - 1).Append(recipe.SunkCity.Right))
            {
                if (to >= from)
                {
                    var way = new Area(from, SmallChambers.CityFloor + 1, to - from + 1, recipe.TunnelHeight);
                    if (SmallChambers.InTheWay(small.Places, way.Around(0, 1)) is string inTheWay)
                        throw new NoRoom($"the way through the City, for {inTheWay}");
                    CutTunnel(way.X, way.Right, way.Y);
                }
                SmallChamber next = city.Find(chamber => chamber.Inside.X == to + 1);
                if (next != null)
                    from = next.Inside.Right + 1;
            }
        }

        private void FitOutSmallChambers()
        {
            ChooseKinds(ChanceOf(51));
            Chance ledges = ChanceOf(4);
            foreach (Chamber chamber in plan.Chambers.Where(chamber => !chamber.IsGreatPlace))
                LayLedges(ledges, chamber, recipe.SlotRowOf(chamber));
        }

        // Of the land that this Spot is in. A side land goes down to its wavy line, below which the Caverns begin.
        private ChamberKind[] KindsIn(Spot middle)
        {
            if (recipe.SunkCity.Contains(middle))
                return CityKinds;
            foreach (SideLayout side in sides)
            {
                LandArea land = Array.Find(recipe.Areas, area => area.Columns.Contains(side.Parts[0].X));
                if (land.Columns.Contains(middle.X) && middle.Y >= land.Down)
                    return side.Land == SideLand.Whitewood ? WhitewoodKinds : DunesKinds;
            }
            return CavernKinds;
        }

        // A shaft through a chamber keeps its own Platforms and nothing else.
        private void LeaveShaftsFree(Chamber chamber)
        {
            foreach (Way way in plan.Ways)
                if (way.IsShaft && SmallPlan.Share(way.Space, chamber.Inside))
                    for (int i = chamber.Ledges.Count - 1; i >= 0; i--)
                    {
                        Area ledge = chamber.Ledges[i], shaft = way.Space;
                        if (ledge.ColumnsFrom(shaft) >= 0)
                            continue;
                        chamber.Ledges.RemoveAt(i);
                        if (ledge.Right > shaft.Right)
                            chamber.Ledges.Insert(i, new Area(shaft.Right + 1, ledge.Y, ledge.Right - shaft.Right, 1));
                        if (ledge.X < shaft.X)
                            chamber.Ledges.Insert(i, new Area(ledge.X, ledge.Y, shaft.X - ledge.X, 1));
                    }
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
