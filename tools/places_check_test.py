#!/usr/bin/env python3
"""Proves that each check of places_check.py can fail."""
import sys

from places_check import SHEET, check, read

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
]

failed = [why for why, places in CASES if not any(why in f for f in check(places))]
if check(GOOD):
    failed.append("the sheet itself")
for why in failed:
    print("NOT caught:", why)
print(f"{len(CASES)} cases, {len(failed)} failed")
sys.exit(1 if failed else 0)
