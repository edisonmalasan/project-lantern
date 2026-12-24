"""Lists every thing the sheets name in italics that seems to have no way to get it: no recipe, price, odds or place.

  python tools/names_check.py

It is a list to read, not a verdict. A name counts as found when it has a recipe in tools/recipes.json, or when any
line of a sheet that names it also has a word of a source ("1 in 50", "Mobs' worth", "chest", "a first win", ...).

What it cannot see:
- a source word that belongs to another thing on the same line, so a real gap can stay hidden;
- a source that is itself unclear ("the Mob that gives you the effect"), or a number that is only promised;
- names in bold, or in no special letters. Bold is used for too many other things;
- a source that stands only in a heading, or on the line above. Such a name is listed although nothing is wrong.
"""
import json
import pathlib
import re
import sys

ROOT = pathlib.Path(__file__).resolve().parent.parent
SHEETS = ROOT / "docs/sandbox"
# Lists of names and lists about the sheets: they give no source.
LEFT_OUT = {"coverage.md", "coverage-user-list.md", "words-and-story.md", "words-step-1.md", "roadmap.md", "look.md"}
NAME = re.compile(r"(?<![*\w])\*([A-Z][^*\n]{2,60})\*(?![*\w])")
SOURCE = re.compile(
    r"\b\d+ in \d+\b|Mobs' worth|\bcoins\b|\bClaps\b|\bfirst win\b|\bYou get:|\bBoss Part\b|\bQuests?\b|\bchests?\b"
    r"|\bsells?\b|\bsold\b|\bdrops?\b|\bsurely\b|\bMade from\b|\bfound\b|\bAccessory:|\bFrom the\b|\bsecond road\b"
    r"|(?:Ticking|Chiming|Striking|Midnight) *\|", re.I)


def plain(name):
    return re.sub(r"\W+", " ", name).strip().lower()


def names_in(text):
    """The names on one line. '*Tackle Tin, Float Cap*' are two; a sentence is none."""
    for found in NAME.findall(text):
        if re.search(r"[.!?:;]|\d", found):
            continue
        for part in found.split(", "):
            if part[:1].isupper() and len(part.split()) <= 5:
                yield part


def without_source(sheets, made):
    """{name: 'sheet:line' where it is named first} for each name that no line gives a source."""
    first, sourced = {}, {plain(name) for name in made}
    for sheet, text in sheets.items():
        for number, line in enumerate(text.splitlines(), 1):
            for name in names_in(line):
                first.setdefault(plain(name), (name, f"{sheet}:{number}"))
                if SOURCE.search(line):
                    sourced.add(plain(name))
    return {name: place for key, (name, place) in first.items() if key not in sourced}


def main():
    sheets = {path.name: path.read_text(encoding="utf-8") for path in sorted(SHEETS.glob("*.md"))
              if path.name not in LEFT_OUT}
    recipes = json.loads((ROOT / "tools/recipes.json").read_text(encoding="utf-8"))["recipes"]
    missing = without_source(sheets, [recipe["make"] for recipe in recipes])
    for name, place in sorted(missing.items(), key=lambda item: item[1]):
        print(f"{place}: {name}")
    print(f"{len(missing)} names to look up by hand")


if __name__ == "__main__":
    sys.stdout.reconfigure(encoding="utf-8")
    main()
