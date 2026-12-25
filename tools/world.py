"""Makes Worlds without Unity and draws them, to look at.

  python tools/world.py SEED                one World as a picture, in world-SEED.png in the folder you are in
  python tools/world.py SEED --text         the same as letters, on the screen
  python tools/world.py --check 1 100       makes the World of each of these seeds, and says how many failed a check

SEED is a number or any text, as a player would type it. The letters are those of docs/sandbox/first-world-maker.md.
"""
import os
import re
import struct
import subprocess
import sys
import zlib

import rules
import turns

PROJECT = rules.ROOT / "tools/rules/draw/DrawWorld.csproj"
SCALE = 4
COLOURS = {
    ".": (24, 26, 38), " ": (96, 130, 170), "#": (110, 112, 122), "E": (0, 0, 0), "=": (60, 40, 70), "t": (130, 90, 50),
    "w": (160, 116, 72), "b": (170, 80, 64), "G": (190, 225, 235),
    "v": (224, 168, 60), "r": (150, 128, 104), "s": (170, 150, 100), "h": (62, 66, 80), "i": (110, 170, 200),
    "-": (190, 140, 80), "S": (255, 255, 255), "L": (255, 240, 120), "o": (90, 240, 220), "c": (255, 120, 40),
    "F": (255, 80, 60), "p": (200, 110, 150), "T": (60, 130, 60), "H": (170, 170, 60), "B": (120, 100, 220),
    "f": (210, 210, 220), "m": (230, 130, 230), "g": (140, 255, 120), "P": (80, 200, 255), "W": (255, 0, 255),
    "d": (120, 84, 56), "C": (255, 170, 190),
    "n": (240, 246, 252), "z": (120, 140, 170), "I": (150, 200, 240), "a": (236, 204, 130), "u": (200, 140, 84),
    "A": (216, 180, 110), "U": (178, 116, 66), "j": (200, 236, 250),
}


def make(*arguments):
    settings = {"DOTNET_CLI_TELEMETRY_OPTOUT": "1", "DOTNET_NOLOGO": "1", "DOTNET_CLI_UI_LANGUAGE": "en",
                "MSBUILDDISABLENODEREUSE": "1", "UseSharedCompilation": "false"}
    command = [rules.dotnet(), "run", "--project", str(PROJECT), "-c", "Release", "--", *arguments]
    with turns.mine("making Worlds"):
        return subprocess.run(command, env={**os.environ, **settings}, capture_output=True, text=True, encoding="utf-8")


def with_sky(text):
    """Air that nothing covers becomes a space, so that the picture shows it as sky."""
    rows = [list(line) for line in text.split()]
    for x in range(len(rows[0])):
        for row in rows:
            if row[x] not in ".TSLHgo":
                break
            if row[x] == ".":
                row[x] = " "
    return rows


def write_png(path, rows):
    lines = b"".join((b"\0" + b"".join(bytes(COLOURS[letter]) * SCALE for letter in row)) * SCALE for row in rows)

    def part(name, data):
        return struct.pack(">I", len(data)) + name + data + struct.pack(">I", zlib.crc32(name + data))

    with open(path, "wb") as file:
        file.write(b"\x89PNG\r\n\x1a\n"
                   + part(b"IHDR", struct.pack(">IIBBBBB", len(rows[0]) * SCALE, len(rows) * SCALE, 8, 2, 0, 0, 0))
                   + part(b"IDAT", zlib.compress(lines, 9)) + part(b"IEND", b""))


def main():
    if len(sys.argv) == 4 and sys.argv[1] == "--check":
        made = make("check", *sys.argv[2:])
        print(made.stdout + made.stderr, end="")
        sys.exit(made.returncode)
    if len(sys.argv) not in (2, 3) or sys.argv[1].startswith("-") or sys.argv[2:] not in ([], ["--text"]):
        sys.exit(__doc__)
    if not sys.argv[1].strip(" "):
        sys.exit("That is no seed: type a number or any text.")
    made = make("draw", sys.argv[1])
    print(made.stderr, end="", file=sys.stderr)
    if made.returncode:
        sys.exit(made.stdout + "No World.")
    if sys.argv[2:]:
        print(made.stdout, end="")
        return
    path = os.path.abspath(f"world-{re.sub('[^A-Za-z0-9]+', '-', sys.argv[1])}.png")
    write_png(path, with_sky(made.stdout))
    print(path)


if __name__ == "__main__":
    main()
