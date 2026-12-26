"""The single sounds of the first evening in the World: one short file each, and one list that says when each plays.

    python tools/first_world_sounds.py make     # the clips, docs/sounds/first-world.json and the tables in first-world.md
    python tools/first_world_sounds.py check    # files, list and page agree; lengths, peaks, loudness, silent ends, sizes
    python tools/first_world_sounds.py compare  # how far apart they are, and digging and placing at full speed

Most come from compose_world_sounds.py, just as they are in the listening files but not raised. What was still missing is
made here. Seeds are fixed. Nothing goes into the Unity project. Needs numpy. What it is for: docs/sounds/first-world.md.
"""

import argparse
import io
import json
import re
import sys
import wave
from pathlib import Path

import numpy as np

import compose_world_sounds as world
from compose_audio import RATE, air, band, bowed, clock, drum, layered, loudness, peak_db, pitch, scale, shape, sweep
from compose_world_sounds import BENDS, crumbs, dust, even, faults, modes, plucked, thirds, unlike

FOLDER, LIST, PAGE = (world.ROOT / "docs/sounds" / name for name in ("first-world", "first-world.json", "first-world.md"))
RULES = world.ROOT / "game/Assets/Lantern/Rules"
FILE_RATE = RATE // 2
PEAKS = {1: -22, 2: -16, 3: -12, 4: -9, 5: -6}  # dB. The table "Loud" in docs/sound-direction.md
MOST_BYTES = 1_500_000
BLOW, PLACE = 0.33, 0.16  # seconds: docs/design-system/dig-and-place.md


# --- What was not made yet ---

def missing():
    out = {}
    for i, b in enumerate(BENDS):
        hard = layered(0.08, (0, modes(0.06, (520 * b, .5, 95), (905 * b, .3, 120)), 0.5), (0, dust(0.04, 9000 + i, 900 * b, 3000 * b, 110), 0.5))
        out[f"step-hard-{i + 1}"] = even(hard, -48, PEAKS[1])
        soft = layered(0.11, (0, shape(dust(0.1, 9010 + i, 260 * b, 1100 * b, 45), 0.006, 0.05), 1.0))
        out[f"step-soft-{i + 1}"] = even(soft, -48, PEAKS[1])
        # A lump of loose ground lands: a dull push, then what rolls off it.
        lands = layered(0.42, (0, drum(140 * b, 70, 0.13, 0, 9020 + i), 0.45), (0, dust(0.2, 9030 + i, 300, 2400, 22), 1.0),
                        (0.05, crumbs(0.34, 9040 + i, 30, 700, 4200, 0.01, 0.6), 0.6))
        out[f"loose-lands-{i + 1}"] = even(lands, -33, PEAKS[3])
    # It grows until the ground lets go: LooseFalls.Warning, half a second.
    # Finer and higher than ground that is dug: this one comes by itself.
    grains = crumbs(0.5, 9050, 60, 2500, 6500, 0.006, 1.0)[::-1]
    out["loose-trickle"] = even(shape(band(grains, 2500, 6500, 3) * np.linspace(0.25, 1, len(grains)), 0.01, 0.03), -33, PEAKS[4])
    # The last blow, a creak that sinks, and leaves that come down.
    t = clock(0.45)
    fibres = np.sign(np.sin(2 * np.pi * np.cumsum(np.linspace(46, 20, len(t))) / RATE)) * 0.5
    creaks = shape(band(fibres, 240, 1500, 2) * np.exp(-t * 3), 0.01, 0.15)
    out["tree-falls"] = even(layered(1.15, (0, world.broken("timber", 0.9, 9060), 0.8), (0.05, creaks, 0.7),
                                     (0.2, air(0.85, 9061, 2200, 7000, 0.35), 1.2), (0.42, drum(120, 60, 0.2, 0, 9062), 0.15),
                                     (0.42, world.struck("timber", 0.7, 9063), 0.45)), -30, PEAKS[4])
    # The string that found no hold: plucked once, dead at once, and off it slips.
    slips = layered(0.16, (0, plucked("D5", 0.09, 50), 0.8), (0.02, shape(sweep(560, 330, 0.11), 0.004, 0.08), 0.12),
                    (0.015, dust(0.12, 9070, 2600, 7000, 34), 0.3))
    out["tether-refused"] = even(slips, -39, PEAKS[2])
    # A lamp set down: tin on the ground, and the flame takes. No note, for a note means that you will wake here.
    tin = modes(0.12, (2110, .6, 45), (3460, .45, 55), (5450, .2, 75))
    out["lamp-on"] = even(layered(0.36, (0, tin, 0.7), (0.06, air(0.28, 9080, 260, 900, 0.18), 0.5)), -37, PEAKS[2])
    # Snuffed at once: a hand on the latch, dull, and the last air sinks.
    t = clock(0.2)
    hiss = world.noise(len(t), 9081)
    puff = shape((band(hiss, 250, 700, 3) * (1 - t / 0.2) + band(hiss, 125, 350, 3) * t / 0.2) * np.exp(-t * 16), 0.012, 0.08)
    out["lamp-off"] = even(layered(0.24, (0, modes(0.1, (1050, .7, 60), (1596, .4, 80)), 0.7), (0.025, puff, 0.5)), -39, PEAKS[2])
    # Both threads at once, D and A, bowed low like a house that holds, over a latch that falls shut. An octave under a friend's thread.
    latch = modes(0.08, (410, .6, 60), (735, .4, 75), (1240, .2, 110))
    out["room-counts"] = even(layered(1.3, (0, latch, 0.5), (0.08, bowed(pitch("D3"), 1.15, 5, 0.09, 0.5), 0.5),
                                      (0.2, bowed(pitch("A3"), 1.05, 5, 0.09, 0.5), 0.45)), -32, PEAKS[4])
    # Air through a gap. It swells once and sinks. No blow in it, for nobody did anything wrong.
    t = clock(0.7)
    gust = np.sin(np.pi * np.clip(t / 0.7, 0, 1)) ** 1.5
    whistle = np.sin(2 * np.pi * np.cumsum(620 + 100 * np.sin(np.pi * t / 0.7)) / RATE)
    out["room-draught"] = even(shape((band(world.noise(len(t), 9090), 500, 900, 3) * 1.6 + 0.6 * whistle) * gust, 0.05, 0.1), -38, PEAKS[2])
    # The wheel can turn ten places in a second, so it is hardly there: one small wooden tick.
    out["bar-choose"] = even(modes(0.035, (1240, .5, 190), (2130, .25, 240)), -51, PEAKS[1])
    # As it is in the game today, only softer: the Game Director wants -22 to -24.
    out["tether-friend"] = even(world.from_game("Effects", "tether-friend"), -23, PEAKS[5])
    return out


def small(sound):
    """As it goes into the file: nothing above 10 kHz, every second number, no silent tail, and silent ends."""
    sound = band(sound, 0, world.HALF_RATE_HOLDS, 12)
    heard = np.nonzero(np.abs(sound) > np.abs(sound).max() / 1000)[0]
    sound = sound[: heard[-1] + 1][::2]
    a, r = 12, min(len(sound) // 4, int(0.012 * FILE_RATE))
    sound[:a] *= np.sin(np.linspace(0, np.pi / 2, a)) ** 2
    sound[-r:] *= np.cos(np.linspace(0, np.pi / 2, r)) ** 2
    return np.clip(sound * 32767, -32767, 32767).round().astype("<i2")


# --- When each plays ---

BLOCKS = {"stone": ["Stone", "HardStone", "Frame"], "ore": ["BrassOre", "ColdIronOre"], "timber": ["Timber", "HouseTimber"],
          "soil": ["MeadowSoil"], "loose": ["Silt", "Rubble"]}
GROUPS = tuple(BLOCKS)
SOFT = ("soil", "loose")
REFUSED = ["TooFar", "Protected", "Taken", "NothingToHoldOn", "SomebodyThere", "CannotBePlaced", "Changed", "NotEmpty", "NotInTheBag",
           "NoRoom", "TakenAlready", "WallThere"]
TOO_HARD, SILENT = ["PickTooWeak", "Protected"], ["None", "NothingThere", "AlreadyAnswered", "TooFast", "NotYet"]
VARIED, AS_IT_IS = [0.96, 1.04], [1.0, 1.0]


def entry(name, starts, loud, takes=1, friend=True, pitches=AS_IT_IS, at_once=2, after=0.0, given=None, **more):
    return {"name": name, "starts": starts, "given": given or [], "loud": loud, "takes": takes, "friend": friend, "pitch": pitches,
            "atOnce": at_once, "notAgainWithin": after, **more}


def entries():
    """In the order of the evening. 'given' names what the code must know for it: exact words of the rules."""
    out = []
    for kind, groups in (("hard", [g for g in GROUPS if g not in SOFT]), ("soft", SOFT)):
        out.append(entry(f"step-{kind}", "Every third time a foot comes down in the run (the run move is 0.44 s for two feet), by the Block under the feet: "
                         + ", ".join(groups), 1, 3, True, VARIED, 2, 0.3, groups=list(groups)))
    out += [
        entry("jump", "The feet leave the ground by a jump, or the thread ends by one", 2, 3, True, VARIED, 2, 0.1, ["ThreadEvent.Jumped"]),
        entry("land", "The feet meet ground after at least 0.2 s in the air. Not when walking down a step", 2, 3, True, VARIED, 2, 0.1),
        entry("dash", "A dash begins, also out of the thread", 2, 3, True, VARIED, 2, 0.1, ["ThreadEvent.Dashed"]),
    ]
    for group in GROUPS:
        out.append(entry(f"dig-{group}-hit", "A blow lands and the Block stays. See 'blow'", 2, 3, True, VARIED, 3, 0.1, ["WorldHand.Progress", "WorldHand.Target"], groups=[group]))
        out.append(entry(f"dig-{group}-break", "The blow that takes the Block out: WorldGuest.Dig gave None. In place of the hit, never with it", 3, 3, True, VARIED, 3, 0.1,
                         ["WorldGuest.Dig", "WorldHand.Target"], groups=[group]))
    out.append(entry("dig-refused", "A press with the tools in the hand, and WorldHand.Step gives one of these", 3, 1, False, AS_IT_IS, 1, 0.3,
                     ["WorldHand.Step"], refusals=TOO_HARD))
    for group in GROUPS:
        out.append(entry(f"place-{group}", "A Block was put down: WorldGuest.Place gave None" + (". Also for table, chair, door, bed, chest and Workbench, and when one is taken back" if group == "timber" else ""),
                         2, 3, True, VARIED, 3, 0.1, ["WorldGuest.Place"] + (["WorldGuest.PutObject", "WorldGuest.TakeObject"] if group == "timber" else []), groups=[group]))
    out += [
        entry("tree-falls", "WorldGuest.Gather took a tree. The blows before it are dig-timber-hit", 4, 1, True, VARIED, 2, 0.1, ["WorldGuest.Gather"]),
        entry("loose-trickle", "Loose ground lost what held it: its half second of dust begins. Once for all that comes down together", 4, 1, True, VARIED, 2, 0.3, ["LooseFalls.Warning"]),
        entry("loose-lands", "It has landed. Once for all that lands together", 3, 3, True, VARIED, 2, 0.1, ["LooseFalls.Step"]),
        entry("lamp-on", "A lamp was put down, or one that was dark burns now", 2, 1, True, AS_IT_IS, 2, 0.1, ["WorldGuest.PutObject"]),
        entry("lamp-off", "A lamp was taken back", 2, 1, True, AS_IT_IS, 2, 0.1, ["WorldGuest.TakeObject"]),
        entry("pickup", "A thing left WorldGuest.Loose and is in your bag. At most 4 in any one second, the rest are silent", 2, 4, False, AS_IT_IS, 4, 0.06, ["WorldGuest.Loose"], mostInASecond=4),
        entry("bar-choose", "WorldHand.Held changed", 1, 1, False, VARIED, 1, 0.05, ["WorldHand.Held"]),
        entry("refused", "The line on the screen says no: WorldHand.Step or PickingUp.Step gives one of these, or WorldGuest.HostRefused says it. Not where dig-refused plays", 3, 1, False, AS_IT_IS, 1, 0.4,
              ["WorldHand.Step", "PickingUp.Step", "WorldGuest.HostRefused"], refusals=REFUSED),
        entry("tether-hold", "ThreadHand.Step gives TookHold", 3, 1, True, AS_IT_IS, 2, 0.1, ["ThreadEvent.TookHold"]),
        entry("tether-let-go", "ThreadHand.Step gives one of these. With Jumped and Dashed it plays together with jump or dash", 3, 1, True, AS_IT_IS, 2, 0.1,
              ["ThreadEvent.LetGo", "ThreadEvent.Lost", "ThreadEvent.Jumped", "ThreadEvent.Dashed", "ThreadEvent.Stopped", "ThreadEvent.Tapped"]),
        entry("tether-refused", "ThreadHand.Step gives Refused and ThreadHand.Refusal is one of these. Silent at NothingThere: a press into the air is no mistake", 2, 1, False, AS_IT_IS, 1, 0.2,
              ["ThreadEvent.Refused"], threadRefusals=["DoesNotHold", "Loose", "TooFar", "Covered"]),
        entry("tether-friend", "A friend's thread takes hold of you, as in the game today", 5, 1, False, AS_IT_IS, 1, 0.3),
        entry("lamp-touched", "You will wake here from now on: LastLamps.Touch gave true for you. Not again for the same lamp", 4, 1, False, AS_IT_IS, 1, 1.0, ["LastLamps.Touch"]),
        entry("room-counts", "You look at a door's card, and RoomReport.IsRoom is true in the first answer or becomes true", 4, 1, False, AS_IT_IS, 1, 1.0, ["WorldGuest.DoorSays", "RoomReport.IsRoom"]),
        entry("room-draught", "The same, and IsRoom is false in the first answer or becomes false. Not at each change in between", 2, 1, False, AS_IT_IS, 1, 1.0, ["WorldGuest.DoorSays", "RoomReport.IsRoom"]),
    ]
    return out


def sources():
    """Every clip by its file's name, as it was made: 44,100 numbers a second, as loud as in the game."""
    made = world.digging() | world.placing() | world.things() | world.own_moves() | missing()
    out = {}
    for one in entries():
        heard = {file: loudness(padded(made[file])) for file in files_of(one)}
        # They take turns, so one that stood out would be heard as a beat of three.
        most = min(heard.values()) + 1
        out |= {file: scale(made[file], min(0, most - level)) for file, level in heard.items()}
    return out


def files_of(one):
    return [one["name"]] if one["takes"] == 1 else [f"{one['name']}-{i + 1}" for i in range(one["takes"])]


# --- Files, list, page ---

def as_wav(numbers):
    held = io.BytesIO()
    with wave.open(held, "wb") as file:
        file.setnchannels(1)
        file.setsampwidth(2)
        file.setframerate(FILE_RATE)
        file.writeframes(numbers.tobytes())
    return held.getvalue()


def read(path):
    """The file as numbers from -1 to 1, and as what our measures want: 44,100 a second."""
    with wave.open(str(path), "rb") as file:
        if (file.getnchannels(), file.getsampwidth(), file.getframerate()) != (1, 2, FILE_RATE):
            raise ValueError("is not mono, 16 bits, 22,050 a second")
        sound = np.frombuffer(file.readframes(file.getnframes()), "<i2") / 32767
    spectrum = np.fft.rfft(np.concatenate([sound, np.zeros(FILE_RATE // 4)]))
    size = 2 * (len(sound) + FILE_RATE // 4)
    return sound, 2 * np.fft.irfft(np.concatenate([spectrum, np.zeros(size // 2 + 1 - len(spectrum))]), size)[: 2 * len(sound)]


def padded(sound):
    return np.concatenate([sound, np.zeros(max(0, int(0.4 * RATE) - len(sound)))])


def measure(path):
    sound, wide = read(path)
    first = np.nonzero(np.abs(sound) > np.abs(sound).max() / 4)[0][0] / FILE_RATE
    return {"file": path.name, "seconds": round(len(sound) / FILE_RATE, 3), "peakDb": round(float(peak_db(sound)), 1),
            "lufs": round(float(loudness(padded(wide))), 1), "heardAfter": round(float(first), 3), "bytes": path.stat().st_size}


ABOUT = ("Made by tools/first_world_sounds.py make. Never edit by hand. Words with a dot are names in Lantern.Rules. files: they take turns, the next one each time, "
         "one counter for each sound on this PC. pitch: AudioSource.pitch is drawn anew between the two numbers. loud: the plan's step, 1 to 6. The files are as loud as "
         "they should be, so play all at volume 1 times GameOptions.EffectsVolume. friend: also heard when a friend does it, see friends. atOnce: of this sound at most so many "
         "together, yours and friends'; at one more the oldest fades within 0.01 s. notAgainWithin: seconds in which the same player does not start it again. "
         "heardAfter: seconds from the start of the file until it is at a quarter of its peak. groups: which Blocks, see blocks.")


def the_list():
    every = entries()
    for one in every:
        one["files"] = [measure(FOLDER / f"{file}.wav") for file in files_of(one)]
        del one["takes"]
    return {
        "about": ABOUT, "folder": "docs/sounds/first-world", "rate": FILE_RATE, "mostAtOnce": 24,
        "blocks": BLOCKS,
        "friends": {"volume": 0.5, "fullAcross": 12.5, "fullUp": 7, "fadesOverBlocks": 3.5, "sideShare": 0.5,
                    "how": "far = max(across, up x 12.5 / 7), in Blocks from your middle. volume x clamp01((12.5 + 3.5 - far) / 3.5). That is one screen, then a short fade. "
                           "panStereo = sideShare x across / 12.5, at most sideShare. Your own sounds stay in the middle."},
        "blow": {"seconds": BLOW,
                 "how": "blows = max(1, round(takes / 0.33)), as the Artist's dig move counts. n = floor(Progress x blows). A hit when Progress leaves 0, and each time n grows while the Block "
                        "stays. The blow that takes it out is the break. No hit within 0.1 s after a break or a hit of the same player: the blow that ends one Block begins the next. "
                        "When two Blocks come out in one swing, only Target sounds, not Second."},
        "silentRefusals": SILENT,
        "sounds": every,
    }


def table(data):
    rows = ["| Sound | Files | Seconds | Loud | Peak, dB | LUFS | Friend's too | Pitch | At once |", "|---|---|---|---|---|---|---|---|---|"]
    for one in data["sounds"]:
        def span(key, form):
            low, high = min(f[key] for f in one["files"]), max(f[key] for f in one["files"])
            return form.format(low) if form.format(low) == form.format(high) else f"{form.format(low)} to {form.format(high)}"
        turns = "as it is" if one["pitch"] == AS_IT_IS else "±4%"
        rows.append(f"| `{one['name']}` | {len(one['files'])} | {span('seconds', '{:.2f}')} | {one['loud']} | {max(f['peakDb'] for f in one['files']):.1f} "
                    f"| {span('lufs', '{:.0f}')} | {'yes' if one['friend'] else '–'} | {turns} | {one['atOnce']} |")
    files = [f for one in data["sounds"] for f in one["files"]]
    return [f"**{len(data['sounds'])} sounds in {len(files)} files, {sum(f['bytes'] for f in files):,} bytes together.**", "", *rows]


def between(text, mark, lines):
    start, end = f"<!-- made: {mark} -->\n", f"\n<!-- end: {mark} -->"
    return text.split(start)[0] + start + "\n".join(lines) + end + text.split(end)[1]


def written(data):
    return json.dumps(data, indent=1, ensure_ascii=False) + "\n"


def make():
    FOLDER.mkdir(parents=True, exist_ok=True)
    clips = sources()
    for old in FOLDER.glob("*.wav"):
        if old.stem not in clips:
            old.unlink()
    for name, sound in clips.items():
        (FOLDER / f"{name}.wav").write_bytes(as_wav(small(sound)))
    data = the_list()
    LIST.write_text(written(data), encoding="utf-8", newline="\n")
    PAGE.write_text(between(between(PAGE.read_text(encoding="utf-8"), "table", table(data)), "compare", compared()), encoding="utf-8", newline="\n")


# --- Check ---

def names_in(file, enum):
    body = re.search(rf"enum {enum}\b.*?\{{(.*?)\n    \}}", (RULES / file).read_text(encoding="utf-8"), re.S).group(1)
    return set(re.findall(r"^\s*(\w+)\s*(?:=\s*\d+)?,?\s*$", body, re.M))


def problems():
    found = []
    if not LIST.exists():
        return ["there is no list: run make"]
    data = json.loads(LIST.read_text(encoding="utf-8"))
    listed = [f["file"] for one in data["sounds"] for f in one["files"]]
    there = {path.name for path in FOLDER.glob("*")}
    found += [f"{name}: on the list, but there is no file" for name in listed if name not in there]
    found += [f"{name}: a file that is not on the list" for name in sorted(there - set(listed))]
    found += [f"{name}: twice on the list" for name in sorted({n for n in listed if listed.count(n) > 1})]
    if found:
        return found
    pointers = [name for name in listed if (FOLDER / name).read_bytes()[:4] != b"RIFF"]
    if pointers:
        return [f"{name}: not a sound. Run: git lfs pull" for name in pointers]

    clips = sources()
    for one in data["sounds"]:
        for item in one["files"]:
            name = item["file"]
            path = FOLDER / name
            try:
                sound, wide = read(path)
            except ValueError as error:
                found.append(f"{name}: {error}")
                continue
            again = small(clips[path.stem]) if path.stem in clips else None
            if again is None or len(again) != len(sound) or np.abs(again - sound * 32767).max() > 1.5:
                found.append(f"{name}: is not what the script makes")
            if measure(path) != item:
                found.append(f"{name}: the list has other measures than the file")
            found += [f"{name}: {line.split(': ', 1)[1]}" for line in faults(path.stem, sound)]
            if item["peakDb"] > PEAKS[one["loud"]] + 0.3:
                found.append(f"{name}: peak {item['peakDb']} dB, and loud {one['loud']} allows {PEAKS[one['loud']]}")
            if not 0.02 <= item["seconds"] <= 1.4:
                found.append(f"{name}: {item['seconds']} s long")
            if re.match(r"(step|dig|place|land|refused)", name) and item["heardAfter"] > 0.06:
                found.append(f"{name}: is heard only after {item['heardAfter']} s")
        spread = [f["lufs"] for f in one["files"]]
        if max(spread) - min(spread) > 1.3:
            found.append(f"{one['name']}: its files differ by {max(spread) - min(spread):.1f} LU")
        if len(one["files"]) == 1 and one["name"].startswith(("step", "place", "land", "jump", "dash", "dig-") ) and one["name"] != "dig-refused":
            found.append(f"{one['name']}: heard often, and has one file only")

    kinds, refusals = names_in("Block.cs", "BlockKind"), names_in("Refusal.cs", "Refusal")
    found += [f"blocks: no BlockKind {name}" for group in data["blocks"].values() for name in group if name not in kinds]
    said = {name for one in data["sounds"] for name in one.get("refusals", ())} | set(data["silentRefusals"])
    found += [f"no Refusal {name}" for name in sorted(said - refusals)]
    thread = {name for one in data["sounds"] for name in one.get("threadRefusals", ())}
    found += [f"no ThreadRefusal {name}" for name in sorted(thread - names_in("ThreadHold.cs", "ThreadRefusal"))]
    if sum(f["bytes"] for one in data["sounds"] for f in one["files"]) > MOST_BYTES:
        found.append(f"all files together are over {MOST_BYTES:,} bytes")
    if not found:
        if written(the_list()) != LIST.read_text(encoding="utf-8"):
            found.append("first-world.json is old: run make")
        if "\n".join(table(data)) not in PAGE.read_text(encoding="utf-8"):
            found.append("the table in first-world.md is old: run make")
    return found


# --- Measures for the page ---

def row(names, clips, step, seconds):
    """The same few files one after the other, as fast as the game may play them."""
    out = np.zeros(int((seconds + 2) * RATE))
    for k in range(int(seconds / step)):
        if names[k % len(names)]:
            sound, at = clips[names[k % len(names)]], int(k * step * RATE)
            out[at:at + len(sound)] += sound
    return out[: int(seconds * RATE)]


def compared():
    clips = {path.stem: read(path)[1] for path in sorted(FOLDER.glob("*.wav"))}
    every = {one["name"]: [clips[file] for file in files_of(one)] for one in entries()}
    others = {}
    for name, sound in (world.mobs() | world.rarities() | {w: world.from_game("Effects", w) for w in (*world.WARNINGS, "hurt")}).items():
        if "-warning" in name or name == "hurt" or name.startswith("rarity"):
            others[name] = sound
    spectra = {name: [thirds(take) for take in takes] for name, takes in every.items()}
    far = {name: thirds(sound) for name, sound in others.items()}

    def apart(some, more):
        return float(np.mean([np.sqrt(np.mean((a - b) ** 2)) for a in some for b in more]))
    lines = ["**The new ones, and what each is nearest to,** in dB over thirds of an octave. We want 7 or more between things that mean something different.", "",
             "| New | Nearest of the evening | Next | Nearest warning, `hurt` or Rarity |", "|---|---|---|---|"]
    new = [name for name in every if files_of(next(o for o in entries() if o["name"] == name))[0] in missing() and name != "tether-friend"]
    for name in new:
        near = sorted((apart(spectra[name], spectra[o]), o) for o in every if o != name)[:2]
        danger = min((apart(spectra[name], [its]), o) for o, its in far.items())
        lines.append(f"| `{name}` | " + " | ".join(f"{d:.1f} `{o}`" for d, o in (*near, danger)) + " |")

    lines += ["", f"**Placing as fast as it goes,** one Block each {PLACE} s, and **digging without a pause,** a blow each {BLOW} s. *Left over* is how loud the one before "
              "still is when the next begins, against its loudest moment.", "", "| | Placing, LUFS | Left over, dB | Digging, LUFS | Left over, dB | Peak of both together, dB |", "|---|---|---|---|---|---|"]

    def left(names, step):
        def level(sound, at):
            piece = sound[int(at * RATE): int(at * RATE) + 441]
            return np.sqrt(np.mean(piece ** 2)) if len(piece) else 0.0
        over = [level(clips[n], step) / max(level(clips[n], k * 0.01) for k in range(int(len(clips[n]) / 441))) for n in names]
        return "silent" if max(over) < 0.001 else f"{20 * np.log10(max(over)):.0f}"
    for group in GROUPS:
        put = [f"place-{group}-{i}" for i in (1, 2, 3)]
        out = [f"dig-{group}-break-{i}" for i in (1, 2, 3)]
        blows = out if group == "loose" else [n for i in (1, 2, 3) for n in (f"dig-{group}-hit-{i}", f"dig-{group}-break-{i}")]
        a, b = row(put, clips, PLACE, 3), row(blows, clips, BLOW, 3)
        lines.append(f"| `{group}` | {loudness(a):.1f} | {left(put, PLACE)} | {loudness(b):.1f} | {left(blows, BLOW)} | {peak_db(a + b):.1f} |")

    # The loudest second we can think of: two players dig, two place, a tree comes down, ground lands, things are picked up, a thread takes hold of you.
    busy = row([f"dig-stone-{w}-{i}" for i in (1, 2, 3) for w in ("hit", "break")], clips, BLOW, 3) + row([f"dig-ore-break-{i}" for i in (1, 2, 3)], clips, BLOW, 3)
    busy += row([f"place-stone-{i}" for i in (1, 2, 3)], clips, PLACE, 3) + row([f"place-timber-{i}" for i in (1, 2, 3)], clips, PLACE, 3)
    busy += row([f"pickup-{i}" for i in (1, 2, 3, 4)], clips, 0.25, 3)
    for name in ("tree-falls", "loose-lands-1", "tether-friend", "room-counts", "lamp-touched"):
        busy[: len(clips[name])] += clips[name]
    lines += ["", f"**The loudest moment I could put together** (two dig, two place, things fly into the bag, and a tree, falling ground, a friend's thread, a room and a lamp all at once, "
              f"nobody softer for being far away): peak {peak_db(busy):.1f} dB. Nothing clips."]
    if peak_db(busy) > -1:
        raise SystemExit("The loudest moment clips")
    return lines


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("what", choices=("make", "check", "compare"))
    what = parser.parse_args().what
    if what == "compare":
        print("\n".join(compared()))
        return
    if what == "make":
        make()
    found = problems()
    print(*(found or ["All is well: files, list and page agree."]), sep="\n")
    if not found:
        print(table(json.loads(LIST.read_text(encoding="utf-8")))[0].strip("*"))
    sys.exit(1 if found else 0)


if __name__ == "__main__":
    main()
