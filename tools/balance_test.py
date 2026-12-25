#!/usr/bin/env python3
"""Proves that balance.py calculates what it says, and that each of its checks can fail."""
import copy
import sys

sys.dont_write_bytecode = True
import balance  # noqa: E402

DATA = balance.load()
TEXTS = balance.read_sheets()
failed = []


def expect(what, right):
    if not right:
        failed.append(what)


def near(a, b):
    return abs(a - b) < 0.01


def bonus(**parts):
    return dict({"name": "x", "place": "worn", "from": 1}, **parts)


def boss(data, name):
    return next(b for b in data["bosses"] + data["mini_bosses"] if b["name"] == name)


# Worked out by hand: 180 blows a minute, 16% land, and 4 Clean Hits give half a hit each.
steel = balance.blows(DATA, "Steel", [])
expect("Steel without a bonus: 28.8 + 2", near(steel, 30.8))
expect("two bonuses are added, not multiplied", near(balance.blows(DATA, "Steel", [bonus(more=8), bonus(more=8)]), steel * 1.16))
expect("a bonus that works half the time counts half", near(balance.blows(DATA, "Steel", [bonus(more=20, share=50)]), steel * 1.1))
one, two, six, nine = (balance.blows(DATA, "Flock", [bonus(keys=k)]) for k in (0, 1, 5, 8))
helper = 180 * 0.27 * 0.30
expect("a second helper adds a tenth of one", near(two - one, helper / 10))
expect("six helpers are the most", near(six, nine) and near(six - one, helper / 2))
marks = [bonus(mark=15), bonus(mark=20), bonus(mark=25)]
expect("marks together at most 25%", near(balance.blows(DATA, "Flock", marks) - one, helper * 0.25))
cheap = [bonus(big_spark_cheaper=n) for n in (1, 1)]
expect("a Big Spark never costs less than 2", near(balance.blows(DATA, "Spark", cheap), balance.blows(DATA, "Spark", cheap[:1])))
power = balance.Strength(DATA)
expect("two players: two thirds of the time", near(power.minutes(boss(DATA, "The Keeper"), players=2), power.minutes(boss(DATA, "The Keeper")) * 2 / 3))
for name in DATA["classes"]:
    chosen = balance.best(DATA, name, 8, True)
    for place, most in DATA["places"].items():
        expect(f"{name}: the best build holds to the places ({place})", sum(b["place"] == place for b in chosen) <= most)


def set_boss(name, **parts):
    return lambda data: boss(data, name).update(parts)


def free_helpers(data):
    data["helpers"]["further_key"] = 100


def slow_player(data):
    data["fight"]["learner"] = 30


def old_groups(data):
    data["fight"]["players"] = [1, 1.3333, 1.6667, 2]


BROKEN = [
    ("too short: Neverback", set_boss("Neverback", health=1600)),
    ("too short", old_groups),
    ("normal build, Shot, Very Hard", set_boss("The Keeper", health=34000)),
    ("somebody still learning", slow_player),
    ("Classes too far apart", free_helpers),
    ("out of order", set_boss("House Rules", health=15400)),
    ("not a third", set_boss("The Diva", health=9000)),
]
expect("the numbers themselves have no fault", not balance.check(DATA))
for what, breaks in BROKEN:
    data = copy.deepcopy(DATA)
    breaks(data)
    expect(f"noticed: {what}", any(what in fault for fault in balance.check(data)))


def change(sheet, old, new):
    texts = dict(TEXTS)
    if old not in texts[sheet]:
        failed.append(f"the test itself is old: '{old}' is not in {sheet}")
    texts[sheet] = texts[sheet].replace(old, new, 1)
    return texts


SHEETS = [
    ("Neverback: a sheet says", change("bosses-and-their-weapons.md", "### Neverback · stage 3 · 2,100 health", "### Neverback · stage 3 · 2,000 health")),
    ("minutes alone", change("weapons-and-rarity.md", "| 1,050 | 2.3 min |", "| 1,050 | 2.4 min |")),
    ("stage 3 has other numbers", change("weapons-and-rarity.md", "| 70 (4) |", "| 80 (4) |")),
    ("Shall We?: a sheet says", change("more-bosses-and-events.md", "15,000 health", "11,000 health")),
    ("Shall We?: no sheet", change("more-bosses-and-events.md", "15,000 health", "a lot")),
    ("is not in balance.json", change("more-bosses-and-events.md", "### Shall We?", "### Shall They?")),
    ("The Diva: its line", change("more-bosses-and-events.md", "| 6,100 |", "| 5,000 |")),
    ("Night Cart: its line", change("mobs.md", "670 health", "530 health")),
]
expect("the sheets have no fault", not balance.sheet_faults(DATA, TEXTS))
for what, texts in SHEETS:
    expect(f"noticed: {what}", any(what in fault for fault in balance.sheet_faults(DATA, texts)))

NUMBERS = [
    ("Kind Shade: expected 80", change("first-lands-mobs.md", "walk, fly | 80 (8)", "walk, fly | 40 (4)")),
    ("Four-Hump: harmless", change("first-lands-mobs.md", "none: see there | none", "none: see there | 26")),
    ("Pantomime Camel: a warning", change("first-lands-mobs.md", "0.7, then 0.6", "0.7, then 0.3")),
    ("Loose End: expected 26", change("first-lands-mobs.md", "below | walk | 40 (4) | 26 | 1 × 1.9", "below | walk | 40 (4) | 13 | 1 × 1.9")),
    ("Nobody's Tracks: missing", change("first-lands-mobs.md", "**Nobody's Tracks**", "**Missing pack**")),
    ("Long Sting: missing", change("weapons-by-step.md", "**Long Sting** | Flock 2", "**Short Sting** | Flock 2")),
    ("Long Sting: does", change("weapons-by-step.md", "| 2 | 15 | 0 | 6 in an arc", "| 2 | 7 | 0 | 6 in an arc")),
    ("Bell Pull: does", change("weapons-by-step.md", "| 1.2 | 26 | 0 |", "| 1.2 | 36 | 0 |")),
    ("Bell Pull: start, hit and rest", change("weapons-by-step.md", "| 1.2 | 26 | 0 |", "| 1.3 | 26 | 0 |")),
    ("Cross Boot: 40 health", change("mob-numbers.md", "| small | 35 |", "| small | 40 |")),
    ("no such size: tiny", change("mob-numbers.md", "| small | 35 |", "| tiny | 35 |")),
    ("Cross Boot: a hit of 44", change("mob-numbers.md", "| small | 35 | 34 | 0.6 |", "| small | 35 | 44 | 0.6 |")),
    ("Cross Boot: a warning of 0.4", change("mob-numbers.md", "| small | 35 | 34 | 0.6 |", "| small | 35 | 34 | 0.4 |")),
    ("Neverback, Pounce: a hit of heavy 90", change("bosses-and-their-weapons.md", "| Pounce | 0.8 | heavy 68 |", "| Pounce | 0.8 | heavy 90 |")),
    ("Neverback, Pounce: a warning of 0.6", change("bosses-and-their-weapons.md", "| Pounce | 0.8 | heavy 68 |", "| Pounce | 0.6 | heavy 68 |")),
    ("Nevermore, Pounce: no such boss", change("bosses-and-their-weapons.md", "| Neverback | Pounce |", "| Nevermore | Pounce |")),
    ("Hour weight: a hit of heavy 60", change("living-world.md", "| 3 | heavy 68 | 80 | 0.9, the chain", "| 3 | heavy 60 | 80 | 0.9, the chain")),
    ("Hour weight: a warning", change("living-world.md", "| 3 | heavy 68 | 80 | 0.9, the chain", "| 3 | heavy 68 | 80 | 0.7, the chain")),
    ("Hour weight: 85 to Mobs", change("living-world.md", "| 3 | heavy 68 | 80 | 0.9, the chain", "| 3 | heavy 68 | 85 | 0.9, the chain")),
    ("adds up to 101", change("crafting-and-home.md", "| 45 | 1 food fish |", "| 46 | 1 food fish |")),
]
expect("weapons and Mobs have no fault", not balance.weapon_faults(DATA, TEXTS) + balance.mob_faults(DATA, TEXTS))
for what, texts in NUMBERS:
    expect(f"noticed: {what}", any(what in fault for fault in balance.weapon_faults(DATA, texts) + balance.mob_faults(DATA, texts)))

PAIR = "| The Keeper | Hands | Reel In | 0.6 | 1.2 and 1.4 |"
PAIRS = [
    ("Neverback: no table of its attacks", dict(TEXTS, **{"bosses-and-their-weapons.md": TEXTS["bosses-and-their-weapons.md"].replace("| Neverback |", "| Nevermore |")})),
    ("The Keeper: no pair", change("filling-gaps.md", PAIR, PAIR.replace("The Keeper", "The Two Who Went Up"))),
    ("The Two Who Went Up: there are two", change("filling-gaps.md", PAIR, PAIR.replace("The Keeper", "The Two Who Went Up"))),
    ("The Keeper: not two of its attacks: Feet", change("filling-gaps.md", PAIR, PAIR.replace("Hands", "Feet"))),
    ("The Keeper: not two of its attacks: Hands", change("filling-gaps.md", PAIR, PAIR.replace("Reel In", "Hands"))),
    ("The Keeper: 1.3 s is too late", change("filling-gaps.md", PAIR, PAIR.replace("0.6", "1.3"))),
    ("The Keeper: hits at 1.2 and 1.4, but", change("filling-gaps.md", PAIR, PAIR.replace("0.6", "0.5"))),
    ("The Keeper: no place", change("filling-gaps.md", PAIR + " On a hook, or on a friend who hangs there |", PAIR + " |")),
]
expect("attacks and pairs have no fault", not balance.pair_faults(DATA, TEXTS))
for what, texts in PAIRS:
    expect(f"noticed: {what}", any(what in fault for fault in balance.pair_faults(DATA, texts)))

changed = copy.deepcopy(DATA)
boss(changed, "Neverback")["health"] = 2200
sheet = balance.SHEET.read_text(encoding="utf-8")
expect("the tables in the sheet are the calculated ones", balance.written(sheet, balance.tables(DATA)) == sheet)
expect("noticed: old tables", balance.written(sheet, balance.tables(changed)) != sheet)

for what in failed:
    print("FAILED:", what)
print(f"{len(BROKEN)} broken numbers and {len(SHEETS) + len(NUMBERS) + len(PAIRS)} broken sheets, {len(failed)} failed")
sys.exit(1 if failed else 0)
