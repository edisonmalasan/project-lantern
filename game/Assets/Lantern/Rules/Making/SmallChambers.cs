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

        /// <summary>The City's own row, and its slots.</summary>
        public const int CityFloor = 386, FirstOfTheCity = 14, LastOfTheCity = 22;
        /// <summary>The last one is no wider, so that it ends where the Dunes begin.</summary>
        public const int WidestOfTheLast = 24;

        /// <summary>
        /// The two rows between the roads, each from the west. One that is skipped has taken its two numbers all the same, so
        /// that no place changes the chambers after it.
        /// </summary>
        public static IReadOnlyList<SmallChamber> Draw(IReadOnlyList<SmallPlace> places, Chance chance, Amount width, Amount height) =>
            Joined(DrawAlone(places, chance, width, height));

        /// <summary>The same, each passage as long as if its chamber were alone.</summary>
        public static List<SmallChamber> DrawAlone(IReadOnlyList<SmallPlace> places, Chance chance, Amount width, Amount height)
        {
            var all = new List<SmallChamber>();
            foreach (int floor in new[] { LowerFloor, UpperFloor })
                for (int slot = 0; slot < Slots; slot++)
                {
                    int wide = chance.Range(width.Least, width.Most), high = chance.Range(height.Least, height.Most);
                    all.Add(At(places, slot, floor, wide, high));
                }
            return all;
        }

        /// <summary>Each passage ends at the next chamber of its row.</summary>
        public static IReadOnlyList<SmallChamber> Joined(IReadOnlyList<SmallChamber> alone) =>
            alone.Select(chamber => EndingAtTheNext(chamber, alone.Where(other => other.Inside.Y == chamber.Inside.Y))).ToArray();

        /// <summary>The City's row from the west, after the other two and from the same numbers.</summary>
        public static IReadOnlyList<SmallChamber> DrawCity(IReadOnlyList<SmallPlace> places, Chance chance, Amount width, Amount height)
        {
            var row = new List<SmallChamber>();
            for (int slot = FirstOfTheCity; slot <= LastOfTheCity; slot++)
            {
                int wide = chance.Range(width.Least, width.Most), high = chance.Range(height.Least, height.Most);
                row.Add(InTheCity(places, slot, wide, high, height.Least));
            }
            return row;
        }

        /// <summary>
        /// The one of this size in this slot of the City's row, or a lower one if something lies over it. Skipped if not even
        /// the lowest fits. The maker joins them.
        /// </summary>
        public static SmallChamber InTheCity(IReadOnlyList<SmallPlace> places, int slot, int width, int height, int lowest)
        {
            if (slot == LastOfTheCity)
                width = Math.Min(width, WidestOfTheLast);
            for (; ; height--)
            {
                Area inside = InsideOf(slot, CityFloor, width, height);
                string inTheWay = InTheWay(places, inside.Around(1));
                if (inTheWay == null || height <= lowest)
                    return new SmallChamber(slot, inside, null, inTheWay);
            }
        }

        /// <summary>The place that this area would touch, but for the roads, or null.</summary>
        public static string InTheWay(IReadOnlyList<SmallPlace> places, Area area) =>
            places.FirstOrDefault(place => place.Kind != SmallKind.Road && SmallPlan.Share(place.Bounds, area))?.Name;

        private static Area InsideOf(int slot, int floor, int width, int height) =>
            new Area(FirstSlot + slot * SlotWidth + (SlotWidth - width) / 2, floor + 1, width, height);

        /// <summary>The one of this size in this slot, its passage as long as if it were alone.</summary>
        public static SmallChamber At(IReadOnlyList<SmallPlace> places, int slot, int floor, int width, int height)
        {
            Area inside = InsideOf(slot, floor, width, height);
            string skipped = InTheWay(places, inside.Around(1));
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
                string blocked = InTheWay(places, way.Around(0, 1));
                if (blocked == null)
                    return new SmallChamber(slot, inside, way, null);
                skipped = skipped ?? blocked;
            }
            return new SmallChamber(slot, inside, null, skipped);
        }

        // One of the eight between the roads.
        private static bool IsShaft(SmallPlace place) => place.Kind == SmallKind.Road && place.Name.StartsWith("shaft_", StringComparison.Ordinal);

        // Whatever is built on the way reaches the same shaft: the way there is free from it too. A skipped one carries nobody.
        private static SmallChamber EndingAtTheNext(SmallChamber chamber, IEnumerable<SmallChamber> row)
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
