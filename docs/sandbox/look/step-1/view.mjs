// The view behind the World (#60), by the rules of look.md, "The view behind". Writes view-sky.png, view-city.png and so on, and view.json with where each lies.
//   node docs/sandbox/look/step-1/view.mjs [names]     all of them, or only some
// Places: x to the right, y down, 0 at the height of the street. Nothing in it is level for longer than a Block, nothing is ink, nothing has a pale line on top.
import { writeFileSync } from 'node:fs';
import { join } from 'node:path';
import { pathToFileURL } from 'node:url';
import { blend, clamp, curve, hash, light, mix, noise, smooth } from '../brush.mjs';
import { say } from '../cave.mjs';
import { Canvas, open, writePng } from './canvas.mjs';
import { here } from './list.mjs';
import { TAU, arc, times } from './things.mjs';

/** The only list. follows: 1 stays with the camera, 0 stays in the World. below: how many Blocks of the picture lie under the street. soft: in Blocks. */
export const VIEW = [
  { name: 'sky', follows: 1, wide: 25, high: 14, size: [4, 512] },
  { name: 'wave', follows: 0.97, wide: 60, high: 20, per: 24, below: 9, soft: 0.06, repeats: true },
  { name: 'clock-tower', follows: null, wide: 10, high: 16, per: 64, below: 1.5, soft: 0.034, middle: 7.5 }, { name: 'clock-hands', follows: null, wide: 2, high: 8, per: 64, below: 4, soft: 0.026, parts: [{ name: 'minute', x: 0.5, y: 4 }, { name: 'hour', x: 1.5, y: 4 }] },
  { name: 'city-far', follows: 0.85, wide: 40, high: 9, per: 48, below: 1, soft: 0.036, repeats: true },
  { name: 'city', follows: 0.7, wide: 48, high: 11, per: 64, below: 4, soft: 0.028, repeats: true }, { name: 'city-lights', follows: 0.7, wide: 48, high: 11, per: 32, below: 4, repeats: true },
  { name: 'roofs', follows: 0.45, wide: 64, high: 6, per: 64, below: 2, soft: 0.026, repeats: true }, { name: 'mist', follows: null, wide: 25, high: 8, size: [4, 256] },
  { name: 'cave-far', follows: 0.85, wide: 32, high: 16, per: 48, below: 0, soft: 0.036, repeats: 'both', cave: true }, { name: 'cave-near', follows: 0.6, wide: 32, high: 16, per: 64, below: 0, soft: 0.028, repeats: 'both', cave: true }
];
const C = Object.fromEntries(Object.entries({ top: '#22414b', low: '#6d989b', far: '#527f86', city: '#3f6c75', roofs: '#2f5862', mist: '#6d989b', wave: '#2c525d', foam: '#8fb6b5', clock: '#3b636c', face: '#b4c2b2', window: '#d8c78f', caveTop: '#2d4d56', caveLow: '#3a626b', caveFar: '#294a54', caveNear: '#1d3843' }).map(([k, v]) => [k, light(v)]));

// ---------------------------------------------------------------- One tower, from the foot up
const dice = seed => { let k = 0; return () => hash(seed, k++, 780); };
/** A part of a building: lighter at the left and towards the foot, where the mist is, with a faint edge on the left. */
function part(p, loop, c, { x, half, edge = 0.4 }) {
  const face = p.area(loop); p.lay(face, (u, v) => times(c, mix(1.09, 0.86, smooth(-0.9, 0.9, (u - x) / half)) * (1 + 0.05 * noise(u * 2.3, v * 1.1, 781)))); const m = loop.length;
  for (let i = 0; i < m; i++) { const [a, b] = [loop[i], loop[(i + 1) % m]], dy = b[1] - a[1], dx = b[0] - a[0]; if ((a[0] + b[0]) / 2 < x && Math.abs(dy) > Math.abs(dx) * 0.8) p.lay(p.line([a, b], 0.045), blend(c, C.mist, 0.75), edge, face); }
}
const tip = (x, y, w, h, bend = 0.34) => [...curve([[x - w, y], [x - w * bend * 1.5, y - h * 0.32], [x - w * 0.13, y - h * 0.82], [x, y - h]], 5), ...curve([[x, y - h], [x + w * 0.13, y - h * 0.82], [x + w * bend * 1.5, y - h * 0.32], [x + w, y]], 5).slice(1)];
/** A spire ends in a drop, as the flame of a lamp. */
const spire = (p, x, y, w, h, c) => { part(p, tip(x, y, w, h), c, { x, half: w }); const s = Math.max(0.035, w * 0.13); p.lay(p.area(curve([[x, y - h - s * 2.6], [x + s, y - h - s * 0.2], [x, y - h + s], [x - s, y - h - s * 0.2]], 5, true)), c); };
const lancet = (x, y, w, h) => [[x - w / 2, y], [x - w / 2, y - h * 0.6], ...curve([[x - w / 2, y - h * 0.6], [x - w * 0.34, y - h * 0.84], [x, y - h]], 3).slice(1), ...curve([[x, y - h], [x + w * 0.34, y - h * 0.84], [x + w / 2, y - h * 0.6]], 3).slice(1), [x + w / 2, y]];
/** kind: spire, lantern (a glass room under a needle), belfry (an open arch with a bell in it), broken, hall (a steep long roof). half: how wide at the foot. top: how high. */
function tower(p, x, kind, half, top, c, seed, windows, order) {
  const r = dice(seed), foot = 5, see = (y, w, many, tall) => { for (let k = 0; k < many; k++) { const u = x + (k - (many - 1) / 2) * w * 1.15 / many, wide = Math.min(0.17, w * 0.62 / many); windows.push({ x: u, y, w: wide, h: tall, order, c }); } };
  if (kind === 'hall') { // A steep hipped roof with a fleche on it.
    const eave = top * 0.42, w = half; part(p, [[x - w, foot], [x - w * 0.97, -eave], [x + w * 0.97, -eave], [x + w, foot]], c, { x, half: w }); part(p, curve([[x - w * 1.12, -eave + 0.06], [x - w * 0.55, -eave - (top - eave) * 0.42], [x - w * 0.12, -top * 0.98], [x + 0.02, -top], [x + w * 0.16, -top * 0.97], [x + w * 0.6, -eave - (top - eave) * 0.4], [x + w * 1.12, -eave + 0.06]], 4), times(c, 0.94), { x, half: w, edge: 0.55 }); spire(p, x + w * 0.05, -top * 0.93, 0.13, 0.85, times(c, 0.94)); for (const s of [-0.5, 0.45]) spire(p, x + s * w * 1.9, -eave * 0.9, 0.09, 0.62, c); see(-eave * 0.32, w * 1.5, 4, 0.42); return; }
  const tiers = kind === 'broken' ? 2 : 2 + (r() > 0.45 ? 1 : 0), body = top * (kind === 'spire' ? 0.62 : kind === 'broken' ? 0.98 : 0.66); let y = foot, w = half;
  for (let k = 0; k < tiers; k++) {
    const next = -body * [0.45 + 0.1 * r(), tiers === 2 ? 1 : 0.78, 1][k], last = k === tiers - 1, up = w * 0.95;
    if (kind === 'broken' && last) { const s = r() > 0.5 ? 1 : -1; part(p, [[x - w, y], [x - up, next + (s > 0 ? 0.1 : 1.25)], [x - up * 0.62, next + (s > 0 ? -0.2 : 0.85)], [x - up * 0.35, next + (s > 0 ? 0.35 : 0.95)], [x + up * 0.05, next + 0.42], [x + up * 0.3, next + (s > 0 ? 0.95 : 0.2)], [x + up * 0.66, next + (s > 0 ? 0.8 : -0.22)], [x + up, next + (s > 0 ? 1.3 : 0.12)], [x + w, y]], c, { x, half: w }); for (const [u, h] of [[-0.3, 0.55], [0.34, 0.42]]) p.lay(p.line([[x + u * w, next + 0.7], [x + u * w * 1.05, next + 0.35 - h]], 0.03), c); see(next + 1.75, w, 2, 0.36); return; }
    part(p, [[x - w, y], [x - up, next], [x + up, next], [x + w, y]], c, { x, half: w }); // The stage, and the sloped skirt under the next one.
    part(p, [[x - up, next + 0.3], [x - up * 1.22, next + 0.03], [x - up * 1.1, next - 0.07], [x, next - 0.14], [x + up * 1.1, next - 0.07], [x + up * 1.22, next + 0.03], [x + up, next + 0.3]], times(c, 0.96), { x, half: w });
    if (!last || kind === 'spire') for (const s of [-1, 1]) spire(p, x + s * up * 1.08, next + 0.02, Math.max(0.05, w * 0.15), 0.45 + 0.55 * w, c);
    const tall = Math.min(0.5, w * 0.75); see(next + 0.62 + tall * 0.6 + 0.3 * r(), w * 1.3, w > 0.5 ? 3 : w > 0.32 ? 2 : 1, tall); if (y < foot) for (const s of [-0.36, 0.36]) if (w > 0.42) p.lay(p.line([[x + s * w * 1.7, y - 0.15], [x + s * w * 1.66, next + 0.4]], 0.03), times(c, 0.86), 0.7);
    y = next - 0.05; w *= last ? 1 : 0.72;
  }
  const rest = top + y; // What is left for its head; y is negative here.
  if (kind === 'spire') spire(p, x, y, w * 1.02, rest, times(c, 0.95));
  if (kind === 'lantern') { const h = rest * 0.4, g = w * 0.78; for (const s of [-1, -0.33, 0.33, 1]) p.lay(p.line([[x + s * g, y + 0.05], [x + s * g * 0.86, y - h]], s % 1 ? 0.035 : 0.06), c); p.lay(p.area([[x - g, y], [x - g * 0.86, y - h], [x + g * 0.86, y - h], [x + g, y]]), times(c, 1.25), 0.62); windows.push({ x, y: y - h * 0.12, w: g * 0.62, h: h * 0.72, order, c, room: true }); part(p, curve([[x - g * 1.2, y - h + 0.05], [x - g * 0.6, y - h - 0.2], [x, y - h - 0.42], [x + g * 0.6, y - h - 0.2], [x + g * 1.2, y - h + 0.05]], 4), times(c, 0.95), { x, half: g }); spire(p, x, y - h - 0.25, g * 0.34, rest - h - 0.25, times(c, 0.95)); }
  if (kind === 'belfry') { const h = rest * 0.52, g = w * 0.98; const wall = [[x - g, y + 0.03], [x - g, y - h], [x, y - h - g * 0.35], [x + g, y - h], [x + g, y + 0.03]]; part(p, wall, c, { x, half: g }); p.cut(p.area(lancet(x, y, g * 1.12, h * 0.98)), 0.9); const b = g * 0.3, v = y - h * 0.24; p.lay(p.line([[x, v - b * 1.5], [x, y - h * 0.95]], 0.03), c).lay(p.area(curve([[x - b * 1.15, v], [x - b * 0.72, v - b * 0.7], [x - b * 0.5, v - b * 1.4], [x, v - b * 1.7], [x + b * 0.5, v - b * 1.4], [x + b * 0.72, v - b * 0.7], [x + b * 1.15, v], [x, v + b * 0.2]], 4, true)), c); spire(p, x, y - h + 0.06, g * 1.15, rest - h, times(c, 0.95)); for (const s of [-1, 1]) spire(p, x + s * g, y - h + 0.04, 0.07, 0.5, c); }
}
/** A thin arch that leaps from a high tower to a lower one. */
const leap = (p, [x0, y0], [x1, y1], c) => { const l = curve([[x0, y0], [mix(x0, x1, 0.4), mix(y0, y1, 0.16)], [mix(x0, x1, 0.8), mix(y0, y1, 0.58)], [x1, y1]], 6); p.lay(p.line(l, 0.07), c); p.lay(p.line(l.map(([x, y]) => [x, y + 0.2]), 0.03), c, 0.9); for (let k = 2; k < l.length - 1; k += 3) p.lay(p.line([l[k], [l[k][0], l[k][1] + 0.2]], 0.026), c, 0.9); };
/** The foot fades away, so that no lower end is ever seen. */
const foot = (p, q, from) => { for (let i = 0; i < p.a.length; i++) { const y = (Math.floor(i / p.wide) + 0.5) / p.per - p.oy / p.per, k = smooth(q.below, q.below - from, y); if (k < 1) { p.a[i] *= k; for (let c = 0; c < 3; c++) p.rgb[i * 3 + c] *= k; } } return p; };

// ---------------------------------------------------------------- The layers
/** Set out by hand: groups that lean together, and low gaps between them where the clock and the wave are seen. */
const CITY = [[13.9, 'spire', 0.4, 3.7], [3.1, 'spire', 0.52, 4.1], [21.4, 'hall', 1.15, 2.7], [26.3, 'lantern', 0.42, 4.2], [36.9, 'spire', 0.36, 3.3], [45.9, 'lantern', 0.4, 4.3], [9.6, 'hall', 1.05, 2.5], [18.9, 'lantern', 0.5, 5], [32.6, 'belfry', 0.62, 4.7], [41.6, 'broken', 0.66, 4.3], [5, 'spire', 0.78, 6.5], [15.9, 'belfry', 0.85, 6.3], [30, 'lantern', 0.8, 6.6], [39.3, 'spire', 0.7, 5.7], [44, 'spire', 0.74, 6.2], [7.4, 'lantern', 0.58, 5.2], [27.9, 'broken', 0.6, 4.9], [24, 'spire', 0.44, 3.4], [34.7, 'hall', 1, 2.3], [11.8, 'broken', 0.42, 2.9], [0.6, 'hall', 0.95, 2.8]];
let windows = [];
const lit = w => !w.room && w.y < -2 && hash(Math.round(w.x * 7), Math.round(w.y * 9), 782) < 0.2 || w.room && hash(Math.round(w.x * 7), 1, 783) < 0.5;
/** The great clock: a rose window whose hours are lamp flames in stone, as in the Bell's room. The ring at 0,-7.5 is 3.36 wide from its middle. */
const FACE = 3.36, dial = (a, k) => [Math.sin(a * TAU / 360) * FACE * k, -7.5 - Math.cos(a * TAU / 360) * FACE * k], ringOf = (k, x = 0, y = -7.5) => [...arc(x, y, FACE * k, FACE * k, 0, 1, k > 0.3 ? 90 : 26)];
const layers = {
  /** Dark water as tall as the sky, standing still. Its lips curl over to one side, and foam hangs from them in long threads. Everything in it comes again after 60 Blocks. */
  wave(q, p) {
    const P = q.wide, breakers = [[4, 10.4, 7.9, 6.2], [11.4, 8.5, 14.2, 6.7], [19.4, 9.8, 22.9, 6.1], [27, 8.1, 29.6, 6.5], [35.2, 10.7, 39.2, 6.1], [43, 8.4, 45.7, 6.7], [52.4, 9.7, 55.9, 6.2]];
    /** One breaker: up its long back out of the last trough, over the crest, down the lip to its tip, and back under it into the hollow. */
    const one = ([a, h, , t], [, , x0, h0]) => { const s = (h - t) / 4, up = h - h0, l = a - x0; return [[x0, -h0], [x0 + l * 0.3, -h0 - up * 0.2], [x0 + l * 0.66, -h0 - up * 0.5], [a - 0.35 * s, -h + 0.12 * s], [a + 0.35 * s, -h + 0.02 * s], [a + 1.15 * s, -h + 0.5 * s], [a + 1.62 * s, -h + 1.25 * s], [a + 1.74 * s, -h + 1.9 * s], [a + 1.4 * s, -h + 1.35 * s], [a + 1.0 * s, -h + 1.45 * s], [a + 0.82 * s, -h + 2.1 * s], [a + 1.05 * s, -h + 2.95 * s], [a + 1.75 * s, -h + 3.35 * s]]; };
    const last = breakers[breakers.length - 1], outline = [];
    for (const shift of [-P, 0, P]) breakers.forEach((b, i) => { const from = i ? breakers[i - 1] : [0, 0, last[2] - P, last[3]]; outline.push(...one(b, from).map(([x, y]) => [x + shift, y])); });
    // Three times round is drawn, and only the middle one is kept: so it joins itself.
    const crest = curve(outline, 7).filter(([x]) => x > -8 && x < P + 8), once = new Canvas((P + 16) * q.per, p.high, q.per, { x: 8, y: q.high - q.below }), body = once.area([...crest, [P + 9, 10], [-9, 10]]), W = C.wave;
    once.lay(body, (x, y) => times(W, mix(1.1, 0.88, smooth(-8, 1, y)) * (1 + 0.05 * noise(x * 0.5, y * 0.16, 788))));
    const wrapped = (n, use) => { for (const d of [-P, 0, P]) use(d); };
    // Long folds in the water, that run down and bend together.
    for (let k = 0; k < 150; k++) { const x = hash(k, 1, 790) * P, y = -9.4 + 5.5 * hash(k, 2, 790), long = 2 + 6 * hash(k, 3, 790), bend = (hash(k, 4, 790) - 0.3) * 1.6; wrapped(k, d => once.lay(once.line(curve([[x + d, y], [x + d + bend * 0.25, y + long * 0.4], [x + d + bend, y + long]], 8), t => (0.05 + 0.2 * hash(k, 5, 790)) * Math.sin(Math.PI * clamp(t, 0.02, 0.98))), k % 3 ? times(W, 0.78) : blend(W, C.foam, 0.28), 0.4, body)); }
    breakers.forEach(([a, h, , t], n) => wrapped(n, d => { const s = (h - t) / 4, x = a + d, at = pts => pts.map(([u, v]) => [x + u * s, -h + v * s]); if (x < -7 || x > P + 7) return;
      once.lay(once.halo(x + 0.35 * s, -h + 2.7 * s, 1.9 * s), times(W, 0.66), 0.75, body); once.lay(once.halo(x - 0.1 * s, -h + 0.75 * s, 1.5 * s), blend(W, C.foam, 0.25), 0.4, body); // Dark in the hollow, thin and lighter up in the lip.
      for (let k = 0; k < 9; k++) { const u = -0.9 + 0.28 * k; once.lay(once.line(curve(at([[u - 0.5, 1.5 + 0.2 * k], [u + 0.1, 0.55 + 0.04 * k], [1.0 + 0.05 * k, 0.75 + 0.05 * k], [1.5, 1.3]]), 6), v => 0.05 * s * Math.sin(Math.PI * clamp(v, 0.03, 0.97))), k % 2 ? times(W, 0.8) : blend(W, C.foam, 0.35), 0.35, body); }
      const edge = curve(at([[0.35, 0.02], [1.15, 0.5], [1.62, 1.25], [1.74, 1.9]]), 8); edge.forEach((v, i) => { if (!i) return; const w = edge[i - 1], steep = Math.abs(v[1] - w[1]) / Math.hypot(v[0] - w[0], v[1] - w[1]); once.lay(once.line([w, v], (0.06 + 0.12 * steep) * (0.7 + 0.5 * hash(n, i, 798))), C.foam, 0.62 * smooth(0.35, 0.85, steep)); }); // Foam only where it is steep: a level pale edge would look like a path.
      for (let k = 0; k < 12; k++) { const e = edge[Math.floor(edge.length * (0.45 + 0.54 * hash(n, k, 791)))], long = (0.5 + 3.2 * hash(n, k, 792) ** 1.6) * (0.5 + 0.6 * s), lean = 0.35 * (hash(n, k, 794) - 0.6); once.lay(once.line(curve([e, [e[0] + lean * 0.3, e[1] + long * 0.5], [e[0] + lean, e[1] + long]], 6), v => (0.045 + 0.07 * hash(n, k, 795)) * (1 - 0.8 * v)), C.foam, 0.16 + 0.26 * hash(n, k, 796)); if (hash(n, k, 797) > 0.55) once.lay(once.dot(e[0] + lean * 1.1, e[1] + long + 0.2 + 0.3 * hash(n, k, 799), 0.045), C.foam, 0.4); }
    }));
    for (let y = 0; y < p.high; y++) for (let x = 0; x < p.wide; x++) { const from = y * once.wide + x + 8 * q.per, to = y * p.wide + x; p.a[to] = once.a[from]; for (let k = 0; k < 3; k++) p.rgb[to * 3 + k] = once.rgb[from * 3 + k]; }
    return foot(p, q, 2);
  },
  'clock-tower'(q, p) {
    const c = C.clock, s = (loop, k = 1, half = 4.2) => part(p, loop, times(c, k), { x: 0, half, edge: 0.35 });
    // A slim tower that opens like a flower to hold the great ring, and a crown of spires over it. Everything runs to a point.
    for (const d of [-1, 1]) { s([[d * 3.55, 3], [d * 3.3, -2.2], [d * 2.7, -3.2], [d * 2.4, -3], [d * 2.4, 3]], 0.95); spire(p, d * 2.98, -2.35, 0.27, 1.5, times(c, 0.95)); spire(p, d * 3.98, -8.2, 0.34, 3.1, times(c, 0.95)); s([[d * 3.6, -5.1], [d * 4.32, -7.2], [d * 4.32, -8.35], [d * 3.6, -9.3]], 0.96); spire(p, d * 2.85, -10, 0.3, 2.3, times(c, 0.95)); spire(p, d * 1.65, -11, 0.26, 2, times(c, 0.95)); }
    s([[-2.75, 3], [-2.55, -2.8], [-3.1, -4.3], [-3.95, -6.2], [-4.02, -8.3], [-3.3, -10.1], [-2, -11.15], [-0.9, -11.6], [0.9, -11.6], [2, -11.15], [3.3, -10.1], [4.02, -8.3], [3.95, -6.2], [3.1, -4.3], [2.55, -2.8], [2.75, 3]]); spire(p, 0, -11.35, 0.98, 2.85, times(c, 0.97)); p.lay(p.area(lancet(0, -11.35, 0.32, 0.8)), times(c, 0.72));
    for (const x of [-1.55, 0, 1.55]) { p.lay(p.area(lancet(x, 0.4, 0.8, 2.9)), times(c, 0.8)); p.lay(p.line([[x, 0.4], [x, -2.4]], 0.06), c); } for (const x of [-2.2, -0.8, 0.8, 2.2]) p.lay(p.line([[x, 3], [x * 0.96, -3.1]], 0.08), times(c, 0.85), 0.8);
    // The face shines from inside, most in the middle.
    const face = p.area(ringOf(1.02)); p.cut(face); p.lay(face, (x, y) => { const d = Math.hypot(x, y + 7.5) / FACE; return blend(blend(C.clock, C.face, 0.62), blend(C.clock, C.face, 0.2 * smooth(1, 0.88, d)), smooth(0.02, 0.98, d)); });
    const line = (pts, w, much = 1) => p.lay(p.line(pts, w * FACE), c, much, face); line(ringOf(1), 0.075); for (const [k, w] of [[0.93, 0.016], [0.72, 0.03], [0.4, 0.025], [0.17, 0.03]]) line(ringOf(k), w);
    for (let i = 0; i < 60; i++) line([dial(i * 6, 0.93), dial(i * 6, 0.97)], 0.011); for (let i = 0; i < 12; i++) { const a = i * 30, petal = (from, to, half, w) => { for (const d of [-1, 1]) line(curve([dial(a, from), dial(a + d * half * 0.5, mix(from, to, 0.5) + 0.02), dial(a, to)], 9), w); }; petal(0.17, 0.4, 13, 0.013); petal(0.4, 0.72, 12.5, 0.017); line([dial(a + 15, 0.17), dial(a + 15, 0.55)], 0.011); const [x, y] = dial(a + 15, 0.62); line(ringOf(0.06, x, y), 0.013); const [u, v] = dial(a, 0.82); line(ringOf(0.088, u, v), 0.013); const f = FACE, t = a * TAU / 360, turn = ([m, n]) => [u + m * f * Math.cos(t) - n * f * Math.sin(t), v + m * f * Math.sin(t) + n * f * Math.cos(t)]; p.lay(p.area(curve([[0, -0.07], [0.028, 0.01], [0, 0.055], [-0.028, 0.01]], 6, true).map(turn)), c); }
    p.lay(p.line(arc(0, -7.5, FACE * 1.03, FACE * 1.03, 0.55, 0.7, 40), 0.05), blend(c, C.mist, 0.6), 0.4); p.lay(p.dot(0, -7.5, FACE * 0.05), c); return foot(p, q, 1);
  },
  /** Both hands point up, each round its own middle: the minute hand at the left, the hour hand at the right. */
  'clock-hands'(q, p) { for (const [x, long, w] of [[-0.5, 0.88, 1], [0.5, 0.6, 1.25]]) { const l = long * FACE, k = 0.075 * FACE * w, half = s => curve([[x + s * 0.02 * FACE, 0.2 * FACE], [x + s * 0.014 * FACE, -l * 0.55], [x + s * k, -l * 0.72], [x + s * k * 0.5, -l * 0.86], [x, -l]], 7); p.lay(p.area([...half(-1), ...half(1).reverse().slice(1)]), times(C.clock, 0.8)); p.lay(p.dot(x, 0, 0.055 * FACE), times(C.clock, 0.8)); } return p; },
  'cave-far': (q, p) => { const xs = [0.3, 2.1, 4.1, 5.8, 7.9, 9.7, 11.4, 13.5, 15.2, 17.2, 18.9, 21.0, 22.9, 24.6, 26.6, 28.3, 30.3]; return halls(p, q, { c: C.caveFar, thick: 0.27, rise: 1.5, seed: 100, pillars: xs.map((x, n) => [x, 0.36 + 0.14 * hash(n, 1, 808)]), spans: xs.map((_, n) => [[(1.4 + n * 5.3) % 16, n % 5 === 2 ? 'both' : 'whole'], [(8.6 + n * 5.3 + hash(n, 2, 808)) % 16, ['whole', 'left', 'whole', 'right'][n % 4]]]) }); },
  'cave-near': (q, p) => halls(p, q, { c: C.caveNear, thick: 0.42, rise: 2.3, seed: 300,
    pillars: [[0.5, 0.8], [3.5, 0.66], [6.3, 0.85], [9.6, 0.7], [12.4, 0.82], [15.6, 0.68], [18.3, 0.8], [21.5, 0.7], [24.2, 0.86], [27.2, 0.66], [29.6, 0.74]],
    spans: [[[13.4, 'whole'], [5.2, 'left', 0.64]], [[9.2, 'whole']], [[4.6, 'whole']], [[7.6, 'whole']], [[14.4, 'whole']], [[10.6, 'right', 0.6], [2.4, 'whole']], [[7.9, 'whole']], [[12.0, 'whole'], [3.6, 'whole']], [[8.9, 'whole']], [[13.9, 'left', 0.58], [5.4, 'whole']], [[10.1, 'whole']]] }),
  sky(q) { const p = new Canvas(...q.size, 1); return p.cover((x, y) => { const t = y / q.size[1]; return blend(C.top, C.low, smooth(0, 0.8, t) * 0.6 + 0.4 * clamp(t / 0.8)); }); },
  mist(q) { const p = new Canvas(...q.size, 1); p.cover(() => C.mist); for (let i = 0; i < p.a.length; i++) { const k = smooth(0, 0.82, (Math.floor(i / 4) + 0.5) / q.size[1]); p.a[i] = k; for (let c = 0; c < 3; c++) p.rgb[i * 3 + c] *= k; } return p; },
  'city-far'(q, p) { const none = []; for (let k = 0; k < 25; k++) { const r = dice(900 + k), x = (k + 0.7 * r()) * q.wide / 25, group = 0.5 + 0.5 * Math.sin(x / q.wide * Math.PI * 6 + 1); tower(p, x, ['spire', 'spire', 'lantern', 'spire', 'belfry'][Math.floor(r() * 5)], 0.22 + 0.24 * r(), 3 + 4.6 * clamp(group * 0.75 + 0.35 * r() - 0.05), times(C.far, 0.95 + 0.1 * r()), 950 + k, none, k); } for (const w of none) if (!w.room) p.lay(p.area(lancet(w.x, w.y, w.w, w.h)), times(C.far, 0.84), 0.8); return foot(p, q, 0.9); },
  city(q, p) { windows = []; CITY.forEach(([x, kind, half, top], k) => tower(p, x, kind, half, top, times(C.city, 0.93 + 0.12 * hash(k, 3, 784)), 60 + k, windows, k)); leap(p, [5.55, -3.6], [7.1, -2.5], C.city); leap(p, [29.5, -3.5], [28.3, -2.7], C.city); leap(p, [16.5, -3.2], [18.6, -2.2], C.city); leap(p, [43.4, -3.5], [42.1, -2.5], C.city); for (const w of seen()) if (!w.room) p.lay(p.area(lancet(w.x, w.y, w.w, w.h)), times(w.c, 0.74), 0.9); return foot(p, q, 1.4); },
  'city-lights'(q, p) { if (!windows.length) layers.city(VIEW.find(l => l.name === 'city'), paper('city')); for (const w of seen().filter(lit)) { p.lay(p.halo(w.x, w.y - w.h * 0.45, w.room ? 0.42 : 0.3), C.window, 0.2); p.lay(p.area(lancet(w.x, w.y, w.w * (w.room ? 0.8 : 1), w.h)), C.window, w.room ? 0.62 : 0.9); } return p.blur(0.6); },
  roofs(q, p) { const n = 28; for (const back of [0, 1]) for (let k = back; k < n; k += 2) roof(p, q, k, n); return foot(p, q, 0.5); }
};
/** Older halls under the city: slim pillars that run through the whole height, and pointed arches from one to the next at uneven heights, some of them broken. Nothing is level, and it joins itself on all four sides.
 * pillars: [x, how wide]. spans: for each gap to the next pillar, a list of [height of the point, kind, how much of it stands]: whole, left or right (it still grows out of that pillar). Past its point a broken arch looks like one; a short stump looks like a branch. */
function halls(p, q, { pillars, spans, c, thick, rise, seed }) {
  const wave = (x, y) => 1 + 0.05 * Math.sin(x / q.wide * TAU * 5 + Math.sin(y / q.high * TAU * 2) * 1.6) + 0.04 * Math.sin(y / q.high * TAU * 3 + x / q.wide * TAU * 2), paint = k => (x, y) => times(c, k * wave(x, y)), H = q.high;
  const side = (x, w, n, s) => Array.from({ length: 65 }, (_, k) => { const t = k / 64 * TAU; return [x + s * w / 2 * (1 + 0.03 * Math.sin(t * 3 + n * 2.1 + s) + 0.025 * Math.sin(t * 7 + n * 1.3 - s)), -k / 64 * H]; });
  // An arch: thin at its point, thicker where it grows out of a pillar. from and to: how much of it still stands, 0 at the left pillar, 1 at the right one.
  const arch = (x0, x1, top, from, to, n) => {
    const m = (x0 + x1) / 2, a = (x1 - x0) / 2, low = u => top + rise * (0.55 * Math.abs(u) ** 1.35 + 0.45 * Math.abs(u) ** 4), whole = from === 0 && to === 1, high = u => low(u) - thick * (whole ? 0.8 + 0.75 * u * u : 1.25 + 1.1 * u * u), many = 36;
    const us = Array.from({ length: many + 1 }, (_, k) => mix(from, to, k / many) * 2 - 1), on = f => us.map(u => [m + u * a, f(u)]), torn = (u, s) => [0.2, 0.45, 0.7].map((t, k) => [m + u * a + s * (0.08 + 0.14 * hash(n, k, 806)) * (k % 2 ? 1 : -0.4), mix(low(u), high(u), s > 0 ? t : 1 - t)]);
    // Over it a steep thin gable with its point, and a post from the one to the other. A broken arch has lost both.
    if (whole) { const tip = top - thick - rise * 0.62, g = s => [[m + s * a, top + rise * 0.12], [m + s * a * 0.55, top - rise * 0.2], [m + s * a * 0.16, tip + rise * 0.14], [m, tip - rise * 0.16]]; for (const s of [-1, 1]) p.lay(p.line(curve(g(s), 8), t => thick * (0.62 - 0.4 * t)), paint(s < 0 ? 1.04 : 0.95)); p.lay(p.line([[m, top - thick * 0.5], [m, tip]], thick * 0.36), paint(1)); }
    const face = p.area([...on(low), ...(to < 1 ? torn(to * 2 - 1, 1) : []), ...on(high).reverse(), ...(from > 0 ? torn(from * 2 - 1, -1) : [])]); p.lay(face, paint(1)); p.lay(p.line(on(u => mix(low(u), high(u), 0.32)), thick * 0.12), times(c, 0.82), 0.7, face).lay(p.line(on(u => mix(low(u), high(u), 0.62)), thick * 0.2), times(c, 1.16), 0.6, face);
  };
  pillars.forEach(([x, w], n) => { const [x1] = n + 1 < pillars.length ? pillars[n + 1] : [pillars[0][0] + q.wide]; spans[n].forEach(([top, kind, left], k) => { const cut = left ?? 0.33 + 0.08 * hash(seed + n, k, 807), go = (f, t) => arch(x, x1, -top, f, t, seed + n * 5 + k); if (kind === 'whole') go(0, 1); if (kind === 'left' || kind === 'both') go(0, cut); if (kind === 'right' || kind === 'both') go(1 - (left ?? cut * 0.8), 1); }); });
  pillars.forEach(([x, w], n) => { const l = side(x, w, n, -1), r = side(x, w, n, 1), at = t => l.map(([u, y], k) => [mix(u, r[k][0], t), y]), strip = (a, b) => p.area([...at(a), ...at(b).reverse()]); p.lay(strip(0, 1), paint(1)); for (const [a, b, tone, much] of [[0.06, 0.2, 1.17, 0.6], [0.33, 0.39, 0.82, 0.7], [0.42, 0.55, 1.1, 0.5], [0.67, 0.73, 0.82, 0.7], [0.84, 1, 0.88, 0.6]]) p.lay(strip(a, b), times(c, tone), much); }); // A bundle of three thin ones.
  // Where an arch grows out of a pillar the pillar has a capital: it widens upwards, and its edges slant.
  pillars.forEach(([x, w], n) => { const before = spans[(n + spans.length - 1) % spans.length].filter(([, k]) => k !== 'left'), after = spans[n].filter(([, k]) => k !== 'right'); for (const [top] of [...before, ...after]) { const y = -top + rise * 0.98, e = w * 0.5; const f = p.area([[x - e * 1.42, y - rise * 0.2], [x, y - rise * 0.34], [x + e * 1.42, y - rise * 0.2], [x + e * 1.05, y + rise * 0.06], [x, y + rise * 0.24], [x - e * 1.05, y + rise * 0.06]]); p.lay(f, paint(1.05)); p.lay(p.line([[x - e * 1.42, y - rise * 0.2], [x, y - rise * 0.07], [x + e * 1.42, y - rise * 0.2]], thick * 0.16), times(c, 0.8), 0.75, f); } });
  return p;
}
/** Windows that no later tower hides. */
const seen = () => windows.filter(w => !CITY.some(([x, , half, top], k) => k > w.order && [-48, 0, 48].some(d => Math.abs(w.x - x - d) < half * 1.35 + w.w && w.y > -top)));
/** A house close by, seen over its neighbours: a gable that looks at you, a steep hipped roof, or a round turret. With chimneys, dormers, and now and then the hand of a clock as a vane. */
function roof(p, q, k, n) {
  const r = dice(300 + k), back = k % 2 === 0, x = (Math.floor(k / 2) + (back ? 0.55 : 0.05) + 0.25 * r()) * q.wide / (n / 2), kind = ['gable', 'hip', 'gable', 'hip', 'turret', 'gable', 'hip'][(k * 3 + 1) % 7], w = kind === 'turret' ? 0.6 + 0.15 * r() : 1.05 + 0.5 * r(), top = back ? 2.6 + 1 * r() : 1.7 + 0.9 * r(), c = times(C.roofs, back ? 1.16 : 0.94);
  const slope = kind === 'gable' ? 1.35 + 0.25 * r() : 1.5 + 0.3 * r(), eave = top - w * slope, lean = (r() - 0.5) * 0.12 * w, peak = x + lean, wall = times(c, 0.9);
  const chimney = (u, h, s) => { const cx = x + u * w, y = -(eave + (1 - Math.abs(u)) * w * slope); part(p, [[cx - s, y + 0.8], [cx - s * 0.88, y - h], [cx + s * 0.88, y - h - 0.05], [cx + s, y + 0.8]], times(c, 0.97), { x: cx, half: s }); part(p, [[cx - s * 1.16, y - h + 0.12], [cx - s * 1.22, y - h], [cx + s * 1.22, y - h - 0.05], [cx + s * 1.16, y - h + 0.09]], c, { x: cx, half: s }); for (const [d, up] of [[-0.55, 0.2], [0.05, 0.15], [0.6, 0.24]]) p.lay(p.area([[cx + (d - 0.22) * s, y - h], [cx + (d - 0.17) * s, y - h - up], [cx + (d + 0.17) * s, y - h - up - 0.02], [cx + (d + 0.22) * s, y - h]]), c); };
  if (kind !== 'turret') { const side = r() > 0.5 ? 1 : -1; if (r() > 0.2) chimney(side * (0.4 + 0.2 * r()), 0.5 + 0.35 * r(), 0.19 + 0.06 * r()); if (r() > 0.55) chimney(-side * (0.3 + 0.2 * r()), 0.4 + 0.3 * r(), 0.14); }
  if (kind === 'gable') { // The wall under the roof, and the roof's two boards that stand out over it.
    const face = [[x - w * 0.9, 3], [x - w * 0.9, -eave], [peak, -top + 0.12], [x + w * 0.9, -eave], [x + w * 0.9, 3]]; part(p, face, wall, { x, half: w }); const inside = p.area(face); for (const [u, h] of [[-0.52, 0.12], [0.02, 0.62], [0.55, 0.1]]) p.lay(p.line([[x + u * w, 1], [x + u * w * 0.98, -eave - h * w]], 0.045), times(wall, 0.8), 0.75, inside); // Its beams.
    p.lay(p.line([[x - w * 0.5, -eave + 0.3], [x, -eave - w * 0.42]], 0.045), times(wall, 0.8), 0.75, inside).lay(p.line([[x + w * 0.52, -eave + 0.28], [x + 0.02, -eave - w * 0.44]], 0.045), times(wall, 0.8), 0.75, inside); p.lay(p.area(lancet(peak * 0.5 + x * 0.5, -eave - w * 0.5, 0.2, 0.46)), times(wall, 0.68)); for (const u of [-0.3, 0.28]) p.lay(p.area(lancet(x + u * w, -eave + 0.75, 0.24, 0.55)), times(wall, 0.7));
    for (const s of [-1, 1]) { const low = [x + s * w * 1.16, -eave + 0.3]; p.lay(p.line([low, [mix(low[0], peak, 0.5), mix(low[1], -top, 0.5) + 0.03], [peak, -top]], 0.17), times(c, s < 0 ? 1.08 : 0.84)); if (s < 0) p.lay(p.line([[low[0] - 0.02, low[1] - 0.06], [peak - 0.05, -top - 0.03]], 0.045), blend(c, C.mist, 0.7), 0.45); }
    p.lay(p.line([[peak, -top + 0.1], [peak, -top - 0.34]], t => 0.09 * (1 - t) + 0.025), c);
  } else if (kind === 'hip') {
    part(p, [[x - w * 0.92, 3], [x - w * 0.92, -eave], [x + w * 0.92, -eave], [x + w * 0.92, 3]], wall, { x, half: w }); const loop = [[x - w * 1.16, -eave + 0.16], [x - w * 0.96, -eave - 0.14], [peak - 0.4, -top + 0.03], [peak - 0.36, -top - 0.03], [peak - 0.02, -top + 0.05], [peak + 0.36, -top - 0.01], [peak + 0.4, -top + 0.05], [x + w * 0.96, -eave - 0.14], [x + w * 1.16, -eave + 0.16]], face = p.area(loop); part(p, loop, c, { x, half: w, edge: 0.6 });
    p.lay(p.line([[peak + 0.33, -top + 0.05], [x + w * 0.62, -eave + 0.1]], 0.04), times(c, 0.8), 0.7, face); for (let m = 0; m < 26; m++) { const t = r(), y = mix(-eave, -top, t), u = x + (r() - 0.5) * 2 * w * (1 - t); p.lay(p.line([[u, y], [u + 0.13 + 0.12 * r(), y + 0.015]], 0.026), times(c, r() > 0.5 ? 0.84 : 1.13), 0.6, face); }
    const u = x - w * (0.18 + 0.2 * r()), y = -eave - 0.22, s = 0.22; part(p, [[u - s, y], [u - s, y - 0.38], [u + s, y - 0.38], [u + s, y]], wall, { x: u, half: s }); p.lay(p.area(lancet(u, y - 0.03, 0.2, 0.38)), times(c, 0.68)); part(p, [[u - s * 1.35, y - 0.32], [u, y - 0.82], [u + s * 1.35, y - 0.32]], times(c, 1.05), { x: u, half: s, edge: 0.6 }); for (const d of [-0.36, 0.36]) p.lay(p.line([[peak + d, -top + 0.04], [peak + d, -top - 0.3]], t => 0.085 * (1 - t) + 0.024), c); // A short ridge with a point at each end.
  } else { part(p, [[x - w, 3], [x - w * 0.95, -eave - 0.1], [x + w * 0.95, -eave - 0.1], [x + w, 3]], wall, { x, half: w }); spire(p, x, -eave + 0.05, w * 1.24, top - eave, c); for (const u of [-0.42, 0.36]) p.lay(p.area(lancet(x + u * w, -eave + 0.72, 0.2, 0.55)), times(wall, 0.68)); }
  if (r() > 0.6 && kind !== 'turret') { const y = -top - 0.3; p.lay(p.area([[peak - 0.24, y + 0.07], [peak + 0.05, y - 0.05], [peak + 0.34, y - 0.14], [peak + 0.08, y + 0.04]]), c); } // The hand of a clock.
}

// ---------------------------------------------------------------- Put together from the files
/** face: how much of its light the clock's face keeps in the Dim. look.md says 0.36: then the pale line on tops stays 0.15 lighter. Towards its rim it goes over into the tower.
 * The view as the game lays it: every layer goes along with the camera by its share. Gives a function of a place in Blocks, y down, counted from the upper left of the picture. */
const opened = new Map(), once = name => { if (!opened.has(name)) opened.set(name, open(join(here, `view-${name}.png`), 1)); return opened.get(name); };
export function behind([cx, cy], { dim = false, face = 0.36, middle = 200, street = 80, wide = 25, high = 14 } = {}) {
  const all = Object.fromEntries(VIEW.filter(q => !q.cave).map(q => [q.name, { ...q, picture: once(q.name) }])), less = dim ? [0.27, 0.32, 0.42] : [1, 1, 1], s = [0, 0, 0, 0], up = cy - street - 5;
  /** Reads a picture softly between its pixels. Colour is weighed by how solid each pixel is. */
  const read = (p, x, y, round) => { const u = x - 0.5, v = y - 0.5, x0 = Math.floor(u), y0 = Math.floor(v); s[0] = s[1] = s[2] = s[3] = 0; const c = [0, 0, 0, 0]; for (let j = 0; j < 2; j++) for (let i = 0; i < 2; i++) { let a = x0 + i, b = y0 + j; if (round) a = ((a % p.width) + p.width) % p.width; else a = Math.min(p.width - 1, Math.max(0, a)); if (b < 0 || b >= p.height) { if (!round) b = b < 0 ? 0 : p.height - 1; else continue; } const w = (i ? u - x0 : 1 - u + x0) * (j ? v - y0 : 1 - v + y0); p.at(a, b, c); for (let k = 0; k < 3; k++) s[k] += c[k] * c[3] * w; s[3] += c[3] * w; } };
  const over = (c, by, own) => { for (let k = 0; k < 3; k++) c[k] = c[k] * (1 - s[3] * by) + s[k] * by * (own === true ? 1 : mix(less[k], face, own || 0)); };
  const layer = (c, x, h, name, own) => { const q = all[name], f = q.follows; read(q.picture, (x - (middle + (cx - middle) * f)) * q.per, (q.high - q.below - (h - street - up * f)) * q.per, true); over(c, 1, own); };
  /** The one clock: right at the west end, left at the east end, over the start in the middle. Its hands stand at one minute to midnight. */
  const share = 6 * Math.max(-1, Math.min(1, (cx - middle) / middle)), clockAt = [cx - share, street + 7.5 + up * 0.95], hands = [['minute', -6], ['hour', -0.5]];
  const clock = (c, x, h) => { const q = all['clock-tower']; read(q.picture, (x - clockAt[0] + q.wide / 2) * q.per, (q.high - q.below - q.middle - (h - clockAt[1])) * q.per, false); if (Math.abs(x - clockAt[0]) < q.wide / 2 && h - clockAt[1] < q.high - q.below - q.middle && h - clockAt[1] > -q.below - q.middle) over(c, 1, !dim || clamp((3.3 - Math.hypot(x - clockAt[0], h - clockAt[1])) / 0.4)); const m = all['clock-hands']; for (const [name, a] of hands) { const part = m.parts.find(t => t.name === name), t = -a * TAU / 360, u = x - clockAt[0], v = clockAt[1] - h, i = u * Math.cos(t) - v * Math.sin(t), j = u * Math.sin(t) + v * Math.cos(t); if (Math.abs(i) < 0.48 && Math.abs(j) < 3.9) { read(m.picture, (part.x + i) * m.per, (part.y + j) * m.per, false); over(c, 1); } } };
  /** top: how high over the street it begins, seen from the street. with: the layer it moves with. */
  const mist = (c, h, top, by, name) => { const y = (street + top + up * all[name].follows - h) / all.mist.high * all.mist.picture.height; if (y > 0) { read(all.mist.picture, 2, Math.min(y, all.mist.picture.height - 0.5), false); over(c, by); } };
  return (px, py, c) => { const x = cx - wide / 2 + px, h = cy + high / 2 - py; c[0] = c[1] = c[2] = 0; read(all.sky.picture, 2, py / high * all.sky.picture.height, false); over(c, 1); layer(c, x, h, 'wave'); clock(c, x, h); mist(c, h, 4.5, 0.5, 'city-far'); layer(c, x, h, 'city-far'); mist(c, h, 4, 0.45, 'city'); layer(c, x, h, 'city'); layer(c, x, h, 'city-lights', true); mist(c, h, 3.5, 0.5, 'roofs'); layer(c, x, h, 'roofs'); mist(c, h, 1.9, 0.6, 'roofs'); };
}

/** The far cave behind a hole, for a camera at this place. level: the row its arches are counted from. */
export function deep([cx, cy], { middle = 200, level = 40, wide = 25, high = 14 } = {}) {
  const s = [0, 0, 0, 0], layers = ['cave-far', 'cave-near'].map(n => ({ ...VIEW.find(q => q.name === n), picture: once(n) }));
  const layer = (c, x, h, q) => { const p = q.picture, X = (x - middle - (cx - middle) * q.follows) * q.per - 0.5, Y = -(h - level - (cy - level) * q.follows) * q.per - 0.5, x0 = Math.floor(X), y0 = Math.floor(Y); const sum = [0, 0, 0, 0]; for (let j = 0; j < 2; j++) for (let i = 0; i < 2; i++) { p.at(((x0 + i) % p.width + p.width) % p.width, ((y0 + j) % p.height + p.height) % p.height, s); const w = (i ? X - x0 : 1 - X + x0) * (j ? Y - y0 : 1 - Y + y0) * s[3]; for (let k = 0; k < 3; k++) sum[k] += s[k] * w; sum[3] += w; } for (let k = 0; k < 3; k++) c[k] = c[k] * (1 - sum[3]) + sum[k]; };
  return (px, py, c) => { const x = cx - wide / 2 + px, h = cy + high / 2 - py, t = clamp(py / high); for (let k = 0; k < 3; k++) c[k] = mix(C.caveTop[k], C.caveLow[k], t); layer(c, x, h, layers[0]); const a = mix(0.16, 0.34, t); for (let k = 0; k < 3; k++) c[k] = mix(c[k], C.caveLow[k], a); layer(c, x, h, layers[1]); };
}

// ---------------------------------------------------------------- To files
const paper = name => { const q = VIEW.find(l => l.name === name); return new Canvas(q.wide * q.per, q.high * q.per, q.per, { x: q.repeats ? 0 : q.wide / 2, y: q.high - q.below, wrap: q.repeats === 'both' ? true : q.repeats ? 'x' : false }); };
if (process.argv[1] && import.meta.url === pathToFileURL(process.argv[1]).href) {
  const only = process.argv.slice(2);
  for (const q of VIEW) { if (!layers[q.name] || only.length && !only.includes(q.name)) continue; const p = layers[q.name](q, q.size ? null : paper(q.name)); if (q.soft) p.blur(q.soft * q.per); writePng(join(here, `view-${q.name}.png`), p.picture(1)); say(q.name); }
  writeFileSync(join(here, 'view.json'), JSON.stringify(VIEW, null, 1) + '\n');
}
