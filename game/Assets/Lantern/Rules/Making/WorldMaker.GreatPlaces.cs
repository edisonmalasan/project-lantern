using System.Collections.Generic;

namespace Lantern.Rules
{
    // The ice hall and the tomb, each in place of a chamber of the highest row: docs/sandbox/ticket-great-places.md. Their step
    // has the number 54.
    public sealed partial class WorldMaker
    {
        private readonly Dictionary<(int Slot, int Row), GreatPlace> greatPlaces = new Dictionary<(int Slot, int Row), GreatPlace>();

        // In slots without a way down from the grass. The hall has a chamber on both sides, so it is never the last one.
        private void ChooseGreatPlaces(Chance chance)
        {
            foreach (SideLayout side in sides)
            {
                bool isHall = side.Land == SideLand.Whitewood;
                var slots = new List<int>();
                for (int slot = isHall ? 1 : 0; slot < recipe.SlotColumns - (isHall ? 1 : 0); slot++)
                    if (!recipe.CitySlots.Contains(slot) && slot > recipe.CitySlots.Most == side.IsEast
                        && !plan.Entrances.Exists(entrance => SlotOf(entrance.X) == slot))
                        slots.Add(slot);
                if (slots.Count == 0)
                    throw new NoRoom("a great place");
                int chosen = slots[chance.Range(0, slots.Count - 1)];
                ChamberKind kind = isHall ? ChamberKind.IceHall : ChamberKind.Tomb;
                int left = chance.Range(SlotStart(chosen) + recipe.SlotMargin,
                    SlotStart(chosen + 1) - recipe.SlotMargin - GreatPlace.DrawingOf(kind).Width);
                greatPlaces.Add((chosen, recipe.SlotRows.Length - 1),
                    new GreatPlace(kind, left, Pick(chance, isHall ? recipe.HallRows : recipe.TombRows), chance.OneIn(2)));
            }
        }

        // For the ways it is a chamber like any other. The rest of the drawing comes when the ground of the lands lies.
        private void AddGreatPlace(GreatPlace place, int slot)
        {
            var chamber = new Chamber(place.Inside, slot, isUpper: true, isSmallRoom: false) { Kind = place.Kind };
            chamber.Ledges.AddRange(place.Ledges());
            plan.Chambers.Add(chamber);
        }

        private void StampGreatPlaces()
        {
            foreach (GreatPlace place in greatPlaces.Values)
                foreach ((Spot spot, char letter) in place.Cells())
                {
                    // Its land's, also where the border runs through it.
                    world[spot] = world[spot].Walled(place.Kind == ChamberKind.IceHall ? WallKind.FrozenSoil : WallKind.Sandstone);
                    // Its Platforms lie already, and a way goes in through its wall or its floor.
                    if (letter == '-' || plan.Ways.Exists(way => way.Space.Contains(spot)))
                        continue;
                    BlockKind kind = KindOf(letter);
                    if (kind == BlockKind.None)
                        world[spot] = world[spot].Dug();
                    else
                        Change(spot, kind);
                    if (FindOf(letter) is FindKind find)
                        Add(find, spot);
                }
        }

        private bool IsInAGreatPlace(Spot spot)
        {
            foreach (GreatPlace place in greatPlaces.Values)
                if (place.Whole.Contains(spot))
                    return true;
            return false;
        }
    }
}
