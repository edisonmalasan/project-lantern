// The painted Long Meadow put together out of its cut parts (art/meadow-cuts, art/meadow-repaint-1). Plain Node: no Unity; a browser only to pack the film.
//   node docs/design-system/tools/meadow-together.mjs pictures            pictures/meadow-together-day.png and -night.png
//   node docs/design-system/tools/meadow-together.mjs oaks                pictures/meadow-oaks.png: the oak at three heights, still and at both ends of its sway
//   node docs/design-system/tools/meadow-together.mjs wood [2]            art/meadow-cuts/oak-wood and oak-swing-wood, .png and .json: the whole wood of each oak in one picture, for the game
//   node docs/design-system/tools/meadow-together.mjs film [folder]       pictures/meadow-together.mp4: 8 seconds round and round. The folder keeps the single pictures
//   node docs/design-system/tools/meadow-together.mjs look <out.png> <picture of the film>
//   node docs/design-system/tools/meadow-together.mjs check               how high the plants stand over the walking line, how near everything comes to a danger's colour, what the parts weigh
// The player's drawing is art/mask-art.js and mask-motion.js. MASKS=<folder with both> takes them from elsewhere.
import { existsSync, mkdtempSync, readFileSync, readdirSync, rmSync, statSync, writeFileSync } from 'node:fs';
import { spawn } from 'node:child_process';
import { freemem, tmpdir } from 'node:os';
import { createRequire } from 'node:module';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { fromLinear, writePng } from './sheet.mjs';
import { pack } from './film.mjs';
import { E, G, L, P, drawn, n, out, r, real, seeded, soft } from './drawn.mjs';
import { Picture, clamp, copy, lab, smooth } from './painted.mjs';
import { colours } from './hill-ram.mjs';
import { figures } from '../art/meadow-trial/figures.mjs';

const here = dirname(fileURLToPath(import.meta.url)), base = join(here, '..'), say = console.log;
export const W = 1920, H = 1080, PER = 77, RATE = 30, MANY = 240, WIDE = 2560, CAM = 300, SWING = 600; // CAM: where the still pictures look. SWING: how far the view of the film moves.
const TAU = Math.PI * 2, bell = (x, y, w, h = w) => Math.exp(-((x / w) ** 2 + (y / h) ** 2)), mix = (a, b, t) => a + (b - a) * t, mix3 = (a, b, t) => [0, 1, 2].map(k => mix(a[k], b[k], t));

// ---------------------------------------------------------------- The shape of the ground, in pixels of the World. Every step is one Block.
const LINE = [[-10, 675], [430, 675], [584, 829], [738, 829], [738, 752], [1739, 752], [1739, 675], [2278, 675], [2355, 752], [2580, 752]];
export const surface = x => { for (let i = 0; i + 1 < LINE.length; i++) { const [a, b] = LINE[i], [c, d] = LINE[i + 1]; if (x >= a && x < c) return b + (d - b) * (x - a) / (c - a); } return 752; };
const slope = x => x > 430 && x < 584 || x > 2278 && x < 2355 ? 45 : 0;
const STEPS = [738, 1739]; // Here the ground goes straight up by one Block, to the right.
export const PLACE = { gulp: 915, player: 1140, lamp: 1330, stall: 1530, oak: 1990 };

// ---------------------------------------------------------------- Parts
const sheets = {};
/** One cut part. at: its pivot inside it. Both in pixels of its sheet. */
export function part(sheet, name) {
  const near = ['oak', 'gulp', 'crumb'].includes(sheet), file = join(base, 'art', near ? 'meadow-repaint-1' : 'meadow-cuts', sheet + '-cuts'), s = sheets[sheet] ??= { q: Picture.open(file + '.png'), list: JSON.parse(readFileSync(file + '.json', 'utf8')) }, c = s.list[name];
  if (!c) throw new Error(`No part ${sheet}/${name}`); const [l, t, x, y] = c.box; return { q: s.q, l, t, w: x - l, h: y - t, at: [c.pivot[0] - l, c.pivot[1] - t], points: c.points ? Object.fromEntries(Object.entries(c.points).map(([k, v]) => [k, [v[0] - l, v[1] - t]])) : {} };
}
/** The part at screen size: a picture of its own, and where the pivot lies in it. */
function sized(p, sx, sy = sx, flip = false, change) {
  const w = Math.ceil(p.w * sx) + 4, h = Math.ceil(p.h * sy) + 4, to = new Picture(w, h), nx = Math.max(1, Math.ceil(1.5 / sx)), ny = Math.max(1, Math.ceil(1.5 / sy)), c = [0, 0, 0, 0];
  for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) { const o = (y * w + x) * 4; for (let v = 0; v < ny; v++) for (let u = 0; u < nx; u++) { let X = (x - 2 + (u + .5) / nx) / sx; if (flip) X = p.w - X; p.q.at(p.l + X, p.t + (y - 2 + (v + .5) / ny) / sy, c); for (let k = 0; k < 4; k++) to.p[o + k] += c[k] / nx / ny; } }
  if (change) change(to); return { q: to, px: (flip ? p.w - p.at[0] : p.at[0]) * sx + 2, py: p.at[1] * sy + 2 };
}
/**
 * A long bough made shorter: cut off at the column `from` behind the trunk, and from its hook on it grows thinner and shorter, down to `tip` of its size at the twigs.
 * The bark is not squeezed: width and height shrink together, along the middle of the wood. The pivot stays where it was, so the hook does too.
 */
function shorter(p, from, tip) {
  const FULL = p.points.hook[0], THIN = FULL - 168, W = Math.min(p.w, from), middle = new Float64Array(W), size = x => mix(tip, 1, smooth(THIN, FULL, x)), c = [0, 0, 0, 0];
  for (let x = THIN; x <= FULL; x++) { let a = 1e9, b = -1; for (let y = 0; y < p.h; y++) { p.q.at(p.l + x + .5, p.t + y + .5, c); if (c[3] > .5) { a = Math.min(a, y); b = y; } } middle[x] = (a + b) / 2; }
  const calm = middle.slice(); for (let x = THIN; x <= FULL; x++) { let s = 0, n = 0; for (let k = -12; k <= 12; k++) { const v = middle[Math.max(THIN, Math.min(FULL, x + k))]; s += v; n++; } calm[x] = s / n; } for (let x = 0; x < THIN; x++) calm[x] = calm[THIN];
  const back = [], high = []; let to = FULL, y = calm[FULL]; for (let x = FULL; x > 0; x -= .25) { const k = size(x); to -= .25 * k; const i = Math.floor(x), j = Math.floor(x - .25); y += (calm[Math.max(0, j)] - calm[i]) * k; const X = Math.floor(to); if (back[X] === undefined) { back[X] = x; high[X] = y; } }
  const first = Math.floor(to), w = W - first, q = new Picture(w, p.h); for (let X = first; X < W; X++) { const thin = X < FULL; for (let Y = 0; Y < p.h; Y++) { const o = (Y * w + X - first) * 4, n = thin ? 4 : 1; for (let v = 0; v < n; v++) for (let u = 0; u < n; u++) { let sx = X + .5, sy = Y + .5; if (thin) { const m = back[X] ?? back[X + 1], k = size(m); sx = m + ((u + .5) / n - .5) / k; sy = calm[Math.floor(m)] + (Y + (v + .5) / n - (high[X] ?? high[X + 1])) / k; } if (sx < 0 || sy < 0 || sy >= p.h) continue; p.q.at(p.l + sx, p.t + sy, c); const m = clamp((W - X) / 24) / n / n; for (let k = 0; k < 4; k++) q.p[o + k] += c[k] * m; } } }
  return { q, l: 0, t: 0, w, h: p.h, at: [p.at[0] - first, p.at[1]], points: {} };
}
const forget = name => { delete sheets[name]; };

/**
 * Lays a part of screen size on the page, its pivot at x, y. turn: in degrees round the pivot. bend: how far its upper end is blown aside, in pixels, more the higher.
 * light(x, y, to): what falls on this place of the page. wave: where a whole strip of plants is moved, by place.
 */
function put(page, { q, px, py }, x, y, { turn = 0, bend = 0, light, wave, size = 1, wide = 1, much = 1 } = {}) {
  const a = turn * Math.PI / 180, C = Math.cos(a), S = Math.sin(a), { w, h, p } = q, M = [1, 1, 1], reach = Math.abs(bend) + 2 + (wave ? 10 : 0), ends = [[-px, -py], [w - px, -py], [w - px, h - py], [-px, h - py]].map(([u, v]) => [x + (u * C * wide - v * S) * size, y + (u * S * wide + v * C) * size]);
  const x0 = Math.max(0, Math.floor(Math.min(...ends.map(v => v[0])) - reach)), x1 = Math.min(page.w, Math.ceil(Math.max(...ends.map(v => v[0])) + reach)), y0 = Math.max(0, Math.floor(Math.min(...ends.map(v => v[1])))), y1 = Math.min(page.h, Math.ceil(Math.max(...ends.map(v => v[1])) + 1)), P = page.p;
  for (let Y = y0; Y < y1; Y++) for (let X = x0; X < x1; X++) {
    let dx = X + .5 - x, dy = Y + .5 - y; if (bend) { const up = clamp(-dy / py); dx -= bend * up * (.4 + .6 * up); } if (wave) dx -= wave(X, Y);
    const u = (dx * C + dy * S) / size / wide + px - .5, v = (dy * C - dx * S) / size + py - .5, i = Math.floor(u), j = Math.floor(v); if (i < -1 || j < -1 || i >= w || j >= h) continue;
    const f = u - i, g = v - j, o = (j * w + i) * 4, m00 = i < 0 || j < 0 ? 0 : (1 - f) * (1 - g), m10 = i + 1 >= w || j < 0 ? 0 : f * (1 - g), m01 = i < 0 || j + 1 >= h ? 0 : (1 - f) * g, m11 = i + 1 >= w || j + 1 >= h ? 0 : f * g, o2 = o + w * 4;
    const A = ((m00 && p[o + 3] * m00) + (m10 && p[o + 7] * m10) + (m01 && p[o2 + 3] * m01) + (m11 && p[o2 + 7] * m11)) * much; if (A < .002) continue; if (light) light(X, Y, M); const z = (Y * page.w + X) * 4, rest = 1 - A;
    for (let k = 0; k < 3; k++) P[z + k] = ((m00 && p[o + k] * m00) + (m10 && p[o + 4 + k] * m10) + (m01 && p[o2 + k] * m01) + (m11 && p[o2 + 4 + k] * m11)) * much * M[k] + P[z + k] * rest; P[z + 3] = A + P[z + 3] * rest;
  }
}

// ---------------------------------------------------------------- The oak. Three trunks, one set of wood and leaves.
// Wood: a piece, its scales, and where it goes: on the neck of the one below it, or at a place from the foot (right, up) in Blocks. Leaves: a clump, its place from the foot in Blocks, scale, how far it sways in degrees, back (behind the wood) or not.
export const { about: _, ...OAKS } = JSON.parse(readFileSync(join(base, 'art/meadow-cuts/oak-trees.json'), 'utf8'));
/** Wood as one picture and leaves one by one, ready for the screen. */
export function oak(kind, said, Z = 1) { // Z: how many times as large as on the screen.
  const ends = (q, row) => { let a = 1e9, b = -1; for (let x = 0; x < q.w; x++) if (q.p[(row * q.w + x) * 4 + 3] > .5) { a = Math.min(a, x); b = x; } return [a, b]; }; // said: for `check`, how well each piece of the trunk meets the one below.
  const tree = OAKS[kind], w = 1640 * Z, h = 1000 * Z, foot = [960 * Z, 980 * Z], wood = new Picture(w, h), at = (x, y) => [foot[0] + x * PER * Z, foot[1] - y * PER * Z]; let neck = null;
  for (const t of tree.trunk) { const p = part('wood', t.piece), s = sized(p, t.wide * Z, t.high * Z, t.flip), x = (neck ? neck[0] : foot[0]) + (t.shift ?? 0) * PER * Z, y = neck ? neck[1] : foot[1]; if (neck && said) { const row = Math.round(y - 4), a = ends(wood, row), b = ends(s.q, Math.round(row - y + s.py)); said.push([t.piece, a[1] - a[0], b[1] - b[0], (a[0] + a[1]) / 2 - (b[0] + b[1]) / 2 - x + s.px]); } if (neck) for (let r = Math.round(y) - 24 * Z; r < Math.round(y) - 4 * Z; r++) for (let c = 0, Y = r - Math.round(y - s.py), full = Math.max(...Array.from({ length: s.q.w }, (_, X) => s.q.p[(Y * s.q.w + X) * 4 + 3])); c < w; c++) { const i = (r * w + c) * 4, X = c - Math.round(x - s.px), A = X < 0 || X >= s.q.w ? 0 : s.q.p[(Y * s.q.w + X) * 4 + 3] / full; if (wood.p[i + 3] > A) { const m = A / wood.p[i + 3]; for (let k = 0; k < 4; k++) wood.p[i + k] *= m; } } /* The neck ends where the piece above it leans away. */ put(wood, s, x, y); if (neck && said) { let thin = 1; for (let r = Math.round(y) - 30; r < Math.round(y) + 30; r++) { const [a, b] = ends(wood, r); for (let c = a + 3; c < b - 2; c++) thin = Math.min(thin, wood.p[(r * w + c) * 4 + 3]); } said.at(-1).push(thin); } const top = p.points.neck; if (top) neck = [x + (t.flip ? p.at[0] - top[0] : top[0] - p.at[0]) * t.wide * Z, y + (top[1] - p.at[1]) * t.high * Z]; }
  if (!said) { const front = Float32Array.from(wood.p); wood.p.fill(0); for (const b of tree.boughs) put(wood, sized(b.from ? shorter(part('wood', b.piece), b.from, b.tip) : part('wood', b.piece), b.scale * Z, b.scale * Z, b.flip), ...at(...b.at), { turn: b.turn ?? 0 }); for (let i = 0; i < front.length; i += 4) for (let k = 0, m = 1 - front[i + 3]; k < 4; k++) wood.p[i + k] = front[i + k] + wood.p[i + k] * m; }
  // The crown's shade falls on whatever wood is under it. So wood and leaves are of one darkness where they meet, and no edge shows.
  const leaves = tree.leaves.map(l => ({ ...l, s: sized(part('oak', l.piece), l.scale * Z, l.scale * Z, l.flip) })), cover = new Picture(w, h); for (const l of leaves) put(cover, l.s, ...at(...l.at)); soft(cover, 16 * Z);
  for (let y = 0, i = 0; y < h; y++) for (let x = 0; x < w; x++, i += 4) { const c = Math.max(cover.p[i + 3], y > 46 * Z ? cover.p[i + 3 - 4 * w * 46 * Z] * .8 : 0), m = 1 - .66 * smooth(.06, .8, c); wood.p[i] *= m * mix(.86, 1, m); wood.p[i + 1] *= m; wood.p[i + 2] *= m; }
  return { wood: { q: wood, px: foot[0], py: foot[1] }, leaves, tree };
}
/** The whole wood of each tree as one picture, Z times as large as on a screen of 1920 x 1080: boughs, trunk and the crown's shade. The leaves stay parts, because they sway. */
function finished(Z, kinds, name) {
  const air = 8, up4 = v => Math.ceil(v / 4) * 4, one = {}, list = {}; for (const kind of kinds) { const { wood: { q, px, py } } = oak(kind, undefined, Z); let l = 1e9, t = 1e9, r = 0, b = 0; for (let y = 0; y < q.h; y++) for (let x = 0; x < q.w; x++) if (q.p[(y * q.w + x) * 4 + 3] > .004) { l = Math.min(l, x); r = Math.max(r, x + 1); t = Math.min(t, y); b = Math.max(b, y + 1); } const c = new Picture(r - l, b - t); for (let y = 0; y < c.h; y++) c.p.set(q.p.subarray(((y + t) * q.w + l) * 4, ((y + t) * q.w + r) * 4), y * c.w * 4); one[kind] = { c, px: px - l, py: py - t }; }
  const all = Object.values(one), sheet = new Picture(up4(all.reduce((s, o) => s + o.c.w + air, air)), up4(Math.max(...all.map(o => o.c.h)) + 2 * air)); let x = air; for (const kind in one) { const { c, px, py } = one[kind]; for (let y = 0; y < c.h; y++) sheet.p.set(c.p.subarray(y * c.w * 4, (y + 1) * c.w * 4), ((y + air) * sheet.w + x) * 4); list[kind] = { box: [x, air, x + c.w, air + c.h], pivot: [+(x + px).toFixed(1), +(air + py).toFixed(1)] }; x += c.w + air; }
  const file = join(base, 'art/meadow-cuts', name); writePng(file + '.png', sheet.bytes()); writeFileSync(file + '.json', JSON.stringify({ about: 'Made by tools/meadow-together.mjs wood. Never edit by hand. pivot: the foot of the tree. Leaves and their places: oak-trees.json; a leaf with back lies behind this wood, the others in front.', pixelsPerUnit: PER * Z, ...list }, null, 1) + '\n'); say(file + '.png', sheet.w, 'x', sheet.h, (sheet.w * sheet.h * 16 / 3 / 1048576).toFixed(1) + ' MB as it is, ' + (sheet.w * sheet.h * 4 / 3 / 1048576).toFixed(1) + ' MB in BC7');
  const back = Picture.open(file + '.png'); for (const kind in list) { const { wood } = oak(kind), [l, t, r, b] = list[kind].box, [px, py] = list[kind].pivot, c = back.smaller(px - 960 * Z, py - 980 * Z, 1640, 1000, 1 / Z); let sum = 0, n = 0, worst = 0; for (let y = 0; y < 1000; y++) for (let x = 0; x < 1640; x++) { const X = px + (x - 960) * Z, Y = py + (y - 980) * Z; if (X < l || Y < t || X >= r || Y >= b) continue; const i = (y * 1640 + x) * 4; if (wood.q.p[i + 3] < .02 && c.p[i + 3] < .02) continue; let d = 0; for (let k = 0; k < 4; k++) d += Math.abs(wood.q.p[i + k] - c.p[i + k]) / 4; sum += d; n++; worst = Math.max(worst, d); } const ok = n > 1000 && sum / n < .02; say(ok ? 'ok ' : 'BAD', kind, 'at the size of the screen the file differs from the passed tree by', (sum / n).toFixed(4), 'on the mean over', n, 'pixels'); if (!ok) process.exitCode = 1; }
}
function plant(page, o, x, y, t, light, leafy = light, wind = 1) {
  const leaf = (l, i) => put(page, l.s, x + l.at[0] * PER, y - l.at[1] * PER, { turn: wind * l.sway * (Math.sin(TAU * (t * 2 + i * .137)) * .7 + Math.sin(TAU * (t * 5 + i * .31)) * .3), light: leafy });
  o.leaves.forEach((l, i) => l.back && leaf(l, i)); put(page, o.wood, x, y, { light }); o.leaves.forEach((l, i) => l.back || leaf(l, i));
}

// ---------------------------------------------------------------- The view: sky, clouds, three layers. x of a layer is that of the screen when the view stands at CAM.
const rgb = h => real(h), SKY = { day: [[0, '#4a93c6'], [150, '#67abcf'], [300, '#9bcad5'], [430, '#d0dfcd'], [590, '#ebecc4'], [860, '#f3eebd']], night: [[0, '#0f274a'], [150, '#153156'], [300, '#21466b'], [430, '#2d5f81'], [590, '#386d8c'], [860, '#3d7490']] };
const run = (list, y) => { for (let i = 1; i < list.length; i++) if (y < list[i][0] || i === list.length - 1) return mix3(rgb(list[i - 1][1]), rgb(list[i][1]), smooth(0, 1, (y - list[i - 1][0]) / (list[i][0] - list[i - 1][0]))); };
const AIR = { day: ['#9dbfc4', '#f3edbd'].map(rgb), night: ['#1d4461', '#4a7f97'].map(rgb) };
/** Fills everything below the lower edge of a layer with that edge, so that no foot of a hill is ever seen. */
function deep(q, from) { for (let y = from; y < q.h; y++) for (let x = 0; x < q.w; x++) { const i = ((from - 1) * q.w + x) * 4; q.p.copyWithin((y * q.w + x) * 4, i, i + 4); } return q; }
const LEFT = 180, STRIP = 1920 + 540; // Every layer begins LEFT pixels left of the screen.
function strip(top, high, edge, blur, list) { const q = new Picture(STRIP, high); for (const [sheet, name, x, y, sx, sy = sx, flip = false] of list) put(q, sized(part(sheet, name), sx, sy, flip), x + LEFT, y - top); if (edge) deep(q, edge - top); if (blur) soft(q, blur); return { q, top }; }
function view() {
  const v = {
    clouds: strip(20, 560, 0, 3, [['clouds', 'bank', 1190, 452, .92], ['clouds', 'broad', 90, 372, .86], ['clouds', 'high', 372, 268, 1.0], ['clouds', 'wisp', 880, 214, .8], ['clouds', 'curl', 1420, 262, .72], ['clouds', 'wisp', 1700, 120, .6, .6, true]]),
    far: strip(380, 420, 645, 4, [['hedges', 'broken2', 330, 540, .22, .2], ['hedges', 'hedge2', 1180, 584, .3, .2], ['hedges', 'round', 60, 470, .13], ['hedges', 'hedge1', 1640, 545, .3, .22], ['far', 'far2', 800, 645, 1.15, 1.55], ['far', 'far1', -330, 645, 1.15, 1.75], ['far', 'far3', 1760, 645, 1.15, 1.9]]),
    middle: strip(400, 460, 735, 2, [['hedges', 'hedge2', 1180, 686, .3, .3], ['hedges', 'broken1', 1420, 668, .34], ['hedges', 'forked', 1650, 650, .3], ['hedges', 'hedge1', 1840, 640, .36], ['hedges', 'round', 2060, 622, .32], ['middle', 'middle3', 850, 735, 1.05, 1.45], ['hedges', 'hedge2', 120, 580, .33, .3], ['hedges', 'round', 214, 577, .26], ['hedges', 'broken2', 490, 574, .30], ['hedges', 'wide', 596, 590, .24], ['hedges', 'hedge1', 716, 655, .26], ['middle', 'middle1', -640, 735, 1.05, 1.35]]),
    hedge: strip(500, 360, 772, 1, [['hedges', 'hedge2', 1000, 772, .62], ['hedges', 'broken2', 1500, 772, .72], ['hedges', 'round', 1935, 772, .62], ['hedges', 'hedge1', 2160, 772, .66], ['hedges', 'broken1', 640, 772, .52, .46], ['hedges', 'forked', 24, 772, .78], ['hedges', 'round', 190, 772, .6], ['hedges', 'hedge1', 330, 772, .84], ['hedges', 'wide', 455, 772, .66], ['hedges', 'forked', 1330, 772, .5], ['hedges', 'leaning', 1230, 772, .44], ['hedges', 'round', -165, 772, .56]])
  };
  const s = .17, one = part('middle', 'middle1'), m = one.points.mill; v.mill = { house: sized(part('mill', 'house'), s), sails: sized(part('mill', 'sails'), s), x: -640 + (m[0] - one.at[0]) * 1.05, y: 735 + (m[1] - one.at[1]) * 1.35 + 10, s }; const p = part('mill', 'house'); v.mill.hub = [(p.points.hub[0] - p.at[0]) * s, (p.points.hub[1] - p.at[1]) * s]; soft(v.mill.house.q, 1); soft(v.mill.sails.q, 1);
  seeded(2355); v.stars = Array.from({ length: 260 }, () => [r(0, W), 460 * r(0, 1) ** 1.3, r(.12, .7), r(.55, 1.2), r(0, 1)]); for (const k of ['clouds', 'far', 'middle', 'hedges', 'mill']) forget(k); return v;
}
const HOW = { // go: how much of the camera's way it moves. haze: how much air lies before it; foot: more of it towards its lower edge. day, night: what is left of its own colour.
  far: { go: .15, haze: .46, foot: .34, high: [430, 640], day: [.80, .84, .86], night: [.05, .15, .25] },
  middle: { go: .30, haze: .24, foot: .48, high: [560, 735], day: [.66, .82, .74], night: [.05, .18, .26] },
  hedge: { go: .55, haze: .14, foot: .46, high: [650, 775], day: [.72, .92, 1.0], night: [.09, .24, .36] }
};
function airs(night, cam) { // The opening of light lies in the valley and belongs to it.
  const cx = 905 - .22 * (cam - CAM), D = AIR.day, N = AIR.night, col = [mix3(D[0], N[0], night), mix3(D[1], N[1], night)]; return (x, y, to) => { const o = bell(x - cx, y - 650, 560, 250); for (let k = 0; k < 3; k++) to[k] = mix(col[0][k], col[1][k], o); };
}
/** The three trees side by side, 0.62 of game size, at both ends of their sway and still. */
function oaks(to) {
  const page = new Picture(W, H), one = [1, 1, 1], t = +(two ?? .1); for (let i = 0; i < page.p.length; i += 4) { const y = Math.floor(i / 4 / W); page.p.set([...mix3(rgb('#67abcf'), rgb('#ebecc4'), y / H), 1], i); if (y > 960) page.p.set([...rgb('#2a3a22'), 1], i); }
  const k = .62, small = new Picture(1640, 1000); for (const [kind, x] of [['low', 300], ['middle', 860], ['high', 1500]]) { small.p.fill(0); plant(small, oak(kind), 960, 980, t, (x, y, m) => { m[0] = .95; m[1] = .95; m[2] = .88; }); put(page, { q: small.smaller(0, 0, Math.round(1640 * k), Math.round(1000 * k), k), px: 960 * k, py: 980 * k }, x, 966); } void one; writePng(to, page.bytes());
}
function drawView(page, v, night, cam, t) {
  const p = page.p, air = airs(night, cam), c = [0, 0, 0], cx = 905 - .22 * (cam - CAM);
  for (let y = 0; y < 860; y++) { const s = mix3(run(SKY.day, y), run(SKY.night, y), night); for (let x = 0; x < W; x++) { const i = (y * W + x) * 4, o = bell(x - cx, y - 600, 700, 330), edge = 1 - mix(.13, .20, night) * (1 - o); for (let k = 0; k < 3; k++) p[i + k] = s[k] * edge; p[i + 3] = 1; } }
  if (night > .35) for (const [x, y, much, wide, ph] of v.stars) { const m = much * smooth(.35, .95, night) * smooth(470, 200, y) * (.8 + .2 * Math.sin(TAU * (3 * t + ph))); for (let b = -2; b <= 2; b++) for (let a = -2; a <= 2; a++) { const X = Math.floor(x) + a, Y = Math.floor(y) + b; if (X < 0 || Y < 0 || X >= W) continue; const g = m * bell(a - x % 1, b - y % 1, wide); for (let k = 0; k < 3; k++) p[(Y * W + X) * 4 + k] += g * [.8, .9, 1][k]; } }
  const over = (layer, go, colour, drift = 0) => { const { q, top } = layer, shift = LEFT + (cam - CAM) * go + drift, i0 = Math.floor(shift), f = shift - i0, S = q.p; for (let y = Math.max(0, top); y < Math.min(860, top + q.h); y++) for (let x = 0; x < W; x++) { const a = ((y - top) * q.w + clamp(x + i0, 0, q.w - 2)) * 4, A = S[a + 3] * (1 - f) + S[a + 7] * f; if (A < .003) continue; c[0] = (S[a] * (1 - f) + S[a + 4] * f) / A; c[1] = (S[a + 1] * (1 - f) + S[a + 5] * f) / A; c[2] = (S[a + 2] * (1 - f) + S[a + 6] * f) / A; const B = colour(c, x, y, A), i = (y * W + x) * 4; for (let k = 0; k < 3; k++) p[i + k] = c[k] * B + p[i + k] * (1 - B); } };
  const pale = rgb('#3a6484'); over(v.clouds, .05, (c, x, y, A) => { const i = (y * W + x) * 4; for (let k = 0; k < 3; k++) c[k] = mix(mix(c[k] * .97, p[i + k], .16), mix(p[i + k], pale[k] * (.55 + .5 * c[1]), .5), night); return A * mix(.94, .6, night); }, 26 * Math.sin(TAU * t));
  const q = [0, 0, 0], layer = (name, more) => { const h = HOW[name], tint = mix3(h.day, h.night, night); return (c, x, y, A) => { air(x, y, q); const m = clamp(h.haze + h.foot * smooth(h.high[0], h.high[1], y) + (more ?? 0)); for (let k = 0; k < 3; k++) c[k] = mix(c[k] * tint[k], q[k], m); return A; }; };
  over(v.far, HOW.far.go, layer('far'));
  // One sweep of sun over the middle hill, across all its joins.
  const lit = layer('middle'), sweep = (1 - night) * .16; over(v.middle, HOW.middle.go, (c, x, y, A) => { lit(c, x, y, A); const s = 1 + sweep * bell(x + .3 * (cam - CAM) - 560, y - 640, 420, 70) - sweep * .5; for (let k = 0; k < 3; k++) c[k] *= s; return A; });
  { const m = v.mill, x = m.x - HOW.middle.go * (cam - CAM), page2 = v.millPage ??= new Picture(190, 210); page2.p.fill(0); const ox = Math.floor(x) - 95, oy = Math.floor(m.y) - 170; put(page2, m.house, x - ox, m.y - oy); put(page2, m.sails, x - ox + m.hub[0], m.y - oy + m.hub[1], { turn: -18 + 90 * t }); const h = layer('middle', -.06);
    for (let y = 0; y < 210; y++) for (let X = 0; X < 190; X++) { const o = (y * 190 + X) * 4, A = page2.p[o + 3], sx = X + ox, sy = y + oy; if (A < .003 || sx < 0 || sx >= W || sy < 0) continue; for (let k = 0; k < 3; k++) c[k] = page2.p[o + k] / A; h(c, sx, sy, A); const i = (sy * W + sx) * 4, B = A * smooth(m.y + 6, m.y - 14, sy); for (let k = 0; k < 3; k++) p[i + k] = c[k] * B + p[i + k] * (1 - B); } }
  over(v.hedge, HOW.hedge.go, layer('hedge'));
}

// ---------------------------------------------------------------- The ground: its edge and grass from code, its filling painted.
const blade = (x, y, w, h, lean, f) => P(`M${n(x - w)} ${n(y)}q${n(.18 * lean)} ${n(-.68 * h)} ${n(w + lean)} ${n(-h)}Q${n(x + .54 * lean + w)} ${n(y - .63 * h)} ${n(x + w)} ${n(y)}Z`, f), pick = a => a[Math.floor(r(0, a.length))], place = (x, y, s, turn = 0) => s && G(s, `translate(${n(x)} ${n(y)}) rotate(${n(turn)})`), uneven = (x, s) => .62 + Math.sin(x / s) * .21 + Math.sin(x / 17) * .11 + Math.sin(x / 8) * .06;
export const TOP = 560, LIMIT = .3 * PER; // Rows of the ground layers begin at TOP.
/** Whether what reaches from one place to another at x stays on its own side of every step. */
const own = (x, from, to) => STEPS.every(e => x >= e ? x + from > e : x + to < e);
function turf() {
  seeded(8623); let dark = '', green = '', tips = '', under = '', grass = ''; const calm = x => Math.abs(x - PLACE.stall) < 118 || [PLACE.gulp, PLACE.player, PLACE.lamp].some(c => Math.abs(c - x) < 44), edge = LINE.map(([x, y], i) => (i && LINE[i - 1][0] !== x ? 'L' : 'M') + x + ' ' + y).join('');
  for (let x = 0; x < WIDE; x += r(70, 150)) { const w = r(44, 170), h = r(14, 34); if (!slope(x + w / 2) && surface(x) === surface(x + w)) under += place(x, surface(x) + 8, P(`M0 0H${n(w)}Q${n(w * .86)} ${n(.67 * h)} ${n(.71 * w)} ${n(h * .62)}Q${n(.53 * w)} ${n(h * 1.4)} ${n(.25 * w)} ${n(h)}Q0 ${n(.78 * h)} 0 0Z`, '#141920')); }
  for (let x = 0; x < WIDE; x += r(10, 21)) { const t = uneven(x, 31), drop = 7 + (20 * t + 9 * Math.sin(x / 19)) * (calm(x) ? .45 : 1); let a1 = '', a2 = '', a3 = ''; for (let i = 0; i < 11; i++) { const a = r(-11, 11), b = a * .82 + r(-7, 4), h = drop * r(.58, 1.18); const hang = (y, w, h, f) => own(x, a - w + Math.min(0, b), a + w + Math.max(0, b)) ? blade(a, y, w, h, b, f) : ''; a1 += hang(2, r(5, 11), -h - 6, '#112024'); a2 += hang(1, r(3, 7), -h, pick(['#395328', '#38562e', '#29422a', '#4a652b'])); a3 += hang(2, r(2, 6), -h * r(.21, .75), pick(['#65872d', '#85a33f', '#58772e'])); } dark += place(x, surface(x), a1, slope(x)); green += place(x, surface(x), a2, slope(x)); tips += place(x, surface(x), a3, slope(x)); }
  for (let x = 40; x < WIDE; x += r(70, 210)) for (let j = 0; j < 3; j++) { const long = r(16, 46), lean = r(-10, 18); let s = ''; for (let i = 1; i < 8; i++) { const q = i / 8; s += place(lean * q * q, long * q, E(i % 2 ? 3 : -3, 0, 2.2 + 1.6 * (1 - q), 4.2 * (1 - .4 * q), pick(['#2c4a2a', '#3a592d', '#23462d']), out(.9)), (i % 2 ? -1 : 1) * r(30, 62)); } if (own(x, j * 9 - 26, j * 9 + 34)) dark += place(x + j * 9, surface(x) + 10, s, 0); }
  for (let x = 0; x < WIDE; x += r(1.7, 5)) { const h = uneven(x, 16) * (calm(x) ? .3 : 1) * r(6, 17); const w = r(1.2, 3.8), lean = h * r(-.63, .86); if (own(x, Math.min(0, lean) - w, Math.max(0, lean) + w)) grass += place(x, surface(x), blade(0, 3, w, h + 2, lean, '#18261c'), slope(x)); }
  for (let x = 0; x < WIDE; x += r(1.7, 5)) { const h = uneven(x, 16) * (calm(x) ? .28 : 1) * r(5, 15); const w = r(1, 3.4), lean = h * r(-.64, .94), f = pick(['#a2bc50', '#759a34', '#619238']); if (own(x, Math.min(0, lean) - w, Math.max(0, lean) + w)) grass += place(x, surface(x), blade(0, 3, w, h + 2, lean, f), slope(x)); }
  // At a step: short blades close up to the edge on both sides, one tuft curls over the shoulder, and the face down has an uneven line of ink.
  let curl = '', face = ''; for (const e of STEPS) { const y = surface(e), low = surface(e - 1), hang = (x, Y, w, h, lean) => { dark += blade(x, Y + 2, w + 2, -h - 5, lean, '#112024'); green += blade(x, Y + 1, w, -h, lean, pick(['#395328', '#38562e', '#29422a'])); tips += blade(x, Y + 2, w * .7, -h * r(.35, .7), lean, pick(['#65872d', '#85a33f', '#58772e'])); };
    for (const [d, h] of [[6, 12], [11, 19], [16, 15], [22, 24], [28, 18], [34, 22]]) hang(e + d, y, 3.6, h * r(.85, 1.15), r(-.5, 4)); for (const [d, h] of [[7, 13], [12, 20], [18, 15], [24, 23], [31, 18]]) hang(e - d, low, 3.6, h * r(.85, 1.15), r(-4, .5));
    let right = '', at = y - 1; for (; at < low + 2; at += r(5, 11)) right = `L${n(e + 1.9 + r(-.5, .9))} ${n(at)}` + right; face += P(`M${e - .6} ${y - 1}L${e - .4} ${low + 2}` + right + 'Z', '#0b131c');
    const over = (d, long, out1, w, f) => P(`M${n(e + d)} ${y - 3}Q${n(e - out1 * .8)} ${y - 4} ${n(e - out1)} ${n(y + long)}Q${n(e - out1 * .2)} ${n(y + long * .45)} ${n(e + d + w)} ${y + 3}Z`, f); curl += over(9, 15, 6, 5, '#112024') + over(15, 21, 1.5, 6, '#112024') + over(9, 11, 4.6, 3, '#4a652b') + over(14, 16, .5, 3, '#38562e') + over(8, 7, 3.6, 1, '#85a33f'); }
  // The two lines players read the ground by: dark outside, light inside.
  const inner = 'M0 677H429L583 831H732M742 754H1733M1743 677H2277L2354 754H2560', row = s => ({ q: drawn(s, WIDE, H - TOP, { y: -TOP }), px: 0, py: 0 });
  const lip = row(under + dark + green + tips + L(edge, '#0b131c', 3.4) + L(inner, '#d5e78b', 2.1) + face + curl), top = row(grass);
  return { lip, top };
}
const STONES = [[13, 12, 3, 1], [12, 13, 6, 1], [25, 11, 3, 1], [24, 12, 6, 1], [1, 11, 2, 1], [0, 12, 4, 1], [18, 13, 3, 1]]; // Field stone lies in whole Blocks: column, row, how many, how deep.
const BURIED = [['root2', 96, 24], ['root1', 236, 22], ['root3', 372, 22], ['root4', 640, 22], ['root3', 800, 22], ['root2', 986, 22], ['root1', 1204, 22, 1], ['root4', 1396, 22, 1], ['root3', 1610, 22], ['root4', 1812, 24], ['root2', 1985, 22, 1], ['root1', 2150, 24], ['root2', 2440, 22],
  ['stone2', 345, 128], ['stone1', 318, 66], ['stone3', 520, 74], ['stone4', 805, 112], ['stone1', 903, 88, 1], ['stone3', 866, 124], ['stone2', 1340, 78], ['stone1', 1470, 60], ['stone4', 1700, 118], ['stone3', 1880, 70, 1], ['stone2', 2235, 74], ['stone4', 2310, 88], ['crumb1', 700, 60], ['crumb2', 1150, 66], ['crumb3', 1104, 58], ['crumb1', 1560, 92], ['crumb3', 1960, 58], ['crumb2', 60, 62], ['boot', 1268, 116]];
/** Earth and field stone with everything that lies in them, darkened with depth. Not lit yet. */
function soil() {
  const q = new Picture(WIDE, H - TOP), tile = name => { const t = Picture.open(join(base, 'art/meadow-cuts', name + '-cuts.png')), f = t.w / 16 / PER, c = [0, 0, 0, 0], pad = new Picture(t.w + 2, t.h + 2); for (let y = 0; y < pad.h; y++) for (let x = 0; x < pad.w; x++) { const o = ((y + t.h - 1) % t.h * t.w + (x + t.w - 1) % t.w) * 4; pad.p.set(t.p.subarray(o, o + 4), (y * pad.w + x) * 4); } return (x, y) => { pad.at(x * f % t.w + 1, y * f % t.h + 1, c); return c; }; }, dirt = tile('earth'), rock = tile('stone');
  const cell = (x, y) => STONES.some(([a, b, w, h]) => x >= a * PER && x < (a + w) * PER && y >= b * PER - 95 && y < (b + h) * PER - 95), wob = (x, y) => 1.5 * Math.sin(x / 9 + Math.sin(y / 13)) + 1.1 * Math.sin(y / 5 + x / 21);
  // How far every place is from the open air.
  const D = new Float32Array(WIDE * q.h); for (let y = 0; y < q.h; y++) for (let x = 0; x < WIDE; x++) D[y * WIDE + x] = y + TOP >= surface(x) ? 1e6 : 0; const w = WIDE, near = (i, j, c) => { if (D[j] + c < D[i]) D[i] = D[j] + c; };
  for (let y = 0; y < q.h; y++) for (let x = 0; x < w; x++) { const i = y * w + x; if (x) near(i, i - 1, 1); if (y) { near(i, i - w, 1); if (x) near(i, i - w - 1, 1.414); if (x < w - 1) near(i, i - w + 1, 1.414); } } for (let y = q.h - 1; y >= 0; y--) for (let x = w - 1; x >= 0; x--) { const i = y * w + x; if (x < w - 1) near(i, i + 1, 1); if (y < q.h - 1) { near(i, i + w, 1); if (x) near(i, i + w - 1, 1.414); if (x < w - 1) near(i, i + w + 1, 1.414); } }
  for (let y = 0; y < q.h; y++) for (let x = 0; x < WIDE; x++) { if (!D[y * w + x]) continue; const Y = y + TOP, i = (y * w + x) * 4, a = x + wob(x, Y), b = Y + wob(Y, x), s = cell(a, b), c = s ? rock(x, Y) : dirt(x, Y), ink = .8 + 1.5 * Math.max(0, Math.sin(x / 23 + Y / 31) + .6 * Math.sin(x / 7.3 - Y / 9.1)), thick = ink > .95 ? ink : 0, rim = thick && (s !== cell(a + thick, b) || s !== cell(a, b + thick)) ? .3 : s ? 1 - .34 * [3, 6, 9].reduce((m, k) => m + (cell(a, b - k) && cell(a - k, b) && cell(a + k, b) && cell(a, b + k) ? 0 : 1 / 3), 0) : 1; /* A thin crevice, broken here and there; the stone goes darker towards it, for it lies in the earth and not on it. */ for (let k = 0; k < 3; k++) q.p[i + k] = c[k] * rim; q.p[i + 3] = 1; }
  for (const [name, x, deep, flip] of BURIED) { const s = name.startsWith('crumb') ? .075 : name.startsWith('root') ? .17 : .12, z = sized(part('buried', name), s, s, !!flip, t => { for (let i = 0; i < t.p.length; i += 4) { const y = .2126 * t.p[i] + .7152 * t.p[i + 1] + .0722 * t.p[i + 2]; for (let k = 0; k < 3; k++) t.p[i + k] = mix(t.p[i + k], y, .32) * .62; } }); put(q, z, x, surface(x) + deep - TOP, { much: name === 'boot' ? .85 : .95, turn: name === 'boot' ? -7 : 0 }); } forget('buried');
  const ink = rgb('#1a1412'), smoothTop = x => { let s = 0; for (let k = -40; k <= 40; k++) s += surface(clamp(x + k * 5, 0, WIDE - 1)) * (1 + Math.cos(k / 40 * Math.PI)); return s / 80; };
  for (let x = 0; x < WIDE; x++) { const top = smoothTop(x); for (let y = 0; y < q.h; y++) { const d = D[y * w + x], i = (y * w + x) * 4; if (!d) { q.p.fill(0, i, i + 4); continue; } const hole = Math.max(0, 1 - d / 62), Y = y + TOP, sink = clamp((Y - top - 30) / 290), shade = sink * sink * (3 - 2 * sink), step = STEPS.find(e => x >= e && x < e + 16), cast = step && Y > surface(step) && Y < surface(step - 1) + 10 ? 1 - .5 * smooth(8 + 3 * Math.sin(Y / 11), 0, x - step - 2) * smooth(10, -26, Y - surface(step - 1)) : 1, m = (.95 - .56 * hole) * cast; for (let k = 0; k < 3; k++) q.p[i + k] = mix(q.p[i + k] * m, ink[k], .05 + .95 * shade); } }
  return { q, px: 0, py: 0 };
}

// ---------------------------------------------------------------- What grows. low: at the walking line, never higher than 0.3 of a Block. behind: hazel and high grass, a step back, dark and quiet.
const HEADS = ['white', 'whiteTurned', 'blue', 'blueTurned', 'yellow', 'yellowTurned'], LOW = [[212, 0], [226, 3], [243, 1], [640, 2], [655, 4], [668, 0], [684, 5], [700, 3], [1010, 2], [1024, 1], [1236, 0], [1250, 3], [1664, 4], [1678, 0], [1693, 2], [2070, 1], [2086, 2], [2104, 5], [2392, 0], [2407, 3], [2496, 4]];
const BUSHES = [[330, 1, .35], [396, 3, .30], [2140, 4, .35], [2226, 2, .29], [1700, 3, .27], [2510, 1, .33], [28, 2, .30]], SHIFT = { 1: [0, 7], 2: [7, 14], 3: [0, 5], 4: [4, 9] };
const HIGH = [[262, 'seedTall', .24], [277, 'bladeTall', .23], [291, 'seedShort', .21], [306, 'bladeWide', .22, 1], [362, 'seedBent', .22], [383, 'bladeLow', .22], [418, 'bladeTall', .16, 1], [610, 'bladeWide', .14], [626, 'seedShort', .13], [722, 'seedBent', .12, 1], [1716, 'bladeTall', .15], [1728, 'seedShort', .15, 1], [1790, 'bladeLow', .20, 1], [2060, 'seedTall', .19], [2078, 'bladeWide', .19], [2098, 'seedBent', .2, 1], [2118, 'bladeTall', .22], [2182, 'seedShort', .22], [2200, 'bladeLow', .22], [2262, 'bladeTall', .18, 1], [2470, 'seedTall', .2], [2484, 'bladeWide', .2], [2536, 'seedBent', .22], [70, 'seedTall', .22], [84, 'bladeWide', .2], [6, 'bladeTall', .24]];
function growth() {
  const back = (L0, much) => t => { for (let i = 0; i < t.p.length; i += 4) { const A = t.p[i + 3]; if (!A) continue; const y = (.2126 * t.p[i] + .7152 * t.p[i + 1] + .0722 * t.p[i + 2]); [.86, 1, .92].forEach((c, k) => { t.p[i + k] = mix(t.p[i + k], y * c, L0) * much; }); } };
  const low = LOW.map(([x, i]) => { const p = part('flowers', HEADS[i]), s = Math.min(.082, (LIMIT - 1.5) / p.at[1]); return { x, s: sized(p, s, s, x % 2 > 0), i }; }), high = HIGH.map(([x, name, s, flip]) => ({ x, s: sized(part('flowers', name), s, s, !!flip, back(.45, .46)) }));
  const bushes = BUSHES.map(([x, kind, k]) => { const [dx, dy] = SHIFT[kind], f = k / (kind === 2 ? .3 : .35); return { x, stems: sized(part('hazel', 'stems' + kind), k), crown: sized(part('hazel', 'crown' + kind), k), dx: dx * f, dy: dy * f }; }); forget('flowers'); forget('hazel'); return { low, high, bushes };
}

// ---------------------------------------------------------------- Who is there
/** Crumb's stall. NOT a painting: a stand-in from code, in the way of the trial's figures, until one is painted. 3 Blocks wide. */
function stall() {
  const ink = '#0b111b', e = (d, f, w = 2.2) => P(d, f, out(w)), wood = '#5b4636', dark = '#3b2f2b', cloth = ['#c9bfa4', '#47706d']; let back = e('M-104 0V-150H-94V0ZM94 0V-150H104V0Z', dark) + P('M-94 -146H94V-46H-94Z', '#5f6f68') + P('M-94 -146H94V-118Q0 -104 -94 -118Z', '#36474a') + L('M-47 -112V-48M0 -108V-48M47 -112V-48', '#4d5d58', 1.5) + e('M-94 -98H-34V-93H-94ZM40 -98H94V-93H40Z', wood, 1.6);
  for (const [x, w] of [[-84, 13], [-66, 15], [-48, 12], [52, 14], [72, 15]]) back += e(`M${x - w / 2} -98Q${x - w / 2 - 1} ${-98 - w * .72} ${x} ${-98 - w * .74}Q${x + w / 2 + 1} ${-98 - w * .72} ${x + w / 2} -98Z`, '#a08055', 1.5);
  let front = e('M-112 -48L-108 -56H108L112 -48Z', '#7b6248') + e('M-106 -48H106V-2H-106Z', wood) + P('M-104 -47H104V-34Q0 -26 -104 -34Z', '#2f2726') + L('M-36 -30L-37 -4M34 -31L35 -4', '#2f2726', 2) + P('M-104 -8H104V-3H-104Z', '#382c29');
  let roof = ''; for (let i = 0; i < 7; i++) { const a = -124 + i * 248 / 7, b = a + 248 / 7, u = a * .84, v = b * .84; roof += e(`M${n(u)} -183L${n(v)} -183L${n(b)} -150Q${n((a + b) / 2)} -132 ${n(a)} -150Z`, cloth[i % 2], 1.9); } roof += P('M-104 -182H104L112 -170Q0 -162 -112 -170Z', '#e4dcc4').replace('/>', ' fill-opacity="0.35"/>') + P('M-122 -152Q0 -146 122 -152L123 -149Q0 -138 -123 -149Z', '#22302f').replace('/>', ' fill-opacity="0.5"/>') + e('M-108 -188H108V-181H-108Z', wood, 2);
  const row = s => ({ q: drawn(s, 280, 210, { x: 140, y: 200 }), px: 140, py: 200 }); void ink; return { back: row(back), front: row(front), roof: row(roof) };
}
function crew() {
  const g = f => sized(part('gulp', f), 103 / 920, 72 / 313), jelly = g('jelly'); { const { q } = jelly; for (let i = 0; i < q.p.length; i += 4) { const G1 = q.p[i + 1], m = .36 + .64 * smooth(.65, .32, G1); for (let k = 0; k < 4; k++) q.p[i + k] *= m; } }
  const gate = part('gulp', 'gate'), eye = (f, w, h) => { const p = part('gulp', f); return sized(p, w / p.w, h / p.h); }, k = 103 / 996, crumb = { body: sized(part('crumb', 'body'), k), arm: sized(part('crumb', 'arm'), .053 * 103 / 103), bun: sized(part('crumb', 'bun'), 23 / 372) };
  const all = { jelly, gate: sized(gate, .90 * PER / gate.w, 1.015 * PER / gate.h), eyes: [[eye('eyeA', 5.5, 8), 33, -30], [eye('eyeB', 5, 7), 39, -23]], crumb, stall: stall() }; forget('gulp'); forget('crumb');
  for (const name of ['frame', 'flame']) { const f = figures.find(q => q.name === name); all[name] = { q: drawn(f.ink, 480, 432, { x: 240, y: 36, scale: 3 }).smaller(0, 0, 160, 144, 1 / 3), px: 80, py: 12 + f.h }; } return all;
}
/** Wick, standing: a drawing for each picture of the film. */
function player() {
  const need = createRequire(import.meta.url), folder = process.env.MASKS ? resolve(process.env.MASKS) : join(base, 'art'); if (!existsSync(join(folder, 'mask-motion.js'))) throw new Error('art/mask-motion.js is not merged yet. Set MASKS to a folder that has it (branch art/masks-parts)');
  const Mask = need(join(folder, 'mask-art.js')), { MaskPuppet } = need(join(folder, 'mask-motion.js')), p = new MaskPuppet('wick', { seed: 3 }), poses = [], before = [], near = (a, b, m) => typeof a === 'number' && typeof b === 'number' ? mix(a, b, m) : a && b && typeof a === 'object' ? Array.isArray(a) ? a.map((v, k) => near(v, b[k], m)) : Object.fromEntries(Object.keys(a).map(k => [k, near(a[k], b[k], m)])) : m < .5 ? a : b;
  // Round and round: the last 10 pictures go over into the 10 that led up to the first one. A spark lives for 15 pictures, so none leaves in the last 15: then none is in the air where the film begins again.
  p.flames = 5; p.play('idle'); for (let i = -60; i < MANY; i++) { if (i >= MANY - 15 || i >= -15 && i < 0) p.nextSpark = Math.max(p.nextSpark, 2 / RATE); const q = structuredClone(p.update(1 / RATE, 0, 0)); if (i >= 0) poses.push(q); else before.push(q); }
  for (let i = 1; i <= 10; i++) { const { loose, ...q } = poses[MANY - i], { loose: _, ...to } = before.at(-i); poses[MANY - i] = { ...near(q, to, smooth(0, 1, (11 - i) / 11)), loose }; }
  const size = PER * .8 / 100; return i => { const q = poses[i % MANY]; return { q: drawn(Mask.player({ who: 'wick', pose: q, h: q.h, flow: q.flow, own: q.own, loose: q.loose, eyes: q.eyes, glow: 0 }), 200, 200, { x: 100, y: 170, scale: size }), px: 100, py: 170 }; };
}

// ---------------------------------------------------------------- Light (sandbox/look.md, "How bright a picture is shown"; the Meadow's daylight from lands-look.md)
const SUN = [.86, .86, .80], DIM = [.27, .37, .50], BULB = [1.21, .97, .73], NONE = [.096, .102, .102], LAMPS = [[PLACE.lamp, 699, 480], [PLACE.stall - 62, 640, 400]];
/** What falls on every second pixel of the screen. */
export function lighting(night, cam, into) {
  const day = mix3(SUN, DIM, night), w = W / 2, field = (c, m, k) => mix(NONE[k], 1.25 * c[k], m * m); into ??= new Float32Array(w * H / 2 * 3);
  for (let y = 0; y < H / 2; y++) for (let x = 0; x < w; x++) { const X = x * 2 + 1 + cam, Y = y * 2 + 1; let l = 0; for (const [a, b, far] of LAMPS) l = Math.max(l, 1 - Math.hypot(X - a, Y - b) / far); l = clamp(l * mix(.75, 1, night)); const d = (.95 - .16 * (1 - bell(X - PLACE.player, 0, 520)) + .05 * Math.cos((X - Y * .76) / 107)) * mix(1, .8, night), dg = field(day, d, 1) ** 4, lg = field(BULB, l, 1) ** 4, s = lg / (dg + lg), i = (y * w + x) * 3; for (let k = 0; k < 3; k++) into[i + k] = mix(field(day, d, k), field(BULB, l, k), s); }
  return into;
}

// ---------------------------------------------------------------- One picture
let all; const ready = () => all ??= { view: view(), oaks: { high: oak('high'), middle: oak('middle'), low: oak('low') }, grow: growth(), soil: soil(), turf: turf(), crew: (forget('wood'), forget('oak'), crew()), player: player(), page: new Picture(W, H) };
/** night: 0 to 1. cam: the World's pixel at the left end. t: 0 to 1, once through the film. */
export function shoot(night, cam, t, i = 0) {
  const a = ready(), page = a.page, grid = a.grid = lighting(night, cam, a.grid), X = x => x - cam; page.p.fill(0); drawView(page, a.view, night, cam, t);
  const light = (x, y, to) => { const o = ((y >> 1) * W / 2 + (x >> 1)) * 3; to[0] = grid[o]; to[1] = grid[o + 1]; to[2] = grid[o + 2]; }, wind = (x, lag = 0) => Math.sin(TAU * (t * 3 - x / 900 + lag)) * .65 + Math.sin(TAU * (t * 7 - x / 340 + lag)) * .22 + .25, seen = (x, w = 260) => X(x) > -w && X(x) < W + w;
  // Away from a lamp green goes cool and quiet at night, as in the approved trial (tools/meadow-style.mjs). The formula alone leaves it too bright: a question for the Lead Programmer.
  const cool = (x, y) => night * smooth(100, 430, Math.min(...LAMPS.map(([a, b]) => Math.hypot(x + cam - a, y - b)))), green = m => (x, y, to) => { light(x, y, to); const c = cool(x, y); to[0] *= m * (1 - .58 * c); to[1] *= m * (1 - .28 * c); to[2] *= m * (1 - .04 * c); }, leafy = green(1);
  for (const [kind, x] of [['high', 150], ['middle', PLACE.oak], ['low', 2545]]) if (seen(x, 980)) plant(page, a.oaks[kind], X(x), surface(x) + 6, t, light, leafy);
  for (const b of a.grow.bushes) if (seen(b.x)) { const y = surface(b.x) + 5; put(page, b.stems, X(b.x), y, { light: green(.8) }); put(page, b.crown, X(b.x) + b.dx, y - b.dy, { turn: 1.6 * wind(b.x), light: green(.82) }); }
  for (const g of a.grow.high) if (seen(g.x)) put(page, g.s, X(g.x), surface(g.x) + 6, { bend: 11 * wind(g.x) * g.s.py / 100, light: leafy });
  for (const g of a.grow.low) if (seen(g.x)) put(page, g.s, X(g.x), surface(g.x) + 1, { bend: 2.6 * wind(g.x), light });
  put(page, a.soil, X(0), TOP, { light }); put(page, a.turf.lip, X(0), TOP, { light: foot(cam, leafy) });
  put(page, a.turf.top, X(0), TOP, { light: leafy, wave: (x, y) => { const h = surface(x + cam) - y; return h < 1 ? 0 : 3.2 * smooth(0, 20, h) * wind(x + cam); } });
  people(page, a, X, t, i, light, night); return page;
}
/** The turf is darker right under everybody's feet. */
const foot = (cam, light) => (x, y, to) => { light(x, y, to); const w = x + cam, d = y - surface(w), m = 1 - .4 * Math.max(bell(w - PLACE.gulp, d, 49, 7), bell(w - PLACE.player, d, 28, 7), bell(w - PLACE.lamp, d, 30, 7), Math.abs(w - PLACE.stall) < 108 ? bell(0, d, 1, 9) : 0); for (let k = 0; k < 3; k++) to[k] *= m * (1 - .3 * smooth(4, 25, d)); };
function people(page, a, X, t, i, light, night) {
  const c = a.crew, y = 752, breath = Math.sin(TAU * t * 4), own = () => {};
  put(page, c.stall.back, X(PLACE.stall), y, { light }); { const x = X(PLACE.stall) - 6, b = Math.sin(TAU * t * 2), k = c.crumb, face = -1; k.facing ??= Object.fromEntries(['body', 'arm', 'bun'].map(q => { const s = k[q], f = new Picture(s.q.w, s.q.h); for (let v = 0; v < f.h; v++) for (let u = 0; u < f.w; u++) for (let z = 0; z < 4; z++) f.p[(v * f.w + u) * 4 + z] = s.q.p[(v * f.w + f.w - 1 - u) * 4 + z]; return [q, { q: f, px: f.w - s.px, py: s.py }]; }));
    const up = y - 13, pin = [x + face * 13.74, up - 38.37 + b * .5]; put(page, k.facing.arm, ...pin, { light, turn: 2 * b }); put(page, k.facing.body, x, up + b * .5, { light }); put(page, c.stall.front, X(PLACE.stall), y, { light }); put(page, k.facing.bun, x + face * 40, y - 54, { light }); }
  put(page, c.stall.roof, X(PLACE.stall), y, { light });
  const g = X(PLACE.gulp), high = 1 + .025 * breath; put(page, c.jelly, g, y + 1, { light, size: high, wide: (1 - .02 * breath) / high }); put(page, c.gate, g - 5, y - 11 - 1.4 * breath, { light, turn: .8 * Math.sin(TAU * (t * 4 - .12)) }); for (const [e, dx, dy] of c.eyes) put(page, e, g + dx + 1.2 * Math.sin(TAU * t * 2), y + 4 + dy * high, { light });
  put(page, c.frame, X(PLACE.lamp), y, { light }); put(page, c.flame, X(PLACE.lamp), y, { size: 1, bend: 1.4 * Math.sin(TAU * t * 11) }); void own;
  put(page, a.player(i), X(PLACE.player), y + 1);
  const p = page.p, f = 1 + .05 * Math.sin(TAU * t * 13) + .04 * Math.sin(TAU * t * 21); for (const [x, Y, size, m] of [[PLACE.lamp, 698, 82, .14 * f], [PLACE.lamp, 698, 18, .5 * f], [PLACE.stall - 62, 652, 60, .10], [PLACE.player - 6, 672, 46, .34]]) { const m1 = m * mix(.22, 1, night), cx = X(x); for (let v = Math.floor(Y - 2 * size); v <= Y + 2 * size; v++) for (let u = Math.max(0, Math.floor(cx - 2 * size)); u <= Math.min(W - 1, cx + 2 * size); u++) { if (v < 0 || v >= H) continue; const o = (v * W + u) * 4, b = m1 * bell(u - cx, v - Y, size) * (.13 + .87 * smooth(.004, .05, p[o + 1])); for (let k = 0; k < 3; k++) p[o + k] += b * [1, .73, .25][k] * Math.max(0, 1 - p[o + k]); } }
}
/** Picture i of the film: from day to night and back while the view goes to the right and back. */
export const film = i => { const t = i / MANY, c = (1 - Math.cos(TAU * t)) / 2; return shoot(smooth(.12, .88, c), Math.round(SWING * smooth(0, 1, (1 - Math.cos(TAU * (t + .25))) / 2)), t, i); };

// ---------------------------------------------------------------- The film: drawn by two copies of this script, then packed
const EIGHT = Uint8Array.from({ length: 4097 }, (_, i) => Math.round(255 * fromLinear(i / 4096)));
/** A picture as films store it: brightness for every pixel, colour for every four (BT.709). */
function yuv(page) {
  const Y = W * H, b = Buffer.alloc(Y * 3 / 2), p = page.p, c = new Float32Array(Y * 2), q = v => EIGHT[v <= 0 ? 0 : v >= 1 ? 4096 : Math.round(v * 4096)]; for (let i = 0; i < Y; i++) { const R = q(p[i * 4]), V = q(p[i * 4 + 1]), B = q(p[i * 4 + 2]), l = .2126 * R + .7152 * V + .0722 * B, grain = ((i * 7 + Math.floor(i / W) * 13) % 16) / 16; b[i] = 16 + l * 219 / 255 + grain; c[i * 2] = (B - l) / 1.8556; c[i * 2 + 1] = (R - l) / 1.5748; }
  for (let y = 0; y < H / 2; y++) for (let x = 0; x < W / 2; x++) for (let k = 0; k < 2; k++) { const i = (y * 2 * W + x * 2) * 2 + k; b[Y + k * Y / 4 + y * W / 2 + x] = Math.round(128 + (c[i] + c[i + 2] + c[i + W * 2] + c[i + W * 2 + 2]) / 4 * 224 / 255); } return b;
}
async function make(file, folder) {
  const own = !folder, dir = folder ?? mkdtempSync(join(tmpdir(), 'lantern-meadow-')), low = 700; try {
    const free = () => freemem() / 1048576, part = (a, b) => new Promise((ok, no) => { const c = spawn(process.execPath, [fileURLToPath(import.meta.url), 'film-part', dir, a, b], { stdio: 'inherit' }), look = setInterval(() => { if (free() < low) { c.kill(); no(new Error(`Stopped: less than ${low} MB of memory are free`)); } }, 1000); c.on('exit', code => { clearInterval(look); code ? no(new Error('Part ' + a + ' failed')) : ok(); }); });
    const have = new Set(readdirSync(dir)), missing = Array.from({ length: MANY }, (_, i) => i).filter(i => !have.has(i + '.yuv')); say('free memory', Math.round(free()), 'MB; pictures to draw', missing.length); if (missing.length) { const a = missing[0], z = missing.at(-1) + 1, m = Math.ceil((a + z) / 2); if (free() > low + 1100 && z - a > 8) await Promise.all([part(a, m), part(m, z)]); else await part(a, z); }
    say(await pack(file, { wide: W, high: H, rate: RATE, many: MANY, read: i => readFileSync(join(dir, i + '.yuv')) }), (statSync(file).size / 1048576).toFixed(1) + ' MB');
  } finally { if (own) rmSync(dir, { recursive: true, force: true }); }
}

// ---------------------------------------------------------------- What can be measured without the game
const USED = { oak: .80, wood: 1.0, flowers: .24, hazel: .35, buried: .17, clouds: 1.0, far: 1.9, middle: 1.45, hedges: .84, mill: .17, gulp: .23, crumb: .104, earth: 1, stone: 1 }, FAR = ['clouds', 'far', 'middle', 'hedges', 'mill'];
function check(only) {
  let bad = 0; const fail = s => { bad++; say('WRONG:', s); }, a = ready();
  // 1. How high the plants at the walking line stand over it.
  let most = 0; for (const { q } of [a.turf.top, a.turf.lip]) for (let x = 0; x < WIDE; x++) { const e = STEPS.find(e => x < e && x > e - 10), line = surface(e ?? x); /* What curls over a shoulder is measured from the shoulder. */ for (let y = 0; y < q.h; y++) if (q.p[(y * WIDE + x) * 4 + 3] >= .1) { most = Math.max(most, line - y - TOP); break; } } const flower = Math.max(...a.grow.low.map(g => g.s.py - 1 - 2)); say(`grass stands ${(most / PER).toFixed(2)} of a Block over the line at most, flowers ${(flower / PER).toFixed(2)}`); if (Math.max(most, flower) > LIMIT) fail('something stands higher than 0.3');
  // 2. The trunks, and whether the cut ends of the wood stay under leaves at both ends of the sway.
  for (const kind in OAKS) { const said = []; oak(kind, said); for (const [piece, below, above, off, thin] of said) if (thin < .98) fail(`${kind}: one sees through the join under ${piece}, ${Math.round(thin * 100)}% solid`); else if (Math.abs(below - above) > 1 || Math.abs(off) > .6) fail(`${kind}: ${piece} does not meet the piece below: ${below} and ${above} wide, ${off.toFixed(1)} aside`);
    const o = oak(kind), f = part('wood', 'fork'), t = OAKS[kind].trunk; let x = 960, y = 980; for (const q of t.slice(0, -1)) { const p = part('wood', q.piece), k = p.points.neck; x += (q.shift ?? 0) * PER + (q.flip ? p.at[0] - k[0] : k[0] - p.at[0]) * q.wide; y += (k[1] - p.at[1]) * q.high; } const top = t.at(-1); x += (top.shift ?? 0) * PER; let least = 1;
    for (const way of [-1, 0, 1]) { const cover = new Picture(1640, 1000); for (const l of o.leaves) if (!l.back) put(cover, l.s, 960 + l.at[0] * PER, 980 - l.at[1] * PER, { turn: way * l.sway }); for (let u = 0; u < f.w; u++) { if (f.q.p[((f.t + 12) * f.q.w + f.l + u) * 4 + 3] < .3) continue; const X = Math.round(x + (u - f.at[0]) * top.wide), Y = Math.round(y + (12 - f.at[1]) * top.high); least = Math.min(least, cover.p[(Y * 1640 + X) * 4 + 3]); } } say(`oak ${kind}: trunk joins meet; the cut ends of the fork are covered by at least ${Math.round(least * 100)}%`); if (least < .9) fail(kind + ': a cut end of the fork shows'); }
  // 3. Beside a step nothing reaches further into the open than the one tuft over the shoulder may: 0.12 of a Block. No blade or vine is cut off flat there.
  for (const e of STEPS) { let far = 0, flat = 0; const high = surface(e), low = surface(e - 1); for (const { q } of [a.turf.lip, a.turf.top]) for (let Y = high - 20; Y < low - 26; Y++) for (let d = 1; d < 40; d++) if (q.p[((Y - TOP) * WIDE + e - d) * 4 + 3] > .1) far = Math.max(far, d);
    for (const [x, from] of [[e, low + 6], [e - 1, low + 6]]) for (let Y = from; Y < low + 60; Y++) { const A = d => a.turf.lip.q.p[((Y - TOP) * WIDE + x + d) * 4 + 3]; if (x === e ? A(-1) > .9 && A(0) < .1 : A(0) > .9 && A(1) < .1) flat++; } say(`step at ${e}: the turf reaches ${far} px over the shoulder, ${flat} rows cut off flat`); if (far > .12 * PER || flat > 4) fail(`the step at ${e} looks cut off`); }
  // 4. The far layers reach past both ends of the view, wherever the view of the film goes.
  for (const [name, go, drift] of [['clouds', .05, 26], ['far', .15, 0], ['middle', .30, 0], ['hedge', .55, 0]]) { const left = LEFT - CAM * go - drift, right = STRIP - (LEFT + (SWING - CAM) * go + drift + W + 1); say(`${name}: ${Math.floor(left)} px to spare on the left, ${Math.floor(right)} on the right`); if (left < 0 || right < 0) fail(name + ' does not reach the end of the view'); }
  // 5. The film goes round: the player's last picture leads into the first like any other into its next.
  { const step = (i, j) => { const A = a.player(i).q.p, B = a.player(j).q.p; let d = 0; for (let k = 0; k < A.length; k++) d += Math.abs(A[k] - B[k]); return d; }, usual = [20, 60, 100, 140, 180, 220].map(i => step(i, i + 1)), most = Math.max(...usual), last = step(MANY - 1, 0); say(`the player from the last picture to the first: ${(last / most).toFixed(2)} of the largest usual step`); if (last > 1.3 * most) fail('the player jumps where the film begins again'); }
  if (only === 'quick') { if (bad) process.exitCode = 1; return; }
  // 6. Colours of the finished pictures, over the film.
  const near = { all: [1e9], player: [1e9] }; for (let i = 0; i < MANY; i += 20) { const page = copy(film(i)), cam = Math.round(SWING * smooth(0, 1, (1 - Math.cos(TAU * (i / MANY + .25))) / 2)), c = colours(page); if (c.least < near.all[0]) near.all = [c.least, c.of, i]; const box = new Picture(130, 140); for (let y = 0; y < 140; y++) for (let x = 0; x < 130; x++) { const X = PLACE.player - cam - 65 + x; if (X < 0 || X >= W) continue; const o = ((622 + y) * W + X) * 4; for (let k = 0; k < 4; k++) box.p[(y * 130 + x) * 4 + k] = page.p[o + k]; } const w = colours(box); if (w.least < near.player[0]) near.player = [w.least, w.of, i]; }
  for (const k in near) { say(`${k}: nearest to a danger's colour ${near[k][0].toFixed(2)}, ${near[k][1]}, picture ${near[k][2]}`); if (near[k][0] < 8) fail(k + ' is too near'); }
  // 7. Memory, calculated: 4 bytes a pixel and a third more for the smaller copies.
  let cut = 0, need = 0; const mb = v => (v / 1048576).toFixed(1); for (const name in USED) { const dir = ['oak', 'gulp', 'crumb'].includes(name) ? 'meadow-repaint-1' : 'meadow-cuts', b = readFileSync(join(base, 'art', dir, name + '-cuts.png')), w = b.readUInt32BE(16), h = b.readUInt32BE(20), full = w * h * 16 / 3, s = name === 'earth' || name === 'stone' ? 1 : Math.min(1, USED[name] * (FAR.includes(name) ? 1 : 2)), less = full * s * s; cut += full; need += less; say(`${name.padEnd(8)} ${String(w).padStart(4)} x ${String(h).padEnd(4)} ${mb(full).padStart(5)} MB as cut, ${mb(less).padStart(5)} MB at the size the game needs (${Math.round(s * 100)}%)`); } say(`together ${mb(cut)} MB as cut, ${mb(need)} MB at the size the game needs; calculated, not measured`); if (bad) process.exitCode = 1;
}

// ---------------------------------------------------------------- What it is called with
const main = process.argv[1] && fileURLToPath(import.meta.url).toLowerCase() === resolve(process.argv[1]).toLowerCase(), [, , what, one, two] = process.argv;
if (main) {
  if (what === 'pictures') for (const [name, night] of [['day', 0], ['night', 1]]) { if (one && one !== name) continue; const file = join(two ?? join(base, 'pictures'), `meadow-together-${name}.png`); writePng(file, shoot(night, CAM, 0).bytes()); say(file); }
  else if (what === 'look') { const t = Date.now(); writePng(one, film(+two).bytes()); say(one, Date.now() - t + ' ms', Math.round(process.memoryUsage().rss / 1048576) + ' MB'); }
  else if (what === 'oaks') oaks(one ?? join(base, 'pictures/meadow-oaks.png'));
  else if (what === 'wood') { const Z = +(one ?? 1), swing = Object.keys(OAKS).filter(k => k.startsWith('swing')); finished(Z, Object.keys(OAKS).filter(k => !swing.includes(k)), 'oak-wood'); finished(Z, swing, 'oak-swing-wood'); }
  else if (what === 'check') check(one);
  else if (what === 'film-part') { const [a, b] = process.argv.slice(4).map(Number); for (let i = a; i < b; i++) writeFileSync(join(one, `${i}.yuv`), yuv(film(i))); say(a, b, Math.round(process.memoryUsage().rss / 1048576) + ' MB'); }
  else if (what === 'film') await make(join(base, 'pictures/meadow-together.mp4'), one);
  else say('pictures, oaks, wood, film, look or check');
}
