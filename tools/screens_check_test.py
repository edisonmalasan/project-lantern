"""Proves that every check in screens_check.py can fail: breaks one thing at a time in a copy held in memory.

  python tools/screens_check_test.py
"""
import sys

sys.dont_write_bytecode = True
import screens_check as check  # noqa: E402

KEY_END, PLACE_END = "<!-- /keys -->", "<!-- /places -->"


def add_key(row):
    return lambda text: text.replace(KEY_END, f"| {row} | 1 |\n{KEY_END}")


def add_place(row):
    return lambda text: text.replace(PLACE_END, f"| {row} | 1 |\n{PLACE_END}")


def add_sketch(*lines):
    return lambda text: text + "\n```\n" + "\n".join(lines) + "\n```\n"


BREAKS = {
    "a second job for a key": (add_key("Whistle | C | - in the menu | W"), "keyboard, W: C is"),
    "a second job for a held button": (add_key("Whistle | - no | hold DP up | T"), "controller, T: DP up is"),
    "a second job for a number": (add_key("Whistle | 4 | - no | B"), "keyboard, B: 4 is"),
    "a plain key beside a tap": (add_key("Whistle | R | - no | V"), "keyboard, V: R is"),
    "LB pressed where it opens the ring": (add_key("Whistle | - no | hold LB | V"), "LB opens the ring"),
    "a held key that already does something": (add_key("Whistle | Shift+Left mouse | - no | S"), "holds Left Shift"),
    "no way with a controller": (add_key("Whistle | F9 | | W"), "no way with the controller"),
    "a way left out without a reason": (add_key("Whistle | F9 | - | W"), "no way with the controller"),
    "no button at all": (add_key("Whistle | - no | - no | W"), "no button at all"),
    "a situation nobody knows": (add_key("Whistle | F9 | - no | Q"), "unknown situation"),
    "two places that overlap": (add_place("Note | 500 | 90 | 600 | 200"), "'Note' overlap"),
    "a place outside the screen": (add_place("Note | 1900 | 500 | 1950 | 600"), "not on the screen"),
    "a sketch too wide": (add_sketch("x" * 83), "83 letters wide"),
    "a sketch too long": (add_sketch(*["|" + " " * 62 + "|"] * 29), "29 rows"),
    "a crooked sketch": (add_sketch("|" + " " * 62 + "|", "|" + " " * 61 + "|"), "not straight"),
    "a lost table": (lambda text: text.replace("<!-- keys -->", ""), "a table is missing"),
}

if __name__ == "__main__":
    sheet = check.SHEET.read_text(encoding="utf-8")
    wrong = [f"the sheet itself: {fault}" for fault in check.check(sheet)[0]]
    for name, (spoil, expected) in BREAKS.items():
        broken = spoil(sheet)
        if broken == sheet or not any(expected in fault for fault in check.check(broken)[0]):
            wrong.append(f"not found: {name}")
    print(*wrong, sep="\n", end="\n" if wrong else "")
    print(f"{len(BREAKS) - sum(w.startswith('not') for w in wrong)} of {len(BREAKS)} broken copies were found")
    sys.exit(1 if wrong else 0)
