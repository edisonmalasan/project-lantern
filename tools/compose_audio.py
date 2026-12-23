"""Compose the game's music and sound effects as WAV files. Needs only Python and numpy.

    python tools/compose_audio.py            # writes everything to audio-drafts/
    python tools/compose_audio.py --out DIR
    python tools/compose_audio.py --game     # also puts the files the game uses into the Unity project

Every sound is made here from plain waves and noise: no samples, no recordings, no bought assets.
The musical ideas are explained in docs/sound-direction.md.
"""

import argparse
import hashlib
import re
import wave
from functools import lru_cache
from pathlib import Path

import numpy as np

RATE = 44100
STEPS = {"C": 0, "D": 2, "E": 4, "F": 5, "G": 7, "A": 9, "B": 11}


def pitch(name):
    """'A4' -> 440.0. Sharps are '#', flats are 'b'."""
    letter, mark, octave = re.fullmatch(r"([A-G])([#b]?)(\d)", name).groups()
    step = STEPS[letter] + {"#": 1, "b": -1, "": 0}[mark] + 12 * (int(octave) + 1)
    return 440.0 * 2 ** ((step - 69) / 12)


def clock(seconds):
    return np.arange(int(round(seconds * RATE))) / RATE


def noise(count, seed):
    return np.random.default_rng(seed).uniform(-1, 1, count)


def shape(sound, attack, release):
    """Fade both ends, so nothing clicks."""
    a, r = max(1, int(attack * RATE)), max(1, int(release * RATE))
    a, r = min(a, len(sound)), min(r, len(sound))
    out = sound.copy()
    out[:a] *= np.sin(np.linspace(0, np.pi / 2, a)) ** 2
    out[-r:] *= np.cos(np.linspace(0, np.pi / 2, r)) ** 2
    return out


def band(sound, low=0.0, high=RATE / 2, slope=4):
    """Keep the frequencies between low and high. Padded, so nothing wraps round to the start."""
    size = len(sound) + RATE // 4
    freq = np.fft.rfftfreq(size, 1 / RATE)
    gain = 1 / np.sqrt(1 + (freq / high) ** (2 * slope))
    if low > 0:
        gain *= 1 / np.sqrt(1 + (low / np.maximum(freq, 1e-6)) ** (2 * slope))
    return np.fft.irfft(np.fft.rfft(sound, size) * gain, size)[: len(sound)]


# --- Instruments. Each returns one mono note at about full scale. ---
# Notes repeat a lot, so finished ones are kept and reused. Never change a returned note in place.

@lru_cache(maxsize=48)
def bell(freq, seconds, dark=1.0):
    """A cast bell. Its third partial is a minor third, which is why the game is in D minor."""
    t = clock(seconds)
    partials = [(0.5, 0.55, 1.0), (1, 1.0, 0.75), (1.2, 0.6, 0.6), (1.5, 0.35, 0.45), (2, 0.7, 0.4),
                (2.5, 0.25, 0.25), (2.67, 0.2, 0.22), (3.01, 0.25, 0.18), (4.1, 0.18, 0.12), (5.4, 0.1, 0.08)]
    out = np.zeros_like(t)
    for ratio, level, life in partials:
        if freq * ratio < RATE / 2.2:
            wobble = 1 + 0.0006 * ratio
            wave_ = np.sin(2 * np.pi * freq * ratio * t) + 0.5 * np.sin(2 * np.pi * freq * ratio * wobble * t)
            out += level * ratio ** (-0.4 * (dark - 1)) * wave_ * np.exp(-t * 3.2 / (seconds * life))
    return shape(out / 4.5, 0.002, seconds * 0.2)


@lru_cache(maxsize=48)
def cracked(freq, seconds, seed=1):
    """The Toll: a bell with a crack through it. Its partials pull apart, buzz against each other and die early."""
    t = clock(seconds)
    partials = [(1, 1.0, 0.5), (1.045, 0.9, 0.45), (1.27, 0.8, 0.4), (1.415, 0.9, 0.45), (1.93, 0.6, 0.3),
                (2.09, 0.6, 0.28), (2.74, 0.45, 0.2), (3.37, 0.4, 0.16), (4.31, 0.3, 0.12), (5.83, 0.2, 0.08)]
    out = sum(level * np.sin(2 * np.pi * freq * ratio * t + ratio) * np.exp(-t * 5 / (seconds * life))
              for ratio, level, life in partials if freq * ratio < RATE / 2.2)
    # The two sides of the crack knock together while it rings.
    knock = 0.55 + 0.45 * np.sign(np.sin(2 * np.pi * 31 * t + 0.8 * np.sin(2 * np.pi * 7 * t)))
    rattle = band(noise(len(t), seed), 900, 5000) * knock * np.exp(-t * 7 / seconds)
    return shape(np.tanh(1.3 * out * (0.45 + 0.55 * knock)) * 0.8 + 0.5 * rattle, 0.001, seconds * 0.25)


@lru_cache(maxsize=48)
def muffled(freq, seconds):
    """The Bell before the fight: its Clapper is bound in cloth, so it can only knock."""
    return band(bell(freq, seconds, 1.5) * np.exp(-clock(seconds) * 2.5), 40, 380, 2) * 1.6


@lru_cache(maxsize=48)
def glass(freq, seconds):
    """The first thread: a small music-box note, the player's own light."""
    t = clock(seconds)
    out = (np.sin(2 * np.pi * freq * t) * np.exp(-t * 2.6)
           + 0.35 * np.sin(2 * np.pi * freq * 2.0 * t) * np.exp(-t * 4.5)
           + 0.16 * np.sin(2 * np.pi * freq * 2.76 * t) * np.exp(-t * 9)
           + 0.07 * np.sin(2 * np.pi * freq * 5.4 * t) * np.exp(-t * 22))
    return shape(out / 1.4, 0.003, seconds * 0.35)


@lru_cache(maxsize=48)
def bowed(freq, seconds, bright=9, attack=0.12, release=0.18, vibrato=0.004):
    """The second thread: a warm bowed string, the friend."""
    t = clock(seconds)
    swell = np.minimum(1, t / 0.5)
    turn = 2 * np.pi * freq * (t - vibrato / (2 * np.pi * 5.2) * swell * np.cos(2 * np.pi * 5.2 * t))
    out = np.zeros_like(t)
    for k in range(1, 28):
        if freq * k > 9000:
            break
        level = np.exp(-k / bright) / k ** 0.6
        out += level * (np.sin(k * turn) + 0.6 * np.sin(k * turn * 1.0021 + k))
    return shape(out / 2.6, attack, release)


def pad(freq, seconds, bright=4.0):
    return bowed(freq, seconds, bright=bright, attack=min(0.7, seconds * 0.3), release=min(0.8, seconds * 0.3),
                 vibrato=0.002)


@lru_cache(maxsize=48)
def choir(freq, seconds):
    """Voices on 'ah', made by strengthening the harmonics a mouth would."""
    t = clock(seconds)
    turn = 2 * np.pi * freq * (t - 0.005 / (2 * np.pi * 4.7) * np.cos(2 * np.pi * 4.7 * t))
    out = np.zeros_like(t)
    for k in range(1, 40):
        f = freq * k
        if f > 5000:
            break
        level = sum(g * np.exp(-((f - c) / w) ** 2) for c, w, g in
                    [(700, 220, 1), (1150, 200, 0.6), (2700, 350, 0.25)]) + 0.15 / k
        out += level * (np.sin(k * turn) + 0.7 * np.sin(k * turn * 1.004 + 2 * k) + 0.7 * np.sin(k * turn * 0.996 + k))
    return shape(out / 4.0, min(0.25, seconds * 0.3), min(0.4, seconds * 0.4))


@lru_cache(maxsize=48)
def low_string(freq, seconds):
    """Short, biting low note for the fight's bass."""
    t = clock(seconds)
    out = sum(np.exp(-k / 7) / k ** 0.5 * np.sin(2 * np.pi * freq * k * t + 0.3 * k) * np.exp(-t * (1.5 + 0.5 * k))
              for k in range(1, 22))
    return shape(np.tanh(1.6 * out / 2) * 0.9, 0.006, min(0.08, seconds * 0.4))


@lru_cache(maxsize=48)
def short_string(freq, seconds):
    return shape(bowed(freq, seconds, bright=7, attack=0.012, release=0.06, vibrato=0)
                 * np.exp(-clock(seconds) * 6), 0.006, 0.04)


@lru_cache(maxsize=48)
def horn(freq, seconds):
    """Carries the tune over the fight. It gets brighter as it swells, like brass."""
    t = clock(seconds)
    open_ = 2.2 + 3.5 * np.minimum(1, t / 0.18) * np.exp(-t * 0.5)
    turn = 2 * np.pi * freq * (t + 0.0025 / (2 * np.pi * 5) * np.minimum(1, t / 0.6) * np.sin(2 * np.pi * 5 * t))
    out = sum(np.exp(-k / open_) * np.sin(k * turn) for k in range(1, 18) if freq * k < 10000)
    return shape(out / 1.7, 0.04, min(0.16, seconds * 0.3))


@lru_cache(maxsize=48)
def tick(high, seed):
    """One tooth of a clock wheel."""
    t = clock(0.07)
    f = 2300 if high else 1650
    out = 0.6 * np.sin(2 * np.pi * f * t) * np.exp(-t * 130) + 0.3 * np.sin(2 * np.pi * f * 2.41 * t) * np.exp(-t * 190)
    return shape(out + 0.4 * band(noise(len(t), seed), 2500, 9000) * np.exp(-t * 260), 0.0006, 0.02)


def drum(start, end, seconds, hit=0.3, seed=1):
    t = clock(seconds)
    turn = 2 * np.pi * np.cumsum(end + (start - end) * np.exp(-t * 28)) / RATE
    out = np.sin(turn) * np.exp(-t * 4.5 / seconds) + hit * band(noise(len(t), seed), 200, 3500) * np.exp(-t * 70)
    return shape(np.tanh(1.5 * out), 0.001, seconds * 0.3)


def scrape(seconds, seed, low=1800, high=9000, die=18):
    t = clock(seconds)
    return shape(band(noise(len(t), seed), low, high) * np.exp(-t * die) * 1.6, 0.001, seconds * 0.4)


@lru_cache(maxsize=48)
def anvil(seconds, seed):
    t = clock(seconds)
    out = sum(level * np.sin(2 * np.pi * f * t) * np.exp(-t * die) for f, level, die in
              [(587, .5, 9), (932, .4, 11), (1489, .4, 14), (2217, .3, 18), (3411, .25, 26), (4870, .15, 34)])
    return shape(out / 1.6 + 0.3 * scrape(seconds, seed, 3000, 11000, 60), 0.0008, seconds * 0.3)


# --- Putting notes on a loop, in stereo ---

class Loop:
    """A stereo stretch of time that wraps round: whatever rings past the end carries on at the start."""

    def __init__(self, seconds):
        self.count = int(round(seconds * RATE))
        self.dry, self.wet = np.zeros((self.count, 2)), np.zeros((self.count, 2))

    def add(self, at, sound, level=1.0, pan=0.0, room=0.25):
        """pan: -1 is left, 1 is right. room: how much goes to the echo of the drowned city."""
        angle = (pan + 1) * np.pi / 4
        both = sound[:, None] * np.array([np.cos(angle), np.sin(angle)]) * level
        start = int(round(at * RATE))
        while len(both):
            start %= self.count
            part = both[: self.count - start]
            self.dry[start:start + len(part)] += part
            self.wet[start:start + len(part)] += part * room
            both, start = both[len(part):], start + len(part)

    def mix(self, seconds=2.6, colour=3800):
        """Add the echo. The echo wraps too, so the loop has no seam."""
        out = self.dry.copy()
        tail = hall(seconds, colour)
        for side in range(2):
            folded = np.zeros(self.count)
            for start in range(0, len(tail), self.count):
                part = tail[start:start + self.count, side]
                folded[: len(part)] += part
            out[:, side] += np.fft.irfft(np.fft.rfft(self.wet[:, side]) * np.fft.rfft(folded), self.count)
        return out


def hall(seconds, colour):
    """The echo of a big wet stone room."""
    t = clock(seconds)
    late = np.minimum(1, t / 0.03)
    sides = []
    for seed in (11, 12):
        raw = noise(len(t), seed)
        bright = band(raw, 180, colour, 1) * np.exp(-t * 6.9 / (seconds * 0.55))
        dark = band(raw, 120, colour / 3, 1) * np.exp(-t * 6.9 / seconds)
        side = (bright + dark) * late
        sides.append(side / np.sqrt(np.sum(side ** 2)))
    return np.stack(sides, axis=1)


# --- Theme: "Two Threads" (start screen). 3/4, D minor, 24 bars ---

THEME_BEAT = 60 / 84
THEME_BARS = 24

THEME_CHORDS = [  # bass, then the pad's notes
    "D2 A3 D4 F4", "C2 A3 D4 F4", "Bb1 A3 D4 F4", "A1 A3 C4 F4", "G1 Bb3 D4 G4", "F2 A3 D4 F4", "Bb1 Bb3 D4 F4", "A1 A3 D4 E4",
    "F2 A3 C4 F4", "E2 G3 C4 E4", "D2 A3 D4 F4", "Bb1 Bb3 D4 F4", "G1 Bb3 D4 G4", "A1 A3 C4 F4", "Bb1 Bb3 D4 F4", "C2 G3 C4 E4",
    "D2 A3 D4 F4", "C2 A3 D4 F4", "Bb1 A3 D4 F4", "A1 A3 C4 F4", "G1 Bb3 D4 G4", "Bb1 Bb3 D4 F4", "A1 A3 D4 E4", "A1 A3 C#4 E4",
]

THEME_FIRST = """D4:1 A4:2 | G4:1 F4:1 E4:1 | F4:2 D4:1 | C5:2 A4:1 | Bb4:1 A4:1 G4:1 | A4:2 F4:1 | G4:1 F4:1 D4:1 | E4:3 |
A4:1 C5:2 | Bb4:1 G4:2 | A4:1 D5:2 | C5:1 Bb4:1 F4:1 | G4:1 Bb4:1 D5:1 | C5:2 A4:1 | Bb4:1 A4:1 F4:1 | G4:2 E4:1 |
D4:1 A4:2 | G4:1 F4:1 E4:1 | F4:2 D4:1 | C5:2 A4:1 | Bb4:1 D5:2 | D5:1 C5:1 Bb4:1 | A4:1 D4:1 E4:1 | E4:2 C#4:1"""

THEME_SECOND = """-:1 F3:1 A3:1 | A3:2 G3:1 | Bb3:1 A3:2 | A3:1 F3:2 | D4:2 Bb3:1 | D4:1 A3:2 | Bb3:2 F3:1 | D4:1.5 C#4:1.5 |
F4:1 E4:1 C4:1 | E4:2 C4:1 | F4:2 D4:1 | D4:3 | Bb3:1 D4:2 | F4:1 C4:2 | D4:2 C4:1 | C4:2 G3:1 |
-:1 F3:1 A3:1 | A3:2 G3:1 | Bb3:1 A3:2 | A3:1 F3:2 | D4:1 G4:2 | F4:2 D4:1 | A3:3 | A3:1 G3:2"""

# --- Fight: "The Bell". 4/4, D minor with a dark Eb, 24 bars ---

FIGHT_BEAT = 60 / 138
FIGHT_BARS = 24

FIGHT_CHORDS = """D D Eb D  D D Bb A  G G D D  Eb Eb A A  D C Bb Eb  G Bb Asus A""".split()

CHORD_NOTES = {  # low to high, for the running strings
    "D": "D3 F3 A3 D4 F4", "Eb": "Eb3 G3 Bb3 Eb4 G4", "Bb": "Bb2 D3 F3 Bb3 D4", "A": "A2 C#3 E3 A3 C#4",
    "G": "G2 Bb2 D3 G3 Bb3", "C": "C3 E3 G3 C4 E4", "Asus": "A2 D3 E3 A3 D4",
}
CHORD_BASS = {"D": "D2", "Eb": "Eb2", "Bb": "Bb1", "A": "A1", "G": "G1", "C": "C2", "Asus": "A1"}

FIGHT_FIRST = """D4:1.5 A4:2.5 | G4:1 F4:1 E4:.5 F4:1.5 | G4:1.5 Eb4:2.5 | D4:3 -:1 | D4:1.5 A4:2.5 | C5:1 Bb4:1 A4:2 | Bb4:1.5 F4:1.5 D4:1 | E4:2 C#4:2 |
G4:1.5 D5:2.5 | C5:1 Bb4:1 A4:.5 Bb4:1.5 | A4:1.5 F4:2.5 | E4:1 F4:1 A4:2 | Bb4:1.5 G4:2.5 | Eb5:1.5 Bb4:1.5 G4:1 | A4:3 G4:1 | E4:1.5 C#4:2.5 |
A4:1.5 D5:2.5 | E5:1 D5:1 C5:2 | D5:1.5 Bb4:2.5 | Eb5:1.5 Bb4:1.5 G4:1 | D5:1.5 Bb4:1.5 G4:1 | F4:1.5 Bb4:1.5 D5:1 | E5:2 D5:2 | C#5:2 A4:2"""

FIGHT_SECOND = """-:2 F5:2 | E5:2 D5:2 | -:2 G5:2 | F5:2 A5:2 | -:2 F5:2 | A5:2 F5:2 | D5:2 F5:2 | G5:2 E5:2 |
-:2 Bb5:2 | A5:1 G5:3 | F5:2 A5:2 | D5:4 | G5:2 Bb5:2 | G5:4 | C#5:2 E5:2 | A5:4 |
F5:2 A5:2 | G5:4 | F5:2 D5:2 | G5:4 | Bb5:2 G5:2 | F5:2 Bb5:2 | A5:4 | E5:2 G5:2"""


def tune(text, beats_in_bar):
    """Turn 'D4:1 A4:2 | ...' into (beat, note, length), and check that every bar adds up."""
    notes = []
    for number, bar in enumerate(text.replace("\n", " ").split("|")):
        beat = number * beats_in_bar
        for item in bar.split():
            name, length = item.split(":")
            if name != "-":
                notes.append((beat, name, float(length)))
            beat += float(length)
        if abs(beat - (number + 1) * beats_in_bar) > 1e-9:
            raise ValueError(f"Bar {number + 1} does not add up: {bar.strip()}")
    return notes


def compose_theme():
    beat, length = THEME_BEAT, THEME_BEAT * 3 * THEME_BARS
    first, second = Loop(length), Loop(length)
    for bar, chord in enumerate(THEME_CHORDS):
        at = bar * 3 * beat
        bass, *upper = chord.split()
        first.add(at, pad(pitch(bass), 3.4 * beat, 3), 0.20, 0, 0.15)
        for i, name in enumerate(upper):
            first.add(at, pad(pitch(name), 3.5 * beat, 2.5), 0.055, (i - 1) * 0.6, 0.5)
        # Slow drops of water, following the chord.
        for i, name in enumerate([upper[0], upper[2], upper[1]]):
            first.add(at + i * beat, glass(pitch(name) * 2, 1.6), 0.05, 0.5 * (-1) ** (bar + i), 0.8)
        # A clock that has almost stopped.
        first.add(at, tick(bar % 2 == 0, bar), 0.05, 0.35, 0.8)
        if bar % 8 == 0:
            first.add(at, bell(pitch("D3"), 6, 1.6), 0.16, -0.2, 0.9)
    for at, name, beats in tune(THEME_FIRST, 3):
        first.add(at * beat, glass(pitch(name) * 2, 2.4), 0.24, -0.15, 0.6)
        first.add(at * beat, glass(pitch(name), 2.0), 0.12, -0.15, 0.4)
    for at, name, beats in tune(THEME_SECOND, 3):
        second.add(at * beat, bowed(pitch(name), beats * beat + 0.15, 6), 0.20, 0.2, 0.5)
    return {"theme-1-alone": first.mix(3.4, 3200), "theme-2-friend": second.mix(3.4, 3200)}


def compose_fight():
    beat, length = FIGHT_BEAT, FIGHT_BEAT * 4 * FIGHT_BARS
    hanging, fighting, broken, friend = (Loop(length) for _ in range(4))
    kick, tom, low_tom = drum(150, 48, 0.32, 0.35), drum(170, 92, 0.3, 0.3, 2), drum(120, 62, 0.45, 0.3, 3)
    for bar, chord in enumerate(FIGHT_CHORDS):
        at = bar * 4 * beat
        notes = CHORD_NOTES[chord].split()
        bass = pitch(CHORD_BASS[chord])

        # 1. Hanging: the clock, a deep hum and a far bell. Plays from the moment you enter.
        for i in range(8):
            hanging.add(at + i * beat / 2, tick(i % 2 == 0, i), 0.13 if i % 2 == 0 else 0.08, 0.3 * (-1) ** i, 0.35)
        hanging.add(at, pad(bass, 4.4 * beat, 3), 0.17, 0, 0.2)
        if bar % 4 == 0:
            hanging.add(at, muffled(pitch("D3"), 3), 0.30, 0, 0.8)

        # 2. Fighting: drums and low strings on 3+3+2, running strings, and the tune.
        for i in (0, 3, 6):
            fighting.add(at + i * beat / 2, kick, 0.42 if i == 0 else 0.33, 0, 0.08)
        for i, level in ((2, .20), (5, .16), (7, .22)):
            fighting.add(at + i * beat / 2, tom, level, 0.35 * (1 if i == 5 else -1), 0.2)
        if bar % 8 == 7:
            for i in range(8):
                fighting.add(at + (2 + i / 4) * beat, low_tom, 0.12 + 0.03 * i, -0.4 + 0.1 * i, 0.25)
        for i in range(8):
            strong = i in (0, 3, 6)
            fighting.add(at + i * beat / 2, low_string(bass * (1 if strong else 2), beat * 0.46), 0.30 if strong else 0.15, 0, 0.06)
            fighting.add(at + i * beat / 2, short_string(pitch(notes[(0, 2, 3, 2, 4, 3, 2, 1)[i]]), beat * 0.48),
                         0.20 if strong else 0.14, -0.45, 0.25)

        # 3. Broken: anvils, twice as many notes and voices, once the Clapper is off.
        for i in (2, 6):
            broken.add(at + i * beat / 2, anvil(0.5, i), 0.15, 0.4, 0.35)
        for i in range(16):
            name = notes[(4, 3, 2, 3)[i % 4]]
            broken.add(at + i * beat / 4, short_string(pitch(name) * 2, beat * 0.24), 0.12 if i % 4 else 0.17, 0.5, 0.25)
        for i in (1, 4, 7):
            broken.add(at + i * beat / 2, kick, 0.18, 0, 0.08)
        for i, name in enumerate(notes[2:]):
            broken.add(at, choir(pitch(name), 4.2 * beat), 0.075, (i - 1) * 0.5, 0.6)

    for at, name, beats in tune(FIGHT_FIRST, 4):
        fighting.add(at * beat, horn(pitch(name), beats * beat * 0.97), 0.24, 0.12, 0.35)
        fighting.add(at * beat, horn(pitch(name) / 2, beats * beat * 0.97), 0.12, 0.12, 0.3)
    for at, name, beats in tune(FIGHT_SECOND, 4):
        friend.add(at * beat, bowed(pitch(name), beats * beat + 0.08, 6, attack=0.07), 0.17, 0.3, 0.45)
        friend.add(at * beat, glass(pitch(name), 1.4), 0.13, 0.3, 0.5)
    return {"bell-1-hanging": hanging.mix() * 1.9, "bell-2-fighting": fighting.mix(1.6),
            "bell-3-clapper-broken": broken.mix(1.8) * 1.8, "bell-4-friend": friend.mix(2.0) * 1.15}


def compose_stingers():
    """Short pieces for one moment each. They end in silence instead of looping."""
    strike = hour_strike()

    fallen = Loop(5.0)
    for at, name in ((0, "A4"), (.45, "F4"), (.9, "Eb4"), (1.45, "D4")):
        fallen.add(at, glass(pitch(name), 2.2), 0.32, 0, 0.7)
    fallen.add(1.45, bell(pitch("D2"), 3.2, 1.6), 0.45, 0, 0.6)
    fallen.add(0, pad(pitch("D2"), 3.2, 3), 0.2, 0, 0.3)

    clapper = Loop(3.2)
    clapper.add(0, anvil(0.9, 5), 0.5, 0, 0.5)
    clapper.add(0, drum(140, 40, 0.8, 0.6), 0.5, 0, 0.3)
    clapper.add(0.02, bell(pitch("Eb3"), 2.0, 1.2), 0.4, -0.3, 0.6)
    clapper.add(0.02, bell(pitch("A3"), 1.8, 1.2), 0.3, 0.3, 0.6)
    for i, delay in enumerate((.28, .47, .6, .69, .75)):
        clapper.add(delay, anvil(0.3, 20 + i), 0.22 - 0.03 * i, 0.5 * (-1) ** i, 0.5)
    return {"moment-hour-strike": strike, "moment-everyone-down": ending(fallen.mix(1.5)),
            "moment-clapper-breaks": ending(clapper.mix(1.2))}


STRIKE_WAITS = 0.18


def hour_strike():
    """
    The winning hit makes the Bell strike the hour, once: whole, clear and deep, with nothing else sounding.
    A short silence comes first, so that the blow lands, the city holds its breath, and then it rings.
    """
    out = Loop(9.0)
    t = clock(8.6)
    # A well-tuned bell: hum, prime, minor third, fifth, octave and the brighter ones that give the strike its edge.
    partials = [(0.5, .75, 6.5), (1, 1.0, 5.0), (1.2, .55, 3.6), (1.5, .30, 2.6), (2, .80, 3.0), (2.4, .22, 1.7), (3, .34, 1.7),
                (4, .24, 1.1), (5.33, .14, .7), (6.8, .10, .45), (8.4, .07, .3), (11.2, .05, .16)]
    root = pitch("D3")
    for side in (-1, 1):
        # Each ear hears the pairs of partials beat slowly and a little differently, as round a real bell.
        ring = sum(level * np.exp(-t / life) * (np.sin(2 * np.pi * root * ratio * t)
                                                + 0.3 * np.sin(2 * np.pi * (root * ratio + side * (0.22 + 0.05 * ratio)) * t))
                   for ratio, level, life in partials)
        out.add(STRIKE_WAITS, shape(ring / 4, 0.0025, 1.5), 0.62, 0.55 * side, 0.45)
    out.add(STRIKE_WAITS, drum(95, 52, 0.5, 0.1, 92), 0.30, 0, 0.2)
    out.add(STRIKE_WAITS, scrape(0.06, 93, 900, 4500, 70), 0.10, 0, 0.6)
    return ending(out.mix(4.2, 3000)[: int(8.8 * RATE)], 1.8)


def ending(sound, seconds=0.4):
    out = sound.copy()
    count = int(seconds * RATE)
    out[-count:] *= np.cos(np.linspace(0, np.pi / 2, count))[:, None] ** 2
    return out


# --- Sound effects. Mono, so the game can place them left or right ---

def sweep(start, end, seconds, bend=1.0):
    """A tone that slides from one pitch to another."""
    t = clock(seconds)
    f = start * (end / start) ** ((t / seconds) ** bend)
    return np.sin(2 * np.pi * np.cumsum(f) / RATE)


def air(seconds, seed, low, high, peak=0.4):
    """A rush of air that swells and fades. peak: where the loudest point is, 0 to 1."""
    done = clock(seconds) / seconds
    body = np.where(done < peak, done / peak, (1 - done) / (1 - peak)) ** 2
    return band(noise(len(done), seed), low, high) * body * 2


def layered(seconds, *parts):
    """Place (time, sound, level) parts on one timeline."""
    out = np.zeros(int(round(seconds * RATE)))
    for at, sound, level in parts:
        start = int(round(at * RATE))
        part = sound[: len(out) - start]
        out[start:start + len(part)] += part * level
    return shape(out, 0.001, min(0.05, seconds * 0.2))


def swell(sound, power=2.0):
    """Grow from nothing to full at the very end, so a warning's end is the moment to act."""
    return sound * np.linspace(0, 1, len(sound)) ** power


def compose_effects():
    """Warnings last exactly as long as the ones in BellSettings.asset."""
    out = {}
    for take in range(3):
        bend = (1.0, 1.08, 0.93)[take]
        out[f"blade-swing-{take + 1}"] = layered(0.18, (0, air(0.16, 40 + take, 900 * bend, 5200 * bend, 0.3), 0.8),
                                                (0, shape(sweep(1500 * bend, 700 * bend, 0.14), 0.02, 0.1), 0.06))
        out[f"blade-hit-{take + 1}"] = layered(0.26, (0, drum(260 * bend, 95 * bend, 0.16, 0.5, 50 + take), 0.7),
                                              (0, scrape(0.09, 53 + take, 1500, 8000, 45), 0.5),
                                              (0, glass(pitch("D6") * bend, 0.24), 0.16))
        out[f"step-{take + 1}"] = layered(0.09, (0, drum(210 * bend, 120, 0.06, 0.5, 60 + take), 0.35),
                                         (0, scrape(0.05, 63 + take, 1200, 5000, 80), 0.25))
    out["blade-clink"] = layered(0.3, (0, anvil(0.28, 7), 0.7))
    out["jump"] = layered(0.16, (0, shape(sweep(300, 560, 0.13), 0.01, 0.08), 0.3), (0, air(0.14, 70, 500, 3000, 0.2), 0.4))
    out["land"] = layered(0.18, (0, drum(170, 70, 0.15, 0.4, 71), 0.6), (0, scrape(0.1, 72, 400, 2600, 40), 0.3))
    out["dash"] = layered(0.3, (0, air(0.28, 73, 500, 6500, 0.15), 0.9), (0, shape(sweep(700, 240, 0.22), 0.005, 0.15), 0.2))
    out["hurt"] = layered(0.45, (0, drum(240, 90, 0.2, 0.6, 74), 0.4), (0.01, bell(pitch("Eb5"), 0.42), 0.6),
                          (0.01, bell(pitch("A4"), 0.42), 0.6))

    # The Tether is always the interval of the main tune: D up to A.
    out["tether-hook"] = layered(0.55, (0, scrape(0.03, 75, 2500, 9000, 120), 0.4), (0, glass(pitch("D5"), 0.45), 0.4),
                                 (0.05, glass(pitch("A5"), 0.5), 0.5))
    out["tether-friend"] = layered(0.9, (0, glass(pitch("D5"), 0.8), 0.4), (0.07, glass(pitch("A5"), 0.8), 0.45),
                                   (0.05, bowed(pitch("D4"), 0.75, 6, 0.05, 0.4), 0.3),
                                   (0.12, bowed(pitch("A4"), 0.7, 6, 0.05, 0.4), 0.3))
    out["tether-let-go"] = layered(0.35, (0, glass(pitch("A5"), 0.25), 0.3), (0.05, glass(pitch("D5"), 0.3), 0.25),
                                   (0, air(0.25, 76, 1500, 7000, 0.1), 0.3))
    out["tether-pull"] = layered(0.4, (0, shape(sweep(220, 880, 0.26, 0.7), 0.01, 0.1), 0.25), (0, air(0.34, 77, 700, 6000, 0.6), 0.7),
                                 (0.2, glass(pitch("A5"), 0.2), 0.3))
    heal = [(i * 0.2, glass(pitch(n), 0.6), 0.22 + 0.05 * i) for i, n in enumerate(("D5", "F5", "A5"))]
    out["heal-charging"] = layered(0.8, *heal, (0, swell(bowed(pitch("D4"), 0.8, 4), 1), 0.2))  # healSeconds
    out["heal-done"] = layered(0.9, (0, glass(pitch("D6"), 0.85), 0.45), (0, glass(pitch("A5"), 0.85), 0.35), (0, glass(pitch("F5"), 0.8), 0.25))
    out["light-passed"] = layered(0.8, (0, glass(pitch("A5"), 0.5), 0.35), (0.12, glass(pitch("D6"), 0.6), 0.4),
                                  (0, bowed(pitch("A4"), 0.7, 5, 0.1, 0.4), 0.2))
    out["ghost-fall"] = layered(1.1, (0, shape(sweep(660, 165, 0.9, 0.6), 0.01, 0.5), 0.3), (0, bell(pitch("D4"), 1.0, 1.3), 0.4),
                                (0, drum(120, 45, 0.5, 0.4, 78), 0.5))
    out["ghost-shove"] = layered(0.4, (0, air(0.35, 79, 300, 2400, 0.25), 0.9), (0, choir(pitch("A4"), 0.38), 0.35))
    out["ghost-revived"] = layered(1.4, *[(i * 0.09, glass(pitch(n), 1.0), 0.35) for i, n in enumerate(("D4", "A4", "D5", "F5", "A5"))],
                                   (0.2, choir(pitch("D4"), 1.1), 0.3), (0.2, choir(pitch("A4"), 1.1), 0.25))

    # The Bell. Each attack has its own kind of warning, so it can be told apart without looking.
    t = clock(0.7)
    rattle = 0.5 + 0.5 * np.sign(np.sin(2 * np.pi * (14 * t + 12 * t ** 2)))
    out["bell-slam-warning"] = layered(0.7, (0, swell(shape(sweep(110, 233, 0.7), 0.02, 0.02)), 0.5),
                                       (0, swell(band(noise(len(t), 80), 500, 3500) * rattle, 1), 0.55),
                                       (0, bell(pitch("D4"), 0.6), 0.35))
    out["bell-slam-lands"] = layered(1.6, (0, drum(130, 34, 0.9, 0.8, 81), 0.55), (0, bell(pitch("D3"), 1.6, 1.0), 0.8),
                                     (0, scrape(0.5, 82, 300, 3500, 9), 0.7), (0, anvil(0.6, 83), 0.6))
    out["bell-sweep-warning"] = layered(0.6, (0, swell(shape(sweep(880, 415, 0.6), 0.01, 0.02), 1), 0.35),
                                        (0, swell(band(noise(int(0.6 * RATE), 84), 1400, 4200), 2), 0.6),
                                        (0, bell(pitch("A4"), 0.5), 0.3), (0.25, bell(pitch("Eb4"), 0.35), 0.3))
    out["bell-sweep"] = layered(1.3, (0, air(1.2, 85, 120, 2200, 0.45), 1.0), (0, shape(sweep(150, 70, 1.2), 0.2, 0.5), 0.5))
    strikes = [(i * 0.3, cracked(pitch("Eb5"), 0.32, 94 + i), 0.35 + 0.15 * i) for i in range(3)]
    out["bell-toll-warning"] = layered(0.9, *strikes, (0, swell(cracked(pitch("A3"), 2.4, 97)[: int(0.9 * RATE)], 1), 0.5))
    out["bell-toll-ring"] = layered(1.4, (0, cracked(pitch("D4"), 1.4, 98), 0.8), (0, cracked(pitch("D3"), 1.4, 99), 0.6),
                                    (0, drum(150, 60, 0.3, 0.5, 86), 0.4))
    pulses = [(at, shape(sweep(622, 587, 0.09), 0.004, 0.03), 0.45) for at in (0, .25, .45, .6, .72, .81, .9)]
    out["bell-snare-warning"] = layered(1.0, *pulses, (0, swell(bowed(pitch("Eb4"), 1.0, 8, 0.1, 0.02), 1.5), 0.35))
    out["bell-snare-catches"] = layered(0.8, (0, anvil(0.5, 87), 0.5), (0.06, anvil(0.5, 88), 0.4), (0, shape(sweep(900, 200, 0.2), 0.002, 0.1), 0.35),
                                        (0, bell(pitch("Eb4"), 0.8), 0.4))
    out["bell-snare-breaks"] = layered(0.8, (0, anvil(0.4, 89), 0.45), (0, scrape(0.3, 90, 2500, 10000, 14), 0.4),
                                       (0.05, glass(pitch("D5"), 0.7), 0.4), (0.11, glass(pitch("A5"), 0.65), 0.45))
    out["bell-weak-point"] = layered(0.9, (0, choir(pitch("D5"), 0.85), 0.35), (0, choir(pitch("A4"), 0.85), 0.35), (0, glass(pitch("D6"), 0.8), 0.35))

    out["menu-move"] = layered(0.12, (0, tick(True, 91), 0.5), (0, glass(pitch("D6"), 0.1), 0.15))
    out["menu-choose"] = layered(0.5, (0, glass(pitch("D5"), 0.4), 0.35), (0.06, glass(pitch("A5"), 0.42), 0.4))
    return out


# --- Loudness and files ---

def loudness(sound):
    """How loud a person hears it, in LUFS (ITU-R BS.1770, with its two gates)."""
    stereo = sound if sound.ndim == 2 else sound[:, None]
    freq = np.fft.rfftfreq(len(stereo), 1 / RATE)
    z = np.exp(-2j * np.pi * freq / RATE)

    def biquad(b, a):
        return (b[0] + b[1] * z + b[2] * z ** 2) / (1 + a[0] * z + a[1] * z ** 2)

    # The published filters are for 48 kHz; these are the same curves worked out for this rate.
    k = np.tan(np.pi * 1681.974450955533 / RATE)
    q, high = 0.7071752369554196, 10 ** (3.999843853973347 / 20)
    mid, bottom = high ** 0.4996667741545416, 1 + k / q + k * k
    shelf = biquad([(high + mid * k / q + k * k) / bottom, 2 * (k * k - high) / bottom, (high - mid * k / q + k * k) / bottom],
                   [2 * (k * k - 1) / bottom, (1 - k / q + k * k) / bottom])
    k = np.tan(np.pi * 38.13547087602444 / RATE)
    q = 0.5003270373238773
    bottom = 1 + k / q + k * k
    rumble = biquad([1, -2, 1], [2 * (k * k - 1) / bottom, (1 - k / q + k * k) / bottom])
    heard = np.fft.irfft(np.fft.rfft(stereo, axis=0) * (shelf * rumble)[:, None], len(stereo), axis=0)
    size, hop = int(0.4 * RATE), int(0.1 * RATE)
    if len(heard) < size:
        power = np.array([np.sum(np.mean(heard ** 2, axis=0))])
    else:
        power = np.array([np.sum(np.mean(heard[i:i + size] ** 2, axis=0)) for i in range(0, len(heard) - size + 1, hop)])
    level = -0.691 + 10 * np.log10(power + 1e-12)
    kept = power[level > -70]
    if not len(kept):
        return -99.0
    kept = kept[-0.691 + 10 * np.log10(kept) > -0.691 + 10 * np.log10(kept.mean()) - 10]
    return -0.691 + 10 * np.log10(kept.mean())


def peak_db(sound):
    return 20 * np.log10(np.max(np.abs(sound)) + 1e-12)


def scale(sound, db):
    return sound * 10 ** (db / 20)


def limit(sound, ceiling=0.84):
    """Round off only what is close to clipping. Everything under 70% of the ceiling is untouched."""
    knee = 0.7 * ceiling
    size = np.abs(sound)
    over = np.maximum(0, size - knee)
    return np.sign(sound) * np.where(size > knee, knee + (ceiling - knee) * np.tanh(over / (ceiling - knee)), size)


def save(path, sound):
    path.parent.mkdir(parents=True, exist_ok=True)
    data = (np.clip(sound, -1, 1) * 32767).round().astype("<i2")
    with wave.open(str(path), "wb") as file:
        file.setnchannels(1 if sound.ndim == 1 else 2)
        file.setsampwidth(2)
        file.setframerate(RATE)
        file.writeframes(data.tobytes())


def fade_between(count, points):
    """A volume line through (second, level) points."""
    return np.interp(np.arange(count) / RATE, *zip(*points))[:, None]


def hear_theme(theme):
    """Once alone, then again with the friend's line."""
    alone, friend = np.tile(theme["theme-1-alone"], (2, 1)), np.tile(theme["theme-2-friend"], (2, 1))
    half = len(alone) / RATE / 2
    end = 2 * half
    mix = alone + friend * fade_between(len(alone), [(0, 0), (half - 0.1, 0), (half, 1), (end, 1)])
    return ending(mix * fade_between(len(mix), [(0, 1), (end - 5, 1), (end, 0)]))


def hear_fight(fight, moments):
    """Hanging, then the first hit, then the friend's line, then the Clapper breaks, then a win."""
    count = len(fight["bell-1-hanging"])
    bar = FIGHT_BEAT * 4
    loops = {name: np.tile(sound, (2, 1)) for name, sound in fight.items()}
    total, end = 2 * count, 2 * FIGHT_BARS * bar
    broken_at = 32 * bar
    mix = (loops["bell-1-hanging"]
           + loops["bell-2-fighting"] * fade_between(total, [(0, 0), (4 * bar - .05, 0), (4 * bar, 1), (end, 1)])
           + loops["bell-4-friend"] * fade_between(total, [(0, 0), (16 * bar - .1, 0), (16 * bar, 1), (end, 1)])
           + loops["bell-3-clapper-broken"] * fade_between(total, [(0, 0), (broken_at - .05, 0), (broken_at, 1), (end, 1)]))
    mix *= fade_between(total, [(0, 1), (broken_at - 1.75, 1), (broken_at - 1.65, 0.15), (broken_at - 0.05, 0.15), (broken_at, 1),
                                (end - 0.05, 1), (end, 0)])
    out = np.concatenate([mix, np.zeros((len(moments["moment-hour-strike"]), 2))])
    for at, name in ((broken_at - bar, "moment-clapper-breaks"), (end, "moment-hour-strike")):
        start = int(at * RATE)
        out[start:start + len(moments[name])] += moments[name]
    return out


def hear_effects_in_fight(fight, effects):
    """Half a minute of pretend play over the music, with the Bell's real timings."""
    seconds = 16 * FIGHT_BEAT * 4
    count = int(seconds * RATE)
    out = scale((fight["bell-1-hanging"] + fight["bell-2-fighting"] + fight["bell-4-friend"])[:count], -5)
    events = [(1.0, "bell-slam-warning"), (1.5, "dash"), (1.85, "bell-slam-lands"), (2.1, "jump"), (2.6, "land")]
    events += [(2.7 + i * 0.33, f"blade-{kind}-{i % 3 + 1}") for i in range(4) for kind in ("swing", "hit")]
    events += [(5.0, "bell-sweep-warning"), (5.2, "jump"), (5.35, "tether-hook"), (5.6, "bell-sweep"), (6.6, "tether-let-go"), (7.1, "land"),
               (8.0, "bell-toll-warning"), (8.9, "bell-toll-ring"), (9.5, "bell-toll-ring"), (10.1, "bell-toll-ring"), (10.4, "hurt"),
               (12.0, "heal-charging"), (12.8, "heal-done"),
               (15.0, "bell-snare-warning"), (16.0, "bell-snare-catches"), (17.4, "tether-friend"), (17.55, "tether-pull"), (17.8, "bell-snare-breaks"),
               (19.5, "bell-slam-warning"), (20.35, "bell-slam-lands")]
    events += [(20.8 + i * 0.33, f"blade-{kind}-{i % 3 + 1}") for i in range(4) for kind in ("swing", "hit")]
    events += [(23.4, "ghost-fall"), (25.6, "ghost-revived")]
    for at, name in events:
        start = int(at * RATE)
        sound = effects[name][: count - start]
        out[start:start + len(sound)] += sound[:, None] * 0.75
    return ending(out, 1.5)


# How loud each kind of effect is, as its highest peak in dB. Dangers sit on top of the player's own sounds.
def effect_peak(name):
    if name in ("bell-weak-point", "bell-snare-warning"):
        return -8  # long steady notes, which sound louder than their peak
    if name.startswith("bell-"):
        return -4 if "warning" in name or "lands" in name else -6
    if name.startswith(("step", "menu-move")):
        return -20
    if name.startswith(("blade-swing", "jump", "land", "menu", "tether-let-go")):
        return -14
    return -5 if name in ("hurt", "tether-friend", "ghost-fall") else -9


# What the game plays (Runtime/GameSound.cs loads them by these names). Everything else stays a draft.
GAME_FILES = {
    "Music": ["theme-1-alone", "bell-1-hanging", "bell-2-fighting", "bell-3-clapper-broken", "bell-4-friend"],
    "Effects": ["blade-hit-1", "blade-hit-2", "blade-hit-3", "blade-clink", "bell-slam-warning", "bell-slam-lands",
                "bell-sweep-warning", "bell-toll-warning", "bell-toll-ring", "bell-snare-warning", "moment-hour-strike",
                "hurt", "tether-friend", "ghost-revived"],
}

# Music (load type 2) is read from disk while it plays; effects (0) are unpacked into memory. Both are Vorbis (1).
SOUND_META = """fileFormatVersion: 2
guid: {guid}
AudioImporter:
  externalObjects: {{}}
  serializedVersion: 8
  defaultSettings:
    serializedVersion: 2
    loadType: {load_type}
    sampleRateSetting: 0
    sampleRateOverride: 44100
    compressionFormat: 1
    quality: {quality}
    conversionMode: 0
    preloadAudioData: 1
  platformSettingOverrides: {{}}
  forceToMono: 0
  normalize: 1
  loadInBackground: 0
  ambisonic: 0
  3D: 0
  userData: 
  assetBundleName: 
  assetBundleVariant: 
"""

FOLDER_META = """fileFormatVersion: 2
guid: {guid}
folderAsset: yes
DefaultImporter:
  externalObjects: {{}}
  userData: 
  assetBundleName: 
  assetBundleVariant: 
"""


def put_in_game(folder, name, sound):
    """Write one sound into the Unity project. A .meta file that exists is kept: Unity knows the sound by it."""
    save(folder / f"{name}.wav", sound)
    music = folder.name == "Music"
    for thing, text in ((folder.parent, FOLDER_META), (folder, FOLDER_META), (folder / f"{name}.wav", SOUND_META)):
        meta = thing.with_name(thing.name + ".meta")
        if not meta.exists():
            guid = hashlib.md5(f"lantern-audio/{thing.name}".encode()).hexdigest()
            meta.write_text(text.format(guid=guid, load_type=2 if music else 0, quality=0.6 if music else 0.7),
                            encoding="utf-8", newline="\n")


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    root = Path(__file__).resolve().parent.parent
    parser.add_argument("--out", type=Path, default=root / "audio-drafts")
    parser.add_argument("--game", action="store_true", help="also write the files the game uses, with their .meta files")
    options = parser.parse_args()
    out = options.out

    theme, fight, moments = compose_theme(), compose_fight(), compose_stingers()
    # Layers of one piece share one gain, so they still balance when the game adds them together.
    gain = -20 - loudness(sum(theme.values()))
    theme = {name: scale(sound, gain) for name, sound in theme.items()}
    gain = -18 - loudness(sum(fight.values()))
    fight = {name: scale(sound, gain) for name, sound in fight.items()}
    moments = {name: scale(sound, (-3 if name == "moment-hour-strike" else -6) - peak_db(sound))
               for name, sound in moments.items()}
    effects = {name: scale(sound, effect_peak(name) - peak_db(sound)) for name, sound in compose_effects().items()}

    listen = {"1-two-threads": hear_theme(theme), "2-the-bell": hear_fight(fight, moments),
              "3-fight-with-effects": hear_effects_in_fight(fight, effects)}
    for folder, sounds in (("music", theme | fight), ("moments", moments), ("effects", effects), ("listen", listen)):
        for name, sound in sounds.items():
            save(out / folder / f"{name}.wav", limit(sound))
            print(f"{folder + '/' + name:34} {len(sound) / RATE:6.2f} s  {loudness(limit(sound)):6.1f} LUFS  "
                  f"peak {peak_db(limit(sound)):6.1f} dB (before limiting {peak_db(sound):5.1f})", flush=True)

    if options.game:
        made = theme | fight | moments | effects
        for folder, names in GAME_FILES.items():
            for name in names:
                put_in_game(root / "game" / "Assets" / "Lantern" / "Resources" / "Audio" / folder, name, limit(made[name]))


if __name__ == "__main__":
    main()
