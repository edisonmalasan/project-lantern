#!/usr/bin/env python3
"""How long does each boss take? Reads tools/balance.json, calculates, and compares with the design sheets.

  python tools/balance.py            # check: exit code 1 if a fight is too short or too long, or a sheet disagrees
  python tools/balance.py --write    # put the calculated tables into docs/sandbox/balance.md

Change a number in balance.json, run it with --write, and read the result. What the numbers mean: docs/sandbox/balance.md.
They are guesses until somebody plays; the script only makes sure that they fit together.
"""
import itertools
import json
import math
import pathlib
import re
import sys

ROOT = pathlib.Path(__file__).resolve().parent.parent
DATA = pathlib.Path(__file__).with_name("balance.json")
SHEETS = ROOT / "docs" / "sandbox"
SHEET = SHEETS / "balance.md"


def load():
    return json.loads(DATA.read_text(encoding="utf-8"))


def add(bonuses, key):
    """Bonuses of one kind are added up, never multiplied. "share" is the part of the time in which one works."""
    return sum(b.get(key, 0) * b.get("share", 100) / 100 for b in bonuses)


def blows(data, name, bonuses, build="normal", slow=False, friends=False):
    """What one player does to a boss in a minute, counted in hits of a quick Steel weapon of that stage."""
    kind, fight, helpers = data["classes"][name], data["fight"], data["helpers"]
    minute = 60 * fight["uses_a_second"]
    more = 1 + add(bonuses, "more") / 100
    lands = minute * kind["lands"] / 100 * (1 + add(bonuses, "faster") / 100)

    # A slow weapon hits harder and less often. An extra on ONE hit is worth more to it, but it also lands such a hit less often.
    size = fight["slow_weapon"]["size"] * fight["slow_weapon"]["clean_hits"] / 100 if slow else 1
    clean = data["clean_hit"]["with_good_ear" if any(b.get("good_ear") for b in bonuses) else "percent"] / 100
    clean_hits = (fight["clean_hits_a_minute"][build] + add(bonuses, "clean_hits")) * size
    if any(b.get("every_tenth_clean") for b in bonuses):
        clean_hits += lands / 10
    extra = clean_hits * clean + fight["quiet_moments_a_minute"] * size * add(bonuses, "quiet") / 100

    hits = lands
    if name == "Spark":
        big = data["big_spark"]
        light = 1 + add(bonuses, "light")
        price = max(big["light_at_least"], big["light"] - add(bonuses, "big_spark_cheaper")) - big["gives_light"]
        spare = max(0, light * lands - 3 * fight["heals_a_minute"])
        casts = spare / (price + light * big["uses_it_takes"])
        hits = lands - casts * big["uses_it_takes"] + casts * big["strength"] / 100

    if any(b.get("burning") for b in bonuses):  # every third hit; a boss burns for half the time
        extra += lands / 3 * fight["burning"] / 100 / 2
    total = (hits + extra) * kind["strength"] / 100 * more
    if name == "Flock":
        keys = min(helpers["keys_at_most"], 1 + add(bonuses, "keys"))
        marks = sorted(b["mark"] * b.get("share", 100) / 100 for b in bonuses if "mark" in b)[-helpers["marks"]:]
        marks = min(helpers["marks_at_most"], sum(marks)) / 100
        total += (minute * helpers["strength"] / 100 * helpers["lands"] / 100
                  * (1 + (keys - 1) * helpers["further_key"] / 100)
                  * (more + marks) * (1 + add(bonuses, "helpers_faster") / 100))
    if friends or any(b.get("opens") for b in bonuses):
        total *= 1 + 0.25 * fight["open_share"] / 100
    return total


def normal(data, name, stage):
    return [b for b in data["bonuses"] if b.get("normal", 99) <= stage and name in b.get("classes", [name])]


def best(data, name, stage, friends=False, slow=False):
    """The strongest choice that the places allow: one Tuning, two Fight potions, one set, one flask, two Lines."""
    can = [b for b in data["bonuses"] if b["from"] <= stage and name in b.get("classes", [name])
           and (friends or not b.get("friends"))]
    places = dict(data["places"], line=data["helpers"]["marks"])
    always = [b for b in can if b["place"] not in places]
    choices = []
    for place, count in places.items():
        there = [b for b in can if b["place"] == place]
        choices.append(list(itertools.combinations(there, min(count, len(there)))))
    return max((always + list(itertools.chain(*pick)) for pick in itertools.product(*choices)),
               key=lambda bonuses: blows(data, name, bonuses, "best", slow, friends))


class Strength:
    """Blows a minute for each Class, stage and build, worked out once."""

    def __init__(self, data):
        self.data, self.known = data, {}

    def of(self, name, stage, build, friends=False, slow=False):
        key = (name, stage, build, friends, slow)
        if key not in self.known:
            bonuses = (best(self.data, name, stage, friends, slow) if build == "best"
                       else normal(self.data, name, stage) if build == "normal" else [])
            self.known[key] = blows(self.data, name, bonuses, build if build == "best" else "normal", slow, friends)
        return self.known[key]

    def minutes(self, boss, build="normal", players=1, name=None):
        """Without a Class: the average of all four in a normal build, the strongest one in the best build."""
        stage = boss.get("weapon_of", boss["stage"])
        friends = players > 1 and build == "best"
        each = [self.of(c, stage, build, friends) for c in ([name] if name else self.data["classes"])]
        if build == "best" and name is None:
            each.append(self.of("Steel", stage, build, friends, slow=True))
        one = max(each) if build == "best" else sum(each) / len(each)
        double = 1 + boss.get("double", 0) / 100
        weapon = self.data["stages"][stage - 1]["weapon"]
        health = boss["health"] * self.data["fight"]["players"][players - 1]
        return health / (one * weapon * double * players)

    def learner(self, boss):
        return self.minutes(boss) * 100 / self.data["fight"]["learner"]


def check(data):
    """Everything that is wrong with the numbers themselves."""
    faults, power, limits = [], Strength(data), data["limits"]
    for boss in data["bosses"]:
        for players in range(1, len(data["fight"]["players"]) + 1):
            time = power.minutes(boss, "best", players)
            if time < limits["shortest"]:
                faults.append(f"too short: {boss['name']}, best build, {players} player(s): {time:.2f} minutes")
        for name in data["classes"]:
            time = power.minutes(boss, name=name) * data["modes"]["Very Hard"] / 100
            if time > limits["longest"]:
                faults.append(f"too long: {boss['name']}, normal build, {name}, Very Hard: {time:.1f} minutes")
        if power.learner(boss) > limits["longest"]:
            faults.append(f"too long: {boss['name']}, somebody still learning: {power.learner(boss):.1f} minutes")
    for stage in range(1, len(data["stages"]) + 1):
        for build in ("normal", "best"):
            all_four = {c: power.of(c, stage, build) for c in data["classes"]}
            strong, weak = max(all_four, key=all_four.get), min(all_four, key=all_four.get)
            if all_four[strong] > all_four[weak] * limits["classes_apart"]:
                faults.append(f"Classes too far apart: stage {stage}, {build}: {strong} is "
                              f"{all_four[strong] / all_four[weak]:.2f} times {weak}")
    main = [b for b in data["bosses"] if b.get("main")]
    for before, after in zip(main, main[1:]):
        if after["health"] < before["health"]:
            faults.append(f"out of order: {after['name']} has less health than {before['name']}")
    for small in data["mini_bosses"]:
        there = [b for b in data["bosses"] if b["stage"] == small["stage"]]  # stage 1 has no main boss
        third = max(b["health"] for b in [b for b in there if b.get("main")] or there) / 3
        if not 0.8 * third <= small["health"] <= 1.1 * third:
            faults.append(f"not a third: {small['name']} has {small['health']}, a third of its stage's boss is {third:.0f}")
    return faults


def number(text):
    return int(text.replace(",", ""))


def read_sheets():
    return {p.name: p.read_text(encoding="utf-8") for p in SHEETS.glob("*.md")}


def sheet_faults(data, sheets):
    """Every number that a sheet says a second time must be the one in the table."""
    faults = []
    heads = {}
    for text in sheets.values():
        for name, health in re.findall(r"^### (.+?) · .*?([\d,]+) health", text, re.M):
            heads[name] = number(health)
    stages = {}
    for line in sheets["weapons-and-rarity.md"].splitlines():
        cells = [c.strip() for c in line.strip("| ").split("|")]
        if len(cells) == 11 and re.match(r"[1-8] ", cells[0]):
            stages[int(cells[0][0])] = cells
    if len(stages) != len(data["stages"]):
        faults.append("weapons-and-rarity.md: the table of the eight stages was not found")
    in_line, alone, power = {}, {}, Strength(data)
    for s in data["stages"]:
        cells = stages.get(s["stage"])
        if not cells:
            continue
        said = [number(cells[2]), number(cells[3]), number(cells[4]), number(cells[7]), number(cells[8].split()[0])]
        if said != [s[k] for k in ("health", "armour", "hit", "weapon", "mob")]:
            faults.append(f"weapons-and-rarity.md: stage {s['stage']} has other numbers than balance.json")
        if cells[1] != "none":
            in_line[cells[1]] = number(cells[9])
            alone[cells[1]] = float(cells[10].split()[0])
    for boss in data["bosses"]:
        said = [h[boss["name"]] for h in (heads, in_line) if boss["name"] in h]
        if not said:
            faults.append(f"{boss['name']}: no sheet says its health")
        for health in said:
            if health != boss["health"]:
                faults.append(f"{boss['name']}: a sheet says {health}, balance.json {boss['health']}")
        time = round(power.minutes(boss), 1)
        if alone.get(boss["name"], time) != time:
            faults.append(f"{boss['name']}: weapons-and-rarity.md says {alone[boss['name']]} minutes alone, calculated {time}")
    for name in heads:
        if name not in [b["name"] for b in data["bosses"]]:
            faults.append(f"{name}: has a health in a sheet and is not in balance.json")
    everything = "\n".join(sheets[n] for n in ("mobs.md", "more-bosses-and-events.md", "boss-fights.md"))
    for small in data["mini_bosses"]:
        lines = [line for line in everything.splitlines() if line.startswith("|") and small["name"] in line.split("|", 3)[1] + line.split("|", 3)[2]]
        if not any(re.search(rf"(?<![\d,]){small['health']:,}(?![\d,])", line) for line in lines):
            faults.append(f"{small['name']}: its line does not say {small['health']:,}")
    return faults


def rows_under(text, *heads):
    """The rows of every table whose heading has all of these words, each as a dictionary."""
    found, head = [], None
    for line in text.splitlines():
        if not line.startswith("|"):
            head = None
            continue
        cells = [c.strip().replace("**", "") for c in line.strip().strip("|").split("|")]
        if head is None:
            head = cells
        elif not set(cells[0]) <= set("-:") and all(h in head for h in heads):
            found.append(dict(zip(head, cells)))
    return found


def weapon_faults(data, sheets):
    """Each weapon in a table with a 'Trick, %' must do what its Class does in its stage, a tenth more or less."""
    faults = []
    expected = data["land_weapons"]
    seen = set()
    for name, text in sheets.items():
        for row in rows_under(text, "Weapon", "Trick, %"):
            who = f"{name}: {row['Weapon']}"
            kind, stage = row["Class, stage"].split()
            bodies, _, uses = row["Uses a second"].rpartition(" × ")
            uses, start, rest = float(uses), float(row["Start"]), float(row["Rest"])
            whole = start + rest + (0 if row["Hit"] == "flies" else float(row["Hit"]))
            if abs(whole - 1 / uses) > 0.021:
                faults.append(f"{who}: start, hit and rest are {whole:.2f} s, but {uses} uses a second are {1 / uses:.2f}")
            role = expected.get(row["Weapon"])
            if role:
                wanted_class = "Flock" if role in ("Helper", "Line") else role
                if (kind, stage) != (wanted_class, "2") or row["Weapon"] in seen:
                    faults.append(f"{who}: expected one row of {wanted_class} 2")
                seen.add(row["Weapon"])
            # A Line replaces the baton. A summoned Helper has its own share of Flock damage.
            helper = kind == "Flock" and role != "Line"
            strength = data["helpers"]["strength"] if helper else data["classes"][kind]["strength"]
            wanted = data["stages"][int(stage) - 1]["weapon"] * data["fight"]["uses_a_second"] * strength / 100
            does = float(row["Damage"]) * int(bodies or 1) * uses * (1 + float(row["Trick, %"]) / 100)
            if not 0.9 <= does / wanted <= 1.1:
                faults.append(f"{who}: does {does:.1f} a second, its Class and stage {wanted:.1f}")
    faults.extend(f"{weapon}: missing from weapon tables" for weapon in sorted(expected.keys() - seen))
    return faults


SIZES = {"swarm": 0.25, "small": 0.5, "usual": 1, "large": 2}


def attack_faults(who, stage, warning, damage):
    """A blow is the stage's normal one, a heavy one twice that, or a small one of at most half. Each has its warning."""
    hit, faults = stage["hit"], []
    for said in re.findall(r"(heavy )?(\d+)", damage):
        size, least = int(said[1]), 0.8 if said[0] else 0.5
        if size != hit * 2 if said[0] else size != hit and size > hit / 2:
            faults.append(f"{who}: a hit of {said[0]}{size}, but stage {stage['stage']} has {hit} and heavy {hit * 2}")
        if max(map(float, re.findall(r"[\d.]+", warning) or [0])) < least:
            faults.append(f"{who}: a warning of {warning} is too short, at least {least} s")
    return faults


def dunes_faults(data, sheets):
    """The Dunes table gives health per body and may have two warnings in one cell."""
    faults, seen = [], set()
    stage = data["stages"][1]
    for row in rows_under(sheets["first-lands-mobs.md"], "Mob", "Moves by", "Health (hits of 10)", "Hit", "Warning, s"):
        name = row["Mob"]
        if name not in data["dunes"]:
            continue
        if name in seen:
            faults.append(f"{name}: duplicate Dunes row")
        seen.add(name)
        size, power = data["dunes"][name]
        if size == "harmless":
            if not row["Health (hits of 10)"].startswith("none") or row["Hit"] != "none" or row["Its attack"] != "None":
                faults.append(f"{name}: harmless escort must have no health or attack")
            continue
        health = int(stage["mob"] * SIZES[size])
        if not row["Health (hits of 10)"].startswith(f"{health} ({health // 10})"):
            faults.append(f"{name}: expected {health} health per body")
        hit = ("heavy " if power == 2 else "") + str(stage["hit"] * power)
        if row["Hit"] != hit:
            faults.append(f"{name}: expected {hit} damage")
        for warning in row["Warning, s"].split(", then "):
            faults += attack_faults(name, stage, warning, hit)
    faults.extend(f"{name}: missing from Dunes table" for name in sorted(data["dunes"].keys() - seen))
    return faults


def mob_faults(data, sheets):
    faults = dunes_faults(data, sheets)
    stage_of = {b["name"].lower(): b["stage"] for b in data["bosses"] + data["mini_bosses"]}
    for name, text in sheets.items():
        for row in rows_under(text, "Mob", "Size", "Health", "Hit", "Warning, s"):
            who, stage = f"{name}: {row['Mob']}", data["stages"][int(row["Stage"]) - 1]
            if row["Size"] not in SIZES:
                faults.append(f"{who}: no such size: {row['Size']}")
            elif number(row["Health"]) != int(stage["mob"] * SIZES[row["Size"]] + 0.5):
                faults.append(f"{who}: {row['Health']} health, but {row['Size']} in stage {row['Stage']} is "
                              f"{int(stage['mob'] * SIZES[row['Size']] + 0.5)}")
            faults += attack_faults(who, stage, row["Warning, s"], row["Hit"])
        for row in rows_under(text, "Boss", "Attack", "Warning, s", "Damage"):
            who = f"{name}: {row['Boss']}, {row['Attack']}"
            stage = stage_of.get(row["Boss"].lower())
            faults += attack_faults(who, data["stages"][stage - 1], row["Warning, s"], row["Damage"]) if stage else [f"{who}: no such boss"]
        for row in rows_under(text, "Trap", "To you", "To Mobs", "Warning, s"):
            who, stage = f"{name}: {row['Trap']}", data["stages"][int(row["Stage"]) - 1]
            faults += attack_faults(who, stage, row["Warning, s"], re.sub(r"(\d+).*", r"\1", row["To you"]))
            if row["To Mobs"] != "none" and int(row["To Mobs"]) / stage["weapon"] not in (0.5, 1, 1.5, 2, 3, 4, 5):
                faults.append(f"{who}: {row['To Mobs']} to Mobs is not so many blows of the stage's weapon ({stage['weapon']})")
        for head in ("Of 100 catches", "Of 100 times"):
            for table in re.findall(rf"^\| {head} \|.*\n\|[-|]+\n((?:\|.*\n)+)", text, re.M):
                total = sum(int(line.split("|")[1]) for line in table.splitlines())
                if total != 100:
                    faults.append(f"{name}: '{head}' adds up to {total}")
    return faults


def pair_faults(data, sheets):
    """Every boss has its attacks in numbers, and its pair for Very Hard is two of them, with times that add up."""
    faults, warned, paired = [], {}, set()
    for text in sheets.values():
        for row in rows_under(text, "Boss", "Attack", "Warning, s", "Damage"):
            warned[row["Boss"], row["Attack"]] = max(map(float, re.findall(r"[\d.]+", row["Warning, s"]) or [0]))
    for name, text in sheets.items():
        for row in rows_under(text, "Boss", "First", "Second", "Second begins after, s", "Hits at, s", "Where both miss you"):
            boss, first, second = row["Boss"], row["First"], row["Second"]
            who, after = f"{name}: the pair of {boss}", float(row["Second begins after, s"])
            unknown = [a for a in (first, second) if (boss, a) not in warned]
            if boss in paired:
                faults.append(f"{who}: there are two")
            paired.add(boss)
            if unknown or first == second:
                faults.append(f"{who}: not two of its attacks: {', '.join(unknown) or first}")
                continue
            if not 0 <= after <= max(1, warned[boss, first]):
                faults.append(f"{who}: {after} s is too late for the second to begin")
            hits = f"{warned[boss, first]:.1f} and {after + warned[boss, second]:.1f}"
            if row["Hits at, s"] != hits:
                faults.append(f"{who}: hits at {row['Hits at, s']}, but its warnings say {hits}")
            if not row["Where both miss you"]:
                faults.append(f"{who}: no place that is safe")
    for boss in data["bosses"]:
        if not any(name == boss["name"] for name, _ in warned):
            faults.append(f"{boss['name']}: no table of its attacks")
        if boss["name"] not in paired and not boss.get("no_pair"):
            faults.append(f"{boss['name']}: no pair for Very Hard")
    return faults


def table(head, rows):
    return "\n".join(["| " + " | ".join(head) + " |", "|" + "---|" * len(head)]
                     + ["| " + " | ".join(str(c) for c in row) + " |" for row in rows])


def tables(data):
    power, classes = Strength(data), list(data["classes"])
    out = {}

    def second(name, s, build):
        return round(power.of(name, s["stage"], build) * s["weapon"] / 60, 1 if s["weapon"] < 100 else 0)

    rows = []
    for s in data["stages"]:
        cells = [f"{second(c, s, 'bare'):g} · {second(c, s, 'normal'):g} · **{second(c, s, 'best'):g}**" for c in classes]
        rows.append([s["stage"], s["weapon"], *cells])
    out["damage"] = table(["Stage", "Weapon", *classes], rows)

    rows = []
    for b in data["bosses"]:
        times = [f"{power.minutes(b, players=p):.1f}" for p in (1, 2, 3, 4)]
        quick = [f"{power.minutes(b, 'best', p):.1f}" for p in (1, 2, 3, 4)]
        was = f"{b['was']:,}" if "was" in b else "–"
        rows.append([f"**{b['name']}**" if b.get("main") else b["name"], b["stage"], was, f"{b['health']:,}",
                     " · ".join(times), " · ".join(quick), f"{power.learner(b):.1f}",
                     f"{power.minutes(b) * data['modes']['Hardest'] / 100:.1f}"])
    out["bosses"] = table(["Boss", "Stage", "Health before", "Health now", "Normal build, 1 · 2 · 3 · 4 players",
                           "Best build, 1 · 2 · 3 · 4 players", "Still learning, alone", "Normal build alone, Hardest"], rows)

    out["mini"] = table(["Mini boss", "Stage", "Health before", "Health now", "Normal build, alone"],
                        [[b["name"], b["stage"], f"{b['was']:,}" if "was" in b else "–", f"{b['health']:,}",
                          f"{power.minutes(b) * 60:.0f} s"] for b in data["mini_bosses"]])

    rows = []
    for s in data["stages"]:
        hits = [math.ceil(s["mob"] / (s["weapon"] * data["classes"][c]["strength"] / 100) - 1e-9) for c in classes]
        strong = 1 + add([b for b in best(data, "Steel", s["stage"]) if "more" in b], "more") / 100
        rows.append([s["stage"], s["mob"], *hits, math.ceil(s["mob"] / (s["weapon"] * strong) - 1e-9)])
    out["mobs"] = table(["Stage", "Health", *classes[:3], "Flock's baton", "Steel, best build"], rows)

    rows = []
    for c in classes:
        bonuses = best(data, c, 8)
        full = blows(data, c, bonuses, "best")
        parts = []
        for b in bonuses:
            loses = 100 * (1 - blows(data, c, [x for x in bonuses if x is not b], "best") / full)
            if loses >= 0.5:
                parts.append((loses, b["name"]))
        parts.sort(key=lambda p: -p[0])
        rows.append([c, f"{full / power.of(c, 8, 'bare'):.2f} times", ", ".join(f"{n} {v:.0f}" for v, n in parts)])
    out["parts"] = table(["Class, stage 8", "Best against no bonus", "What you lose without it, in %"], rows)

    slow = [[s, f"{100 * (power.of('Steel', s, 'normal', slow=True) / power.of('Steel', s, 'normal') - 1):.0f}%",
             f"{100 * (power.of('Steel', s, 'best', slow=True) / power.of('Steel', s, 'best') - 1):.0f}%"] for s in (2, 5, 8)]
    out["slow"] = table(["Stage", "Normal build", "Best build"], slow)
    return out


def written(text, parts):
    for name, part in parts.items():
        text, count = re.subn(rf"(<!-- {name} -->\n).*?(<!-- /{name} -->)", lambda m: m[1] + part + "\n" + m[2], text, flags=re.S)
        if count != 1:
            raise SystemExit(f"balance.md: the place for the table '{name}' is there {count} times")
    return text


def main():
    sys.stdout.reconfigure(encoding="utf-8")
    data = load()
    text = SHEET.read_text(encoding="utf-8")
    new = written(text, tables(data))
    if "--write" in sys.argv:
        SHEET.write_text(new, encoding="utf-8", newline="\n")
        text = new
    sheets = read_sheets()
    faults = check(data) + sheet_faults(data, sheets) + weapon_faults(data, sheets) + mob_faults(data, sheets) + pair_faults(data, sheets)
    if text != new:
        faults.append("balance.md: its tables are old. Run python tools/balance.py --write")
    for fault in faults:
        print(fault)
    counted = [sum(len(rows_under(text, *heads)) for text in sheets.values())
               for heads in (("Weapon", "Trick, %"), ("Mob", "Size", "Health"), ("Boss", "Attack", "Damage"), ("Trap", "To Mobs"))]
    print(f"{len(data['bosses'])} bosses, {len(data['mini_bosses'])} mini bosses, {len(data['bonuses'])} bonuses, "
          f"{counted[0]} weapons, {counted[1] + len(data['dunes'])} Mobs, {counted[2]} attacks of bosses, "
          f"{counted[3]} traps: {len(faults)} problem(s)")
    return 1 if faults else 0


if __name__ == "__main__":
    sys.exit(main())
