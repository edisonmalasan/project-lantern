"""Checks that everything in tools/recipes.json can really be made, stage by stage. Needs only Python.

  python tools/recipe_check.py             the recipes themselves
  python tools/recipe_check.py --sheets    also compares their names with the sheets in docs/sandbox

It finds: an unknown or misspelled thing, a recipe that needs something before it can be had, a metal that can be
reached without beating its boss, something that is missing in a World with the Hush or in one with the Crumble,
a first World that cannot make its own list, a thing of the smallest version whose material is only built later,
a boss or World Event whose key item can run out for good, and a material without a use.

Exit code 0: no problem. 1: at least one, each on a line of its own.
It cannot show that amounts, times or prices feel right. That needs play.

How recipes.json is built:
  materials      what is found, dug or dropped. "pick" is the lowest pick that digs it, 0 if none is needed.
  recipes        "needs" gives amounts. "Hush glass or Green bronze" means either will do. "at" is a station, which is
                 itself a recipe, or one of "always_there". "only_in" marks things for fun in one kind of World.
  metals         the metal of each stage, and the boss piece that opens it.
  smallest_version  the last stage and the last building step (docs/sandbox/roadmap.md) of the smallest version.
                 "step" at a material is the step that brings it. "waits" at a recipe names what it waits for.
  sick_ground    the materials that only one of the two kinds of World has. A World never has both.
  wakes          every boss and World Event: what a player must hand over the first time, and every time after a win.
                 A sentence instead of a list means that nothing is handed over.
  endless        marks a find or an ore that also has a source that never runs dry, such as a Mob.
  first_world    marks what the first small World has and what its players can make there.
  other_drops    what Mobs drop that is used as it is, or goes by a slightly different name in the Mob sheet.
"""
import argparse
import json
import pathlib
import re
import sys

ROOT = pathlib.Path(__file__).resolve().parent.parent
DATA = pathlib.Path(__file__).resolve().with_name("recipes.json")
SHEETS = ROOT / "docs" / "sandbox"
STAGES = range(1, 9)
SOURCES = {"ground", "find", "plant", "mob", "boss", "event"}
ENDLESS = {"plant", "mob", "event"}  # Ground and finds are used up, and a boss gives only while it can be woken.


def choices(need):
    return need.split(" or ")


def reachable(data, stage, without=(), only_first_world=False, step=None):
    """Everything a player can hold by the end of this stage, starting with bare hands and the first pick."""
    have, pick, grew = set(), 1, True
    while grew:
        before = len(have)
        for name, material in data["materials"].items():
            if only_first_world and not material.get("first_world"):
                continue
            if step is not None and material["step"] > step:
                continue
            if material["stage"] <= stage and material["pick"] <= pick and name not in without:
                have.add(name)
        for recipe in data["recipes"]:
            if only_first_world and not recipe.get("first_world"):
                continue
            if recipe["stage"] <= stage and not missing(data, recipe, have):
                have.add(recipe["make"])
        best = max([level for name, level in data["picks"].items() if name in have], default=1)
        grew = len(have) > before or best > pick
        pick = max(pick, best)
    return have


def missing(data, recipe, have):
    lacks = [need for need in recipe["needs"] if not any(name in have for name in choices(need))]
    if recipe["at"] not in have and recipe["at"] not in data["always_there"]:
        lacks.append(recipe["at"])
    return lacks


def is_count(value, lowest):
    return type(value) is int and value >= lowest


def shape_problems(data):
    """A forgotten part of a line. Without this the other checks would stop with an error."""
    lines = [(name, material, ("stage", "step", "from", "where", "pick")) for name, material in data["materials"].items()]
    lines += [(wake.get("what", str(wake)), wake, ("what", "stage", "first", "again")) for wake in data["wakes"]]
    lines += [(recipe.get("make", str(recipe)), recipe, ("make", "count", "at", "stage", "needs")) for recipe in data["recipes"]]
    return [f"left out: {name} has no \"{key}\"" for name, line, keys in lines for key in keys if key not in line]


def handed_over(wake, when):
    """The things a wake asks for. A sentence asks for nothing."""
    return [] if isinstance(wake[when], str) else list(wake[when])


def endless(data, stage):
    """Everything that can still be had after any number of fights, when all that lay in the World is used up."""
    in_reach = reachable(data, stage)
    wakes = {wake["what"]: wake for wake in data["wakes"]}
    have, grew = set(), True
    while grew:
        before = len(have)
        for name, material in data["materials"].items():
            source = material["from"] in ENDLESS or material.get("endless")
            if material["from"] == "boss":
                source = all(need in have for need in handed_over(wakes[material["where"]], "again"))
            if source and name in in_reach:
                have.add(name)
        for recipe in data["recipes"]:
            if recipe["make"] in in_reach and all(any(name in have for name in choices(need)) for need in recipe["needs"]):
                have.add(recipe["make"])
        grew = len(have) > before
    return have


def spelling_problems(data):
    found = []
    made = {recipe["make"] for recipe in data["recipes"]}
    known = made | set(data["materials"])
    for name, material in data["materials"].items():
        if material["from"] not in SOURCES:
            found.append(f"unknown source: {name} comes from '{material['from']}'")
        if material["stage"] not in STAGES or not is_count(material["pick"], 0):
            found.append(f"wrong number: stage or pick of {name}")
        if material["step"] not in STAGES:
            found.append(f"wrong number: step of {name}")
    seen = set()
    for recipe in data["recipes"]:
        name = recipe["make"]
        if name in seen:
            found.append(f"twice in the list: {name}")
        seen.add(name)
        if recipe["stage"] not in STAGES or not is_count(recipe["count"], 1) or not recipe["needs"] \
                or not all(is_count(amount, 1) for amount in recipe["needs"].values()):
            found.append(f"wrong number: stage, count or an amount of {name}")
        for need in recipe["needs"]:
            found += [f"unknown: {name} needs {part}" for part in choices(need) if part not in known]
        if recipe["at"] not in made and recipe["at"] not in data["always_there"]:
            found.append(f"unknown station: {name} is made at {recipe['at']}")
        if recipe.get("only_in") not in (None, *data["sick_ground"]):
            found.append(f"unknown ground: {name} is only in '{recipe['only_in']}'")
    woken = [wake["what"] for wake in data["wakes"]]
    found += [f"twice in the list: {name}" for name in sorted(set(woken)) if woken.count(name) > 1]
    for wake in data["wakes"]:
        for when in ("first", "again"):
            if wake["stage"] not in STAGES or not wake[when] \
                    or isinstance(wake[when], dict) and not all(is_count(amount, 1) for amount in wake[when].values()):
                found.append(f"wrong number: stage or an amount of {wake['what']}")
            found += [f"unknown: {wake['what']} needs {name}" for name in handed_over(wake, when) if name not in known]
    found += [f"no way to wake: {material['where']}, which gives {name}" for name, material in data["materials"].items()
              if material["from"] == "boss" and material["where"] not in woken]
    named = [*data["picks"], *(metal[key] for metal in data["metals"] for key in ("metal", "opened_by") if key in metal),
             *(name for names in data["sick_ground"].values() for name in names)]
    return found + [f"unknown: {name}, named outside the two lists" for name in named if name not in known]


def order_problems(data):
    """A thing must be in reach at its own stage. Later stages only add to that."""
    found = []
    for stage in STAGES:
        have = reachable(data, stage)
        for name, material in data["materials"].items():
            if material["stage"] == stage and name not in have:
                found.append(f"too early: {name} cannot be had at stage {stage}, it needs pick {material['pick']}")
        for recipe in data["recipes"]:
            if recipe["stage"] == stage and recipe["make"] not in have:
                found.append(f"too early: {recipe['make']} at stage {stage} lacks {', '.join(missing(data, recipe, have))}")
    return found


def ground_problems(data):
    found = []
    for ground in data["sick_ground"]:
        elsewhere = {name for other, names in data["sick_ground"].items() if other != ground for name in names}
        for stage in STAGES:
            have = reachable(data, stage, without=elsewhere)
            for recipe in data["recipes"]:
                if recipe["stage"] == stage and recipe["make"] not in have and recipe.get("only_in") in (None, ground):
                    found.append(f"not in a World with the {ground}: {recipe['make']} at stage {stage}")
    return found


def lock_problems(data):
    found = []
    last = STAGES[-1]
    for metal in data["metals"]:
        if "opened_by" not in metal:
            continue
        have = reachable(data, last, without={metal["opened_by"]})
        for other in data["metals"]:
            if other["stage"] >= metal["stage"] and other["metal"] in have:
                found.append(f"no lock: {other['metal']} can be had without {metal['opened_by']}")
            if other["stage"] < metal["stage"] and other["metal"] not in have:
                found.append(f"locked too early: {other['metal']} already needs {metal['opened_by']}")
    return found


def wake_problems(data):
    found = []
    for wake in data["wakes"]:
        own = {name for name, material in data["materials"].items()
               if material["from"] == "boss" and material["where"] == wake["what"]}
        before_it = reachable(data, wake["stage"], without=own)
        never_dry = endless(data, wake["stage"])
        found += [f"cannot be woken: {wake['what']} needs {name}, which cannot be had before it"
                  for name in handed_over(wake, "first") if name not in before_it]
        for when, words in (("first", "the first time"), ("again", "again")):
            found += [f"can run dry: {wake['what']} needs {name} to be woken {words}"
                      for name in handed_over(wake, when) if name not in never_dry]
    return found


def first_world_problems(data):
    have = reachable(data, STAGES[-1], only_first_world=True)
    return [f"first World: {recipe['make']} lacks {', '.join(missing(data, recipe, have)) or 'a way to be made'}"
            for recipe in data["recipes"] if recipe.get("first_world") and recipe["make"] not in have]


def smallest_version_problems(data):
    """All of its stages must be makeable with the places built by then, or say what they wait for."""
    small = data["smallest_version"]
    have = reachable(data, small["stage"], step=small["step"])
    found = []
    for recipe in data["recipes"]:
        if recipe["make"] in have and "waits" in recipe:
            found.append(f"waits for nothing: {recipe['make']} can already be made in the smallest version")
        if recipe["stage"] <= small["stage"] and recipe["make"] not in have and "waits" not in recipe:
            found.append(f"smallest version: {recipe['make']} lacks {', '.join(missing(data, recipe, have))}")
    return found


def use_problems(data):
    used = {name for recipe in data["recipes"] for need in recipe["needs"] for name in choices(need)}
    used |= {name for wake in data["wakes"] for when in ("first", "again") for name in handed_over(wake, when)}
    return [f"no use: {name}" for name in data["materials"] if name not in used]


def problems(data):
    # The other checks would stumble over a name that does not exist.
    checks = (order_problems, ground_problems, lock_problems, wake_problems, first_world_problems,
              smallest_version_problems, use_problems)
    return shape_problems(data) or spelling_problems(data) or [line for check in checks for line in check(data)]


def plain(name):
    return re.sub(r"[^a-z0-9 ]", "", name.lower().replace("’", "'").strip()).removesuffix("s")


def named_in_sheets(sheets):
    """Every boss and World Event that the sheets describe, and all the text about them."""
    bosses = (sheets / "bosses-and-their-weapons.md").read_text(encoding="utf-8")
    events = (sheets / "events-and-places.md").read_text(encoding="utf-8")
    more = (sheets / "more-bosses-and-events.md").read_text(encoding="utf-8")
    line = bosses.partition("## 1. The line")[2].partition("\n### ")[0].partition("\n## ")[0]
    part = events.partition("## 1. World Events")[2].partition("\n## ")[0]
    names = re.findall(r"^\| \d[^|]*\| \*\*([^*]+)\*\*", line, re.MULTILINE)
    names += re.findall(r"^### (The Night [^·\n]+)", part, re.MULTILINE)
    names += re.findall(r"^\| \*\*([^*]+)\*\*[^|]*\|", part.partition("### The other five")[2].partition("\n### ")[0], re.MULTILINE)
    names += re.findall(r"^\*\*The big one[^:*]*: ([^*]+)\*\*", part, re.MULTILINE)
    new_bosses = more.partition("## 2. The new bosses")[2].partition("\n## ")[0]
    names += re.findall(r"^### ([^·\n]+?) · ", new_bosses, re.MULTILINE)
    new_events = more.partition("## 3. The missing World Events")[2].partition("\n## ")[0]
    names += re.findall(r"^### (.+)", new_events, re.MULTILINE)
    return names, (bosses + events + more).lower()


def sheet_problems(data, sheets=SHEETS):
    found = []
    described, text = named_in_sheets(sheets)
    woken = {plain(wake["what"].removeprefix("The ")) for wake in data["wakes"]}
    found += [f"no way to wake in recipes.json: {name}" for name in described if plain(name.removeprefix("The ")) not in woken]
    if len(described) != len(data["wakes"]):
        found.append(f"the sheets describe {len(described)} bosses and World Events, recipes.json wakes {len(data['wakes'])}")
    found += [f"not in the boss or events sheet: {name}, which wakes {wake['what']}" for wake in data["wakes"]
              for when in ("first", "again") for name in handed_over(wake, when) if name.lower() not in text]
    home = " ".join(re.sub(r"[^a-z0-9 ]", "", line.lower().replace("’", "'"))
                    for sheet in ("crafting-and-home.md", "more-bosses-and-events.md")
                    for line in (sheets / sheet).read_text(encoding="utf-8").splitlines())
    names = [*data["materials"], *(recipe["make"] for recipe in data["recipes"])]
    found += [f"not in crafting-and-home.md or more-bosses-and-events.md: {name}" for name in names if plain(name) not in home]
    known = {plain(name) for name in names} | {plain(name) for name in data["other_drops"]}
    mobs = (sheets / "mobs.md").read_text(encoding="utf-8").partition("## 5. Drops")[2]
    rows = re.findall(r"^\| (\d+) \|[^|]+\|([^|]+)\|([^|]+)\|", mobs, re.MULTILINE)
    if not rows:
        found.append("mobs.md: no table of drops under '## 5. Drops'")
    for number, *drops in rows:
        for drop in (cell.split(":")[0].strip() for cell in drops):
            if plain(drop) not in known:
                found.append(f"not in recipes.json: {drop}, dropped by Mob {number} in mobs.md")
    return found


def once(pairs):
    """Python would silently keep only the last of two lines with one name."""
    names = [name for name, _ in pairs]
    twice = {name for name in names if names.count(name) > 1}
    if twice:
        raise SystemExit(f"twice in recipes.json: {', '.join(sorted(twice))}")
    return dict(pairs)


def load(text):
    return json.loads(text, object_pairs_hook=once)


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("--sheets", action="store_true", help="also compare names with docs/sandbox")
    args = parser.parse_args()
    data = load(DATA.read_text(encoding="utf-8"))
    found = problems(data) + (sheet_problems(data) if args.sheets else [])
    for line in found:
        print(line)
    print(f"{len(data['materials'])} materials, {len(data['recipes'])} recipes, {len(found)} problems.")
    return 1 if found else 0


if __name__ == "__main__":
    sys.stdout.reconfigure(encoding="utf-8")
    sys.exit(main())
