// The chosen way: the outline of way A, and inside it large drawings that repeat every 16 Blocks (grounds.mjs), with the stonework of way B.
// Everything here depends only on a Block and those close to it. Digging one Block changes nothing further away.
import { B, W, N, mix, smooth, blend, hash, noise, lift, area, nearest, pen, curve } from './brush.mjs';
import { C, TEST, EDGE, PALE, STONE, UMBER, UMBER_DARK, UMBER_PALE, borders, cover, deep, dug, each, edge, fill, ground, inBuilt, inStone, kind, paint, pieces, say, wash } from './cave.mjs';
import { air } from './behind.mjs';
import { boards, cracks, dressed, ore } from './made.mjs';
import { above, crumbs, drawLines, fallen, findFeet, glints, grass, topLine } from './trim.mjs';
import { drawn, material } from './way-a.mjs';
import { SIZE, readGround } from './grounds.mjs';

const KINDS = ['stone', 'timber', 'silt', 'rubble'], natural = k => k && k !== 'built', mod = v => ((v % SIZE) + SIZE) % SIZE;

/** What the ground is at a place. The harder kind lies over the softer one with a ragged edge, and never the other way round. */
const FIRM = new Set(['stone', 'timber']);
const lies = (x, y, far) => { const own = kind(Math.floor(x), Math.floor(y)); if (TEST && natural(own)) return own; const k = material(x, y, far); return FIRM.has(own) && !FIRM.has(k) ? own : k; };

export function shape() {
  const rounds = borders(kind); findFeet(rounds);
  // The body of rubble fills up to its top. On its sides it lies a little inside, and the stones stick out of it.
  const bodies = rounds.map(r => drawn(r, { round: 0.28, inset: 0.03, top: 0.005, wander: 0.06 }));
  for (const r of bodies) r.forEach((p, i) => { const q = r[(i + 1) % r.length]; pieces.push(Object.assign([p.at, q.at], { s: p.s, style: q.style === 'rubble' ? 'rubble' : p.style })); });
  fill(ground, bodies.map(r => r.map(p => p.at)));
  Object.assign(edge, nearest(pieces, 2.4));
  each((x, y, c) => { if (c === 'B') fill(inBuilt, [[[x, y], [x + 1, y], [x + 1, y + 1], [x, y + 1]]]); });
  say(`${bodies.length} bodies, ${pieces.length} pieces of edge`);
}

/** How much of a pixel is silt, or the wall of a tunnel that was dug through it. */
export const silty = new Float32Array(N);
export function body() {
  const read = { stone: readGround('stone'), timber: readGround('timber'), silt: readGround('silt') };
  const mixed = new Set(); each((x, y) => { const all = new Set(); for (let j = -1; j <= 1; j++) for (let i = -1; i <= 1; i++) { const k = kind(x + i, y + j); if (natural(k)) all.add(k); } if (all.size > 1) mixed.add(x + y * 32); });
  const main = new Uint8Array(N), share = Object.fromEntries(KINDS.map(k => [k, new Float32Array(N)]));
  for (let i = 0; i < N; i++) {
    if (ground[i] <= 0) continue;
    const px = i % W, py = Math.floor(i / W), x = (px + 0.5) / B, y = (py + 0.5) / B, far = ground[i] >= 1 ? edge.far[i] : 0;
    deep[i] = smooth(0.3, 1.5, far + 0.16 * noise(x * 1.3, y * 1.3, 80));
    const part = [0, 0, 0, 0];
    if (mixed.has(Math.floor(x) + Math.floor(y) * 32)) for (const [a, b] of [[-1, -1], [1, -1], [-1, 1], [1, 1]]) part[KINDS.indexOf(lies(x + a / 4 / B, y + b / 4 / B, far))] += 0.25; else part[KINDS.indexOf(lies(x, y, 0))] = 1;
    const c = [0, 0, 0]; let most = 0;
    part.forEach((much, k) => { if (!much) return; if (much > part[most]) most = k; const name = KINDS[k], q = read[name]?.(px, py) ?? grit(px, py, i); share[name][i] = much; for (let z = 0; z < 3; z++) c[z] += q[z] * much; });
    main[i] = most; inStone[i] = part[0]; paint.put(i, c, ground[i]);
  }
  const loose = Float32Array.from(share.silt, (v, i) => v * ground[i] * (1 - inBuilt[i]));
  for (let i = 0; i < N; i++) { const x = (i % W + 0.5) / B, cx = Math.floor(x), cy = Math.floor(i / W / B); silty[i] = Math.max(share.silt[i] * ground[i], dug(cx, cy) ? (1 - ground[i]) * (dug(cx - 1, cy) ? 1 : smooth(0, 0.5, x - cx)) : 0); }
  // Grit in the silt.
  each((x, y) => { if (kind(x, y) === 'silt') for (let k = 0; k < 9; k++) { const h = q => hash(x * 30 + k, y * 30, 85 + q), u = x + h(0), v = y + h(1), r = 0.01 + 0.03 * h(2) ** 3; pen([[u, v], [u + r * 1.6, v + r * 0.4]], r * 2 * B); wash(h(3) < 0.55 ? UMBER_PALE : C.abyss, 0.45, loose); } });
  heap(Float32Array.from(share.rubble, (v, i) => ground[i] > 0 ? mix(1, v, ground[i]) : 1));
  // A dark crack where two kinds of ground meet.
  for (let i = 2 * W; i < N - 2 * W; i++) if (ground[i] >= 1 && !inBuilt[i] && [2, -2, 2 * W, -2 * W].some(o => ground[i + o] >= 1 && main[i + o] !== main[i])) paint.put(i, C.abyss, 0.72);
  const vein = []; each((x, y, c) => { if (c === 'v') vein.push([x, y]); }); ore(vein);
  say('the ground');
  boards(); dressed(); cracks();
  strokes(share);
  // Loose tops have a dotted pale rim, rubble too: it shows where your feet are.
  for (const p of pieces) if (p.style === 'rubble' && above(p)) { const [[ax, ay], [bx, by]] = p; if (hash(ax * 113, ay * 127, 160) > 0.5) { pen([[ax, ay + 0.02], [mix(ax, bx, 0.7), mix(ay, by, 0.7) + 0.02]], 2.2); wash(UMBER_PALE, 0.7); } }
  topLine(); glints(); drawLines(); crumbs(air); grass(); fallen();
  say('edges, grass and crumbs');
}

/** Short pen strokes from the edge inwards: slanting on stone, along the grain on timber. */
function strokes(share) {
  for (const p of pieces) {
    if (p.style !== 'stone' && p.style !== 'timber') continue;
    const wood = p.style === 'timber', [[ax, ay], [bx, by]] = p, long = Math.hypot(bx - ax, by - ay), nx = (by - ay) / long, ny = -(bx - ax) / long; if (!(long > 0) || wood && Math.abs(nx) < 0.5) continue;
    for (let k = 0; k < long * 7; k++) { const h = q => hash(ax * 90 + k, ay * 70, 150 + q), t = (k + h(0)) / (long * 7), deepen = 0.07 + 0.2 * h(1) ** 2, x = mix(ax, bx, t) - nx * 0.05, y = mix(ay, by, t) - ny * 0.05; if (h(2) < 0.45) continue; pen([[x, y], [x - nx * deepen + (wood ? 0 : 0.03), y - ny * deepen]], q => 1.9 * (1 - q)); wash(wood ? C.abyss : EDGE, wood ? 0.6 : 0.26, share[p.style]); }
  }
}

// ---------------------------------------------------------------- Rubble
const GAP = blend(C.abyss, UMBER_DARK, 0.35), GRIT = blend(UMBER_DARK, STONE[1], 0.45);
/** What lies between the stones: packed grit at a top, so that nobody floats over a gap, and darkness further in. */
function grit(px, py, i) {
  const p = pieces[edge.who[i]], top = p && above(p) ? 1 - smooth(0.06, 0.3, edge.far[i]) : 0, speck = hash(px >> 1, py >> 1, 88);
  return blend(GAP, GRIT, top * (0.55 + 0.45 * speck));
}
/** Every stone that rubble can have, for 16 x 16 Blocks of World. Its place depends on nothing: no Block that is dug or filled moves one. */
const LARGE = (() => {
  const all = [];
  [[0.38, 900], [0.29, 1400], [0.21, 2200]].forEach(([size, tries], m) => { for (let n = 0; n < tries; n++) { const h = q => hash(n, m, 90 + q), r = size * (0.88 + 0.24 * h(0)), x = SIZE * h(1), y = SIZE * h(2); if (!all.some(b => { const dx = mod(b.x - x + 8) - 8, dy = mod(b.y - y + 8) - 8; return Math.hypot(dx, dy) < (b.r + r) * 0.98; })) all.push({ x, y, r, n: all.length }); } });
  return all;
})();
/** The small stones of one Block. They keep inside it, reach its top, and are seen where no large stone lies over them. */
function small(cx, cy) {
  const all = [], h = (n, q) => hash(mod(cx) * 50 + n, mod(cy), 700 + q);
  // Along the top they lie side by side, each of its own size, or they would look like a string of beads.
  const wide = Array.from({ length: 3 + Math.floor(2 * h(9, 0)) }, (_, n) => 0.35 + h(n, 0) ** 1.4), sum = wide.reduce((a, b) => a + b); let at = 0;
  wide.forEach((w, n) => { const r = w / sum / 2; all.push({ x: cx + at + r, y: cy + Math.min(r, 0.24) * 0.93 + 0.025 * h(n, 2), r: Math.min(r, 0.24) * 1.02, n: Math.floor(h(n, 3) * 8) }); at += r * 2; });
  for (const [size, tries] of [[0.3, 14], [0.2, 16], [0.13, 30], [0.08, 40]]) for (let n = 0; n < tries; n++) { const q = n + size * 5000, r = size * (0.85 + 0.3 * h(q, 0)), x = cx + mix(r * 0.8, 1 - r * 0.8, h(q, 1)), y = cy + mix(r, 1 - r * 0.8, h(q, 2)); if (!all.some(b => Math.hypot(b.x - x, b.y - y) < (b.r + r) * 0.96)) all.push({ x, y, r, n: Math.floor(h(q, 3) * 8) }); }
  return all;
}
function heap(where) {
  each((x, y) => { if (kind(x, y) === 'rubble') for (const s of small(x, y)) pebble(s, where); });
  // A large stone lies across several Blocks. It is there as long as all of them are; dig one, and it falls out and shows the small ones.
  for (const s of LARGE) for (const i of [0, SIZE]) for (const j of [0, SIZE]) {
    const x = s.x + i, y = s.y + j, on = (q, a) => kind(Math.floor(x + Math.cos(a) * q), Math.floor(y + Math.sin(a) * q)), around = Array.from({ length: 12 }, (_, k) => k * Math.PI / 6);
    if (around.some(a => on(s.r * 0.6, a) === 'rubble') && around.every(a => natural(on(s.r - 0.06 * Math.abs(Math.cos(a)) - (Math.sin(a) < 0 ? 0.01 : 0.06) * Math.abs(Math.sin(a)), a)))) pebble({ ...s, x, y }, where);
  }
}
/** One round stone, one of eight drawings: a dark outline, a body, and a face that turns to the light. */
function pebble({ x, y, r, n }, where) {
  const form = n % 8, ring = (k = 1, dx = 0, dy = 0) => curve(Array.from({ length: 7 }, (_, i) => { const a = i / 7 * Math.PI * 2 + form, q = r * k * (0.84 + 0.22 * hash(form, i, 98)); return [x + dx * r + Math.cos(a) * q * 1.05, y + dy * r + Math.sin(a) * q * 0.95]; }), 3, true);
  const c = blend(blend(UMBER, STONE[1], 0.62), UMBER_PALE, 0.12 + 0.4 * hash(n, 1, 99));
  area([ring()]); lift((i, a) => { paint.put(i, C.abyss, 0.95 * a * where[i]); cover[i] = Math.max(cover[i], a * where[i]); });
  area([ring(0.93)]); wash(blend(c, UMBER_DARK, 0.62), 1, where);
  area([ring(0.74, -0.08, -0.14)]); wash(c, 1, where);
  if (r > 0.12) { const top = ring(0.8, -0.05, -0.08).filter(([, v]) => v < y - r * 0.3).sort((p, q) => p[0] - q[0]); if (top.length > 3) { pen(top, t => 2 * Math.sin(Math.PI * t)); wash(PALE, 0.35, where); } }
}
