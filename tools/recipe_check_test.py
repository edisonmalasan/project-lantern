"""Proves that every check in recipe_check.py can fail: breaks one thing at a time in a copy held in memory.

  python tools/recipe_check_test.py
"""
import copy
import pathlib
import sys
import tempfile

sys.dont_write_bytecode = True
import recipe_check as check  # noqa: E402


def recipe(data, name):
    return next(line for line in data["recipes"] if line["make"] == name)


def wake(data, name):
    return next(line for line in data["wakes"] if line["what"] == name)


def set_wake(name, **parts):
    return lambda data: wake(data, name).update(parts)


def no_way_to_wake(data):
    data["wakes"].remove(wake(data, "Overdue"))


def set_need(name, needs):
    return lambda data: recipe(data, name).update(needs=needs)


def set_recipe(name, **parts):
    return lambda data: recipe(data, name).update(parts)


def set_material(name, **parts):
    return lambda data: data["materials"][name].update(parts)


def bell_bronze_from_a_mob(data):
    """What the Crumble's Mobs did at first: Old Hush could be skipped."""
    data["materials"]["Loose bronze"] = {"stage": 2, "step": 6, "from": "mob", "where": "Scaler", "pick": 0}
    data["recipes"].append({"make": "Melted bronze", "count": 1, "at": "Forge 2", "stage": 2, "needs": {"Loose bronze": 1}})
    recipe(data, "Forge 3")["needs"] = {"Bell bronze or Melted bronze": 10, "Brass bar": 10}


# What is broken, the words the check must say, how to break it.
BREAKS = [
    ("a misspelled ingredient", "unknown: Springbow needs Scrp", set_need("Springbow", {"Scrp": 10})),
    ("a misspelled second choice", "unknown: Tuning bell needs Green brnze", set_need("Tuning bell", {"Hush glass or Green brnze": 4})),
    ("a station nobody can make", "unknown station: Dye", set_recipe("Dye", at="Dye pot")),
    ("an unknown kind of ground", "unknown ground: Hush trap", set_recipe("Hush trap", only_in="Hsh")),
    ("an unknown source", "unknown source: Felt", set_material("Felt", **{"from": "mbo"})),
    ("an amount of nothing", "wrong number: stage, count or an amount of Door", set_need("Door", {"Timber": 0})),
    ("a pick that is no number", "wrong number: stage or pick of Stone", set_material("Stone", pick="1")),
    ("one thing listed twice", "twice in the list: Door", lambda data: data["recipes"].append(copy.deepcopy(recipe(data, "Door")))),
    ("a forgotten stage", 'left out: Felt has no "stage"', lambda data: data["materials"]["Felt"].pop("stage")),
    ("a metal nobody can make", "unknown: Dawn mtal", lambda data: data["metals"][-1].update(metal="Dawn mtal")),
    ("a later material in an early recipe", "too early: Door at stage 1 lacks Cold iron", set_need("Door", {"Cold iron": 1})),
    ("a station that needs itself", "too early: Clock Bench", set_need("Clock Bench", {"Good Catch": 1})),
    ("a pick that needs its own ore", "too early: Blue copper ore", set_need("Bell pick", {"Blue copper": 4})),
    ("a recipe that needs the Hush", "not in a World with the Crumble: Calm potion", set_need("Calm potion", {"Hush dust": 1})),
    ("a recipe that needs the Crumble", "not in a World with the Hush: Lever", set_need("Lever, pressure plate or shutter Block", {"Stiff hinge": 1})),
    ("a boss that can be skipped", "no lock: Cold iron can be had without Bell bronze", bell_bronze_from_a_mob),
    ("a forge step without its boss", "no lock: Dawn metal", set_need("Forge 8", {"Clock silver": 10})),
    ("a boss piece asked for too early", "locked too early: Brass bar already needs Bell bronze", set_need("Brass bar", {"Brass ore": 2, "Bell bronze": 1})),
    ("a first World without lamp oil", "first World: Lamp lacks Lamp oil", lambda data: data["materials"]["Lamp oil"].pop("first_world")),
    ("cold iron only in a place built later", "smallest version: Cold iron lacks Cold iron ore", set_material("Cold iron ore", step=6)),
    ("a thing that waits for nothing", "waits for nothing: Clock Bench", set_recipe("Clock Bench", waits="Frost Yard")),
    ("a building step that does not exist", "wrong number: step of Felt", set_material("Felt", step=9)),
    ("a boss nobody can wake", "no way to wake: Overdue, which gives Index card", no_way_to_wake),
    ("a waking thing that does not exist", "unknown: Brass Contrary needs Kyte", set_wake("Brass Contrary", first={"Kyte": 1})),
    ("a boss woken with its own piece", "cannot be woken: Neverback needs Ratchet steel", set_wake("Neverback", first={"Ratchet steel": 1})),
    ("a memory lamp that burns the boss's own piece", "can run dry: Old Hush needs Bell bronze to be woken again",
     set_wake("Old Hush", again={"Bell bronze": 1})),
    ("two bosses that each need the other's piece", "can run dry: Neverback needs Minute scale to be woken again",
     lambda data: (set_wake("Neverback", again={"Minute scale": 1})(data), set_wake("The Little Minute", again={"Ratchet steel": 1})(data))),
    ("a waking thing made of what is found once", "can run dry: The Little Minute needs Drowned watch to be woken the first time",
     set_need("Drowned watch", {"Water pearl": 1})),
    ("a boss woken with a thing from a later stage", "cannot be woken: The Little Minute needs Kite", set_wake("The Little Minute", first={"Kite": 1})),
    ("a boss listed twice", "twice in the list: Old Hush", lambda data: data["wakes"].append(dict(wake(data, "Old Hush")))),
    ("a material without a use", "no use: Claim ticket", set_need("Any Outfit piece at the stall", {"Felt": 5})),
]


# What is broken in the crafting sheet, the words the check must say, the old words, the new ones.
CRAFTING = [
    ("another amount in the sheet", "other amounts in crafting-and-home.md: Salt lamp", "(6 rock salt, 1 lamp)", "(5 rock salt, 1 lamp)"),
    ("another number of things made", "other amounts in crafting-and-home.md: Cap cushion", "**Cap cushion** → 4", "**Cap cushion** → 3"),
    ("another amount in the first table", "other amounts in crafting-and-home.md: Door", "| Door | Workbench | 6 timber |", "| Door | Workbench | 7 timber |"),
    ("another station in the sheet", "another station in crafting-and-home.md: Hanging cart", "*Clock Bench:* **Hanging cart**", "*Stove:* **Hanging cart**"),
    ("a recipe only in the sheet", "not in recipes.json: Salt crook", "**Salt crock**", "**Salt crook**"),
    ("a material missing in the sheet's table", "not in the table of materials in crafting-and-home.md: Quick drop", "| Quick drop | 6 |", "| Quack drop | 6 |"),
    ("another stage in the sheet's table", "another stage in crafting-and-home.md: Slow drop", "| Slow drop | 6 |", "| Slow drop | 5 |"),
    ("another step in the sheet's table", "another step in crafting-and-home.md: Falling light", "falling lights; step 6", "falling lights; step 5"),
    ("a use the sheet's table forgot", "goes into 2 things, not what crafting-and-home.md says: Spray spore", "| Spore lamp, Glowing coating |", "| Spore lamp |"),
]


def sheets_with(change):
    """The real sheets with one word changed, compared with the same data."""
    with tempfile.TemporaryDirectory() as folder:
        for name in ("mobs.md", "mob-numbers.md", "crafting-and-home.md", "bosses-and-their-weapons.md", "events-and-places.md",
                     "more-bosses-and-events.md"):
            text = (check.SHEETS / name).read_text(encoding="utf-8")
            (pathlib.Path(folder) / name).write_text(change(name, text), encoding="utf-8")
        return check.sheet_problems(DATA, pathlib.Path(folder))


DATA = check.load(check.DATA.read_text(encoding="utf-8"))


def main():
    wrong = 0

    def report(good, what, said):
        nonlocal wrong
        wrong += not good
        print(f"caught  {what}" if good else f"MISSED  {what}:\n{said}")

    found = check.problems(DATA)
    wrong += bool(found)
    print("WRONG   the unbroken recipes fail:\n" + "\n".join(found) if found else "ok      the unbroken recipes pass")
    found = check.sheet_problems(DATA)
    wrong += bool(found)
    print("WRONG   the sheets and recipes.json differ:\n" + "\n".join(found) if found else "ok      the sheets say the same as recipes.json")
    for what, words, change in BREAKS:
        data = copy.deepcopy(DATA)
        change(data)
        said = "\n".join(check.problems(data))
        report(words in said, what, said)

    try:
        said = check.load('{"Stone": 1, "Stone": 2}')
    except SystemExit as stop:
        said = str(stop)
    report("twice in recipes.json: Stone" in str(said), "one material on two lines", said)

    said = "\n".join(sheets_with(lambda name, text: text.replace("Scrap: first weapons", "Scrup: first weapons")))
    report("not in recipes.json: Scrup, dropped by Mob 1" in said, "a new drop in the Mob sheet", said)
    said = "\n".join(sheets_with(lambda name, text: text.replace("| Chime Mite | Glass |", "| Chime Mite | Gloss |")))
    report("not in recipes.json: Gloss, dropped by Chime Mite" in said, "a new drop in the sheet of numbers", said)
    said = "\n".join(sheets_with(lambda name, text: text.replace("Pocket Candle", "Pocket Torch") if name.startswith("craft") else text))
    report("not in crafting-and-home.md or more-bosses-and-events.md: Pocket Candle" in said, "a renamed thing in the crafting sheet", said)

    said = "\n".join(sheets_with(lambda name, text: text.replace("**Overdue** |", "**Overslept** |")))
    report("no way to wake in recipes.json: Overslept" in said, "a new boss in the boss sheet", said)
    said = "\n".join(sheets_with(lambda name, text: text.replace("**High Tide** |", "**Low Tide** |")))
    report("no way to wake in recipes.json: Low Tide" in said, "a new World Event in the events sheet", said)

    said = "\n".join(sheets_with(lambda name, text: text.replace("### Hold Still ·", "### Hold On ·")))
    report("no way to wake in recipes.json: Hold On" in said, "a new boss in the sheet of more bosses", said)
    said = "\n".join(sheets_with(lambda name, text: text.replace("### Visiting Day", "### Moving Day")))
    report("no way to wake in recipes.json: Moving Day" in said, "a new World Event in the sheet of more bosses", said)

    for what, words, old, new in CRAFTING:
        said = "\n".join(sheets_with(lambda name, text: text.replace(old, new) if name.startswith("craft") else text))
        report(words in said, what, said)
    read = check.recipes_in_sheet((check.SHEETS / "crafting-and-home.md").read_text(encoding="utf-8"))
    report(len(read) > 140 and all(line[3] for line in read), f"{len(read)} recipes were read from the crafting sheet", read)

    print(f"{wrong} went wrong." if wrong else f"All {len(BREAKS) + len(CRAFTING) + 9} faults were caught.")
    return 1 if wrong else 0


if __name__ == "__main__":
    sys.stdout.reconfigure(encoding="utf-8")
    sys.exit(main())
