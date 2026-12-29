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
            WorldRecipe recipe = WorldRecipe.SmallFor(small);
            LandArea meadow = Array.Find(recipe.Areas, land => land.Ground == BlockKind.MeadowSoil);
            var errors = new List<string>();
            var opened = new BitArray(world.Width * world.Height);
            var platforms = new BitArray(opened.Length);
            int At(int x, int y) => y * world.Width + x;
            SmallPlace[] roads = small.Places.Where(SmallPlan.IsRoad).ToArray();
            // C67 asks for every Block of these.
            GreatPlace[] great = GreatPlace.Of(small, plan.Seed, plan.Attempt);
            Area[] drawn = great.Select(place => place.Whole).ToArray();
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
            // Whoever has just begun goes down by the near shaft of the Meadow. Nothing lies over it.
            int startX = plan.Start.X;
            SmallPlace near = small.Places.Where(place => SmallPlan.IsShaftOfTheSeed(place) && place.Bounds.Top == SmallPlaces.FlatRow)
                .OrderBy(place => Math.Abs(place.Bounds.X - startX)).First();
            var mouth = new Spot(near.Bounds.X > startX ? near.Bounds.X - 1 : near.Bounds.Right + 1, near.Bounds.Top + 1);
            var surface = new Area(Math.Min(startX, mouth.X), near.Bounds.Top, Math.Abs(startX - mouth.X) + 1, 7);
            if (!OnFoot(world, surface, plan.Start, mouth))
                Report("S1", near.Name, mouth);

            // The lift of the Old Mine and the shaft of the Mother Lode begin on the floor of their drawing.
            var intoGreat = great.Where(place => place.WayIn != null).Select(place => new SmallPlace(SmallKind.Approach,
                place.Kind == ChamberKind.MineGallery ? "old_mine_lift" : "mother_lode_shaft",
                new Area(place.WayIn.Value.X, place.WayIn.Value.Y - 1, place.WayIn.Value.Width, place.WayIn.Value.Height + 1), SmallSide.Top)).ToArray();
            foreach (SmallPlace shaft in small.Places.Concat(intoGreat))
            {
                bool isIntoGreat = Array.IndexOf(intoGreat, shaft) >= 0;
                bool isOfTheSeed = SmallPlan.IsShaftOfTheSeed(shaft);
                if (SmallPlan.IsDrift(shaft) || !isOfTheSeed && !isIntoGreat && shaft != green && !shaft.Name.StartsWith("shaft_", StringComparison.Ordinal)
                    && !shaft.Name.StartsWith("library_drop_shaft_", StringComparison.Ordinal))
                    continue;
                Area a = shaft.Bounds;
                int top = shaft == green || isOfTheSeed || isIntoGreat ? a.Top : a.Top - 6;
                // From the grass beside the open one.
                var segment = new Area(shaft == near ? Math.Min(a.X, mouth.X) : a.X, a.Y, shaft == near ? a.Width + 1 : a.Width, top - a.Y + 3);
                Open(new Area(a.X, a.Y, a.Width, top - a.Y + 1));
                var high = shaft == near ? mouth : new Spot(a.X + 1, top + 1);
                var low = new Spot(a.X + 1, a.Y + 1);
                if (!OnFoot(world, segment, high, low))
                    Report("S1", shaft.Name, low);

                AskLoose(shaft.Name, a, top + 1);
                // Where a burrow comes by one walks on over the way down. How low it is there, only its own cut says.
                int? burrow = null;
                foreach (Way way in plan.Ways)
                    if (isOfTheSeed && !way.IsShaft && way.Space.HasColumn(a.X) && way.Space.Height == recipe.TunnelHeight
                        && recipe.BurrowRows.Contains(way.Space.Y))
                        burrow = way.Space.Y - 1;
                int previous = a.Y;
                bool broken = false;
                for (int y = a.Y + 1; y <= top; y++)
                {
                    bool crossing = y == top || shaft == green && y == landing.Bounds.Y
                        || roads.Any(road => road.Bounds.Y == y && road.Bounds.HasColumn(a.X));
                    bool platform = !(shaft == near && y == top) && (crossing || y == burrow || (y - previous) % 3 == 0);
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

            foreach (SmallPlace road in roads.Append(landing).Concat(small.Places.Where(SmallPlan.IsDrift)))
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
                        if (block.Kind == BlockKind.None || platforms[At(x, y)] && block.Shape == BlockShape.Platform
                            || Array.Exists(drawn, place => place.Contains(spot)))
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
            var (_, hardBand) = WorldMaker.GroundLines(new Chance(plan.Seed, plan.Attempt, 2), recipe);
            if (small.Mirrored)
                Array.Reverse(hardBand);
            IReadOnlyList<SideLayout> sides = SmallLayouts.Of(plan.Seed, plan.Attempt, small).Sides;
            LandArea[] sideLands = sides.Select(side => Array.Find(recipe.Areas, land => land.Columns.Contains(side.Parts[0].X))).ToArray();
            bool IsNatural(int x, int y, Block block)
            {
                bool isMeadow = meadow.Columns.Contains(x);
                int side = Array.FindIndex(sideLands, land => land.Columns.Contains(x));
                // Only these three have hills so far.
                if (y > (isMeadow || side >= 0 ? plan.Surface[x] : SmallPlaces.FlatRow))
                    return block == default;
                // A border wanders, on both of its sides.
                int near = Array.FindIndex(sideLands, land => x >= land.Columns.Least - recipe.BorderStrays && x <= land.Columns.Most + recipe.BorderStrays);
                bool isAtTheMeadow = near >= 0 && x >= meadow.Columns.Least - recipe.BorderStrays && x <= meadow.Columns.Most + recipe.BorderStrays;
                if ((side >= 0 || isAtTheMeadow) && y >= sideLands[near].Down)
                {
                    bool isSnow = sides[near].Land == SideLand.Whitewood;
                    int deep = isSnow ? recipe.SnowDeep.Most : recipe.SandDeep.Most;
                    BlockKind kind = block.Kind;
                    if (block == new Block(kind, wall: isSnow ? WallKind.FrozenSoil : WallKind.Sandstone) && (kind == BlockKind.Stone
                        || kind == (isSnow ? BlockKind.FrozenSoil : BlockKind.Sandstone) || isSnow && kind == BlockKind.Ice
                        || y > plan.Surface[x] - deep && kind == (isSnow ? BlockKind.Snow : BlockKind.Sand)))
                        return true;
                    if (!isAtTheMeadow && y > recipe.SideLandsUnder.Most)
                        return false;
                }
                bool isSoil = y >= meadow.Down && (isMeadow || isAtTheMeadow && block.Kind == meadow.Ground);
                return block == new Block(isSoil ? meadow.Ground : y <= hardBand[x] ? BlockKind.HardStone : BlockKind.Stone, wall: WallKind.Stone);
            }
            foreach (SmallPlace place in small.Places)
            {
                Area a = place.Bounds;
                bool cut = false;
                for (int y = a.Y; !cut && y <= a.Top; y++)
                    for (int x = a.X; x <= a.Right; x++)
                    {
                        var spot = new Spot(x, y);
                        if (opened[At(x, y)] || Array.Exists(drawn, one => one.Contains(spot)))
                            continue;
                        if (!IsNatural(x, y, world[spot]))
                        {
                            Report("S3", place.Name, spot);
                            cut = true;
                            break;
                        }
                    }
            }
            if (errors.Count != 0)
                return errors;

            var check = new WorldCheck(world, plan, recipe);
            check.AskSmall(small);
            return check.failures;
        }

        // Only the checks whose subjects already exist.
        private void AskSmall(SmallPlan small)
        {
            Ask("C01", Edge());
            Ask("C02", StartAndLamp() ?? (plan.Start == small.Start && FindsOf(FindKind.Start).Single().Spot == small.Start
                ? null : "the start is not where the Plan says"));
            Ask("C03", Counts());
            Ask("C04", WayToTheBelfry());
            Ask("C05", WaysToFinds());
            Ask("C06", WayToTheStreetLamp());
            Ask("C08", RubbleOnGround());
            Ask("C09", (walking.Trap ?? digging.Trap) is Spot trap ? $"no way back from {trap}" : null);
            Ask("C10", SurfaceLine());
            Ask("C11", FlatStart());
            Ask("C12", BelfryAsDrawn());
            Ask("C13", HardGroundOnlyBelow());
            Ask("C15", SizesOfSmallChambers());
            Ask("C16", WaysToFloorsAndLedges());
            Ask("C17", RoofsOfChambers());
            Ask("C18", FirstThingsNear());
            Ask("C19", EntranceNear());
            Ask("C20", RoomForMobs());
            Ask("C21", CutCorners());
            Ask("C25", StallPlot());
            Ask("C62", CrookedHouse());
            Ask("C63", WayToCrumb());
            Ask("C64", WayToPeg());
            Ask("C65", EnoughForFour());
            Ask("C66", LandsHold());
            Ask("C67", GreatPlacesAsDrawn());
            Ask("S2", WaysToEveryPlace(small));
            Ask("S5", RoofsOfBurrows());
        }

        // C15. The rooms of one size too, and that enough of the City stands.
        private string SizesOfSmallChambers()
        {
            const int LeastOfTheCity = 6;
            int city = 0, cellars = 0, rooms = 0;
            foreach (Chamber chamber in plan.Chambers.Where(chamber => !chamber.IsGreatPlace))
            {
                Area inside = chamber.Inside;
                int row = recipe.SlotRowOf(chamber), slot = recipe.FirstSlot + chamber.Slot * recipe.SlotWidth;
                bool isCity = row == recipe.SlotRows.Length - 1;
                if (chamber.IsSmallRoom && isCity && (inside.Width, inside.Height) == (recipe.CellarWidth, recipe.CellarHeight))
                    cellars++;
                else if (chamber.IsSmallRoom && row == 0 && (inside.Width, inside.Height) == (recipe.RoomWidth, recipe.RoomHeight))
                    rooms++;
                else if (chamber.IsSmallRoom || !recipe.ChamberWidth.Contains(inside.Width) || !recipe.ChamberHeight.Contains(inside.Height))
                    return $"the chamber {inside} has a wrong size";
                if (row < 0 || inside.Y != recipe.SlotRows[row].Least || inside.X < slot + recipe.SlotMargin
                    || inside.Right >= slot + recipe.SlotWidth - recipe.SlotMargin
                    || isCity && (inside.X < recipe.SunkCity.X || inside.Right > recipe.SunkCity.Right))
                    return $"the chamber {inside} has a wrong place";
                city += isCity ? 1 : 0;
            }
            return city >= LeastOfTheCity && cellars == recipe.Cellars && rooms == 1 ? null
                : $"{city} chambers in the City, {cellars} Lampcap Cellars and {rooms} Lamplighter's Rooms";
        }

        // S2. There and back with everything a player can do from the start, but no digging. C16 asks for the chambers.
        private string WaysToEveryPlace(SmallPlan small)
        {
            var goals = new List<(string Name, Spot Spot)>
            {
                ("the west end of the surface", new Spot(recipe.Edge, SmallPlaces.FlatRow + 1)),
                ("the east end of the surface", new Spot(world.Width - 1 - recipe.Edge, SmallPlaces.FlatRow + 1))
            };
            foreach (SmallPlace place in small.Places)
            {
                Area a = place.Bounds;
                if (SmallPlan.IsShaftOfTheSeed(place))
                    goals.Add((place.Name, new Spot(a.X + 1, a.Y + 1)));
                else if (SmallPlan.IsRoad(place))
                {
                    goals.Add((place.Name, new Spot(a.X, a.Y + 1)));
                    goals.Add((place.Name, new Spot(a.Right, a.Y + 1)));
                }
            }
            // Through the City, in and out of each chamber. C64 asks for Peg.
            foreach (Chamber chamber in plan.Chambers.Where(chamber => chamber.Floor == SmallChambers.CityFloor + 1 && !chamber.IsGreatPlace))
                foreach (int door in new[] { chamber.Inside.X - 1, chamber.Inside.Right + 1 })
                    goals.Add(("the City", new Spot(door, chamber.Floor)));
            foreach (GreatPlace place in GreatPlace.Of(small, plan.Seed, plan.Attempt))
            {
                if (place.WayIn is Area way)
                    goals.Add(($"{place.Kind}", new Spot(way.X + 1, way.Y)));
                if (place.Kind == ChamberKind.MotherLode)
                    continue;
                foreach (int door in new[] { place.Whole.X, place.Whole.Right })
                    goals.Add(($"{place.Kind}", new Spot(door, place.Insides[0].Y)));
            }
            foreach ((string name, Spot spot) in goals)
                if (!walking.ReachesAndReturns(spot))
                    return $"no way to {name} at {spot} and back";
            return null;
        }

        // S5. In each column of the Meadow a burrow is one hole, as high as a tunnel or a den, and two whole Blocks lie over it
        // up to the ground there, in a ditch too. The ways in are open: the shafts and Crumb's pocket. Stairs from a bank open
        // what they cut, from its face down to where they meet the burrow, and nothing else.
        private string RoofsOfBurrows()
        {
            const int Roof = 2;
            MeadowLayout layout = MeadowThere();
            var ways = new HashSet<int> { recipe.Crumb.X };
            int lowest = Array.Find(recipe.Areas, land => land.Ground == BlockKind.MeadowSoil).Down;
            bool IsOpen(int x, int y) => !world[new Spot(x, y)].IsSolid;
            int LowestOpen(int x)
            {
                int y = lowest;
                while (y <= plan.Surface[x] && !IsOpen(x, y))
                    y++;
                return y;
            }
            foreach (MeadowPart part in layout.Parts)
            {
                for (int i = 0; part.ShaftX is int shaft && i < recipe.ShaftWidth; i++)
                    ways.Add(shaft + i);
                int face = part.Width - 1 - WorldMaker.BankFace;
                if (part.Form == MeadowForm.Burrow && At(WorldMaker.ColumnOf(part, face), recipe.FlatRow) == BlockKind.None)
                    for (int stair = recipe.FlatRow; stair >= recipe.BurrowRows.Least; stair--)
                    {
                        int x = WorldMaker.ColumnOf(part, face - recipe.FlatRow + stair), under = LowestOpen(x);
                        // From here on it is a burrow like any other.
                        if (under >= stair && recipe.BurrowRows.Contains(under))
                            break;
                        for (int y = lowest; y <= plan.Surface[x]; y++)
                            if (IsOpen(x, y) != (y >= stair && y < stair + recipe.TunnelHeight
                                || recipe.BurrowRows.Contains(under) && y >= under && y < under + recipe.TunnelHeight))
                                return $"the burrow at column {x} is open or closed at row {y}, beside its stairs";
                        ways.Add(x);
                    }
            }
            for (int x = layout.Parts[0].X; x <= layout.Parts[layout.Parts.Count - 1].Right; x++)
            {
                if (ways.Contains(x))
                    continue;
                int feet = LowestOpen(x);
                if (feet > plan.Surface[x])
                    continue;
                int over = feet;
                while (over <= plan.Surface[x] && IsOpen(x, over))
                    over++;
                bool isWhole = plan.Surface[x] - over + 1 >= Roof;
                for (int y = over; y <= plan.Surface[x]; y++)
                    isWhole &= !IsOpen(x, y);
                if (!recipe.BurrowRows.Contains(feet) || over - feet != recipe.TunnelHeight && over - feet != recipe.DenHeight || !isWhole)
                    return $"the burrow at column {x} is open or too near to the grass, in rows {feet} to {over - 1}";
            }
            return null;
        }
    }
}
