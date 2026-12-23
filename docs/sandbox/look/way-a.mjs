// Way A: Blocks of one body, whatever they are made of, get one drawn edge, and one large drawing lies across them.
import { B, W, N, clamp, mix, smooth, blend, hash, noise, hills, lift, area, pen, curve, nearest } from './brush.mjs';
import { C, EDGE, PALE, STONE, UMBER, UMBER_DARK, UMBER_PALE, around, borders, cover, deep, dug, each, edge, fill, ground, inBuilt, inStone, kind, paint, pieces, say, turned, wash } from './cave.mjs';
import { air } from './behind.mjs';
import { boards, cracks, dressed, ore } from './made.mjs';
import { CUT, crumbs, drawLines, fallen, findFeet, glints, grass, topLine } from './trim.mjs';

const solid = (x, y) => !!kind(x, y);

// ---------------------------------------------------------------- The drawn edge
const LOOSE_ROUND = 0.28; // A corner of radius r is cut back by 0.41 r, and the edge may stray 0.12.
/** How the body of rubble lies inside the true edge: its corners, how far in it lies on a side and on a top, and how much it wanders. */
const RUBBLE = { round: 0.34, inset: 0.13, top: 0.13, wander: 0.09 };
export const styleOf = s => s.body === 'built' ? 'built' : dug(...s.air) ? 'dug' : s.body;
/** Draws one round by hand: chips for stone, soft for loose, straight for built, scooped where a player dug. */
export function drawn(round, rubble = RUBBLE) {
  const points = [], n = round.length;
  for (let i = 0; i < n; i++) {
    const s = round[i], before = round[(i + n - 1) % n], after = round[(i + 1) % n], style = styleOf(s), top = s.ny < -0.5, long = s.long, ux = s.dx / long, uy = s.dy / long;
    const turnIn = turned(before, s), turnOut = turned(s, after), back = style === 'rubble' ? (top ? rubble.top : rubble.inset) : 0; // The stones of rubble stick out of its edge instead.
    const put = (d, off, soft) => points.push({ at: [s.x + ux * d + s.nx * (off - back), s.y + uy * d + s.ny * (off - back)], s, style, soft }), h = k => hash(s.x * 2 + s.dx, s.y * 2 + s.dy, Math.round(s.nx * 3 + s.ny * 5) + 20 + k * 31);
    if (style === 'built') { if (turnIn) put(0, 0); if (turnOut) put(long, 0); continue; }
    if (CUT.has(style)) {
      const free = styleOf(before) === style, next = styleOf(after) === style, cutOff = (turn, q) => Math.abs(turn) < 0.75 ? 0.05 : turn > 0 ? 0.09 + 0.08 * h(q) : 0.06;
      if (!free) put(0, 0); else if (turnIn) put(cutOff(turnIn, 1), 0);
      const much = top ? 0.034 : 0.085;
      // Timber breaks along its grain: straight, with a square notch where the end of a beam is missing.
      if (style === 'timber') { const t = 0.25 + 0.3 * h(3), deepen = top ? -0.04 : -0.1; put(t * long, 0.02 * h(5)); if (h(4) > 0.35) { put(t * long + 0.01, deepen); put((t + 0.16 + 0.12 * h(6)) * long, deepen * 0.9); put((t + 0.17 + 0.12 * h(6)) * long, 0.01); } }
      else      for (const [k, t] of long > 1.1 ? [[3, 0.24], [4, 0.5], [9, 0.76]] : [[3, 0.3], [4, 0.68]]) if (h(k) > 0.22) put((t + (h(k + 2) - 0.5) * 0.22) * long, (h(k + 4) * 2 - 1) * much);
      if (!next) put(long, 0);
      else if (turnOut > 0.75 && s.ny < -0.9 && h(8) > 0.3) { put(long - 0.17, 0); put(long - 0.09, -0.065); } // A chip out of the corner of a step.
      else if (turnOut) put(long - cutOff(turnOut, 2), 0);
      continue;
    }
    const r = style === 'rubble' ? rubble.round : LOOSE_ROUND, from = turnIn && !CUT.has(styleOf(before)) ? r : 0, to = turnOut ? 1 - r : 1;
    const wander = t => {
      const px = s.x + s.dx * t, py = s.y + s.dy * t, ends = Math.min(1, (turnIn ? t - from : 1) / 0.2, (turnOut ? to - t : 1) / 0.2);
      if (style === 'dug') { const along = (px + py) * 1.7 + 0.3 * noise(px * 0.7, py * 0.7, 5), bite = Math.sin(Math.PI * (along - Math.floor(along))); return (top ? -0.045 : -0.1) * bite * Math.max(0.3, ends) + (top ? 0.005 : 0.02); }
      return noise(px * 1.1 + 3, py * 1.1, 9) * (top ? 0.045 : style === 'rubble' ? rubble.wander : 0.09) * Math.max(0, ends);
    };
    for (let t = from; t < to - 0.01; t += 0.1) put(t, wander(t), true);
    if (turnOut && CUT.has(styleOf(after))) { put(to, 0, true); if (style === 'rubble') put(1, 0, true); }
    else if (turnOut && styleOf(after) === 'built') put(1, 0, true);
    else if (turnOut) { // A quarter round to the next step.
      const cx = s.x + s.dx * (1 - r) - s.nx * r * turnOut, cy = s.y + s.dy * (1 - r) - s.ny * r * turnOut;
      for (let k = 0; k <= 5; k++) { const a = k / 6 * Math.PI / 2; points.push({ at: [cx + (s.nx * Math.cos(a) * turnOut + s.dx * Math.sin(a)) * r - s.nx * back, cy + (s.ny * Math.cos(a) * turnOut + s.dy * Math.sin(a)) * r - s.ny * back], s, style, soft: true }); }
    }
  }
  return points;
}

// ---------------------------------------------------------------- What lies where inside
const natural = k => k && k !== 'built';
/** The kind of ground at a place. Two kinds do not meet in a straight line: the slabs of the stone end raggedly. At the surface the border is exact. */
export function material(x, y, far) {
  const i = Math.floor(x), j = Math.floor(y), much = smooth(0.1, 0.6, far), bed = Math.floor(y * 2.6 + 0.3 * noise(x * 1.1, 3, 74)), post = Math.floor(x * 1.9 + 0.3 * noise(y, 5, 74));
  const k = kind(Math.floor(x + much * (0.62 * (hash(bed, i, 75) - 0.5) + 0.12 * noise(x * 2, y * 2.4, 76))), Math.floor(y + much * (0.4 * (hash(post, j, 77) - 0.5) + 0.1 * noise(x * 2.4, y * 2, 78))));
  if (natural(k)) return k;
  const own = kind(i, j); if (natural(own)) return own;
  let best = 'stone', near = 9;
  for (const [u, v] of around) { const q = kind(i + u, j + v); if (!natural(q)) continue; const d = u > 0 ? i + 1 - x : u < 0 ? x - i : v > 0 ? j + 1 - y : y - j; if (d < near) { near = d; best = q; } }
  return best;
}
export function shape() {
  const rounds = borders(kind); findFeet(rounds);
  const bodies = rounds.map(r => drawn(r));
  for (const r of bodies) r.forEach((p, i) => { const q = r[(i + 1) % r.length]; pieces.push(Object.assign([p.at, q.at], { s: p.s, style: q.style === 'rubble' ? 'rubble' : p.style })); });
  fill(ground, bodies.map(r => r.map(p => p.at)));
  Object.assign(edge, nearest(pieces, 2.4));
  each((x, y, c) => { if (c === 'B') fill(inBuilt, [[[x, y], [x + 1, y], [x + 1, y + 1], [x, y + 1]]]); });
  say(`${bodies.length} bodies, ${pieces.length} pieces of edge`);
}

// ---------------------------------------------------------------- What it is made of
const cutAt = (v, seed, much) => { let k = Math.floor(v); const at = q => q + (hash(q, seed, 77) - 0.5) * much; if (v < at(k)) k--; else if (v >= at(k + 1)) k++; return [k, v - at(k), at(k + 1) - v]; };
function stone(x, y) {
  // Beds that lean and bend, cut into slabs of 2 to 5 Blocks. Nothing here knows where a Block ends.
  const v = (y + 0.13 * x + 0.75 * hills(x * 0.13, y * 0.13, 60)) / 1.12, [bed, up, down] = cutAt(v, 1, 0.55);
  const u = (x + 0.32 * (up - 0.5) * (hash(bed, 5) < 0.5 ? 1 : -1) + 0.12 * noise(x, y * 1.7, 62)) / 3.1 + hash(bed, 9) * 5, [slab, left, right] = cutAt(u, bed + 40, 0.6);
  const joint = Math.min(up * 1.12, down * 1.12, left * 3.1, right * 3.1), press = 0.5 + 0.5 * noise(x * 0.8, y * 0.8, 64);
  const colour = blend(STONE[0], STONE[1], clamp(0.25 + 0.6 * hash(bed, slab, 65) + 0.22 * hills(x * 0.9 + y * 0.3, y * 2.1, 66)));
  const lip = Math.exp(-(((Math.min(up * 1.12, left * 3.1) - 0.075) / 0.03) ** 2)) * (0.35 + 0.65 * press), gap = 1 - smooth(0.012 + 0.03 * press, 0.035 + 0.035 * press, joint);
  return blend(blend(colour, EDGE, 0.26 * lip), C.abyss, 0.92 * gap);
}
function silt(x, y) {
  // Settled in water: each layer is pale where it begins and darkens downwards, and they swell and thin out. No lines, or it looks like planks.
  const v = (y + 0.95 * noise(x * 0.34, y * 0.3, 70) + 0.16 * noise(x * 1.1, y * 0.9, 71)) / 0.36, [layer, up, down] = cutAt(v, 3, 0.8), t = up / (up + down), tone = hash(layer, 8);
  const colour = blend(UMBER_DARK, UMBER, clamp(0.3 + 0.5 * tone + 0.34 * (0.5 - smooth(0, 1, t)) + 0.1 * hills(x * 2.6, y * 2.6, 73)));
  return blend(colour, UMBER_PALE, 0.24 * Math.exp(-(((t - 0.05) / 0.07) ** 2)) * clamp(0.5 + noise(x * 0.6, layer * 3.1, 72)));
}
const GAP = blend(C.abyss, UMBER_DARK, 0.35);
export function body() {
  const mixed = new Set(); each((x, y) => { const all = new Set(); for (let j = -1; j <= 1; j++) for (let i = -1; i <= 1; i++) { const k = kind(x + i, y + j); if (natural(k)) all.add(k); } if (all.size > 1) mixed.add(x + y * 32); });
  const loose = new Float32Array(N), rock = new Float32Array(N);
  for (let i = 0; i < N; i++) {
    if (ground[i] <= 0) continue;
    const x = (i % W + 0.5) / B, y = (Math.floor(i / W) + 0.5) / B, far = ground[i] >= 1 ? edge.far[i] : 0;
    deep[i] = smooth(0.3, 1.5, far + 0.16 * noise(x * 1.3, y * 1.3, 80));
    let f, other;
    if (mixed.has(Math.floor(x) + Math.floor(y) * 32)) { let s = 0; for (const [a, b] of [[-1, -1], [1, -1], [-1, 1], [1, 1]]) { const k = material(x + a / 4 / B, y + b / 4 / B, far); if (k === 'stone') s++; else other = k; } f = s / 4; }
    else { const k = material(x, y, 0); f = k === 'stone' ? 1 : 0; other = k; }
    inStone[i] = f; loose[i] = ground[i] * (1 - f) * (1 - inBuilt[i]); rock[i] = ground[i] * f * (1 - inBuilt[i]);
    let c = f > 0 ? stone(x, y) : null;
    if (f < 1) { const l = other === 'silt' ? silt(x, y) : GAP; c = c ? blend(l, c, f) : l; }
    paint.put(i, c, ground[i]);
  }
  // A dark seam where two kinds of ground meet.
  for (let i = 2 * W; i < N - 2 * W; i++) if (ground[i] >= 1 && !inBuilt[i]) { const a = Math.max(inStone[i], inStone[i - 2], inStone[i + 2], inStone[i - 2 * W], inStone[i + 2 * W]), b = Math.min(inStone[i], inStone[i - 2], inStone[i + 2], inStone[i - 2 * W], inStone[i + 2 * W]); if (a - b > 0.4) paint.put(i, C.abyss, 0.72); }
  // Grit in the silt.
  each((x, y) => { if (kind(x, y) === 'silt') for (let k = 0; k < 9; k++) { const h = q => hash(x * 30 + k, y * 30, 85 + q), u = x + h(0), v = y + h(1), r = 0.01 + 0.03 * h(2) ** 3; pen([[u, v], [u + r * 1.6, v + r * 0.4]], r * 2 * B); wash(h(3) < 0.55 ? UMBER_PALE : C.abyss, 0.45, loose); } });
  heap();
  const vein = []; each((x, y, c) => { if (c === 'v') vein.push([x, y]); }); ore(vein);
  say('the ground');
  boards(); dressed(); cracks();
  // Short pen strokes from the edge of the stone inwards, as in the drawings of the hall.
  for (const p of pieces) {
    if (p.style !== 'stone') continue;
    const [[ax, ay], [bx, by]] = p, long = Math.hypot(bx - ax, by - ay), nx = (by - ay) / long, ny = -(bx - ax) / long;
    for (let k = 0; k < long * 7; k++) { const t = (k + hash(ax * 90 + k, ay * 70, 150)) / (long * 7), deepen = 0.07 + 0.2 * hash(ax * 90 + k, ay * 70, 151) ** 2, x = mix(ax, bx, t) - nx * 0.05, y = mix(ay, by, t) - ny * 0.05; if (hash(ax * 90 + k, ay * 70, 152) < 0.45) continue; pen([[x, y], [x - nx * deepen + 0.03, y - ny * deepen]], q => 1.9 * (1 - q)); wash(EDGE, 0.26, rock); }
  }
  topLine(); glints(); drawLines(); crumbs(air); grass(); fallen();
  say('edges, grass and crumbs');
}

/** Rubble: round stones of mixed size with dark gaps. They, not the Blocks, make its edge, and single ones bite into the stone beside them. */
function heap() {
  const cells = [], isRubble = (x, y) => kind(Math.floor(x), Math.floor(y)) === 'rubble', balls = [];
  each((x, y) => { if (kind(x, y) === 'rubble') cells.push([x, y]); });
  const ring = (n, use) => Array.from({ length: n }, (_, k) => k * Math.PI * 2 / n).every(a => use(Math.cos(a), Math.sin(a)));
  for (const [size, tries] of [[0.36, 26], [0.25, 60], [0.16, 130], [0.09, 260]]) for (const [cx, cy] of cells) for (let n = 0; n < tries; n++) {
    const r = size * (0.85 + 0.3 * hash(n, cx * 40 + cy, 90)), x = cx + 1.3 * hash(n, cx * 40 + cy, 91 + size * 100) - 0.15, y = cy + 1.3 * hash(n, cx * 40 + cy, 95 + size * 100) - 0.15, at = (q, i, j) => [Math.floor(x + i * q), Math.floor(y + j * q)];
    // It may stick out of the true edge by at most 0.08.
    if (!ring(8, (i, j) => solid(...at(r - 0.075, i, j))) || material(x, y, edge.far[Math.floor(y * B) * W + Math.floor(x * B)]) !== 'rubble') continue;
    // Near the surface it keeps to its own Blocks, so that the edge still says exactly what holds a thread.
    const bites = !ring(8, (i, j) => { const k = kind(...at(r, i, j)); return !k || k === 'rubble'; }), shown = !ring(8, (i, j) => solid(...at(r + 0.2, i, j)));
    if (bites && shown && !ring(4, (i, j) => { const k = kind(...at(r * 0.85, i, j)); return !k || k === 'rubble'; })) continue;
    if (balls.some(b => Math.hypot(b.x - x, b.y - y) < (b.r + r) * 0.97 + 0.012)) continue;
    balls.push({ x, y, r, n: balls.length });
  }
  for (const b of balls) pebble(b);
}
/** One round stone: a dark outline, a body, and a face that turns to the light. */
export function pebble({ x, y, r, n }) {
  const ring = (k = 1, dx = 0, dy = 0) => curve(Array.from({ length: 7 }, (_, i) => { const a = i / 7 * Math.PI * 2 + n, q = r * k * (0.84 + 0.22 * hash(n, i, 98)); return [x + dx * r + Math.cos(a) * q * 1.05, y + dy * r + Math.sin(a) * q * 0.95]; }), 3, true);
  const c = blend(blend(UMBER, STONE[1], 0.45), UMBER_PALE, 0.15 + 0.4 * hash(n, 1, 99));
  area([ring()]); lift((i, a) => { paint.put(i, C.abyss, 0.95 * a); cover[i] = Math.max(cover[i], a); });
  area([ring(0.93)]); wash(blend(c, UMBER_DARK, 0.62), 1);
  area([ring(0.74, -0.08, -0.14)]); wash(c, 1);
  if (r > 0.12) { const top = ring(0.8, -0.05, -0.08).filter(([, v]) => v < y - r * 0.3).sort((p, q) => p[0] - q[0]); if (top.length > 3) { pen(top, t => 2 * Math.sin(Math.PI * t)); wash(PALE, 0.35); } }
}
