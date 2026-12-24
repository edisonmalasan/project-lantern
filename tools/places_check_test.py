#!/usr/bin/env python3
"""Proves that each check of places_check.py can fail."""
import sys

from places_check import SEEDS, SHEET, check, check_seeds, read, read_seeds, under_sunk_streets

GOOD = read(SHEET.read_text(encoding="utf-8"))


def broken(name, **change):
    return [dict(p, **change) if p["name"] == name else p for p in GOOD]


CASES = [
    ("outside the World", broken("Shore", x=0)),
    ("not in its layer", broken("Belfry", y=470, layer="Under")),
    ("outer size", broken("Belfry", w=33)),
    ("not wholly within", broken("Sun room", x=1600)),
    ("apart", broken("Crooked house", x=1080)),
    ("one in each quarter", broken("Half tower", x=300)),
    ("one name", GOOD + [dict(GOOD[0])]),
    ("no place under", [p for p in GOOD if p["boss"] != "Dab"]),
]

RECTS = read_seeds(SEEDS.read_text(encoding="utf-8"))


def seed(name, **change):
    return [dict(r, **change) if r["name"] == name else r for r in RECTS]


SEED_CASES = [
    ("outside the World", seed("Home 1", x=0)),
    ("not inside", seed("Low roof", x=1100)),
    ("too close", seed("Party Street", x=920)),
    ("overlap", seed("Home 2", x=900, y=449)),
    ("not 4", [r for r in RECTS if r["name"] != "Home 3"]),
    ("nearer than", seed("Home 2", x=700)),
]

failed = [why for why, rects in SEED_CASES if not any(why in f for f in check_seeds(rects, GOOD))]
if check_seeds(RECTS, GOOD):
    failed.append("the seeds' sheet")
failed += [why for why, places in CASES if not any(why in f for f in check(places))]
if check(GOOD) or under_sunk_streets(GOOD):
    failed.append("the sheet itself")
if not under_sunk_streets(broken("Ice hollow", x=1500)):
    failed.append("not under the Sunk Streets")
for why in failed:
    print("NOT caught:", why)
print(f"{len(CASES) + len(SEED_CASES) + 1} cases, {len(failed)} failed")
sys.exit(1 if failed else 0)
