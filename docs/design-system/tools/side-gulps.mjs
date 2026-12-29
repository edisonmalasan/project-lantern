// node docs/design-system/tools/side-gulps.mjs [make | view | check]
import assert from 'node:assert/strict';
import { readFileSync, writeFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { Picture, cut, ink, fromOutline, smooth, lay, move, sized, chain, lab } from './painted.mjs';
import { readPng, writePng } from './sheet.mjs';
import { coolWarm, minDanger66, nearestDanger } from './painted-light.mjs';
import { real, mix } from './drawn.mjs';

const file = n => fileURLToPath(new URL('../art/' + n, import.meta.url));
const mode = process.argv[2] ?? 'check', per = 160, line = real('#0b111b');
assert(['cut', 'make', 'view', 'check'].includes(mode));

function unpack(path) {
  const { pixelsPerUnit, parts } = JSON.parse(readFileSync(path + '.json', 'utf8'));
  const all = Picture.open(path + '.png'), result = {};
  for (const { name, x, y, width, height, hingeX, hingeY } of parts) {
    const q = new Picture(width, height);
    for (let j = 0; j < height; j++) {
      const i = 4 * ((y + j) * all.w + x);
      q.p.set(all.p.subarray(i, i + 4 * width), j * width * 4);
    }
    result[name] = { q, at: [hingeX, hingeY], per: pixelsPerUnit };
  }
  return result;
}

const green = unpack(file('gulp-crumb/gulp'));
// Box on the painting, size inside the cut, fraction along the foot at the hinge.
// The two cracks, the pair of tools and the splashes keep their loose pieces.
const boxes = {
  frost: {
    eyeA: [453, 742, 480, 781], eyeB: [505, 742, 531, 780],
    pond: [609, 307, 1057, 457, 144, 42],
    skater: [45, 594, 342, 929, 66, 74, .71],
    tree: [1104, 96, 1489, 459, 116, 136, .23],
    'crack-1': [591, 691, 771, 864, 34, 33],
    'crack-2': [795, 692, 942, 865, 29, 34],
    puddle: [1012, 720, 1480, 857, 207, 54],
  },
  sand: {
    eyeA: [454, 741, 481, 781], eyeB: [505, 741, 532, 781],
    'castle-base': [616, 203, 995, 460, 96, 74],
    'tower-1': [1062, 243, 1234, 460, 37, 65],
    'tower-2': [1296, 194, 1486, 460, 39, 85],
    flag: [65, 618, 325, 924, 74, 92, .73],
    'spade-bucket': [633, 680, 910, 874, 71, 50],
    'sand-heap': [1008, 719, 1488, 863, 204, 60],
  },
};

function prop(src, [l, t, r, b, w, h, hinge = .5]) {
  const q = new Picture(w + 6, h + 6);
  lay(q, src, chain(move(3, 3), chain(sized(w / (r - l), h / (b - t)), move(-l, -t))));
  for (let i = 0; i < q.p.length; i += 4) {
    const a = q.p[i + 3];
    if (a < .06) q.p.fill(0, i, i + 4);
    else if (a < .7) for (let k = 0; k < 3; k++) q.p[i + k] = a * line[k];
  }
  return { q, at: [3 + w * hinge, 3 + h] };
}

// The two domes differ slightly between paintings. Carry each column of colour
// between the old lobes and the old foot. Keep the outline, alpha and eye sockets
// of the puppet so the existing rim and tooth masks always land in the same place.
function shared(src, name, [l, t, r, b]) {
  const part = green[name], k = per / part.per;
  const q = new Picture(Math.ceil(part.q.w * k), Math.ceil(part.q.h * k));
  lay(q, part.q, sized(k));
  const edge = fromOutline(q), jelly = name === 'jelly';
  const sample = [];
  for (let x = 0; x < q.w; x++) {
    let top = 0, end = q.h;
    const alpha = y => q.p[4 * (y * q.w + x) + 3];
    while (top < end && alpha(top) < .5) top++;
    while (end > top && alpha(end - 1) < .5) end--;
    const u = l + (r - l) * (.025 + .95 * (x + .5) / q.w);
    const inside = y => src.p[4 * (y * src.w + Math.floor(u)) + 3] >= .5;
    let a = t, z = b;
    while (a < z && !inside(a)) a++;
    while (z > a && !inside(z - 1)) z--;
    for (let y = 0; y < q.h; y++) {
      const j = y * q.w + x, i = 4 * j, opacity = alpha(y);
      if (!opacity) continue;
      const f = (y + .5 - top) / Math.max(1, end - top);
      src.at(u, a + (z - a) * (.035 + .93 * f), sample);
      const m = jelly ? smooth(0, 1.8, edge[j]) : sample[3];
      for (let c = 0; c < 3; c++) q.p[i + c] = opacity * (line[c] + m * (sample[c] - line[c]));
    }
  }
  return { q, at: part.at.map(v => v * k) };
}

function build(kind) {
  const path = file('side-gulps/' + kind + '-gulp');
  const src = ink(cut(path + '-1.png'));
  assert.deepEqual([src.w, src.h], [1536, 1024]);
  const all = new Picture(544, 256), parts = [];
  let x = 8, y = 8, next = 8;
  const cuts = Object.entries({ jelly: [32, 209, 571, 460], ...boxes[kind] })
    .map(([name, box]) => ({ name, ...(green[name] ? shared(src, name, box) : prop(src, box)) }));
  for (const { name, q, at: [hingeX, hingeY] } of cuts.sort((a, b) => b.q.h - a.q.h)) {
    if (kind === 'sand') coolWarm(q, .32);
    if (x + q.w + 8 > all.w) { x = 8; y = next; }
    assert(y + q.h + 8 <= all.h, name + ' outside sheet');
    lay(all, q, move(x, y));
    parts.push({ name, x, y, width: q.w, height: q.h, hingeX: +hingeX.toFixed(4), hingeY: +hingeY.toFixed(4) });
    x += q.w + 8;
    next = Math.max(next, y + q.h + 8);
  }
  const packed = path + '-cuts', png = all.bytes();
  const about = { name: kind + '-gulp', pixelsPerUnit: per, width: all.w, height: all.h, parts };
  if (mode === 'cut' || mode === 'make') {
    writePng(packed + '.png', png);
    writeFileSync(packed + '.json', JSON.stringify(about, null, 2) + '\n');
  }
  assert.deepEqual(JSON.parse(readFileSync(packed + '.json', 'utf8')), about);
  const saved = readPng(packed + '.png');
  assert(saved.width === all.w && saved.height === all.h && saved.data.equals(png.data), 'Stale ' + packed);
  return { all: Picture.open(packed + '.png'), parts: unpack(packed) };
}

// Same linear daylight and lamp as the two stretches of ground in side-ground.mjs.
function light(kind, dim, d, l, ground = false) {
  const ice = kind === 'frost';
  const base = ice && ground ? [.066, .116, .143] : [.096, .102, .102];
  const sky = ice ? (dim ? [.27, .37, .54] : [.80, .86, .92]) : (dim ? [.32, .37, .52] : [.92, .86, .74]);
  const day = mix(base, sky.map(v => 1.25 * v), d * d);
  const bulb = mix(base, [1.21, .97, .73].map(v => 1.25 * v), l * l);
  return mix(day, bulb, bulb[1] ** 4 / (bulb[1] ** 4 + day[1] ** 4));
}

function check(kind, { all, parts }) {
  const levels = [];
  for (const dim of [false, true]) for (let d = 0; d <= 10; d++)
    for (let l = 0; l <= 5; l++) levels.push(light(kind, dim, d / 10, l / 5));
  const results = [nearestDanger(all, [[1, 1, 1]]), minDanger66(all), nearestDanger(all, levels)];
  // The transparent belly of the original drawing is only 36% opaque. Count
  // bright fringe at the outside, and also test the colour inside at full strength.
  const paint = all.bytes();
  let fringe = 0;
  for (let i = 3; i < paint.data.length; i += 4) {
    const a = paint.data[i];
    if (!a) continue;
    if (a > 10 && a < 180 && paint.data[i - 3] + paint.data[i - 2] + paint.data[i - 1] > 540) {
      if ([-4, 4, -4 * all.w, 4 * all.w].some(d => !paint.data[i + d])) fringe++;
    }
    paint.data[i] = 255;
  }
  results.push(nearestDanger({ bytes: () => paint }, levels));
  console.log(kind, 'raw / 66 / 132 / opaque 132', results.map(r => r.of + ' ' + r.best.toFixed(2)), 'bright fringe', fringe);
  assert(results.every(r => r.best >= 8) && !fringe);
  for (const name of ['jelly', 'eyeA', 'eyeB']) {
    const { q, at } = parts[name], master = green[name], k = per / master.per;
    assert.deepEqual(at, master.at.map(v => +(v * k).toFixed(4)));
    const expected = new Picture(q.w, q.h);
    lay(expected, master.q, sized(k));
    for (let i = 3; i < q.p.length; i += 4) assert(Math.abs(q.p[i] - expected.p[i]) <= .5 / 255 + 1e-6);
  }
  const { q } = parts.jelly;
  const foot = [];
  for (let x = Math.floor(q.w * .25); x < q.w * .75; x++) {
    const i = (Math.floor(q.h * .89) * q.w + x) * 4;
    foot.push(100 * lab(...q.p.slice(i, i + 3).map(v => v / q.p[i + 3]))[0]);
  }
  console.log(kind, 'L across the underside', Math.min(...foot).toFixed(1), Math.max(...foot).toFixed(1));
  assert(Math.max(...foot) < (kind === 'frost' ? 72 : 75));
}

const actors = { green };
for (const kind of ['frost', 'sand']) {
  const sheet = build(kind);
  if (mode !== 'view') check(kind, sheet);
  actors[kind] = { ...green, ...sheet.parts };
}
if (mode !== 'cut') {
  const { proof } = await import('./side-gulps-view.mjs');
  proof(actors, light, mode !== 'check');
}
