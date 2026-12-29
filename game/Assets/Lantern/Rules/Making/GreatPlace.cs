using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// A drawn place that stands where one chamber or more would, wall and roof with it: docs/sandbox/ticket-great-places.md.
    /// Its columns count from 0 at the left end of the drawing, its rows from 1 where a player stands at its doors.
    /// </summary>
    internal sealed class GreatPlace
    {
        /// <summary>Each World has one of each. And how many chambers it is for the ways.</summary>
        public static readonly (ChamberKind Kind, int Parts)[] All =
        {
            (ChamberKind.IceHall, 1), (ChamberKind.Tomb, 1), (ChamberKind.MineGallery, 2), (ChamberKind.GreatCave, 4), (ChamberKind.MotherLode, 1)
        };

        // The Great Cave's: where its upper chambers begin, from its floor, and how wide a landing is.
        private const int UpperFrom = 36, LandingWidth = 8;

        public readonly ChamberKind Kind;
        public readonly SideDrawing Drawing;
        /// <summary>What the ways and the other chambers take for its inside: the lowest first, the left one before the right one.</summary>
        public readonly Area[] Insides;
        private readonly int left, floor;
        private readonly bool isFlipped;
        // The Great Cave's: under the ways in from the chambers beside its upper half.
        private readonly List<Area> landings = new List<Area>();

        /// <summary>
        /// Its first column, and the row in which one stands at its doors. Of the Great Cave also the rows in which one stands in
        /// the upper chambers beside it, none at the World's edge.
        /// </summary>
        public GreatPlace(ChamberKind kind, int left, int floor, bool isFlipped, int? leftFloor = null, int? rightFloor = null)
        {
            Kind = kind;
            Drawing = DrawingOf(kind);
            this.left = left;
            this.floor = floor;
            this.isFlipped = isFlipped;
            if (leftFloor != null)
                landings.Add(new Area(left, leftFloor.Value - 1, LandingWidth, 1));
            if (rightFloor != null)
                landings.Add(new Area(left + Drawing.Width - LandingWidth, rightFloor.Value - 1, LandingWidth, 1));

            Area Inside(int column, int from, int width, int height) => new Area(left + column, from, width, height);
            // Of two halves the middle is where a way from above comes down: columns 19 to 22 and 67 to 70, either way round.
            const int LeftWidth = 41, RightFrom = 47, RightWidth = 43;
            int upperLeft = leftFloor ?? floor + UpperFrom, upperRight = rightFloor ?? floor + UpperFrom, top = floor - 1 + Drawing.High - 2;
            Insides = kind switch
            {
                // It has a wall of ice on each side.
                ChamberKind.IceHall => new[] { Inside(2, floor, Drawing.Width - 4, 10) },
                // The burrow under it: the ways join that.
                ChamberKind.Tomb => new[] { Inside(0, floor, Drawing.Width, 3) },
                ChamberKind.MineGallery => new[] { Inside(0, floor, LeftWidth, 8), Inside(RightFrom, floor, RightWidth, 8) },
                ChamberKind.GreatCave => new[]
                {
                    Inside(0, floor, LeftWidth, UpperFrom), Inside(RightFrom, floor, RightWidth, UpperFrom),
                    Inside(0, upperLeft, LeftWidth, top - upperLeft + 1), Inside(RightFrom, upperRight, RightWidth, top - upperRight + 1)
                },
                _ => new[] { Inside(10, floor, 20, 9) }
            };
        }

        /// <summary>The one that these chambers are, in the order of Insides.</summary>
        public static GreatPlace Of(IReadOnlyList<Chamber> parts, bool isFlipped, int slotColumns)
        {
            Chamber first = parts[0];
            bool isCave = first.Kind == ChamberKind.GreatCave;
            // How far its first inside is from its first column.
            int column = new GreatPlace(first.Kind, 0, first.Floor, isFlipped).Insides[0].X;
            return new GreatPlace(first.Kind, first.Inside.X - column, first.Floor, isFlipped,
                isCave && first.Slot > 0 ? parts[2].Floor : (int?)null, isCave && parts[1].Slot < slotColumns - 1 ? parts[3].Floor : (int?)null);
        }

        /// <summary>
        /// Those that stand in a Small World so far, where its Plan says. The tomb is drawn for the springs beside it. Which way
        /// round the hall is, the seed says.
        /// </summary>
        public static GreatPlace[] Of(SmallPlan small, ulong seed, int attempt)
        {
            GreatPlace At(string name, ChamberKind kind, bool isFlipped)
            {
                Area box = small.Places.Single(place => place.Name == name).Bounds;
                return new GreatPlace(kind, box.X, box.Y + 1 - DrawingOf(kind).Low, isFlipped != small.Mirrored);
            }
            var chance = new Chance(seed, attempt, 54);
            return new[] { At("ice_hall", ChamberKind.IceHall, chance.OneIn(2)), At("tucked_in_tomb_stamp", ChamberKind.Tomb, false) };
        }

        public static SideDrawing DrawingOf(ChamberKind kind) => kind switch
        {
            ChamberKind.IceHall => PlaceDrawings.Hall,
            ChamberKind.Tomb => PlaceDrawings.Tomb,
            ChamberKind.MineGallery => PlaceDrawings.Mine,
            ChamberKind.GreatCave => PlaceDrawings.Cave,
            ChamberKind.MotherLode => PlaceDrawings.Lode,
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Nobody has drawn it.")
        };

        public Area Whole => new Area(left, floor - 1 + Drawing.Low, Drawing.Width, Drawing.High - Drawing.Low + 1);

        /// <summary>Every cell and its letter on the sheet.</summary>
        public IEnumerable<(Spot Spot, char Letter)> Cells()
        {
            for (int row = Drawing.Low; row <= Drawing.High; row++)
                for (int i = 0; i < Drawing.Width; i++)
                {
                    var spot = new Spot(left + (isFlipped ? Drawing.Width - 1 - i : i), floor - 1 + row);
                    yield return (spot, landings.Exists(landing => landing.Contains(spot)) ? '-' : Drawing.At(i, row));
                }
        }

        /// <summary>Its Platforms, each run of them as one.</summary>
        public List<Area> Ledges()
        {
            var ledges = new List<Area>();
            foreach ((Spot spot, char letter) in Cells())
            {
                if (letter != '-')
                    continue;
                int beside = ledges.FindIndex(ledge => ledge.Y == spot.Y && (ledge.Right == spot.X - 1 || ledge.X == spot.X + 1));
                if (beside < 0)
                    ledges.Add(new Area(spot.X, spot.Y, 1, 1));
                else
                    ledges[beside] = new Area(Math.Min(ledges[beside].X, spot.X), spot.Y, ledges[beside].Width + 1, 1);
            }
            return ledges;
        }
    }
}
