// What is laid along the edge of the ground: the pale line and the glints, crumbs, grass, roots, and fallen stones.
import { N, clamp, mix, light, blend, hash, noise, lift, area, pen, dot, curve } from './brush.mjs';
import { C, EDGE, PALE, UMBER_DARK, UMBER_PALE, STONE, deep, dug, letter, paint, pieces, rim, shine, turned, wash } from './cave.mjs';
import { facing } from './lamps.mjs';

export const above = p => p.s.ny < -0.5, below = p => p.s.ny > 0.5, FIRM = new Set(['stone', 'timber', 'built']), CUT = new Set(['stone', 'timber']); // CUT: natural Firm ground, with chips and corners.
export const grains = [];

/** Firm ground has an unbroken pale line on its tops, and nowhere else. */
export function topLine() { for (const p of pieces) if (FIRM.has(p.style) && above(p)) { pen([p[0], p[1]], 3.6); lift((i, a) => { rim[i] = Math.max(rim[i], a); }); } }
/**
 * On ceilings and sides natural Firm ground has short separate glints instead, where an edge faces a lamp. A glint never runs through
 * a corner, or it would draw the steps of the Blocks. Loose ground has none, nor has a built wall: nothing on it is chipped.
 */
export function glints() {
  for (const run of runs()) {
    const { s, line, from, to } = run; if (!CUT.has(run.style) || s.ny < -0.5 || dug(...s.air)) continue;
    const h = k => hash(s.x * 20 + s.dx * 3, s.y * 20 + s.dy * 3, 300 + k), long = Math.min(to - from - 0.1, 0.3 + 0.5 * h(0)); if (long < 0.24 || h(1) < 0.2) continue;
    const start = from + 0.05 + (to - from - 0.1 - long) * h(2), part = cut(line, s, start, start + long); if (part.length < 2) continue;
    const mid = part[part.length >> 1], much = facing(...mid, s.nx, s.ny); if (much < 0.12) continue;
    pen(part, t => 0.6 + 2.2 * Math.sin(Math.PI * t) ** 0.6); lift((i, a) => { rim[i] = Math.max(rim[i], a * clamp(0.45 + much)); shine.add(i, C.edge, 0.07 * a); });
  }
}
/** Lays the lines down. Call it after everything that lies under them. */
export function drawLines() { for (let i = 0; i < N; i++) if (rim[i] > 0) { paint.put(i, EDGE, rim[i]); shine.add(i, C.edge, 0.03 * rim[i]); deep[i] *= 1 - rim[i]; } }

/** The drawn edge again, one run for each step of the true edge: its line, and between which distances along the step no corner is near. */
function runs() {
  const all = []; let last = null;
  for (const p of pieces) {
    if (last?.s !== p.s) { last = { s: p.s, style: p.style, line: [p[0]] }; all.push(last); }
    last.line.push(p[1]);
  }
  for (const r of all) { r.from = turned(p0(r.s), r.s) ? 0.12 : 0; r.to = r.s.long - (turned(r.s, p1(r.s)) ? 0.12 : 0); }
  return all;
}
const p0 = s => s.before ?? s, p1 = s => s.after ?? s;
/** The part of a line between two distances along its step. */
function cut(line, s, from, to) {
  const ux = s.dx / s.long, uy = s.dy / s.long, at = ([x, y]) => (x - s.x) * ux + (y - s.y) * uy, out = [];
  for (let i = 0; i + 1 < line.length; i++) {
    const a = at(line[i]), b = at(line[i + 1]); if (b <= a) continue;
    const l = Math.max(a, from), r = Math.min(b, to); if (r <= l) continue;
    const q = t => [mix(line[i][0], line[i + 1][0], (t - a) / (b - a)), mix(line[i][1], line[i + 1][1], (t - a) / (b - a))];
    if (!out.length) out.push(q(l)); out.push(q(mix(l, r, 0.5)), q(r));
  }
  return out;
}

/** Loose ground has no line: dots of light on top, crumbs below. */
export function crumbs(air) {
  for (const p of pieces) {
    if (FIRM.has(p.style)) continue;
    const [[ax, ay], [bx, by]] = p, h = k => hash(ax * 113, ay * 127, 160 + k), long = Math.hypot(bx - ax, by - ay);
    if (above(p) && p.style !== 'rubble' && h(0) > 0.38) { pen([[ax, ay + 0.02], [mix(ax, bx, 0.62), mix(ay, by, 0.62) + 0.02]], 2.4); wash(UMBER_PALE, 0.85); }
    if (!above(p) && long < 0.3) {
      const under = below(p), many = under ? (p.style === 'rubble' ? 3 : 2) : 1;
      for (let k = 0; k < many; k++) if (h(k + 3) > (under ? 0.25 : 0.6)) { const t = h(k + 6), out = 0.07 * h(k + 9), r = 0.012 + 0.03 * h(k + 12) ** 2; dot(mix(ax, bx, t) + p.s.nx * out, mix(ay, by, t) + p.s.ny * out, r); wash(blend(UMBER_DARK, UMBER_PALE, h(k + 15) * 0.8), 1); }
      if (under && h(20) > 0.94) grains.push([ax, ay + 0.15 + 0.9 * h(21), 0.013 + 0.012 * h(22)]);
    }
  }
  for (const [x, y, r] of grains) { dot(x, y, r); wash(UMBER_PALE, 0.9, air); }
}

/** One tuft: a few blades from one place. */
export function blade(x, y, tall, lean, lit) {
  pen([[x, y + 0.03], [x + lean * 0.4, y - tall * 0.6], [x + lean * 1.4, y - tall]], q => 2.8 * (1 - q) + 0.5); wash(blend(C.verdigris, C.ink, 0.78), 1);
  if (lit) { pen([[x + lean * 0.4, y - tall * 0.6], [x + lean * 1.4, y - tall]], 1); wash(PALE, 0.35); }
}
/** Grass on natural ground that has a floor, and roots and drips under stone. */
export function grass() {
  for (const p of pieces) {
    const [[ax, ay], [bx, by]] = p, long = Math.hypot(bx - ax, by - ay);
    if (above(p) && (p.style === 'stone' || p.style === 'silt')) for (let k = 0; k < long * 13; k++) {
      const t = (k + hash(ax * 70 + k, ay * 60, 170)) / (long * 13), x = mix(ax, bx, t), y = mix(ay, by, t), clump = noise(x * 0.9, y, 172) + foot(x, y); if (clump < 0.02) continue;
      blade(x, y, (0.06 + 0.2 * Math.min(clump, 0.9)) * (0.6 + 0.8 * hash(ax * 70 + k, ay * 60, 171)), 0.09 * (hash(ax * 70 + k, ay * 60, 173) - 0.35), k % 3 === 0);
    }
    if (below(p) && p.style === 'stone') for (let k = 0; k < 2; k++) {
      const h = q => hash(ax * 80 + k, ay * 75, 180 + q); if (h(0) < 0.62) continue;
      const x = mix(ax, bx, h(1)), y = mix(ay, by, h(1)), tall = 0.18 + 0.75 * h(2) ** 2;
      pen(Array.from({ length: 7 }, (_, q) => [x + 0.09 * noise(x * 3, q * 0.5, 185) * q / 6, y - 0.03 + tall * q / 6]), q => 2.6 * (1 - q * 0.8)); wash(blend(C.ink, C.mid, 0.25), 1);
      if (h(3) > 0.6) { dot(x + 0.09 * noise(x * 3, 3, 185), y + tall, 0.022); wash(PALE, 0.7); }
    }
  }
}
// The foot of each step: where a floor of stone meets a wall of stone.
const feet = [];
export function findFeet(rounds) {
  for (const r of rounds) r.forEach((s, i) => { s.before = r[(i + r.length - 1) % r.length]; s.after = r[(i + 1) % r.length]; });
  for (const r of rounds) for (const s of r) if (s.ny < -0.9 && CUT.has(s.body)) for (const [way, to, x] of [[-1, s.before, s.x], [1, s.after, s.x + s.dx]]) if (Math.abs(to.nx) === 1 && CUT.has(to.body) && turned(...(way < 0 ? [to, s] : [s, to])) < -0.9 && letter(Math.floor(x - way * 0.5), Math.floor(s.y - 0.5)) !== 'b') feet.push([x, s.y, -way, s.body]);
}
const foot = (x, y) => feet.reduce((m, [fx, fy, way]) => Math.max(m, Math.abs(y - fy) < 0.2 && (x - fx) * way > -0.05 ? 0.75 * (1 - Math.abs(x - fx) / 0.8) : 0), 0);
/** The same at the foot of timber: a splinter, lying flat. */
function splinter(fx, fy, way, k) {
  const h = q => hash(fx * 9 + way, fy * 9 + k, 225 + q), x = fx + way * (0.12 + 0.2 * k + 0.08 * h(1)), long = 0.05 + 0.06 * h(2), lean = 0.05 * (h(3) - 0.5), y = fy - 0.035; if (k > 3) return; const line = [[x - long, y - lean], [x + long, y + lean]];
  pen(line, t => 5.5 - 3 * t); wash(C.abyss, 0.8); pen(line, t => 3.2 - 2 * t); wash(light(k % 2 ? '#8f8168' : '#66593f'), 1);
}
/** A few chips that fell off the step and lie at its foot. Low enough that nobody seems to stand in them. */
export function fallen() {
  for (const [fx, fy, way, body] of feet) for (let k = 0; k < 5; k++) {
    if (body === 'timber') { splinter(fx, fy, way, k); continue; }
    const h = q => hash(fx * 9 + way, fy * 9 + k, 220 + q), r = 0.034 + 0.03 * h(0) * (1 - k / 7), x = fx + way * (0.07 + 0.62 * (k / 5) ** 1.3 + 0.05 * h(1)), y = fy - r * 0.7;
    const ring = (q, dx = 0, dy = 0) => curve(Array.from({ length: 5 }, (_, i) => { const a = i / 5 * Math.PI * 2 + 6 * h(2), w = r * q * (0.85 + 0.3 * h(3 + i)); return [x + dx + Math.cos(a) * w * 1.25, y + dy + Math.sin(a) * w]; }), 2, true);
    area([ring(1.25)]); wash(C.abyss, 0.7); area([ring(1)]); wash(blend(STONE[0], UMBER_DARK, 0.4), 1); area([ring(0.72, -0.1 * r, -0.28 * r)]); wash(blend(STONE[1], PALE, 0.5), 1);
  }
}
