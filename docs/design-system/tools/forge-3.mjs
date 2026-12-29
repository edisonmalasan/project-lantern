// node docs/design-system/tools/forge-3.mjs make    cut the bell forge, fit its three lights and show them
// node docs/design-system/tools/forge-3.mjs check   read back the cuts, test the fit and colours, compare the proof
import assert from 'node:assert/strict';
import { readFileSync, writeFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { drawn, L, real } from './drawn.mjs';
import { Picture, chain, lay, move, sized, smooth } from './painted.mjs';
import { coolWarm, minDanger66, nearestDanger } from './painted-light.mjs';
import { readPng, writePng } from './sheet.mjs';
import { light } from './night-twin-view.mjs';
import { background } from './trap-views.mjs';
import { save, spirit, stamp } from './side-ground-view.mjs';

const mode = process.argv[2];
assert(['make', 'check'].includes(mode), 'Use make or check');
const file = name => fileURLToPath(new URL('../' + name, import.meta.url));
const sheet = 'forge-3-painted', dest = file('art/first-world/' + sheet);
const old = file('../sandbox/look/step-1/stands'), original = JSON.parse(readFileSync(old + '.json'));
const parts = original.parts.filter(p => /^forge-3(-light-[123])?$/.test(p.name));
const [stove, ...fires] = parts;
assert.deepEqual(parts.map(p => p.name), ['forge-3', 'forge-3-light-1', 'forge-3-light-2', 'forge-3-light-3']);
const { width: w, height: h, hingeX, hingeY } = stove, per = original.pixelsPerUnit;
for (const p of parts) assert.deepEqual([p.width, p.height, p.hingeX, p.hingeY, per], [336, 352, 168, 352, 160]);

function extract(page, part) {
  const q = new Picture(part.width, part.height);
  lay(q, page, move(-part.x, -part.y));
  return q;
}

function paint() {
  const src = Picture.open(file('art/forge-3/forge-3-1.png'));
  assert.deepEqual([src.w, src.h], [1254, 1254]);
  // Drop the stray veil, close the opaque interiors and give partial edges the colour of the ink.
  const ink = real('#0b111b');
  for (let i = 0; i < src.p.length; i += 4) {
    const a = src.p[i + 3];
    if (a < .06) src.p.fill(0, i, i + 4);
    else if (a < .85) for (let c = 0; c < 3; c++) src.p[i + c] = a * ink[c];
    else if (a > .95) for (let c = 0; c < 4; c++) src.p[i + c] /= a;
  }
  // A short spindle between the pivot pins shows through the gaps at each side of the bell.
  const axle = 'M54 128H185';
  const q = drawn(L(axle, '#0b111b', 9) + L(axle, '#5b5151', 4), w, h);
  // At half opacity map [124,75..1095,1173] onto the original [9,5..325,352].
  lay(q, src, chain(move(167, 352), chain(sized(316 / 971, 347 / 1098), move(-609.5, -1173))));
  coolWarm(q, .08);
  return q;
}

function fit(fire, base) {
  const q = new Picture(w, h);
  for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) {
    const i = 4 * (y * w + x);
    if (!fire.p[i + 3]) continue;
    // Move the surface of the metal onto the new lip. Keep the fire behind the arch and grate.
    const pot = y < 180, to = pot ? i + 4 * (2 * w + 2) : i;
    const cover = pot ? 1 : smooth(.035, .008, base.p[i + 1]);
    for (let c = 0; c < 4; c++) q.p[to + c] = fire.p[i + c] * cover;
  }
  return q;
}

function build() {
  const base = paint(), stands = Picture.open(old + '.png'), cuts = [base, ...fires.map(p => fit(extract(stands, p), base))];
  const pad = 8, width = 2 * (w + pad) + pad, height = 2 * (h + pad) + pad;
  const page = new Picture(width, height), list = { name: sheet, pixelsPerUnit: per, width, height, parts: [] };
  for (const [i, part] of parts.entries()) {
    const x = pad + i % 2 * (w + pad), y = pad + Math.floor(i / 2) * (h + pad);
    lay(page, cuts[i], move(x, y));
    list.parts.push({ ...part, x, y });
  }
  const png = page.bytes();
  if (mode === 'make') {
    writePng(dest + '.png', png);
    writeFileSync(dest + '.json', JSON.stringify(list, null, 2) + '\n');
  }
  const saved = JSON.parse(readFileSync(dest + '.json')), image = readPng(dest + '.png');
  assert.deepEqual(saved, list, 'Stale Forge list');
  assert(image.width === width && image.height === height && image.data.equals(png.data), 'Stale Forge sheet');
  const packed = Picture.open(dest + '.png');
  return saved.parts.map(p => extract(packed, p));
}

function check([base, ...lights]) {
  const alpha = (q, x, y) => q.p[4 * (y * w + x) + 3];
  const levels = [false, true].flatMap(dim => Array.from({ length: 66 }, (_, i) => light('meadow', dim, i % 11 / 10, Math.floor(i / 11) / 5)));
  const day = [1, 1, 1], third = day.map(v => v / 3);
  const tests = [nearestDanger(base, [day]), minDanger66(base), nearestDanger(base, levels)];
  assert.equal(tests[0].brightEdge, 0, 'Pale fringe on black');
  const bounds = p => {
    let l = w, r = 0, t = h, b = 0;
    for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) if (alpha(p, x, y) >= .5) {
      l = Math.min(l, x); r = Math.max(r, x + 1); t = Math.min(t, y); b = Math.max(b, y + 1);
    }
    return [l, t, r, b];
  };
  assert.deepEqual(bounds(base), [9, 5, 325, 352]);
  for (const [x, y] of [[66, 128], [172, 128], [131, 290], [166, 350]]) assert(alpha(base, x, y) > .95, 'Broken axle, hearth or foot');
  for (const [x, y] of [[72, 145], [166, 147], [222, 97], [266, 37]]) assert(alpha(base, x, y) < .05, 'Closed air gap');
  const heights = new Set();
  for (const fire of lights) {
    let top = h;
    for (let y = 180; y < h; y++) for (let x = 0; x < w; x++) if (alpha(fire, x, y) >= .5) {
      top = Math.min(top, y);
      assert(alpha(base, x, y) > .99 && base.p[4 * (y * w + x) + 1] < .025, 'Light outside the hearth');
    }
    heights.add(top);
    for (const x of [60, 120, 180]) assert(alpha(fire, x, 83) > .85 && alpha(base, x, 84) > .9, 'Cold gap at the rim');
    for (const x of [100, 129, 158]) for (const y of [310, 319]) assert.equal(alpha(fire, x, y), 0, 'Grate covered');
    const lit = [day, third, [1.21, .97, .73], light('meadow', true, 1, 0), light('meadow', true, .36, 1)].map(dark => {
      const q = new Picture(w, h);
      lay(q, base, move(0, 0), { dark });
      lay(q, fire, move(0, 0));
      return nearestDanger(q, [day]);
    });
    tests.push(lit.reduce((a, b) => a.best < b.best ? a : b));
  }
  assert(heights.size === 3 && !heights.has(h), 'Missing or repeated fire');
  for (const t of tests) assert(t.best >= 8, t.of + ' at ' + t.best);
  console.log('Forge 3 / cold, lamp 66, Meadow 132, three lit frames:', tests.map(t => t.of + ' ' + t.best.toFixed(2)).join(' / '));
}

function proof(cuts) {
  const name = 'forge-3', floor = 202, height = 222, step = 260, top = 134;
  const page = new Picture(1740, 1600), labels = [], ink = [...real('#0b111b'), 1];
  for (let i = 0; i < page.p.length; i += 4) page.p.set(ink, i);
  const label = (x, y, text, size = 17, colour = '#b9cbd2') => labels.push([x, y, text, size, colour]);
  label(18, 10, 'Forge 3    /    The bell in its yoke', 28, '#f3ead2');
  label(1460, 18, '2 × 2 Blocks     /     77 px per Block');
  label(18, 59, 'Drawn    /    Forge 2 and Forge 3');
  label(440, 59, 'Painted    /    Cold stove and three frames of fire');
  label(1240, 59, 'Painted    /    Wick at the forge');
  const draw = (view, x, y, frame, scale, dark) => {
    const m = chain(move(x, y), chain(sized(scale), move(-hingeX, -hingeY)));
    lay(view, cuts[0], m, { dark });
    if (frame) lay(view, cuts[frame], m);
  };
  const rows = ['Bright', 'Dim', 'Dim by lamplight', 'Grey at one-third light'];
  for (const [i, title] of rows.entries()) {
    const y = top + i * step, dim = i === 1 || i === 2, lamp = i === 2;
    const dark = light('meadow', dim, lamp ? .36 : 1, lamp ? 1 : 0);
    const panel = (width, lamps) => background(width, height, floor, dim, lamp ? lamps : []);
    const drawn = panel(404, [1.3, 3.9]), painted = panel(780, [1.3, 3.8, 6.3, 8.8]), scene = panel(484, [5.7]);
    for (const [j, x] of [102, 302].entries()) {
      stamp(drawn, 'forge-' + (j + 2), x, floor, dark);
      stamp(drawn, 'forge-' + (j + 2) + '-light-1', x, floor);
    }
    for (let j = 0; j < 4; j++) draw(painted, 99 + 194 * j, floor, j, 77 / per, dark);
    stamp(scene, 'painted-workbench', 93, floor, dark);
    stamp(scene, 'painted-lamp', 441, floor, dark);
    if (lamp) stamp(scene, 'painted-lamp-light', 441, floor);
    draw(scene, 303, floor, 1, 77 / per, dark);
    spirit(scene, 'wick', 232, floor, 'idle', dim ? .3 : .075);
    label(18, y - 31, title, 18, '#f3ead2');
    for (const [panel, x] of [[drawn, 16], [painted, 440], [scene, 1240]]) {
      if (i === 3) for (let j = 0; j < panel.p.length; j += 4)
        panel.p.fill((.2126 * panel.p[j] + .7152 * panel.p[j + 1] + .0722 * panel.p[j + 2]) / 3, j, j + 3);
      lay(page, panel, move(x, y));
    }
  }
  label(18, 1180, 'At 160 px per Block    /    Cold on black, cold on ivory, lit in Bright and Dim', 20, '#f3ead2');
  for (let j = 0; j < 4; j++) {
    const panel = new Picture(412, 368), rgb = [...real(['#000000', '#ebe6d9', '#91aeb0', '#1a263c'][j]), 1];
    for (let i = 0; i < panel.p.length; i += 4) panel.p.set(rgb, i);
    draw(panel, 206, 360, j < 2 ? 0 : j, 1, light('meadow', j === 3, 1, 0));
    lay(page, panel, move(16 + j * 432, 1218));
  }
  if (mode === 'make') save(page, name, labels);
  const saved = readPng(file('pictures/' + name + '.png')), now = page.bytes();
  assert.deepEqual([saved.width, saved.height], [page.w, page.h]);
  for (const [y, h] of [...rows.map((_, i) => [top + i * step, height]), [1218, 368]]) {
    const a = 4 * page.w * y, b = 4 * page.w * (y + h);
    assert(saved.data.subarray(a, b).equals(now.data.subarray(a, b)), 'Stale Forge picture at row ' + y);
  }
}

const cuts = build();
check(cuts);
proof(cuts);
