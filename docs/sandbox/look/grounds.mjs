// The large drawings that fill the ground: one for each kind, 16 x 16 Blocks, made so that it joins itself on all sides.
//   node docs/sandbox/look/grounds.mjs                 writes ground-stone.png, ground-timber.png and ground-silt.png
//   node docs/sandbox/look/grounds.mjs timber          only that one
// A picture of a cave only reads these files. It never works the inside of the ground out for itself, just as the game would not.
import { join } from 'node:path';
import { pathToFileURL } from 'node:url';
import { B, clamp, mix, smooth, light, blend, hash, noise } from './brush.mjs';
import { readPng, writePng, fromLinear, toLinear } from '../../design-system/tools/sheet.mjs';
import { C, PALE, STONE, UMBER, UMBER_DARK, UMBER_PALE, here, say } from './cave.mjs';

export const SIZE = 16, SIDE = SIZE * B;
const mod = (v, n) => ((v % n) + n) % n;

/** Hills and valleys that repeat every 16 Blocks. fx, fy: about how many to a Block. */
function waves(x, y, fx, fy, s) {
  const nx = Math.max(1, Math.round(fx * SIZE)), ny = Math.max(1, Math.round(fy * SIZE)), u = x * nx / SIZE, v = y * ny / SIZE, i = Math.floor(u), j = Math.floor(v), a = u - i, b = v - j;
  const p = a * a * a * (a * (a * 6 - 15) + 10), q = b * b * b * (b * (b * 6 - 15) + 10), at = (m, n) => hash(mod(m, nx), mod(n, ny), s);
  return 2 * mix(mix(at(i, j), at(i + 1, j), p), mix(at(i, j + 1), at(i + 1, j + 1), p), q) - 1;
}
const rough = (x, y, fx, fy, s) => (waves(x, y, fx, fy, s) * 4 + waves(x, y, fx * 2, fy * 2, s + 1) * 2 + waves(x, y, fx * 4, fy * 4, s + 2)) / 7;

// ---------------------------------------------------------------- Stone: boulders and broken masonry
const ACROSS = 6, DOWN = 8, LIGHT = [-0.36, -0.93]; // Shapes of about 2.7 x 2 Blocks. DOWN is even, because each second row is shifted.
/** Shapes that were moved by hand: one boulder stood on its point, and a diamond is the sign of the Snare. */
const MOVED = { 45: [0.3, 0.2] };
/** Which shape lies at a place, how far off its outline is, and which way the nearest side of the outline looks. */
function heap(x, y, round, seed) {
  const wide = SIZE / ACROSS, high = SIZE / DOWN, u = x / wide, v = y / high, cy = Math.floor(v), seeds = [];
  for (let j = cy - 2; j <= cy + 2; j++) { const shift = 0.5 * (j & 1), cx = Math.floor(u - shift); for (let i = cx - 2; i <= cx + 2; i++) { const m = mod(i, ACROSS), n = mod(j, DOWN), [ox, oy] = MOVED[m + n * ACROSS] ?? [0, 0], px = i + shift + 0.5 + 0.85 * (hash(m, n, seed) - 0.5) + ox, py = j + 0.5 + 0.72 * (hash(m, n, seed + 1) - 0.5) + oy; seeds.push([(u - px) ** 2 + (v - py) ** 2, px, py, m, n]); } }
  let own = seeds[0]; for (const s of seeds) if (s[0] < own[0]) own = s;
  let sum = 0, near = 9, nx = 0, ny = 0;
  for (const s of seeds) {
    if (s === own) continue;
    const dx = s[1] - own[1], dy = s[2] - own[2], long = Math.hypot(dx, dy), far = (s[0] - own[0]) / (2 * long), k = Math.hypot(dx / long / wide, dy / long / high), d = far / k;
    if (d > 4) continue; sum += Math.exp(-d / round); if (d < near) { near = d; nx = dx / long / wide / k; ny = dy / long / high / k; }
  }
  return { n: hash(own[3], own[4], seed + 2), id: own[3] + own[4] * ACROSS, far: Math.max(0, -round * Math.log(sum)), nx, ny, x: (u - own[1]) * wide, y: (v - own[2]) * high };
}
const SEAM = C.abyss.map(v => v * 0.8);
function stone(x, y) {
  const s = heap(x + 0.2 * waves(x, y, 0.7, 0.7, 410) + 0.045 * waves(x, y, 2.6, 2.6, 411), y + 0.2 * waves(x, y, 0.7, 0.7, 412) + 0.045 * waves(x, y, 2.6, 2.6, 413), 0.035, 420);
  const dark = smooth(0.07, 0.028, s.far), border = 0.5, slant = s.far < border ? smooth(border, 0, s.far) : 0, up = s.nx * LIGHT[0] + s.ny * LIGHT[1], faced = slant > 0 ? up * mix(0.55, 1, slant) : 0;
  let tone = 0.36 + 0.28 * s.n + 0.62 * faced + 0.1 * rough(x, y, 0.8, 1.3, 414) - 0.1 * clamp(s.y / 1.1, -1, 1);
  if (s.n < 0.5) { // Broken masonry: a piece of an old wall, lying as it fell.
    const turn = (hash(s.id, 1, 415) - 0.5) * 1.1, u = s.x * Math.cos(turn) + s.y * Math.sin(turn), v = -s.x * Math.sin(turn) + s.y * Math.cos(turn), t = v / 0.56 + 40 + hash(s.id, 2, 415), row = Math.floor(t), q = u / 1.05 + 40 + 0.5 * (row & 1) + hash(s.id, 3, 415), brick = Math.floor(q);
    const joint = Math.min(Math.min(q - brick, brick + 1 - q) * 1.05, Math.min(t - row, row + 1 - t) * 0.56);
    tone += 0.3 * (hash(brick, row, 416 + s.id) - 0.5) + 0.14 * smooth(0.12, 0.03, (t - row) * 0.56) - 0.08;
    if (joint < 0.05) return blend(blend(STONE[0], SEAM, 0.75 * smooth(0.05, 0.036, joint)), SEAM, dark);
  }
  const c = blend(STONE[0], STONE[1], clamp(tone) * 1.05), lit = clamp(faced) * smooth(0.055, 0.085, s.far) * smooth(0.16, 0.1, s.far);
  return blend(blend(c, PALE, 0.5 * lit), SEAM, dark);
}

// ---------------------------------------------------------------- Silt: settled in water, in long soft layers
const LAYERS = 44;
function silt(x, y) {
  const v = (y + 0.95 * waves(x, y, 0.34, 0.3, 70) + 0.16 * waves(x, y, 1.1, 0.9, 71)) * LAYERS / SIZE, at = q => q + (hash(mod(q, LAYERS), 3, 77) - 0.5) * 0.8;
  let k = Math.floor(v); if (v < at(k)) k--; else if (v >= at(k + 1)) k++;
  const t = (v - at(k)) / (at(k + 1) - at(k)), n = mod(k, LAYERS), tone = hash(n, 8);
  const c = blend(UMBER_DARK, UMBER, clamp(0.3 + 0.5 * tone + 0.34 * (0.5 - smooth(0, 1, t)) + 0.1 * rough(x, y, 2.6, 2.6, 73)));
  return blend(c, UMBER_PALE, 0.24 * Math.exp(-(((t - 0.05) / 0.07) ** 2)) * clamp(0.5 + waves(x, n * 3.1, 0.6, 1, 72)));
}

// ---------------------------------------------------------------- Timber: the crushed beams of a sunk house
// Old wood that lay in the wet: a third of its colour is gone, so that Wick stays the warmest thing on the floor.
const pale = hex => { const c = light(hex), v = 0.2126 * c[0] + 0.7152 * c[1] + 0.0722 * c[2]; return blend(c, [v, v, v], 0.36); };
const WOOD = ['#2b2621', '#6a5d49', '#a3957a'].map(pale), CUT = ['#453c31', '#94866b'].map(pale);
/** Every beam: where its middle is, how it lies, half its length and half its height, and which of its ends is a clean cut. The last ones lie on top. */
const beams = (() => {
  const all = [], h = (k, q) => hash(k, q, 800);
  // Those at the bottom lie nearly flat and leave no hole. Those on top were pushed through them.
  for (let j = 0; j < 16; j++) for (let i = 0; i < 5; i++) { const k = i + j * 5; all.push({ x: (i + 0.5 * (j & 1) + 0.5 * h(k, 0)) * 3.2, y: j + 0.5 + 0.25 * (h(k, 1) - 0.5), a: (h(k, 2) - 0.5) * 0.42, l: 1.85 + 0.3 * h(k, 3), t: 0.5 + 0.22 * h(k, 4) ** 1.5, z: h(k, 5), cut: h(k, 6) > 0.4 ? 1 : -1, n: k }); }
  for (let j = 0; j < 4; j++) for (let i = 0; i < 4; i++) { const k = 200 + i + j * 4, way = h(k, 7) > 0.5 ? 1 : -1; all.push({ x: (i + 0.5 * (j & 1) + 0.1 + 0.8 * h(k, 0)) * 4, y: (j + 0.1 + 0.8 * h(k, 1)) * 4, a: way * (0.3 + 0.9 * h(k, 2)), l: 1.4 + 0.6 * h(k, 3), t: 0.28 + 0.36 * h(k, 4), z: 1 + h(k, 5), cut: h(k, 6) > 0.5 ? 1 : -1, n: k }); }
  // Beams that point at you: only their sawn end is seen.
  for (let j = 0; j < 4; j++) for (let i = 0; i < 4; i++) { const k = 340 + i + j * 4; if (h(k, 7) < 0.15) continue; const half = 0.34 + 0.24 * h(k, 3); all.push({ x: (i + 0.5 * (j & 1) + 0.15 + 0.7 * h(k, 0)) * 4, y: (j + 0.15 + 0.7 * h(k, 1)) * 4, a: (h(k, 2) - 0.5) * 1.2, l: half, t: half * (0.85 + 0.2 * h(k, 4)), z: 1.3 + h(k, 5), end: true, n: k }); }
  return all.sort((p, q) => q.z - p.z).map(b => ({ ...b, cos: Math.cos(b.a), sin: Math.sin(b.a) }));
})();
/** The cut face of a beam. The heart of the tree lies near one corner, so the rings are only arcs: a whole open ring is the shape of a danger. */
function sawn(b, u, v, half, d) {
  const hx = (hash(b.n, 7, 800) > 0.5 ? 1 : -1) * half * 0.9, hy = b.t * 0.8, r = Math.hypot(u - hx, v - hy) + 0.02 * noise(u * 6 + b.n, v * 6, 801), ring = 0.5 + 0.5 * Math.cos(r * 2 * Math.PI / 0.115), a = Math.atan2(v - hy, u - hx);
  const split = Math.abs(Math.sin(a * 2 + b.n)) * r < 0.012 && r > 0.1 && r < 0.55, tone = 0.5 + 0.25 * hash(b.n, 8, 800) - 0.3 * ring + 0.14 * noise(u * 9, v * 9 + b.n, 802);
  return blend(blend(CUT[0], CUT[1], clamp(tone)), SEAM, Math.max(split ? 0.7 : 0, 0.35 * smooth(0.09, 0.03, d)));
}
/**
 * How far the torn end of a beam is broken back at a place across it (0 to 1). Two to four long splinters, one of them far longer
 * than the rest and each leaning its own way. Never an even row: teeth in a row are the sign of a Slam.
 */
function tornAt(n, across) {
  const h = q => hash(n, q, 804), many = 2 + Math.floor(3 * h(0)), wide = Array.from({ length: many }, (_, k) => 0.35 + h(k + 1)), sum = wide.reduce((a, b) => a + b), longest = Math.floor(h(9) * many);
  let k = 0, at = 0; const a = clamp(across, 0, 0.999) * sum; while (k < many - 1 && a >= at + wide[k]) at += wide[k++];
  const t = (a - at) / wide[k], tip = 0.12 + 0.76 * h(k + 20), rise = t < tip ? t / tip : (1 - t) / (1 - tip), long = k === longest ? 0.55 + 0.25 * h(k + 30) : 0.05 + 0.2 * h(k + 30) ** 2;
  return 0.8 - long * rise ** 1.25 - 0.14 * h(40) * across;
}
function timber(x, y) {
  let shade = 1;
  for (const b of beams) {
    const dx = mod(x - b.x + 8, 16) - 8, dy = mod(y - b.y + 8, 16) - 8; if (dx * dx + dy * dy > 6) continue;
    const u = dx * b.cos + dy * b.sin, v = -dx * b.sin + dy * b.cos, way = b.cut ?? 1;
    // The edges bow a little. The end that is no clean cut is torn into long teeth of unequal length.
    const t = b.t + 0.025 * noise(u * 1.4 + b.n, v > 0 ? 3 : 9, 803), torn = !b.end && u * way < 0 ? tornAt(b.n, (v / t + 1) / 2) : 0, d = Math.min(t - Math.abs(v), b.l - torn - Math.abs(u));
    if (d < 0) { if (d > -0.13 && b.z > 0.9) shade = Math.min(shade, mix(0.42, 1, smooth(0, 0.13, -d))); continue; }
    if (d < 0.028) return SEAM;
    let c; const upper = b.t - 0 - Math.abs(v) < 0.075 && v < 0;
    if (b.end) c = sawn(b, u, v, b.l, d);
    else {
      const face = b.l - 0.24; // The clean end shows its cut face, seen a little from the side.
      if (u * way > face) { if (u * way < face + 0.022) return blend(SEAM, WOOD[0], 0.3); c = sawn(b, (u * way - face - 0.12) * 2.4, v, 0.29, d); }
      else {
        // Long grain that flows round the knots.
        const kx = (hash(b.n, 9, 800) - 0.5) * b.l * 1.1, ky = (hash(b.n, 10, 800) - 0.5) * b.t, knot = Math.hypot((u - kx) / 2.6, v - ky), bow = 0.1 * Math.exp(-((knot / 0.13) ** 2)) * Math.sign(v - ky);
        const w = v - bow + 0.035 * noise(u * 0.9, b.n, 805), fine = noise(u * 1.3 + b.n * 3, w * 26, 806), broad = noise(u * 0.5 + b.n, w * 8, 807), line = Math.abs(noise(u * 0.7 + b.n * 5, w * 11, 808));
        const tone = 0.42 + 0.5 * (hash(b.n, 11, 800) - 0.5) + 0.12 * fine + 0.2 * broad - 0.32 * v / b.t;
        c = blend(WOOD[0], WOOD[1], clamp(tone)); c = blend(c, SEAM, 0.55 * smooth(0.055, 0.015, line) * smooth(0.04, 0.12, d));
        if (hash(b.n, 9, 800) > 0.35) c = blend(c, WOOD[0], 0.8 * smooth(0.075, 0.045, knot));
        const crack = Math.abs(w - (hash(b.n, 12, 800) - 0.5) * b.t) - 0.018 * smooth(0, 0.9, u * -way + b.l * 0.2); if (crack < 0 && hash(b.n, 13, 800) > 0.4) c = blend(c, SEAM, 0.85);
      }
      if (upper) c = blend(c, WOOD[2], 0.55 * smooth(0.075, 0.03, d));
    }
    return c.map(k => k * shade);
  }
  return blend(WOOD[0], WOOD[1], 0.16 + 0.12 * waves(x, y, 0.6, 9, 809)).map(k => k * mix(0.75, 1, shade)); // More wood, deeper in: never a hole.
}

// ---------------------------------------------------------------- To a file, and back
export const GROUNDS = { stone, timber, silt };
/** The drawings are dark, and a file has few dark steps: they are kept brighter, and taken back when they are read. */
const LIFT = 2;
export const fileOf = name => join(here, `ground-${name}.png`);
export function draw(name) {
  const data = Buffer.alloc(SIDE * SIDE * 4), sum = [0, 0, 0];
  for (let y = 0; y < SIDE; y++) for (let x = 0; x < SIDE; x++) {
    sum.fill(0); // Four looks at each pixel, so that lines are smooth.
    for (const [a, b] of [[0.25, 0.25], [0.75, 0.25], [0.25, 0.75], [0.75, 0.75]]) { const c = GROUNDS[name]((x + a) / B, (y + b) / B); for (let k = 0; k < 3; k++) sum[k] += c[k] / 4; }
    const o = (y * SIDE + x) * 4; for (let k = 0; k < 3; k++) data[o + k] = clamp(Math.round(255 * fromLinear(sum[k] * LIFT)), 0, 255); data[o + 3] = 255;
  }
  writePng(fileOf(name), { width: SIDE, height: SIDE, data }); say(`ground-${name}.png`);
}
/** The colour of a drawing at a pixel of the World. */
export function readGround(name) {
  const { data, width } = readPng(fileOf(name)), table = Float32Array.from({ length: 256 }, (_, i) => toLinear(i / 255) / LIFT);
  return (px, py) => { const o = (mod(py, SIDE) * width + mod(px, SIDE)) * 4; return [table[data[o]], table[data[o + 1]], table[data[o + 2]]]; };
}
if (process.argv[1] && import.meta.url === pathToFileURL(process.argv[1]).href) { const asked = process.argv.slice(2).filter(a => a in GROUNDS); for (const name of asked.length ? asked : Object.keys(GROUNDS)) draw(name); }
