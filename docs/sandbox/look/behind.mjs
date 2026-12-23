// What lies behind the ground: the deep city where nobody closed the back wall, and the natural back wall.
import { join } from 'node:path';
import { B, W, H, N, clamp, mix, smooth, blend, hash, noise, hills, Sheet, lift, pen, place } from './brush.mjs';
import { readPng } from '../../design-system/tools/sheet.mjs';
import { C, PALE, UMBER, UMBER_DARK, around, dug, edge, grey, ground, kind, letter, paint, resources, say, shine, wash } from './cave.mjs';

export const open = new Float32Array(N), air = new Float32Array(N); // open: where the city shows. air: the natural back wall.
const solid = (x, y) => !!kind(x, y);
const openAt = (x, y) => letter(x, y) === 'w' || solid(x, y) && letter(x, y) !== 'q' && [-1, 0, 1].some(i => [-1, 0, 1].some(j => letter(x + i, y + j) === 'w'));

function city() {
  for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) {
    const bx = (x + 0.5) / B, by = (y + 0.5) / B; if (bx < 2 || bx > 15 || by < 2 || by > 10) continue;
    const px = bx + 0.26 * hills(bx * 0.9, by * 0.9, 40) - 0.5, py = by + 0.26 * hills(bx * 0.9 + 9, by * 0.9, 41) - 0.5, i = Math.floor(px), j = Math.floor(py), a = smooth(0, 1, px - i), b = smooth(0, 1, py - j), q = (m, n) => openAt(m, n) ? 1 : 0;
    open[y * W + x] = 'bBtR'.includes(letter(Math.floor(bx), Math.floor(by))) ? 0 : mix(mix(q(i, j), q(i + 1, j), a), mix(q(i, j + 1), q(i + 1, j + 1), a), b);
  }
  const HAZE = blend(C.far, C.mid, 0.35), see = open.map(v => smooth(0.47, 0.53, v)), far = new Sheet();
  for (let i = 0; i < N; i++) if (see[i] > 0) far.put(i, blend(C.mid, HAZE, smooth(3.5 * B, 9 * B, Math.floor(i / W))), 1);
  for (const [file, scale, x, y, clear] of [['far', 0.0125, 8.6, 5.2, 0.9], ['city', 0.0085, 7.2, 5.9, 1], ['mid', 0.0125, 9.4, 6.8, 0.75]]) {
    const picture = readPng(join(resources, 'Room', file + '.png')), w = Math.min(picture.width, Math.ceil(11 / scale)), h = Math.min(picture.height, Math.ceil(7.5 / scale));
    place(picture, { x: (picture.width - w) >> 1, y: (picture.height - h) >> 1, width: w, height: h, hingeX: w / 2, hingeY: h / 2 }, { x, y, scale }, (i, c, a) => { if (see[i] > 0) far.put(i, c, a * clear); });
  }
  for (let i = 0; i < N; i++) if (see[i] > 0) {
    const y = i / W / B, lip = smooth(0.5, 0.78, open[i]);
    for (let k = 0; k < 3; k++) shine.rgb[i * 3 + k] = mix(far.rgb[i * 3 + k], HAZE[k], 0.25 + 0.3 * smooth(6, 9, y)) * 0.5 * see[i] * (1 - ground[i]) * (0.25 + 0.75 * lip);
  }
}

const ROCK = grey(blend(C.mid, C.haze, 0.35), 0.72), ROCK_LIT = grey(blend(C.mid, C.far, 0.34), 0.72);
// Long soft folds, from the ceiling to the floor. x at a height, and which side of the line lies in front (1: right).
const FOLDS = [
  { x: y => 5.4 + 0.42 * y + 0.7 * Math.sin(y * 0.42) + 0.28 * noise(y * 0.5, 1, 11), front: -1, wide: 2.6 },
  { x: y => 14.7 - 0.05 * y + 0.85 * Math.sin(y * 0.36 + 1.2) + 0.3 * noise(y * 0.45, 2, 11), front: -1, wide: 3 },
  { x: y => 22.6 - 0.19 * y + 0.6 * Math.sin(y * 0.4 + 0.5) + 0.3 * noise(y * 0.5, 3, 11), front: 1, wide: 2.4 }
];
const ARCH = { x: 18.1, foot: 13.1, half: 1.75, tall: 2.5 };
/** How far a place is from the line of a lancet arch: below 0 inside it. */
function lancet(x, y) {
  const { x: cx, foot, half, tall } = ARCH, spring = foot - tall, u = Math.abs(x - cx);
  return y > spring ? u - half : Math.hypot(u + half, y - spring) - 2 * half;
}
/** One stone of old masonry: its number, and how far off the nearest joint is. */
function course(x, y) { const row = Math.floor(y / 0.52), u = x / 0.95 + 0.5 * (row & 1) + 0.25 * hash(row, 3, 14), n = Math.floor(u), v = y / 0.52 - row; return [hash(n, row, 15), Math.min(u - n, n + 1 - u) * 0.95, Math.min(v, 1 - v) * 0.52]; }

function wall() {
  for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) {
    const i = y * W + x; if (ground[i] >= 1) continue;
    const bx = (x + 0.5) / B, by = (y + 0.5) / B;
    let tone = 0.5 + 0.22 * noise(bx * 0.16, by * 0.2, 12) + 0.1 * hills(bx * 0.5, by * 0.2, 13), dark = 1;
    // The arch lies deepest: old masonry that the rock has closed over. The fold at the right covers half of it.
    const last = FOLDS[2], over = (bx - last.x(by)) * last.front, seen = smooth(0.1, -0.1, over), d = lancet(bx, by);
    if (seen > 0 && d < 2.4) {
      const near = seen * smooth(2.3, 0.4, d) * smooth(-0.1, 0.1, d - 0.42), [t, u, v] = course(bx + 0.05 * noise(bx * 2, by * 2, 16), by);
      tone += near * 0.18 * (t - 0.5); dark *= 1 - near * 0.3 * (1 - smooth(0.012, 0.05, Math.min(u, v)));
      const inside = seen * smooth(0.03, -0.03, d); dark *= 1 - inside * (0.34 - 0.12 * smooth(0, -1.4, d));
      if (d > -0.03 && d < 0.45) { // The stones of the arch itself.
        const along = by > ARCH.foot - ARCH.tall ? (by - ARCH.foot + ARCH.tall) / 0.5 : -Math.atan2(ARCH.foot - ARCH.tall - by, Math.abs(bx - ARCH.x) + ARCH.half) * 2 * ARCH.half / 0.5, q = Math.abs(along - Math.round(along)) * 0.5;
        const band = seen * smooth(0, 0.03, d) * smooth(0.45, 0.42, d); tone += band * (0.13 + 0.12 * (hash(Math.round(along), bx > ARCH.x ? 1 : 0, 17) - 0.5)); dark *= 1 - band * 0.36 * (1 - smooth(0.01, 0.035, q));
      }
      dark *= 1 - seen * 0.3 * Math.exp(-((d / 0.022) ** 2)) - seen * 0.2 * Math.exp(-(((d - 0.44) / 0.022) ** 2));
    }
    for (const f of FOLDS) {
      const s = (bx - f.x(by)) * f.front; // Above 0: on the fold in front. Below: behind it, in its shadow.
      if (s > 0) tone += 0.2 * smooth(0, 0.35, s) * smooth(f.wide, 0.3, s) - 0.05 * smooth(0.12, 0, s); else dark *= 1 - 0.3 * smooth(0.02, -0.05, s) * smooth(-f.wide * 0.55, 0, s) ** 1.6;
    }
    const colour = blend(ROCK, ROCK_LIT, clamp(tone)), grain = dark * (1 + 0.05 * hills(bx * 2.6, by * 0.9, 18));
    for (let k = 0; k < 3; k++) colour[k] *= grain;
    const cx = Math.floor(bx), cy = Math.floor(by);
    if (dug(cx, cy) || solid(cx, cy) && around.some(([p, q]) => dug(cx + p, cy + q))) {
      const v = by * 1.6 + 0.8 * hills(bx * 0.4, by * 0.5, 21), t = v - Math.floor(v), q = blend(UMBER_DARK, UMBER, 0.42 + 0.25 * hash(Math.floor(v), 3)), into = smooth(22 - 0.1, 22.5, bx + 0.25 * noise(by * 1.4, 2, 8));
      for (let k = 0; k < 3; k++) colour[k] = mix(colour[k], q[k] * (1 - 0.35 * smooth(0.8, 1, t)), into);
    }
    const o = open[i], see = smooth(0.47, 0.53, o), lip = smooth(0.3, 0.47, o) * (1 - see);
    // Shadow of the ground on the wall behind it. This is what makes the ground stand in front.
    const shade = mix(0.26, 1, smooth(0, 1.05, edge.far[i])) * (1 - see) * (1 + 0.35 * lip);
    for (let k = 0; k < 3; k++) paint.rgb[i * 3 + k] = colour[k] * shade;
  }
}
/** Paints everything that lies behind. */
export function paintBehind() {
  city(); say('the deep city');
  wall();
  for (let i = 0; i < N; i++) air[i] = (1 - ground[i]) * (1 - smooth(0.4, 0.5, open[i]));
  // A few long pen lines down the folds.
  for (let n = 0; n < 26; n++) {
    const f = FOLDS[n % 3], y = 2.5 + 8.5 * hash(n, 2, 50), long = 0.9 + 2 * hash(n, 3, 50), off = f.front * (0.15 + 1.5 * hash(n, 1, 50) ** 1.5), pts = Array.from({ length: 9 }, (_, k) => [f.x(y + long * k / 8) + off, y + long * k / 8]);
    pen(pts, t => 2.2 * Math.sin(Math.PI * t) ** 0.7); wash(hash(n, 4, 50) < 0.7 ? C.ink : PALE, hash(n, 4, 50) < 0.7 ? 0.24 : 0.09, air);
  }
  say('the back wall');
}
