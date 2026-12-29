using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>Where one ordinary chamber of a Small World would be, before a Block is cut.</summary>
    public sealed class SmallChamber
    {
        /// <summary>From the west, 0 to 40.</summary>
        public readonly int Slot;
        public readonly Area Inside;
        /// <summary>To the shaft, or to the chamber on the way that goes on from there. Null where a shaft touches it.</summary>
        public readonly Area? Passage;
        /// <summary>The place that it or its passage would touch. Null if it is built.</summary>
        public readonly string Skipped;

        public SmallChamber(int slot, Area inside, Area? passage, string skipped)
        {
            Slot = slot;
            Inside = inside;
            Passage = passage;
            Skipped = skipped;
        }

        public override string ToString() => $"slot {Slot}, {Inside}" + (Skipped == null ? $", passage {Passage}" : $", skipped for {Skipped}");
    }

    /// <summary>
    /// The ordinary chambers of a Small World between its roads: docs/sandbox/ticket-small-ground.md, 3.3 step 9. All with
    /// the Belfry to the east. A road or a shaft may be cut. Beside any other place one Spot stays.
    /// </summary>
    public static class SmallChambers
    {
        public const int Slots = 41, FirstSlot = 16, SlotWidth = 48;
        /// <summary>The Blocks one stands on, of the row in the Caverns and of the one over it.</summary>
        public const int LowerFloor = 190, UpperFloor = 304;
        private const int PassageHeight = 3;

        /// <summary>
        /// Row by row, each from the west. One that is skipped has taken its two numbers all the same, so that no place
        /// changes the chambers after it.
        /// </summary>
        public static IReadOnlyList<SmallChamber> Draw(IReadOnlyList<SmallPlace> places, Chance chance, Amount width, Amount height)
        {
            var all = new List<SmallChamber>();
            foreach (int floor in new[] { LowerFloor, UpperFloor })
            {
                var row = new List<SmallChamber>();
                for (int slot = 0; slot < Slots; slot++)
                {
                    int wide = chance.Range(width.Least, width.Most), high = chance.Range(height.Least, height.Most);
                    row.Add(At(places, slot, floor, wide, high));
                }
                all.AddRange(row.Select(chamber => EndingAtTheNext(chamber, row)));
            }
            return all;
        }

        /// <summary>The one of this size in this slot, its passage as long as if it were alone.</summary>
        public static SmallChamber At(IReadOnlyList<SmallPlace> places, int slot, int floor, int width, int height)
        {
            var inside = new Area(FirstSlot + slot * SlotWidth + (SlotWidth - width) / 2, floor + 1, width, height);
            string InTheWay(Area area) => places.FirstOrDefault(place => place.Kind != SmallKind.Road && SmallPlan.Share(place.Bounds, area))?.Name;
            string skipped = InTheWay(inside.Around(1));
            if (skipped != null)
                return new SmallChamber(slot, inside, null, skipped);

            Area[] shafts = places.Where(IsShaft).Select(place => place.Bounds).OrderBy(shaft => shaft.ColumnsFrom(inside)).ToArray();
            if (shafts[0].ColumnsFrom(inside) <= 0)
                return new SmallChamber(slot, inside, null, null);
            Area To(Area shaft)
            {
                int from = shaft.X < inside.X ? shaft.Right + 1 : inside.Right + 1;
                return new Area(from, inside.Y, shaft.ColumnsFrom(inside), PassageHeight);
            }
            var ways = new List<Area> { To(shafts[0]) };
            // In the upper row the nearest shaft on the other side will do as well.
            if (floor == UpperFloor)
                foreach (Area other in shafts.Where(shaft => (shaft.X < inside.X) != (shafts[0].X < inside.X)).Take(1))
                    ways.Add(To(other));
            foreach (Area way in ways)
            {
                // At both its ends it is open. Over and under it a row stays.
                string blocked = InTheWay(way.Around(0, 1));
                if (blocked == null)
                    return new SmallChamber(slot, inside, way, null);
                skipped = skipped ?? blocked;
            }
            return new SmallChamber(slot, inside, null, skipped);
        }

        // One of the eight between the roads.
        private static bool IsShaft(SmallPlace place) => place.Kind == SmallKind.Road && place.Name.StartsWith("shaft_", StringComparison.Ordinal);

        // Whatever is built on the way reaches the same shaft: the way there is free from it too. A skipped one carries nobody.
        private static SmallChamber EndingAtTheNext(SmallChamber chamber, List<SmallChamber> row)
        {
            if (!(chamber.Passage is Area way))
                return chamber;
            bool isEast = way.X > chamber.Inside.X;
            int from = way.X, to = way.Right;
            foreach (SmallChamber other in row)
                if (other.Skipped == null && other.Slot != chamber.Slot && other.Inside.Right >= from && other.Inside.X <= to)
                    if (isEast)
                        to = other.Inside.X - 1;
                    else
                        from = other.Inside.Right + 1;
            return new SmallChamber(chamber.Slot, chamber.Inside, new Area(from, way.Y, to - from + 1, way.Height), null);
        }
    }
}
