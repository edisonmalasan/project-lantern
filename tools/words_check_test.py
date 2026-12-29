"""Proves that words_check.py can fail: each case breaks one line of a sheet or of the rules in memory. Needs only Python.

  python tools/words_check_test.py

Exit code 0: the sheets are sound and every broken copy was caught. 1: otherwise.
"""
import sys

import words_check

# Where, what to change, into what, and a part of the complaint that must follow.
SHEET, RULE, OTHER = "sheet", "rule", "other"
CASES = [
    (SHEET, "| `item.bone` | Bone |", "| `item.bone` | Bones |", "the item Bone (Bone) has no name"),
    (SHEET, "| `item.jelly` | Jelly | What is left of a Gulp. It still wobbles. |", "| `item.jelly` | Jelly | |",
     "item.jelly has no .card"),
    (SHEET, "| Hold: a flame sticks to a wall. Hit it, and it jumps. |", "| |", "item.pocket_candle is a weapon without a .trick"),
    (SHEET, "| `mob.gulp` |", "| `mob.gulb` |", "MobKind.Gulp has no mob.gulp"),
    (SHEET, "| `object.fir` |", "| `object.pine` |", "ObjectKind.Fir has no object.fir"),
    (SHEET, "| `refuse.tickets` |", "| `refuse.ticket` |", "Refusal.TooFewTickets wants refuse.tickets"),
    (SHEET, "| `home.bun` |", "| `home.bum` |", "HomeResult.Bun wants home.bun"),
    (SHEET, "| `home.bun` |", "| `home.ghost` |", "home.ghost has two texts"),
    (SHEET, "| Give Peg the bun first. |", "| Give Peg the bun first, for Peg has waited such a long, long time. |",
     "home.bun can be"),
    (SHEET, "| {resident} lives here |", "| {resident} lives with {resident} |", "room.lives has the same bracket twice"),
    (RULE, "TooFewTickets = 28", "TooFewTickets = 28, TooLate = 29", "Refusal.TooLate is new"),
    (RULE, 'new Item(ItemKind.Bone, "Bone"', 'new Item(ItemKind.Bone, "Old bone"', "the item Old bone (Bone) has no name"),
    (RULE, "enum MobKind", "enum KindOfMob", "the rules have no MobKind"),
    (OTHER, "", "Then show `home.nowhere`.", "speaks of home.nowhere"),
]


def main():
    sheets, code = words_check.read_words(), words_check.read_rules()
    wrong = words_check.problems(sheets, code, words_check.read_others())[0]
    for line in wrong:
        print(f"the sheets are not sound: {line}")
    missed = 0
    for where, old, new, complaint in CASES:
        broken, rules, others = dict(sheets), code, []
        if where == SHEET:
            home = [name for name, text in sheets.items() if old in text]
            if home:
                broken[home[0]] = sheets[home[0]].replace(old, new, 1)
        elif where == RULE:
            rules = code.replace(old, new, 1)
        else:
            others = [("a sheet", new)]
        if (broken, rules, others) == (sheets, code, []):
            print(f"nothing to change any more: {old}")
            missed += 1
        elif not any(complaint in line for line in words_check.problems(broken, rules, others)[0]):
            print(f"not caught: {complaint}")
            missed += 1
    print(f"{len(CASES) - missed} of {len(CASES)} broken copies were caught")
    return 1 if wrong or missed else 0


if __name__ == "__main__":
    sys.stdout.reconfigure(encoding="utf-8")
    sys.exit(main())
