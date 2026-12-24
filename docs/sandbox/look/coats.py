"""How dark a coat is drawn, for all 27 colours beside all 4 flames. Plain Python, nothing to install.

    python docs/sandbox/look/coats.py            measures, and paints coats.png
    python docs/sandbox/look/coats.py --numbers  measures only

Reads the 27 colours from ../machines-and-building.md and the flames and dangers from ../../design-system/tokens.json.
Ends with an error if a colour breaks the rule, so run it again after changing any of them.
"""
import json
import re
import struct
import sys
import zlib
from itertools import combinations
from math import exp, hypot
from pathlib import Path

HERE = Path(__file__).resolve().parent

# THE RULE. Lightness is L in OKLab, 0 (black) to 1 (white).
BASE, SHARE, MOST = 0.10, 0.44, 0.48
UNDER_FLAME = 0.13      # So far below the wearer's flame, at least, for most eyes.
SAME = 8                # Closer than this counts as the same colour (check-colours.mjs), distance x 100.
TONES = 1, 0.74, 0.48   # A coat has three tones: the lightest is the drawn colour, the others are darker.

# Machado, Oliveira and Fernandes (2009), full strength: the same tables as check-colours.mjs.
SIGHT = {
    'most eyes': (1, 0, 0, 0, 1, 0, 0, 0, 1),
    'protan': (0.152286, 1.052583, -0.204868, 0.114503, 0.786281, 0.099216, -0.003882, -0.048116, 1.051998),
    'deutan': (0.367322, 0.860646, -0.227968, 0.280085, 0.672501, 0.047413, -0.01182, 0.04294, 0.968881),
    'tritan': (1.255528, -0.076749, -0.178779, -0.078411, 0.930809, 0.147602, 0.004733, 0.691367, 0.3039),
}
EYES = SIGHT['most eyes']


def light(text):
    """#rrggbb as amounts of light."""
    parts = (int(text[i:i + 2], 16) / 255 for i in (1, 3, 5))
    return [c / 12.92 if c <= 0.04045 else ((c + 0.055) / 1.055) ** 2.4 for c in parts]


def byte(c):
    c = min(1, max(0, c))
    return round(255 * (12.92 * c if c <= 0.0031308 else 1.055 * c ** (1 / 2.4) - 0.055))


def text(c):
    return '#' + ''.join('%02x' % byte(x) for x in c)


def oklab(c, sight=EYES):
    r, g, b = (min(1, max(0, sum(sight[i * 3 + j] * c[j] for j in range(3)))) for i in range(3))
    l = (0.4122214708 * r + 0.5363325363 * g + 0.0514459929 * b) ** (1 / 3)
    m = (0.2119034982 * r + 0.6806995451 * g + 0.1073969566 * b) ** (1 / 3)
    s = (0.0883024619 * r + 0.2817188376 * g + 0.6299787005 * b) ** (1 / 3)
    return (0.2104542553 * l + 0.793617785 * m - 0.0040720468 * s,
            1.9779984951 * l - 2.428592205 * m + 0.4505937099 * s,
            0.0259040371 * l + 0.7827717662 * m - 0.808675766 * s)


def apart(a, b, sight=EYES):
    return 100 * hypot(*(x - y for x, y in zip(oklab(a, sight), oklab(b, sight))))


def at(c, lightness):
    """The same colour in less light: OKLab's three numbers shrink together, so the hue stays and the colour never breaks."""
    k = (lightness / oklab(c)[0]) ** 3
    return [x * k for x in c]


def drawn(c):
    """What a coat, or the piece on top of the lamp, is drawn in."""
    lightness = oklab(c)[0]
    return at(c, min(lightness, MOST, BASE + SHARE * lightness))


def read():
    tokens = {t['name']: t['value'] for t in json.loads((HERE / '../../design-system/tokens.json').read_text('utf8'))['color']['tokens']}
    pick = lambda names: {n: light(tokens[k]['game']) for n, k in names.items()}
    table = (HERE / '../machines-and-building.md').read_text('utf8')
    listed = {n: light(h) for n, h in re.findall(r'^\| \d+ \| \*\*(.+?)\*\* \|.*?`(#[0-9a-f]{6})`', table, re.M)}
    if len(listed) != 27:
        sys.exit(f'Found {len(listed)} colours in the table, not 27.')
    return (listed, pick({'gold': 'wick', 'green': 'reed', 'white': 'tallow', 'blue': 'glim'}),
            pick({k: 'danger-' + k for k in ('slam', 'sweep', 'toll', 'snare')}), light(tokens['thread']['game']))


def measure(listed, flames, dangers, thread):
    # Measured on the rounded colours the game would show.
    coats = {n: light(text(drawn(c))) for n, c in listed.items()}
    near = lambda c, group, sights=SIGHT: min((apart(c, g, SIGHT[s]), k, s) for k, g in group.items() for s in sights)
    say = lambda t: f'{t[0]:4.1f} ({t[1]}, {t[2]})'
    print(f'{"":13}{"listed":9}{"L":6}{"drawn":9}{"L":6}{"nearest flame":27}{"nearest danger":27}')
    for n, c in coats.items():
        print(f'{n:13}{text(listed[n]):9}{oklab(listed[n])[0]:.2f}  {text(c):9}{oklab(c)[0]:.2f}  '
              f'{say(near(c, flames)):27}{say(near(c, dangers)):27}')
    failed = []

    def must(what, value, least):
        print(f'{"ok  " if value >= least else "BAD "} {what}: {value:.3g}, at least {least}')
        if value < least:
            failed.append(what)

    print()
    must('a coat below the darkest flame, in lightness', min(oklab(f)[0] for f in flames.values()) - max(oklab(c)[0] for c in coats.values()), UNDER_FLAME)
    must('any coat from any flame, all four kinds of sight', min(near(c, flames)[0] for c in coats.values()), SAME)
    must('any coat from any danger, all four kinds of sight', min(near(c, dangers)[0] for c in coats.values()), SAME)
    must('any coat from the thread, all four kinds of sight', min(near(c, {'thread': thread})[0] for c in coats.values()), SAME)
    must('two flames, all four kinds of sight', min(apart(a, b, s) for a, b in combinations(flames.values(), 2) for s in SIGHT.values()), SAME)
    a, b = min(combinations(coats, 2), key=lambda p: apart(coats[p[0]], coats[p[1]]))
    print(f'     the two coats most alike: {a} and {b}, {apart(coats[a], coats[b]):.1f}')

    print('\nWhat a rule "own flame minus X" would do, with nothing else (nearest coat to a FRIEND\'s flame):')
    for x in (0.1, 0.15, 0.2, 0.25, 0.3, 0.35):
        worst = min((apart(at(c, min(oklab(c)[0], oklab(own)[0] - x)), g, m), n, who, k, s) for who, own in flames.items()
                    for n, c in listed.items() for k, g in flames.items() if k != who for s, m in SIGHT.items())
        print(f'  X {x:.2f}: {worst[0]:4.1f}  {worst[1]} on the {worst[2]} one, beside the {worst[3]} flame ({worst[4]})')
    print('\nFar away, flame and coat run together (flame a fifth of the light, both friends in the same coat):')
    blur = lambda f, c: [0.2 * x + 0.8 * y for x, y in zip(f, c)]
    print('  most alike: %.1f, %s, %s and %s flame (%s)' % min((apart(blur(flames[p], c), blur(flames[q], c), m), n, p, q, s)
          for n, c in coats.items() for p, q in combinations(flames, 2) for s, m in SIGHT.items()))
    print('\nColours of the list, as they are, that come near the thread:')
    for n, c in listed.items():
        worst = near(c, {'thread': thread})
        if worst[0] < 10:
            print(f'  {n}: {say(worst)}')
    must('any colour of the list from the thread, all four kinds of sight', min(near(c, {'thread': thread})[0] for c in listed.values()), SAME)
    must('any colour of the list from any danger, most eyes', min(near(c, dangers, ['most eyes'])[0] for c in listed.values()), SAME)
    a, b = min(combinations(listed, 2), key=lambda p: apart(listed[p[0]], listed[p[1]]))
    print(f'     the two colours of the list most alike: {a} and {b}, {apart(listed[a], listed[b]):.1f}')
    return failed


# ---- The sheet ----

FONT = {k: v.split() for k, v in {
    'A': '01110 10001 10001 11111 10001 10001 10001', 'B': '11110 10001 10001 11110 10001 10001 11110',
    'C': '01111 10000 10000 10000 10000 10000 01111', 'D': '11110 10001 10001 10001 10001 10001 11110',
    'E': '11111 10000 10000 11110 10000 10000 11111', 'F': '11111 10000 10000 11110 10000 10000 10000',
    'G': '01111 10000 10000 10011 10001 10001 01111', 'H': '10001 10001 10001 11111 10001 10001 10001',
    'I': '11111 00100 00100 00100 00100 00100 11111', 'K': '10001 10010 10100 11000 10100 10010 10001',
    'L': '10000 10000 10000 10000 10000 10000 11111', 'M': '10001 11011 10101 10101 10001 10001 10001',
    'N': '10001 11001 10101 10011 10001 10001 10001', 'O': '01110 10001 10001 10001 10001 10001 01110',
    'P': '11110 10001 10001 11110 10000 10000 10000', 'R': '11110 10001 10001 11110 10100 10010 10001',
    'S': '01111 10000 10000 01110 00001 00001 11110', 'T': '11111 00100 00100 00100 00100 00100 00100',
    'U': '10001 10001 10001 10001 10001 10001 01110', 'V': '10001 10001 10001 10001 10001 01010 00100',
    'W': '10001 10001 10001 10101 10101 11011 10001', 'Y': '10001 10001 01010 00100 00100 00100 00100',
}.items()}
WIDE, TALL = 64, 112                       # One figure's space: about its true size in the game.
NAMES, HEAD, EDGE, GAP = 112, 44, 12, 12


def between(a, b, t):
    t = min(1, max(0, t))
    return [x + (y - x) * t for x, y in zip(a, b)]


def shapes():
    """How much of each pixel each part covers. A plain stand-in for a Lantern Spirit, not its drawing."""
    def coat(x, y, grow=0):
        half = 9 + 11 * ((y - 56) / 42) ** 0.8 if y > 56 else 9
        return 56 - grow <= y <= 98 + grow and abs(x - 32) <= half + grow

    def pennant(x, y, grow=0):
        return (abs(x - 32) <= 1.2 + grow and 6 - grow <= y <= 24) or (32 <= x <= 50 + grow * 2 and abs(y - 11) <= 5.5 * (1 - (x - 32) / 18) + grow)

    def glass(x, y, grow=0):
        return 27 - grow <= y <= 53 + grow and abs(x - 32) <= 11 + grow - 2.5 * abs((y - 40) / 13) ** 4

    def flame(x, y, size):
        y = (y - 44) / size
        half = (max(0, 1 - y * y / 36) ** 0.5 * 6) if y > 0 else 6 * max(0, 1 + y / 14) ** 0.8
        return -14 <= y <= 6 and abs(x - 32) / size <= half

    parts = {
        'ink': lambda x, y: coat(x, y, 1.6) or glass(x, y, 2) or pennant(x, y, 1.6) or (21 <= y <= 27 and abs(x - 32) <= 6 + (y - 21) * 1.5) or (98 <= y <= 106 and 4 <= abs(x - 32) <= 9),
        'coat': coat, 'top': pennant, 'glass': glass,
        'trim': lambda x, y: coat(x, y) and (y <= 58.5 or 92 <= y <= 94.4),
        'flame': lambda x, y: flame(x, y, 1), 'warm': lambda x, y: flame(x, y + 0.6, 0.66), 'heart': lambda x, y: flame(x, y + 0.9, 0.36),
    }
    steps = [(i + 0.5) / 4 for i in range(4)]
    return {k: [[sum(f(x + a, y + b) for a in steps for b in steps) / 16 for x in range(WIDE)] for y in range(TALL)] for k, f in parts.items()}


def paint(listed, flames):
    width, height = 1920, HEAD + 9 * TALL + 8
    ink, white = light('#0b111b'), [1, 1, 1]
    picture = [bytearray(bytes((11, 17, 27)) * width) for _ in range(height)]

    def put(x, y, c):
        picture[y][x * 3:x * 3 + 3] = bytes(byte(v) for v in c)

    def box(x, y, w, h, c):
        for row in range(y, y + h):
            picture[row][x * 3:(x + w) * 3] = bytes(byte(v) for v in c) * w

    def write(words, x, y, c, scale=2):
        for letter in words.upper():
            for r, line in enumerate(FONT.get(letter, ())):
                for k, on in enumerate(line):
                    if on == '1':
                        box(x + k * scale, y + r * scale, scale, scale, c)
            x += 6 * scale

    cover, places = shapes(), {'cave': (light('#203a44'), light('#0b131b')), 'daylight': (light('#c3d5d6'), light('#9ab2b5'))}
    pale = light('#efe8d8')
    grounds = {k: [between(top, low, y / TALL) for y in range(TALL)] for k, (top, low) in places.items()}
    for i, (name, c) in enumerate(listed.items()):
        left, up, worn = EDGE + i // 9 * (NAMES + 8 * WIDE + GAP), HEAD + i % 9 * TALL, drawn(c)
        for k, word in enumerate(name.split()):
            write(word, left, up + 14 + 18 * k, pale)
        box(left, up + 58, 46, 34, c)            # As paint, on a Block.
        box(left + 46, up + 58, 46, 34, worn)    # As a coat.
        tones = [at(worn, oklab(worn)[0] * t) for t in TONES]
        for j in range(8):
            place, fire = ('cave', 'daylight')[j // 4], list(flames.values())[j % 4]
            for y in range(TALL):
                t = (y - 58) / 40
                cloth = between(tones[0], tones[1], t / 0.45) if t < 0.45 else between(tones[1], tones[2], (t - 0.45) / 0.55)
                for x in range(WIDE):
                    p = grounds[place][y]
                    glow = (0.16 if place == 'cave' else 0.1) * exp(-((x - 31.5) ** 2 + (y - 40) ** 2) / 420)
                    p = between(p, fire, glow)
                    for part, colour in (('ink', ink), ('coat', cloth), ('trim', fire), ('top', worn), ('glass', between(ink, fire, 0.12)),
                                         ('flame', fire), ('warm', between(fire, white, 0.55)), ('heart', white)):
                        a = cover[part][y][x]
                        if a:
                            p = between(p, colour, a)
                    put(left + NAMES + j * WIDE + x, up + y, p)
    for b in range(3):
        left = EDGE + b * (NAMES + 8 * WIDE + GAP)
        write('paint', left, 8, pale, 1)
        write('coat', left + 50, 8, pale, 1)
        write('dark cave', left + NAMES + 74, 14, pale)
        write('daylight', left + NAMES + 4 * WIDE + 80, 14, pale)
    chunk = lambda kind, data: struct.pack('>I', len(data)) + kind + data + struct.pack('>I', zlib.crc32(kind + data))
    rows, before = b'', bytearray(width * 3)
    for row in picture:                          # Each row as its difference from the one above: small files.
        rows += b'\2' + bytes((x - y) & 255 for x, y in zip(row, before))
        before = row
    file = HERE / 'coats.png'
    file.write_bytes(b'\x89PNG\r\n\x1a\n' + chunk(b'IHDR', struct.pack('>IIBBBBB', width, height, 8, 2, 0, 0, 0)) + chunk(b'IDAT', zlib.compress(rows, 9)) + chunk(b'IEND', b''))
    print(f'\ncoats.png: {width} x {height}, {file.stat().st_size // 1024} KB')


if __name__ == '__main__':
    sys.stdout.reconfigure(encoding='utf8')
    colours = read()
    bad = measure(*colours)
    if '--numbers' not in sys.argv:
        paint(*colours[:2])
    sys.exit(f'{len(bad)} to fix' if bad else 0)
