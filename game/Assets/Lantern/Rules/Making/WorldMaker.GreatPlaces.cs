using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    // The places that every larger World has once: docs/sandbox/ticket-great-places.md. The ice hall and the tomb come in place of
    // a chamber of the highest row, the Great Cave and the Old Mine in place of chambers of the Caverns, and the Mother Lode's
    // room under one of those. Their steps have the numbers 54 and 55.
    public sealed partial class WorldMaker
    {
        private readonly List<GreatPlace> greatPlaces = new List<GreatPlace>();
        // The slots of chambers that a great place stands for. No chamber is cut there.
        private readonly HashSet<(int Slot, int Row)> taken = new HashSet<(int Slot, int Row)>();
        // The left one of its two slots. The lift goes up in one of the Old Mine's. None in the first World.
        private int caveSlot = -1, mineSlot = -1, liftSlot = -1;

        private void ChooseGreatPlaces(Chance chance)
        {
            // In slots without a way down from the grass. The hall has a chamber on both sides, so it is never the last one.
            foreach (SideLayout side in sides)
            {
                bool isHall = side.Land == SideLand.Whitewood;
                int slot = PickSlot(chance, isHall ? 1 : 0, recipe.SlotColumns - (isHall ? 2 : 1), one => !recipe.CitySlots.Contains(one)
                    && one > recipe.CitySlots.Most == side.IsEast && !plan.Entrances.Exists(entrance => SlotOf(entrance.X) == one));
                ChamberKind kind = isHall ? ChamberKind.IceHall : ChamberKind.Tomb;
                int left = chance.Range(SlotStart(slot) + recipe.SlotMargin,
                    SlotStart(slot + 1) - recipe.SlotMargin - GreatPlace.DrawingOf(kind).Width);
                var place = new GreatPlace(kind, left, Pick(chance, isHall ? recipe.HallRows : recipe.TombRows), chance.OneIn(2));
                taken.Add((slot, recipe.SlotRows.Length - 1));
                AddGreatPlace(place, slot);
            }

            // Under a side land, over both lower rows. The Lamplighter's Room is in one of those.
            caveSlot = PickSlot(chance, 0, recipe.SlotColumns - 2, one =>
                !recipe.CitySlots.Contains(one) && !recipe.CitySlots.Contains(one + 1) && room.Slot != one && room.Slot != one + 1);
            foreach (int slot in new[] { caveSlot, caveSlot + 1 })
            {
                taken.Add((slot, 0));
                taken.Add((slot, 1));
            }
            mineSlot = PickSlot(chance, 0, recipe.SlotColumns - 2, one =>
                !taken.Contains((one, 0)) && !taken.Contains((one + 1, 0)) && room != (one, 0) && room != (one + 1, 0));
            taken.Add((mineSlot, 0));
            taken.Add((mineSlot + 1, 0));
        }

        private int PickSlot(Chance chance, int least, int most, System.Predicate<int> fits) =>
            PickColumn(chance, least, most, fits) ?? throw new NoRoom("a great place");

        // Those that join chambers near them come when these are cut.
        private void AddDeepPlaces(Chance chance)
        {
            Amount lowest = recipe.SlotRows[0];
            AddGreatPlace(new GreatPlace(ChamberKind.GreatCave, SlotStart(caveSlot) + recipe.SlotMargin, lowest.Least, chance.OneIn(2),
                ChamberAt((caveSlot - 1, 1))?.Floor, ChamberAt((caveSlot + 2, 1))?.Floor), caveSlot);

            // The lift goes straight up to a chamber of the next row, and through nothing that is drawn in the mine.
            int floor = Pick(chance, recipe.MineRows);
            var ways = new List<(GreatPlace Mine, int Slot)>();
            foreach (int slot in new[] { mineSlot, mineSlot + 1 })
                foreach (bool isFlipped in new[] { false, true })
                {
                    GreatPlace mine = MineAt(floor, isFlipped);
                    if (room != (slot, 1) && IsFree(mine, LiftIn(slot)))
                        ways.Add((mine, slot));
                }
            (GreatPlace chosen, int lift) = ways[chance.Range(0, ways.Count - 1)];
            liftSlot = lift;
            AddGreatPlace(chosen, mineSlot);
            CutShaft(LiftIn(liftSlot).X, floor, ChamberAt((liftSlot, 1)).Floor - 1);

            // The way down to the Mother Lode is in the middle of the chamber over it, and at one side in the drawing.
            const int ShaftFrom = 12;
            int over = PickSlot(chance, 0, recipe.SlotColumns - 1, slot =>
                slot != liftSlot && slot != caveSlot && slot != caveSlot + 1 && room != (slot, 0));
            int shaft = ShaftAround(ChamberAt((over, 0)).Middle);
            bool isLodeFlipped = chance.OneIn(2);
            int fromLeft = isLodeFlipped ? GreatPlace.DrawingOf(ChamberKind.MotherLode).Width - ShaftFrom - recipe.ShaftWidth : ShaftFrom;
            AddGreatPlace(new GreatPlace(ChamberKind.MotherLode, shaft - fromLeft, recipe.LodeRow, isLodeFlipped), over);
            CutShaft(shaft, recipe.LodeRow, ChamberAt((over, 0)).Floor - 1);
        }

        private Area LiftIn(int slot) => LiftUnder(ChamberAt((slot, 1)).Middle);
        // Only its columns count.
        private Area LiftUnder(int middle) => new Area(ShaftAround(middle), 0, recipe.ShaftWidth, 1);

        private GreatPlace MineAt(int floor, bool isFlipped) =>
            new GreatPlace(ChamberKind.MineGallery, SlotStart(mineSlot) + recipe.SlotMargin, floor, isFlipped);

        private static bool IsFree(GreatPlace mine, Area lift) =>
            !mine.Cells().Any(cell => lift.HasColumn(cell.Spot.X) && "wopH".IndexOf(cell.Letter) >= 0);

        // The chambers over the mine stand so that a lift fits under each, the mine one way round or the other. One of them may be
        // the Lamplighter's Room, which has none.
        private bool IsOverTheMine(int slot, int row) => row == 1 && (slot == mineSlot || slot == mineSlot + 1);

        private bool MayHaveALift(int middle)
        {
            Area lift = LiftUnder(middle);
            return IsFree(MineAt(recipe.MineRows.Least, isFlipped: false), lift) || IsFree(MineAt(recipe.MineRows.Least, isFlipped: true), lift);
        }

        // For the ways it is so many chambers like any other. The rest of the drawing comes when the ground of the lands lies.
        private void AddGreatPlace(GreatPlace place, int slot)
        {
            greatPlaces.Add(place);
            var parts = new List<Chamber>();
            for (int i = 0; i < place.Insides.Length; i++)
                parts.Add(new Chamber(place.Insides[i], slot + i % 2, isUpper: place.Kind == ChamberKind.IceHall || place.Kind == ChamberKind.Tomb,
                    isSmallRoom: false) { Kind = place.Kind });
            foreach (Area ledge in place.Ledges())
            {
                // To the half in which it begins.
                parts.FindLast(part => part.Floor == parts[0].Floor && part.Inside.X <= ledge.X).Ledges.Add(ledge);
                LayPlatform(ledge);
            }
            foreach (Chamber part in parts)
                Cut(part.Inside);
            plan.Chambers.AddRange(parts);
        }

        private void StampGreatPlaces()
        {
            foreach (GreatPlace place in greatPlaces)
                foreach ((Spot spot, char letter) in place.Cells())
                {
                    // Its land's, also where the border runs through it.
                    if (place.Kind == ChamberKind.IceHall || place.Kind == ChamberKind.Tomb)
                        world[spot] = world[spot].Walled(place.Kind == ChamberKind.IceHall ? WallKind.FrozenSoil : WallKind.Sandstone);
                    if (FindOf(letter) is FindKind find)
                        Add(find, spot);
                    // Its Platforms lie already, and a way goes in through its wall or its floor.
                    // A road of a Small World goes through what is drawn, steps and all.
                    if (letter == '-' || (recipe.IsSmall ? place.WayIn?.Contains(spot) == true : plan.Ways.Exists(way => way.Space.Contains(spot))))
                        continue;
                    BlockKind kind = KindOf(letter);
                    if (kind == BlockKind.None)
                        world[spot] = world[spot].Dug();
                    else
                        Change(spot, kind);
                }
        }

        private bool IsInAGreatPlace(Spot spot)
        {
            foreach (GreatPlace place in greatPlaces)
                if (place.Whole.Contains(spot))
                    return true;
            return false;
        }

        // A way needs no way to itself.
        private static bool AreOneGreatPlace(Chamber one, Chamber other) => one.IsGreatPlace && one.Kind == other.Kind;
    }
}
