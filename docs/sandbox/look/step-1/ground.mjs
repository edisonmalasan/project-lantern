// The large drawings of the ground, each 16 x 16 Blocks, made so that it joins itself on all sides.
//   node docs/sandbox/look/step-1/ground.mjs              all of them
//   node docs/sandbox/look/step-1/ground.mjs hard frame   only these
import { join } from 'node:path';
import { pathToFileURL } from 'node:url';
import { statSync } from 'node:fs';
import { clamp, mix, smooth, light, blend, hash, curve } from '../brush.mjs';
import { C, PALE, STONE, UMBER, UMBER_DARK, UMBER_PALE, grey, say } from '../cave.mjs';
import { GROUNDS } from '../grounds.mjs';
import { BRASS as OLD_BRASS, SCRAPS } from '../made.mjs';
import { Canvas, writePng } from './canvas.mjs';
import { GROUND, here } from './list.mjs';

const SIDE = 16 * GROUND, mod = (v, n) => ((v % n) + n) % n;
/** Hills and valleys from -1 to 1 that repeat after `size` Blocks. fx, fy: about how many to a Block. */
export function waves(x, y, fx, fy, s, size = 16) {
  const nx = Math.max(1, Math.round(fx * size)), ny = Math.max(1, Math.round(fy * size)), u = x * nx / size, v = y * ny / size, i = Math.floor(u), j = Math.floor(v), a = u - i, b = v - j;
  const p = a * a * a * (a * (a * 6 - 15) + 10), q = b * b * b * (b * (b * 6 - 15) + 10), at = (m, n) => hash(mod(m, nx), mod(n, ny), s);
  return 2 * mix(mix(at(i, j), at(i + 1, j), p), mix(at(i, j + 1), at(i + 1, j + 1), p), q) - 1;
}
const INK = C.abyss.map(v => v * 0.8);
/** Brass, a little yellower than in the pictures before step 1, away from the Snare's orange. Everything of brass in step 1 takes it from here. */
export const BRASS = [OLD_BRASS[0] * 0.68, OLD_BRASS[1] * 0.9, OLD_BRASS[2] * 0.84], BRASS_LIT = light('#dacfa0'), BRASS_DARK = [C['bronze-dark'][0] * 0.9, C['bronze-dark'][1] * 1.1, C['bronze-dark'][2]];

// ---------------------------------------------------------------- Hard stone: tall closed columns, as they stand in a cliff. Facets instead of joints
const COLUMNS = 11, HARD = [light('#14181d'), light('#39424b'), light('#67737c')];
// A few columns are broad and most are narrow, or they would look like a row of canes.
const EDGES = (() => { const wide = Array.from({ length: COLUMNS }, (_, k) => 0.45 + 1.5 * hash(k, 1, 500) ** 1.7), sum = wide.reduce((a, b) => a + b); let at = 0; return [...wide.map(w => { const l = at; at += w / sum * 16; return l; }), 16]; })();
/** Where the front of a column is broken off: from there up it stands further back. Slanted cuts, twice in 16 Blocks. */
const snap = id => { const h = q => hash(id, q, 503); return { at: 16 * h(1), long: [1.6 + 3 * h(2), 1.6 + 3 * h(7)], up: (h(3) > 0.5 ? 1 : -1) * (0.35 + 0.65 * h(4)), low: (h(5) > 0.5 ? 1 : -1) * (0.3 + 0.7 * h(6)) }; };
function hard(x, y) {
  const u = mod(x + 0.05 * waves(x, y, 0.13, 0.25, 501) + 0.012 * waves(x, y, 1, 2, 502), 16); let id = 0; while (u >= EDGES[id + 1]) id++;
  const l = EDGES[id], w = EDGES[id + 1] - l, t = (u - l) / w, h = q => hash(id, q, 510), s = snap(id);
  let v = mod(y - s.at - s.low * (t - 0.5) * w, 16); const half = v < 8 ? 0 : 1; v -= half * 8; const top = s.long[half] + (s.up - s.low) * (t - 0.5) * w, back = v < top; // back: the part that lost its front.
  const many = w > 1.6 ? 4 : 3, cut = q => (q + (q && q < many ? 0.55 * (h(q + (back ? 30 : 20)) - 0.5) : 0)) / many; let f = 0; while (t >= cut(f + 1) && f < many - 1) f++;
  // The facets turn from the light to the dark, one after the other.
  let tone = mix(0.66, 0.3, f / (many - 1)) + 0.22 * (h(6) - 0.5) + 0.12 * (h(40 + f) - 0.5) + 0.05 * waves(x, y, 9, 0.4, 520) + 0.1 * waves(x, y, 0.4, 0.3, 521) - (back ? 0.12 : 0);
  tone = Math.max(tone, 0.34); // No face is so dark that it looks like a slit to fall into. Black is only in the joints.
  let c = tone < 0.5 ? blend(HARD[0], HARD[1], clamp(tone) * 2) : blend(HARD[1], HARD[2], clamp(tone * 2 - 1));
  if (f < many - 1) { const near = (cut(f + 1) - t) * w; if (f === 0) c = blend(c, HARD[2], 0.45 * smooth(0.03, 0.008, near)); }
  c = blend(c, INK, 0.8 * smooth(0.034, 0.012, Math.min(t, 1 - t) * w));
  if (back) { c = blend(c, INK, 0.6 * smooth(0.45, 0, v)); c = blend(c, INK, 0.75 * smooth(0.03, 0.01, top - v)); } // It lies in the shadow of the piece above it.
  else { const under = v - top; c = blend(c, HARD[2], 0.3 * smooth(0.05, 0.03, under) + 0.12 * smooth(0.6, 0, under)); if (8 - v < 0.03) c = blend(c, INK, 0.7); }
  return c;
}

// ---------------------------------------------------------------- Old wall: large cut stones in courses, held by flat iron clamps. Nobody can dig it
const COURSES = [0, 1.5, 2.75, 4.5, 6, 8], WALL = [light('#1d1f1c'), light('#42443f'), light('#5f615a')].map(c => grey(c, 0.35)), IRON = [light('#121517'), light('#343b40'), light('#737d83')];
const cuts = row => { const many = 3, turn = hash(row, 1, 530) * 8; return Array.from({ length: many }, (_, k) => turn + (k + 0.34 * (hash(row, k, 531) - 0.5)) * 8 / many); };
const JOINTS = COURSES.slice(1).map((_, r) => cuts(r).map(v => mod(v, 8)).sort((a, b) => a - b));
function frame(x, y) {
  x = mod(x, 8); y = mod(y, 8);
  let r = 0; while (y >= COURSES[r + 1]) r++; const top = COURSES[r], low = COURSES[r + 1], js = JOINTS[r];
  let k = js.length - 1; js.forEach((j, n) => { if (x >= j) k = n; }); if (x < js[0]) k = js.length - 1;
  const left = mod(x - js[k], 8), right = mod(js[(k + 1) % js.length] - x, 8), d = Math.min(left, right, y - top, low - y), h = q => hash(r, k, 540 + q);
  let tone = 0.4 + 0.24 * (h(0) - 0.5) + 0.05 * waves(x, y, 4, 4, 541, 8) + 0.07 * waves(x + 0.4 * waves(x, y, 1, 1, 547, 8), y, 1.4, 0.5, 542, 8);
  // Marks of the pick, all slanting one way, and a flat margin that the mason left smooth.
  const inside = d - 0.13 - 0.02 * waves(x, y, 3, 3, 543, 8), a = x * 5.5 + y * 3.4, b = (y * 5.5 - x * 3.4) * 1.9, m = Math.floor(a + 0.5 * hash(Math.floor(b), 1, 544)), stroke = hash(mod(m, 997), Math.floor(b), 545);
  if (inside > 0) { tone += -0.05 + 0.03 * waves(x, y, 11, 11, 546, 8) + (inside < 0.035 ? (Math.min(left, y - top) <= Math.min(right, low - y) ? -0.12 : 0.1) : 0); }
  let c = tone < 0.5 ? blend(WALL[0], WALL[1], clamp(tone) * 2) : blend(WALL[1], WALL[2], clamp(tone * 2 - 1));
  if (inside > 0.05 && stroke > 0.7) { const p = b - Math.floor(b), q = a + 0.5 * hash(Math.floor(b), 1, 544) - m; if (q > 0.15 && q < 0.85) c = blend(c, WALL[0], 0.3 * Math.exp(-(((p - 0.5) / 0.16) ** 2))); }
  c = blend(c, WALL[2], 0.4 * smooth(0.055, 0.035, Math.min(left, y - top)) * smooth(0.02, 0.03, d)); c = blend(c, INK, smooth(0.034, 0.018, d));
  // Clamps across the upright joints: a flat bar with a wide foot at each end, let into the stone.
  for (let n = 0; n < js.length; n++) {
    if (hash(r, n, 552) < 0.4) continue; // Not at each joint, or they look like a pattern on cloth.
    const cy = top + (low - top) * (0.3 + 0.4 * hash(r, n, 550)), u = mod(x - js[n] + 4, 8) - 4, v = y - cy, a = Math.abs(u), half = a > 0.33 ? 0.17 : 0.085; if (a > 0.6) continue;
    if (v > 0 && a < 0.5) c = blend(c, WALL[0], 0.4 * smooth(0.75, 0, v) * smooth(0.5, 0.2, a) * (0.6 + 0.4 * waves(x, 3, 6, 1, 553, 8))); // Wet runs down from it.
    if (Math.abs(v) > 0.24) continue;
    const e = Math.min(0.5 - a, half - Math.abs(v));
    if (e < -0.035) continue; if (e < 0) { c = blend(c, INK, 0.9); continue; }
    c = blend(IRON[0], IRON[1], 0.62 - 1.6 * v + 0.12 * waves(x, y, 9, 9, 551, 8)); if (v < 0 && half + v < 0.03) c = blend(c, IRON[2], 0.6);
    if (Math.hypot(a - 0.415, v) < 0.045) c = blend(IRON[0], INK, 0.4);
  }
  return c;
}

// ---------------------------------------------------------------- Cold iron ore: sheaves of straight needles, pale and dull, in a dark socket
const NEEDLE = [light('#2a333a'), light('#586871'), light('#9eabb1')], SOCKET = blend(C.abyss, HARD[0], 0.3).map(v => v * 0.7);
function coldIron(paper) {
  paper.cover((x, y) => blend(SOCKET, HARD[0], 0.25 + 0.25 * waves(x, y, 1.5, 1.5, 560, 8)));
  const all = [], h = (n, q) => hash(n, q, 561);
  // One sheaf for each half Block or so. Each fans out from its foot; no two needles are of one length, and the feet are hidden under the next sheaf.
  // They follow a slow drift through the stone, like grass that froze in a stream. Brass lies every way.
  for (let j = 0; j < 14; j++) for (let i = 0; i < 12; i++) { const n = i + j * 12, x = (i + 0.5 * (j & 1) + 0.5 * h(n, 0)) * 8 / 12, y = (j + 0.5 * h(n, 1)) * 8 / 14; all.push({ x, y, a: -0.75 + 0.75 * waves(x, y, 0.25, 0.25, 563, 8) + (h(n, 2) > 0.6 ? Math.PI : 0) + 0.7 * (h(n, 3) - 0.5), n, z: h(n, 4) }); }
  all.sort((p, q) => p.z - q.z);
  for (const s of all) {
    const many = 5 + Math.floor(4 * h(s.n, 5)), order = Array.from({ length: many }, (_, k) => k).sort((p, q) => h(s.n, 20 + p) - h(s.n, 20 + q));
    for (const k of order) {
      const q = m => hash(s.n * 11 + k, m, 562), a = s.a + ((k + 0.5) / many - 0.5) * (0.45 + 0.35 * h(s.n, 6)) + 0.12 * (q(0) - 0.5), long = 0.4 + 0.85 * q(1) ** 0.9, w = 0.04 + 0.03 * q(2), u = Math.cos(a), v = Math.sin(a);
      const at = (d, o) => [s.x + u * d - v * o, s.y + v * d + u * o], tip = long * (0.86 + 0.1 * q(3)), flip = -v * -0.36 + u * -0.93 > 0 ? 1 : -1; // Which long side looks up.
      const body = [at(0, -w), at(tip, -w * 0.8), at(long, w * (q(4) - 0.5)), at(tip * 0.97, w * 0.8), at(0, w)], tone = 0.35 + 0.5 * q(5), far = 0.4 + 0.6 * s.z ** 0.8;
      const dark = c => c.map(m => m * far); paper.lay(paper.line([...body, body[0]], 0.05), SOCKET, 0.95);
      paper.lay(paper.area(body), dark(blend(NEEDLE[0], NEEDLE[1], tone)));
      paper.lay(paper.area([at(0, 0), at(tip, 0), at(long, w * (q(4) - 0.5)), at(tip * 0.9, flip * w * 0.8), at(0, flip * w)]), dark(blend(NEEDLE[1], NEEDLE[2], 0.15 + 0.35 * tone)));
      paper.lay(paper.line([at(long * 0.25, flip * w * 0.72), at(tip, flip * w * 0.6)], t => 0.018 * Math.sin(Math.PI * t)), NEEDLE[2], 0.7 * far);
    }
  }
}

// ---------------------------------------------------------------- Brass ore: large bent scraps, packed in the same dark socket
function brass(paper) {
  paper.cover((x, y) => blend(SOCKET, UMBER_DARK, 0.12 + 0.12 * waves(x, y, 1.5, 1.5, 570, 8)));
  const all = [], h = (n, q) => hash(n, q, 571);
  // The large ones lie at the bottom, the small ones fill the gaps on top.
  for (const [many, size, low] of [[10, 0.56, 0], [10, 0.44, 1]]) for (let j = 0; j < many; j++) for (let i = 0; i < many; i++) { const n = i + j * many + low * 500; if (low && h(n, 5) < 0.5) continue; all.push({ n, x: (i + 0.5 * (j & 1) + 0.75 * h(n, 0)) * 8 / many, y: (j + 0.75 * h(n, 1)) * 8 / many, r: size * (0.75 + 0.4 * h(n, 2)), a: 6.283 * h(n, 3), z: low + h(n, 4) }); }
  all.sort((p, q) => p.z - q.z);
  for (const s of all) {
    const at = ([u, v]) => [s.x + (u * Math.cos(s.a) - v * Math.sin(s.a)) * s.r, s.y + (u * Math.sin(s.a) + v * Math.cos(s.a)) * s.r], { shape, fold, holes = [] } = SCRAPS[Math.floor(h(s.n, 6) * 3)](), out = shape.map(at), far = mix(0.5, 1, clamp(s.z / 1.3)), dark = c => c.map(v => v * far), tone = 0.55 + 0.4 * h(s.n, 7);
    paper.lay(paper.line([...out, out[0]], 0.085), SOCKET, 0.95); const body = paper.area(out);
    paper.lay(body, (x, y) => dark(BRASS.map(v => v * tone * (1 - 0.3 * clamp((y - s.y) / s.r, -1, 1) + 0.12 * waves(x, y, 6, 6, 572, 8)))));
    if (fold) paper.lay(paper.area(fold.map(at)), dark(BRASS_DARK), 0.72);
    for (const q of holes) paper.lay(paper.dot(...at(q), s.r * 0.11 + 0.008), SOCKET);
    for (let k = 0; k < out.length; k++) { const p = out[k], q = out[(k + 1) % out.length]; if (q[0] - p[0] > Math.abs(q[1] - p[1]) * 0.3) paper.lay(paper.line([p, q], 0.032), dark(BRASS_LIT), 0.5, body); }
  }
}

// ---------------------------------------------------------------- Rubble: small stones and grit. The large ones are pictures of their own (pieces.mjs)
const GRIT = [blend(C.abyss, UMBER_DARK, 0.35), blend(UMBER_DARK, STONE[1], 0.45)];
/** One round stone, one of eight drawings: a dark outline, a body, and a face that turns to the light. */
export function pebble(paper, { x, y, r, n }) {
  const form = n % 8, ring = (k = 1, dx = 0, dy = 0) => curve(Array.from({ length: 7 }, (_, i) => { const a = i / 7 * Math.PI * 2 + form, q = r * k * (0.84 + 0.22 * hash(form, i, 98)); return [x + dx * r + Math.cos(a) * q * 1.05, y + dy * r + Math.sin(a) * q * 0.95]; }), 3, true);
  const c = blend(blend(UMBER, STONE[1], 0.62), UMBER_PALE, 0.12 + 0.4 * hash(n, 1, 99)), body = paper.area(ring(0.93));
  paper.lay(paper.area(ring()), C.abyss, 0.95).lay(body, blend(c, UMBER_DARK, 0.62)).lay(paper.area(ring(0.74, -0.08, -0.14)), c, 1, body);
  if (r > 0.12) { const top = ring(0.8, -0.05, -0.08).filter(([, v]) => v < y - r * 0.3).sort((p, q) => p[0] - q[0]); if (top.length > 3) paper.lay(paper.line(top, t => 0.034 * Math.sin(Math.PI * t)), PALE, 0.35); }
}
/** Stones of these sizes, as many as find room, anywhere in 16 x 16 Blocks: they know nothing of Blocks, so no rows show. */
export function strew(sizes, seed, near = 0.97) {
  const all = [], cell = new Map(), key = (x, y) => mod(x, 16) + mod(y, 16) * 16;
  sizes.forEach(([size, tries], m) => { for (let n = 0; n < tries; n++) {
    const h = q => hash(n, m, seed + q), r = size * (0.86 + 0.28 * h(0)), x = 16 * h(1), y = 16 * h(2), cx = Math.floor(x), cy = Math.floor(y); let free = true;
    for (let j = -1; j <= 1 && free; j++) for (let i = -1; i <= 1 && free; i++) for (const b of cell.get(key(cx + i, cy + j)) ?? []) if (Math.hypot(mod(b.x - x + 8, 16) - 8, mod(b.y - y + 8, 16) - 8) < (b.r + r) * near) { free = false; break; }
    if (!free) continue; const s = { x, y, r, n: all.length }, k = key(cx, cy); all.push(s); if (!cell.has(k)) cell.set(k, []); cell.get(k).push(s);
  } });
  return all;
}
function rubble(paper) {
  paper.cover((x, y) => blend(GRIT[0], GRIT[1], 0.2 + 0.1 * waves(x, y, 1, 1, 87) + 0.14 * hash(Math.floor(mod(x, 16) * 40), Math.floor(mod(y, 16) * 40), 88)));
  for (const s of strew([[0.25, 1500], [0.18, 5000], [0.12, 14000], [0.075, 22000], [0.045, 26000]], 700)) pebble(paper, s);
}

// ---------------------------------------------------------------- Behind everything: the natural back wall, and the boards of a house
const ROCK = [grey(blend(C.mid, C.haze, 0.35), 0.72), grey(blend(C.mid, C.far, 0.34), 0.72)], FOLDS = 5;
/** Long soft folds, one in front of the other. No joints and no pale line, so that nobody takes it for ground. */
function wall(x, y) {
  let tone = 0.46 + 0.16 * waves(x, y, 0.125, 0.125, 580) + 0.08 * waves(x, y, 0.5, 0.2, 581) + 0.05 * waves(x, y, 2, 0.8, 582), dark = 1;
  for (let k = 0; k < FOLDS; k++) {
    const h = q => hash(k, q, 583), way = k % 2 ? 1 : -1, wide = 1.9 + 1.4 * h(1), at = (k + 0.5 * h(2)) * 16 / FOLDS + 1.5 * waves(3, y, 0.07, 0.13, 600 + k) + 0.35 * waves(3, y, 0.07, 0.4, 620 + k), deep = clamp(0.62 + 0.75 * waves(3, y, 0.07, 0.19, 640 + k)), s = (mod(x - at + 8, 16) - 8) * way;
    if (s > 0) tone += deep * 0.2 * smooth(0, 0.35, s) * smooth(wide, 0.3, s) - 0.05 * smooth(0.12, 0, s); else dark *= 1 - deep * 0.36 * smooth(0.02, -0.05, s) * smooth(-wide * 0.7, 0, s) ** 1.6;
    // A few long thin lines run along with it.
    for (let q = 0; q < 3; q++) { const off = 0.25 + 1.3 * h(10 + q), from = 16 * h(20 + q), long = 1.4 + 2.4 * h(30 + q), along = mod(y - from, 16) / long; if (along < 1) dark *= 1 - 0.2 * Math.sin(Math.PI * along) * smooth(0.02, 0.006, Math.abs(s - off)); }
  }
  return blend(ROCK[0], ROCK[1], clamp(tone)).map(v => v * dark * (1 + 0.03 * waves(x, y, 6, 2, 586)));
}
const BOARD = blend(blend(light('#2e2a24'), C.cloth, 0.35), UMBER, 0.1);
function boards(x, y) {
  x = mod(x, 8); y = mod(y, 8); const row = Math.floor(y * 2), t = y * 2 - row, many = 3 + Math.floor(1.5 * hash(row, 1, 590)), ends = Array.from({ length: many }, (_, k) => mod(8 * hash(row, 2, 591) + (k + 0.5 * hash(row, k, 592)) * 8 / many, 8)).sort((a, b) => a - b);
  let n = many - 1; ends.forEach((e, k) => { if (x >= e) n = k; }); const l = mod(x - ends[n], 8), r = mod(ends[(n + 1) % many] - x, 8), end = Math.min(l, r);
  const flow = y + 0.02 * waves(x, row, 0.8, 1, 593, 8), tone = 0.56 + 0.24 * hash(row, n, 594) + 0.06 * waves(x, flow, 1, 13, 595, 8) + 0.05 * waves(x, flow, 0.4, 6, 596, 8), joint = Math.max(0.6 * smooth(0.06, 0.025, Math.min(t, 1 - t)), 0.5 * smooth(0.024, 0.01, end));
  const nail = smooth(0.026, 0.012, Math.hypot(end - 0.09, (Math.abs(t - 0.5) - 0.24) / 2));
  return blend(BOARD.map(v => v * tone), C.abyss, Math.max(joint, 0.45 * nail));
}

/** Built by players: every joint lies on the grid, so that one Block of wall alone looks finished too. Large smooth slabs, 1 or 2 Blocks high. */
const SLAB = light('#39444a'), COURSE = [0, 2, 3, 5, 6, 8], CUT = [[0, 3, 5], [2, 4, 7], [1, 3, 6], [2, 5, 7], [1, 4, 6]];
function slabs(x, y) {
  x = mod(x, 8); y = mod(y, 8); let r = 0; while (y >= COURSE[r + 1]) r++; const js = CUT[r]; let k = js.length - 1; js.forEach((j, n) => { if (x >= j) k = n; }); if (x < js[0]) k = js.length - 1;
  const l = mod(x - js[k], 8), e = mod(js[(k + 1) % js.length] - x, 8), t = y - COURSE[r], b = COURSE[r + 1] - y, d = Math.min(l, e, t, b);
  const tone = 0.92 + 0.16 * (hash(r, k, 610) - 0.5) + 0.05 * waves(x, y, 0.5, 0.75, 611, 8) + 0.025 * waves(x, y, 5, 5, 612, 8) - 0.09 * smooth(0.16, 0.03, Math.min(e, b)); // Its lower and right side turn away a little.
  return blend(SLAB.map(v => v * tone), C.abyss, 0.62 * smooth(0.032, 0.012, d));
}
/** Small bricks, half a brick to the side in each second course, as in the Block of brick. Nearly one tone, or it flickers behind the play. */
const BRICK = light('#40322e');
function bricks(x, y) {
  x = mod(x, 8); y = mod(y, 8); const row = Math.floor(y * 4), u = mod(x * 2 + (row % 2) * 0.5, 16), n = Math.floor(u), t = (y * 4 - row) / 4, l = (u - n) / 2, d = Math.min(l, 0.5 - l, t, 0.25 - t);
  const tone = 0.95 + 0.13 * (hash(row, n, 620) - 0.5) + 0.05 * waves(x, y, 0.4, 0.4, 621, 8) - 0.05 * smooth(0.06, 0.02, 0.25 - t);
  return blend(BRICK.map(v => v * tone), C.abyss, 0.38 * smooth(0.026, 0.01, d));
}
/** A window: seen through. A thin lead frame for each Block with one bar down its middle: two tall panes, where the Block of glass has four square ones. */
const LEAD = light('#20262a'), PANE = light('#46545a'), SHINE = light('#8b969a');
function panes(paper) {
  const box = (l, t, r, b) => [[l, t], [r, t], [r, b], [l, b]];
  for (let y = 0; y < 8; y++) for (let x = 0; x < 16; x++) { const l = x / 2, h = hash(x, y, 630); paper.lay(paper.area(box(l, y, l + 0.5, y + 1)), PANE, 0.07 + 0.07 * h); }
  // Two slanting bands of shine, each over a few panes. In a pane the band is a little to the side, as no two panes lie quite flat.
  for (const [x0, y0, wide, long] of [[2.9, 0.4, 0.34, 2.5], [7.1, 4.3, 0.26, 2.9]]) for (let y = Math.floor(y0); y < y0 + long; y++) for (let x = Math.floor(x0 * 2 - long); x <= x0 * 2 + 1; x++) {
    const l = x / 2, pane = paper.area(box(l + 0.02, y + 0.03, l + 0.48, y + 0.97)), off = 0.09 * (hash(mod(x, 16), y, 631) - 0.5), at = v => x0 + off - (v - y0) * 0.42, a = Math.max(y, y0), b = Math.min(y + 1, y0 + long), much = 0.6 + 0.4 * Math.sin(Math.PI * ((a + b) / 2 - y0) / long); if (b <= a) continue; // Fainter at both ends.
    paper.lay(paper.area([[at(a), a], [at(a) + wide, a], [at(b) + wide, b], [at(b), b]]), SHINE, 0.14 * much, pane).lay(paper.area([[at(a) + wide + 0.09, a], [at(a) + wide + 0.17, a], [at(b) + wide + 0.17, b], [at(b) + wide + 0.09, b]]), SHINE, 0.1 * much, pane);
  }
  for (let k = 0; k < 8; k++) { paper.lay(paper.area(box(k + 0.485, 0, k + 0.515, 8)), LEAD, 0.9); }
  for (let k = 0; k < 8; k++) for (const [l, t, r, b] of [[k, 0, k + 0.025, 8], [k + 0.975, 0, k + 1, 8], [0, k, 8, k + 0.025], [0, k + 0.975, 8, k + 1]]) paper.lay(paper.area(box(l, t, r, b)), LEAD);
}

// ---------------------------------------------------------------- To the files
const ways = { stone: GROUNDS.stone, silt: GROUNDS.silt, timber: GROUNDS.timber, hard, frame, wall, 'wall-built': boards, 'wall-stone': slabs, 'wall-brick': bricks }, painted = { 'wall-glass': [panes, 8], rubble: [rubble, 16], brass: [brass, 8], 'cold-iron': [coldIron, 8] };
export function draw(name) {
  let paper;
  if (ways[name]) paper = new Canvas(SIDE, SIDE, GROUND).cover(ways[name]);
  else { const [use, size] = painted[name]; paper = new Canvas(size * GROUND, size * GROUND, GROUND, { wrap: true }); use(paper); }
  let { width, height, data } = paper.picture();
  if (width < SIDE) { const big = Buffer.alloc(SIDE * SIDE * 4); for (let y = 0; y < SIDE; y++) for (let x = 0; x < SIDE; x += width) data.copy(big, (y * SIDE + x) * 4, (y % height) * width * 4, (y % height + 1) * width * 4); data = big; }
  const file = join(here, `ground-${name}.png`); writePng(file, { width: SIDE, height: SIDE, data }); say(`ground-${name}.png, ${(statSync(file).size / 1048576).toFixed(2)} MB`);
}
if (process.argv[1] && import.meta.url === pathToFileURL(process.argv[1]).href) { const asked = process.argv.slice(2); for (const name of asked.length ? asked : [...Object.keys(ways), ...Object.keys(painted)]) draw(name); }
