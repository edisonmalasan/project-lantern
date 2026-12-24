#!/usr/bin/env python3
"""Checks the boss rooms of docs/sandbox/boss-rooms.md: things inside the room, no hook in a wall, and, where
the answer is to hang, a hook near enough to every place on the floor. It cannot judge the attacks themselves."""
import json
import math
import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
SHEET = ROOT / "docs/sandbox/boss-rooms.md"
FARTHEST = 10          # Blocks from a floor place to a hook (bosses sheet, section 11)
THREAD, PULL = 6, 18   # how far the thread reaches, and how fast the Reel flies
RUN, JUMP_TIME, JUMP = 9, 0.36, 3.5
BODY = 0.4             # the middle of a standing player above the floor
MARKS = {"hook": "o", "platform": "-", "solid": "=", "prop": "c"}


def span(text):
    a, _, b = text.partition("–")
    return int(a), int(b or a)


def read(text):
    rooms = []
    for part in re.split(r"^### ", text, flags=re.M)[1:]:
        name = part.splitlines()[0].strip()
        size = re.search(r"\*\*Inside:\*\* (?:(\d+) × (\d+)|none)", part)
        if not size:
            continue
        hang = re.search(r"\*\*Hang:\*\* yes, in ([\d.]+) s(, without the Reel)?", part)
        things = []
        for line in part.splitlines():
            cells = [c.strip() for c in line.strip().strip("|").split("|")]
            if len(cells) >= 3 and cells[0].lower() in MARKS:
                things.append((cells[0].lower(), span(cells[1]), span(cells[2])))
        drawn = re.search(r"^```room\n(.*?)\n```", part, flags=re.M | re.S)
        rooms.append(dict(name=name, w=int(size[1] or 0), h=int(size[2] or 0), things=things,
                          seconds=float(hang[1]) if hang else None, reel=bool(hang) and not hang[2],
                          sketch=drawn[1].splitlines() if drawn else None))
    return rooms


def cells(thing):
    _, (c0, c1), (r0, r1) = thing
    return {(c, r) for c in range(c0, c1 + 1) for r in range(r0, r1 + 1)}


def sketch(room):
    """The room as text, the highest row first."""
    rows = [["."] * room["w"] for _ in range(room["h"])]
    for thing in room["things"]:
        for c, r in cells(thing):
            if 0 <= c < room["w"] and 0 <= r < room["h"]:
                rows[r][c] = MARKS[thing[0]]
    return ["".join(row) for row in reversed(rows)]


def time_to_hang(x, hook, reel):
    """Seconds from standing at x until the thread holds the hook, running towards it and jumping if need be."""
    hx, hy = hook
    dx, dy = abs(hx - x), hy - BODY
    if math.hypot(dx, dy) <= THREAD:
        return math.hypot(dx, dy) / PULL if reel else 0.0
    above_jump = max(0.0, dy - JUMP)
    if above_jump > THREAD:
        return math.inf
    reach = math.sqrt(THREAD ** 2 - above_jump ** 2)
    return max(0.0, dx - reach) / RUN + JUMP_TIME + (THREAD / PULL if reel else 0.0)


def check_room(room):
    faults = []
    name, w, h = room["name"], room["w"], room["h"]
    for thing in room["things"]:
        if any(not (0 <= c < w and 0 <= r < h) for c, r in cells(thing)):
            faults.append(f"{name}: a {thing[0]} is outside the room")
    walls = set().union(*[cells(t) for t in room["things"] if t[0] in ("solid", "platform")] or [set()])
    hooks = [t for t in room["things"] if t[0] == "hook"]
    if any(cells(t) & walls for t in hooks):
        faults.append(f"{name}: a hook is in a wall or platform")
    if room["sketch"] is not None and room["sketch"] != sketch(room):
        faults.append(f"{name}: the sketch is not what the table says")
    if room["seconds"] is None:
        return faults
    places = [(c, c + 0.5) for c in range(w)
              if not any(t[0] == "solid" and (c, 0) in cells(t) for t in room["things"])]
    spots = [(t[1][0] + 0.5, t[2][0] + 0.5) for t in hooks]
    far, slow = [], []
    for column, x in places:
        if not any(math.hypot(hx - x, hy - BODY) <= FARTHEST for hx, hy in spots):
            far.append(column)
        elif min(time_to_hang(x, spot, room["reel"]) for spot in spots) > room["seconds"]:
            slow.append(column)
    if far:
        faults.append(f"{name}: no hook within {FARTHEST} of the floor at column {far[0]} ({len(far)} columns)")
    if slow:
        faults.append(f"{name}: not hanging in {room['seconds']} s from column {slow[0]} ({len(slow)} columns)")
    return faults


def check(rooms, names):
    faults = [f for room in rooms for f in check_room(room)]
    found = [r["name"] for r in rooms]
    faults += [f"{n}: no room in the sheet" for n in names if n not in found]
    faults += [f"{n}: not a boss of balance.json" for n in found if n not in names]
    return faults


def main():
    rooms = read(SHEET.read_text(encoding="utf-8"))
    names = [b["name"] for b in json.loads((ROOT / "tools/balance.json").read_text(encoding="utf-8"))["bosses"]]
    faults = check(rooms, names)
    for f in faults:
        print(f)
    hanging = sum(r["seconds"] is not None for r in rooms)
    print(f"{len(rooms)} rooms, {hanging} where you hang, {len(faults)} faults")
    return 1 if faults else 0


if __name__ == "__main__":
    sys.exit(main())
