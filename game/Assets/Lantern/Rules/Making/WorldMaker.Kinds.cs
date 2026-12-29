using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    // Which kind each chamber of a larger World is, and what that puts in it: docs/sandbox/ticket-chamber-kinds.md. Its steps
    // have the numbers 51 to 53. What a kind adds is ChamberThings' to say.
    public sealed partial class WorldMaker
    {
        private static readonly ChamberKind[] WhitewoodKinds = { ChamberKind.IcicleHall, ChamberKind.FrozenStore, ChamberKind.SnowCellar, ChamberKind.Crevasse };
        private static readonly ChamberKind[] DunesKinds = { ChamberKind.SandFunnel, ChamberKind.PaintedHall, ChamberKind.JarCellar, ChamberKind.WellShaft };
        private static readonly ChamberKind[] CityKinds =
            { ChamberKind.Street, ChamberKind.PipeWorks, ChamberKind.Workshop, ChamberKind.StoreHouse, ChamberKind.ClockPit };
        private static readonly ChamberKind[] CavernKinds =
            { ChamberKind.Dripstone, ChamberKind.DryLake, ChamberKind.OldMine, ChamberKind.GemGrotto, ChamberKind.TallShaft, ChamberKind.RubbleSlope };

        // How thick the walls of ice in a crevasse are.
        private readonly Dictionary<Chamber, (int Left, int Right)> iceWalls = new Dictionary<Chamber, (int Left, int Right)>();
        private const int FarBelow = 20;
        // The niches of clear ice, besides the one under the frozen fall.
        private readonly HashSet<(Chamber In, bool IsRight)> niches = new HashSet<(Chamber In, bool IsRight)>();

        // Row by row from the lowest, left to right: never the kind of the chamber to the left or below.
        private void ChooseKinds(Chance chance)
        {
            foreach (Chamber chamber in OpenChambers())
            {
                int row = recipe.SlotRowOf(chamber);
                var kinds = new List<ChamberKind>(recipe.IsSmall ? KindsIn(new Spot(chamber.Middle, chamber.Floor)) : KindsAt(chamber.Slot, row));
                kinds.RemoveAll(kind => kind == KindOf(chamber.Slot - 1, row) || kind == KindOf(chamber.Slot, row - 1)
                    // Those two are as deep as they are high.
                    || chamber.Inside.Height < ChamberThings.High && (kind == ChamberKind.ClockPit || kind == ChamberKind.TallShaft)
                    // The road goes through on one level, with free air over it.
                    || IsOnTheRoad(chamber.Slot, row) && (kind == ChamberKind.Crevasse || kind == ChamberKind.SandFunnel));
                chamber.Kind = kinds[chance.Range(0, kinds.Count - 1)];
            }
            ChoosePotRun(chance);
        }

        private ChamberKind KindOf(int slot, int row) => ChamberAt((slot, row))?.Kind ?? ChamberKind.None;

        private ChamberKind[] KindsAt(int slot, int row)
        {
            if (recipe.CitySlots.Contains(slot))
                return row == 0 ? CavernKinds : CityKinds;
            if (row < recipe.SlotRows.Length / 2)
                return CavernKinds;
            bool isEast = slot > recipe.CitySlots.Most;
            foreach (SideLayout side in sides)
                if (side.IsEast == isEast)
                    return side.Land == SideLand.Whitewood ? WhitewoodKinds : DunesKinds;
            throw new InvalidOperationException("There is no land on that side.");
        }

        // One of the store houses. If there is none, the widest chamber of the City becomes it.
        private void ChoosePotRun(Chance chance)
        {
            List<Chamber> stores = plan.Chambers.FindAll(chamber => chamber.Kind == ChamberKind.StoreHouse);
            Chamber widest = null;
            foreach (Chamber chamber in plan.Chambers)
                if (Array.IndexOf(CityKinds, chamber.Kind) >= 0 && (widest == null || chamber.Inside.Width > widest.Inside.Width))
                    widest = chamber;
            (stores.Count > 0 ? stores[chance.Range(0, stores.Count - 1)] : widest).Kind = ChamberKind.PotRun;
        }

        // Some kinds have ledges of their own, in the rows of the others.
        private void AddLedgesOf(Chance chance, Chamber chamber)
        {
            Area inside = chamber.Inside;
            switch (chamber.Kind)
            {
                case ChamberKind.Crevasse:
                {
                    Amount thick = inside.Width < ChamberThings.Wide ? new Amount(2, 2) : recipe.IceWallWidth;
                    int left = Pick(chance, thick), right = Pick(chance, thick);
                    iceWalls[chamber] = (left, right);
                    foreach (int row in LedgeRows(chamber))
                        chamber.Ledges.Add(new Area(inside.X + left, row, inside.Width - left - right, 1));
                    break;
                }
                case ChamberKind.WellShaft:
                {
                    // On the road one wall stays bare, for the free place.
                    bool isOneWall = IsOnTheRoad(chamber.Slot, recipe.SlotRowOf(chamber)), isLeft = chance.OneIn(2);
                    foreach (int row in LedgeRows(chamber))
                        foreach (bool isAtTheLeft in new[] { true, false })
                        {
                            int width = Pick(chance, recipe.LedgeWidth);
                            if (!isOneWall || isAtTheLeft == isLeft)
                                chamber.Ledges.Add(new Area(isAtTheLeft ? inside.X : inside.Right - width + 1, row, width, 1));
                        }
                    break;
                }
                case ChamberKind.TallShaft:
                {
                    // From side to side beside the middle column.
                    bool isLeft = true;
                    foreach (int row in LedgeRows(chamber))
                    {
                        chamber.Ledges.Add(new Area(isLeft ? chamber.Middle - 1 - recipe.LedgeWidth.Least : chamber.Middle + 1, row, recipe.LedgeWidth.Least, 1));
                        isLeft = !isLeft;
                    }
                    break;
                }
                case ChamberKind.PotRun:
                {
                    // As long on both sides of the middle four columns. The right side is always the shorter one.
                    int from = chamber.Middle + 3, length = inside.Right - from + 1;
                    foreach (int row in LedgeRows(chamber))
                    {
                        chamber.Ledges.Add(new Area(chamber.Middle - 1 - length, row, length, 1));
                        chamber.Ledges.Add(new Area(from, row, length, 1));
                    }
                    break;
                }
                default:
                    AddLedges(chance, chamber);
                    break;
            }
        }

        // Who stands on one needs two free rows.
        private IEnumerable<int> LedgeRows(Chamber chamber)
        {
            for (int level = 1; level <= recipe.LedgeLevels && chamber.Floor + level * recipe.LedgeStep + 1 <= chamber.Inside.Top; level++)
                yield return chamber.Floor + level * recipe.LedgeStep - 1;
        }

        // The chambers of the City and the Caverns, before anything is strewn in their stone. Those of the side lands get theirs
        // when the ground of the lands is laid.
        private void FitOutChambers(Chance chance, bool isInASideLand)
        {
            foreach (Chamber chamber in OpenChambers())
            {
                bool isRight = chance.OneIn(2);
                if (IsInASideLand(chamber) == isInASideLand)
                    FitOut(chance, chamber, isRight);
            }
        }

        private void FitOut(Chance chance, Chamber chamber, bool isRight)
        {
            Area inside = chamber.Inside;
            iceWalls.TryGetValue(chamber, out (int Left, int Right) ice);
            int hook = plan.Finds.FindIndex(find => find.Kind == FindKind.Hook && inside.Contains(find.Spot));
            var things = new ChamberThings(chamber.Kind, inside, chamber.Ledges)
            {
                Hook = hook < 0 ? (Spot?)null : plan.Finds[hook].Spot,
                RoadRoom = IsOnTheRoad(chamber.Slot, recipe.SlotRowOf(chamber)) ? RoomOverTheRoad(chamber) : null,
                IsWay = spot => plan.Ways.Exists(way => way.Space.Contains(spot)),
                MustStay = area => MustStay(area, inside) || IsUnderAWayDown(area, inside),
                // Far below every column of a Small World runs a road. That one is safe.
                HasWayUnder = x => plan.Ways.Exists(way => way.Space.Y <= inside.Top && (!recipe.IsSmall || way.Space.Top >= inside.Y - FarBelow) && x >= way.Space.X - 1 && x <= way.Space.Right + 1),
                KeepsLedgesInReach = recipe.IsSmall,
                LeftWall = ice.Left, RightWall = ice.Right, IsRight = isRight,
                HasLeftNiche = niches.Contains((chamber, false)), HasRightNiche = niches.Contains((chamber, true))
            };
            foreach ((Spot spot, char letter) in things.All())
                if (!IsBeyondItsLand(chamber, spot.X, letter))
                    Set(spot, letter, isGround: spot.Y < inside.Y || spot.Y > inside.Top);
            foreach (bool isAtTheRight in new[] { false, true })
                if (niches.Contains((chamber, isAtTheRight)))
                    Reserve(things.NicheAt(isAtTheRight), isBuilt: false);

            if (chamber.Kind == ChamberKind.PotRun)
                foreach (Area shelf in chamber.Ledges)
                    for (int i = 0; i < shelf.Width; i += 2)
                    {
                        var pot = new Spot(shelf.X < chamber.Middle ? shelf.X + i : shelf.Right - i, shelf.Y + 1);
                        if (IsPlace(pot))
                            Add(FindKind.Pot, pot);
                    }
            if (chamber.Kind == ChamberKind.Workshop)
                Spread(chance, FindKind.ScrapHeap, inside.Width < ChamberThings.Wide ? 1 : 3, PlacesOn(new[] { inside }).FindAll(spot =>
                    spot.X >= inside.X + 2 && spot.X <= inside.Right - 2 && (spot.X < chamber.Middle - 1 || spot.X > chamber.Middle + 2)));
        }

        // In a Small World a chamber may lie across a border. A land's own snow, ice and sand end there.
        private bool IsBeyondItsLand(Chamber chamber, int x, char letter)
        {
            const string OfALand = "nIjaU";
            return recipe.IsSmall && OfALand.IndexOf(letter) >= 0
                && !Array.Find(recipe.Areas, land => land.Columns.Contains(chamber.Middle)).Columns.Contains(x);
        }

        private void Set(Spot spot, char letter, bool isGround)
        {
            if (letter == '-')
            {
                LayPlatform(new Area(spot.X, spot.Y, 1, 1));
                return;
            }
            if (letter == 'p')
                Add(FindKind.Pot, spot);
            // An ore stays, and so does whatever somebody has built.
            else if (letter == 'n' || letter == 'I' || letter == 'U')
                if (isGround && !IsPlainGround(world[spot].Kind))
                    return;
            BlockKind kind = letter == 'r' ? BlockKind.Rubble : KindOf(letter);
            // As everywhere: sand is never the wall of a way.
            if (kind == BlockKind.Sand && waysides.Contains(spot))
                kind = BlockKind.Sandstone;
            if (kind == BlockKind.None)
                world[spot] = world[spot].Dug();
            else
                Change(spot, kind);
        }

        private static bool IsPlainGround(BlockKind kind) => kind == BlockKind.Stone || kind == BlockKind.FrozenSoil || kind == BlockKind.Ice
            || kind == BlockKind.Snow || kind == BlockKind.Sandstone || kind == BlockKind.Sand;

        // The floor or the wall of a way under this chamber, or no plain ground.
        private bool MustStay(Area ground, Area inside)
        {
            Area round = ground.Around(1);
            if (plan.Ways.Exists(way => way.Space.Y < inside.Y && way.Space.ColumnsFrom(round) < 0 && way.Space.Y <= round.Top && way.Space.Top >= round.Y))
                return true;
            foreach (Spot spot in SpotsOf(ground))
                if (!IsPlainGround(world[spot].Kind) || IsReserved(spot))
                    return true;
            return false;
        }

        // The lowest Platform of a way from above is one jump over this floor.
        private bool IsUnderAWayDown(Area ground, Area inside) => plan.Ways.Exists(way =>
            way.Space.Y == inside.Y && way.Space.Top > inside.Top && way.Space.ColumnsFrom(ground.Around(1)) < 0);

        // First one in each frozen store, then a second in the wide ones, then one in each other chamber of the Whitewood.
        private void ChooseNiches(Chance chance)
        {
            List<Chamber> whitewood = plan.Chambers.FindAll(chamber => Array.IndexOf(WhitewoodKinds, chamber.Kind) >= 0);
            List<Chamber> stores = whitewood.FindAll(chamber => chamber.Kind == ChamberKind.FrozenStore);
            var places = stores.ConvertAll(store => (store, false));
            places.AddRange(stores.FindAll(store => store.Inside.Width >= ChamberThings.Wide).ConvertAll(store => (store, true)));
            places.AddRange(whitewood.FindAll(chamber => chamber.Kind != ChamberKind.FrozenStore).ConvertAll(chamber => (chamber, false)));
            // A Small World has five such chambers at most, and a shaft goes through one. So any of them may have a second one.
            if (recipe.IsSmall)
                places.AddRange(whitewood.ConvertAll(chamber => (chamber, true)).FindAll(place => !places.Contains(place)));
            // One is under the frozen fall.
            int left = Pick(chance, recipe.ClearNiches) - 1;
            foreach ((Chamber In, bool IsRight) place in places)
            {
                Area niche = new ChamberThings(place.In.Kind, place.In.Inside, place.In.Ledges).NicheAt(place.IsRight);
                if (left > 0 && !MustStay(niche, place.In.Inside) && !IsBeyondItsLand(place.In, niche.X, 'j') && !IsBeyondItsLand(place.In, niche.Right, 'j'))
                {
                    niches.Add(place);
                    left--;
                }
            }
            if (left > 0)
                throw new NoRoom("the niches of clear ice");
        }
    }
}
