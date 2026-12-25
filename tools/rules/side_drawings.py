#!/usr/bin/env python3
"""Checks the drawings of docs/sandbox/ticket-side-drawings.md, ticket-chamber-kinds.md and ticket-great-places.md. No Unity.

A drawing is a ```side name=... width=... low=... fence. Rows are counted from 190; `low` is the last row drawn,
and everything below it is ground. Options:
  field=a..b          the Ringing Wood's ground: level, 16 of sky, no hook
  climb=x,y;x,y;...   the first is a standing Spot, the rest hooks, each at most 6 from the one before
  level=n             begins and ends with n level columns (2 if not said)
  ends=cleft          the end columns are level underfoot and free in rows 1 to 6, with a cliff over them
  sky=a..b,h          columns a..b are level or lower, and nothing but pictures and hooks up to row h

With --code it writes them into the World maker too: SideDrawings.cs, and the great places that it stamps as drawn into
PlaceDrawings.cs. Tests hold those files to the sheets.
"""
import pathlib, re, sys

SHEET = pathlib.Path(__file__).resolve().parents[2] / "docs/sandbox/ticket-side-drawings.md"
CHAMBERS = SHEET.with_name("ticket-chamber-kinds.md")
PLACES = SHEET.with_name("ticket-great-places.md")
CODE = SHEET.parents[2] / "game/Assets/Lantern/Rules/Making/SideDrawings.cs"
PLACE_CODE = CODE.with_name("PlaceDrawings.cs")
# The ways of an example, which a World has elsewhere or not at all: columns and rows from and to. The code gets what is beside.
EXAMPLES = {"lode": [(12, 15, 1, 17)], "mine": [(19, 22, 1, 10)], "cave": [(19, 22, 1, 56), (0, 7, 41, 41), (82, 89, 37, 37)]}
SOLID = set("nzIjaAuUEwt#brv")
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

    def walk(self, start, across=1):
        """Every Spot a walker without the thread stands on: at most `across` columns over, at most 3 up, any way down."""
        seen, todo = {start}, [start]
        while todo:
            x, y = todo.pop()
            for up in range(4):
                if self.solid(x, y + up) or self.solid(x, y + up + 1):
                    break
                for side in (-1, 0, 1):
                    for far in range(1, across + 1 if side else 2):
                        to = x + side * far
                        if not 0 <= to < self.width or self.solid(to, y + up) or self.solid(to, y + up + 1):
                            break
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
            if d.at(x, y) in "FCPpcH" and not d.carries(x, y - 1):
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


def check_chamber(d):
    width, height = int(d.options["w"]), int(d.options["h"])
    if d.width != width or any(len(row) != width for row in d.rows) or d.high != height + 2:
        return ["the size is wrong"]
    if not (20 <= width <= 40 and 8 <= height <= 14):
        return ["no chamber has this size"]
    faults = []
    middle = range(width // 2 - 1, width // 2 + 3)
    for x in range(width):
        for y in range(1, height + 1):
            if d.solid(x, y) and (x in middle or (y <= 3 and not 2 <= x < width - 2)):
                faults.append(f"something solid in the way in at {(x, y)}")
        if not (d.solid(x, height + 1) and d.solid(x, height + 2)):
            faults.append(f"no ceiling over column {x}")
        for y in range(d.low, height + 1):
            what = d.at(x, y)
            if what == "a" and (y > 0 or not d.solid(x, y - 1)):
                faults.append(f"sand over air or in a way at {(x, y)}")
            if what == "r" and (not d.solid(x, y - 1) or x in middle or not 2 <= x < width - 2):
                faults.append(f"rubble over air or at a way at {(x, y)}")
            if what in "pH" and not d.carries(x, y - 1):
                faults.append(f"{what} at {(x, y)} stands on nothing")
            if what == "M" and (x not in (0, width - 1) or y < 4):
                faults.append(f"a pipe mouth away from a side wall at {(x, y)}")
    left, right = (0, 1), (width - 1, 1)
    for start, goal in ((left, right), (right, left)):
        reached = d.walk(start, 4)
        if goal not in reached:
            faults.append(f"no walk from column {start[0]} to column {goal[0]}")
    reached = d.walk(left, 4)
    for y in (3, 6, 9):
        runs = re.finditer("-+", "".join(d.at(x, y) if d.at(x, y) != "o" else "." for x in range(width)))
        for run in runs:
            spots = [(x, y + 1) for x in range(*run.span()) if (x, y + 1) in reached]
            if not spots:
                faults.append(f"the ledge at {(run.start(), y)} cannot be reached")
            elif left not in d.walk(spots[0], 4):
                faults.append(f"no way back from the ledge at {(run.start(), y)}")
    if d.options.get("road") == "yes":
        if not all(d.solid(x, 0) for x in range(width)):
            faults.append("the road's floor has a gap")
        if not any(all(d.at(x + i, y) in ".!" for i in range(6) for y in range(1, 9))
                   and not set(range(x, x + 6)) & set(middle) for x in range(width - 5)):
            faults.append("no free place of 6 by 8 for the road")
    if d.options.get("mirrored") == "yes":
        pair = middle[0] + middle[-1]  # the column of a Spot and of its mirror add up to this
        if any(d.at(x, y) != d.at(pair - x, y)
               for x in range(middle[0]) if pair - x < width for y in range(1, height + 1)):
            faults.append("the two sides are not mirrored")
    return faults


def chambers(text):
    found = re.findall(r"```chamber (.+?)\r?\n(.*?)```", text, re.S)
    return [Drawing(header + f" width={dict(word.split('=') for word in header.split())['w']}", body.split(), [])
            for header, body in found]


def check_place(d):
    """A great place: every way in reaches every other and every chest, and back."""
    if any(len(row) != d.width for row in d.rows):
        return ["the width is wrong"]
    faults = []
    ins = [tuple(map(int, pair.split(","))) for pair in d.options["doors"].split(";")]
    cells = [(x, y) for x in range(d.width) for y in range(d.low, d.high + 1)]
    goals = ins + [(x, y) for x, y in cells if d.at(x, y) == "c"]
    goals += [tuple(map(int, pair.split(","))) for pair in d.options.get("goals", "").split(";") if pair]
    for start in ins:
        reached = d.walk(start, 4)
        for goal in goals:
            if goal not in reached:
                faults.append(f"no walk from {start} to {goal}")
            elif start not in d.walk(goal, 4):
                faults.append(f"no way back from {goal} to {start}")
    for x, y in cells:
        if d.at(x, y) in "ar" and not d.solid(x, y - 1):
            faults.append(f"loose ground over air at {(x, y)}")
        if d.at(x, y) in "cpH" and not d.carries(x, y - 1):
            faults.append(f"{d.at(x, y)} at {(x, y)} stands on nothing")
    return faults


def places(text):
    found = re.findall(r"```place (.+?)\r?\n(.*?)```", text, re.S)
    return [Drawing(header + f" width={dict(word.split('=') for word in header.split())['w']}", body.split(), [])
            for header, body in found]


def without_ways(d):
    """What the code is given of a great place."""
    rows = [list(row) for row in d.rows]
    for left, right, low, high in EXAMPLES.get(d.name, []):
        for y in range(low, high + 1):
            row = rows[d.high - y]
            beside = row[left - 1 if left else right + 1]
            row[left:right + 1] = [beside if cell == "-" or beside in SOLID else cell for cell in row[left:right + 1]]
    if d.name == "lode":  # the rock over its frame
        rows = rows[1:]
    other = Drawing.__new__(Drawing)
    other.__dict__ = dict(d.__dict__, rows=["".join(row) for row in rows])
    return other


def drawings(text):
    pattern = r"```side (.+?)\r?\n(.*?)```\s*Surface, column 0 first: `([^`]*)`"
    return [Drawing(header, body.split(), [int(n) for n in line.split()])
            for header, body, line in re.findall(pattern, text, re.S)]


def write_code(found, path, sheet):
    lines = ["namespace Lantern.Rules", "{",
             f"    // Written by `python tools/rules/side_drawings.py --code` from docs/sandbox/{sheet.name}, which says what",
             "    // each letter is. Change the sheet, never this file.", f"    internal static class {path.stem}", "    {"]
    for d in found:
        lines += [f"        public static readonly SideDrawing {d.name.capitalize()} = new SideDrawing({d.low},"]
        lines += [f'            "{row}"' + (");" if i == len(d.rows) - 1 else ",") for i, row in enumerate(d.rows)] + [""]
    lines = lines[:-1] + ["    }", "}", ""]
    path.write_text("\n".join(lines), encoding="utf-8", newline="\n")


def main():
    found = drawings(SHEET.read_text(encoding="utf-8"))
    faults = [f"{d.name}: {fault}" for d in found for fault in check(d)]
    rooms = chambers(CHAMBERS.read_text(encoding="utf-8"))
    faults += [f"{d.name} {d.options['w']}x{d.options['h']}: {fault}" for d in rooms for fault in check_chamber(d)]
    great = places(PLACES.read_text(encoding="utf-8"))
    faults += [f"{d.name}: {fault}" for d in great for fault in check_place(d)]
    print("\n".join(faults[:40]))
    print(f"{len(found)} drawings, {len(rooms)} chambers, {len(great)} great places, {len(faults)} faults")
    if "--code" in sys.argv and not faults:
        write_code(found, CODE, SHEET)
        write_code([without_ways(d) for d in great], PLACE_CODE, PLACES)
    return 1 if faults or not found or not rooms else 0


if __name__ == "__main__":
    sys.exit(main())
