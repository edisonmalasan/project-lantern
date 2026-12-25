#!/usr/bin/env python3
"""Checks the drawings of docs/sandbox/ticket-side-drawings.md. No Unity.

A drawing is a ```side name=... width=... low=... fence. Rows are counted from 190; `low` is the last row drawn,
and everything below it is ground. Options:
  field=a..b          the Ringing Wood's ground: level, 16 of sky, no hook
  climb=x,y;x,y;...   the first is a standing Spot, the rest hooks, each at most 6 from the one before
  level=n             begins and ends with n level columns (2 if not said)
  ends=cleft          the end columns are level underfoot and free in rows 1 to 6, with a cliff over them
  sky=a..b,h          columns a..b are level or lower, and nothing but pictures and hooks up to row h

With --code it writes them into the World maker too: SideDrawings.cs. A test holds that file to the sheet.
"""
import pathlib, re, sys

SHEET = pathlib.Path(__file__).resolve().parents[2] / "docs/sandbox/ticket-side-drawings.md"
CODE = SHEET.parents[2] / "game/Assets/Lantern/Rules/Making/SideDrawings.cs"
SOLID = set("nzIjaAuUEwt#")
NATURAL = set("nzIjaAu#")
SAND = "a"
WIDTHS = {"stair": 36, "fall": 64, "lake": 36, "firs": 28, "field": 22, "drifts": 22, "crevasse": 22, "ruin": 22,
          "hare": 22, "run": 72, "sandglass": 50, "tower": 24, "ribs": 24, "shelf": 16}


class Drawing:
    def __init__(self, header, rows, surface):
        self.options = dict(word.split("=", 1) for word in header.split())
        self.name = self.options["name"]
        self.width, self.low = int(self.options["width"]), int(self.options["low"])
        self.high = self.low + len(rows) - 1
        self.rows, self.surface = rows, surface

    def at(self, x, y):
        if not 0 <= x < self.width:
            return "."
        if y < self.low:
            return "#"
        if y > self.high:
            return "."
        return self.rows[self.high - y][x]

    def solid(self, x, y):
        return self.at(x, y) in SOLID

    def carries(self, x, y):
        return self.solid(x, y) or self.at(x, y) == "-"

    def walk(self, start):
        """Every Spot a walker without the thread stands on: one column over, at most 3 up, any way down."""
        seen, todo = {start}, [start]
        while todo:
            x, y = todo.pop()
            for up in range(4):
                if self.solid(x, y + up) or self.solid(x, y + up + 1):
                    break
                for side in (-1, 0, 1):
                    to = x + side
                    if not 0 <= to < self.width or self.solid(to, y + up) or self.solid(to, y + up + 1):
                        continue
                    row = y + up
                    while True:
                        if self.carries(to, row - 1) and (to, row) not in seen:
                            seen.add((to, row))
                            todo.append((to, row))
                        if self.solid(to, row - 1):
                            break
                        row -= 1
        return seen


def mirrored(drawing):
    other = Drawing.__new__(Drawing)
    other.__dict__ = dict(drawing.__dict__, rows=[row[::-1] for row in drawing.rows])
    return other


def walking(d):
    faults = []
    ends = (0, 1), (d.width - 1, 1)
    chests = [(x, y) for x in range(d.width) for y in range(d.low, d.high + 1) if d.at(x, y) == "c"]
    for start, goal in (ends, ends[::-1]):
        reached = d.walk(start)
        if goal not in reached:
            faults.append(f"no walk from column {start[0]} to column {goal[0]}")
        for chest in chests:
            if chest not in reached:
                faults.append(f"no walk from column {start[0]} to the chest at {chest}")
            elif goal not in d.walk(chest):
                faults.append(f"no way on from the chest at {chest}")
    return faults


def check(d):
    faults = []
    if d.width != WIDTHS.get(d.name) or any(len(row) != d.width for row in d.rows):
        return ["the width is wrong"]
    surface = [max((y for y in range(d.low, d.high + 1) if d.at(x, y) in NATURAL), default=None) for x in range(d.width)]
    if surface != d.surface:
        faults.append("the surface line is not what the grid shows")
    level = int(d.options.get("level", 2))
    for x in [*range(level), *range(d.width - level, d.width)]:
        if d.options.get("ends") == "cleft":
            level_here = d.solid(x, 0) and not any(d.solid(x, y) for y in range(1, 7))
        else:
            level_here = surface[x] == 0 and not d.solid(x, 1) and not d.solid(x, 2)
        if not level_here:
            faults.append(f"column {x} is not level at an end")
    for x in range(d.width):
        for y in range(d.low, d.high + 1):
            if d.at(x, y) in "FBCPpcH" and not d.carries(x, y - 1):
                faults.append(f"{d.at(x, y)} at {(x, y)} stands on nothing")
    faults += walking(d) + [f"mirrored: {fault}" for fault in walking(mirrored(d))]
    for x in range(d.width):
        for y in range(d.low, d.high + 1):
            if d.at(x, y) != SAND:
                continue
            if not d.solid(x, y - 1):
                faults.append(f"sand over air at {(x, y)}")
            for side in (-1, 1):  # beside a covered Spot it would be the wall of a way
                if not d.solid(x + side, y) and any(d.solid(x + side, above) for above in range(y + 1, d.high + 1)):
                    faults.append(f"sand is the wall of a way at {(x, y)}")
    if "climb" in d.options:
        spots = [tuple(map(int, pair.split(","))) for pair in d.options["climb"].split(";")]
        for (ax, ay), (bx, by) in zip(spots, spots[1:]):
            if d.at(bx, by) != "o":
                faults.append(f"no hook at {(bx, by)}")
            if (ax - bx) ** 2 + (ay - by) ** 2 > 36:
                faults.append(f"more than 6 from {(ax, ay)} to {(bx, by)}")
        if spots[-1][1] <= max(y for y in surface):
            faults.append("the hooks do not reach the top")
    if "field" in d.options:
        a, b = map(int, d.options["field"].split(".."))
        if b - a + 1 != 40:
            faults.append("the Ringing field is not 40 wide")
        for x in range(a, b + 1):
            if surface[x] != 0 or any(d.at(x, y) not in ".!" for y in range(1, 17)):
                faults.append(f"the Ringing field's column {x} is not level with 16 of sky")
    if "sky" in d.options:
        columns, height = d.options["sky"].split(",")
        a, b = map(int, columns.split(".."))
        for x in range(a, b + 1):
            if any(d.at(x, y) not in ".!oPpH" for y in range(surface[x] + 1, int(height) + 1)):
                faults.append(f"column {x} has something in its sky")
    return faults


def drawings(text):
    pattern = r"```side (.+?)\r?\n(.*?)```\s*Surface, column 0 first: `([^`]*)`"
    return [Drawing(header, body.split(), [int(n) for n in line.split()])
            for header, body, line in re.findall(pattern, text, re.S)]


def write_code(found):
    lines = ["namespace Lantern.Rules", "{",
             "    // Written by `python tools/rules/side_drawings.py --code` from docs/sandbox/ticket-side-drawings.md, which says what",
             "    // each letter is. Change the sheet, never this file.", "    internal static class SideDrawings", "    {"]
    for d in found:
        lines += [f"        public static readonly SideDrawing {d.name.capitalize()} = new SideDrawing({d.low},"]
        lines += [f'            "{row}"' + (");" if i == len(d.rows) - 1 else ",") for i, row in enumerate(d.rows)] + [""]
    lines = lines[:-1] + ["    }", "}", ""]
    CODE.write_text("\n".join(lines), encoding="utf-8", newline="\n")


def main():
    found = drawings(SHEET.read_text(encoding="utf-8"))
    faults = [f"{d.name}: {fault}" for d in found for fault in check(d)]
    print("\n".join(faults[:40]))
    print(f"{len(found)} drawings, {len(faults)} faults")
    if "--code" in sys.argv and not faults:
        write_code(found)
    return 1 if faults or not found else 0


if __name__ == "__main__":
    sys.exit(main())
