#!/usr/bin/env python3
"""Checks the reserved rectangles of docs/sandbox/places-two.md and the seeds' of docs/sandbox/seeds.md."""
import sys
from pathlib import Path

SHEET = Path(__file__).resolve().parent.parent / "docs/sandbox/places-two.md"
SEEDS = SHEET.with_name("seeds.md")
WIDE, HIGH, GAP, SHELL = 2000, 600, 8, 2
HOMES, HOMES_APART = 4, 360
SUNK = (1240, 1359)
LAYERS = {"Low Fires": (0, 99), "Deep": (100, 279), "Under": (280, 419),
          "Roofline": (420, 499), "High Spray": (500, 599)}


def read(text):
    places = []
    section = text.split("### The reserved rectangles")[1].split("**Check:**")[0]
    for line in section.splitlines():
        cells = [c.strip() for c in line.strip().strip("|").split("|")]
        if len(cells) != 11 or not cells[2].isdigit():
            continue
        name, boss, x, y, w, h, layer, within, inside, floor, _ = cells
        places.append(dict(name=name, boss=boss, x=int(x), y=int(y), w=int(w), h=int(h),
                           layer=layer, within=within, inside=inside, floor=int(floor)))
    return places


def apart(a, b):
    """Empty Spots between two rectangles along the better axis; negative if they overlap."""
    return max(b["x"] - (a["x"] + a["w"]), a["x"] - (b["x"] + b["w"]),
               b["y"] - (a["y"] + a["h"]), a["y"] - (b["y"] + b["h"]))


def check(places):
    faults = []
    by_name = {p["name"]: p for p in places}
    if len(by_name) != len(places):
        faults.append("two places have one name")
    for p in places:
        n = p["name"]
        if p["x"] < SHELL or p["y"] < SHELL or p["x"] + p["w"] > WIDE - SHELL or p["y"] + p["h"] > HIGH - SHELL:
            faults.append(f"{n}: outside the World")
        low, _, high = p["layer"].partition(" to ")
        if p["y"] < LAYERS[low][0] or p["y"] + p["h"] - 1 > LAYERS[high or low][1]:
            faults.append(f"{n}: not in its layer")
        if p["inside"] != "shell":
            size = p["inside"].split()[0]
            w, h = (int(v) for v in size.split("×"))
            shell = 0 if p["inside"].endswith("open") else 2 * SHELL
            if (p["w"], p["h"]) != (w + shell, h + shell + p["floor"]):
                faults.append(f"{n}: outer size does not follow from inside and floor")
        if p["within"] != "–":
            o = by_name[p["within"]]
            if not (p["x"] >= o["x"] + SHELL and p["y"] >= o["y"] + SHELL
                    and p["x"] + p["w"] <= o["x"] + o["w"] - SHELL
                    and p["y"] + p["h"] <= o["y"] + o["h"] - SHELL):
                faults.append(f"{n}: not wholly within {o['name']}")
    for i, a in enumerate(places):
        for b in places[i + 1:]:
            if a["within"] == b["name"] or b["within"] == a["name"]:
                continue
            if apart(a, b) < GAP:
                faults.append(f"{a['name']} and {b['name']}: less than {GAP} apart")
    quarters = sorted((p["x"] * 4 // WIDE, (p["x"] + p["w"] - 1) * 4 // WIDE)
                      for p in places if p["name"].endswith("tower"))
    if quarters != [(q, q) for q in range(4)]:
        faults.append("towers: not one in each quarter")
    dab = [p for p in places if p["boss"] == "Dab"]
    if not dab or dab[0]["layer"] != "Under":
        faults.append("Dab: no place under the streets")
    return faults


def under_sunk_streets(places):
    """Only the sheet as written: a mirrored World moves the Sunk Streets with it."""
    return [f"{p['name']}: not under the Sunk Streets" for p in places
            if p["boss"] == "Dab" and not (p["x"] >= SUNK[0] and p["x"] + p["w"] - 1 <= SUNK[1])]


def read_seeds(text):
    rects = []
    for line in text.splitlines():
        cells = [c.strip() for c in line.strip().strip("|").split("|")]
        if len(cells) != 8 or not cells[2].isdigit():
            continue
        seed, name, x, y, w, h, kind, within = cells
        rects.append(dict(seed=seed, name=name, x=int(x), y=int(y), w=int(w), h=int(h),
                          kind=kind, within=within))
    return rects


def inside(a, b):
    return (a["x"] >= b["x"] and a["y"] >= b["y"]
            and a["x"] + a["w"] <= b["x"] + b["w"] and a["y"] + a["h"] <= b["y"] + b["h"])


def check_seeds(rects, places):
    faults = []
    by_name = {r["name"]: r for r in rects}
    for r in rects:
        n = r["name"]
        if r["x"] < SHELL or r["y"] < SHELL or r["x"] + r["w"] > WIDE - SHELL or r["y"] + r["h"] > HIGH - SHELL:
            faults.append(f"{n}: outside the World")
        if r["within"] != "–" and not inside(r, by_name[r["within"]]):
            faults.append(f"{n}: not inside {r['within']}")
        need = GAP if r["kind"] == "place" else 0
        for p in places:
            if apart(r, p) < need:
                faults.append(f"{n} and {p['name']}: too close")
    for i, a in enumerate(rects):
        for b in rects[i + 1:]:
            if a["within"] != b["name"] and b["within"] != a["name"] and apart(a, b) < 0:
                faults.append(f"{a['name']} and {b['name']}: overlap")
    homes = sorted(r["x"] + r["w"] // 2 for r in rects if r["seed"] == "Far Homes")
    if len(homes) != HOMES:
        faults.append(f"homes: not {HOMES}")
    if any(b - a < HOMES_APART for a, b in zip(homes, homes[1:])):
        faults.append(f"homes: nearer than {HOMES_APART}")
    return faults


def mirrored(places):
    return [dict(p, x=WIDE - p["x"] - p["w"]) for p in places]


def main():
    places = read(SHEET.read_text(encoding="utf-8"))
    faults = check(places) + under_sunk_streets(places) + [f"mirrored: {f}" for f in check(mirrored(places))]
    rects = read_seeds(SEEDS.read_text(encoding="utf-8"))
    faults += check_seeds(rects, places)
    faults += [f"mirrored: {f}" for f in check_seeds(mirrored(rects), mirrored(places))]
    for f in faults:
        print(f)
    print(f"{len(places)} places, {len(rects)} of seeds, {len(faults)} faults")
    return 1 if faults or not places else 0


if __name__ == "__main__":
    sys.exit(main())
