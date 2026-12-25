"""Make the first sounds of the World of Blocks, and one file for each group to listen to.

    python tools/compose_world_sounds.py digging      # one group at a time: the PC is short of memory

Each sound goes to audio-drafts/world/, which Git ignores. The file to listen to goes to docs/sounds/, and what is
heard when, with all measurements, into docs/sounds/README.md. Nothing goes into the Unity project.
Seeds are fixed, so the same command makes the same files. Needs numpy. What each sound means: docs/sound-direction.md.
"""

import argparse
import re
import wave
from pathlib import Path

import numpy as np

from compose_audio import (RATE, band, clock, drum, glass, layered, loudness, noise, peak_db, pitch, save, scale,
                           shape)

ROOT = Path(__file__).resolve().parent.parent
GROUPS = ("stone", "ore", "timber", "brick", "soil", "loose", "glass")
LISTEN_LOUDER = 10  # dB. Everything in a listening file but the fight is raised by this, so small sounds need no volume knob.
MAX_PEAK = -1.5

# --- What things are made of ---


def modes(seconds, *parts):
    """A struck thing: (frequency, level, how fast it dies). None of these is a clear note."""
    t = clock(seconds)
    out = sum(level * np.sin(2 * np.pi * f * t + f) * np.exp(-t * die) for f, level, die in parts)
    return shape(out, 0.0012, seconds * 0.3)


def dust(seconds, seed, low, high, die):
    t = clock(seconds)
    return shape(band(noise(len(t), seed), low, high, 2) * np.exp(-t * die) * 1.5, 0.0012, seconds * 0.4)


def crumbs(seconds, seed, count, low, high, size=0.012, late=0.5):
    """Many small pieces falling, thick at first and then fewer."""
    rng = np.random.default_rng(seed)
    out = np.zeros(int(seconds * RATE))
    for at in seconds * 0.8 * rng.uniform(0, 1, count) ** (1 / late):
        length = size * rng.uniform(0.6, 1.8)
        f = np.exp(rng.uniform(np.log(low), np.log(high)))
        t = clock(length)
        piece = shape((0.5 * np.sin(2 * np.pi * f * t) + 0.5 * noise(len(t), int(rng.integers(1 << 30)))) * np.exp(-t * 3 / length),
                      0.001, length * 0.4)
        start = int(at * RATE)
        piece = piece[: len(out) - start] * rng.uniform(0.3, 1) * (1 - 0.7 * at / seconds)
        out[start:start + len(piece)] += piece
    return shape(band(out, low * 0.7, high * 1.3, 2), 0.001, seconds * 0.3)


def struck(group, b, seed):
    """One blow on each material. b bends its pitch a little."""
    if group == "stone":
        return layered(0.16, (0, modes(0.15, (880 * b, .5, 70), (1430 * b, .4, 85), (2310 * b, .25, 110)), 0.7),
                       (0, dust(0.1, seed, 900, 5000, 75), 0.6), (0, drum(230 * b, 130, 0.08, 0, seed), 0.16))
    if group == "ore":
        return layered(0.26, (0, struck("stone", b, seed), 0.6),
                       (0.002, modes(0.25, (1870 * b, .4, 24), (2790 * b, .35, 28), (4430 * b, .25, 36), (6070 * b, .12, 50)), 0.55))
    if group == "timber":
        return layered(0.2, (0, modes(0.19, (245 * b, .8, 34), (418 * b, .55, 42), (690 * b, .35, 60), (1090 * b, .18, 85)), 0.8),
                       (0, dust(0.05, seed, 300, 2600, 120), 0.4))
    if group == "brick":
        return layered(0.11, (0, modes(0.1, (1210 * b, .6, 95), (1730 * b, .5, 110), (2540 * b, .2, 140)), 0.8),
                       (0, dust(0.05, seed, 1000, 2600, 130), 0.4))
    if group == "soil":
        return layered(0.17, (0, drum(190 * b, 95, 0.09, 0, seed), 0.08), (0, dust(0.13, seed, 255, 950, 38), 1.3))
    if group == "loose":
        return layered(0.2, (0, shape(dust(0.19, seed, 1300, 8000, 22), 0.012, 0.1), 0.5),
                       (0, crumbs(0.18, seed, 26, 1500, 6000, 0.006, 0.7), 0.5))
    if group == "glass":
        return layered(0.15, (0, modes(0.14, (3310 * b, .5, 60), (4720 * b, .4, 75), (6180 * b, .3, 90), (8130 * b, .2, 110)), 0.8),
                       (0, dust(0.03, seed, 4000, 11000, 190), 0.35))
    raise ValueError(group)


def broken(group, b, seed):
    """The blow, and the Block comes out."""
    after = {
        "stone": (0.36, [(0.03, crumbs(0.32, seed, 34, 500, 3600), 0.75), (0, drum(210 * b, 120, 0.1, 0, seed), 0.14)]),
        "ore": (0.42, [(0.03, crumbs(0.3, seed, 24, 600, 3600), 0.4),
                       (0.07, modes(0.33, (2110 * b, .4, 17), (3150 * b, .3, 21), (4980 * b, .2, 30)), 0.3)]),
        "timber": (0.34, [(0.02, crumbs(0.22, seed, 9, 380, 2400, 0.02), 0.7),
                          (0.05, modes(0.24, (205 * b, .8, 26), (365 * b, .5, 36), (610 * b, .3, 50)), 0.55)]),
        "brick": (0.28, [(0.03, crumbs(0.24, seed, 7, 950, 2300, 0.018), 0.8)]),
        "soil": (0.34, [(0.03, crumbs(0.3, seed, 30, 365, 1420, 0.014), 1.1), (0.02, dust(0.28, seed + 1, 285, 1060, 14), 0.6)]),
        "loose": (0.42, [(0.02, shape(dust(0.38, seed + 1, 1100, 7500, 9), 0.04, 0.2), 0.4),
                         (0.02, crumbs(0.38, seed, 60, 1300, 6000, 0.006), 0.5)]),
        "glass": (0.4, [(0.015, crumbs(0.36, seed, 34, 3000, 9500, 0.016), 0.8)]),
    }
    seconds, layers = after[group]
    return layered(seconds, (0, struck(group, b * 0.94, seed), 0.9), *layers)


def even(sound, heard, highest):
    """Set how loud a person hears it, not its peak: noise and thuds with the same peak are not equally loud."""
    room = np.concatenate([sound, np.zeros(max(0, int(0.4 * RATE) - len(sound)))])
    sound = scale(sound, heard - loudness(room))
    return scale(sound, min(0, highest - peak_db(sound)))


BENDS = (1.0, 1.05, 0.955)


def digging():
    out = {}
    for g, group in enumerate(GROUPS):
        for take, b in enumerate(BENDS):
            seed = 1000 + 100 * g + 10 * take
            out[f"dig-{group}-hit-{take + 1}"] = even(struck(group, b, seed), -39, -16)
            out[f"dig-{group}-break-{take + 1}"] = even(broken(group, b, seed + 5), -34, -12)
    out["dig-refused"] = even(layered(
        0.24, (0, modes(0.14, (312, .8, 42), (497, .6, 50), (823, .5, 62), (1290, .25, 80)), 0.8), (0, dust(0.03, 1900, 700, 3000, 160), 0.4),
        (0.085, modes(0.13, (296, .7, 48), (470, .5, 58), (770, .3, 70)), 0.4)), -34, -12)
    return out


def set_down(group, b, seed):
    """The Block slides in and sits: a short rub, then one dull knock of its material. Nothing falls off it."""
    rub, knock = {
        "stone": ((900, 3200), ((610, .7, 62), (1010, .4, 80), (1720, .15, 110))),
        "ore": ((1200, 4200), ((760, .6, 60), (1390, .45, 48), (2260, .3, 42), (3380, .15, 55))),
        "timber": ((350, 1800), ((196, .8, 40), (352, .6, 50), (585, .3, 70))),
        "brick": ((1000, 2400), ((1120, .6, 90), (1650, .5, 105), (2300, .12, 140))),
        "soil": ((220, 900), ()),
        "loose": ((1100, 5000), ()),
        "glass": ((3000, 7000), ((2480, .5, 75), (3630, .35, 90), (5050, .15, 120))),
    }[group]
    parts = [(0, shape(dust(0.06, seed, *rub, 15), 0.025, 0.02), 0.35)]
    if knock:
        parts.append((0.045, modes(0.14, *((f * b, level, die) for f, level, die in knock)), 0.8))
    if group == "soil":
        parts += [(0.04, drum(210 * b, 120, 0.09, 0, seed), 0.14), (0.04, dust(0.11, seed + 1, 260, 1000, 50), 1.3)]
    if group == "loose":
        parts += [(0.04, shape(dust(0.14, seed + 1, 700, 4200, 32), 0.008, 0.08), 0.8)]
    return layered(0.2, *parts)


def placing():
    return {f"place-{group}-{take + 1}": even(set_down(group, b, 2000 + 100 * g + 10 * take), -39, -16)
            for g, group in enumerate(GROUPS) for take, b in enumerate(BENDS)}


def stroke(name, seconds, die, thin=1.0):
    """One stroke on thin glass. A high die makes it dry: over before the next one."""
    f, t = pitch(name), clock(seconds)
    out = (np.sin(2 * np.pi * f * t) * np.exp(-t * die) + 0.3 * thin * np.sin(2 * np.pi * f * 2.76 * t) * np.exp(-t * die * 2.2)
           + 0.12 * thin * np.sin(2 * np.pi * f * 5.4 * t) * np.exp(-t * die * 4))
    return shape(out / 1.3, 0.002, seconds * 0.4)


def rarities():
    """Quiet has no sound. Midnight and Past Midnight are short and dry: only Old Hush's last hour may ring on."""
    twelve = np.concatenate([[0], np.cumsum(np.geomspace(0.36, 0.075, 11))])
    even_twelve = np.arange(12) * 0.17
    end = even_twelve[-1] + 0.95
    return {
        "rarity-2-ticking": even(layered(0.5, *[(at, stroke("A6", 0.09, 70), 0.6) for at in (0, 0.3)],
                                         *[(at, dust(0.015, 3000 + i, 5000, 12000, 300), 0.25) for i, at in enumerate((0, 0.3))]), -36, -12),
        "rarity-3-chiming": even(layered(1.3, (0, stroke("D6", 1.25, 4.2), 0.6), (0.004, stroke("A6", 1.0, 6), 0.35)), -32, -9),
        "rarity-4-striking": even(layered(0.95, *[(i * 0.13, stroke("D6", 0.2, 24), 0.6) for i in range(3)],
                                          (0.39, stroke("A6", 0.5, 9), 0.6)), -32, -9),
        "rarity-5-midnight": even(layered(twelve[-1] + 0.5, *[(at, stroke("D6", 0.22, 24), 0.35 + 0.025 * i) for i, at in enumerate(twelve[:-1])],
                                          *[(at, stroke("A6", 0.16, 32), 0.1 + 0.02 * i) for i, at in enumerate(twelve[:-1])],
                                          (twelve[-1], stroke("A6", 0.45, 10), 0.65)), -30, -6),
        "rarity-6-past-midnight": even(layered(end + 0.6, *[(at, stroke("A5", 0.17, 30), 0.6 - 0.025 * i) for i, at in enumerate(even_twelve)],
                                               *[(at, stroke("E7", 0.1, 50), 0.16) for at in even_twelve],
                                               (end, stroke("D7", 0.55, 9), 0.5), (end, stroke("A6", 0.55, 9), 0.4)), -30, -6),
    }


def things():
    """Picking up is heard hundreds of times: a soft wooden pip, no glass, no sharp start."""
    def pip(name, seconds, die, level=0.25):
        f, t = pitch(name), clock(seconds)
        return shape((np.sin(2 * np.pi * f * t) + level * np.sin(2 * np.pi * f * 3.93 * t) * np.exp(-t * 90)) * np.exp(-t * die), 0.005, seconds * 0.4)

    out = {f"pickup-{i + 1}": even(layered(0.11, (0, pip(name, 0.1, 42), 0.6), (0, dust(0.05, 4000 + i, 400, 2200, 90), 0.15)), -41, -16)
           for i, name in enumerate(("D5", "F5", "E5", "G5"))}
    latch = modes(0.07, (1240, .5, 110), (1980, .4, 130), (3260, .2, 170))
    out["craft-done"] = even(layered(0.95, (0, latch, 0.45), (0.09, latch, 0.6), (0.09, dust(0.05, 4100, 900, 4500, 110), 0.3),
                                     (0.2, pip("D4", 0.7, 7), 0.6), (0.2, pip("D5", 0.5, 10), 0.18), (0.31, pip("A4", 0.62, 7), 0.6)), -33, -12)
    out["refused"] = even(layered(0.3, *[(at, layered(0.13, (0, pip(name, 0.12, 40, 0), 0.7), (0, dust(0.06, 4200 + i, 180, 900, 70), 0.5)), level)
                                         for i, (at, name, level) in enumerate(((0, "A4", 0.8), (0.13, "E4", 0.9)))]), -34, -12)
    return out


# --- What is heard, second by second ---

class Listening:
    def __init__(self):
        self.events, self.lines, self.now = [], [], 0.0
        self.as_in_game_from = None  # second from which nothing is raised

    def part(self, what, names, step, rest=0.8, level=0.0):
        self.lines.append((self.now, what))
        for i, name in enumerate(names):
            if name:
                self.events.append((self.now + i * step, name, level))
        self.now += len(names) * step + rest

    def mix(self, sounds, seconds):
        out = np.zeros(int(seconds * RATE))
        for at, name, level in self.events:
            start = int(at * RATE)
            if start >= len(out):
                continue
            sound = scale(sounds[name], level)[: len(out) - start]
            out[start:start + len(sound)] += sound
        return out


def from_game(kind, name):
    with wave.open(str(ROOT / "game/Assets/Lantern/Resources/Audio" / kind / f"{name}.wav")) as file:
        data = np.frombuffer(file.readframes(file.getnframes()), "<i2").reshape(-1, file.getnchannels())
    return data.mean(axis=1) / 32767


WARNINGS = ("bell-slam-warning", "bell-sweep-warning", "bell-toll-warning", "bell-snare-warning")


def swings(group):
    """Two swings for each Block, three swings a second, as the first pick digs stone."""
    return [f"dig-{group}-{kind}-{take}" for take in (1, 2, 3) for kind in ("hit", "break")]


def hear_digging(sounds):
    kinds = {"stone": "stone, sandstone", "ore": "brass ore, cold iron ore", "timber": "timber", "brick": "brick",
             "soil": "meadow soil, frozen soil", "loose": "sand, snow, silt, rubble", "glass": "glass, ice"}
    hear = Listening()
    hear.now = 0.3
    for group in GROUPS:
        hear.part(f"**{group.capitalize()}** ({kinds[group]}): three Blocks, each a blow and then out", swings(group), 1 / 3)
    hear.part("**Refused:** three blows on something your pick cannot open", ["dig-refused"] * 3, 0.5)
    start = hear.now
    hear.part("**In the fight:** the Bell's music, stone dug all the time, and over it his four warnings: "
              "Slam, Sweep, Toll, Snare. As loud against each other as in the game", (swings("stone") * 4)[:22], 1 / 3, 0.6)
    for i, name in enumerate(WARNINGS):
        sounds = sounds | {name: from_game("Effects", name)}
        hear.events.append((start + 0.7 + 1.7 * i, name, 0))
    out = hear.mix(sounds, hear.now)
    first, count = int(start * RATE), len(out) - int(start * RATE)
    music = from_game("Music", "bell-1-hanging")[:count] + from_game("Music", "bell-2-fighting")[:count]
    out[first:] += shape(music, 0.05, 0.5)
    hear.as_in_game_from = start
    return hear, out


def hear_placing(sounds):
    sounds = sounds | {name: sound for name, sound in digging().items() if "stone" in name or "timber" in name}
    hear = Listening()
    hear.now = 0.3
    for group in GROUPS:
        hear.part(f"**{group.capitalize()}:** three Blocks set down", [f"place-{group}-{take}" for take in (1, 2, 3)], 0.3, 0.5)
    hear.part("**Out and in again:** a stone dug out, a stone put in its place, twice. Then the same with timber",
              [f"{what}-{take}" for group in ("stone", "timber") for take in (1, 2)
               for what in (f"dig-{group}-hit", f"dig-{group}-break", f"place-{group}")], 0.4, 0.6)
    wall = [f"place-{group}-{i % 3 + 1}" for i, group in enumerate(["timber"] * 9 + ["stone"] * 6 + ["glass"] * 3)]
    hear.part("**Building fast:** nine timber, six stone, three glass", wall, 0.16, 0.6)
    return hear, hear.mix(sounds, hear.now)


def hear_rarities(sounds):
    names = list(sounds)
    said = ("**Ticking**", "**Chiming**", "**Striking**", "**Midnight**", "**Past Midnight**: the silence before the last stroke belongs to it")
    hear = Listening()
    hear.now = 0.3
    for name, what in zip(names, said):
        hear.part(what, [name], len(sounds[name]) / RATE, 0.9)
    digs = digging()
    start = hear.now
    hear.part("**While digging:** stone all the time, and Ticking, Chiming and Striking drop", (swings("stone") * 3)[:14], 1 / 3, 0.8)
    hear.events += [(start + 0.8, names[0], 0), (start + 2.1, names[1], 0), (start + 3.6, names[2], 0)]
    sounds = sounds | digs | {"toll": from_game("Effects", "bell-toll-ring"), "hour": from_game("Effects", "moment-hour-strike")}
    hear.as_in_game_from = hear.now
    hear.part("**To compare,** as loud as in the game: a ring of the Bell's Toll", ["toll"], 1.4, 0.4)
    hear.part("and the hour he strikes once, when he is beaten", ["hour"], len(sounds["hour"]) / RATE, 0.2)
    return hear, hear.mix(sounds, hear.now)


def hear_things(sounds):
    sounds = sounds | digging()
    hear = Listening()
    hear.now = 0.3
    four = [f"pickup-{i}" for i in (1, 2, 3, 4)]
    hear.part("**Picking up:** one each time, four pitches in turn", four, 0.45, 0.6)
    hear.part("**A whole heap at once:** 24 things", four * 6, 0.09, 0.7)
    hear.part("**Digging with it,** as you will hear it most: stone, and each Block jumps into your bag", swings("stone") * 2, 1 / 3, 0.8)
    for i in range(6):
        hear.events.append((hear.now - 0.8 - 4 + i * 2 / 3 + 1 / 3 + 0.28, four[i % 4], 0))
    hear.part("**Crafting:** done, twice", ["craft-done"] * 2, 1.2, 0.4)
    hear.part("**Refused:** something is missing, or the bag is full. Twice", ["refused"] * 2, 0.8, 0.3)
    hear.part("**The two refusals side by side:** the pick cannot do it, not now, and again", ["dig-refused", "refused"] * 2, 0.7, 0.4)
    return hear, hear.mix(sounds, hear.now)


# --- Measuring, because nobody of us hears ---

BANDS = ((0, 500), (500, 2000), (2000, 5000), (5000, RATE / 2))


def energy(sound):
    size = max(len(sound), 4096)
    return np.fft.rfftfreq(size, 1 / RATE), np.abs(np.fft.rfft(sound, size)) ** 2


def share(sound):
    freq, power = energy(sound)
    return [100 * power[(freq >= low) & (freq < high)].sum() / power.sum() for low, high in BANDS]


def middle(sound):
    """The frequency with half of the energy on each side."""
    freq, power = energy(sound)
    return freq[np.searchsorted(np.cumsum(power), power.sum() / 2)]


def rings(sound):
    """Seconds until it stays 20 dB under its loudest moment."""
    size = int(0.005 * RATE)
    level = np.array([np.sqrt(np.mean(sound[i:i + size] ** 2)) for i in range(0, len(sound), size)])
    return (np.nonzero(level > level.max() / 10)[0][-1] + 1) * 0.005


def faults(name, sound):
    found = []
    if peak_db(sound) > -0.5:
        found.append("close to clipping")
    if max(abs(sound[0]), abs(sound[-1])) > 0.001:
        found.append("does not begin or end in silence")
    edge = max(np.abs(np.diff(sound[:3])).max(), np.abs(np.diff(sound[-40:])).max())
    if edge > 0.02:
        found.append("jumps at an end")
    if abs(np.mean(sound)) > 0.003:
        found.append("not centred")
    return [f"{name}: {f}" for f in found]


def thirds(sound):
    """How much of it lies in each third of an octave from 100 Hz to 13 kHz, in dB of its whole."""
    freq, power = energy(np.concatenate([sound, np.zeros(max(0, RATE // 2 - len(sound)))]))
    edges = 100 * 2 ** (np.arange(0, 22) / 3)
    part = np.array([power[(freq >= a) & (freq < b)].sum() for a, b in zip(edges, edges[1:])])
    return np.maximum(10 * np.log10(part / part.sum() + 1e-12), -35)


def unlike(some, others):
    """How far apart two sounds are in dB, over all their takes: the Game Director's measure. We want 7 or more."""
    return np.mean([np.sqrt(np.mean((thirds(a) - thirds(b)) ** 2)) for a in some for b in others])


def stands_out(warning, other):
    """Share of the warning's moments (46 ms) in which some third of an octave of it is 6 dB above everything else."""
    size, edges = 2048, 100 * 2 ** (np.arange(0, 22) / 3)
    freq = np.fft.rfftfreq(size, 1 / RATE)

    def bands(sound):
        frames = np.array([sound[i:i + size] * np.hanning(size) for i in range(0, len(warning) - size, size // 2)])
        power = np.abs(np.fft.rfft(frames)) ** 2
        return np.array([power[:, (freq >= a) & (freq < b)].sum(axis=1) for a, b in zip(edges, edges[1:])]) + 1e-9

    return 100 * np.mean((bands(warning) > 4 * bands(other)).any(axis=0))


def warnings_over(sounds, trains):
    """The worst case of each warning over the fight's music and each train of small sounds."""
    lines = []
    for name in WARNINGS:
        warning = from_game("Effects", name)
        music = (from_game("Music", "bell-1-hanging") + from_game("Music", "bell-2-fighting"))[RATE:RATE + len(warning)]
        worst = []
        for what, (names, step) in trains.items():
            hear = Listening()
            hear.part("", names * 20, step)
            worst.append((stands_out(warning, music + hear.mix(sounds, len(warning) / RATE + 0.01)[: len(warning)]), what))
        lines.append((name, stands_out(warning, music), *min(worst)))
    return lines


def likeness(sounds, families):
    """Tables of how far apart the materials are."""
    text = []
    for title, family in families:
        takes = {group: [sounds[f"{family.format(group)}-{i}"] for i in (1, 2, 3)] for group in GROUPS}
        text += ["", f"**How far apart, in dB: {title}.** On the slant: takes of the same sound.", "",
                 "| | " + " | ".join(GROUPS) + " |", "|---" * (len(GROUPS) + 1) + "|"]
        text += [f"| **{a}** | " + " | ".join(f"{unlike(takes[a], takes[b]):.1f}" for b in GROUPS) + " |" for a in GROUPS]
    return text


LIKENESS = {"digging": (("a blow", "dig-{}-hit"), ("a Block breaks", "dig-{}-break")), "placing": (("placing", "place-{}"),)}


def measured(sounds):
    table = ["| File | Length, s | Rings, s | Peak, dB | Loudness, LUFS | Middle, Hz | Below 500 | 500 to 2000 | 2000 to 5000 | Above |",
             "|---|---|---|---|---|---|---|---|---|---|"]
    families = {}
    for name, sound in sounds.items():
        families.setdefault(re.sub(r"-\d$", "", name), []).append(sound)
    for name, takes in families.items():
        def mean(what):
            return np.mean([what(take) for take in takes])
        parts = np.mean([share(take) for take in takes], axis=0)
        padded = [np.concatenate([take, np.zeros(max(0, int(0.4 * RATE) - len(take)))]) for take in takes]
        count = f" (×{len(takes)})" if len(takes) > 1 else ""
        table.append(f"| `{name}`{count} | {mean(len) / RATE:.2f} | {mean(rings):.2f} | {max(map(peak_db, takes)):.1f} "
                     f"| {np.mean([loudness(p) for p in padded]):.1f} | {mean(middle):.0f} | " + " | ".join(f"{p:.0f}%" for p in parts) + " |")
    return table


KINDS = {"digging": ("1-digging", digging, hear_digging, {g: (swings(g), 1 / 3) for g in GROUPS}),
         "placing": ("2-placing", placing, hear_placing, {g: ([f"place-{g}-{i}" for i in (1, 2, 3)], 0.16) for g in GROUPS}),
         "rarities": ("3-rarities", rarities, hear_rarities,
                      {"ticking": (["rarity-2-ticking"], 0.7), "chiming": (["rarity-3-chiming"], 1.3)}),
         "things": ("4-things", things, hear_things, {"a heap": ([f"pickup-{i}" for i in (1, 2, 3, 4)], 0.09),
                                                       "crafting": (["craft-done"], 1.0), "refused": (["refused"], 0.5)})}


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("kind", choices=KINDS)
    kind = parser.parse_args().kind
    file, make, listen, trains = KINDS[kind]
    sounds = make()
    problems = [line for name, sound in sounds.items() for line in faults(name, sound)]
    for name, sound in sounds.items():
        save(ROOT / "audio-drafts/world" / f"{name}.wav", sound)

    hear, mix = listen(sounds)
    raised = len(mix) if hear.as_in_game_from is None else int(hear.as_in_game_from * RATE)
    mix[:raised] = scale(mix[:raised], LISTEN_LOUDER)
    if peak_db(mix) > MAX_PEAK:
        problems.append(f"{file}: too loud, {peak_db(mix):.1f} dB. Lower LISTEN_LOUDER, so that all files stay alike")
    mix = shape(mix, 0.005, 0.05)
    problems += faults(file, mix)
    save(ROOT / "docs/sounds" / f"{file}.wav", mix)

    text = [f"`{file}.wav`: {len(mix) / RATE:.1f} s, peak {peak_db(mix):.1f} dB, {loudness(mix):.1f} LUFS.", "",
            "| At second | You hear |", "|---|---|", *(f"| {at:.1f} | {what} |" for at, what in hear.lines), "",
            "**Measured** (takes of one sound are averaged, the peak is the highest):", "", *measured(sounds), *likeness(sounds, LIKENESS.get(kind, ()))]
    if trains:
        text += ["", "**The Bell's warnings over it:** in how much of its time each warning is clearly on top somewhere "
                     "(6 dB, in some third of an octave).", "",
                 "| Warning | Over the fight's music alone | With this too, in the worst case |", "|---|---|---|",
                 *(f"| `{n}` | {alone:.0f}% | {worst:.0f}% ({what}) |" for n, alone, worst, what in warnings_over(sounds, trains))]
    page = ROOT / "docs/sounds/README.md"
    old = page.read_text(encoding="utf-8")
    marks = f"<!-- made: {kind} -->", f"<!-- end: {kind} -->"
    before, rest = old.split(marks[0])
    page.write_text(before + marks[0] + "\n" + "\n".join(text) + "\n" + marks[1] + rest.split(marks[1])[1], encoding="utf-8", newline="\n")
    print("\n".join(text))
    print("\nFaults:", *(problems or ["none"]), sep="\n  ")


if __name__ == "__main__":
    main()
