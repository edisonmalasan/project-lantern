#!/usr/bin/env python3
"""Shows that tools/rooms_check.py catches broken rooms."""
import sys

from rooms_check import check, read, sketch

GOOD = """### A
**Inside:** 28 × 13 · **Hang:** yes, in 1.0 s
| Thing | Columns | Rows |
|---|---|---|
| Hook | 6 | 5 |
| Hook | 21 | 5 |
| Platform | 9–12 | 2 |
"""


def faults(text, names=("A",)):
    return check(read(text), list(names))


CASES = [
    ("a good room", faults(GOOD), None),
    ("a hook outside", faults(GOOD.replace("| 21 | 5 |", "| 30 | 5 |")), "outside"),
    ("a hook in a platform", faults(GOOD.replace("9–12 | 2", "4–8 | 5")), "in a wall"),
    ("one hook too few", faults(GOOD.replace("| Hook | 21 | 5 |\n", "")), "no hook within 10"),
    ("a hook too high to reach", faults(GOOD.replace("| 5 |", "| 12 |")), "no hook within 10"),
    ("no time to hang", faults(GOOD.replace("in 1.0 s", "in 0.3 s")), "not hanging in"),
    ("a low room needs no hook", faults(GOOD.replace("**Hang:** yes, in 1.0 s", "**Hang:** no")
                                        .replace("| Hook | 21 | 5 |\n", "")), None),
    ("a boss without a room", faults(GOOD, ("A", "B")), "no room"),
    ("a boss with no room on purpose", faults(GOOD + "### B\n**Inside:** none\n", ("A", "B")), None),
    ("a room without a boss", faults(GOOD, ()), "not a boss"),
    ("a sketch that lies", faults(GOOD + "```room\n....\n```\n"), "sketch"),
    ("a sketch that is true", faults(GOOD + "```room\n" + "\n".join(sketch(read(GOOD)[0])) + "\n```\n"), None),
]


def main():
    failed = 0
    for name, found, wanted in CASES:
        ok = not found if wanted is None else any(wanted in f for f in found)
        if not ok:
            failed += 1
            print(f"FAILED {name}: {found}")
    print(f"{len(CASES)} cases, {failed} failed")
    return 1 if failed else 0


if __name__ == "__main__":
    sys.exit(main())
