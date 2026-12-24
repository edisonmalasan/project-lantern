"""Reads docs/sandbox/finds.md and checks that pots and chests give what the other sheets promise. Needs only Python.

  python tools/finds_check.py            checks the tables
  python tools/finds_check.py --write    also writes the two calculated tables (worth, step 1) anew into the sheet

It finds: a thing nobody knows, a thing that comes before its step, a least above its most, weights that do not add up
to 100 in step 1, coins that do not follow the stage, a pot or chest that is worth too much or too little, a first
World whose pots do not hold enough lamp oil or that holds too many Rope shots, and calculated tables that are older than the numbers above them.

Exit code 0: no problem. 1: at least one, each on a line of its own.
It cannot show that finding things is fun, or how long anything takes.
"""
import json
import pathlib
import re
import sys

ROOT = pathlib.Path(__file__).resolve().parent.parent
SHEET = ROOT / "docs/sandbox/finds.md"
COINS = [4, 6, 9, 13, 19, 28, 40, 58]  # one Mob's worth in stages 1 to 8: crafting-and-home.md, section 4
RULES = {"Light", "Special shots", "Coins", "Metal", "Material", "Another potion", "Something special",
         "The look of this place", "*Bent Farthing*"}  # explained in the sheet, not one single thing
WORTH = {"Lamp oil": 1 / 2, "Candle wax": 1 / 2, "Scrap": 1 / 2, "Material": 1 / 2, "Metal": 1 / 3, "Special shots": 1 / 4,
         "Light": 1 / 4, "Lamp": 0.4, "Popper": 1 / 3, "Hook": 1 / 4, "Paper lantern": 1 / 2, "Rest potion": 5,
         "Another potion": 5, "Coins": 1}
POTS, ORDINARY, FIXED = 137, 6, 2  # the first World: finds.md, section 4
FIRST = " in the first World"  # a row that stands there in place of the ordinary one
ROPE = (60, 100)  # Rope shots that two friends should find in the first World: decided by the Producer
# What two friends who make everything need: crafting-and-home.md, "Is there enough". 40 bars are its 80 ore.
NEED = {"Lamp oil": 28, "Candle wax": 6, "Scrap": 100, "Lamp": 30, "Brass bar": 40, "Special shots": None, "Popper": None,
        "Hook": None, "Paper lantern": None, "Light": None}


def rows(text, name):
    found = re.search(rf"<!-- {name} -->\n(.*?)<!-- /{name} -->", text, re.S)
    if not found:
        raise SystemExit(f"finds.md has no table marked {name}")
    return [[cell.strip() for cell in line.strip("|").split("|")] for line in found[1].splitlines()]


def middle(least, most):
    return (float(least.split()[0]) + float(most.split()[0])) / 2


def weight(chance):
    found = re.fullmatch(r"weight (\d+)", chance)
    return int(found[1]) if found else 0


def pot(text, column, step):
    """What one roll of a pot gives on average, without its coins."""
    table = [row for row in rows(text, "pots")[2:] if int(row[3]) <= step]
    total = sum(int(row[column]) for row in table)
    return {row[0]: int(row[column]) / total * middle(row[1], row[2]) for row in table}


def chest(text, step, slots):
    table = [row for row in rows(text, "chests")[2:] if int(row[5]) <= step and int(row[0]) in slots
             and (step == 1 or not row[1].endswith(FIRST))]
    total = sum(weight(row[4]) for row in table)
    given = {}
    for _, thing, least, most, chance, _ in table:
        thing = thing.removesuffix(FIRST)
        part = 1 if chance == "always" else weight(chance) / total
        given[thing] = given.get(thing, 0) + part * middle(least, most)
    return given


def worth(given):
    return sum(amount * WORTH[thing] for thing, amount in given.items())


def pot_worth(text, step):
    coins = 0
    if step > 1:
        least, most = rows(text, "pot coins")[2:4]
        coins = sum((int(a) + int(b)) / 2 / m for a, b, m in zip(least[1:], most[1:], COINS)) / 8
    columns = (4, 5) if step == 1 else (4, 5, 6, 7)
    return coins + sum(worth(pot(text, column, step)) for column in columns) / len(columns)


def special(chests):
    """How many special things that many ordinary chests hold on average: 1 in 3, and sure after four misses."""
    after = {0: 1.0}  # how likely each number of misses in a row is
    found = 0.0
    for _ in range(chests):
        hit = sum(part * (1 if misses == 4 else 1 / 3) for misses, part in after.items())
        after = {0: hit, **{misses + 1: part * 2 / 3 for misses, part in after.items() if misses < 4}}
        found += hit
    return found


def first_world(text):
    """For each thing: from pots with one roll each, from pots with two, from the chests of both players."""
    # Where the pots stand is not counted anywhere: a fifth in houses is a guess, and the two columns are nearly alike.
    roof, under = pot(text, 4, 1), pot(text, 5, 1)
    pots = {thing: POTS * (0.2 * roof[thing] + 0.8 * under[thing]) for thing in roof}
    whole, one = chest(text, 1, (2, 3, 4)), chest(text, 1, (4,))
    chests = {thing: 2 * (ORDINARY * whole.get(thing, 0) + FIXED * one.get(thing, 0)) for thing in whole}
    # The first special thing is Nine Skips, each further one 2 bars.
    chests["Brass bar"] = chests.pop("Metal") + 2 * 2 * (special(ORDINARY) - 1)
    return {thing: (pots.get(thing, 0), 2 * pots.get(thing, 0), chests.get(thing, 0)) for thing in NEED}


def calculated(text):
    lines = ["| Find | Step 1, without coins | From step 3 on | Wanted |", "|---|---|---|---|",
             f"| Pot, on average | {pot_worth(text, 1):.1f} M | {pot_worth(text, 3):.1f} M | 1 M |",
             "| Ordinary chest, on average, without slots 5 to 7 "
             f"| {worth(chest(text, 1, (1, 2, 3, 4))):.1f} M | {worth(chest(text, 3, (1, 2, 3, 4))):.1f} M | 10 M |"]
    first = ["| Thing | Two friends who make everything need | Pots, apart | Pots, together | Chests |", "|---|---|---|---|---|"]
    first += [f"| {thing} | {NEED[thing] or '–'} | {apart:.0f} | {together:.0f} | {chests:.0f} |"
              for thing, (apart, together, chests) in first_world(text).items()]
    return {"worth": "\n".join(lines) + "\n", "step 1": "\n".join(first) + "\n"}


def written(text):
    for name, table in calculated(text).items():
        text = re.sub(rf"(<!-- {name} -->\n).*?(<!-- /{name} -->)", lambda found: found[1] + table + found[2], text, flags=re.S)
    return text


def problems(text, data):
    found = []
    # The first step in which a thing can be had: from its recipe, or from where it is found.
    known = {name: 1 if material.get("first_world") else max(2, material["step"]) for name, material in data["materials"].items()}
    known.update({recipe["make"]: 1 if recipe.get("first_world") else 2 for recipe in data["recipes"]})
    pots, chests = rows(text, "pots"), rows(text, "chests")
    listed = [(row[0], row[1], row[2], row[3]) for row in pots[2:]] + [(row[1], row[2], row[3], row[5]) for row in chests[2:]]
    listed = [(thing.removesuffix(FIRST), least, most, step) for thing, least, most, step in listed]
    for thing, least, most, step in listed:
        if thing not in RULES and thing not in known:
            found.append(f"unknown: {thing}")
        elif thing not in RULES and int(step) < known[thing]:
            found.append(f"before its step: {thing}")
        if float(least.split()[0]) > float(most.split()[0]) or float(least.split()[0]) < 1:
            found.append(f"least and most: {thing}")
    for column in range(4, 8):
        total = sum(int(row[column]) for row in pots[2:] if row[3] == "1")
        if total != 100:
            found.append(f"weights of {pots[0][column]} make {total}, not 100")
    total = sum(weight(row[4]) for row in chests[2:] if row[5] == "1")
    if total != 100:
        found.append(f"weights of the chest make {total}, not 100")
    without = sorted({thing for thing, _, _, _ in listed} - set(WORTH) - {"Something special", "The look of this place", "*Bent Farthing*"})
    if without:  # Nothing below can be added up.
        return found + [f"no worth in WORTH: {thing}" for thing in without]
    least, most = rows(text, "pot coins")[2:4]
    for stage, m in enumerate(COINS, 1):
        if (int(least[stage]), int(most[stage])) != (max(1, round(m / 5)), m // 2):
            found.append(f"coins of a pot in stage {stage}: not a fifth to a half of {m}")
    if any(not 1 <= int(row[1]) <= 8 or row[2] not in pots[0][4:] for row in rows(text, "places")[2:]):
        found.append("a place with a wrong stage or column")
    for what, value, wanted in (("pot", pot_worth(text, 3), 1), ("chest", worth(chest(text, 3, (1, 2, 3, 4))), 10)):
        if abs(value - wanted) > 0.15 * wanted:
            found.append(f"a {what} is worth {value:.1f} M, not about {wanted}")
    if 0.6 * first_world(text)["Lamp oil"][0] < NEED["Lamp oil"]:
        found.append("three fifths of the first World's pots do not hold enough lamp oil")
    apart, together, chests = first_world(text)["Special shots"]
    if apart + chests < ROPE[0] or together + chests > ROPE[1]:
        found.append(f"{apart + chests:.0f} to {together + chests:.0f} Rope shots in the first World, not {ROPE[0]} to {ROPE[1]}")
    if written(text) != text:
        found.append("a calculated table is old: run python tools/finds_check.py --write")
    return found


def main():
    text = SHEET.read_text(encoding="utf-8")
    if "--write" in sys.argv:
        text = written(text)
        SHEET.write_text(text, encoding="utf-8", newline="\n")
    found = problems(text, json.loads((ROOT / "tools/recipes.json").read_text(encoding="utf-8")))
    print(*found, f"{len(rows(text, 'pots')) - 2} rows for pots, {len(rows(text, 'chests')) - 2} for chests: {len(found)} problems", sep="\n")
    return 1 if found else 0


if __name__ == "__main__":
    sys.exit(main())
