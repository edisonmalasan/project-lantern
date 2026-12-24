"""Proves that finds_check.py can fail: each case breaks one line of the sheet in memory. Needs only Python.

  python tools/finds_check_test.py

Exit code 0: the sheet is sound and every broken copy was caught. 1: otherwise.
"""
import json
import sys

import finds_check

# What to change, into what, and a part of the complaint that must follow.
CASES = [
    ("| Lamp oil | 1 | 2 | 1 |", "| Lamp soup | 1 | 2 | 1 |", "unknown: Lamp soup"),
    ("| Candle wax | 1 | 2 | 1 |", "| Cog | 1 | 2 | 1 |", "before its step: Cog"),
    ("| Scrap | 1 | 3 | 1 |", "| Scrap | 4 | 3 | 1 |", "least and most: Scrap"),
    ("| Lamp | 1 | 1 | 1 | 10 |", "| Lamp | 1 | 1 | 1 | 11 |", "weights of Roofline"),
    ("| 4 | Hook | 2 | 4 | weight 22 |", "| 4 | Hook | 2 | 4 | weight 32 |", "weights of the chest"),
    ("| Most | 2 | 3 | 4 |", "| Most | 2 | 3 | 5 |", "coins of a pot in stage 3"),
    ("| Star Machine | 8 |", "| Star Machine | 9 |", "wrong stage"),
    ("| 1 | Coins | 3 M | 5 M |", "| 1 | Coins | 6 M | 9 M |", "a chest is worth"),
    ("| Light | 2 | 3 | 1 |", "| Light | 8 | 9 | 1 |", "a pot is worth"),
    ("| Lamp oil | 1 | 2 | 1 | 30 | 30 |", "| Lamp oil | 1 | 2 | 1 | 5 | 5 |", "enough lamp oil"),
    ("| Special shots | 2 | 4 | 1 |", "| Special shots | 3 | 6 | 1 |", "Rope shots in the first World"),
    ("| 4 | Lamp | 3 | 5 |", "| 4 | Lamp | 3 | 6 |", "calculated table is old"),
]


def main():
    text = finds_check.SHEET.read_text(encoding="utf-8")
    data = json.loads((finds_check.ROOT / "tools/recipes.json").read_text(encoding="utf-8"))
    missed = [f"the sheet itself: {problem}" for problem in finds_check.problems(text, data)]
    for old, new, complaint in CASES:
        if text.count(old) != 1:
            missed.append(f"not once in the sheet: {old}")
        elif not any(complaint in problem for problem in finds_check.problems(text.replace(old, new), data)):
            missed.append(f"not caught: {new}")
    print(*missed, f"{len(CASES)} broken copies: {len(missed)} missed", sep="\n")
    return 1 if missed else 0


if __name__ == "__main__":
    sys.exit(main())
