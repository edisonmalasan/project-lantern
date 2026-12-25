using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// A drawn place that stands where a chamber would, wall and roof with it: docs/sandbox/ticket-great-places.md. Its
    /// columns count from 0 at the left end of the drawing, its rows from 1 where a player stands at its doors.
    /// </summary>
    internal sealed class GreatPlace
    {
        /// <summary>Each World has one of each.</summary>
        public static readonly ChamberKind[] Kinds = { ChamberKind.IceHall, ChamberKind.Tomb };

        public readonly ChamberKind Kind;
        public readonly SideDrawing Drawing;
        private readonly int left, floor;
        private readonly bool isFlipped;

        /// <summary>Its first column, and the row in which one stands at its doors.</summary>
        public GreatPlace(ChamberKind kind, int left, int floor, bool isFlipped)
        {
            Kind = kind;
            Drawing = DrawingOf(kind);
            this.left = left;
            this.floor = floor;
            this.isFlipped = isFlipped;
        }

        /// <summary>The one that this chamber is.</summary>
        public static GreatPlace Of(Chamber chamber, bool isFlipped) =>
            new GreatPlace(chamber.Kind, chamber.Inside.X - ShellOf(chamber.Kind), chamber.Floor, isFlipped);

        public static SideDrawing DrawingOf(ChamberKind kind) => kind switch
        {
            ChamberKind.IceHall => PlaceDrawings.Hall,
            ChamberKind.Tomb => PlaceDrawings.Tomb,
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Nobody has drawn it.")
        };

        // The hall has a wall of ice on each side. Of the tomb, the burrow under it counts as the chamber: the ways join that.
        private static int ShellOf(ChamberKind kind) => kind == ChamberKind.IceHall ? 2 : 0;

        public Area Whole => new Area(left, floor - 1 + Drawing.Low, Drawing.Width, Drawing.High - Drawing.Low + 1);

        /// <summary>What the ways and the other chambers take for its inside.</summary>
        public Area Inside => new Area(left + ShellOf(Kind), floor, Drawing.Width - 2 * ShellOf(Kind), Kind == ChamberKind.IceHall ? 10 : 3);

        /// <summary>Every cell and its letter on the sheet.</summary>
        public IEnumerable<(Spot Spot, char Letter)> Cells()
        {
            for (int row = Drawing.Low; row <= Drawing.High; row++)
                for (int i = 0; i < Drawing.Width; i++)
                    yield return (new Spot(left + (isFlipped ? Drawing.Width - 1 - i : i), floor - 1 + row), Drawing.At(i, row));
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
