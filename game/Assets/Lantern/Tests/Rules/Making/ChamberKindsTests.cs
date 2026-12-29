using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>
    /// The kinds of chambers: docs/sandbox/ticket-chamber-kinds.md. What a kind adds is held to every drawing of the sheet, which
    /// is read here from the sheet itself.
    /// </summary>
    public sealed class ChamberKindsTests
    {
        // One drawing of the sheet, its highest row first.
        public sealed class Drawing
        {
            public string Name;
            public int Width, Height, Low;
            public bool IsOnTheRoad;
            public string[] Rows;
            public char At(int column, int row) => Rows[Height + 2 - row][column];
            public override string ToString() => $"{Name} {Width} x {Height}";
        }

        private static readonly Dictionary<string, ChamberKind> Names = new Dictionary<string, ChamberKind>
        {
            ["icicle"] = ChamberKind.IcicleHall, ["store"] = ChamberKind.FrozenStore, ["snow"] = ChamberKind.SnowCellar,
            ["crevasse"] = ChamberKind.Crevasse, ["funnel"] = ChamberKind.SandFunnel, ["painted"] = ChamberKind.PaintedHall,
            ["jar"] = ChamberKind.JarCellar, ["well"] = ChamberKind.WellShaft, ["street"] = ChamberKind.Street,
            ["pipes"] = ChamberKind.PipeWorks, ["workshop"] = ChamberKind.Workshop, ["storehouse"] = ChamberKind.StoreHouse,
            ["potrun"] = ChamberKind.PotRun, ["clock"] = ChamberKind.ClockPit, ["dripstone"] = ChamberKind.Dripstone,
            ["drylake"] = ChamberKind.DryLake, ["oldmine"] = ChamberKind.OldMine, ["grotto"] = ChamberKind.GemGrotto,
            ["shaft"] = ChamberKind.TallShaft, ["rubble"] = ChamberKind.RubbleSlope
        };

        private static List<Drawing> Drawings()
        {
            var found = new List<Drawing>();
            foreach (Match match in Regex.Matches(Sheets.Read("docs/sandbox/ticket-chamber-kinds.md"),
                "```chamber name=([a-z]+) w=([0-9]+) h=([0-9]+) low=(-?[0-9]+)([^\n]*)\n([^`]*)```"))
                found.Add(new Drawing
                {
                    Name = match.Groups[1].Value, Width = int.Parse(match.Groups[2].Value), Height = int.Parse(match.Groups[3].Value),
                    Low = int.Parse(match.Groups[4].Value), IsOnTheRoad = match.Groups[5].Value.Contains("road=yes"),
                    Rows = match.Groups[6].Value.Trim().Split('\n')
                });
            return found;
        }

        [Test]
        public void EveryKindHasADrawing()
        {
            List<Drawing> drawings = Drawings();
            Assert.AreEqual(39, drawings.Count);
            CollectionAssert.AreEquivalent(Enum.GetValues(typeof(ChamberKind)).Cast<ChamberKind>().Where(kind => kind != ChamberKind.None && kind < ChamberKind.IceHall),
                drawings.Select(drawing => Names[drawing.Name]).Distinct());
        }

        // The first 6 by 8 without a ledge, beside the middle where a way may come down.
        private static Area RoadRoomIn(Area inside, List<Area> ledges)
        {
            int middle = inside.X + inside.Width / 2;
            return Enumerable.Range(inside.X, inside.Width - 5).Select(x => new Area(x, inside.Y, 6, 8))
                .First(room => (room.Right < middle - 1 || room.X > middle + 2) && !ledges.Any(ledge => ledge.Y <= room.Top && ledge.ColumnsFrom(room) < 0));
        }

        // In a chamber 40 wide the left dip goes from column 0 to 18. Each: where the ledge begins, and the rims then.
        [TestCase(5, 0, 18)]
        [TestCase(6, 1, 18)]
        [TestCase(7, 2, 18)]
        [TestCase(8, 0, 17)]
        [TestCase(9, 0, 18)]
        public void ADipLeavesTheLowestLedgeWithinAJumpOfItsRim(int column, int left, int right)
        {
            var inside = new Area(100, 100, 40, 12);
            foreach (ChamberKind kind in new[] { ChamberKind.DryLake, ChamberKind.SandFunnel })
            {
                int[] Dug(bool keeps, int row) => new ChamberThings(kind, inside, new List<Area> { new Area(100 + column, row, 5, 1) }) { KeepsLedgesInReach = keeps }
                    .All().Where(thing => thing.Letter == '.' && thing.Spot.X < 120).Select(thing => thing.Spot.X - 100).Distinct().OrderBy(x => x).ToArray();
                // The rims themselves are whole.
                CollectionAssert.AreEqual(Enumerable.Range(left + 1, right - left - 1), Dug(true, 102), $"{kind}");
                // A higher ledge has one below it. And the World of 800 keeps its ground.
                CollectionAssert.AreEqual(Enumerable.Range(1, 17), Dug(true, 105), $"{kind}");
                CollectionAssert.AreEqual(Enumerable.Range(1, 17), Dug(false, 102), $"{kind}");
            }
        }

        // Its rim too: sand there would hide an ore, or fall into a way.
        [TestCase(ChamberKind.SandFunnel)]
        [TestCase(ChamberKind.DryLake)]
        public void AFloorDipsOnlyWhereTheWholeDipMay(ChamberKind kind)
        {
            var inside = new Area(100, 100, 34, 12);
            var asked = new List<Area>();
            Spot[] UnderTheFloor(bool mustStay) => new ChamberThings(kind, inside, new List<Area>())
            {
                MustStay = area =>
                {
                    asked.Add(area);
                    return mustStay;
                }
            }.All().Where(thing => thing.Spot.Y < inside.Y).Select(thing => thing.Spot).ToArray();

            Assert.IsEmpty(UnderTheFloor(true));
            asked.Clear();
            Spot[] dug = UnderTheFloor(false);
            Assert.IsNotEmpty(dug);
            foreach (Spot spot in dug)
                Assert.IsTrue(asked.Any(area => area.Contains(spot)), $"{spot}");
        }

        [Test]
        public void NothingHangsRoundAHook()
        {
            var inside = new Area(100, 100, 34, 12);
            var hook = new Spot(107, 109);
            Spot[] Near(Spot? here) => new ChamberThings(ChamberKind.IcicleHall, inside, new List<Area>()) { Hook = here }.All()
                .Select(thing => thing.Spot).Where(spot => Math.Abs(spot.X - hook.X) <= 1 && Math.Abs(spot.Y - hook.Y) <= 1).ToArray();
            CollectionAssert.AreEqual(new[] { new Spot(107, 110) }, Near(null));
            Assert.IsEmpty(Near(hook));
        }

        [Test]
        public void WhatAKindAddsIsWhatTheSheetDraws()
        {
            var faults = new StringBuilder();
            foreach (Drawing drawing in Drawings())
            {
                ChamberKind kind = Names[drawing.Name];
                var inside = new Area(100, 100, drawing.Width, drawing.Height);
                int left = 0, right = 0;
                if (kind == ChamberKind.Crevasse)
                {
                    while (drawing.At(left, drawing.Height) == 'I')
                        left++;
                    while (drawing.At(drawing.Width - 1 - right, drawing.Height) == 'I')
                        right++;
                }
                var ledges = new List<Area>();
                Spot? hook = null;
                for (int row = 1; row <= drawing.Height; row++)
                    for (int column = left; column < drawing.Width - right; column++)
                        if (drawing.At(column, row) == 'o')
                            hook = new Spot(100 + column, 99 + row);
                        else if (drawing.At(column, row) == '-')
                        {
                            int from = column;
                            while (column + 1 < drawing.Width - right && drawing.At(column + 1, row) == '-')
                                column++;
                            ledges.Add(new Area(100 + from, 99 + row, column - from + 1, 1));
                        }
                var things = new ChamberThings(kind, inside, ledges)
                {
                    Hook = hook, LeftWall = left, RightWall = right, RoadRoom = drawing.IsOnTheRoad ? RoadRoomIn(inside, ledges) : (Area?)null,
                    HasLeftNiche = kind == ChamberKind.FrozenStore, HasRightNiche = kind == ChamberKind.FrozenStore && drawing.Width >= ChamberThings.Wide
                };

                var made = things.All().ToDictionary(thing => thing.Spot, thing => thing.Letter);
                char ground = drawing.At(0, drawing.Height + 2) == 'I' ? 'z' : drawing.At(0, drawing.Height + 2);
                for (int row = drawing.Height + 2; row >= drawing.Low; row--)
                {
                    var drawn = new StringBuilder();
                    var got = new StringBuilder();
                    for (int column = 0; column < drawing.Width; column++)
                    {
                        char wanted = drawing.At(column, row);
                        // Pictures, the hook, ledges, and what is strewn later.
                        if (wanted == '!' || wanted == 'o' || wanted == 'M' || wanted == 'H' || wanted == 'p' && (kind == ChamberKind.JarCellar || kind == ChamberKind.PotRun)
                            || wanted == '-' && ledges.Any(ledge => ledge.Contains(new Spot(100 + column, 99 + row))))
                            wanted = '.';
                        bool isGround = row <= 0 || row > drawing.Height;
                        drawn.Append(wanted);
                        got.Append(made.TryGetValue(new Spot(100 + column, 99 + row), out char letter) ? letter : isGround ? ground : '.');
                    }
                    if (drawn.ToString() != got.ToString())
                        faults.Append($"{drawing}, row {row}:\n  drawn {drawn}\n  made  {got}\n");
                }
            }
            Assert.IsEmpty(faults.ToString());
        }
    }
}
