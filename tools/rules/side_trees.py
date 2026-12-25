#!/usr/bin/env python3
"""How many trees and herbs fit on the drawn side lands, in the worst World a seed can make. No Unity.

It lays the pieces of docs/sandbox/ticket-side-drawings.md in every order, turned or not, with every form of the
stretch and every pair of ways down, and fills what the sheet's rule allows from left to right (which is the most
that fits). Columns are those of a land in the west: 2 to 207, the Meadow to the right.
"""
import itertools, sys

sys.dont_write_bytecode = True
import side_drawings as side

FIRST, LEVEL_FROM, END = 14, 200, 208
NEARER = 105  # from this column on, the half nearer to the Meadow
FORMS = ["field", "drifts", "crevasse", "ruin", "hare"]
NO_TREES = {"run", "sandglass"}  # two boss grounds; the Ringing field, inside the fall, is the third


def pieces():
    text = side.SHEET.read_text(encoding="utf-8")
    return {d.name: d for d in side.drawings(text)}


def columns(drawing, turned, swapped):
    """Each column of a piece as (cells by row, may anything grow here)."""
    order = list(range(drawing.width))
    if drawing.name == "fall":  # the field stays in one piece; the seed swaps it with the fall, unturned
        order = order[24:] + order[:24] if swapped else order
    elif turned:
        order = order[::-1]
    return [({y: drawing.at(x, y) for y in range(drawing.low, drawing.high + 1)},
             drawing.name not in NO_TREES and not (drawing.name == "fall" and 24 <= x <= 63)) for x in order]


def prepared(drawing, turned, swapped, grounds, tall, cactus, memo={}):
    """For each column of a piece: its surface, whether a tree may stand there, a herb, and whether one is drawn."""
    key = drawing.name, turned, swapped, grounds, tall, cactus
    if key not in memo:
        laid = columns(drawing, turned, swapped)
        hooks = [(x, y) for x, (cells, _) in enumerate(laid) for y, what in cells.items() if what == "o"]
        found = []
        for x, (cells, may_tree) in enumerate(laid):
            top = max(y for y, what in cells.items() if what in side.NATURAL)
            good = cells[top] in grounds
            free = lambda high: all(cells.get(top + up, ".") == "." for up in range(1, high + 1))
            pricked = cactus and any((x - hx) ** 2 + (top + up - hy) ** 2 <= 9 for hx, hy in hooks for up in (1, 2, 3))
            drawn = ("C" if cactus else "F") in cells.values()
            on_a_cliff = drawing.name == "run" and top > 0  # nobody gets up there
            found.append((top, may_tree and good and free(tall) and not pricked, good and free(1) and not on_a_cliff, drawn))
        memo[key] = found
    return memo[key]


def ways_down(order):
    """Every allowed pair of ways down, as the set of columns they take."""
    joints, at = [], FIRST
    for left, right in zip(order, order[1:]):
        at += left.width
        if left.name == "run":
            joints.append(range(at, at + 4))
        elif right.name == "run":
            joints.append(range(at - 4, at))
        else:
            joints.append(range(at - 2, at + 2))
    return [frozenset(a) | frozenset(b) for a, b in itertools.combinations(joints, 2) if b.start - a.start >= 60]


def fill(candidates, apart, already=()):
    chosen = []
    for x in candidates:
        if all(abs(x - other) >= apart for other in already) and (not chosen or x - chosen[-1] >= apart):
            chosen.append(x)
    return chosen


def count(laid, taken):
    """The most trees, and the most herbs in the nearer and in the farther half."""
    stay = [x for x, column in enumerate(laid, FIRST) if column[3] and x not in taken]
    level = lambda i: all(not 0 <= n < len(laid) or laid[n][0] == laid[i][0] for n in (i - 1, i + 1))
    trees = len(stay) + len(fill([FIRST + i for i, c in enumerate(laid) if c[1] and FIRST + i not in taken and level(i)],
                                 5, stay))
    herbs = fill([x for x, c in enumerate(laid, FIRST) if c[2] and x not in taken], 4)
    near = sum(x >= NEARER for x in herbs)
    return trees, len(herbs), near, len(herbs) - near


def worst(orders, grounds, tall, cactus):
    least, seen = None, set()
    strip = [(0, True, True, False)] * (END - LEVEL_FROM)
    for order in orders:
        pairs = ways_down(order)
        assert pairs
        swaps = (False, True) if any(d.name == "fall" for d in order) else (False,)
        for turns in itertools.product((False, True), repeat=len(order)):
            for swapped in swaps:
                laid = [column for d, turned in zip(order, turns)
                        for column in prepared(d, turned, swapped, grounds, tall, cactus)] + strip
                assert len(laid) == END - FIRST
                laid = tuple(laid)
                for taken in pairs:
                    if (laid, taken) in seen:
                        continue
                    seen.add((laid, taken))
                    found = count(laid, taken)
                    least = found if least is None else tuple(map(min, least, found))
    return least


def main():
    known = pieces()
    whitewood = [order for form in FORMS
                 for order in itertools.permutations(known[n] for n in ("stair", "fall", "lake", "firs", form))]
    dunes = [order for order in itertools.permutations(known[n] for n in ("run", "sandglass", "tower", "ribs", "shelf"))
             if "run" in (order[0].name, order[1].name)
             # Old Sandglass is nearer the Meadow than Neverback's run.
             and [d.name for d in order].index("sandglass") > [d.name for d in order].index("run")]
    assert len(whitewood) == 5 * 120 and len(dunes) == 42, (len(whitewood), len(dunes))
    failed = 0
    for name, result, need in [
            ("firs and frost mint", worst(whitewood, "nz", 6, False), 12),
            ("cacti and saltwort", worst(dunes, "aAu", 3, True), 8)]:
        trees, herbs, near, far = result
        print(f"{name}: in the worst World {trees} trees (needs {need}); {herbs} herbs, "
              f"{near} in the nearer half and {far} in the farther (needs 16, half nearer)")
        failed += trees < need or herbs < 16 or near < 8 or far < 8
    return 1 if failed else 0


if __name__ == "__main__":
    sys.exit(main())
