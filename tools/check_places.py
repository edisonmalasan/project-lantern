#!/usr/bin/env python3
"""Checks docs/sandbox/maker/places.toml for the 3a/3A.2 World-maker planning pass (stdlib only)."""
import copy
import sys
import tomllib
from pathlib import Path

TOML_PATH = Path(__file__).resolve().parent.parent / "docs/sandbox/maker/places.toml"

KIND_TO_GROUP = {
    "road": "roads",
    "footprint": "footprints",
    "later_hall": "later_halls",
    "basin": "basins",
    "nook": "nooks",
    "wick": "wicks",
    "approach": "approaches",
}

VALID_SIDES = {"west", "east", "both", "top", "bottom", "surface", "sky", "none"}
FLIP_SIDE = {"west": "east", "east": "west"}


def load_places(path=TOML_PATH):
    data = tomllib.loads(path.read_text(encoding="utf-8"))
    return data["world"], data["place"]


def rect_gap(a, b):
    """Minimum Spot gap between two rectangles; negative means overlap."""
    return max(
        b["x"] - (a["x"] + a["width"]),
        a["x"] - (b["x"] + b["width"]),
        b["y"] - (a["y"] + a["height"]),
        a["y"] - (b["y"] + b["height"]),
    )


def touches_or_overlaps(a, b):
    """True if rectangles share at least one Spot or an orthogonal face (no corner-only touch)."""
    ax0, ay0, ax1, ay1 = a["x"], a["y"], a["x"] + a["width"] - 1, a["y"] + a["height"] - 1
    bx0, by0, bx1, by1 = b["x"], b["y"], b["x"] + b["width"] - 1, b["y"] + b["height"] - 1
    horiz_touch = (ax1 >= bx0 - 1 and bx1 >= ax0 - 1) and (ay1 >= by0 and by1 >= ay0)
    vert_touch = (ay1 >= by0 - 1 and by1 >= ay0 - 1) and (ax1 >= bx0 and bx1 >= ax0)
    return horiz_touch or vert_touch


def axis_spot_distance(a0, aw, b0, bw):
    if a0 + aw - 1 < b0:
        return b0 - (a0 + aw - 1)
    if b0 + bw - 1 < a0:
        return a0 - (b0 + bw - 1)
    return 0


def mirrored_world(world, places):
    wide = world["width"]
    out = []
    for p in places:
        q = dict(p)
        if q.get("mirrored", True):
            q["x"] = wide - q["x"] - q["width"]
            q["approach_side"] = FLIP_SIDE.get(q["approach_side"], q["approach_side"])
        out.append(q)
    return out


def check_all(world, places, label="west-first"):
    faults = []
    wide, high, edge = world["width"], world["height"], world["edge"]
    surface_y = world["surface_y"]
    later_gap = world["later_gap"]
    nook_clear = world["nook_kept_clearance"]

    by_name = {}
    for p in places:
        name = p.get("name", "")
        if not name:
            faults.append(f"{label}: place missing name")
            continue
        if name in by_name:
            faults.append(f"{label}: duplicate name '{name}'")
        by_name[name] = p

    # 1. Required fields, bounds, and valid values
    for p in places:
        n = p.get("name", "?")
        for key in ("kind", "slice", "x", "y", "width", "height", "approach_side", "mirrored", "never_overlap"):
            if key not in p:
                faults.append(f"{label}: {n} missing '{key}'")
        if p.get("width", 0) <= 0 or p.get("height", 0) <= 0:
            faults.append(f"{label}: {n} non-positive size")
        if p.get("approach_side") not in VALID_SIDES:
            faults.append(f"{label}: {n} invalid approach_side '{p.get('approach_side')}'")
        if not isinstance(p.get("mirrored"), bool):
            faults.append(f"{label}: {n} mirrored must be bool")
        if not p.get("slice"):
            faults.append(f"{label}: {n} empty slice")
        if (p["x"] < edge or p["y"] < edge
                or p["x"] + p["width"] > wide - edge
                or p["y"] + p["height"] > high - edge):
            faults.append(f"{label}: {n} outside the {wide}x{high} World (edge {edge})")

    # 2. Nesting (within)
    for p in places:
        parent_name = p.get("within")
        if not parent_name:
            continue
        parent = by_name.get(parent_name)
        if not parent:
            faults.append(f"{label}: {p['name']} missing parent '{parent_name}'")
            continue
        margin = 2 if p["kind"] == "later_hall" else 0
        if (p["x"] < parent["x"] + margin or p["y"] < parent["y"] + margin
                or p["x"] + p["width"] > parent["x"] + parent["width"] - margin
                or p["y"] + p["height"] > parent["y"] + parent["height"] - margin):
            faults.append(f"{label}: {p['name']} not wholly inside {parent_name}")

    # 3. Overlaps against never_overlap / allow_overlap
    for i, a in enumerate(places):
        a_group = KIND_TO_GROUP.get(a["kind"], a["kind"])
        a_never = set(a.get("never_overlap", []))
        a_allow = set(a.get("allow_overlap", []))
        for b in places[i + 1:]:
            b_group = KIND_TO_GROUP.get(b["kind"], b["kind"])
            b_never = set(b.get("never_overlap", []))
            b_allow = set(b.get("allow_overlap", []))
            allowed = (b["name"] in a_allow) or (a["name"] in b_allow)
            if allowed:
                continue
            forbidden = (b_group in a_never) or (a_group in b_never) or (a["kind"] == "approach" and b["kind"] == "approach")
            if forbidden and rect_gap(a, b) < 0:
                faults.append(f"{label}: {a['name']} overlaps {b['name']}")

    # 4. Unrelated later_hall boxes at least later_gap (8) apart, and 4 towers in 4 quarters
    later = [p for p in places if p["kind"] == "later_hall"]
    for i, a in enumerate(later):
        for b in later[i + 1:]:
            if a.get("within") == b["name"] or b.get("within") == a["name"]:
                continue
            if rect_gap(a, b) < later_gap:
                faults.append(f"{label}: later halls {a['name']} and {b['name']} closer than {later_gap}")
    towers = [p for p in later if p["name"].endswith("_tower")]
    quarters = sorted((p["x"] * 4 // wide, (p["x"] + p["width"] - 1) * 4 // wide) for p in towers)
    if quarters != [(q, q) for q in range(4)]:
        faults.append(f"{label}: towers not one in each quarter ({quarters})")

    # 5. Each approach connects its target place and reaches a road (or surface)
    roads = {p["name"] for p in places if p["kind"] == "road"}
    adj = {p["name"]: set() for p in places}
    for i, a in enumerate(places):
        for b in places[i + 1:]:
            if touches_or_overlaps(a, b):
                adj[a["name"]].add(b["name"])
                adj[b["name"]].add(a["name"])

    def reaches_road_or_surface(start_name):
        seen = {start_name}
        stack = [start_name]
        while stack:
            cur = stack.pop()
            node = by_name[cur]
            if cur in roads:
                return True
            if node.get("connects_to") == "surface" and node["y"] + node["height"] - 1 >= surface_y:
                return True
            for nxt in adj[cur]:
                if nxt not in seen:
                    seen.add(nxt)
                    stack.append(nxt)
        return False

    for p in places:
        if p["kind"] != "approach":
            continue
        target_name = p.get("for_place", "")
        target = by_name.get(target_name)
        if not target:
            faults.append(f"{label}: approach {p['name']} missing for_place '{target_name}'")
            continue
        if target_name not in adj[p["name"]] and not any(
                other.get("kind") == "approach"
                and other.get("for_place") == target_name
                and other["name"] in adj[p["name"]]
                for other in places):
            faults.append(f"{label}: approach {p['name']} disconnected from {target_name}")
        elif target_name in adj[p["name"]]:
            side = p["approach_side"]
            if side == "west" and p["x"] >= target["x"]:
                faults.append(f"{label}: approach {p['name']} not on west side of {target_name}")
            elif side == "east" and p["x"] + p["width"] <= target["x"] + target["width"]:
                faults.append(f"{label}: approach {p['name']} not on east side of {target_name}")
            elif side == "bottom" and p["y"] > target["y"] + 1:
                faults.append(f"{label}: approach {p['name']} not on bottom side of {target_name}")
        if not reaches_road_or_surface(p["name"]):
            faults.append(f"{label}: approach {p['name']} does not reach any road")

    # 6. Nooks: max(dx, dy) > 20 from every later_hall, and C59 pair distances (276 pairs)
    nooks = [p for p in places if p["kind"] == "nook"]
    for nk in nooks:
        for lh in later:
            dx = axis_spot_distance(nk["x"], nk["width"], lh["x"], lh["width"])
            dy = axis_spot_distance(nk["y"], nk["height"], lh["y"], lh["height"])
            if max(dx, dy) <= nook_clear:
                faults.append(f"{label}: nook {nk['name']} within {nook_clear} of {lh['name']} (max={max(dx, dy)})")

    flames = [p for p in nooks if p.get("find_group") == "flame"]
    rares = [p for p in places if p.get("find_group") == "rare" or p["kind"] == "wick"]
    for i, a in enumerate(flames):
        for b in flames[i + 1:]:
            if abs(a["x"] - b["x"]) < 150 and abs(a["y"] - b["y"]) < 80:
                faults.append(f"{label}: flames {a['name']} and {b['name']} too close for C59")
    for i, a in enumerate(rares):
        for b in rares[i + 1:]:
            if abs(a["x"] - b["x"]) < 150 and abs(a["y"] - b["y"]) < 60:
                faults.append(f"{label}: rares/wicks {a['name']} and {b['name']} too close for C59")
    for a in flames:
        for b in rares:
            if abs(a["x"] - b["x"]) < 60 and abs(a["y"] - b["y"]) < 40:
                faults.append(f"{label}: flame {a['name']} and rare/wick {b['name']} too close for C59")

    return faults


def check_both_mirrors(world, places):
    return check_all(world, places, "west-first") + check_all(world, mirrored_world(world, places), "mirrored")


def run_broken_copy_tests(world, good_places):
    def mutate(name, **changes):
        out = copy.deepcopy(good_places)
        for p in out:
            if p["name"] == name:
                p.update(changes)
        return out

    cases = [
        ("outside the 2000x600", mutate("long_shore_sea", x=0)),
        ("outside the 2000x600", mutate("great_clock", y=580)),
        ("overlaps", mutate("ice_hall", x=535, y=150)),
        ("overlaps", mutate("fairground", x=1300)),
        ("not wholly inside", mutate("reading_room", x=160)),
        ("closer than 8", mutate("exchange", x=240)),
        ("not one in each quarter", mutate("half_tower", x=300)),
        ("does not reach any road", mutate("basin_1_shaft", y=25, height=12)),
        ("disconnected", mutate("glass_hall_approach", x=1500)),
        ("within 20", mutate("rare_2", x=1530, y=380)),
        ("too close for C59", mutate("rare_3", x=460)),
        ("mirrored: wheelhouse overlaps sunk_ballroom", mutate("sunk_ballroom", mirrored=False)),
        ("not on east side", mutate("glass_hall_approach", approach_side="east")),
        ("duplicate name", copy.deepcopy(good_places) + [copy.deepcopy(good_places[0])]),
    ]

    failed = []
    if check_both_mirrors(world, good_places):
        failed.append("good places.toml itself failed")
    for expected, broken in cases:
        faults = check_both_mirrors(world, broken)
        if not any(expected in f for f in faults):
            failed.append(f"missed '{expected}' (got: {faults[:3]})")
    for msg in failed:
        print("NOT CAUGHT:", msg)
    print(f"Broken-copy suite: {len(cases)} cases, {len(failed)} failed")
    return 1 if failed else 0


def main():
    world, places = load_places()
    if "--test" in sys.argv:
        return run_broken_copy_tests(world, places)
    faults = check_both_mirrors(world, places)
    for f in faults:
        print(f)
    print(f"{len(places)} places checked (both mirrors), {len(faults)} faults")
    return 1 if faults or not places else 0


if __name__ == "__main__":
    sys.exit(main())
