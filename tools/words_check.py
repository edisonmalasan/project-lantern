"""Checks that what the rules can say has a line that a player can read. Needs only Python.

  python tools/words_check.py                       checks the rules of this copy
  python tools/words_check.py --ref origin/BRANCH   checks the rules of another branch against the sheets of this copy

The words are the tables in docs/sandbox/words-step-1.md, -2, -3 and words-later.md. The rules are read as text from
game/Assets/Lantern/Rules.

It finds: a thing, Mob or object without a name or a card, a weapon without its trick, a new member of the lists in
SAYS that nobody has given a line, a key in SAYS or in another sheet that the word sheets do not have, a key that
stands there twice with two texts, a text with the same bracket twice, and a text over 60 characters.

A new member of one of those lists: write its line into a sheet and its key into SAYS below. If a player sees nothing
of it, write there why, beginning with "-".

Exit code 0: no problem. 1: at least one, each on a line of its own.
It cannot show that a line is true, or that the screens use it.
"""
import argparse
import pathlib
import re
import subprocess
import sys

ROOT = pathlib.Path(__file__).resolve().parent.parent
RULES = "game/Assets/Lantern/Rules"
SHEETS = ["words-step-1", "words-step-2", "words-step-3", "words-later"]
KEY = r"[a-z_0-9]+(?:\.[a-z_0-9]+)+"
MOST = 60
BALLOON = 70  # what Crumb says at "What now?" may take two lines: words-step-2.md
# The longest thing that can stand in a bracket. Everything else counts as four figures.
LONGEST = {"name": 16, "keeper": 16, "item": 22, "get": 22, "resident": 5, "mob": 18, "boss": 16, "colour": 12,
           "place": 17, "rarity": 13, "class": 5, "set": 11, "station": 9, "way": 13, "thing": 5, "other": 5,
           "played": 17, "when": 11, "pack": 24, "file": 16, "column": 12, "reason": 26, "time": 4}

# What a player reads for each member of these lists of the rules. "-" and a reason: no words.
SAYS = {
    "Refusal": {
        "None": "- it may", "NothingThere": "- you see it", "AlreadyAnswered": "- answered before",
        "TooFast": "- only a game that asks too often", "NotYet": "- the picture shows it, but for refuse.potion_wait",
        "CannotBeUsedUp": "- no screen offers it",
        "TooFar": "refuse.too_far",
        "Protected": "refuse.protected refuse.protected.wall refuse.protected.under refuse.plot refuse.first_lamp refuse.home",
        "PickTooWeak": "refuse.pick_too_weak refuse.tool_weak refuse.clear_ice", "Taken": "refuse.taken",
        "NothingToHoldOn": "refuse.nothing_to_hold_on refuse.wall_beside", "SomebodyThere": "refuse.somebody_there",
        "CannotBePlaced": "refuse.cannot_be_placed", "Changed": "refuse.changed refuse.chest_taken refuse.make_faster",
        "NotEmpty": "refuse.chest_not_empty", "NotInTheBag": "refuse.no_more", "NoRoom": "refuse.bag_full refuse.chest_full",
        "HoldsNoThread": "refuse.thread_hold", "NotNeeded": "refuse.health_full refuse.letter_named refuse.letter_none",
        "TakenAlready": "refuse.taken_already", "HasEnough": "refuse.flame_limit", "WallThere": "refuse.wall_there",
        "NoLight": "refuse.no_light", "ShopShut": "refuse.shop_hit refuse.stall_gone", "TooFewCoins": "refuse.coins",
        "SoldOut": "refuse.sold_out", "NotForSale": "refuse.sell_nothing", "StallProtected": "refuse.protected.stall",
        "TooFewTickets": "refuse.tickets"},
    "HitRefusal": {
        **dict.fromkeys(["None", "UnknownUse", "AlreadyHit", "NotCarried", "TooOften", "TooFar", "NothingThere", "TooLate",
                         "NotTurned", "Guarded", "HeldFast"], "- the picture shows it"),
        "NoLight": "refuse.no_light"},
    "ThreadRefusal": {
        "None": "- it may", "NothingThere": "- you see it", "AlreadyAnswered": "- answered before",
        "DoesNotHold": "refuse.thread_hold", "Loose": "refuse.thread_loose", "TooFar": "refuse.too_far",
        "Covered": "refuse.thread_covered"},
    "HomeResult": {
        "None": "- nothing to say", "Arrived": "- you are there", "Cancelled": "- you let go", "Lamp": "help.last_lamp_filling",
        "Retry": "home.retry", "Heal": "home.heal", "Thread": "home.thread", "Ghost": "home.ghost", "Changed": "home.changed",
        "Blocked": "home.blocked", "Boss": "refuse.boss_awake", "Night": "home.night", "Hit": "map.hit", "Fight": "home.fight",
        "Bun": "home.bun", "Letter": "home.letter", "Rested": "bed.mine", "NoBed": "bed.missing", "Bed": "help.bed_filling", "MissedBed": "bed.missed"},
    "HomeSign": dict.fromkeys(["Clear", "Lamp", "Bed"], "- a sign over the friend"),
    "NoSale": {
        "None": "- it may", "Favourite": "refuse.favourite", "Quest": "refuse.sell_quest", "Boss": "refuse.sell_boss",
        "Ground": "refuse.sell_ground", "TooLittle": "refuse.sell_little", "Ticket": "refuse.sell_ticket"},
    "ShopClosed": {
        "None": "- it is open", "Chose": "- you shut it", "Hit": "refuse.shop_hit", "ResidentHit": "refuse.shop_hit",
        "SentHome": "- they go before your eyes", "Fell": "refuse.shop_hit", "Away": "- you walked away"},
    "NightWaitReason": {
        "None": "- it opens", "WaitFloor": "night.wait_floor", "WaitAir": "night.wait_air", "WaitBuilt": "night.wait_built",
        "WaitBoss": "night.wait_boss"},
    "NightNoticeKind": {
        "Warning": "night.warn_left night.warn_right", "BlockedAtWarning": "night.no_stall_left night.no_stall_right",
        "BlockedAtDim": "night.no_stall_left night.no_stall_here", "Opened": "night.start_left night.start_right",
        "FirstCross": "night.cross", "Dawn": "night.dawn night.dawn.one night.dawn.none"},
    "JoinRefusal": {
        "None": "- they may", "OtherVersion": "join.version", "AlreadyHere": "join.already_here",
        "CharacterUnreadable": "join.unreadable"},
    "SaveRefusal": {
        "NotThere": "load.failed", "Damaged": "load.none_good", "NewerGame": "load.world_newer load.character_newer",
        "SavedElsewhere": "save.elsewhere", "OpenElsewhere": "load.in_use load.character_in_use",
        "Visitor": "- the Host's own business", "VisitNotSaved": "- it tries again by itself"},
    "OpenedAs": {
        "Fine": "- nothing to say", "LastSaveCutOff": "load.spare.do", "OlderCopy": "load.world_spare load.character_spare"},
    "WorldSessionEnd": {
        "None": "- it goes on", "Left": "- they left", "HostLeft": "end.host_left end.host_closed", "LineLost": "end.lost",
        "Refused": "join.version", "CannotOpen": "load.failed"},
    "LandKind": {
        "None": "- no land", "Caverns": "place.caverns", "LongMeadow": "place.long_meadow", "SunkCity": "place.sunk_city",
        "OpenSky": "place.open_sky", "Whitewood": "place.whitewood", "SingingDunes": "place.singing_dunes"},
    "AdviceLine": {
        "Room": "now.room now.room.plain", "Forge": "now.forge_2 now.forge_2.plain",
        "OldHush": "now.old_hush now.old_hush.plain now.old_hush.help",
        "RingingWood": "now.ringing_wood now.ringing_wood.plain", "Sandglass": "now.sandglass now.sandglass.plain",
        "AllTold": "now.all_told now.all_told.plain",
        "CaveUnderSnow": "now.all_told now.all_told.snow",
        "CaveUnderSand": "now.all_told now.all_told.sand"},
    "Rumour": {"GreatUncleGulp": "rumour.great_uncle_gulp", "NobodyHome": "rumour.nobody_home"},
    "SourceKind": {
        "Sold": "for.crumb_sells for.peg_sells", "Stall": "for.stall", "Pairs": "for.pairs", "Quest": "for.quest_bun",
        "Made": "for.made", "Gather": "- the thing it is taken from, by name", "Wild": "for.wild", "Ground": "for.dig",
        "MobOften": "for.often", "Boss": "for.beaten", "Pots": "for.pots", "Chests": "for.chests", "MobRare": "for.rare",
        "Start": "for.start", "PaintPot": "for.paint_pot"},
    "ResidentKind": {"None": "- nobody", "Crumb": "object.crumb crumb.wake crumb.no_room", "Peg": "object.peg peg.wake peg.no_room"},
    "BunStage": {
        "NotYet": "- no Quest yet", "Ready": "quest.bun.ask", "Warm": "quest.bun.where", "Cold": "quest.bun.cold",
        "Done": "quest.bun.done"},
    "PingWord": {"Here": "ping.here", "Come": "ping.come", "Wait": "ping.wait", "Help": "ping.help", "Look": "ping.look"},
    "PingAnswer": {"Set": "- you see it", "TooMany": "ping.too_many", "TooFar": "- no word", "NotThere": "- no word"},
    "BlockShape": {
        "Full": "shape.full", "RisesRight": "shape.rises_right", "RisesLeft": "shape.rises_left",
        "CeilingRisesRight": "shape.ceiling_right", "CeilingRisesLeft": "shape.ceiling_left", "Half": "shape.half",
        "Platform": "block.platform"},
    "WearKind": {
        "None": "- nothing", "Cage": "wear.brow", "Coat": "wear.coat", "Boots": "wear.boots", "Pick": "gear.tools",
        "Axe": "gear.tools", "Hammer": "gear.tools", "Accessory": "gear.accessories"},
    "ArmourSet": {"None": "- no set", "Lamplighter": "set.lamplighter set.lamplighter.rule"},
    "MaskShape": {"Wick": "mask.round", "Reed": "mask.long", "Tallow": "mask.wheel", "Glim": "mask.half"},
    "FlameShape": {"Wick": "fire.wild", "Reed": "fire.spire", "Tallow": "fire.mane", "Glim": "fire.comet"},
    "FlameColour": {"Gold": "flame.gold", "Green": "flame.green", "CandleWhite": "flame.white", "Blue": "flame.blue"},
    "MovedWhy": {
        "Woke": "- the screen fades", "GotUp": "friend.up", "Home": "- you are there", "Pushed": "- you see the ground come down"},
    "SaveSize": {"Small": "where.small", "Medium": "where.medium", "Large": "where.large"},
}
# Lists whose members have a key of their own name, such as mob.hill_ram. The value: members without words, and why.
NAMED = {
    "MobKind": ("mob", {"None": "no Mob"}),
    "ObjectKind": ("object", {"None": "no object", "Start": "never seen", "Crumb": "", "SpareFlame": "",
                              "StreetLamp": "the weapon has its name"}),
}
# Only in the rules so far, or only on paper for now: keys that other sheets speak of and the word sheets do not have.
OLD_KEYS = {
    "letter.one_first": "now refuse.letter_named", "letter.none_left": "now refuse.letter_none", "item.letter": "now item.map_letter",
    "refuse.peg_buys_nothing": "now shop.peg_only_sells", "night.wait_home": "never built",
    "item.ice": "the Block is the material: block.ice", "card.from_bag": "now card.wear_it",
}


def snake(name):
    return re.sub(r"(?<=[a-z0-9])(?=[A-Z0-9])", "_", name).lower()


def cells(line):
    return [cell.strip() for cell in re.sub(r"\\\|", "/", line).strip().strip("|").split("|")]


def read_sheets(texts):
    """All keys with their texts, and where a key stands twice."""
    words, wrong, head = {}, [], []

    def put(key, text, sheet, number):
        text = text.strip().strip("*").strip('"')
        text = re.sub(r"\s*\(2\)$", "", text)
        if key.endswith(".more") and text.startswith("`.more`:"):
            text = text[len("`.more`:"):].strip()
        if words.get(key, text) != text:
            wrong.append(f"{sheet}:{number}: {key} has two texts")
        words.setdefault(key, text)

    for sheet, text in texts.items():
        lines = text.splitlines()
        for number, line in enumerate(lines, 1):
            if not line.startswith("|"):
                head = []
                continue
            row = cells(line)
            if not head:
                head = row
                continue
            last = None
            for place, cell in enumerate(row):
                title = head[place] if place < len(head) else ""
                if title == "Key" and re.fullmatch(f"`{KEY}`", cell):
                    last = cell.strip("`")
                    if place + 1 < len(row):
                        put(last, row[place + 1], sheet, number)
                elif last and re.fullmatch(r"`\.[a-z_]+`", title) and cell:
                    ending = title.strip("`")
                    if cell.startswith("`.more`:"):
                        ending = ".more"
                    put(last + ending, cell, sheet, number)
    return words, wrong


def without_comments(code):
    return re.sub(r"//[^\n]*|/\*.*?\*/|\[[^\]\n]*\]", "", code, flags=re.S)


def members(code, name):
    """The members of an enum, or None if the rules do not have it."""
    found = re.search(rf"\benum {name}\b[^{{]*{{(.*?)}}", without_comments(code), re.S)
    return re.findall(r"([A-Z]\w*)\s*(?:=\s*[^,]+)?(?:,|$)", found[1].strip()) if found else None


def length(text):
    return len(re.sub(r"{(\w+)}", lambda bracket: "x" * LONGEST.get(bracket[1], 4), text))


def problems(sheets, code, others=()):
    words, wrong = read_sheets(sheets)
    unseen = []

    # Things: the name is what counts, for some keys are older than their name in the code.
    names = {words[key]: key for key in words if re.fullmatch(r"(item|block|wall|station)\.[a-z_0-9]+", key)}
    items = {}
    for kind, name, group in re.findall(r'new Item\(ItemKind\.(\w+), "([^"]+)", ItemGroup\.(\w+)', code):
        items[kind] = name
        key = names.get(name)
        if not key:
            wrong.append(f"the item {name} ({kind}) has no name in the sheets")
        elif not words.get(key + ".card"):
            wrong.append(f"{key} has no .card")
        elif group == "Weapon" and not words.get(key + ".trick"):
            wrong.append(f"{key} is a weapon without a .trick")
    if not items:
        wrong.append("the rules have no items: is Item.cs written in another way now?")

    for enum, (start, silent) in NAMED.items():
        kinds = members(code, enum)
        if kinds is None:
            wrong.append(f"the rules have no {enum}")
            continue
        for kind in kinds:
            key = f"{start}.{snake(kind)}"
            if kind not in silent and kind not in items and key not in words:
                wrong.append(f"{enum}.{kind} has no {key}")
            if start == "mob" and key in words and not words.get(key + ".card"):
                wrong.append(f"{key} has no .card")

    for enum, says in SAYS.items():
        kinds = members(code, enum)
        if kinds is None:
            unseen.append(enum)
        for kind in kinds or ():
            if kind not in says:
                wrong.append(f"{enum}.{kind} is new: write its line, and its key into SAYS in tools/words_check.py")
        for kind, keys in says.items():
            for key in [] if keys.startswith("-") else keys.split():
                if key not in words:
                    wrong.append(f"{enum}.{kind} wants {key}, and no sheet has it")

    for key, text in words.items():
        brackets = re.findall(r"{(\w+)}", text)
        if len(brackets) != len(set(brackets)):
            wrong.append(f"{key} has the same bracket twice")
        if length(text) > (BALLOON if re.match(r"(now|rumour)\.", key) else MOST):
            wrong.append(f"{key} can be {length(text)} characters long: {text}")

    # Another sheet may speak of a key only if a word sheet has it.
    starts = {key.split(".")[0] for key in words} - {"world", "end", "set"}
    for name, text in others:
        for key in sorted(set(re.findall(f"`({KEY})`", text))):
            if key.split(".")[0] in starts and key not in words and key not in OLD_KEYS \
                    and key.rsplit(".", 1)[1] not in ("cs", "md", "py", "png", "json", "mjs", "wav", "ogg"):
                wrong.append(f"{name} speaks of {key}, and no sheet has it")
    return wrong, unseen, len(words)


def read_rules(ref=None):
    if ref is None:
        return "\n".join(path.read_text(encoding="utf-8-sig") for path in sorted((ROOT / RULES).glob("*.cs")))
    git = ["git", "-C", str(ROOT)]
    listed = subprocess.run([*git, "ls-tree", "--name-only", ref, RULES + "/"], capture_output=True, text=True, check=True)
    files = [f"{ref}:{file}" for file in listed.stdout.split() if file.endswith(".cs")]
    read = subprocess.run([*git, "cat-file", "--batch"], input="\n".join(files), capture_output=True, encoding="utf-8", check=True)
    return read.stdout


def read_words():
    return {name: (ROOT / f"docs/sandbox/{name}.md").read_text(encoding="utf-8") for name in SHEETS}


def read_others():
    return [(path.stem, path.read_text(encoding="utf-8")) for path in sorted((ROOT / "docs/sandbox").glob("*.md"))
            if path.stem not in SHEETS]


def main():
    asked = argparse.ArgumentParser(description="Checks that what the rules can say has a line that a player can read.")
    asked.add_argument("--ref", help="read the rules of this branch or commit")
    ref = asked.parse_args().ref
    wrong, unseen, count = problems(read_words(), read_rules(ref), read_others())
    for line in wrong:
        print(line)
    if unseen:
        print(f"not in these rules yet, so only their keys were looked at: {', '.join(unseen)}")
    print(f"{count} keys, {len(wrong)} problems")
    return 1 if wrong else 0


if __name__ == "__main__":
    sys.stdout.reconfigure(encoding="utf-8")
    sys.exit(main())
