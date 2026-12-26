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

from compose_audio import (RATE, air, band, clock, drum, glass, layered, loudness, noise, peak_db, pitch, save, scale,
                           shape, sweep)

ROOT = Path(__file__).resolve().parent.parent
GROUPS = ("stone", "ore", "timber", "brick", "soil", "loose", "glass")
# dB. Everything in a listening file but its fight is raised by this, so small sounds need no volume knob. Warnings are loud already.
LISTEN_LOUDER, LISTEN_LOUDER_MOBS, LISTEN_LOUDER_TRAPS = 10, 6, 3
# These have very little above 10 kHz (the run prints how much), so they are written with half as many numbers: all together stay under 15 MB.
HALF_RATE = ("3-rarities", "4-things", "6-player-and-strikes", "7-traps")
HALF_RATE_HOLDS = 10000  # Hz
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
        "brick": ((750, 1800), ((880, .7, 80), (1200, .5, 95))),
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


# --- The first six Mobs, and the Stray Hand ---

# Seconds from the first sign to the attack, as in the Mobs' sheet and in Rules/Mob.cs.
WARNS = {"trundler": 0.6, "wick-snipper": 0.5, "downpipe": 0.7, "silt-diver": 0.8, "moth-lamp": 0.6, "button-thief": 0.8}
MADE_OF = {"trundler": "wood", "wick-snipper": "metal", "downpipe": "metal", "silt-diver": "metal", "moth-lamp": "cloth", "button-thief": "cloth"}


def upto(sound, power=0.7, start=0.35):
    """It grows, and is cut off when the attack begins."""
    line = start + (1 - start) * np.linspace(0, 1, len(sound)) ** power
    return shape(sound * line, 0.012, 0.012)


def bubble(f, seconds, rise=1.6):
    """Air through water: a small tone that slides up as the bubble gets away."""
    t = clock(seconds)
    turn = 2 * np.pi * np.cumsum(f * rise ** (t / seconds)) / RATE
    return shape(np.sin(turn) * np.exp(-t * 2.2 / seconds), 0.004, seconds * 0.4)


def round_and_round(seconds, *parts):
    """A loop: what rings past the end goes on at its start."""
    out = np.zeros(len(clock(seconds)))
    for at, sound, level in parts:
        np.add.at(out, (int(at * RATE) + np.arange(len(sound))) % len(out), sound * level)
    return out


def creak(seconds):
    """Wood that sticks and slips, too fast to count; its note climbs as the cart leans back."""
    t = clock(seconds)
    slips = np.cumsum(62 + 34 * (t / seconds)) / RATE
    push = np.diff(np.floor(slips), prepend=0) * (1 + 0.4 * noise(len(t), 5001))
    ring = modes(0.05, (395, .8, 75), (720, .7, 85), (1160, .4, 110))
    out = np.fft.irfft(np.fft.rfft(push, 2 * len(t)) * np.fft.rfft(ring, 2 * len(t)))[: len(t)]
    return upto(band(out, 130, 6000, 2))


def rasp(seconds):
    """Two blades opening: teeth on steel, sliding up. Low steel and grit keep it from glass, and from the clear notes of good news."""
    t = clock(seconds)
    x = t / seconds
    teeth = 0.45 + 0.55 * (0.5 + 0.5 * np.sin(2 * np.pi * 74 * t)) ** 3
    slide = np.cumsum(0.94 + 0.12 * x) / RATE
    edge = 0.5 * np.sin(2 * np.pi * 3300 * slide) + 0.4 * np.sin(2 * np.pi * 4800 * slide)
    low = 0.45 * (np.sin(2 * np.pi * 980 * t) + 0.6 * np.sin(2 * np.pi * 1400 * t))
    grit = 0.9 * band(noise(len(t), 5010), 2700, 5600, 3) + 0.1 * band(noise(len(t), 5012), 700, 2200, 2)
    return upto((edge + low + grit) * teeth, 0.75, 0.8)


def gurgle(seconds):
    """Water coming up a pipe: bubbles at an even pace, each a little higher, in a hollow tube."""
    out = np.zeros(len(clock(seconds)))
    for i, at in enumerate(np.arange(0, seconds - 0.03, 0.082)):
        x = at / seconds
        sound = bubble(210 + 190 * x + (26 if i % 2 else -18), 0.1, 1.5)
        start = int(at * RATE)
        out[start:start + len(sound)] += sound[: len(out) - start]
    t = clock(seconds)
    return upto(out + 0.35 * band(noise(len(t), 5020), 180, 520, 2) * (0.6 + 0.4 * np.sin(2 * np.pi * 12.2 * t)), 0.8, 0.5)


def rustle(seconds):
    """Paper pulled tighter and tighter: crackles with no beat in them, climbing, loudest at the end, and the hollow of the lamp under them."""
    t = clock(seconds)
    x = t / seconds
    rng = np.random.default_rng(5030)
    line = np.interp(t, np.linspace(0, seconds, 34), rng.uniform(0.35, 1, 34))
    paper = 1.2 * noise(len(t), 5031) * line + crumbs(seconds, 5032, 46, 600, 6000, 0.007, 1.0)[: len(t)]
    out, steps = np.zeros(len(t)), 7
    for i in range(steps):
        f = 1550 * (2500 / 1550) ** (i / (steps - 1))
        part = band(paper, f / 1.08, f * 1.08, 3)
        out += part / np.sqrt(np.mean(part ** 2)) * np.sqrt(np.clip(1 - np.abs(x * (steps - 1) - i), 0, 1))
    hollow = band(noise(len(t), 5033), 410, 495, 3)
    out += 0.25 * np.sqrt(np.mean(out ** 2) / np.mean(hollow ** 2)) * hollow
    return shape(out * (0.4 + 0.6 * x ** 1.6), 0.01, 0.012)


GIGGLES = ((560, 1.045, 5), (610, 1.03, 5), (530, 1.06, 4))  # first note, how much each climbs, how many. Never three: that is Toll.


def giggle(seconds, take):
    """Hee-hee-hee-hee-hee behind a sack: evenly, each a little higher."""
    first, climb, count = GIGGLES[take]
    out = np.zeros(len(clock(seconds)))
    for i in range(count):
        t = clock(0.13)
        f = first * climb ** i * (1 + 0.10 * np.exp(-t * 30) - 0.5 * t)
        turn = 2 * np.pi * np.cumsum(f) / RATE
        voice = sum(level * np.sin(k * turn) for k, level in ((1, 1.0), (2, 0.55), (3, 0.12), (4, 0.2), (5, 0.16)))
        breath = 0.25 * band(noise(len(t), 5040 + i + 6 * take), 900, 2600, 2)
        start = int((0.012 + i * (seconds - 0.145) / (count - 1)) * RATE)
        sound = shape(voice + breath, 0.014, 0.05)
        out[start:start + len(sound)] += sound[: len(out) - start] * (0.7 + 0.3 * i / (count - 1))
    return shape(out, 0.005, 0.005)


def mobs():
    out = {}
    for name, sound in (("trundler", creak(0.6)), ("wick-snipper", rasp(0.5)), ("downpipe", gurgle(0.7)),
                        ("moth-lamp", rustle(0.6))):
        out[f"{name}-warning"] = even(sound, -23, -6)
    out |= {f"button-thief-warning-{take + 1}": even(giggle(0.8, take), -23, -6) for take in range(len(GIGGLES))}
    # The Silt Diver warns by falling silent. One last large bubble says that the silence has begun.
    sign = layered(0.17, (0, bubble(400, 0.16, 1.6), 0.9), (0, bubble(890, 0.07, 1.6), 0.35))
    out["silt-diver-warning"] = np.concatenate([even(sign, -25, -6), np.zeros(int(round(0.8 * RATE)) - len(sign))])

    rng = np.random.default_rng(5050)
    out["silt-diver-bubbles"] = even(round_and_round(1.6, *[(at + rng.uniform(-0.03, 0.03), bubble(rng.uniform(520, 1150), rng.uniform(0.05, 0.09)), rng.uniform(0.4, 1))
                                                            for at in np.arange(0.05, 1.6, 0.11)]), -31, -12)
    clang = modes(0.16, (760, .6, 28), (1290, .5, 32), (2080, .4, 40), (3100, .2, 50))
    out["downpipe-runs"] = even(round_and_round(0.9, *[(i * 0.15 + (0.02 if i % 2 else 0), clang, (1, .6, .8, .55, .9, .6)[i]) for i in range(6)],
                                                *[(i * 0.15 + 0.05, bubble(300, 0.07), 0.2) for i in range(6)]), -31, -12)
    foot, button = modes(0.05, (980, .6, 120), (1530, .4, 140)), modes(0.05, (2900, .5, 130), (4300, .3, 150))
    out["button-thief-runs"] = even(round_and_round(0.8, *[(i * 0.1, foot, 0.8 if i % 2 else 0.6) for i in range(8)],
                                                    *[(i * 0.2 + 0.055, button, 0.35) for i in range(4)],
                                                    *[(i * 0.2, dust(0.07, 5060 + i, 300, 1200, 50), 0.4) for i in range(4)]), -31, -12)

    hits = {
        "wood": lambda b, seed: layered(0.18, (0, modes(0.17, (335 * b, .8, 36), (560 * b, .5, 46), (905 * b, .35, 62)), 0.8), (0, dust(0.05, seed, 500, 3200, 100), 0.45)),
        "metal": lambda b, seed: layered(0.24, (0, modes(0.23, (690 * b, .6, 24), (1130 * b, .5, 30), (1870 * b, .3, 36), (3050 * b, .15, 50)), 0.7),
                                         (0, dust(0.03, seed, 1500, 6000, 150), 0.4)),
        "cloth": lambda b, seed: layered(0.17, (0, drum(210 * b, 120, 0.12, 0, seed), 0.45), (0, dust(0.14, seed, 300, 1700, 34), 1.0)),
    }
    parts = {
        "wood": [(0.06, crumbs(0.4, 5100, 12, 350, 2000, 0.024), 0.8), (0.16, modes(0.2, (240, .8, 28), (415, .5, 36)), 0.5)],
        "metal": [(at, modes(0.2, (590 * k, .6, 26), (980 * k, .4, 32), (1610 * k, .3, 40)), level) for at, k, level in ((0.09, 0.9, 0.6), (0.2, 1.12, 0.4), (0.27, 0.97, 0.25))],
        "cloth": [(0.05, shape(dust(0.45, 5102, 350, 2200, 7), 0.05, 0.25), 0.7), (0.22, drum(150, 85, 0.14, 0, 5103), 0.3)],
    }
    for i, (kind, hit) in enumerate(hits.items()):
        out |= {f"mob-{kind}-hit-{take + 1}": even(hit(b, 5110 + 10 * i + take), -31, -12) for take, b in enumerate((1.0, 1.06))}
        out[f"mob-{kind}-beaten"] = even(layered(0.6, (0, hit(0.9, 5140 + i), 0.9), *parts[kind]), -27, -9)

    dry = layered(0.05, (0, modes(0.045, (3350, .5, 190), (5050, .25, 230)), 0.7), (0, dust(0.012, 5200, 4500, 11000, 350), 0.3))
    out["stray-hand-tick"] = even(dry, -41, -16)
    out["stray-hand-third"] = even(layered(0.42, (0, dry, 0.5), (0.045, modes(0.09, (1010, .7, 75), (1660, .4, 95)), 0.8),
                                           (0.05, modes(0.36, (2210, .35, 13), (3470, .25, 17), (5230, .12, 24)), 0.3)), -31, -9)
    return out


# --- The Mobs' blows, and the player's own moves ---

def strikes():
    """The blow that follows a warning: heavier and lower than your hit on the same Mob, and over at once."""
    def blow(seconds, start, end, weight, seed, *parts):
        return layered(seconds, (0, drum(start, end, 0.14, 0, seed), weight), *parts)

    made = {
        "cloth": blow(0.3, 170, 85, 0.45, 6000, (0, dust(0.26, 6001, 260, 1300, 17), 1.6)),
        "wood": blow(0.26, 150, 80, 0.3, 6010, (0, modes(0.24, (228, .7, 22), (371, .8, 28), (640, .6, 38), (1050, .3, 52)), 0.9),
                     (0, dust(0.04, 6011, 500, 2600, 100), 0.6)),
        "metal": blow(0.32, 140, 80, 0.4, 6020, (0, modes(0.3, (520, .6, 17), (865, .55, 21), (1490, .4, 26), (2470, .25, 34)), 0.8),
                      (0, dust(0.04, 6021, 1200, 5000, 110), 0.5)),
        "jelly": blow(0.3, 190, 90, 0.35, 6030, *[(0.02 + 0.055 * i, bubble(f, 0.09, 0.6), 0.6 - 0.1 * i) for i, f in enumerate((900, 700, 540))],
                      (0, dust(0.12, 6031, 500, 1100, 26), 0.8)),
        "stone": blow(0.36, 120, 62, 0.35, 6040, (0, dust(0.1, 6041, 700, 2800, 42), 1.6), (0.05, crumbs(0.28, 6042, 9, 700, 2400, 0.02), 0.9)),
        "ice": blow(0.34, 230, 150, 0.2, 6050, (0, modes(0.16, (1370, .5, 48), (2190, .45, 58), (3480, .25, 75)), 0.8),
                    (0, dust(0.05, 6051, 1500, 6000, 90), 0.5), (0.05, crumbs(0.26, 6052, 14, 1500, 4200, 0.01), 0.6)),
    }
    return {f"mob-{kind}-strike": even(shape(band(sound, 60, RATE / 2, 2), 0.0012, 0.03), -27, -9) for kind, sound in made.items()}


def plucked(name, seconds, die):
    """Your thread: a string pulled once. Its high parts are what tells it from glass and from wood."""
    f, t = pitch(name), clock(seconds)
    out = sum(np.sin(2 * np.pi * f * k * t) * np.exp(-t * die * (1 + 0.2 * (k - 1))) / k ** 0.7 for k in range(1, 11))
    return shape(out, 0.003, seconds * 0.35)


HEAL_SECONDS = 0.8  # healSeconds in CombatSettings.asset


def own_moves():
    """Heard more than anything but digging: cloth and air, no clear note but where something good has happened."""
    out = {}
    for i, b in enumerate(BENDS):
        leap = layered(0.13, (0, air(0.12, 7000 + i, 380 * b, 1900 * b, 0.35), 1.0))
        out[f"jump-{i + 1}"] = even(leap, -43, -16)
        feet = layered(0.13, (0, drum(165 * b, 95, 0.09, 0, 7010 + i), 0.35), (0.004, dust(0.11, 7020 + i, 240 * b, 1000 * b, 42), 1.0))
        out[f"land-{i + 1}"] = even(shape(band(feet, 80, RATE / 2, 2), 0.0012, 0.02), -42, -16)
        # Nothing between 1000 and 3000 Hz: that is where the Moth Lamp warns.
        rush = air(0.2, 7030 + i, 350 * b, 900 * b, 0.25) + 0.25 * air(0.2, 7040 + i, 3500 * b, 7000 * b, 0.4)
        out[f"dash-{i + 1}"] = even(shape(rush, 0.01, 0.06), -38, -16)
    out["tether-hold"] = even(layered(0.42, (0, plucked("D5", 0.3, 14), 0.5), (0.055, plucked("A5", 0.36, 11), 0.6), (0, dust(0.02, 7050, 1500, 4500, 200), 0.3)), -35, -12)
    out["tether-let-go"] = even(layered(0.26, (0, plucked("A5", 0.12, 26), 0.5), (0.05, plucked("D5", 0.2, 24), 0.55)), -39, -14)

    # It grows for as long as healing takes, and the glass note at its end says that the Light has arrived.
    t = clock(HEAL_SECONDS)
    warm = sum(np.sin(2 * np.pi * pitch(name) * t * (1 + k * 0.0015)) * np.clip((t - at) / 0.25, 0, 1)
               for name, at in (("D4", 0), ("F4", 0.25), ("A4", 0.5)) for k in (-1, 1)) * 0.2
    breath = band(noise(len(t), 7060), 500, 1600, 2) * 0.12
    healing = even(layered(1.35, (0, shape((warm + breath) * (0.15 + 0.85 * t / HEAL_SECONDS), 0.05, 0.12), 0.8),
                           (HEAL_SECONDS, stroke("F5", 0.5, 8), 0.3), (HEAL_SECONDS, stroke("A5", 0.5, 7), 0.4)), -34, -12)
    # Two files, because the note may only come when the healing has succeeded. One after the other they are one sound.
    out["heal-rise"], out["heal-done"] = healing[:len(t)], healing[len(t):]
    # A lamp that catches: one tick of iron and flint, a puff, and D and A together on glass. One event, no row of ticks.
    out["lamp-touched"] = even(layered(0.95, (0, modes(0.06, (820, .5, 90), (1370, .4, 110)), 0.4),
                                       (0, dust(0.04, 7071, 2500, 7000, 90), 1.6), (0.03, air(0.4, 7070, 180, 500, 0.2), 0.4),
                                       (0.09, stroke("D4", 0.8, 5), 0.3), (0.09, stroke("D5", 0.8, 5), 0.3),
                                       (0.09, stroke("A5", 0.8, 5), 0.6)), -32, -9)
    return out


def lost_postman():
    """All paper, as he is. Never a crackle that climbs: that is a warning."""
    flutter = clock(0.3)
    flies = air(0.3, 7101, 3000, 7500, 0.15) * (0.5 + 0.5 * np.sin(2 * np.pi * 27 * flutter))
    batted = layered(0.36, (0, dust(0.07, 7100, 600, 4500, 65), 1.0), (0, modes(0.06, (380, .6, 70), (690, .4, 90)), 0.9), (0.04, flies, 0.5))
    # He bends, the paper gives way slowly and sinks; then he is up again with one small fold.
    t = clock(0.5)
    sinks = sum(band(noise(len(t), 7110 + i), f / 1.3, f * 1.3, 3) * np.clip(1 - np.abs(t / 0.5 * 3 - i - 0.3), 0, 1)
                for i, f in enumerate((1500, 1000, 650, 430)))
    bow = layered(0.75, (0, shape(sinks * (0.6 + 0.4 * noise(len(t), 7115)), 0.04, 0.15), 1.0), (0.56, crumbs(0.13, 7116, 7, 500, 1500, 0.01), 0.5))
    # Two folds open and are smoothed flat with the hand.
    fold = [layered(0.14, (0, crumbs(0.13, 7120 + i, 9, 900, 5000, 0.007), 1.0), (0, dust(0.05, 7122 + i, 700, 3500, 60), 0.6)) for i in range(2)]
    read = layered(0.8, (0, fold[0], 0.7), (0.2, fold[1], 0.9), (0.38, air(0.36, 7125, 300, 1300, 0.3), 0.7))
    return {"letter-batted": even(batted, -31, -9), "postman-bow": even(bow, -37, -14), "map-read": even(read, -36, -14)}


def moves():
    return strikes() | own_moves() | lost_postman()


# --- The first six traps, and the forge ---

# Seconds from the first sign to the act: docs/sandbox/step-3-numbers.md, 3C. A trip thread has no warning of its own.
TRAP_WARNS = {"pin-organ": 0.6, "spring-plate": 0.5, "hour-weight": 0.9, "steam-valve": 0.7, "popper-mine": 0.9}
PINS_AT = (0.6, 0.7, 0.8, 0.9, 1.0)
PIN_FLIES = 0.75  # 12 Blocks at 16
ORGAN_RESTS, JET_SECONDS = 2.0, 1.5
WEIGHT_LANDS, WEIGHT_STOPS = 1.1, 2.4  # in the trial of 3C


def trap_warnings():
    """Each with a place of its own among the pitches from its first moment: you have no time to hear it out."""
    out = {}
    # A key in a cold lock: five even clicks of its ratchet, one for each pin, over a dull scrape.
    t = clock(0.6)
    turns = 0.15 * band(noise(len(t), 8000), 700, 2000, 2) * (1 + 0.5 * np.sin(2 * np.pi * 50 * t))
    clicks = [(0.12 * i, layered(0.12, (0, modes(0.12, *((f * 1.035 ** i, level, die) for f, level, die in ((980, .6, 9), (1600, .45, 9), (2900, .2, 9)))), 0.9),
                                 (0, dust(0.02, 8001 + i, 1200, 4000, 200), 0.35)), 1.0) for i in range(5)]
    out["pin-organ"] = upto(layered(0.6, (0, turns, 1.0), *clicks), 0.9, 0.9)

    # One click, and then steel that is drawn tight and trembles.
    t = clock(0.5)
    turn = 2 * np.pi * np.cumsum(620 * (1000 / 620) ** (t / 0.5)) / RATE
    steel = 0.5 * (np.sin(turn) + 0.4 * np.sin(2.76 * turn) + 0.2 * np.sin(5.4 * turn)) * (0.45 + 0.55 * (0.5 + 0.5 * np.sin(2 * np.pi * 38 * t)) ** 2)
    click = layered(0.08, (0, modes(0.07, (840, .6, 70), (2350, .5, 80), (4100, .3, 100)), 1.0), (0, dust(0.02, 8020, 1500, 6000, 200), 0.8))
    out["spring-plate"] = upto(layered(0.5, (0, steel, 1.0), (0, click, 1.2)), 0.7, 0.6)

    # Heavy links slipping, with no beat in them, and the weight humming under them.
    t, rng, count = clock(0.9), np.random.default_rng(8030), 34
    links = []
    for at in (np.arange(count) + rng.uniform(-0.35, 0.35, count)).clip(0) * 0.9 / count:
        f = np.exp(rng.uniform(np.log(600), np.log(1700)))
        links.append((at, modes(0.09, (f, .5, 50), (f * 1.52, .4, 60), (f * 2.41, .25, 80)), rng.uniform(0.5, 1)))
    out["hour-weight"] = upto(layered(0.9, *links) + 2.7 * band(noise(len(t), 8031), 90, 200, 2), 0.7, 0.6)

    # A whistle that climbs and never wobbles: the kettle's is the one that does.
    t = clock(0.7)
    turn = 2 * np.pi * np.cumsum(1080 + 370 * (t / 0.7) ** 0.7) / RATE
    out["steam-valve"] = upto(np.sin(turn) + 0.12 * np.sin(2 * turn) + 0.25 * band(noise(len(t), 8040), 4500, 8000, 2), 0.7, 0.6)

    # A fuse that spits, and the paper drum it stands in. The drum keeps it from being sharp.
    t, rng = clock(0.9), np.random.default_rng(8050)
    spits = np.interp(t, np.linspace(0, 0.9, 90), 0.8 + 0.2 * rng.uniform(0, 1, 90) ** 1.6)
    out["popper-mine"] = upto(band(noise(len(t), 8051), 2400, 5000, 3) * spits + 0.5 * crumbs(0.9, 8052, 40, 2400, 5000, 0.005, 1.0)[: len(t)]
                              + 3.0 * band(noise(len(t), 8053), 330, 560, 3), 0.7, 0.6)
    return {f"{name}-warning": even(sound, -23, -6) for name, sound in out.items()}


def around_and_around(seconds, seed, low, high):
    """Noise whose end runs on into its beginning."""
    count = len(clock(seconds))
    freq, wave_parts = np.fft.rfftfreq(count, 1 / RATE), np.fft.rfft(noise(count, seed))
    out = np.fft.irfft(wave_parts / np.sqrt((1 + (low / np.maximum(freq, 1)) ** 8) * (1 + (freq / high) ** 8)), count)
    return out / np.sqrt(np.mean(out ** 2))


def trap_acts():
    out = {}
    # Five pipes going down to D. Whoever hears three of them knows that two are still coming.
    for i, name in enumerate(("A4", "G4", "F4", "Eb4", "D4")):
        f, t = pitch(name), clock(0.2)
        pipe = sum(np.sin(2 * np.pi * f * k * t) / k ** 0.9 for k in (1, 3, 5, 7)) * np.exp(-t * 14)
        out[f"pin-organ-pin-{i + 1}"] = even(layered(0.2, (0, shape(pipe, 0.004, 0.06), 0.6), (0, dust(0.05, 8100 + i, 900, 3800, 80), 0.9),
                                                     (0, modes(0.05, (212, .7, 60), (1490, .3, 90)), 0.5)), -29, -9)
    out["pin-organ-stone"] = even(layered(0.14, (0, modes(0.12, (2140, .5, 42), (3390, .35, 55), (690, .4, 80)), 0.6), (0, dust(0.03, 8110, 1200, 5000, 130), 0.7)), -36, -12)
    out["pin-organ-hits"] = even(layered(0.2, (0, drum(190, 95, 0.13, 0, 8120), 0.6), (0, modes(0.12, (740, .5, 45), (1130, .4, 55)), 0.5),
                                         (0, dust(0.06, 8121, 500, 2400, 70), 0.9)), -29, -9)
    # Five pins go back into their pipes, evenly, and the lock snaps shut: from that moment it can shoot again.
    back = modes(0.09, (520, .5, 50), (1240, .3, 70))
    snap = layered(0.08, (0, modes(0.07, (980, .6, 75), (1650, .45, 85)), 1.0), (0, dust(0.02, 8130, 1200, 4000, 200), 0.6))
    out["pin-organ-rests"] = even(layered(ORGAN_RESTS, *[(0.15 + 0.34 * i, back, 0.5) for i in range(5)], (ORGAN_RESTS - 0.09, snap, 1.0)), -39, -12)

    # A dry cord that gives way with a tick. No note, for a note on a string is your own thread.
    out["trip-thread-touched"] = even(layered(0.1, (0, modes(0.07, (236, .7, 70), (702, .6, 80), (1130, .3, 100)), 0.9), (0, dust(0.02, 8200, 4000, 9000, 200), 0.7),
                                              (0.035, modes(0.06, (590, .5, 90), (905, .3, 100)), 0.5)), -31, -9)

    t = clock(0.42)
    boing = np.sin(2 * np.pi * np.cumsum(250 + 190 * np.exp(-t * 7) * (1 + 0.45 * np.sin(2 * np.pi * 17 * t))) / RATE)
    out["spring-plate-throws"] = even(layered(0.42, (0, shape((boing + 0.4 * boing ** 3) * np.exp(-t * 8), 0.002, 0.1), 0.7),
                                              (0, dust(0.06, 8300, 700, 3500, 70), 0.9), (0.01, air(0.25, 8301, 500, 2200, 0.2), 0.5)), -28, -9)

    # The fall is longer than any fall: the landing cuts it off.
    t = clock(0.6)
    out["hour-weight-falls"] = even(shape(band(noise(len(t), 8400), 220, 900, 2) * (0.4 + 0.6 * t / 0.6) + 0.5 * sweep(330, 190, 0.6), 0.02, 0.02), -31, -12)
    iron = modes(0.5, (173, .7, 11), (291, .5, 15), (467, .35, 22), (811, .2, 34))
    out["hour-weight-lands"] = even(shape(band(layered(0.6, (0, drum(110, 48, 0.3, 0, 8410), 0.9), (0, iron, 0.7), (0, dust(0.1, 8411, 300, 2200, 45), 1.1),
                                                       (0.06, crumbs(0.4, 8412, 14, 400, 1900, 0.02), 0.6)), 45, RATE / 2, 2), 0.0012, 0.1), -23, -6)
    # One second that runs on into itself: a rumble with a flat place that comes round four times.
    t = np.arange(RATE) / RATE
    rolls = around_and_around(1.0, 8420, 70, 260) * (0.75 + 0.25 * np.cos(2 * np.pi * 4 * t)) + 0.35 * around_and_around(1.0, 8421, 350, 1100) * (0.5 + 0.5 * np.cos(2 * np.pi * 4 * t)) ** 3
    out["hour-weight-rolls"] = even(rolls - rolls.mean(), -28, -9)
    out["hour-weight-wall"] = even(shape(band(layered(0.7, (0, drum(130, 55, 0.24, 0, 8430), 0.8), (0, dust(0.14, 8431, 500, 2800, 32), 1.4), (0.02, iron, 0.4),
                                                      (0.05, crumbs(0.6, 8432, 26, 500, 2600, 0.02), 1.0)), 45, RATE / 2, 2), 0.0012, 0.1), -24, -6)

    # The jet is even from its first moment to its last. While you hear it, it hurts; when it stops, it is over.
    t = clock(JET_SECONDS)
    # It leaves room between 1500 and 2700 Hz, where the Moth Lamp warns.
    jet = 0.9 * band(noise(len(t), 8500), 600, 1400, 3) + 0.9 * band(noise(len(t), 8501), 180, 520, 2) + 0.6 * band(noise(len(t), 8502), 2900, 5600, 3)
    out["steam-valve-jet"] = even(shape(jet, 0.015, 0.015), -27, -9)
    drip = [(at, bubble(f, 0.06, 1.5), level) for at, f, level in ((0.3, 720, 0.4), (0.46, 610, 0.3))]
    out["steam-valve-ends"] = even(layered(0.6, (0, dust(0.35, 8510, 250, 1100, 13), 1.0), *drip), -37, -12)

    out["popper-mine-bang"] = even(shape(band(layered(0.8, (0, drum(150, 42, 0.35, 0, 8600), 1.0), (0, dust(0.22, 8601, 250, 4500, 24), 2.0),
                                                      (0.08, crumbs(0.65, 8602, 34, 400, 2400, 0.018), 0.8)), 45, RATE / 2, 2), 0.0012, 0.15), -21, -5)
    return out


def forge():
    """Good news, but of iron and fire: no bronze, no clear ring. Those are Old Hush's."""
    def warm(name, seconds, die):
        f, t = pitch(name), clock(seconds)
        return shape((np.sin(2 * np.pi * f * t) + 0.2 * np.sin(2 * np.pi * f * 3.93 * t) * np.exp(-t * 60)) * np.exp(-t * die), 0.006, seconds * 0.4)
    hammer = layered(0.3, (0, modes(0.28, (637, .6, 16), (1315, .5, 20), (2230, .35, 26)), 0.9), (0, drum(140, 80, 0.12, 0, 8700), 0.2), (0, dust(0.03, 8701, 1200, 4500, 130), 0.6))
    breath = air(0.9, 8702, 300, 1500, 0.35)
    return {
        "forge-grows": even(layered(2.1, (0, hammer, 0.6), (0.36, hammer, 0.75), (0.7, breath, 1.3), (1.0, warm("D4", 1.0, 4.5), 0.45),
                                    (1.16, warm("A4", 0.9, 5), 0.5), (1.32, warm("D5", 0.75, 5), 0.5)), -30, -9),
        # The bar goes into the water and is laid down.
        "iron-bar-done": even(layered(0.95, (0, shape(band(noise(len(clock(0.42)), 8710), 1300, 4200, 2) * np.exp(-clock(0.42) * 8), 0.02, 0.1), 0.5),
                                      (0.42, modes(0.4, (611, .6, 15), (1190, .4, 22), (1964, .2, 30)), 0.7), (0.42, warm("D4", 0.45, 9), 0.4), (0.5, warm("A4", 0.42, 9), 0.35)), -34, -12),
    }


def traps():
    return trap_warnings() | trap_acts() | forge()


# --- What is heard, second by second ---

class Listening:
    def __init__(self):
        self.events, self.lines, self.now = [], [], 0.0
        self.as_in_game_from = None  # second from which nothing is raised
        self.answers = None  # what the page tells only at its very end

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


def stray_hand(hear, start, beats):
    """Swings on the beat: a hit three times a second, a tick when the next may come, and the third is the strong one."""
    for i in range(beats):
        third = i % 3 == 2
        hear.events.append((start + i * 0.34, f"blade-hit-{i % 3 + 1}", 0))
        hear.events.append((start + i * 0.34 + (0 if third else 0.33), "stray-hand-third" if third else "stray-hand-tick", 0))


HITS = ("blade-hit-1", "blade-hit-2", "blade-hit-3")


def warning_of(name, take=1):
    return f"{name}-warning-{take}" if name == "button-thief" else f"{name}-warning"


def hear_mobs(sounds):
    sounds = sounds | digging() | {name: from_game("Effects", name) for name in HITS}
    told = {"trundler": "a creak as it leans back", "wick-snipper": "a rasp as it opens", "downpipe": "it runs in its pipe, stops, and gurgles",
            "silt-diver": "bubbles, one last large one, **then silence: that is the warning**", "moth-lamp": "paper rustles",
            "button-thief": "a giggle behind you; then it runs"}
    hear = Listening()
    hear.now = 0.3
    for name, what in told.items():
        start, at, kind = hear.now, hear.now, MADE_OF[name]
        before = {"downpipe": "downpipe-runs", "silt-diver": "silt-diver-bubbles"}.get(name)
        if before:
            hear.events.append((at, before, 0))
            at += len(sounds[before]) / RATE + (0.1 if name == "downpipe" else 0)
        hear.events.append((at, warning_of(name), 0))
        at += WARNS[name]
        if name == "button-thief":
            hear.events += [(at, "button-thief-runs", 0), (at + 0.8, "button-thief-runs", 0)]
            at += 1.6
        hear.events += [(at + 0.35, f"mob-{kind}-hit-1", 0), (at + 0.7, f"mob-{kind}-hit-2", 0), (at + 1.05, f"mob-{kind}-beaten", 0)]
        title = name.replace("-", " ").title()
        hear.lines.append((start, f"**{title}:** {what}. Then two hits on it, and it is beaten ({kind})"))
        hear.now = at + 2.0
    hear.part("**Button Thief** again: its three giggles, which take turns", [warning_of("button-thief", take) for take in (1, 2, 3)], 0.95, 0.2)
    order = ("wick-snipper", "downpipe", "moth-lamp", "silt-diver", "trundler", "button-thief")
    hear.part("**Guess:** the six warnings without their names, in another order", [warning_of(name, 2) for name in order], 1.0, 0.2)
    start = hear.now
    stray_hand(hear, start, 6)
    hear.part("**Stray Hand,** six swings on the beat: a soft tick when you may strike again, and every third is the strong one", [None] * 6, 0.34, 0.6)
    start = hear.now
    stray_hand(hear, start, 18)
    hear.as_in_game_from = start
    hear.part("**All at once,** as loud as in the game: stone is dug, the Stray Hand strikes, and the six warn: Trundler, Wick Snipper, Downpipe, "
              "Silt Diver, Moth Lamp, Button Thief", (swings("stone") * 3)[:18], 1 / 3, 0.4)
    hear.events += [(start + 0.3 + 0.97 * i, warning_of(name, 3), 0) for i, name in enumerate(WARNS)]
    return hear, hear.mix(sounds, hear.now)


def bell_fight(hear, sounds, start):
    """The Bell's music and his four warnings, as loud as in the game. Gives the sounds with his among them, and the music."""
    for i, name in enumerate(WARNINGS):
        hear.events.append((start + 0.7 + 1.7 * i, name, 0))
    return sounds | {name: from_game("Effects", name) for name in WARNINGS}, from_game("Music", "bell-1-hanging") + from_game("Music", "bell-2-fighting")


HURT_PAIRS = 5


def which_landing_hurt(hear, sounds):
    """Pairs of the same landing, pick and blow. In one of the two, drawn by the seed, you are hurt."""
    first_hurts = np.random.default_rng(7200).permutation(np.arange(HURT_PAIRS) % 2 == 0)
    hear.lines.append((hear.now, f"**Which landing hurt you?** As loud as in the game: {HURT_PAIRS} pairs. In each pair you dig and land twice while a cloth "
                                 "Mob strikes, and only one of the two landings costs you health. The pairs begin at " + ", ".join(f"{hear.now + 4.4 * i:.1f}" for i in range(HURT_PAIRS))))
    for i, first in enumerate(first_hurts):
        for hurts in (first, not first):
            pick = swings("stone")[i % 4:][:3]
            hear.events += [(hear.now + k / 3, name, 0) for k, name in enumerate(pick)]
            together = [f"land-{i % 3 + 1}", "mob-cloth-strike"] + (["hurt"] if hurts else [])
            hear.events += [(hear.now + 0.72, name, 0) for name in together]
            hear.now += 1.75
        hear.now += 0.9  # a pair takes 4.4 s
    hear.answers = ", ".join(f"{i + 1}: the {'first' if first else 'second'}" for i, first in enumerate(first_hurts)) + "."
    return sounds | {"hurt": from_game("Effects", "hurt")}


def hear_moves(sounds):
    sounds = sounds | mobs() | digging()
    hear = Listening()
    hear.now = 0.3
    kinds = [name[4:-7] for name in sounds if name.endswith("-strike")]
    hear.part("**The six blows** alone: " + ", ".join(kinds), [f"mob-{kind}-strike" for kind in kinds], 0.7, 0.6)
    hear.lines.append((hear.now, "**Each warning and then its blow:** " + ", ".join(f"{name.replace('-', ' ').title()} ({MADE_OF[name]})" for name in WARNS)))
    for name, due in WARNS.items():
        hear.events += [(hear.now, warning_of(name), 0), (hear.now + due, f"mob-{MADE_OF[name]}-strike", 0)]
        hear.now += due + 0.75
    hear.now += 0.3
    def turns(name):
        return [f"{name}-{take}" for take in (1, 2, 3)]
    hear.part("**Jump and land,** three times", [name for pair in zip(turns("jump"), turns("land")) for name in pair], 0.45, 0.4)
    hear.part("**Dash,** three times", turns("dash"), 0.5, 0.4)
    hear.part("**The thread holds, and you let go,** twice", ["tether-hold", "tether-let-go"] * 2, 0.7, 0.4)
    hear.part("**Healing:** it grows as long as it takes, then one note", ["heal-rise", "heal-done"], HEAL_SECONDS, 0.3)
    hear.part("**A lamp catches:** you will wake here from now on", ["lamp-touched"], 1.1, 0.4)
    hear.part("**The Lost Postman:** you bat a letter back at him, twice; he bows; you open a map", ["letter-batted", "letter-batted", "postman-bow", "map-read"], 0.95, 0.4)
    start = hear.as_in_game_from = hear.now
    hear.part("**Out for a run,** as loud as in the game: jumping, dashing, swinging, and in between a little stone is dug", [None] * 12, 1.0, 0.3)
    for i in range(4):
        take = i % 3 + 1
        hear.events += [(start + 3 * i + at, name, 0) for at, name in (
            (0, f"jump-{take}"), (0.45, "tether-hold"), (1.15, "tether-let-go"), (1.3, f"dash-{take}"), (1.75, f"land-{take}"),
            (2.0, f"jump-{take % 3 + 1}"), (2.55, f"land-{take % 3 + 1}"))]
        hear.events += [(start + 3 * i + 1.95 + k / 3, name, 0) for k, name in enumerate(swings("stone")[2 * (i % 3):][:2])]
    start = hear.now
    fight = [f"mob-{kind}-strike" for kind in kinds] * 2
    hear.part("**In the fight,** as loud as in the game: the Bell's music and his four warnings, Slam, Sweep, Toll, Snare. Mobs strike all the time, "
              "and you jump, dash and swing", fight, 0.62, 0.3)
    hear.events += [(start + 0.31 + 0.31 * i, name, 0) for i, name in enumerate(
        ("jump-1", "dash-1", "land-1", "jump-2", "tether-hold", None, "tether-let-go", "land-2") * 3) if name]
    sounds, music = bell_fight(hear, sounds, start)
    first, last = int(start * RATE), int(hear.now * RATE)
    hear.now += 0.8
    sounds = which_landing_hurt(hear, sounds)
    out = hear.mix(sounds, hear.now)
    out[first:last] += shape(music[:last - first], 0.05, 0.5)
    return hear, out


def set_off(name, at):
    """Everything one trap sounds like from its first sign, at the times of 3C, and how long that takes."""
    pins = [(at + shot, f"pin-organ-pin-{i + 1}", 0) for i, shot in enumerate(PINS_AT)]
    stone = [(at + shot + PIN_FLIES, "pin-organ-stone", 0) for shot in PINS_AT]
    rests = PINS_AT[-1] + PIN_FLIES
    return [(at, f"{name}-warning", 0)] + {
        "pin-organ": pins + stone + [(at + rests, "pin-organ-rests", 0)],
        "spring-plate": [(at + 0.5, "spring-plate-throws", 0)],
        "hour-weight": [(at + 0.9, "falls-cut", 0), (at + WEIGHT_LANDS, "hour-weight-lands", 0), (at + WEIGHT_LANDS, "rolls-cut", 0), (at + WEIGHT_STOPS, "hour-weight-wall", 0)],
        "steam-valve": [(at + 0.7, "steam-valve-jet", 0), (at + 0.7 + JET_SECONDS, "steam-valve-ends", 0)],
        "popper-mine": [(at + 0.9, "popper-mine-bang", 0)],
    }[name], {"pin-organ": rests + ORGAN_RESTS, "spring-plate": 0.95, "hour-weight": 3.1, "steam-valve": 2.8, "popper-mine": 1.7}[name]


def hear_traps(sounds):
    falls = sounds["hour-weight-falls"][: int((WEIGHT_LANDS - 0.9) * RATE)]
    rolls = np.tile(sounds["hour-weight-rolls"], 2)[: int((WEIGHT_STOPS - WEIGHT_LANDS) * RATE)]
    sounds = sounds | digging() | {"falls-cut": shape(falls, 0.01, 0.01), "rolls-cut": shape(rolls, 0.01, 0.01)}
    hear = Listening()
    hear.now = 0.3
    hear.part("**Five warnings,** without their names. Something is about to happen: what?",
              [f"{name}-warning" for name in ("popper-mine", "spring-plate", "steam-valve", "pin-organ", "hour-weight")], 1.4, 0.5)
    told = {"pin-organ": "**Pin organ:** the key turns, five pins fly and hit stone, five go back, and it snaps shut: ready again",
            "spring-plate": "**Spring plate:** a click, steel is drawn tight, and it throws you",
            "hour-weight": "**Hour weight:** the chain rattles, it falls, rolls, and meets the wall",
            "steam-valve": "**Steam valve:** it whistles, the jet for 1.5 s, and it is over",
            "popper-mine": "**Popper mine:** the fuse, and the bang"}
    for name, what in told.items():
        events, takes = set_off(name, hear.now)
        hear.events += events
        hear.lines.append((hear.now, what))
        hear.now += takes + 0.4
        if name == "pin-organ":
            hear.part("**Trip thread:** touched, twice. **Then a pin that hits you** instead of stone", ["trip-thread-touched"] * 2 + ["pin-organ-pin-2", "pin-organ-hits"], 0.45, 0.4)
    hear.part("**The forge grows,** and a bar of cold iron is done", ["forge-grows", "iron-bar-done"], 2.3, -1.0)
    start = hear.as_in_game_from = hear.now
    hear.lines.append((start, "**Two at once,** as loud as in the game, while stone is dug: pin organ and steam valve, then hour weight and popper mine"))
    for pair in (("pin-organ", "steam-valve"), ("hour-weight", "popper-mine")):
        for name in pair:
            hear.events += [event for event in set_off(name, hear.now)[0] if event[1] != "pin-organ-rests"]
        hear.events += [(hear.now + k / 3, name, 0) for k, name in enumerate((swings("stone") * 2)[:8])]
        hear.now += 3.2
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


LOOPS = ("hour-weight-rolls", "silt-diver-bubbles", "downpipe-runs", "button-thief-runs")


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
    return [f"{name}: {f}" for f in found if not (name in LOOPS and "silence" in f)]


def thirds(sound):
    """How much of it lies in each third of an octave from 100 Hz to 13 kHz, in dB of its whole."""
    freq, power = energy(np.concatenate([sound, np.zeros(max(0, RATE // 2 - len(sound)))]))
    edges = 100 * 2 ** (np.arange(0, 22) / 3)
    part = np.array([power[(freq >= a) & (freq < b)].sum() for a, b in zip(edges, edges[1:])])
    return np.maximum(10 * np.log10(part / part.sum() + 1e-12), -35)


def unlike(some, others):
    """How far apart two sounds are in dB, over all their takes: the Game Director's measure. We want 7 or more."""
    return np.mean([np.sqrt(np.mean((thirds(a) - thirds(b)) ** 2)) for a in some for b in others])


def stands_out(warning, other, only_while_it_sounds=False):
    """Share of the warning's moments (46 ms) in which some third of an octave of it is 6 dB above everything else."""
    size, edges = 2048, 100 * 2 ** (np.arange(0, 22) / 3)
    freq = np.fft.rfftfreq(size, 1 / RATE)

    def bands(sound):
        frames = np.array([sound[i:i + size] * np.hanning(size) for i in range(0, len(warning) - size, size // 2)])
        power = np.abs(np.fft.rfft(frames)) ** 2
        return np.array([power[:, (freq >= a) & (freq < b)].sum(axis=1) for a, b in zip(edges, edges[1:])]) + 1e-9

    own = bands(warning)
    counts = own.sum(axis=0) > (own.sum(axis=0).max() / 100 if only_while_it_sounds else 0)
    return 100 * np.mean((own > 4 * bands(other)).any(axis=0)[counts])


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


def mob_warnings(sounds):
    """The Game Director's three aims: they end in time, they are heard, and no two are alike."""
    busy = sounds | digging() | {name: from_game("Effects", name) for name in HITS}
    text = ["", "**The warnings,** counted only while they sound (less than 20 dB under their loudest moment), over stone being dug and the "
            "Stray Hand together, from twelve different moments of both. On top means 6 dB in some third of an octave.", "",
            "| Warning | Attack in the sheet, s | Sound ends, s | On top, mean | On top, worst | Middle, first to last quarter, Hz | Last quarter against the loudest before, dB |", "|---|---|---|---|---|---|---|"]
    every = {name: [sound for key, sound in sounds.items() if key.startswith(f"{name}-warning")] for name in WARNS}
    for name, due in WARNS.items():
        shares = []
        for i in range(12):
            hear = Listening()
            hear.part("", swings("stone"), 1 / 3)
            stray_hand(hear, 0, 6)
            first = int((0.09 * i) * RATE)
            other = hear.mix(busy, 2.2)[first:]
            shares += [stands_out(warning, other[: len(warning)], True) for warning in every[name]]
        warning = every[name][0]
        ends = [np.nonzero(np.abs(take) > np.abs(take).max() / 10)[0][-1] / RATE for take in every[name]]
        said = f"{min(ends):.2f}" + (f", then silence to {len(warning) / RATE:.2f}" if name == "silt-diver" else "")
        parts = [np.array_split(take[: int(end * RATE)], 4) for take, end in zip(every[name], ends)]
        climbs = " to ".join(f"{np.mean([middle(part[k]) for part in parts]):.0f}" for k in (0, 3))
        grows = np.mean([20 * np.log10(np.sqrt(np.mean(part[3] ** 2) / max(np.mean(p ** 2) for p in part[:3]))) for part in parts])
        text.append(f"| `{name}-warning` | {due:.2f} | {said} | {np.mean(shares):.0f}% | {min(shares):.0f}% | {climbs} | {grows:+.1f} |")

    def nearest(some, others):
        return min(unlike([a], [b]) for a in some for b in others)
    glass = {"Glass, a blow": "dig-glass-hit", "Glass breaks": "dig-glass-break", "Glass set down": "place-glass", "Stray Hand's tick": "stray-hand-tick",
             "Any Rarity": "rarity", "Picking up": "pickup", "Crafting": "craft", "Refused": "refused", "Any Block": ("dig", "place")}
    around = busy | placing() | rarities() | things()
    rows = (every | {name[5:-8].title() + " (Bell)": [from_game("Effects", name)] for name in WARNINGS}
            | {said: [sound for key, sound in around.items() if key.startswith(start)] for said, start in glass.items()}
            | {"Downpipe's run": [sounds["downpipe-runs"]]})
    text += ["", "**How far apart the warnings are, in dB,** always the two takes that are nearest:", "", "| | " + " | ".join(WARNS) + " |", "|---" * (len(WARNS) + 1) + "|"]
    text += [f"| **{a}** | " + " | ".join("–" if a == b else f"{nearest(rows[a], every[b]):.1f}" for b in WARNS) + " |" for a in rows]
    return text


FIRST = 0.2  # seconds in which a warning must already be told from the others


def first_moment(sound):
    return shape(sound[: int(FIRST * RATE)], 0.001, 0.02)


def harshness(sound):
    """The loudest moment between 2000 and 9000 Hz, where ears tire first, in dB."""
    part = band(sound, 2000, 9000, 4)
    return max(20 * np.log10(np.sqrt(np.mean(part[i:i + 2048] ** 2))) for i in range(0, max(1, len(part) - 2048), 512))


def around_traps(sounds):
    """The Producer's aims: told apart in 0.2 s, louder than what goes on, never sharp, and two at once stay two."""
    other = mobs()
    busy = other | strikes() | own_moves() | digging() | {name: from_game("Effects", name) for name in HITS}
    own = {name: sounds[f"{name}-warning"] for name in TRAP_WARNS}
    families = {"the other traps": own | {"trip-thread": sounds["trip-thread-touched"]},
                "the six Mobs": {name: sound for name, sound in other.items() if "-warning" in name},
                "the Bell": {name: from_game("Effects", name) for name in WARNINGS}}
    spectra = {title: {name: thirds(first_moment(sound)) for name, sound in family.items()} for title, family in families.items()}
    text = ["", "**The warnings.** *On top* is measured as for the Mobs, over stone being dug, the Stray Hand and Mobs' blows together, from twelve starts. "
            f"The distances are those of the first {FIRST} s alone. Sharpness is the loudest moment between 2000 and 9000 Hz; the Wick Snipper of file 5 has "
            f"{harshness(other['wick-snipper-warning']):.1f} dB there.", "",
            "| Warning | In the numbers, s | Sound ends, s | On top, mean | On top, worst | Sharpness, dB | Above 5000 Hz | " + " | ".join(f"Nearest of {title}" for title in families) + " |",
            "|---" * (7 + len(families)) + "|"]
    for name, sound in own.items():
        shares = []
        for i in range(12):
            hear = Listening()
            hear.part("", swings("stone"), 1 / 3)
            stray_hand(hear, 0, 6)
            hear.events += [(0.2 + 0.6 * k, f"mob-{kind}-strike", 0) for k, kind in enumerate(("wood", "metal", "cloth", "stone"))]
            first = int(0.09 * i * RATE)
            shares.append(stands_out(sound, hear.mix(busy, 2.4)[first:first + len(sound)], True))
        ends = np.nonzero(np.abs(sound) > np.abs(sound).max() / 10)[0][-1] / RATE
        start = thirds(first_moment(sound))
        near = [min((np.sqrt(np.mean((start - its) ** 2)), which) for which, its in family.items() if which != name) for family in spectra.values()]
        text.append(f"| `{name}-warning` | {TRAP_WARNS[name]:.2f} | {ends:.2f} | {np.mean(shares):.0f}% | {min(shares):.0f}% | {harshness(sound):.1f} | {share(sound)[3]:.0f}% | "
                    + " | ".join(f"{far:.1f} `{which}`" for far, which in near) + " |")
    text += ["", "**Two at once:** in how much of its time the warning on the left is on top somewhere, while the other trap begins at the same moment and goes on "
             "(its warning and its act):", "", "| | " + " | ".join(own) + " |", "|---" * (len(own) + 1) + "|"]
    cut = {"falls-cut": sounds["hour-weight-falls"], "rolls-cut": np.tile(sounds["hour-weight-rolls"], 2)}
    for name, sound in own.items():
        cells = []
        for under in own:
            hear = Listening()
            hear.events = set_off(under, 0)[0]
            cells.append("–" if under == name else f"{stands_out(sound, hear.mix(sounds | cut, 2)[: len(sound)], True):.0f}%")
        text.append(f"| **{name}** | " + " | ".join(cells) + " |")
    text += ["", "**A warning that begins in the middle of another trap's act:**", "", "| Warning | five pins | the weight rolls | the jet | the bang |", "|---|---|---|---|---|"]
    acts = {"pins": [(0.1 * i, f"pin-organ-pin-{i + 1}", 0) for i in range(5)], "rolls": [(0, "rolls-cut", 0)], "jet": [(0, "steam-valve-jet", 0)], "bang": [(0, "popper-mine-bang", 0)]}
    for name, sound in own.items():
        cells = []
        for events in acts.values():
            hear = Listening()
            hear.events = events
            cells.append(f"{stands_out(sound, hear.mix(sounds | cut, 2)[: len(sound)], True):.0f}%")
        text.append(f"| **{name}** | " + " | ".join(cells) + " |")
    acting = {name: sound for name, sound in sounds.items() if not name.endswith("-warning")}
    return text + around_moves(acting, trap_trains(sounds), {"your moves, Mobs' blows": strikes() | own_moves()})


def trap_trains(sounds):
    return {"five pins": ([f"pin-organ-pin-{i}" for i in range(1, 6)] + [None] * 32, 0.1), "the weight rolls": (["hour-weight-rolls"], 1.0), "the jet": (["steam-valve-jet"], JET_SECONDS),
            "a bang": (["popper-mine-bang"], 1.0), "the weight lands": (["hour-weight-lands"], 1.0), "a spring throws": (["spring-plate-throws"], 1.0)}


def around_moves(sounds, trains=None, more=()):
    """For each new sound the nearest of everything it could be taken for, and whether it covers a Mob's warning."""
    other = mobs()
    families = {
        "a Mob's warning": {name: sound for name, sound in other.items() if "-warning" in name},
        "the Bell's warnings": {name: from_game("Effects", name) for name in WARNINGS},
        "a Rarity": rarities(),
        "digging, placing": digging() | placing(),
        "hits, and what the game has": {name: sound for name, sound in (other | things()).items() if "-warning" not in name}
        | {name: from_game("Effects", name) for name in (*HITS, "hurt", "tether-friend", "ghost-revived")},
        **dict(more),
        "the others here": sounds,
    }
    spectra = {title: {name: thirds(sound) for name, sound in family.items()} for title, family in families.items()}
    text = ["", "**The nearest neighbours, in dB** (we want 7 or more, or a clearly different rhythm):", "",
            "| File | " + " | ".join(families) + " |", "|---" * (len(families) + 1) + "|"]
    for name, sound in sounds.items():
        own, cells = thirds(sound), []
        for family in spectra.values():
            far, which = min((np.sqrt(np.mean((own - its) ** 2)), other_name) for other_name, its in family.items()
                             if re.sub(r"-\d$", "", other_name) != re.sub(r"-\d$", "", name))
            cells.append(f"{far:.1f} `{which}`")
        text.append(f"| `{name}` | " + " | ".join(cells) + " |")
    text += ["", "**The Mobs' warnings over it,** in how much of its time each is clearly on top (6 dB, in some third of an octave), while the sounds "
             "on the left come again and again. The worst of six starts:", "", "| Over it | " + " | ".join(WARNS) + " |", "|---" * (len(WARNS) + 1) + "|"]
    for what, (names, step) in (trains or moves_trains(sounds)).items():
        hear = Listening()
        hear.part("", names * 12, step)
        busy = hear.mix(sounds, 3)
        shares = []
        for name in WARNS:
            warning = other[warning_of(name)]
            starts = [int(0.1 * i * RATE) for i in range(6)]
            shares.append(min(stands_out(warning, busy[at:at + len(warning)], True) for at in starts))
        text.append(f"| {what} | " + " | ".join(f"{s:.0f}%" for s in shares) + " |")
    return text


def moves_trains(sounds):
    """What can come again and again, and how fast."""
    trains = {f"{name[4:-7]} strikes": ([name], 0.6) for name in sounds if name.endswith("-strike")}
    takes = range(1, 4)
    trains |= {"jump and land": ([f"{name}-{i}" for i in takes for name in ("jump", "land")], 0.3), "dash": ([f"dash-{i}" for i in takes], 0.51),
               "the thread": (["tether-hold", "tether-let-go"], 0.35), "heal": (["heal-rise", "heal-done"], HEAL_SECONDS), "lamp-touched": (["lamp-touched"], 1.0),
               "letter-batted": (["letter-batted"], 0.5)}
    return trains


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
                                                       "crafting": (["craft-done"], 1.0), "refused": (["refused"], 0.5)}),
         "mobs": ("5-mobs", mobs, hear_mobs, None),
         "moves": ("6-player-and-strikes", moves, hear_moves, moves_trains),
         "traps": ("7-traps", traps, hear_traps, trap_trains)}


def save_half(path, sound):
    """At 22,050 numbers a second. What such a file cannot hold is taken out first, or it would come back as a false tone."""
    small = band(sound, 0, HALF_RATE_HOLDS, 12)[::2]
    with wave.open(str(path), "wb") as file:
        file.setnchannels(1)
        file.setsampwidth(2)
        file.setframerate(RATE // 2)
        file.writeframes((np.clip(small, -1, 1) * 32767).round().astype("<i2").tobytes())


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("kind", choices=KINDS)
    kind = parser.parse_args().kind
    file, make, listen, trains = KINDS[kind]
    sounds = make()
    trains = trains(sounds) if callable(trains) else trains
    problems = [line for name, sound in sounds.items() for line in faults(name, sound)]
    for name, sound in sounds.items():
        save(ROOT / "audio-drafts/world" / f"{name}.wav", sound)

    hear, mix = listen(sounds)
    raised = len(mix) if hear.as_in_game_from is None else int(hear.as_in_game_from * RATE)
    mix[:raised] = scale(mix[:raised], LISTEN_LOUDER_TRAPS if kind == "traps" else LISTEN_LOUDER_MOBS if kind in ("mobs", "moves") else LISTEN_LOUDER)
    if peak_db(mix) > MAX_PEAK:
        problems.append(f"{file}: too loud, {peak_db(mix):.1f} dB. Lower LISTEN_LOUDER, so that all files stay alike")
    mix = shape(mix, 0.005, 0.05)
    problems += faults(file, mix)
    if file in HALF_RATE:
        lost = 100 * energy(mix)[1][energy(mix)[0] >= HALF_RATE_HOLDS].sum() / energy(mix)[1].sum()
        print(f"Above {HALF_RATE_HOLDS} Hz, left out of the file: {lost:.4f}% of the energy")
        save_half(ROOT / "docs/sounds" / f"{file}.wav", mix)
    else:
        save(ROOT / "docs/sounds" / f"{file}.wav", mix)

    text = [f"`{file}.wav`: {len(mix) / RATE:.1f} s, peak {peak_db(mix):.1f} dB, {loudness(mix):.1f} LUFS.", "",
            "| At second | You hear |", "|---|---|", *(f"| {at:.1f} | {what} |" for at, what in hear.lines), "",
            "**Measured** (takes of one sound are averaged, the peak is the highest):", "", *measured(sounds), *likeness(sounds, LIKENESS.get(kind, ())),
            *(mob_warnings(sounds) if kind == "mobs" else around_moves(sounds) if kind == "moves" else around_traps(sounds) if kind == "traps" else ())]
    if trains:
        text += ["", "**The Bell's warnings over it:** in how much of its time each warning is clearly on top somewhere "
                     "(6 dB, in some third of an octave).", "",
                 "| Warning | Over the fight's music alone | With this too, in the worst case |", "|---|---|---|",
                 *(f"| `{n}` | {alone:.0f}% | {worst:.0f}% ({what}) |" for n, alone, worst, what in warnings_over(sounds, trains))]
    page = ROOT / "docs/sounds/README.md"
    old = page.read_text(encoding="utf-8")
    marks = f"<!-- made: {kind} -->", f"<!-- end: {kind} -->"
    before, rest = old.split(marks[0])
    page_text = before + marks[0] + "\n" + "\n".join(text) + "\n" + marks[1] + rest.split(marks[1])[1]
    if hear.answers:
        before, rest = page_text.split("<!-- made: answers -->")
        page_text = before + "<!-- made: answers -->\n" + hear.answers + "\n<!-- end: answers -->" + rest.split("<!-- end: answers -->")[1]
    page.write_text(page_text, encoding="utf-8", newline="\n")
    print("\n".join(text))
    print("\nFaults:", *(problems or ["none"]), sep="\n  ")


if __name__ == "__main__":
    main()
