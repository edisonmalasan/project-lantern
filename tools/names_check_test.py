"""Proves that names_check.py finds a name without a source, and leaves alone one that has a source.

  python tools/names_check_test.py
"""
import sys

sys.dont_write_bytecode = True
import names_check as check  # noqa: E402

CASES = [
    ("a name alone is listed", {"a.md": "Wear the *Moon Glass* there."}, [], ["Moon Glass"]),
    ("odds are a source", {"a.md": "*Moon Glass*, 1 in 40."}, [], []),
    ("a price is a source", {"a.md": "| *Moon Glass* | 40 Mobs' worth |"}, [], []),
    ("a source in another sheet counts", {"a.md": "The *Moon Glass*.", "b.md": "*Moon Glass*: in a chest."}, [], []),
    ("a recipe is a source", {"a.md": "The *Moon Glass*."}, ["Moon glass"], []),
    ("two names in one pair of stars", {"a.md": "*Tackle Tin, Float Cap* help."}, ["Float Cap"], ["Tackle Tin"]),
    ("bold is not read", {"a.md": "The **Moon Glass**."}, [], []),
    ("what somebody says is not a name", {"a.md": '*"Nobody. Move."* and *Dig it narrower!*'}, [], []),
]


def main():
    wrong = [what for what, sheets, made, expected in CASES
             if sorted(check.without_source(sheets, made)) != expected]
    where = check.without_source({"a.md": "one\nThe *Moon Glass*."}, [])
    if where != {"Moon Glass": "a.md:2"}:
        wrong.append("the place is the sheet and the line")
    for what in wrong:
        print(f"WRONG: {what}")
    print(f"{len(CASES) + 1 - len(wrong)} of {len(CASES) + 1} cases right")
    return 1 if wrong else 0


if __name__ == "__main__":
    sys.exit(main())
