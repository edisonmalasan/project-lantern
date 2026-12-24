"""Checks docs/sandbox/screens-two.md: no button does two things at once, no two places on the display
overlap, and every sketch fits its screen.

  python tools/screens_check.py
"""
import itertools
import pathlib
import re
import sys

SHEET = pathlib.Path(__file__).resolve().parent.parent / "docs/sandbox/screens-two.md"
SITUATIONS = set("WTBLVGCNSMOX")
GESTURES = ("tap", "hold", "twice", "let go")
HELD_NAMES = {"Ctrl": "Left Ctrl", "Shift": "Left Shift", "Alt": "Left Alt"}
HELD = {"Left Ctrl", "Left Shift", "Left Alt", "F", "Y"}  # held down while another button is pressed
HALF_WIDE, HALF_ROWS, FULL_WIDE = 64, 28, 82  # letters of 27 on a screen 960 or 1920 wide
SCREEN = (1920, 1080)


def between(text, name):
    """The rows of the table between <!-- name --> and <!-- /name -->, without its two head lines."""
    found = re.search(rf"<!-- {name} -->\n(.*?)<!-- /{name} -->", text, re.S)
    if not found:
        return []
    return [[cell.strip() for cell in line.strip("|").split("|")] for line in found[1].splitlines()[2:]]


def buttons(cell):
    """'tap Z, Ring+hold RB' becomes [('Z', 'tap'), ('Ring+RB', 'hold')]. A '-' cell gives none."""
    if cell.startswith("-"):
        return []
    result = []
    for part in (part.strip() for part in cell.split(",")):
        gesture = next((g for g in GESTURES if re.search(rf"(^|[ +]){g} ", part)), "press")
        key = part if gesture == "press" else re.sub(rf"(^|[ +]){gesture} ", r"\1", part, count=1)
        if key == "1 to 8":
            result += [(str(number), gesture) for number in range(1, 9)]
        elif key == "DP":  # the whole D-pad
            result += [(f"DP {way}", gesture) for way in ("left", "right", "up", "down")]
        else:
            result.append((key, gesture))
    return result


def may_share(first, second):
    """Tap and hold of one key can be told apart. 'twice' and 'let go' are moments of their own."""
    return first != second and ({first, second} == {"tap", "hold"} or {"twice", "let go"} & {first, second})


def key_faults(rows):
    faults, uses = [], {}
    for what, keyboard, controller, where, _step in rows:
        unknown = set(where.split()) - SITUATIONS
        if unknown or not where:
            faults.append(f"'{what}': unknown situation {sorted(unknown)}")
        for device, cell in (("keyboard", keyboard), ("controller", controller)):
            if not cell or cell == "-":
                faults.append(f"'{what}': no way with the {device}, and no reason")
            for key, gesture in buttons(cell):
                for place in where.split():
                    uses.setdefault((device, place, key), []).append((gesture, what))
        if keyboard.startswith("-") and controller.startswith("-"):
            faults.append(f"'{what}': no button at all")
    for (device, place, key), jobs in uses.items():
        for (first, one), (second, other) in itertools.combinations(jobs, 2):
            if not may_share(first, second):
                faults.append(f"{device}, {place}: {key} is '{one}' and '{other}'")
    for (device, place, key), jobs in uses.items():
        ring_here = any(d == device and p == place and k.startswith("Ring+") for d, p, k in uses)
        if key == "LB" and ring_here and any(gesture != "tap" for gesture, _ in jobs):
            faults.append(f"{device}, {place}: LB opens the ring here, so '{jobs[0][1]}' may only be a tap")
        for held in (HELD_NAMES.get(part, part) for part in key.split("+")[:-1]):
            if held in HELD and any(gesture == "press" for gesture, _ in uses.get((device, place, held), [])):
                faults.append(f"{device}, {place}: '{jobs[0][1]}' holds {held}, which already does something by itself")
    return faults, len(uses)


def place_faults(rows):
    faults, places = [], [(row[0], *map(int, row[1:5])) for row in rows]
    for name, left, top, right, bottom in places:
        if not (0 <= left < right <= SCREEN[0] and 0 <= top < bottom <= SCREEN[1]):
            faults.append(f"'{name}' is not on the screen")
    for one, other in itertools.combinations(places, 2):
        if one[1] < other[3] and other[1] < one[3] and one[2] < other[4] and other[2] < one[4]:
            faults.append(f"'{one[0]}' and '{other[0]}' overlap")
    return faults


def sketch_faults(text):
    faults = []
    sketches = re.findall(r"^```\n(.*?)^```", text, re.S | re.M)
    for sketch in sketches:
        lines = sketch.splitlines()
        name, wide = lines[min(1, len(lines) - 1)].strip("|+ "), max(map(len, lines))
        framed = {len(line) for line in lines if line.startswith(("|", "+"))}
        if len(framed) > 1:
            faults.append(f"sketch '{name}': its right edge is not straight")
        if wide > FULL_WIDE:
            faults.append(f"sketch '{name}': {wide} letters wide, room for {FULL_WIDE}")
        if framed == {HALF_WIDE} and len(lines) > HALF_ROWS:
            faults.append(f"sketch '{name}': {len(lines)} rows, room for {HALF_ROWS}")
        if framed and max(framed) not in (HALF_WIDE, FULL_WIDE):
            faults.append(f"sketch '{name}': {max(framed)} wide, but a screen is {HALF_WIDE} or {FULL_WIDE}")
    return faults, len(sketches)


def check(text):
    keys, places = between(text, "keys"), between(text, "places")
    faults = [] if keys and places else ["a table is missing"]
    key, count = key_faults(keys)
    sketch, sketches = sketch_faults(text)
    summary = f"{len(keys)} jobs, {count} buttons in {len(SITUATIONS)} situations, {len(places)} places, {sketches} sketches"
    return faults + key + place_faults(places) + sketch, summary


if __name__ == "__main__":
    found, numbers = check(SHEET.read_text(encoding="utf-8"))
    print(*found, sep="\n", end="\n" if found else "")
    print(f"{numbers}: {len(found)} faults")
    sys.exit(1 if found else 0)
