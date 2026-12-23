// Single things in the cave that look the same whichever way the ground is drawn: ore, cracks, a built house, the platform, the lamps.
import { B, W, N, clamp, mix, smooth, light, blend, hash, noise, lift, area, pen, dot, halo, curve } from './brush.mjs';
import { C, WAY, EDGE, PALE, STONE, UMBER, UMBER_PALE, deep, each, edge, glows, grey, ground, kind, letter, paint, rim, shine, wash } from './cave.mjs';
import { CAP, LAMP } from './lamps.mjs';
import { grains } from './trim.mjs';

// ---------------------------------------------------------------- Brass ore
const BRASS = blend(C.bronze, C['bronze-light'], 0.35).map((v, k) => v * [1.12, 1, 0.9][k]), GLINT = light('#fff3d2'), glints = [];
const isVein = (x, y) => letter(x, y) === 'v';
/** A bent scrap of brass round (0, 0), one unit large. fold: the part that is bent away from the light. */
const SCRAPS = [
  () => { const ring = [], span = 3.9; for (let k = 0; k < 6; k++) for (const [t, q] of [[0.05, 0.74], [0.18, 1], [0.55, 1], [0.7, 0.74]]) { const a = (k + t) / 6 * span; ring.push([Math.cos(a) * q, Math.sin(a) * q]); } for (let k = 12; k >= 0; k--) { const a = k / 12 * span; ring.push([Math.cos(a) * 0.4, Math.sin(a) * 0.4]); } return { shape: ring }; }, // Part of a gear.
  () => ({ shape: [[-1.05, -0.2], [-0.72, -0.62], [-0.2, -0.5], [0.1, -0.78], [0.9, -0.42], [1.12, 0.12], [0.7, 0.08], [0.62, 0.42], [0.2, 0.34], [-0.12, 0.66], [-0.4, 0.3], [-0.86, 0.36]], fold: [[0.1, -0.78], [0.9, -0.42], [1.12, 0.12], [0.7, 0.08], [0.62, 0.42], [0.2, 0.34]], holes: [[-0.55, -0.14]] }), // A torn plate.
  () => ({ shape: [[-1.1, -0.42], [-0.2, -0.12], [0.25, -0.62], [1.1, -0.38], [1.05, 0.1], [0.34, -0.12], [-0.1, 0.44], [-1.1, 0.1]], fold: [[-0.2, -0.12], [0.25, -0.62], [0.34, -0.12], [-0.1, 0.44]] }) // A kinked strip.
];
/**
 * One ore Block, or several that touch and so make a vein: a dark socket in the stone, packed with large bent scraps that the
 * stone partly covers. It must say "in the wall, dig here" even when the picture is small.
 */
export function ore(cells, { key = (x, y) => [x, y], stars = glints } = {}) {
  const has = (x, y) => cells.some(([i, j]) => i === x && j === y), socket = new Float32Array(N), inner = new Float32Array(N);
  const hollow = grow => { for (const [x, y] of cells) {
    const [kx, ky] = key(x, y);
    area([curve(Array.from({ length: 11 }, (_, k) => { const a = (k + 0.7 * hash(kx * 7 + k, ky, 233)) / 11 * Math.PI * 2, q = 0.36 + 0.14 * hash(kx * 11 + k, ky, 230) + grow; return [x + 0.5 + Math.cos(a) * q * 1.04, y + 0.5 + Math.sin(a) * q]; }), 1, true)]);
    for (const [i, j] of [[1, 0], [0, 1]]) if (has(x + i, y + j)) { const w = 0.31 + 0.07 * hash(kx, ky, 235 + i) + grow, m = 0.16 * (hash(kx, ky, 231 + i) - 0.5); const side = way => [0, 0.2, 0.38, 0.55, 0.74, 1].map((t, k) => [0.5 + t, way * (w + (k % 5 ? 0.09 * (hash(kx * 9 + k, ky * 9 + way, 237 + i) - 0.4) : 0)) + m * (t - 0.5)]); area([[...side(-1), ...side(1).reverse()].map(([t, q]) => i ? [x + t, y + 0.5 + q] : [x + 0.5 + q, y + t])]); }
    if (has(x + 1, y) && has(x, y + 1) && has(x + 1, y + 1)) area([[[x + 0.5, y + 0.5], [x + 1.5, y + 0.5], [x + 1.5, y + 1.5], [x + 0.5, y + 1.5]]]);
  } };
  hollow(0); lift((i, a) => { socket[i] = a * ground[i]; }); hollow(-0.05); lift((i, a) => { inner[i] = a * ground[i]; });
  // It stays visible deeper in the dark than the stone does.
  const seen = i => 1 - smooth(1.5, 2.3, edge.far[i]);
  for (let i = 0; i < N; i++) if (socket[i] > 0) { paint.put(i, C.abyss.map(v => v * 0.6), socket[i]); deep[i] *= 1 - 0.8 * socket[i] * seen(i); }
  const lay = (loops, c, a, own) => { area(loops); lift((i, q) => { const w = q * inner[i] * a; if (w <= 0) return; paint.put(i, c, w); for (let k = 0; k < 3; k++) shine.rgb[i * 3 + k] *= 1 - w; if (own) shine.add(i, c, own * w * seen(i)); }); };
  // Where two ore Blocks touch, one more scrap lies between them, and so they become a vein.
  const heaps = cells.map(([x, y]) => [x, y, 1]); for (const [x, y] of cells) for (const [i, j] of [[1, 0], [0, 1]]) if (has(x + i, y + j)) heaps.unshift([x + i / 2, y + j / 2, 0]);
  for (const [x, y] of cells) if (has(x + 1, y) && has(x, y + 1) && has(x + 1, y + 1)) heaps.unshift([x + 0.5, y + 0.5, null]);
  for (const [x, y, whole] of heaps) {
    const [kx, ky] = key(x, y), h = k => hash(kx * 26 + k, ky * 34, 240), turn0 = h(0) * 6.28;
    // The largest lie at the bottom of the heap. The first is in the middle, the others lean on it.
    (whole ? [[0.05, 0.43], [0.24, 0.36], [0.26, 0.33], ...(h(1) > 0.45 ? [[0.3, 0.26]] : [])] : [[0.06, whole === 0 ? 0.3 : 0.38]]).forEach(([off, r], n) => {
      const a = turn0 + n * 2.2 + 0.6 * h(n + 2), turn = 6.28 * h(n + 8), cx = x + 0.5 + Math.cos(a) * off, cy = y + 0.5 + Math.sin(a) * off, at = ([u, v]) => [cx + (u * Math.cos(turn) - v * Math.sin(turn)) * r, cy + (u * Math.sin(turn) + v * Math.cos(turn)) * r];
      const { shape, fold, holes = [] } = SCRAPS[(n + Math.floor(h(3) * 3)) % 3](), out = shape.map(at);
      pen([...out, out[0]], 7); lift((i, q) => { const w = q * inner[i] * 0.95; paint.put(i, C.abyss, w); for (let k = 0; k < 3; k++) shine.rgb[i * 3 + k] *= 1 - w; });
      const tone = 0.8 + 0.4 * h(n + 14); lay([out], BRASS.map(v => v * tone), 1, 0.27);
      if (fold) lay([fold.map(at)], C['bronze-dark'], 0.72, 0.2);
      for (const q of holes) { const [u, v] = at(q); dot(u, v, r * 0.11 + 0.006); lift((i, a) => { paint.put(i, C.abyss, a * inner[i]); for (let k = 0; k < 3; k++) shine.rgb[i * 3 + k] *= 1 - a * inner[i]; }); }
      for (let k = 0; k < out.length; k++) { const p = out[k], q = out[(k + 1) % out.length]; if (q[0] - p[0] > Math.abs(q[1] - p[1]) * 0.3) { pen([p, q], 2.6); lift((i, a) => { const w = a * inner[i]; paint.put(i, light('#e9d7a4'), w); shine.add(i, light('#e9d7a4'), 0.16 * w * seen(i)); }); } }
      if (n === 1) stars.push([cx + 0.04, cy - r * 0.62]);
    });
  }
  // Splinters of the stone lie over the brass, so that it sits in the wall and not on it.
  for (const [x, y] of cells) for (let k = 0; k < 7; k++) {
    const [kx, ky] = key(x, y), h = q => hash(kx * 31 + k, ky * 37, 250 + q), a = (k + 0.6 * h(0)) / 7 * Math.PI * 2, u = Math.cos(a), v = Math.sin(a); if (has(x + Math.sign(Math.round(u)), y) && Math.abs(u) > 0.6 || has(x, y + Math.sign(Math.round(v))) && Math.abs(v) > 0.6 || h(1) < 0.25) continue;
    const at = (q, w) => [x + 0.5 + u * q - v * w, y + 0.5 + v * q + u * w], tip = 0.25 + 0.09 * h(2), wide = 0.1 + 0.09 * h(3), shard = [at(0.52, -wide), at(tip + 0.06, -wide * 0.55), at(tip, wide * 0.1), at(tip + 0.1, wide * 0.7), at(0.52, wide)];
    pen(shard, 5); lift((i, a) => { const w = a * socket[i] * 0.9; paint.put(i, C.abyss, w); for (let q = 0; q < 3; q++) shine.rgb[i * 3 + q] *= 1 - w; });
    area([shard]); lift((i, a) => { const w = a * socket[i]; paint.put(i, blend(STONE[0], STONE[1], 0.35 + 0.5 * h(4)), w); for (let q = 0; q < 3; q++) shine.rgb[i * 3 + q] *= 1 - w; });
    for (let q = 0; q < 4; q++) if (shard[q + 1][0] > shard[q][0] || shard[q + 1][1] < shard[q][1]) { pen([shard[q], shard[q + 1]], 1.6); lift((i, a) => paint.put(i, PALE, 0.4 * a * socket[i])); }
  }
  // The stone round the hole: its lower lip and its upper rim catch the light, and the heap lies in the shadow of the upper one.
  for (let i = W * 6; i < N - W * 6; i++) if (socket[i] > 0) {
    const up = socket[i - 4 * W], rimUp = clamp(socket[i] - socket[i - 2 * W]), low = clamp(socket[i] - socket[i + 2 * W]);
    if (up < 1) for (let k = 0; k < 3; k++) { paint.rgb[i * 3 + k] *= 0.45 + 0.55 * up; shine.rgb[i * 3 + k] *= 0.45 + 0.55 * up; }
    if (ground[i] < 1) continue;
    if (rimUp > 0) { paint.put(i, PALE, 0.85 * rimUp); shine.add(i, light('#d9c793'), 0.13 * rimUp * seen(i)); } if (low > 0) paint.put(i, PALE, 0.35 * low);
  }
}
export const star = (x, y) => glints.push([x, y]);
/** Hard pale stars, one for each ore Block. They are seen further than the brass. Call it last. */
export function oreGlints() {
  for (const [x, y] of glints) {
    for (const [u, v, r] of [[1, 0, 0.13], [0, 1, 0.19]]) { pen([[x - u * r, y - v * r], [x, y], [x + u * r, y + v * r]], t => 4.4 * Math.sin(Math.PI * t) ** 1.6); lift((i, a) => shine.add(i, GLINT, a * 0.85)); }
    dot(x, y, 0.035); lift((i, a) => shine.add(i, GLINT, a * 0.7)); halo(x, y, 0.3); glows(light('#f3dda0'), 0.1);
  }
}

// ---------------------------------------------------------------- Built by a player
const board = blend(light('#2e2a24'), C.cloth, 0.35);
/** The back wall of a house: plain boards that lie flat, with quiet joints. It must never read as a door. */
export function boards() {
  each((x, y, c) => {
    if (c !== 'b') return;
    for (let j = 0; j < B; j++) for (let i = 0; i < B; i++) {
      const u = x + (i + 0.5) / B, v = y + (j + 0.5) / B, row = Math.floor(v * 2), t = v * 2 - row, s = u / 2.3 + hash(row, 1, 110) * 3, n = Math.floor(s), end = Math.min(s - n, n + 1 - s) * 2.3;
      const tone = 0.62 + 0.26 * hash(n, row, 111) + 0.07 * noise(u * 0.9, v * 11 + 0.3 * noise(u * 0.7, row, 113), 112), joint = Math.max(0.5 * smooth(0.055, 0.02, Math.min(t, 1 - t)), 0.42 * smooth(0.022, 0.008, end));
      // Shadow of the roof and the walls on the boards.
      const dark = (kind(x, y - 1) ? mix(0.45, 1, smooth(0, 0.7, v - y)) : 1) * (kind(x - 1, y) ? mix(0.55, 1, smooth(0, 0.5, u - x)) : 1);
      paint.put(((y * B + j) * W) + x * B + i, blend(blend(board, UMBER, 0.12).map(k => k * tone), C.abyss, joint).map(k => k * dark), 1);
    }
  });
}
/** The front wall: dressed stones, one to a Block, straight and neat, with a flat cap on top. */
export function dressed() {
  each((x, y, c) => {
    if (c !== 'B') return;
    const tone = hash(x, y, 120), face = blend(grey(C.far, 0.85), UMBER, 0.3 + 0.35 * tone).map(v => v * (0.62 + 0.2 * tone)), box = (l, t, r, b) => [[[x + l, y + t], [x + r, y + t], [x + r, y + b], [x + l, y + b]]];
    const capped = !kind(x, y - 1), t = capped ? 0.2 : 0;
    area(box(0, 0, 1, 1)); wash(C.abyss, 1);
    area(box(0.03, t + 0.03, 0.97, 0.97)); wash(face, 1);
    pen([[x + 0.05, y + 0.95], [x + 0.05, y + t + 0.055], [x + 0.95, y + t + 0.055]], 2); wash(PALE, 0.3);
    pen([[x + 0.95, y + t + 0.07], [x + 0.95, y + 0.95], [x + 0.06, y + 0.95]], 2.6); wash(C.abyss, 0.45);
    // Marks of the chisel along its margins, and a few pits.
    for (let k = 0; k < 9; k++) { const u = x + 0.12 + k * 0.095 + 0.02 * hash(x * 9 + k, y, 121), low = 0.05 + 0.03 * hash(x * 9 + k, y, 122); pen([[u, y + t + 0.09], [u - 0.012, y + t + 0.09 + low]], 1.6); wash(C.abyss, 0.34); pen([[u, y + 0.91], [u + 0.012, y + 0.91 - low]], 1.6); wash(C.abyss, 0.34); }
    for (let k = 0; k < 6; k++) { dot(x + 0.2 + 0.6 * hash(x * 9 + k, y, 123), y + t + 0.24 + (0.5 - t) * hash(x * 9 + k, y, 124), 0.012 + 0.012 * hash(k, x, 125)); wash(C.abyss, 0.45); }
    if (capped) { area(box(0, 0, 1, 0.18)); wash(blend(face, PALE, 0.22), 1); pen([[x, y + 0.185], [x + 1, y + 0.185]], 2.4); wash(C.abyss, 0.9); }
  });
}

// ---------------------------------------------------------------- Half dug
function crack(x, y, a, long, wide, colour = C.steel, where = ground) {
  const pts = [[x, y]]; let turn = a;
  for (let k = 0; k < Math.ceil(long / 0.1); k++) { turn += (hash(x * 97 + k, y * 89, 130) - 0.5) * 1.1; x += Math.cos(turn) * 0.1; y += Math.sin(turn) * 0.1; pts.push([x, y]); if (k > 0 && wide > 1.6 && hash(x * 97, y * 89 + k, 131) > 0.62) crack(x, y, turn + (hash(k, x * 50, 132) > 0.5 ? 0.9 : -0.9), long * 0.45, wide * 0.55, colour, where); }
  pen(pts, t => wide * 2.1 * (1 - t * 0.8)); wash(C.abyss, 0.85, where); pen(pts, t => wide * (1 - t * 0.75)); wash(colour, 0.95, where);
}
// Bites of a blade in soft ground: how high in the Block, how deep, how tall, how it leans. No two alike.
const BITES = [[0.3, 0.62, 0.17, -0.16], [0.86, 0.36, 0.1, 0.1], [1.34, 0.74, 0.21, 0.14], [1.8, 0.3, 0.09, -0.2]];
/** Half dug: pale branching cracks, and grains that fall from soft ground. In the three old pictures soft ground has uneven bites instead. */
export function cracks() {
  const soft = [];
  each((x, y, c) => {
    if (c !== 'x') return;
    if (kind(x, y) === 'stone' && WAY !== 'final') for (let k = 0; k < 5; k++) crack(x + 0.42, y + 0.5, k * 1.26 + 0.4, 0.46, 2.4); else soft.push([x, y]);
  });
  if (WAY === 'final') { // The same star on every kind, over the material as it is, and never past its own Block.
    each((x, y, c) => { if (c !== 'x') return; const own = new Float32Array(N); for (let j = 0; j < B; j++) for (let i = 0; i < B; i++) { const o = (y * B + j) * W + x * B + i; own[o] = ground[o]; } const loose = kind(x, y) === 'silt'; for (let k = 0; k < 5; k++) crack(x + 0.45, y + 0.5, k * 1.26 + (loose ? 0.75 : 0.4), 0.46, loose ? 2 : 2.4, loose ? UMBER_PALE : C.steel, own); });
    for (const [x, y] of soft.filter(([i, j]) => kind(i, j) === 'silt').slice(0, 1)) for (let k = 0; k < 16; k++) grains.push([x - 0.02 - 0.34 * hash(k, y, 143), y + 0.1 + 1.85 * hash(k, y, 144), 0.014 + 0.024 * hash(k, y, 145) ** 2]);
    return;
  }
  if (!soft.length) return;
  const [x, y] = soft[0];
  for (const [v, long, tall, lean] of BITES) {
    const spine = Array.from({ length: 8 }, (_, k) => { const t = k / 7; return [x - 0.04 + long * t, y + v + lean * t + 0.05 * Math.sin(t * 7 + v * 9)]; }), wide = t => tall * (1 - t ** 1.7) * (0.85 + 0.3 * Math.sin(t * 9 + v * 5));
    const upper = spine.map(([u, w], k) => [u, w - wide(k / 7) * 0.62]), lower = spine.map(([u, w], k) => [u, w + wide(k / 7) * 0.5]);
    area([[...upper, ...lower.slice().reverse()]]); wash(blend(C.abyss, UMBER, 0.06), 0.92, ground);
    pen(lower.map(([u, w]) => [u, w + 0.012]), t => 3.2 * (1 - t) + 0.5); wash(UMBER_PALE, 0.95, ground);
    pen(upper.slice(0, 6), t => 1.6 * (1 - t)); wash(C.abyss, 0.8, ground);
  }
  for (let k = 0; k < 16; k++) grains.push([x - 0.02 - 0.34 * hash(k, y, 143), y + 0.1 + 1.85 * hash(k, y, 144), 0.014 + 0.024 * hash(k, y, 145) ** 2]);
}

// ---------------------------------------------------------------- The platform and the lamps
export function platform() {
  const timber = []; each((x, y, c) => { if (c === '=') timber.push([x, y]); });
  const x0 = Math.min(...timber.map(t => t[0])), x1 = Math.max(...timber.map(t => t[0])) + 1, y = timber[0][1], WOOD = blend(light('#5b4c37'), C.cloth, 0.2);
  for (const [at, way] of [[x0 + 0.45, 1], [x1 - 0.45, -1]]) { const brace = [[at, y + 0.95], [at + way * 0.62, y + 0.27]]; pen(brace, 10); wash(C.abyss, 1); pen(brace, 6); wash(blend(WOOD, C.abyss, 0.35), 1); area([[[at - 0.09, y + 0.2], [at + 0.09, y + 0.2], [at + 0.09, y + 1.1], [at - 0.09, y + 1.1]]]); wash(C.abyss, 1); area([[[at - 0.05, y + 0.2], [at + 0.05, y + 0.2], [at + 0.05, y + 1.06], [at - 0.05, y + 1.06]]]); wash(blend(WOOD, C.abyss, 0.3), 1); }
  area([[[x0, y], [x1, y], [x1 - 0.03, y + 0.3], [x0 + 0.03, y + 0.3]]]); wash(C.abyss, 1);
  const cuts = [x0 + 0.02, x0 + 1.55, x0 + 2.7, x1 - 0.02];
  for (let k = 0; k < 3; k++) {
    const [l, r] = [cuts[k] + 0.02, cuts[k + 1] - 0.02]; area([[[l, y + 0.03], [r, y + 0.03], [r, y + 0.26], [l, y + 0.26]]]); wash(blend(WOOD, UMBER_PALE, 0.25 * hash(k, 1, 190)), 1);
    for (let g = 0; g < 3; g++) { pen(Array.from({ length: 9 }, (_, q) => [mix(l + 0.05, r - 0.05, q / 8), y + 0.09 + g * 0.055 + 0.02 * noise(l + q * 0.4, g * 5, 191)]), 1.1); wash(C.abyss, 0.45); }
    for (const q of [l + 0.09, r - 0.09]) { dot(q, y + 0.14, 0.03); wash(C.steel, 0.75); }
  }
  pen([[x0, y + 0.015], [x1, y + 0.015]], 3.4); lift((i, a) => { paint.put(i, EDGE, a); shine.add(i, C.edge, 0.035 * a); });
}
export function streetLamp() {
  const POST = C.ink.map(v => v * 0.6), [x, top] = LAMP, foot = top + 2.62, at = pts => pts.map(([u, v]) => [x + u, v]), shape = (pts, c = POST) => { const all = at([...pts, ...pts.slice().reverse().map(([u, v]) => [-u, v])]); area([all]); wash(c, 1); return all; };
  const post = shape([[0.34, foot], [0.34, foot - 0.1], [0.22, foot - 0.16], [0.17, foot - 0.42], [0.075, foot - 0.52], [0.055, top + 0.62], [0.13, top + 0.56], [0.13, top + 0.48], [0.05, top + 0.42], [0.2, top + 0.34]]);
  pen(post.slice(0, 10), 1.8); wash(C.edge, 0.3); pen(post.slice(10), 1.4); wash(C.edge, 0.2);
  for (const v of [0.9, 1.35]) { area([at([[-0.1, foot - v], [0.1, foot - v], [0.1, foot - v - 0.07], [-0.1, foot - v - 0.07]])]); wash(POST, 1); pen(at([[-0.1, foot - v - 0.07], [0.1, foot - v - 0.07]]), 1.5); wash(C.edge, 0.3); }
  const glass = at([[-0.17, top + 0.34], [-0.25, top - 0.22], [0.25, top - 0.22], [0.17, top + 0.34]]);
  area([glass]); lift((i, a) => { paint.put(i, [0, 0, 0], a); shine.add(i, light('#ffd98f'), a * 0.62); });
  halo(x, top + 0.1, 0.42); lift((i, a) => shine.add(i, light('#fff2cf'), a * 1.1));
  halo(x, top, 1.7); glows(light('#ffe6b8'), 0.14);
  for (const u of [-0.21, 0, 0.21]) { pen(at([[u * 0.8, top + 0.34], [u * 1.19, top - 0.22]]), u ? 3.4 : 2.2); lift((i, a) => { paint.put(i, POST, a); for (let k = 0; k < 3; k++) shine.rgb[i * 3 + k] *= 1 - a * 0.9; }); }
  for (const [pts, line] of [[[[-0.34, top - 0.2], [0.34, top - 0.2], [0.27, top - 0.29], [-0.27, top - 0.29]], [0, 1]], [[[-0.27, top - 0.28], [0.27, top - 0.28], [0.07, top - 0.56], [0.03, top - 0.72], [0, top - 0.78], [-0.03, top - 0.72], [-0.07, top - 0.56]], [1, 6]], [[[-0.23, top + 0.32], [0.23, top + 0.32], [0.17, top + 0.42], [-0.17, top + 0.42]], [0, 1]]]) {
    area([at(pts)]); lift((i, a) => { paint.put(i, POST, a); for (let k = 0; k < 3; k++) shine.rgb[i * 3 + k] *= 1 - a; }); pen(at(pts.slice(line[0], line[1] + 1)), 1.8); wash(C.edge, 0.3);
  }
}
/** A lampcap: a mushroom whose cap is a pleated lamp shade. The light sits under it. */
function lampcap(x, foot, s, lean) {
  const cx = x + lean, cy = foot - s, half = 0.44 * s, tall = 0.42 * s;
  const stem = curve([[x - 0.05 * s, foot], [x - 0.035 * s + lean * 0.3, foot - 0.45 * s], [cx - 0.045 * s, cy + 0.12 * s]], 6), other = curve([[x + 0.07 * s, foot], [x + 0.045 * s + lean * 0.3, foot - 0.45 * s], [cx + 0.045 * s, cy + 0.12 * s]], 6);
  area([[...stem, ...other.reverse()]]); lift((i, a) => { paint.put(i, blend(C.fog, C.paper, 0.4), a); shine.add(i, C.fog, 0.05 * a); });
  const dome = Array.from({ length: 13 }, (_, k) => { const a = Math.PI * (1 + k / 12); return [cx + Math.cos(a) * half, cy + 0.1 * s + Math.sin(a) * tall]; }), hem = Array.from({ length: 13 }, (_, k) => [cx + half * (1 - k / 6), cy + 0.1 * s + 0.045 * s * Math.abs(Math.sin(k / 12 * Math.PI * 6))]);
  halo(cx, cy + 0.2 * s, 1.15 * s); glows(light('#cfeee2'), 0.3);
  area([[...dome, ...hem]]); lift((i, a) => { paint.put(i, blend(C.haze, C.verdigris, 0.35), a); for (let k = 0; k < 3; k++) shine.rgb[i * 3 + k] *= 1 - a; const v = ((Math.floor(i / W) + 0.5) / B - cy + tall) / (tall + 0.1 * s); shine.add(i, light('#cdeedd'), a * 0.42 * smooth(0.35, 1.05, v)); });
  for (let k = 1; k < 6; k++) { const u = -1 + k / 3; pen(curve([[cx + u * half * 0.12, cy + 0.1 * s - tall * 0.99], [cx + u * half * 0.75, cy - tall * 0.42], [cx + u * half, cy + 0.12 * s]], 5), 1.5); wash(C.ink, 0.6); }
  pen(dome, 2); wash(C.steel, 0.8); pen(hem, 2.6); lift((i, a) => shine.add(i, light('#e8fff4'), a * 0.55));
}
export function lampcaps() { const foot = CAP[1] + 0.66; lampcap(CAP[0] + 0.42, foot, 0.42, 0.05); lampcap(CAP[0] - 0.4, foot, 0.3, -0.05); lampcap(CAP[0], foot, 0.8, 0.03); }
